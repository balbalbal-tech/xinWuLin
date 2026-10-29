using System.Buffers.Binary;
using Jianxia2.Client.UI;
int n=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);n++;Console.WriteLine("PASS "+name);}
void Reject(Action action,string name){bool fail=false;try{action();}catch(InvalidDataException){fail=true;}Check(fail,name);}
SourceUiPngInput.RequirePath("res://assets/ui/source/UI_BG.png");Check(true,"source_png_path");
foreach(string path in new[]{"/tmp/a.png","res://assets/ui/../other.png","res://assets/ui/a.jpg","res://assets/ui/a\\b.png","res://assets/ui//a.png","res://assets/ui/a\nb.png","res://assets/ui/a:b.png"})Reject(()=>SourceUiPngInput.RequirePath(path),"unsafe_or_unknown_"+n);
byte[] Header(uint w=2048,uint h=2048){var b=new byte[33];new byte[]{137,80,78,71,13,10,26,10}.CopyTo(b,0);BinaryPrimitives.WriteUInt32BigEndian(b.AsSpan(8,4),13);"IHDR"u8.CopyTo(b.AsSpan(12));BinaryPrimitives.WriteUInt32BigEndian(b.AsSpan(16,4),w);BinaryPrimitives.WriteUInt32BigEndian(b.AsSpan(20,4),h);return b;}
Check(SourceUiPngInput.RequireHeader(Header())==(2048u,2048u),"bounded_header_dimensions_only");
Reject(()=>SourceUiPngInput.RequireHeader([]),"empty_rejected");
Reject(()=>SourceUiPngInput.RequireHeader(new byte[32]),"short_rejected");
var bad=Header();bad[0]=0;Reject(()=>SourceUiPngInput.RequireHeader(bad),"signature_rejected");
bad=Header();bad[11]=12;Reject(()=>SourceUiPngInput.RequireHeader(bad),"ihdr_length_rejected");
bad=Header();bad[12]=(byte)'X';Reject(()=>SourceUiPngInput.RequireHeader(bad),"ihdr_type_rejected");
Reject(()=>SourceUiPngInput.RequireHeader(Header(0,1)),"zero_width_rejected");
Reject(()=>SourceUiPngInput.RequireHeader(Header(1,0)),"zero_height_rejected");
Reject(()=>SourceUiPngInput.RequireHeader(Header(4097,1)),"large_width_rejected");
Reject(()=>SourceUiPngInput.RequireHeader(Header(1,4097)),"large_height_rejected");
Reject(()=>SourceUiPngInput.RequireHeader(new byte[SourceUiPngInput.MaximumBytes+1]),"byte_budget_rejected");
Check(SourceUiPngInput.RequireHeader(Header(4096,4096))==(4096u,4096u),"maximum_dimensions_envelope_accepted");
if(n!=20)throw new Exception("expected20");Console.WriteLine("RESULT 20 PASS; pure path/header bounds only, not PNG decoder or Godot texture proof");
