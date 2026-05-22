namespace SaasBusinessPlatform.Application.Common.Interfaces;

public interface ICurrentUserContext
{
    Guid? UserId { get; }

    Guid? OrganizationId { get; }

    string? Email { get; }

    bool IsAuthenticated { get; }
}
