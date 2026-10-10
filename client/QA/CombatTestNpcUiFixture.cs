using Jianxia2.Client.UI;
namespace Jianxia2.Client.QA;
public partial class CombatTestNpcUiFixture : GameUi
{
    public CombatTestNpcUiFixture(){WantedEnvelopeProbeOnly=true;}
    public override void _Ready()=>PrepareCombatTestNpcUiFixture();
}
