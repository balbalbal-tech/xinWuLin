using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessHost.StarterStory;

// Opt-in local composition, not a registered account, lobby or network route.
// Trusted host configuration supplies the credential digest and owns the actual
// already-opened root session. No client may choose either input or a root path.
internal sealed class GsAuthenticatedReadGate : IDisposable
{
 internal sealed class Authentication { internal Authentication(){} }
 internal sealed class Selection { internal Selection(){} }
 readonly object gate=new();readonly GsFreshReadSession session;readonly byte[] digest;
 Authentication? current;Selection? selection;Stream? transport;bool selected,closed;
 internal GsAuthenticatedReadGate(GsFreshReadSession session,string credentialSha256)
 {
  ArgumentNullException.ThrowIfNull(session);
  if(credentialSha256 is null||credentialSha256.Length!=64||credentialSha256.Any(c=>!char.IsAsciiHexDigitLower(c)))throw Bad("credential_digest");
  digest=Convert.FromHexString(credentialSha256);this.session=session;
  _=session.Describe();
 }
 internal Authentication Authenticate(string credential,Stream actualTransport)
 {
  lock(gate)
  {
   Ready();
   // Even a failed new authentication retires every previous local capability.
   current=null;selection=null;transport=null;selected=false;
   if(credential is null||credential.Length!=64||credential.Any(c=>!char.IsAsciiHexDigitLower(c))||actualTransport is null||!actualTransport.CanRead||!actualTransport.CanWrite)throw Bad("authentication");
   var actual=SHA256.HashData(Encoding.ASCII.GetBytes(credential));
   bool matches=CryptographicOperations.FixedTimeEquals(actual,digest);CryptographicOperations.ZeroMemory(actual);
   if(!matches)throw Bad("authentication");
   _=session.Describe();transport=actualTransport;return current=new();
  }
 }
 internal Selection Select(Authentication owner,Stream actualTransport,string characterId,string rootSha256)
 {
  lock(gate)
  {
   Owner(owner,actualTransport);
   if(selected)throw Bad("selection_consumed");
   var d=session.Describe();if(characterId!=d.CharacterId||rootSha256!=d.RootSha256)throw Bad("root_identity");
   selected=true;return selection=new();
  }
 }
 internal byte[] Query(Selection proof,Stream actualTransport,ReadOnlySpan<byte> request)
 {
  lock(gate)
  {
   RequireSelection(proof,actualTransport);
   return session.Query(request);
  }
 }
 internal void ValidateSelection(Selection proof,Stream actualTransport)
 {lock(gate){RequireSelection(proof,actualTransport);_=session.Describe();}}
 void RequireSelection(Selection proof,Stream actualTransport)
 {Ready();if(current is null||selection is null||!ReferenceEquals(selection,proof)||!ReferenceEquals(transport,actualTransport)||!actualTransport.CanRead||!actualTransport.CanWrite)throw Bad("selection_scope");}
 void Owner(Authentication owner,Stream actualTransport)
 {Ready();if(current is null||!ReferenceEquals(current,owner)||!ReferenceEquals(transport,actualTransport)||!actualTransport.CanRead||!actualTransport.CanWrite)throw Bad("owner_scope");}
 void Ready(){ObjectDisposedException.ThrowIf(closed,this);}
 public void Dispose(){lock(gate){if(closed)return;session.Dispose();current=null;selection=null;transport=null;CryptographicOperations.ZeroMemory(digest);closed=true;}}
 static InvalidDataException Bad(string reason)=>new("gs_read_gate_"+reason);
}
