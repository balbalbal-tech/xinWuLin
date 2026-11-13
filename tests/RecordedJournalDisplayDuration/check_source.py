"""Static source contract + reference arithmetic; no C#/UI/native execution."""
import hashlib,math
from pathlib import Path
R=Path(__file__).resolve().parents[2]
P=R/'client/UI/NewRecordedQuestJournalView.cs'
AFTER='dbc4672b0b7b6009a01b900bbb026a372db7b54db5881cce88306380e18574f2'
BEFORE='d3538275f416605366fcde23070f126f0c4cf9b972823bb07fbd1a5fc90de542'
BEFORE_BLOB='fc55c53cc9a3b99277a05896d5834a84c37b896e'
REMOVALS=[('long? shownSince;', 1), ('  // Local presentation duration only; filtering the same snapshot must not reset it.\n  if(!ReferenceEquals(shown,snapshot))shownSince=snapshot is null?null:TimeProvider.System.GetTimestamp();\n', 1), (' static string DisplayDurationText(double seconds)\n {\n  if(!double.IsFinite(seconds)||seconds<0)return "";\n  double amount=Math.Floor(seconds<60?seconds:seconds/60);\n  return "本次显示已持续 "+amount.ToString("0",System.Globalization.CultureInfo.InvariantCulture)+(seconds<60?" 秒":" 分钟")+"；非实时状态。\\n";\n }\n', 1), ('  string displayedFor=shown is not null&&shownSince is{} started?DisplayDurationText(TimeProvider.System.GetElapsedTime(started).TotalSeconds):"";\n', 1), ('+displayedFor', 1), ('shownSince=null;', 2)]
def main():
 data=P.read_bytes();assert hashlib.sha256(data).hexdigest()==AFTER,'candidate identity'
 text=data.decode()
 assert text.index('if(!ReferenceEquals(shown,snapshot))shownSince=')<text.index('if(filterChanged||!ReferenceEquals(shown,snapshot))')
 assert text.count('TimeProvider.System.GetTimestamp()')==1
 assert 'if(!IsOpen||source is null)return;if(!current()){Retire();return;}' in text
 assert 'shown is not null&&shownSince is{} started?DisplayDurationText(' in text
 original=text
 for fragment,count in REMOVALS:
  assert original.count(fragment)==count
  original=original.replace(fragment,'')
 raw=original.encode()
 assert hashlib.sha256(raw).hexdigest()==BEFORE
 assert hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==BEFORE_BLOB
 for token in ('Timer','Task.Run','SendAsync','SendPacket','Timeout'):
  assert text.count(token)==original.count(token)
 # These examples document the pure floor calculation, not execution of its C# implementation.
 for value,expected in ((0,(0,'seconds')),(59.9,(59,'seconds')),(60,(1,'minutes')),(120,(2,'minutes')),(-1,None),(float('nan'),None)):
  actual=None if not math.isfinite(value) or value<0 else (math.floor(value if value<60 else value/60),'seconds' if value<60 else 'minutes')
  assert actual==expected
 print('PASS static display-duration source/reverse contract + 6 reference arithmetic examples; C#/UI/native not run')
if __name__=='__main__':main()
