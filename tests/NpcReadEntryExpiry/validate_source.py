"""Source contract verification only; does not execute C# or Main."""
from pathlib import Path
import argparse,hashlib,json

def verify(repo,here):
    contract=json.loads((here/'source-contract.json').read_text());binding=contract['source_bindings']
    sha=lambda b:hashlib.sha256(b).hexdigest()
    for row in contract['fixture_sources']:
        raw=(here/row['path']).read_bytes()
        assert len(raw)==row['bytes'] and sha(raw)==row['sha256'], 'fixture changed: '+row['path']
    main=(repo/contract['main_repo_path']).read_bytes()
    assert sha(main)==binding['main_after_sha256'], 'Main identity mismatch'
    prefix=main.decode()[binding['prefix_start']:binding['prefix_end']]
    assert sha(prefix.encode())==binding['prefix_sha256'], 'entry prefix changed'
    assert (here/'MainReadEntrySlice.cs').read_text().count(prefix)==1, 'entry prefix not unique in fixture'
    for fixture,production in contract['production_snapshots'].items():
        assert (here/fixture).read_bytes()==(repo/production).read_bytes(), 'production source mismatch: '+fixture
    return dict(status='SOURCE_CONTRACT_ACCEPTED',csharp_executed=False,main_executed=False,fixture_sources=len(contract['fixture_sources']),exact_entry_prefix_sha256=binding['prefix_sha256'])

if __name__=='__main__':
    here=Path(__file__).resolve().parent
    ap=argparse.ArgumentParser();ap.add_argument('--repo',type=Path,default=here.parent.parent)
    print(json.dumps(verify(ap.parse_args().repo,here),indent=2))
