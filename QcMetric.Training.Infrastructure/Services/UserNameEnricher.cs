using System.Collections.Concurrent;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using QcMetric.Training.Infrastructure.Data;

namespace QcMetric.Training.Infrastructure.Services;

/// <summary>
/// UNIVERSAL USER NAME ENRICHER - Resolves user IDs to user information from TenantUsers table
/// 
/// PURPOSE: Provides a centralized, cached, and efficient way to enrich DTOs with user information
/// 
/// THREE ENRICHMENT APPROACHES:
/// 
/// 1. FLUENT API (Simple & Readable):
///    await _enricher.EnrichAsync(dtoList, cfg => cfg
///        .User("CreatedBy", "CreatedByName")
///        .User("UpdatedBy", "UpdatedByName"));
/// 
/// 2. DYNAMIC MAPPING (Flexible - Single Property):
///    await _enricher.EnrichWithDynamicMappingAsync(
///        dtoList,
///        "CreatedBy",
///        new Dictionary<string, string> {
///            { "CreatedByName", "FullName" },
///            { "CreatedByEmail", "Email" }
///        });
/// 
/// 3. MULTIPLE PROPERTIES (Most Comprehensive):
///    await _enricher.EnrichMultiplePropertiesAsync(
///        dtoList,
///        new[] {
///            ("CreatedBy", new Dictionary<string, string> {
///                { "CreatedByName", "FullName" },
///                { "CreatedByEmail", "Email" }
///            }),
///            ("UpdatedBy", new Dictionary<string, string> {
///                { "UpdatedByName", "FullName" }
///            }),
///            ("AssignedTo", new Dictionary<string, string> {
///                { "AssignedToName", "FullName" },
///                { "AssignedToPhone", "PhoneNumber" }
///            })
///        });
/// 
/// SUPPORTED USER FIELDS:
/// - UserId: User's unique identifier (Guid)
/// - FullName: Concatenated FirstName + LastName
/// - Email: User's email address
/// - PhoneNumber: User's phone number
/// - UserName: User's username
/// - ProfilePictureUrl: User's profile picture URL
/// 
/// FEATURES:
/// - In-memory caching (1-hour expiration) for performance
/// - Batch loading to minimize database queries (prevents N+1 problem)
/// - Thread-safe cache management
/// - Works with any DTO type using reflection
/// - Supports single objects and collections
/// - Handles null/empty user IDs gracefully
/// - Fully dynamic property mapping
/// 
/// ARCHITECTURE BENEFITS:
/// - Readability: Clear, self-documenting API with multiple approaches
/// - Scalability: Single query per enrichment call, efficient caching
/// - Maintainability: Centralized user data access, easy to extend
/// - Reusability: Generic implementation works across all DTOs and repositories
/// </summary>
public class UserNameEnricher : IUserNameEnricher
{
    private readonly ApplicationDbContext _context;
    
    // Cache: Key = UserId (string), Value = UserInfo object with all user fields
    private static readonly ConcurrentDictionary<string, UserInfo> _cache = new();
    private static readonly TimeSpan _cacheExpiration = TimeSpan.FromHours(1);
    private static DateTime _lastCacheRefresh = DateTime.MinValue;
    private static readonly object _cacheLock = new();

    public UserNameEnricher(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// MAIN ENTRY POINT - Enriches any object or collection with user names
    /// </summary>
    /// <typeparam name="T">Type of item(s) to enrich (any DTO)</typeparam>
    /// <param name="items">Single item or collection to enrich</param>
    /// <param name="configure">Configuration action to define user field mappings</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public async Task EnrichAsync<T>(
        T items, 
        Action<IUserEnrichmentConfig<T>> configure,
        CancellationToken cancellationToken = default) where T : class
    {
        var config = new UserEnrichmentConfig<T>();
        configure(config);

        // Handle both single items and collections
        var itemList = items is IEnumerable<object> enumerable 
            ? enumerable.Cast<object>().ToList() 
            : new List<object> { items };

        if (!itemList.Any()) return;

        // Refresh cache if expired (thread-safe)
        lock (_cacheLock)
        {
            if (DateTime.UtcNow - _lastCacheRefresh > _cacheExpiration)
            {
                _cache.Clear();
                _lastCacheRefresh = DateTime.UtcNow;
            }
        }

        // Extract all unique user IDs from all configured fields
        var allUserIds = ExtractAllUserIds(itemList, config.UserMappings);
        if (!allUserIds.Any()) return;

        // Load user info (from cache or database)
        var userInfos = await GetUserInfosAsync(allUserIds, cancellationToken);

        // Apply user info to all configured fields
        ApplyUserInfo(itemList, config.UserMappings, userInfos);
    }

    /// <summary>
    /// Overload for collections - more explicit and type-safe
    /// </summary>
    public async Task EnrichAsync<T>(
        IEnumerable<T> items, 
        Action<IUserEnrichmentConfig<T>> configure,
        CancellationToken cancellationToken = default) where T : class
    {
        var config = new UserEnrichmentConfig<T>();
        configure(config);

        var itemList = items.ToList();
        if (!itemList.Any()) return;

        // Refresh cache if expired (thread-safe)
        lock (_cacheLock)
        {
            if (DateTime.UtcNow - _lastCacheRefresh > _cacheExpiration)
            {
                _cache.Clear();
                _lastCacheRefresh = DateTime.UtcNow;
            }
        }

        // Extract all unique user IDs from all configured fields
        var allUserIds = ExtractAllUserIds(itemList.Cast<object>().ToList(), config.UserMappings);
        if (!allUserIds.Any()) return;

        // Load user info (from cache or database)
        var userInfos = await GetUserInfosAsync(allUserIds, cancellationToken);

        // Apply user info to all configured fields
        ApplyUserInfo(itemList.Cast<object>().ToList(), config.UserMappings, userInfos);
    }

    /// <summary>
    /// FULLY DYNAMIC ENRICHMENT - Enriches objects using dictionary-based property mapping
    /// </summary>
    /// <typeparam name="T">Type of item(s) to enrich</typeparam>
    /// <param name="items">Single item or collection to enrich</param>
    /// <param name="sourcePropertyName">User ID property (e.g., "CreatedBy", "AssignedTo")</param>
    /// <param name="targetMappings">Dictionary mapping target properties to user fields
    /// Example: { {"CreatedByName", "FullName"}, {"CreatedByEmail", "Email"} }
    /// Supported user fields: FullName, Email, PhoneNumber, UserName, ProfilePictureUrl</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public async Task EnrichWithDynamicMappingAsync<T>(
        T items,
        string sourcePropertyName,
        Dictionary<string, string> targetMappings,
        CancellationToken cancellationToken = default) where T : class
    {
        // Handle both single items and collections
        var itemList = items is IEnumerable<object> enumerable 
            ? enumerable.Cast<object>().ToList() 
            : new List<object> { items };

        if (!itemList.Any()) return;

        // Refresh cache if expired
        lock (_cacheLock)
        {
            if (DateTime.UtcNow - _lastCacheRefresh > _cacheExpiration)
            {
                _cache.Clear();
                _lastCacheRefresh = DateTime.UtcNow;
            }
        }

        // Extract user IDs from source property
        var userIds = ExtractUserIdsFromProperty(itemList, sourcePropertyName);
        if (!userIds.Any()) return;

        // Load user info
        var userInfos = await GetUserInfosAsync(userIds, cancellationToken);

        // Apply mappings dynamically
        ApplyDynamicMappings(itemList, sourcePropertyName, targetMappings, userInfos);
    }

    /// <summary>
    /// MULTIPLE USER PROPERTIES - Enriches objects with multiple user ID properties
    /// </summary>
    /// <typeparam name="T">Type of item(s) to enrich</typeparam>
    /// <param name="items">Single item or collection to enrich</param>
    /// <param name="propertyMappings">Array of mappings for multiple user properties
    /// Example: [
    ///   ("CreatedBy", { {"CreatedByName", "FullName"}, {"CreatedByEmail", "Email"} }),
    ///   ("UpdatedBy", { {"UpdatedByName", "FullName"} }),
    ///   ("AssignedTo", { {"AssignedToName", "FullName"}, {"AssignedToEmail", "Email"} })
    /// ]</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public async Task EnrichMultiplePropertiesAsync<T>(
        T items,
        (string sourcePropertyName, Dictionary<string, string> targetMappings)[] propertyMappings,
        CancellationToken cancellationToken = default) where T : class
    {
        // Handle both single items and collections
        var itemList = items is IEnumerable<object> enumerable 
            ? enumerable.Cast<object>().ToList() 
            : new List<object> { items };

        if (!itemList.Any()) return;

        // Refresh cache if expired
        lock (_cacheLock)
        {
            if (DateTime.UtcNow - _lastCacheRefresh > _cacheExpiration)
            {
                _cache.Clear();
                _lastCacheRefresh = DateTime.UtcNow;
            }
        }

        // Extract all user IDs from all source properties
        var allUserIds = new HashSet<string>();
        foreach (var (sourcePropertyName, _) in propertyMappings)
        {
            var userIds = ExtractUserIdsFromProperty(itemList, sourcePropertyName);
            foreach (var userId in userIds)
            {
                allUserIds.Add(userId);
            }
        }

        if (!allUserIds.Any()) return;

        // Load user info (single query for all users)
        var userInfos = await GetUserInfosAsync(allUserIds, cancellationToken);

        // Apply all mappings
        foreach (var (sourcePropertyName, targetMappings) in propertyMappings)
        {
            ApplyDynamicMappings(itemList, sourcePropertyName, targetMappings, userInfos);
        }
    }

    /// <summary>
    /// Clears the cache (useful for testing or when user data is updated)
    /// </summary>
    public void ClearCache()
    {
        lock (_cacheLock)
        {
            _cache.Clear();
            _lastCacheRefresh = DateTime.MinValue;
        }
    }

    /// <summary>
    /// Static method to clear cache (for backward compatibility)
    /// </summary>
    public static void ClearCacheStatic()
    {
        lock (_cacheLock)
        {
            _cache.Clear();
            _lastCacheRefresh = DateTime.MinValue;
        }
    }

    /// <summary>
    /// Extracts all unique user IDs from all configured fields across all items
    /// </summary>
    private HashSet<string> ExtractAllUserIds(List<object> items, List<UserFieldMapping> mappings)
    {
        var userIds = new HashSet<string>();

        foreach (var mapping in mappings)
        {
            var property = items.FirstOrDefault()?.GetType()
                .GetProperty(mapping.SourcePropertyName, BindingFlags.Public | BindingFlags.Instance);
            
            if (property == null) continue;

            foreach (var item in items)
            {
                var value = property.GetValue(item) as string;
                if (!string.IsNullOrWhiteSpace(value))
                {
                    userIds.Add(value);
                }
            }
        }

        return userIds;
    }

    /// <summary>
    /// Extracts user IDs from a specific property across all items
    /// </summary>
    private HashSet<string> ExtractUserIdsFromProperty(List<object> items, string propertyName)
    {
        var userIds = new HashSet<string>();
        
        var property = items.FirstOrDefault()?.GetType()
            .GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
        
        if (property == null) return userIds;

        foreach (var item in items)
        {
            var value = property.GetValue(item) as string;
            if (!string.IsNullOrWhiteSpace(value))
            {
                userIds.Add(value);
            }
        }

        return userIds;
    }

    /// <summary>
    /// Applies user info using dynamic property mappings
    /// </summary>
    private void ApplyDynamicMappings(
        List<object> items, 
        string sourcePropertyName,
        Dictionary<string, string> targetMappings,
        Dictionary<string, UserInfo> userInfos)
    {
        foreach (var item in items)
        {
            var itemType = item.GetType();
            var sourceProperty = itemType.GetProperty(sourcePropertyName, BindingFlags.Public | BindingFlags.Instance);

            if (sourceProperty == null) continue;

            var userId = sourceProperty.GetValue(item) as string;
            if (string.IsNullOrWhiteSpace(userId) || !userInfos.TryGetValue(userId, out var userInfo)) 
                continue;

            // Apply each target mapping
            foreach (var (targetPropertyName, userFieldName) in targetMappings)
            {
                var targetProperty = itemType.GetProperty(targetPropertyName, BindingFlags.Public | BindingFlags.Instance);
                if (targetProperty == null || !targetProperty.CanWrite) continue;

                // Map user field to value
                var value = userFieldName switch
                {
                    "UserId" => userInfo.UserId,
                    "FullName" => userInfo.FullName,
                    "Email" => userInfo.Email,
                    "PhoneNumber" => userInfo.PhoneNumber,
                    "UserName" => userInfo.UserName,
                    "ProfilePictureUrl" => userInfo.ProfilePictureUrl,
                    _ => null
                };

                if (value != null)
                {
                    targetProperty.SetValue(item, value);
                }
            }
        }
    }

    /// <summary>
    /// Applies user names to all configured fields across all items (for fluent API)
    /// </summary>
    private void ApplyUserInfo(List<object> items, List<UserFieldMapping> mappings, Dictionary<string, UserInfo> userInfos)
    {
        foreach (var item in items)
        {
            var itemType = item.GetType();

            foreach (var mapping in mappings)
            {
                var sourceProperty = itemType.GetProperty(mapping.SourcePropertyName, BindingFlags.Public | BindingFlags.Instance);
                var targetProperty = itemType.GetProperty(mapping.TargetPropertyName, BindingFlags.Public | BindingFlags.Instance);

                if (sourceProperty == null || targetProperty == null || !targetProperty.CanWrite) continue;

                var userId = sourceProperty.GetValue(item) as string;
                if (!string.IsNullOrWhiteSpace(userId) && userInfos.TryGetValue(userId, out var userInfo))
                {
                    // For fluent API, default to FullName
                    targetProperty.SetValue(item, userInfo.FullName);
                }
            }
        }
    }

    /// <summary>
    /// Gets user information from cache or database
    /// </summary>
    private async Task<Dictionary<string, UserInfo>> GetUserInfosAsync(
        HashSet<string> userIds, 
        CancellationToken cancellationToken)
    {
        var result = new Dictionary<string, UserInfo>();
        var uncachedIds = new List<string>();

        // Check cache first
        foreach (var userId in userIds)
        {
            if (_cache.TryGetValue(userId, out var cachedInfo))
            {
                result[userId] = cachedInfo;
            }
            else
            {
                uncachedIds.Add(userId);
            }
        }

        // Load uncached users from database
        if (uncachedIds.Any())
        {
            // Convert string IDs to Guids for database query
            var guidIds = uncachedIds
                .Where(id => Guid.TryParse(id, out _))
                .Select(id => Guid.Parse(id))
                .ToList();

            if (guidIds.Any())
            {
                var users = await _context.TenantUsers
                    .AsNoTracking()
                    .Where(u => guidIds.Contains(u.Id))
                    .Select(u => new 
                    { 
                        u.Id, 
                        u.FirstName,
                        u.LastName,
                        u.Email,
                        u.PhoneNumber,
                        u.UserName,
                        u.ProfilePictureUrl
                    })
                    .ToListAsync(cancellationToken);

                foreach (var user in users)
                {
                    var fullName = $"{user.FirstName ?? ""} {user.LastName ?? ""}".Trim();
                    // Return empty string if no name available (no fallback to ID)
                    if (string.IsNullOrEmpty(fullName))
                    {
                        fullName = string.Empty;
                    }

                    var userId = user.Id.ToString();
                    var userInfo = new UserInfo
                    {
                        UserId = userId,
                        FullName = fullName,
                        Email = user.Email,
                        PhoneNumber = user.PhoneNumber,
                        UserName = user.UserName,
                        ProfilePictureUrl = user.ProfilePictureUrl
                    };

                    result[userId] = userInfo;
                    _cache[userId] = userInfo; // Cache for future use
                }
            }

            // Cache "not found" users with empty values to avoid repeated queries
            foreach (var userId in uncachedIds.Where(id => !result.ContainsKey(id)))
            {
                var emptyInfo = new UserInfo 
                { 
                    UserId = userId,
                    FullName = string.Empty 
                }; // Return empty, not the ID
                result[userId] = emptyInfo;
                _cache[userId] = emptyInfo;
            }
        }

        return result;
    }
}

/// <summary>
/// Configuration interface for fluent API
/// </summary>
public interface IUserEnrichmentConfig<T> where T : class
{
    /// <summary>
    /// Map a user ID field to a user name field
    /// </summary>
    /// <param name="sourcePropertyName">User ID property (e.g., "CreatedBy", "UpdatedBy", "AssignedTo")</param>
    /// <param name="targetPropertyName">Name property to populate (e.g., "CreatedByName", "UpdatedByName")</param>
    IUserEnrichmentConfig<T> User(string sourcePropertyName, string targetPropertyName);
}

/// <summary>
/// Configuration class for defining user field mappings (fluent API)
/// </summary>
public class UserEnrichmentConfig<T> : IUserEnrichmentConfig<T> where T : class
{
    internal List<UserFieldMapping> UserMappings { get; } = new();

    /// <summary>
    /// Add a user field mapping
    /// </summary>
    public IUserEnrichmentConfig<T> User(string sourcePropertyName, string targetPropertyName)
    {
        UserMappings.Add(new UserFieldMapping
        {
            SourcePropertyName = sourcePropertyName,
            TargetPropertyName = targetPropertyName
        });
        return this;
    }
}

/// <summary>
/// Internal class representing a user field mapping
/// </summary>
internal class UserFieldMapping
{
    public string SourcePropertyName { get; set; } = string.Empty;
    public string TargetPropertyName { get; set; } = string.Empty;
}

/// <summary>
/// Internal class representing cached user information
/// </summary>
internal class UserInfo
{
    public string? UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? UserName { get; set; }
    public string? ProfilePictureUrl { get; set; }
}

/// <summary>
/// Interface for UserNameEnricher (for DI)
/// </summary>
public interface IUserNameEnricher
{
    /// <summary>
    /// Enriches using fluent API configuration
    /// </summary>
    Task EnrichAsync<T>(T items, Action<IUserEnrichmentConfig<T>> configure, CancellationToken cancellationToken = default) where T : class;
    
    /// <summary>
    /// Enriches collection using fluent API configuration
    /// </summary>
    Task EnrichAsync<T>(IEnumerable<T> items, Action<IUserEnrichmentConfig<T>> configure, CancellationToken cancellationToken = default) where T : class;
    
    /// <summary>
    /// Enriches using dynamic dictionary-based mapping for a single user property
    /// </summary>
    /// <param name="items">Single item or collection to enrich</param>
    /// <param name="sourcePropertyName">User ID property (e.g., "CreatedBy")</param>
    /// <param name="targetMappings">Dictionary mapping target properties to user fields
    /// Example: { {"CreatedByName", "FullName"}, {"CreatedByEmail", "Email"} }</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task EnrichWithDynamicMappingAsync<T>(
        T items,
        string sourcePropertyName,
        Dictionary<string, string> targetMappings,
        CancellationToken cancellationToken = default) where T : class;
    
    /// <summary>
    /// Enriches using dynamic dictionary-based mapping for multiple user properties
    /// </summary>
    /// <param name="items">Single item or collection to enrich</param>
    /// <param name="propertyMappings">Array of mappings for multiple user properties
    /// Example: [
    ///   ("CreatedBy", { {"CreatedByName", "FullName"}, {"CreatedByEmail", "Email"} }),
    ///   ("UpdatedBy", { {"UpdatedByName", "FullName"} })
    /// ]</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task EnrichMultiplePropertiesAsync<T>(
        T items,
        (string sourcePropertyName, Dictionary<string, string> targetMappings)[] propertyMappings,
        CancellationToken cancellationToken = default) where T : class;
    
    /// <summary>
    /// Clears the cache
    /// </summary>
    void ClearCache();
}
