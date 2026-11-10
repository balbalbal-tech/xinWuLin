namespace Jianxia2.Client.UI;
// Optional local caption only. Never grants a capability or bypasses Request gates.
public interface INewSourceTaskContinuationDisplay
{
 bool IsContinuation(NewSourceTaskFormSnapshot snapshot);
}
