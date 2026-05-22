using SaasBusinessPlatform.Domain.Common;

namespace SaasBusinessPlatform.Domain.Identity;

public sealed class ApplicationUser : AuditableEntity
{
    private ApplicationUser()
    {
    }

    private ApplicationUser(Guid organizationId, string email, string displayName)
    {
        OrganizationId = organizationId;
        Email = email;
        DisplayName = displayName;
    }

    public Guid OrganizationId { get; private set; }

    public string Email { get; private set; } = string.Empty;

    public string DisplayName { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public bool EmailVerified { get; private set; }

    public bool IsActive { get; private set; } = true;

    public static ApplicationUser Create(Guid organizationId, string email, string displayName)
    {
        if (organizationId == Guid.Empty)
        {
            throw new ArgumentException("Organization id is required.", nameof(organizationId));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email is required.", nameof(email));
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("Display name is required.", nameof(displayName));
        }

        return new ApplicationUser(organizationId, email.Trim().ToLowerInvariant(), displayName.Trim());
    }

    public void SetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("Password hash is required.", nameof(passwordHash));
        }

        PasswordHash = passwordHash;
        MarkUpdated();
    }
}
