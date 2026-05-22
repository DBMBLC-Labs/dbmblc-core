using SaasBusinessPlatform.Domain.Common;

namespace SaasBusinessPlatform.Domain.Tenancy;

public sealed class Organization : AuditableEntity
{
    private Organization()
    {
    }

    private Organization(string name, string slug)
    {
        Name = name;
        Slug = slug;
    }

    public string Name { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public bool IsActive { get; private set; } = true;

    public static Organization Create(string name, string slug)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Organization name is required.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(slug))
        {
            throw new ArgumentException("Organization slug is required.", nameof(slug));
        }

        return new Organization(name.Trim(), slug.Trim().ToLowerInvariant());
    }
}
