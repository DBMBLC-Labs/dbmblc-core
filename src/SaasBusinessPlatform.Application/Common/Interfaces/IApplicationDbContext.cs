using Microsoft.EntityFrameworkCore;
using SaasBusinessPlatform.Domain.Identity;
using SaasBusinessPlatform.Domain.Tenancy;

namespace SaasBusinessPlatform.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Organization> Organizations { get; }

    DbSet<ApplicationUser> Users { get; }

    DbSet<RefreshToken> RefreshTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
