"""Exact complete dual logs. No substring PASS acceptance or broad banner prefix."""
BANNER='Godot Engine v4.6.3.stable.mono.official.7d41c59c4 - https://godotengine.org'

def one(data,expected):
 assert type(data) is bytes and len(data)<=65536
 text=data.decode('utf-8',errors='strict');lines=text.split('\n');events=[];banner=0
 assert text.endswith('\n'), 'complete terminal newline required'
 for line in lines:
  if line.endswith('\r'):line=line[:-1]
  if line=='':continue
  if line==BANNER:
   assert not events and banner==0;banner+=1;continue
  assert '\r' not in line and all(ord(c)>=32 for c in line), 'control byte in event'
  events.append(line)
 assert banner==1 and events==expected, 'exact complete ordered events only; warnings/errors/unknown rejected'
 return dict(banner=BANNER,events=events,bytes=len(data))

def dual(stdout,engine,expected):
 assert len(stdout)+len(engine)<=65536
 a=one(stdout,expected);b=one(engine,expected);assert a['events']==b['events']
 return dict(scope='FULL_DUAL_LOG_LEXER_NOT_PROCESS_OR_UI_PROOF',events=a['events'],combined_bytes=len(stdout)+len(engine),exact_banner=BANNER)
