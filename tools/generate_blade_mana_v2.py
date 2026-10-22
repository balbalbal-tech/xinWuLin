#!/usr/bin/env python3
import json,hashlib
ALLOWED={2359:1038,2360:11027,24:11036,27:11037,25:11040,28:11041,31:11038}
def generate(raw):
 d=json.loads(raw)
 if d.get('schemaVersion')!=2 or d.get('domain')!='seven-blade-root-cost-v2':raise ValueError('mana_v2_schema')
 rows=d['rows'];seen=set();shared=[];tokens=[]
 for r in rows:
  s,v,l,c=(r[k] for k in ('sourceSkillId','displaySkillId','level','manaCost'))
  if any(type(n)is not int for n in (s,v,l,c)) or ALLOWED.get(s)!=v or l!=1 or not 0<c<=1000000 or s in seen:raise ValueError('mana_v2_row')
  old=f'gs{s}-mobile{v}-l1-root-combat-v1'
  if r['legacyDefinitionId']!=old:raise ValueError('mana_v2_identity')
  sha=r['sourceSha256']
  if len(sha)!=64 or any(c not in '0123456789abcdefABCDEF' for c in sha):raise ValueError('mana_v2_sha')
  seen.add(s);shared.append(f'        new({s},{v},1,{c},"{old}"),');tokens.append(f'        new({s},{v},1,{c},true),')
 if seen!=set(ALLOWED):raise ValueError('mana_v2_coverage')
 digest=hashlib.sha256(raw).hexdigest().upper();header='// Generated from pinned original GS Lua. Do not edit.\n'
 shared=header+'namespace Jianxia2.Shared;\npublic static partial class MobileBladeManaV2Contract\n{\n    public const string SourceDigest="'+digest+'";\n    private static readonly Entry[] Entries=[\n'+'\n'.join(shared)+'\n    ];\n}\n'
 tokens=header+'namespace Jianxia2.Server.GS.WalkStep;\npublic sealed partial class ConfiguredSkillManaDebit\n{\n    public const string V2SourceDigest="'+digest+'";\n    private static readonly ConfiguredSkillManaDebit[] V2Rows=[\n'+'\n'.join(tokens)+'\n    ];\n}\n'
 return shared,tokens
