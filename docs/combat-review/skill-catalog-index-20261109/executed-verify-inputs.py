from pathlib import Path
import hashlib,json
s=Path(__file__).resolve().parent;r=s.parent/'xinwulin-clean-clone-20261108';d=json.loads((s/'input-pins.json').read_text());n=0
for category in ('inputs','shared','originals','candidate'):
 for name,expected in d[category].items():
  p=s/'candidate'/name if category=='candidate' else r/name if category=='originals' else Path(name)
  assert hashlib.sha256(p.read_bytes()).hexdigest()==expected, f'changed_input:{p}'
  n+=1
print(f'Pinned inputs exact: {n}')
