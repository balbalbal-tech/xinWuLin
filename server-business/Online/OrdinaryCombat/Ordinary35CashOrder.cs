namespace Jianxia2.BusinessHost.OrdinaryCombat;

// Pure merge of already authenticated producer receipts on the same actor clock.
// Authentication/bijection and source hashes remain the caller's responsibility.
internal readonly record struct Ordinary35CashChange(long BeforeRevision,long AfterRevision,long Before,long After);
internal static class Ordinary35CashOrder
{
    internal static void Require(IEnumerable<Ordinary35CashChange> changes,long anchorRevision,long anchorCash,long actorRevision,long actualCash)
    {
        if(anchorRevision<1||anchorCash<0||actorRevision<anchorRevision||actualCash<0)
            throw new InvalidDataException("ordinary35_cash_order_domain");
        long revision=anchorRevision,cash=anchorCash;
        foreach(var e in changes.OrderBy(e=>e.AfterRevision))
        {
            if(e.BeforeRevision<revision||e.AfterRevision!=checked(e.BeforeRevision+1)||e.AfterRevision>actorRevision||e.Before!=cash||e.After<0)
                throw new InvalidDataException("ordinary35_cash_ordered_tail");
            revision=e.AfterRevision;cash=e.After;
        }
        if(cash!=actualCash)throw new InvalidDataException("ordinary35_cash_balance");
    }
}
