using DannyGoodacre.InviteOnly.Data;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DannyGoodacre.InviteOnly;

/// <summary>
/// The base class for the application's <see cref="DbContext"/>. It holds the Identity tables, the invite code, and
/// a table for Data Protection keys, so the application's migrations include all of them.
/// </summary>
public abstract class InviteOnlyContext(DbContextOptions options)
    : IdentityDbContext<User, Role, Guid>(options), IDataProtectionKeyContext
{
    /// <summary>
    /// The Data Protection keys, so they survive restarts and are shared between instances.
    /// </summary>
    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<InviteCode>(inviteCode =>
        {
            inviteCode.ToTable("InviteCodes");
            inviteCode.Property(code => code.Id).ValueGeneratedNever();
        });
    }
}
