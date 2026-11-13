"""Read-only source binding and saved-evidence check. Does not execute C# or inspect absent PE/PDB."""
import hashlib,json
from pathlib import Path
T=Path(__file__).resolve().parent
R=T.parents[1]
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 data=json.loads((T/'RECORDED.json').read_text())
 for row in data['compiled_sources']:
  p=R/row['path'];assert p.stat().st_size==row['bytes'] and sha(p)==row['sha256'],str(p)
 main=(R/'client/Business/New_ConfiguredWorldMain.cs').read_text()
 start=main.index('    private void OpenNpc(uint id)');end=main.index('    private void ReadNpc(',start)
 assert (T/'OpenMethod.cs').read_text()=='namespace Jianxia2.Client.Business;\npublic partial class NewConfiguredWorldMain\n{\n'+main[start:end]+'}\n'
 for rel,row in data['logs'].items():
  p=R/rel;assert p.stat().st_size==row['bytes'] and sha(p)==row['sha256']
 assert (T/'checks.log').read_text()==data['oracle']
 assert data['status_recorded']=='ACCEPTED' and len(data['stages'])==2
 assert all(x['exit_code']==0 and x['group_closed'] and x['leader_reaped'] and x['nonleader_group_empty_samples']==3 for x in data['stages'])
 print('PASS saved Open3 source/log binding; no runtime/native/PE revalidation')
if __name__=='__main__':main()
