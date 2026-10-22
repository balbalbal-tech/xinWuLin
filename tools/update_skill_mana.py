#!/usr/bin/env python3
"""Regenerate or verify the mana capability artifacts from pinned original GS costs and explicit legacy Host fallbacks.
No source/display/cost values are supplied here. The export is a build-time projection,
not a runtime permission or skill-registration mechanism.
"""
import argparse,subprocess,tempfile
from pathlib import Path
from generate_skill_mana import generate

def main():
    root=Path(__file__).resolve().parents[1]
    p=argparse.ArgumentParser();p.add_argument('--dotnet',default='dotnet');p.add_argument('--check',action='store_true');a=p.parse_args()
    target=root/'config/ordinary-skill-mana.generated.json'
    generated=root/'server/GS/WalkStep/ConfiguredSkillManaDebit.Generated.cs'
    with tempfile.TemporaryDirectory(prefix='skill-mana-export-') as temp:
        snapshot=Path(temp)/'projection.json';report=Path(temp)/'source-report.json'
        project=root/'tests/ExportSkillManaDefinitions/ExportSkillManaDefinitions.csproj'
        subprocess.run([a.dotnet,'build',str(project),'-m:1','--disable-build-servers','-p:UseSharedCompilation=false'],check=True)
        application=project.parent/'bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll'
        subprocess.run([a.dotnet,str(application),str(snapshot),str(report)],check=True)
        raw=snapshot.read_bytes();code=generate(raw)
        if a.check:
            if (root/'config/ordinary-skill-mana-source-report.generated.json').read_bytes()!=report.read_bytes():raise SystemExit('skill_mana_source_report_stale')
            if target.read_bytes()!=raw:raise SystemExit('skill_mana_projection_stale: run tools/update_skill_mana.py')
            if generated.read_text()!=code:raise SystemExit('skill_mana_generated_stale: run tools/update_skill_mana.py')
        else:
            target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes(raw);generated.write_text(code);(root/'config/ordinary-skill-mana-source-report.generated.json').write_bytes(report.read_bytes())
    print('PASS mana projection matches original GS batch and declared legacy fallback' if a.check else 'Updated mana artifacts from original GS batch and declared legacy fallback')
if __name__=='__main__':main()
