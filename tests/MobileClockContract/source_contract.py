#!/usr/bin/env python3
"""Pinned-source structural assertions, not Unity/GS runtime execution."""
import argparse,json,re,hashlib
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('source',type=Path);a=p.parse_args()
files={n:(a.source/n).read_text() for n in ['GameSession.cs','GameSessionHandler.cs','AppTime.cs','MoveProver.cs','GAME_OPCODE.cs']}
checks=[]
def check(value,name):
 assert value,name
 checks.append(name)
def body(file,name):
 s=files[file];i=s.index(name+'(');start=s.index('{',i);end=start+1;depth=1
 while depth:
  if s[end]=='{':depth+=1
  elif s[end]=='}':depth-=1
  end+=1
 return s[start+1:end-1]
ping=body('GameSession.cs','SendPing');check('New(3)' in ping and '.Write(' not in ping,'3 empty source payload')
for name,types in [('HandlePong',['long']),('HandleSyncTime',['int','long']),('HandleSyncMoveTime',['ulong'])]:
 b=body('GameSessionHandler.cs',name);check(re.findall(r'pck.Read\(out (\w+) ',b)==types,name+' read order')
b=body('GameSessionHandler.cs','HandlePong');check(b.index('RealServerTime = value')<b.index('RefreshLatencyTime()'),'4 assigns time before latency refresh')
b=body('GameSessionHandler.cs','HandleSyncTime');check(b.index('SetOffsetServerTZ')<b.index('SetStartServerTime'),'5 timezone before start time')
t=files['AppTime.cs'];check('OffsetServerTime = value - DateTimeOffset.Now.ToUnixTimeMilliseconds();' in t,'4 setter consumes Unix milliseconds');check('(DateTimeOffset.Now.ToUnixTimeMilliseconds() + OffsetServerTime) / 1000' in t,'AppTime getter returns seconds');check('(RealServerTime - StartServerDayTime) / 86400' in t,'5 start epoch participates in seconds/day arithmetic');check('new TimeSpan((long)(-tz) * 10000000L)' in t,'5 source timezone offset sign preserved')
m=files['MoveProver.cs'];check('m_pThread.Start(' in body('MoveProver.cs','SetServerSysTime'),'6 starts enabled reporting thread, not harmless periodic anchor');check('Enable(Instance, 54, 7)' in files['GameSession.cs'],'movement tick opcode7 supplied separately')
# Check only sender shape; do not turn these source caps into invented input admission.
b=body('MoveProver.cs','SendSyncMoveTime');check('0.125f' in b or '.125f' in b,'7 client source caps sampled seconds');check('1000' in b,'7 source loop checks millisecond cadence');check('SyncServerSysTime()' in b,'7 independent system time producer')
check('MoveProver.Instance.SetServerSysTime(value)' in body('GameSessionHandler.cs','HandleSyncMoveTime'),'6 not AppTime pong setter')
print(json.dumps({'status':'PASS','checks':len(checks),'passed':checks,'source_sha256':{n:hashlib.sha256((a.source/n).read_bytes()).hexdigest() for n in files},'scope':'structural source assertions only; no Unity/GS execution or added runtime scheduling'}))
