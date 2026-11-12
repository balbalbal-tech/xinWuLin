"""Read rebuilt PE/PDB without loading CLR; prepare externally pinned scene contract."""
from pathlib import Path
import argparse,hashlib,json
import artifact_parser as p
D=Path(__file__).resolve().parent

def pin(path):return dict(Path=str(path),Bytes=path.stat().st_size,Sha256=hashlib.sha256(path.read_bytes()).hexdigest())
def main():
 ap=argparse.ArgumentParser();ap.add_argument('out',type=Path);a=ap.parse_args();root=a.out.resolve();recipe=json.loads((root/'recipe.json').read_text());spec=json.loads((D/'source-contract.json').read_text());project=root/'project';binary=project/'.godot/mono/temp/bin/Debug';api=Path(recipe['godot'])/'GodotSharp/Api/Debug'
 dll=binary/'Npc1267ReadingScene.dll';pdb=binary/'Npc1267ReadingScene.pdb';pe=p.parse_pe(dll.read_bytes());debug=p.parse_pdb(pdb.read_bytes())
 assert pe['assembly_name']=='Npc1267ReadingScene'and pe['entry_point_token_or_rva']==0
 cv=pe['codeview'][0];assert len(pe['codeview'])==1 and cv['guid']==debug['guid']and cv['stamp']==debug['stamp']and cv['age']==1
 docs={r['name']:r['sha256']for r in debug['documents']};embedded={r['name']:r['sha256']for r in debug['embedded_sources']};assert len(docs)==len(debug['documents'])and docs==embedded
 for row in spec['sources']:assert docs[str(project/row['project_path'])]==row['sha256']
 assert len(docs)==57,'Generated-source closure changed; independently review before running'
 receipt=dict(status='PORTABLE_REBUILD_STATIC_ONLY_NOT_NATIVE_PROOF',dll=pin(dll),pdb=pin(pdb),mvid=pe['mvid'],documents=len(docs),original_sources=16,generated_sources=len(docs)-16)
 receipt_path=root/'portable-compile-receipt.json';assert not receipt_path.exists();receipt_path.write_text(json.dumps(receipt,separators=(',',':'))+'\n')
 modules=[]
 for path,mapped in [(dll,True),(binary/'Jianxia2.Shared.dll',True),(api/'GodotSharp.dll',False),(api/'GodotPlugins.dll',False),(Path(recipe['sdk'])/'shared/Microsoft.NETCore.App/8.0.34/System.Private.CoreLib.dll',False)]:
  meta=p.parse_pe(path.read_bytes());key=meta['assembly_public_key'];token=hashlib.sha1(bytes.fromhex(key)).digest()[-8:][::-1].hex()if key else'null';name=meta['assembly_name'];full=f"{name}, Version={meta['assembly_version']}, Culture={meta['assembly_culture']or'neutral'}, PublicKeyToken={token}"
  resources=[dict(Name=r['logical_name'],Bytes=r['bytes'],Sha256=r['sha256'])for r in meta['manifest_resources']]if mapped else[]
  row=dict(Name=name,FullName=full,Mvid=meta['mvid'],Disk=pin(path),Mode='controlled-deployment-map'if mapped else'actual-location',Resources=resources)
  if name!='Npc1267ReadingScene':
   old=next(m for m in spec['observed_modules']if m['Name']==name);assert all(row[k]==old[k]for k in ['FullName','Mvid','Mode','Resources']);assert {k:v for k,v in row['Disk'].items()if k!='Path'}==old['Disk']
  modules.append(row)
 resource=modules[0]['Resources'];assert len(resource)==1 and resource[0]['Name']=='Npc1267ReadingScene.InputIdentity';assert resource[0]['Sha256']==pin(root/'input-identity.json')['Sha256']
 contract=dict(Version=1,ComponentName='Npc1267ReadingScene',ReceiptPath=str(root/'runtime/loaded-identity.json'),Modules=modules,Assets=[pin(project/'assets/fonts/simhei.ttf'),pin(project/'fixture-data/SourcePages.json')],InputIdentityResource=resource[0]['Name'],InputIdentitySha256=resource[0]['Sha256'],CompileReceiptSha256=pin(receipt_path)['Sha256']);dest=root/'loaded-contract.json';assert not dest.exists();dest.write_text(json.dumps(contract,separators=(',',':'))+'\n');print(pin(dest)['Sha256'])
if __name__=='__main__':main()
