"""QA localhost relay. Forward original chunks; observe frames without logging payloads.
No delay/drop/reordering/injection policy. Observation is socket forwarding, not Host admission.
Driver: TrafficObserver(host_port, front_port, receipt); mark('passive-start'); close().
"""
import json, pathlib, socket, struct, threading, time

class FrameObserver:
    def __init__(self, emit):
        self.buffer=bytearray(); self.emit=emit; self.valid=True
    def feed(self, chunk):
        if not self.valid: return
        self.buffer.extend(chunk)
        while len(self.buffer)>=4:
            size, opcode=struct.unpack_from('<HH',self.buffer)
            if size<4:
                self.valid=False; self.buffer.clear(); self.emit({'kind':'invalid_frame_header'}); return
            if len(self.buffer)<size: return
            payload=bytes(self.buffer[4:size]); del self.buffer[:size]
            row={'kind':'frame_forwarded','opcode':opcode,'bytes':size}
            if opcode==63028:
                try:
                    data=json.loads(payload)
                    if isinstance(data,dict):
                        data={k.lower():v for k,v in data.items()}
                        row['attack']={k:data[k] for k in ('version','requestsequence','mapid','mapepoch','worldrevision','entityid','generation','targetrevision','runtimeposerevision') if type(data.get(k)) is int}
                except (ValueError,UnicodeError): row['attackDecodeFailed']=True
            self.emit(row)
    def finish(self):
        if self.buffer: self.emit({'kind':'partial_frame_at_eof','bytes':len(self.buffer)})
        self.buffer.clear()

class TrafficObserver:
    def __init__(self, host_port, front_port, receipt):
        if not all(type(p) is int and 1024<=p<=65535 for p in (host_port,front_port)) or host_port==front_port: raise ValueError('distinct local ports required')
        self.host_port=host_port; self.receipt=pathlib.Path(receipt); self.events=[]; self.lock=threading.Lock(); self.stop=threading.Event(); self.sockets=[]; self.workers=[]; self.started=time.monotonic(); self.connections=0; self.complete=True
        self.listener=socket.socket(); self.listener.setsockopt(socket.SOL_SOCKET,socket.SO_REUSEADDR,1); self.listener.bind(('127.0.0.1',front_port)); self.listener.listen(4); self.listener.settimeout(.2)
        self.thread=threading.Thread(target=self._accept,daemon=True); self.thread.start()
    def _record(self,row):
        with self.lock:
            if len(self.events)>=100000: self.complete=False; return
            self.events.append({'at':time.monotonic()-self.started,'unixMs':time.time_ns()//1000000,**row})
            if row['kind'] in ('invalid_frame_header','partial_frame_at_eof','relay_error','connect_error'): self.complete=False
    def mark(self,label):
        # Fixed driver labels only: never pass server text, identity, or credentials.
        if label not in ('passive-start','passive-end','retaliation-start','retaliation-end','driver-terminal'): raise ValueError('unknown safe marker')
        self._record({'kind':'marker','label':label})
    def _accept(self):
        while not self.stop.is_set():
            try: client,_=self.listener.accept()
            except socket.timeout: continue
            except OSError: break
            try:
                host=socket.create_connection(('127.0.0.1',self.host_port),5); host.settimeout(None); client.settimeout(None)
                with self.lock:
                    self.connections+=1; ordinal=self.connections; self.sockets.extend((client,host))
                self._record({'kind':'connection','connection':ordinal})
                for src,dst,direction in ((client,host,'client-to-host'),(host,client,'host-to-client')):
                    worker=threading.Thread(target=self._pump,args=(src,dst,ordinal,direction),daemon=True); self.workers.append(worker); worker.start()
            except OSError as e:
                self._record({'kind':'connect_error','errorType':type(e).__name__}); client.close()
    def _pump(self,src,dst,ordinal,direction):
        parser=FrameObserver(lambda row:self._record({'connection':ordinal,'direction':direction,**row}))
        try:
            while not self.stop.is_set():
                chunk=src.recv(65536)
                if not chunk: break
                dst.sendall(chunk) # original bytes, before observation; no payload rewriting
                parser.feed(chunk)
        except OSError as e:
            if not self.stop.is_set(): self._record({'kind':'relay_error','connection':ordinal,'direction':direction,'errorType':type(e).__name__})
        finally:
            parser.finish()
            try: dst.shutdown(socket.SHUT_WR)
            except OSError: pass
    def close(self):
        self.listener.close(); self.thread.join(2)
        deadline=time.monotonic()+2
        for w in self.workers: w.join(max(0,deadline-time.monotonic()))
        if self.thread.is_alive() or any(w.is_alive() for w in self.workers):
            self.complete=False
            self._record({'kind':'forced_close_before_bidirectional_eof'})
        self.stop.set()
        for s in self.sockets:
            try: s.shutdown(socket.SHUT_RDWR)
            except OSError: pass
        for w in self.workers: w.join(2)
        for s in self.sockets: s.close()
        if any(w.is_alive() for w in self.workers): self.complete=False
        self.receipt.parent.mkdir(parents=True,exist_ok=True)
        with self.lock:
            report={'classification':'transparent-localhost-byte-relay-observation-not-server-admission','complete':self.complete,'connections':self.connections,'events':list(self.events),'outgoingAttackFrames':sum(e.get('direction')=='client-to-host' and e.get('opcode')==63028 for e in self.events)}
        self.receipt.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
