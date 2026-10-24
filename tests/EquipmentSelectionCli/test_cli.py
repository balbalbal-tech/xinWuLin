#!/usr/bin/env python3
"""Black-box Linux CLI checks. Creates only a new private temporary test directory."""
import argparse, concurrent.futures, hashlib, json, os, pathlib, stat, subprocess, tempfile

def main():
    p=argparse.ArgumentParser();p.add_argument('--dotnet',required=True);p.add_argument('--cli',required=True);p.add_argument('--source-root',required=True);p.add_argument('--scratch-parent',required=True);p.add_argument('--report',required=True);a=p.parse_args()
    root=pathlib.Path(a.source_root).resolve();work=pathlib.Path(tempfile.mkdtemp(prefix='equipment-cli-',dir=pathlib.Path(a.scratch_parent).resolve()));checks=[]
    cmd=[str(pathlib.Path(a.dotnet).resolve()),str(pathlib.Path(a.cli).resolve())]
    def run(*args):return subprocess.run(cmd+list(map(str,args)),capture_output=True,text=True,timeout=90)
    def check(ok,label):
        if not ok:raise AssertionError(label)
        checks.append(label)
    def generate(out,tuples='0/5/29,0/14/10001',source=root):return run('generate','--source-root',source,'--output',out,'--revision','7','--tuples',tuples)
    def denied(out,tuples,label):
        r=generate(out,tuples);check(r.returncode!=0 and not out.exists(),label)
    baseline=(root/'configured-equipment.v1.json').read_bytes()
    output=work/'selection.json';r=generate(output);check(r.returncode==0,'generate mixed mapped/unmapped: '+r.stderr)
    data=json.loads(output.read_bytes());check(len(data['entries'])==2,'two requested tuples only')
    check(data['entries'][0]['profile']=='static-base-weapon-v1','known model never downgraded')
    check(data['entries'][1]['profile']=='static-base-weapon-unmapped-v1','only model_unproven fallback')
    raw=(root/'original/settings/item/weapon.txt').read_bytes();lines=raw.split(b'\r\n')
    for e in data['entries']:
        row=lines[e['physicalLine']-1]
        check(e['sourceCells']==row.decode('gb18030').split('\t') and len(e['sourceCells'])==30,'exact30 source columns '+str(e['particular']))
        check(e['rawRowSha256']==hashlib.sha256(row).hexdigest() and e['sourceSha256']==hashlib.sha256(raw).hexdigest(),'exact source/row SHA '+str(e['particular']))
    r=run('verify','--source-root',root,'--selection',output);check(r.returncode==0 and json.loads(r.stdout)['count']==2,'separate process formal consumer')
    check(stat.S_IMODE(output.stat().st_mode)==0o600,'new artifact private0600')
    single=work/'single.json';r=generate(single,'0/14/10001');check(r.returncode==0 and len(json.loads(single.read_bytes())['entries'])==1,'one-tuple minimum generates')
    current=json.loads(baseline);current_tuples=','.join('/'.join(str(e[k]) for k in ('genre','detail','particular')) for e in current['entries'])
    full=work/'full-current-selection.json';r=generate(full,current_tuples);check(r.returncode==0,'full current selection generated through shared derivation')
    r=run('verify','--source-root',root,'--selection',full);check(r.returncode==0 and json.loads(r.stdout)['count']==len(current['entries']),'full generated current selection independently consumed')
    before=output.read_bytes();r=generate(output);check(r.returncode!=0 and output.read_bytes()==before,'no overwrite existing output')
    denied(work/'empty.json','','empty tuples rejected')
    denied(work/'duplicate.json','0/5/29,0/5/29','duplicate tuples rejected')
    denied(work/'noncanonical.json','00/5/29','noncanonical tuple rejected')
    denied(work/'over32.json',','.join('0/5/'+str(i) for i in range(1,34)),'33 tuples rejected')
    denied(work/'unsupported.json','0/3/54','unsupported restrictions never downgraded')
    denied(work/'unknown.json','0/14/999999','missing tuple rejected')
    probe=work/'probe';probe.write_bytes(b'probe');r=run('self-test','--input',probe);check(r.returncode==0,'single-length/race/FD checks: '+r.stderr)
    safety=json.loads(r.stdout);check(safety['fileDescriptorsBefore']==safety['fileDescriptorsAfter'],'256 reads and16 failed writes no FD growth')
    check(probe.read_bytes()==b'probe','failed publication cleanup preserves existing file')
    outside=work/'outside';outside.mkdir();link=work/'parent-link';link.symlink_to(outside,target_is_directory=True)
    r=generate(link/'escaped.json');check(r.returncode!=0 and not (outside/'escaped.json').exists(),'symlink output ancestor rejected')
    target=outside/'victim';target.write_bytes(b'keep');leaf=work/'output-link';leaf.symlink_to(target)
    r=generate(leaf);check(r.returncode!=0 and leaf.is_symlink() and target.read_bytes()==b'keep','symlink output leaf never followed or replaced')
    source_link=work/'source-link';source_link.symlink_to(root,target_is_directory=True)
    r=generate(work/'source-escaped.json',source=source_link);check(r.returncode!=0 and not (work/'source-escaped.json').exists(),'symlink source ancestor rejected')
    selection_link=work/'selection-link';selection_link.symlink_to(output)
    r=run('verify','--source-root',root,'--selection',selection_link);check(r.returncode!=0,'symlink selection leaf rejected')
    sparse=work/'oversize.json'
    with sparse.open('wb') as f:f.truncate(1048577)
    check(run('verify','--source-root',root,'--selection',sparse).returncode!=0,'oversized selection rejected')
    badroot=work/'bad-source';item=badroot/'original/settings/item';item.mkdir(parents=True)
    with (item/'cap.txt').open('wb') as f:f.truncate(4194305)
    r=generate(work/'oversize-source.json',source=badroot);check(r.returncode!=0 and not (work/'oversize-source.json').exists(),'oversized source rejected before allocation')
    (item/'cap.txt').unlink();os.mkfifo(item/'cap.txt')
    r=generate(work/'fifo-source.json',source=badroot);check(r.returncode!=0 and not (work/'fifo-source.json').exists(),'FIFO input rejected without blocking')
    (item/'cap.txt').unlink();(item/'cap.txt').symlink_to(root/'original/settings/item/cap.txt')
    r=generate(work/'symlink-source.json',source=badroot);check(r.returncode!=0 and not (work/'symlink-source.json').exists(),'symlink source leaf rejected')
    (item/'cap.txt').unlink()
    for file in ('cap','cloth','ring','shoe','usable','weapon'):
        b=(root/('original/settings/item/'+file+'.txt')).read_bytes();(item/(file+'.txt')).write_bytes(b if file!='weapon' else bytes([b[0]^1])+b[1:])
    r=generate(work/'hash-drift.json',source=badroot);check(r.returncode!=0 and not (work/'hash-drift.json').exists(),'strict whole-source pin rejects one byte drift')
    forged=json.loads(output.read_bytes());forged['entries'][0]['profile']='static-base-weapon-unmapped-v1';f=work/'forged-known.json';f.write_text(json.dumps(forged))
    check(run('verify','--source-root',root,'--selection',f).returncode!=0,'known model cannot be concealed as unmapped')
    forged=json.loads(output.read_bytes());forged['entries'][1]['sourceCells'][9]='999;999';row='\t'.join(forged['entries'][1]['sourceCells']).encode('gb18030');forged['entries'][1]['rawRowSha256']=hashlib.sha256(row).hexdigest();f=work/'forged-row.json';f.write_text(json.dumps(forged))
    check(run('verify','--source-root',root,'--selection',f).returncode!=0,'self-consistent forged numeric row fails formal source verification')
    race=work/'one-winner.json'
    with concurrent.futures.ThreadPoolExecutor(max_workers=6) as pool:results=list(pool.map(lambda _:generate(race),range(6)))
    check(sum(r.returncode==0 for r in results)==1,'six concurrent publishers exactly one winner')
    check(all('atomic_publish_nooverwrite:17' in r.stderr for r in results if r.returncode!=0),'all concurrent losers fail specifically on no-overwrite collision')
    check(run('verify','--source-root',root,'--selection',race).returncode==0,'concurrent winner complete formal-consumable JSON')
    check(not list(work.glob('.equipment*')),'no named temporary residue or cleanup victim')
    check((root/'configured-equipment.v1.json').read_bytes()==baseline,'default deployment selection untouched')
    result={'passed':len(checks),'checks':checks,'workDirectory':str(work),'safety':safety,'scope':'Linux only; no Windows execution claim; generated artifacts are not deployment or grant'}
    pathlib.Path(a.report).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps({'passed':len(checks),'workDirectory':str(work)}))
if __name__=='__main__':main()
