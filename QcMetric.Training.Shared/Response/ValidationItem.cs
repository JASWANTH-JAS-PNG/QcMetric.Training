namespace QcMetric.Training.Shared.Response;

/// <summary>
/// Represents a validation error or message item containing a name and description.
/// </summary>
public class ValidationItem
{
    /// <summary>
    /// Gets or sets the name or identifier of the validation item.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the description or message text for the validation item.
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationItem"/> class.
    /// </summary>
    /// <param name="name">The name or identifier of the validation item.</param>
    /// <param name="description">The description or message text for the validation item.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="name"/> or <paramref name="description"/> is null.
    /// </exception>
    public ValidationItem(string name, string description)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? throw new ArgumentNullException(nameof(description));
    }
}
