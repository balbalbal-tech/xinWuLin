"""QA-only local frame relay: drop exactly first accepted Select result, close that stream.
All other frames byte-forwarded unmodified; retain same real Host listener. No raw payload logs.
"""
import socket,threading,struct,json,time
class SelectDropProxy:
 def __init__(self,host_port,front_port,receipt):
  self.host_port=host_port;self.receipt=receipt;self.events=[];self.lock=threading.Lock();self.stop=threading.Event();self.sockets=[];self.drop_count=0;self.connection_count=0;self.old_select=None;self.proof_ok=False;self.create_requests=0
  self.listener=socket.socket();self.listener.setsockopt(socket.SOL_SOCKET,socket.SO_REUSEADDR,1);self.listener.bind(('127.0.0.1',front_port));self.listener.listen(4);self.listener.settimeout(.2);self.thread=threading.Thread(target=self.accept,daemon=True);self.thread.start()
 def record(self,kind,**data):
  with self.lock:self.events.append(dict(kind=kind,**data))
 def exact(self,s,n):
  chunks=[]
  while n:
   p=s.recv(n)
   if not p:raise EOFError()
   chunks.append(p);n-=len(p)
  return b''.join(chunks)
 def accept(self):
  while not self.stop.is_set():
   try:c,_=self.listener.accept()
   except socket.timeout:continue
   except OSError:break
   try:
    h=socket.create_connection(('127.0.0.1',self.host_port),5);h.settimeout(None);c.settimeout(None)
    self.connection_count+=1;ordinal=self.connection_count;self.sockets.extend([c,h]);self.record('real_tcp_connection',ordinal=ordinal)
    threading.Thread(target=self.pump,args=(c,h,ordinal,True),daemon=True).start();threading.Thread(target=self.pump,args=(h,c,ordinal,False),daemon=True).start()
   except Exception as e:self.record('relay_connect_error',errorType=type(e).__name__);c.close()
 def pump(self,src,dst,ordinal,outgoing):
  try:
   while not self.stop.is_set():
    header=self.exact(src,4);size,opcode=struct.unpack('<HH',header)
    if size<4:raise ValueError('bad_frame_size')
    payload=self.exact(src,size-4);drop=False
    if opcode in (63059,63060):
     raw=json.loads(payload);d={k.lower():v for k,v in raw.items()};operation=d.get('operation');operation={'Authenticate':1,'List':2,'ConfirmCreate':3,'Outcome':4,'Select':5}.get(operation,operation)
     if outgoing and opcode==63059:
      if operation==3:self.create_requests+=1
      if operation==5:
       with self.lock:
        if self.old_select is None:self.old_select=d.copy()
       self.record('select_request_forwarded',ordinal=ordinal,requestId=d.get('requestid'),slotId=d.get('slotid'))
      if operation==1 and ordinal>1:
       retire={k.lower():v for k,v in (d.get('retireselection') or {}).items()};old=self.old_select or {}
       exact=all(retire.get(k)==old.get(k) for k in ('sessionid','directoryid','directoryrevision','slotid')) and retire.get('selectrequestid')==old.get('requestid')
       self.record('reauth_retirement_request',ordinal=ordinal,hasRetirement=bool(retire),exactOldSelect=exact)
     if not outgoing and opcode==63060:
      if operation==5 and d.get('accepted') is True:
       with self.lock:
        if self.drop_count==0:self.drop_count=1;drop=True
       self.record('select_result_dropped' if drop else 'select_result_forwarded',ordinal=ordinal,requestId=d.get('requestid'),code=d.get('code'),hasSelection=d.get('selection') is not None)
      if operation==1 and ordinal>1:
       proof={k.lower():v for k,v in (d.get('retiredselection') or {}).items()};old=self.old_select or {}
       exact=proof.get('retiredsessionid')==old.get('sessionid') and proof.get('selectrequestid')==old.get('requestid') and proof.get('slotid')==old.get('slotid') and proof.get('directoryid')==old.get('directoryid') and proof.get('directoryrevision')==old.get('directoryrevision') and proof.get('authenticatedsessionid')==d.get('sessionid') and d.get('sessionid')!=old.get('sessionid')
       self.proof_ok=bool(d.get('accepted') and proof and exact);self.record('reauth_proof_forwarded',ordinal=ordinal,accepted=d.get('accepted'),hasProof=bool(proof),exactOldSelectAndNewAuth=exact)
    if drop:break
    dst.sendall(header+payload)
  except (EOFError,OSError):pass
  except Exception as e:self.record('relay_error',errorType=type(e).__name__,ordinal=ordinal)
  finally:
   for s in (src,dst):
    try:s.shutdown(socket.SHUT_RDWR)
    except OSError:pass
    try:s.close()
    except OSError:pass
 def close(self):
  self.stop.set();self.listener.close()
  for s in self.sockets:
   try:s.close()
   except OSError:pass
  self.thread.join(1)
  self.receipt.write_text(json.dumps(dict(scope='single real listener; one Select result dropped before Main admit; no payload rewrite or Create',dropCount=self.drop_count,connections=self.connection_count,createRequests=self.create_requests,exactRetirementProof=self.proof_ok,events=self.events),indent=2)+'\n')
