using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// Explicitly artificial UI/test vectors. These are not original stock, merchant
// IDs, prices, ownership, inventory, or a network fixture.
public static class OriginalShopUiFixture
{
    public const uint UiType = uint.MaxValue;
    public static ShopPresentationCatalog Create(int count = 36) =>
        ShopPresentationCatalog.SyntheticUiFixture("SYNTHETIC UI · ORIGINAL SHOP LAYOUT PROBE",
            Enumerable.Range(1, count).Select(i => new ShopDisplayRow((uint)i, UiType, (uint)(count - i),
                (uint)i, i == 1 ? 10u : 1u, 11, 12345, 0, 0, i == 1 ? 99u : 1u, 2,
                "界面测试 " + i.ToString("D2"), i % 2 == 0 ? "UI_Item:food_001a0" : "UI_Item:wea_bla_003a0")));
}
