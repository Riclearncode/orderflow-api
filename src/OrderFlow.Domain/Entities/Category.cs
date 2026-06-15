using OrderFlow.Domain.Common;

namespace OrderFlow.Domain.Entities;

public sealed class Category : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Category()
    {
    }

    public Category(string name, string? description = null)
    {
        Name = Guard.RequiredString(name, nameof(name), 150);
        Description = description?.Trim();
    }

    public void Update(string name, string? description)
    {
        Name = Guard.RequiredString(name, nameof(name), 150);
        Description = description?.Trim();
        MarkUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkUpdated();
    }
}
