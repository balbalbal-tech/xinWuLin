"""Closed existing execution capabilities; configuration cannot name C# constructors."""
import json,hashlib
CAPABILITIES={'bawang-primary':(107,11793,'gs107-mobile11793-l1-root-primary-recovery-v3','MobileBawangRootContract.Definition'),'liuhe-primary':(110,11798,'gs110-mobile11798-l1-root-primary-recovery-v1','MobileLiuheRootContract.Definition')}
def generate(raw):
 j=json.loads(raw)
 if j['schemaVersion']!=1 or j['domain']!='ordinary-glove-pair-cost-v3' or j['domainVersion']!=3:raise ValueError('cost_domain_schema')
 rows=j['rows'];seen=set();shared=[];tokens=[]
 for r in rows:
  cap=r['capability']
  if cap not in CAPABILITIES or cap in seen:raise ValueError('cost_domain_capability')
  seen.add(cap);source,display,legacy,factory=CAPABILITIES[cap]
  if (r['sourceSkillId'],r['displaySkillId'],r['legacyDefinitionId'],r['level'])!=(source,display,legacy,1):raise ValueError('cost_domain_identity')
  cost=r['manaCost']
  if type(cost)!=int or not 1<=cost<=1000000:raise ValueError('cost_domain_cost')
  sha=r['sourceSha256']
  if len(sha)!=64 or any(c not in '0123456789abcdefABCDEF' for c in sha):raise ValueError('cost_domain_source_digest')
  shared.append(f'        new("{j["domain"]}",3,{source},{display},1,{cost},"{legacy}",{factory}),')
  tokens.append(f'        new("{j["domain"]}",DomainSourceDigest,new({source},{display},1,{cost},true)),')
 if seen!=set(CAPABILITIES):raise ValueError('cost_domain_coverage')
 digest=hashlib.sha256(raw).hexdigest().upper()
 return ('namespace Jianxia2.Shared;\npublic static partial class MobileSkillCostDomains\n{\n    public const string SourceDigest="'+digest+'";\n    private static readonly Entry[] Entries=\n    [\n'+'\n'.join(shared)+'\n    ];\n}\n', 'namespace Jianxia2.Server.GS.WalkStep;\npublic sealed partial class ConfiguredSkillManaDebit\n{\n    public const string DomainSourceDigest="'+digest+'";\n    private static readonly DomainDebitEntry[] DomainEntries=\n    [\n'+'\n'.join(tokens)+'\n    ];\n}\n')
