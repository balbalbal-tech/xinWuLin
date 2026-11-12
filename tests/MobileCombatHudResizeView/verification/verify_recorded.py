"""Validate this recorded publication projection only; no SDK/engine or process launch."""
import json,hashlib,runpy
from pathlib import Path
T=Path(__file__).resolve().parents[1]
D=T.parents[1]/'docs/qa/mobile-combat-hud-resize-20261112'
def main():
    identity=json.loads((D/'EVIDENCE-IDENTITIES.json').read_text())
    for f in identity['files']:
        p=T.parents[1]/f['published_path'];b=p.read_bytes()
        assert len(b)==f['published_bytes']and hashlib.sha256(b).hexdigest()==f['published_sha256']
    x=runpy.run_path(str(T/'verification/strict_logs.py'));contract=json.loads((T/'recovery/loaded-contract.recorded.json').read_text())
    logs=x['dual_logs']((D/'native-stdout.log').read_bytes(),(D/'native-engine.log').read_bytes(),json.loads((T/'verification/LOG-CONTRACT.json').read_text()))
    report=x['loads']((D/'BUSINESS-RESULT.json').read_text());result=runpy.run_path(str(T/'verification/resize_report.py'))['validate'](report,logs['records'],contract)
    loaded=x['loads']((D/'LOADED-IDENTITY.json').read_text());assert len(loaded['assemblies'])==9
    for a,b in zip(loaded['assemblies'],contract['assemblies']):
        assert a['name']==b['name']and a['FullName']==b['full_name']and a['mvid']==b['mvid']and a['deploymentSha256']==b['sha256']and a['bytes']==b['bytes']and a['deploymentPath']==b['path']
    terminal=json.loads((D/'TERMINAL-DEFECT.json').read_text());summary=json.loads((D/'RESULT.json').read_text());recovery=json.loads((D/'READONLY-ACCEPTANCE.json').read_text())
    assert terminal['actual_engine_exit']==0 and terminal['actual_supervisor_exit']==1 and not terminal['original_overall_success']
    assert terminal['separate_readonly_reader_exit']==0 and recovery['original_guard_exit']==1 and not recovery['original_attempt_overall_success']
    assert summary['cases']==2 and summary['business_checks']==14 and summary['mouse_pairs']==4 and not summary['old_fixed_size_3_16_3_counted']
    print(json.dumps(dict(status='PUBLISHED_PROJECTION_AND_RECORDED_LOG_REPORT_VERIFIED',result=result,original_guard_exit=1,separate_historical_reader_exit=0,new_native_run=False)))
if __name__=='__main__':main()
