#!/usr/bin/env python3
"""Emit one source-backed acceptance plan; does not enter/register a map."""
import argparse,json,sys
from pathlib import Path
import acceptance_catalog as a

def plan(map_id):
 if type(map_id) is not int or map_id<1:raise a.Rejected('positive_integer_map_id_required')
 d=a.build_catalog();rows=[r for r in d['maps'] if r['clientMapId']==map_id]
 if len(rows)!=1:raise a.Rejected('map_not_in_pinned_map_info; no synthetic alias or NPC injection')
 return dict(profile='NEW-map-population-task-acceptance-plan-v1',sourceContextCommit=d['sourceContextCommit'],map=rows[0],npcs=[r for r in d['npcs'] if r['clientMapId']==map_id],taskRoleBindings=[r for r in d['questRoleBindings'] if r['clientMapId']==map_id],executionChecks=d['requiredExecutionChecks'],engineStarted=False,mapRegistered=False,saveChanged=False,taskInteractionTested=False)
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--audit-workspace',type=Path,default=a.ROOT.parent);p.add_argument('map_id',type=int);args=p.parse_args();a.WORKSPACE=args.audit_workspace.absolute()
 try:print(json.dumps(plan(args.map_id),ensure_ascii=False,indent=2));return 0
 except (ValueError,OSError) as e:print(json.dumps({'status':'FAIL','reason':str(e)}),file=sys.stderr);return 2
if __name__=='__main__':sys.exit(main())
