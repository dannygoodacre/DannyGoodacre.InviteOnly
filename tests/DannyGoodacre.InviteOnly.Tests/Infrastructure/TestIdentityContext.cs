using Microsoft.EntityFrameworkCore;

namespace DannyGoodacre.InviteOnly.Tests.Infrastructure;

public sealed class TestIdentityContext(DbContextOptions<TestIdentityContext> options) : InviteOnlyContext(options)
{
    public DbSet<GameRecord> GameRecords => Set<GameRecord>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<GameRecord>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(record => record.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class GameRecord
{
    public Guid Id { get; init; }

    public Guid UserId { get; init; }
}
