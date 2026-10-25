"""Static exact-byte seals plus minimal mutated-byte/CRLF negatives; no Git writes.
Usage: check_native_evidence.py REPOSITORY_ROOT DATA_ONLY_ELF OUTPUT_RECEIPT
"""
from pathlib import Path
import hashlib, json, subprocess, sys, tempfile
SEALS = {'docs/item-configuration/native-genre2-script-initial-write/GENRE2_SCRIPT_INITIAL_WRITE_PINS.json': '89d1abae51bd8bdb2081c5dfe304a0dbd146b87f0de0166b48aac2f551398c37', 'docs/item-configuration/native-genre2-script-initial-write/constructor-disassembly.txt': '21d51f8187e0f006a4fdc8e267e02ec83f6c2ca3cd1a0bef98c99bfb6c094a94', 'docs/item-configuration/native-genre2-script-initial-write/helpers-disassembly.txt': '9ac54c223c80caf541d6cad46cefcc575af4cb2e929cacdb580a6c7f6f85bf49', 'docs/item-configuration/native-genre2-script-initial-write/producer-disassembly.txt': 'f0432c7d8c49e854e5b8b0ecfe0058691561c392661efa4a00a4656c92431c6b'}
root,elf,receipt=map(Path,sys.argv[1:]);root=root.absolute()
sha=lambda raw:hashlib.sha256(raw).hexdigest()
def verify(path,raw):
    if sha(raw)!=SEALS[path]:raise ValueError('native-evidence-byte-seal:'+path)
checks=0;outputs=[];negatives=[]
with tempfile.TemporaryDirectory(prefix='genre2-script-native-static-') as tmp:
    output=Path(tmp)
    result=subprocess.run([sys.executable,str(root/'tools/source-item-genre2-script-initial-write-check/pin_source.py'),str(root),str(elf.absolute()),str(output)],capture_output=True,text=True,check=True)
    for path,expected in SEALS.items():
        original=(root/path).read_bytes();generated=(output/Path(path).name).read_bytes()
        verify(path,original);checks+=1
        verify(path,generated);checks+=1
        assert original==generated;checks+=1
        outputs.append(dict(path=path,bytes=len(original),sha256=expected,independentlyRegeneratedExactBytes=True))
        assert b'\r' not in original and b'\n' in original
        for kind,changed in [('changed-first-byte',bytes([original[0]^1])+original[1:]),('LF-to-CRLF',original.replace(b'\n',b'\r\n'))]:
            rejected=False
            try:verify(path,changed)
            except ValueError:rejected=True
            assert rejected;checks+=1
            negatives.append(dict(path=path,fixture=kind,sha256=sha(changed),rejectedByExactSeal=True))
report=dict(status='PASS',checks=checks,sealedTextPaths=list(SEALS),outputs=outputs,negativeFixtures=negatives,
    narrowCheckoutByteProtectionRequired=True,protectionReason='These four newly consumed native evidence documents are exact-byte seals, not whitespace-insensitive JSON or ordinary compiled source.',
    attributesEdited=False,gitExecuted=False,fixtureScope='in-memory byte mutation and LF-to-CRLF substitution only; not a Git checkout simulation',
    originalExecuted=False,luaExecuted=False,readelfAndObjdumpStaticOnly=True)
receipt.parent.mkdir(parents=True,exist_ok=True);receipt.write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps(dict(status='PASS',checks=checks,exactStaticOutputs=len(outputs),negativeFixtures=len(negatives))))
