namespace Jianxia2.Client.UI;

// NEW layered Escape intent; no authority or item action is dispatched here.
internal sealed class StarterBagEscapeGate
{
    internal enum Decision { Pass, Consume, CloseDetails }
    private bool held;
    internal void Reset()=>held=false;
    internal Decision Observe(bool pressed,bool echo,bool currentBag,bool currentDetails)
    {
        if(!pressed){held=false;return Decision.Pass;}
        if(!echo)held=false;
        if(!currentBag)return Decision.Pass;
        if(held)return Decision.Consume;
        if(!currentDetails)return Decision.Pass;
        held=true;return Decision.CloseDetails;
    }
}
