namespace DannyGoodacre.InviteOnly.Data;

internal interface IIdentityContextAccessor
{
    InviteOnlyContext Context { get; }
}

internal sealed class IdentityContextAccessor<TContext>(TContext context) : IIdentityContextAccessor
    where TContext : InviteOnlyContext
{
    public InviteOnlyContext Context => context;
}
