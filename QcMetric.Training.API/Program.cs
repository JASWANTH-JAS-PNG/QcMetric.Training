using QcMetric.Platform.Security.Extensions;
using QcMetric.Platform.Infrastructure.Extensions;
using QcMetric.Platform.AspNetCore.Extensions;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QcMetric.Training.Application.Configuration;
using QcMetric.Training.Infrastructure.Configuration;
using QcMetric.Training.Infrastructure.Middleware;
using QcMetric.Training.Infrastructure.Data;
using Serilog;

try
{
    var builder = WebApplication.CreateBuilder(args);

    // ⭐ STEP 1: CONFIGURE SERILOG
    builder.Host.UseSerilog((context, services, configuration) =>
    {
        configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Application", 
                context.Configuration["Serilog:Properties:Application"] ?? "QcMetric.Training.API");
    });

    Log.Logger = new LoggerConfiguration()
        .ReadFrom.Configuration(builder.Configuration)
        .CreateLogger();

    Log.Information("🚀 Starting QcMetric.Training API configuration...");
    Log.Information("✅ Serilog configuration completed successfully");
    Log.Information("📋 Environment: {Environment}", builder.Environment.EnvironmentName);

    // ⭐ STEP 2: CONFIGURE APPLICATION INSIGHTS
    var appInsightsConnectionString = builder.Configuration["ApplicationInsights:ConnectionString"];
    if (!string.IsNullOrEmpty(appInsightsConnectionString))
    {
        builder.Services.AddApplicationInsightsTelemetry(options =>
        {
            options.ConnectionString = appInsightsConnectionString;
            options.EnableAdaptiveSampling = true;
            options.EnableDependencyTrackingTelemetryModule = true;
        });
        Log.Information("✅ Application Insights configured");
    }

    // Add controllers with JSON options
    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
            options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
        });

    // ⭐ CONFIGURE API VERSIONING
    builder.Services.AddApiVersioning(options =>
    {
        options.DefaultApiVersion = new ApiVersion(1, 0);
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.ReportApiVersions = true;
    });

    builder.Services.AddVersionedApiExplorer(options =>
    {
        options.GroupNameFormat = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
    });

    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddHttpContextAccessor();

    // ⭐ STEP 3: CONFIGURE SWAGGER
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "QcMetric.Training API",
            Version = "v1",
            Description = "Enterprise Microservice Template with CQRS, EF Core, Dapper, and QcMetric Platform"
        });

        // JWT Bearer Authorization in Swagger
        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer"
        });

        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    });

    // ⭐ STEP 4: ADD HEALTH CHECKS
    builder.Services.AddHealthChecks()
        .AddCheck("self", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy())
        .AddDbContextCheck<ApplicationDbContext>("database");

    // ⭐ STEP 5: CONFIGURE QCMETRIC PLATFORM
    try
    {
            builder.Services.AddQcMetricPlatform(builder.Configuration, platform =>
        {
            platform
                // IMPORTANT: BusinessShared MUST be first (registers IRolePolicyLookupService)
                .WithBusinessSharedTenantFactory<BusinessShared.Entities.BusinessSharedMetadataDbContext>()
                .WithCaching(cache => cache
                    .UseRedis()
                    .WithDefaultExpiry(TimeSpan.FromMinutes(30))
                    .WithMetrics())
                .WithResilience(resilience => resilience
                    .WithRetryPolicy(maxRetries: 3, baseDelay: TimeSpan.FromSeconds(1))
                    .WithCircuitBreaker(failureThreshold: 0.5, breakDuration: TimeSpan.FromSeconds(30))
                    .WithTimeout(TimeSpan.FromSeconds(30))
                    .WithPredefinedStrategies())
                .WithConfiguration()
                .WithAuthentication(auth => auth
                    .WithConnectionStrings(
                        builder.Configuration.GetConnectionString("TenantConnection")!,
                        builder.Configuration.GetConnectionString("GlobalConnection")!)
                    .WithHttpsEnforcement(!builder.Environment.IsDevelopment())
                    .WithRateLimiting(!builder.Environment.IsDevelopment())
                    .DisableBuiltInExceptionHandling()) // Using custom GlobalExceptionMiddleware
                .WithObservability()
                .WithHealthChecks()
                .WithBlobStorage(); // Add Azure Blob Storage from BlobStorage configuration section
        });

        Log.Information("✅ QcMetric Platform services configured successfully");
    }
    catch (Exception ex)
    {
        Log.Error(ex, "❌ Failed to configure QcMetric Platform");
        throw;
    }

    // Override [ApiController] model validation to return ValueDataResponse format
    // PostConfigure ensures this runs AFTER any platform configuration
    builder.Services.PostConfigure<ApiBehaviorOptions>(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var validationErrors = new List<QcMetric.Training.Shared.Response.ValidationItem>();
            foreach (var kvp in context.ModelState)
            {
                if (kvp.Value?.Errors != null)
                {
                    foreach (var error in kvp.Value.Errors)
                    {
                        var errorMessage = string.IsNullOrEmpty(error.ErrorMessage)
                            ? error.Exception?.Message ?? "Invalid value"
                            : error.ErrorMessage;
                        validationErrors.Add(new QcMetric.Training.Shared.Response.ValidationItem(kvp.Key, errorMessage));
                    }
                }
            }

            var response = QcMetric.Training.Shared.Response.ValueDataResponse<object>.Failure(
                "Invalid request data. Please check the request body.",
                validationErrors);

            return new BadRequestObjectResult(response);
        };
    });

    // ⭐ STEP 6: ADD APPLICATION SERVICES
    try
    {
        builder.Services.AddApplicationServices();
        Log.Information("✅ Application services configured successfully");
    }
    catch (Exception ex)
    {
        Log.Error(ex, "❌ Failed to configure Application services");
        throw;
    }

    // ⭐ STEP 7: ADD INFRASTRUCTURE SERVICES
    try
    {
        builder.Services.AddInfrastructureServices(builder.Configuration);
        Log.Information("✅ Infrastructure services configured successfully");
    }
    catch (Exception ex)
    {
        Log.Error(ex, "❌ Failed to configure Infrastructure services");
        throw;
    }

    // Authorization
    builder.Services.AddAuthorization();

    // ⭐ STEP 8: CONFIGURE CORS
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("ConfiguredCors", policy =>
        {
            var allowedOrigins = builder.Configuration.GetSection("Security:AllowedOrigins").Get<string[]>();

            if (allowedOrigins != null && allowedOrigins.Length > 0)
            {
                Log.Information("CORS configured with origins: {Origins}", string.Join(", ", allowedOrigins));
                policy.WithOrigins(allowedOrigins)
                      .AllowAnyMethod()
                      .AllowAnyHeader()
                      .AllowCredentials();
            }
            else
            {
                Log.Warning("No CORS origins configured");
            }
        });

        if (builder.Environment.IsDevelopment())
        {
            options.AddPolicy("AllowAll", policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        }
    });

    var app = builder.Build();

    // ⭐ STEP 9: APPLY MIGRATIONS & SEEDING (if configured)
    // Uses DatabaseMigrationService for comprehensive migration and seeding support
    try
    {
        using (var scope = app.Services.CreateScope())
        {
            var migrationService = scope.ServiceProvider.GetRequiredService<QcMetric.Training.Infrastructure.Data.DatabaseMigrationService>();
            await migrationService.MigrateAsync();
        }
    }
    catch (Exception ex)
    {
        var failOnError = builder.Configuration.GetValue<bool>("Migration:FailOnError", false);
        Log.Error(ex, "❌ Failed to apply database migrations: {Error}", ex.Message);
        if (failOnError)
        {
            throw;
        }
        Log.Warning("⚠️ Continuing startup despite migration failure (FailOnError = false)");
    }

    // ⭐ STEP 10: CONFIGURE HTTP PIPELINE

    // Development configuration
    if (app.Environment.IsDevelopment())
    {
        // NOTE: Do NOT use UseDeveloperExceptionPage() — it can re-execute the pipeline
        // on exception with an empty body. GlobalExceptionMiddleware handles all errors.
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "QcMetric.Training API v1");
            options.RoutePrefix = string.Empty; // Swagger at root
            options.DocumentTitle = "QcMetric.Training API";
        });

        app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
    }
    else
    {
        // Production configuration
        app.UseHsts();

        var enableSwaggerInProduction = builder.Configuration.GetValue<bool>("EnableSwaggerInProduction", false);
        if (enableSwaggerInProduction)
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "QcMetric.Training API v1");
                options.RoutePrefix = "swagger";
            });
        }

        app.MapGet("/", () => Results.Json(new
        {
            service = "QcMetric.Training API",
            status = "healthy",
            timestamp = DateTime.UtcNow
        })).ExcludeFromDescription();
    }

    // CRITICAL: Global Exception Handling FIRST
    app.UseGlobalExceptionMiddleware();

    // Force HTTPS in production
    if (!app.Environment.IsDevelopment())
    {
        app.UseHttpsRedirection();
    }

    // Enable CORS
    if (app.Environment.IsDevelopment())
    {
        app.UseCors("AllowAll");
    }
    else
    {
        app.UseCors("ConfiguredCors");
    }

    // ⭐ QCMETRIC AUTHENTICATION & AUTHORIZATION MIDDLEWARE
    app.UseQcMetricAuthenticationMiddleware();

    Log.Information("✅ QcMetric Authorization middleware configured");

    // ⭐ DEBUG: Add middleware to log authentication status for each request
    app.Use(async (context, next) =>
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        var isAuthenticated = context.User?.Identity?.IsAuthenticated ?? false;
        var userName = context.User?.Identity?.Name ?? "Anonymous";
        var authHeader = context.Request.Headers["Authorization"].ToString();
        
        logger.LogWarning(
            "🔍 AUTH DEBUG - Path: {Path}, IsAuthenticated: {IsAuthenticated}, User: {User}, HasAuthHeader: {HasAuthHeader}",
            context.Request.Path, 
            isAuthenticated, 
            userName,
            !string.IsNullOrEmpty(authHeader));
        
        await next();
    });

    // Health check endpoints
    app.MapHealthChecks("/health");
    app.MapHealthChecks("/health/ready");
    app.MapHealthChecks("/health/live");

    // Map controllers
    app.MapControllers();

    // ⭐ STEP 10: ENSURE SERILOG CLEANUP ON SHUTDOWN
    AppDomain.CurrentDomain.ProcessExit += (_, _) =>
    {
        Log.Information("🔄 Process is exiting...");
        Log.CloseAndFlush();
    };

    AppDomain.CurrentDomain.UnhandledException += (_, args) =>
    {
        Log.Fatal((Exception)args.ExceptionObject, "💥 Unhandled exception occurred");
        Log.CloseAndFlush();
    };

    try
    {
        Log.Information("🚀 Starting QcMetric.Training API...");
        Log.Information("📋 Environment: {Environment}", app.Environment.EnvironmentName);

        var assemblyVersion = typeof(Program).Assembly.GetName().Version?.ToString() ?? "Unknown";
        var buildDate = System.IO.File.GetLastWriteTimeUtc(typeof(Program).Assembly.Location);

        Log.Information("🆕 Version: {Version}, Build Date: {BuildDate:yyyy-MM-dd HH:mm:ss UTC}",
            assemblyVersion, buildDate);

        Log.Information("✅ QcMetric.Training API is ready to accept connections");
        app.Run();
    }
    catch (Exception ex)
    {
        Log.Fatal(ex, "💥 QcMetric.Training API terminated unexpectedly");
        throw;
    }
    finally
    {
        Log.Information("🔄 Shutting down QcMetric.Training API...");
        Log.CloseAndFlush();
    }
}
catch (Exception ex)
{
    Log.Fatal(ex, "💥 Failed to configure QcMetric.Training API");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
