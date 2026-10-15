namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    private sealed partial class Player
    {
        // Actual 4D9128 -> 5100AC(P+5B20) -> 510110(this,0) stores.
        // Admission only: the transfer lease constructor preserves these bytes.
        private void ConstructCompanionStorage()
        {
            Put8(0x5b2d,0); // 510120
            Put8(0x5b2e,1); // 510128
            Put32(0x5b24,0); // 510130
            Put32(0x5b20,0); // 51013B
            Put32(0x5b28,0); // 510145
            Put8(0x5b2c,0xff); // 510150: actual no-companion sentinel
            Put64(0x5b30,0); // 51015C, argument supplied by 5100BC
            Put8(0x5b38,0); // 5100CD
            Put32(0x5b3c,0); // 5100D5
            // +5B2F and +5B39..5B3B remain unknown padding.
        }
    }
}
