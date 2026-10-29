namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Only implemented by concrete current manual-level combat owners. No journal/lease getters.
internal interface INewConfiguredInventoryReaderFactory
{
 NewConfiguredInventoryReadAdapter CreateInventoryReader(object expectedHostGate,Func<NewConfiguredInventoryOwner> currentOwner);
}
