"""Independent raw-byte provenance and original cell checks. No inventory/GS execution."""
import hashlib,json,pathlib,sys,subprocess,tempfile
source,report=map(pathlib.Path,sys.argv[1:3]);raw=source.read_bytes();doc=json.loads(report.read_text());lines=raw.split(b'\n');checks=0
def check(v,why):
 global checks
 checks+=1
 if not v:raise AssertionError(why)
check(doc['SourceSha256']==hashlib.sha256(raw).hexdigest(),'source bytes')
check(doc['SourceSha256']=='3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7','original pin')
check(len(doc['Rows'])==480,'all rows')
check(doc['OriginalHeader']==lines[0].rstrip(b'\r').decode('gbk').split('\t'),'all original header fields')
for row in doc['Rows']:
 index=row['PhysicalLine']-1;b=lines[index]
 if index<len(lines)-1 and b.endswith(b'\r'):b=b[:-1]
 c=b.decode('gbk').split('\t')
 check(row['OriginalColumns']==c and len(c)==30,'all 30 original columns retained')
 check(hashlib.sha256(b).hexdigest()==row['RawRowSha256'],'raw row digest')
 check(row['Identity']==c[1:4] and row['Name']==c[0],'raw identity')
 check(row['EffectSymbols']==[c[7],c[9],c[11],c[13]],'effect evidence')
 check([row[k] for k in ('Duration','Replacement','PkFlag','Script','TradeFlag','DiscardFlag','Cooldown')]==[c[i] for i in (15,16,17,23,25,26,27)],'mechanism evidence')
 check(row['ExecutionAuthority']=='audit-never-grants-or-authorizes-use','no authority')
 for a in row['Attempts']:
  if a['Readable']:
   d=a['Definition'];check(d['Name']==c[0] and [d[x] for x in ('Genre','Detail','Particular')]==list(map(int,c[1:4])),'parsed identity')
   check([d[x] for x in ('Weight','Price','MaximumStack','SourceGrade','SourceCooldown','SourceEffect','Percent')]==[int(c[i]) for i in (4,5,6,24,27,28,8)],'parsed original numeric fields')
   check(d['SourceSha256']==doc['SourceSha256'],'definition provenance')
readable=[r['Identity'] for r in doc['Rows'] if r['ParserReadable']]
check(readable==[['1','0','42'],['1','0','45'],['1','0','422']],'current capability not grant list')
print(f'PASS independent raw provenance: {checks} checks')

if len(sys.argv)==5:
 dotnet,dll=sys.argv[3:]
 with tempfile.TemporaryDirectory(prefix='medicine-audit-check-') as tmp:
  t=pathlib.Path(tmp);stale=t/'stale.json';stale.write_text(report.read_text()+' ')
  run=subprocess.run([dotnet,dll,'--check',str(source),str(stale)],capture_output=True,text=True)
  check(run.returncode!=0 and 'medicine_audit_report_stale' in run.stderr,'stale check fails')
  bad=t/'changed.txt';bad.write_bytes(raw+b' ');out=t/'not-created.json'
  run=subprocess.run([dotnet,dll,'--write',str(bad),str(out)],capture_output=True,text=True)
  check(run.returncode!=0 and not out.exists(),'untrusted source never publishes report')
  same=t/'same.txt';same.write_bytes(raw)
  run=subprocess.run([dotnet,dll,'--write',str(same),str(same)],capture_output=True,text=True)
  check(run.returncode!=0 and same.read_bytes()==raw,'cannot overwrite source with report')
  source_link=t/'source-link.txt';source_link.symlink_to(same)
  directory_link=t/'directory-link';directory_link.symlink_to(t,target_is_directory=True)
  for input_path,output_path in ((same,source_link),(source_link,same),(same,directory_link/'same.txt'),(directory_link/'same.txt',same)):
   run=subprocess.run([dotnet,dll,'--write',str(input_path),str(output_path)],capture_output=True,text=True)
   check(run.returncode!=0 and 'source-and-report-must-differ' in run.stderr,'symlink aliases rejected')
   check(same.read_bytes()==raw,'aliased source bytes unchanged')
  check(source_link.is_symlink() and directory_link.is_symlink(),'rejection preserves links')
  result=t/'report.json'
  run=subprocess.run([dotnet,dll,'--write',str(same),str(result)],capture_output=True,text=True)
  check(run.returncode==0 and result.read_bytes()==report.read_bytes(),'safe output creation')
  run=subprocess.run([dotnet,dll,'--write',str(same),str(result)],capture_output=True,text=True)
  check(run.returncode==0 and result.read_bytes()==report.read_bytes(),'safe output replacement')
  check(not list(t.glob('.medicine-audit-*.tmp')),'temporary output cleanup')
 check(source.read_bytes()==raw,'original unchanged')
 print(f'PASS independent provenance plus CLI boundaries: {checks} checks')
