namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewMobileRuntimeRegistry
{
    // Exact amount comes only from the generated capability. Registry, connection,
    // revision and durable-before-apply fencing retain the legacy behavior.
    public MetricManaPreparation PrepareConfiguredSkillMana(NewMobileRuntimeHandle handle,
        long revision,int mp,int maxMp,ConfiguredSkillManaDebit debit)
    {
        ArgumentNullException.ThrowIfNull(debit);debit.Validate();
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("metric_mana_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareConfiguredSkillMana(revision,mp,maxMp,debit));
        }
    }
}
