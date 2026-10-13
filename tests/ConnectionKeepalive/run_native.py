#!/usr/bin/env python3
"""Actual Host through a frame-preserving loopback fault relay, normal Business _Ready/_Process."""
import json, os, pathlib, socket, struct, subprocess, sys, threading, time
root=pathlib.Path(sys.argv[1]).resolve(); maps=pathlib.Path(sys.argv[2]).resolve(); out=pathlib.Path(sys.argv[3]).resolve()
if out.exists(): raise SystemExit('fresh_output_required')
out.mkdir(parents=True); hostout=out/'host'; control=out/'relay-control';control.write_text('pass')
env=os.environ.copy();env.update(CONNECTION_KEEPALIVE_OUTPUT=str(out/'native'),CONNECTION_KEEPALIVE_CONTROL=str(control))
hostlog=(out/'host.log').open('w'); host=subprocess.Popen(['dotnet',str(root/'tests/ConnectionKeepalive/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll'),str(root),str(maps),str(hostout),'serve'],env=env,stdout=hostlog,stderr=subprocess.STDOUT)
counts={};countlock=threading.Lock();active=[];listener=socket.socket();listener.bind(('127.0.0.1',0));listener.listen();listener.settimeout(.5);done=threading.Event()
def readn(s,n):
 b=b''
 while len(b)<n:
  x=s.recv(n-len(b))
  if not x:return None
  b+=x
 return b
def pipe(a,b,direction):
 try:
  while not done.is_set():
   header=readn(a,4)
   if header is None:break
   size,opcode=struct.unpack('<HH',header)
   if size<4:raise ValueError('invalid_frame')
   body=readn(a,size-4)
   if body is None:break
   with countlock:counts[f'{direction}:{opcode}']=counts.get(f'{direction}:{opcode}',0)+1
   if direction=='s2c' and opcode==1401 and control.read_text().strip()=='drop_pong':
    with countlock:counts['dropped_pong']=counts.get('dropped_pong',0)+1
    continue
   b.sendall(header+body)
 except (OSError,ValueError):pass
 finally:
  for s in (a,b):
   try:s.shutdown(socket.SHUT_RDWR)
   except OSError:pass
   s.close()
def accept(port):
 while not done.is_set():
  try:a,_=listener.accept()
  except socket.timeout:continue
  except OSError:return
  b=socket.create_connection(('127.0.0.1',port));active.extend((a,b))
  for x,y,d in ((a,b,'c2s'),(b,a,'s2c')):threading.Thread(target=pipe,args=(x,y,d),daemon=True).start()
try:
 deadline=time.monotonic()+90
 while not (hostout/'ready.json').exists():
  if host.poll() is not None:raise RuntimeError('host_failed; see host.log')
  if time.monotonic()>deadline:raise TimeoutError('host_start')
  time.sleep(.1)
 info=json.loads((hostout/'ready.json').read_text());threading.Thread(target=accept,args=(info['port'],),daemon=True).start();info['port']=listener.getsockname()[1]
 (out/'client-info.json').write_text(json.dumps(info));env['CONNECTION_KEEPALIVE_INFO']=str(out/'client-info.json')
 godot=root.parent/'recovered-toolchain-20261012/Godot_v4.6.3-stable_mono_linux_x86_64/Godot_v4.6.3-stable_mono_linux.x86_64'
 with (out/'native.log').open('w') as log:
  result=subprocess.run([str(godot),'--headless','--path',str(root/'client'),'--audio-driver','Dummy','res://QA/ConnectionKeepaliveProbe.tscn'],env=env,stdout=log,stderr=subprocess.STDOUT,timeout=300)
 (out/'relay-counts.json').write_text(json.dumps(counts,indent=2)+'\n');sys.exit(result.returncode)
finally:
 done.set();listener.close()
 for s in active:
  try:s.close()
  except OSError:pass
 if hostout.exists():(hostout/'stop').write_text('stop')
 try:host.wait(timeout=15)
 except subprocess.TimeoutExpired:host.terminate();host.wait(timeout=15)
 hostlog.close()
