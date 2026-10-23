"""Static direct-link audit; not MSBuild evaluation or a build result."""
import argparse
import json
from pathlib import Path
import xml.etree.ElementTree as ET

DEPENDENTS={'TumoSourceConfig.cs','RootWeaponSourceConfig.cs','ConfiguredSkillResourceCost.cs'}


def audit(root):
    rows=[]
    for project in sorted((root/'tests').rglob('*.csproj')):
        xml=ET.parse(project).getroot()
        links=[e.get('Include','').replace('\\','/') for e in xml.iter('Compile')]
        direct=sorted({p.rsplit('/',1)[-1] for p in links}&DEPENDENTS)
        unresolved=[p for p in links if any(x in p for x in ['*','?','$('])]
        reader=any(p.endswith('/OriginalManaBatch.cs') or p=='OriginalManaBatch.cs' for p in links)
        imports=[e.get('Project','').replace('\\','/') for e in xml.iter('Import')]
        wired=any(p.endswith('Shared.SourceSkillConfiguration.targets') and (project.parent/p).is_file() for p in imports)
        if direct or reader or unresolved:
            rows.append(dict(project=str(project.relative_to(root)),directConsumers=direct,readerDirect=reader,
                             sharedImportPresent=wired,unresolvedCompileExpressions=unresolved,
                             status='needs-import' if direct and not wired else 'needs-msbuild-evaluation' if unresolved else 'static-wiring-present' if direct else 'reader-only-no-catalogue-dependency'))
    return rows


if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('root',type=Path);args=parser.parse_args()
    rows=audit(args.root.resolve());print(json.dumps(rows,ensure_ascii=False,indent=2))
    raise SystemExit(1 if any(r['status']=='needs-import' for r in rows) else 0)
