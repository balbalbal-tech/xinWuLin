#!/usr/bin/env python3
"""Verify only the two fixed factories were added, and exercise both patch directions."""
import difflib
import json
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path
sys.dont_write_bytecode=True
from check_whitelist import ROOT,EVIDENCE,BASE,SHARED,BEFORE,BEFORE_SHA,safe_path,sha,require
ADDITIONS=[
 '    /// <summary>Fixed abf088 closure: complete null/null/self/self initialization.</summary>\n    public static Recovered_FreshCircularHeader Recovered_ConstructAtAbf088() => new(0xabf088);\n',
 '    /// <summary>Fixed 988a88 closure: exactly three witnessed null pointer words.</summary>\n    public static Recovered_FreshVectorHeader Recovered_ConstructAt988a88() => new(0x988a88);\n']


def verify(root,apply_patch=True):
    root=root.resolve();m=json.loads(safe_path(root,EVIDENCE+'/shared-delta.json').read_text());rows=m['changedFiles']
    require(m['schemaVersion']==1 and m['baseCommit']==BASE,'exact shared delta schema/base')
    require(len(rows)==1,'one shared delta');row=rows[0]
    require(row['path']==SHARED and row['beforePath']==BEFORE and row['oldSha256']==BEFORE_SHA,'exact shared path/before')
    old=safe_path(root,BEFORE);new=safe_path(root,SHARED)
    require(sha(old)==BEFORE_SHA and sha(new)==row['newSha256'],'before/current hash')
    stripped=new.read_text()
    for addition in ADDITIONS:
        require(stripped.count(addition)==1,'one exact fixed factory addition');stripped=stripped.replace(addition,'',1)
    require(stripped==old.read_text(),'shared edit exceeds two additive fixed factories')
    expected=''.join(difflib.unified_diff(old.read_text().splitlines(True),new.read_text().splitlines(True),fromfile='a/'+SHARED,tofile='b/'+SHARED))
    patch=safe_path(root,EVIDENCE+'/shared.patch');require(patch.read_text()==expected,'exact reversible unified diff')
    if apply_patch:
        (root/'runtime').mkdir(exist_ok=True)
        with tempfile.TemporaryDirectory(prefix='shared-delta-',dir=root/'runtime') as temp:
            folder=Path(temp);target=folder/SHARED;target.parent.mkdir(parents=True);shutil.copyfile(old,target)
            for reverse,digest in [(False,row['newSha256']),(True,BEFORE_SHA)]:
                subprocess.run(['patch','--batch','--fuzz=0','-p1',*(['-R'] if reverse else []),'--input',str(patch)],cwd=folder,capture_output=True,text=True,check=True)
                require(sha(target)==digest,'exact forward/reverse output')
    return rows


if __name__=='__main__':
    verify(ROOT);print('PASS: exactly two fixed factory additions in one shared file; exact archived before and forward/reverse patch')
