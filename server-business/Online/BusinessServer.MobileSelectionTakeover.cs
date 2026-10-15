namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // Capacity stays one. Only the exact existing owner of this account/character
    // can be replaced by Select's established same-gate Unselect(old) path.
    // This preflight grants no lease and does not retire any state itself.
    private bool BlocksMobileSelectionTakeover(Peer incoming,Peer existing,uint character)
    {
        if(ReferenceEquals(incoming,existing)||existing.MobileWorld is not{Runtime:{} runtime} scope)return false;
        return incoming.Account is null||existing.Account!=incoming.Account||existing.Character!=character||
            scope.Character!=character||runtime.Input.AccountId!=incoming.Account||
            runtime.Input.CharacterId!=character.ToString(System.Globalization.CultureInfo.InvariantCulture)||
            !_selected.TryGetValue(character,out long owner)||owner!=existing.Id;
    }
}
