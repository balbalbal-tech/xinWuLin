"""Exact current-source compatibility, not execution of Portal scenarios."""
from pathlib import Path
import argparse, hashlib, json

def verify(repo, portal, record):
    sha=lambda b:hashlib.sha256(b).hexdigest()
    raw=(portal/'SOURCE-BINDINGS.json').read_bytes()
    assert sha(raw)==record['portal_bindings_sha256'], 'historical bindings changed'
    old=json.loads(raw)
    fixture=(portal/'ControlledPortal.cs').read_bytes()
    assert sha(fixture)==record['portal_fixture_sha256'], 'historical fixture changed'
    main=(repo/record['main_repo_path']).read_bytes()
    assert sha(main)==record['current_main_sha256'], 'current Main identity mismatch'
    text=main.decode('utf-8'); snapshot=fixture.decode('utf-8')
    assert old['main_sha256']==record['historical_main_sha256'] and old['ref']==record['historical_ref']
    assert set(record['slices'])=={'tick','cancel'}
    for key, row in record['slices'].items():
        historical=old[key]
        assert row['historical_char_start']==historical['char_start'] and row['historical_char_end']==historical['char_end']
        body=text[row['char_start']:row['char_end']]
        assert sha(body.encode())==row['sha256']==historical['sha256'], key+' body changed'
        assert snapshot.count(body)==1, key+' not unique in historical snapshot'
    condition=record['input_condition']
    assert condition==old['input_condition'] and sha(condition.encode())==record['input_condition_sha256']
    assert text.count(condition)==1, 'Escape condition changed'
    return {'source_compatible':True,'sdk_executed':False,'current_main_sha256':record['current_main_sha256'],'historical_main_sha256':record['historical_main_sha256'],'slices':record['slices'],'escape_condition_unchanged':True}

if __name__=='__main__':
    here=Path(__file__).resolve().parent
    ap=argparse.ArgumentParser();ap.add_argument('--repo',type=Path,default=here.parent.parent);ap.add_argument('--portal-tests',type=Path)
    args=ap.parse_args()
    print(json.dumps(verify(args.repo,args.portal_tests or args.repo/'tests/PortalCancelChecks',json.loads((here/'portal-current-slices.json').read_text())),ensure_ascii=False,indent=2))
