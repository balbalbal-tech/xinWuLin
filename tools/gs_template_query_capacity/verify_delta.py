#!/usr/bin/env python3
"""Additive NEW capacity proof; old manifests remain historical and unmodified."""
import argparse,difflib,importlib.util,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
sp=importlib.util.spec_from_file_location('capacity_prepare',ROOT/'tools/gs_template_query_capacity/prepare_dependencies.py');p=importlib.util.module_from_spec(sp);sp.loader.exec_module(p)
def require(value,why):
    if not value:raise ValueError(why)
def verify(root):
    files=p.collect(root);d={path:(before.decode(),after.decode())for path,before,after in files if path in p.EXPECTED}
    node,registry,query=[d[x]for x in [
      'server/GS/IdentityRegistryNodes/Recovered_IdentityRegistryNodes.cs',
      'server/GS/IdentityRegistry/Recovered_IdentityRegistry.cs',
      'server/GS/NpcTemplateQuery/New_NpcTemplateQueryFragment.cs']]
    for name,(old,new) in [('node',node),('registry',registry)]:
        marker='    private void RequireLive'
        require(old[old.index(marker):]==new[new.index(marker):],name+' live mutations/algorithm/release changed')
    require('public Recovered_IdentityNodeArena(Recovered_IdentityNodeLimits limits) : this(limits, 163840) { }'in node[1],'old arena bound')
    require('=> new(limits, 327680);'in node[1],'new arena bound')
    require('private Recovered_IdentityRegistry(Recovered_IdentityNodeLimits limits) : this(limits, false) { }'in registry[1],'old registry route')
    require('=>new(limits);'in registry[1] and '=> new(limits, true);'in registry[1],'two explicit registry routes')
    require('=> ImportNameRowFragment(confirmedPlainTable, inputForm, limits, 4096);'in query[1],'old template route')
    require('=> ImportNameRowFragment(confirmedPlainTable, inputForm, limits, 8192);'in query[1],'new template route')
    marker='    private string? AllowValueRequest'
    require(query[0][query[0].index(marker):]==query[1][query[1].index(marker):],'query/cleanup/knownness tail changed')
    marker1='    public sealed class Value';marker2='    private readonly Recovered_IdentityRegistry index;'
    require(query[0][query[0].index(marker1):query[0].index(marker2)]==query[1][query[1].index(marker1):query[1].index(marker2)],'held value semantics changed')
    for path,(before,after)in d.items():
        expected=''.join(difflib.unified_diff(before.splitlines(True),after.splitlines(True),fromfile='before/'+path,tofile='after/'+path))
        require((p.E/(Path(path).name+'.diff')).read_text()==expected,'exact diff evidence')
    return dict(changedSources=3,baselineFiles=len(files),oldMaximumKeys=4096,newExplicitMaximumKeys=8192,
      newValueLogicalMaximum=8193*364,newIndexLogicalMaximum=8192*40,
      mutationAndRbAlgorithmBodiesUnchanged=True,originalLimitsClaimed=False)
if __name__=='__main__':
    a=argparse.ArgumentParser();a.add_argument('--dependency-root',type=Path,required=True);args=a.parse_args();print(json.dumps(verify(args.dependency_root),sort_keys=True))
