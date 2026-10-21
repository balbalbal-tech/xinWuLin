#!/usr/bin/env python3
"""Regenerate or verify the mana capability artifacts from compiled Host definitions.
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
        snapshot=Path(temp)/'projection.json'
        project=root/'tests/ExportSkillManaDefinitions/ExportSkillManaDefinitions.csproj'
        subprocess.run([a.dotnet,'build',str(project),'-m:1','--disable-build-servers','-p:UseSharedCompilation=false'],check=True)
        application=project.parent/'bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll'
        subprocess.run([a.dotnet,str(application),str(snapshot)],check=True)
        raw=snapshot.read_bytes();code=generate(raw)
        if a.check:
            if target.read_bytes()!=raw:raise SystemExit('skill_mana_projection_stale: run tools/update_skill_mana.py')
            if generated.read_text()!=code:raise SystemExit('skill_mana_generated_stale: run tools/update_skill_mana.py')
        else:
            target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes(raw);generated.write_text(code)
    print('PASS mana build projection matches Host definitions' if a.check else 'Updated mana artifacts from Host definitions')
if __name__=='__main__':main()
