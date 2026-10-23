from pathlib import Path
import hashlib,json,sys
r=Path(sys.argv[1]).resolve();t=Path(__file__).resolve().parent
p=r/'client/Networking/MobileBootstrap/MobileBootstrapClient.cs';s=p.read_text()
methods=[]
for signature in ['    private void QueueMovement(', '    private async Task SendMovementAfter(']:
 start=s.index(signature);brace=s.index('{',start);depth=1;end=brace+1
 while depth:
  if s[end]=='{':depth+=1
  if s[end]=='}':depth-=1
  end+=1
 methods.append(s[start:end]+'\n')
result='#if CANDIDATE\nusing MobilePacket=Jianxia2.MobileWorldProtocol.Packet;\nnamespace Jianxia2.Client.Networking.MobileBootstrap;\npublic sealed partial class MobileBootstrapClient\n{\n'+''.join(methods)+'}\n#endif\n'
p=t/'ExtractedMovementMethods.cs'
if True:
 assert p.read_text()==result,'extracted production methods changed'
else:p.write_text(result)
receipt=json.dumps({'sourceSha256':hashlib.sha256(s.encode()).hexdigest(),'outputSha256':hashlib.sha256(result.encode()).hexdigest(),'methodSha256':[hashlib.sha256(x.encode()).hexdigest() for x in methods]},indent=2)+'\n'
if True:
 assert (t/'EXTRACTION.json').read_text()==receipt,'extraction hashes changed'
 print('verbatim production method extraction PASS')
else:(t/'EXTRACTION.json').write_text(receipt)
