using Jianxia2.Client.Business;
void Check(bool value,string name){if(!value)throw new Exception(name);}
var q=new OrdinaryJournalSearch();
Check(q.Matches(283,"少林入门")&&q.Text=="","empty matches");
q.Set("  少林  ");Check(q.Text=="少林"&&q.Matches(283,"少林入门")&&!q.Matches(293,"玄明"),"trim Chinese containment");
q.Set("#293");Check(q.Matches(293,"历史·293")&&!q.Matches(1293,"历史·1293"),"exact ID not substring");
foreach(var invalid in new[]{"#-1","#+293","#293x","#","#2147483648","#２９３"}){q.Set(invalid);Check(!q.Matches(293,"历史·293"),"invalid ID rejected");}
q.Set(new string('中',80));Check(q.Text.Length==64,"bounded text");
q.Set("hello");Check(q.Matches(1,"HELLO"),"ordinal case insensitive");q.Clear();Check(q.Text==""&&q.Matches(295,"历史·295"),"clear restores");
Console.WriteLine("PASS local text helper only; no UI, snapshot producer, request, native or lifecycle execution");
