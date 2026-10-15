namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    private sealed partial class Player
    {
        // NEW admission mapping of the actual 4db273 -> aaa058 member init.
        // The earlier constructor aaa044 writes nothing. This does not claim
        // that the enclosing Player reset or any pre-checker visit executed.
        private void ConstructStatus6838Storage()
        {
            // aaa082 reset: owner first, then the three DWORDs, in source order.
            Put64(0x6848,0);
            Put32(0x6838,0);
            Put32(0x683c,0);
            Put32(0x6840,0);
            // aaa07c: bind the same actual owned Player after the complete reset.
            Put64(0x6848,Address);
            // +6844..6847 are padding/unknown, deliberately not initialized.
        }
    }
}
