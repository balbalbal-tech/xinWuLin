"""Read only approved published tree metadata; scan each unique C# blob once."""
import json,pathlib,subprocess
snapshot=json.loads(pathlib.Path('/workspace/scratch/82170c2f696a/map-entry-reachability-audit-20261108/docs/ordinary-skill-entry-audit-20261108/published-heads.json').read_text())
paths=['components','server','server-business/Online','docs/reverse/gs-ai']
blobs={}
for item in snapshot['heads']:
 tree=subprocess.check_output(['git','ls-tree','-r',item['commit'],'--',*paths],text=True)
 for line in tree.splitlines():
  header,path=line.split('\t',1)
  if path.endswith('.cs'):blobs.setdefault(header.split()[2],set()).add(path)
p=subprocess.Popen(['git','cat-file','--batch'],stdin=subprocess.PIPE,stdout=subprocess.PIPE)
hits=[]
for blob,names in blobs.items():
 p.stdin.write((blob+'\n').encode());p.stdin.flush()
 header=p.stdout.readline().decode().split();body=p.stdout.read(int(header[2]));assert p.stdout.read(1)==b'\n'
 if any(k in body.lower() for k in [b'6a143c',b'6a14ab',b'6a1631']):hits.append({'blob':blob,'paths':sorted(names)})
p.stdin.close();p.wait();assert p.returncode==0
print(json.dumps({'heads':len(snapshot['heads']),'excluded':snapshot['excluded_without_reading'],'paths':paths,'uniqueCSharpBlobs':len(blobs),'addressHits':hits,'scope':'Published snapshot only, known component/server/GS audit source locations; no unpublished work or arbitrary renamed equivalent claim.'},indent=2))
