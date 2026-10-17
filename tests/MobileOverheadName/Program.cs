using Jianxia2.Client.Networking.OrdinaryObjects;
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
Check(OrdinaryOverheadName.Format("无赖",9,true)=="无赖(9)","received non-NPC level9");
Check(OrdinaryOverheadName.Format("无赖",12,true)=="无赖(12)","no fixed-level9 fallback");
Check(OrdinaryOverheadName.Format("改名目标",9,true)=="改名目标(9)","received rename retained");
Check(OrdinaryOverheadName.Format("新人指导员",80,false)=="新人指导员","source NPC name unchanged");
Check(OrdinaryOverheadName.Format("玩家甲",2,false)=="玩家甲","remote Player formatting unchanged");
Check(OrdinaryOverheadName.Format("无赖",null,true)=="无赖","missing level not fabricated");
Check(OrdinaryOverheadName.Format("无赖",0,true)=="无赖","zero level not fabricated");
Check(OrdinaryOverheadName.Format("无赖",-1,true)=="无赖","negative level not fabricated");
Console.WriteLine($"FINALPASS {checks} source overhead-name formatter checks; no UI or TCP claim");
