from pathlib import Path
import subprocess,hashlib,json
r=Path(__file__).resolve().parent
cases=[('missing-mobile-exception','server-business/Online/BusinessServer.cs','(MobileBootstrap&&op==4)||op is','op is','TimeoutException'),('seconds-instead-of-ms','server-business/Online/BusinessServer.MobileBootstrap.cs','MobileWorldCodec.EncodePong(new(_time.GetUtcNow().ToUnixTimeMilliseconds()))','MobileWorldCodec.EncodePong(new(_time.GetUtcNow().ToUnixTimeSeconds()))','native4 actual server Unix milliseconds, not seconds'),('binary-clears-json','client/Networking/MobileBootstrap/MobileBootstrapClient.cs','var pong=MobileWorldCodec.DecodePong(packet);','var pong=MobileWorldCodec.DecodePong(packet); _keepalive.Retire();','binary4 never acknowledges1400')]
results=[]
for tag,rel,old,new,expected in cases:
 p=r/'source'/rel;original=p.read_bytes();text=original.decode();assert old in text
 try:
  p.write_text(text.replace(old,new,1));mutant=hashlib.sha256(p.read_bytes()).hexdigest()
  proc=subprocess.run(['bash',str(r/'run-test.sh'),'Debug','negative-'+tag],cwd=r,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True)
  (r/'logs'/('negative-'+tag+'-command.log')).write_text(proc.stdout)
  log=r/'logs'/('run-negative-'+tag+'.log');assert proc.returncode!=0 and log.exists() and expected in log.read_text(),(tag,proc.returncode,proc.stdout)
  results.append({'name':tag,'source':rel,'mutant_sha256':mutant,'final_source_sha256':hashlib.sha256(original).hexdigest(),'exit_code':proc.returncode,'expected_failure':expected,'log':str(log)})
 finally:p.write_bytes(original)
(r/'logs/negative-controls.json').write_text(json.dumps(results,indent=2)+'\n')
print(json.dumps({'status':'PASS','negative_controls':results}))
