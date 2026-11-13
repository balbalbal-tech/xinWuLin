using Jianxia2.Shared.ConfiguredWorld;
using Current=Jianxia2.Client.UI.NewConfiguredNpcReadModel;
using Before=Jianxia2.Client.UI.Reference.NewConfiguredNpcReadModel;

static class Program
{
 const string Notice="\nNEW · 本页没有来源选项；不代表没有任务，也不表示当前可接取或提交。";
 static void Need(bool value,string reason){if(!value)throw new InvalidOperationException(reason);}
 static NewConfiguredNpcReadResult Menu()=>new(1,new string('a',64),1,7,8,1,2,3,4,5,"menu",30,"NPC",new string('b',64),"Menu","","title",["source"],[],0,1);
 static void SameState(Before b,Current c)
 {
  Need(b.Rows.Select(x=>(x.Name,x.Label,x.Key,x.Page,x.Enabled,x.Closes)).SequenceEqual(c.Rows.Select(x=>(x.Name,x.Label,x.Key,x.Page,x.Enabled,x.Closes))),"rows unchanged");
  Need(b.Generation==c.Generation&&b.IsOpen==c.IsOpen&&b.Pending==c.Pending,"state unchanged");
 }
 static void Body(Before b,Current c,bool empty)
 {SameState(b,c);Need(c.Body==b.Body+(empty?Notice:""),"only exact applicable notice");}
 static void Check(string label,Action test){test();Console.WriteLine("CHECK "+label);}
 static void Show(Before b,Current c,NewConfiguredNpcReadResult r){b.Show(r);c.Show(r);}
 static int Main()
 {
  Check("empty_menu_explains_scope_without_new_action",()=>
  {
   var b=new Before();var c=new Current();Show(b,c,Menu());Body(b,c,true);
   Need(c.Rows.Count==2&&c.Rows.Count(x=>x.Enabled&&!x.Closes)==0,"only disabled execution placeholder and close");
   foreach(string name in new[]{"NewNpcReadExecutionDisabled","NewNpcReadClose","missing"})
   {
    bool br=b.TryRead(b.Generation,name,out var bk,out int bp),cr=c.TryRead(c.Generation,name,out var ck,out int cp);
    Need(!br&&!cr,"no read capability");
    Need(bk==""&&ck==""&&bp==0&&cp==0,"no fabricated callback");
   }
   Body(b,c,true);
  });
  Check("nonempty_menu_remains_byte_equivalent",()=>
  {
   var b=new Before();var c=new Current();var r=Menu() with{Choices=[new("service:a","source choice","Function")]};
   Show(b,c,r);Body(b,c,false);
   bool br=b.TryRead(b.Generation,"NewNpcReadChoice_0",out var bk,out int bp),cr=c.TryRead(c.Generation,"NewNpcReadChoice_0",out var ck,out int cp);
   Need(br&&cr,"positive read");
   Need(bk==ck&&bp==cp&&ck=="service:a"&&cp==0,"exact existing callback");SameState(b,c);
   Need(!c.TryRead(c.Generation,"NewNpcReadChoice_0",out _,out _),"pending gate unchanged");
  });
  Check("source_preview_empty_choices_not_mislabeled",()=>
  {
   var b=new Before();var c=new Current();var r=Menu() with{Kind="SourcePreview",ChoiceKey="service:a",Lines=[]};
   Show(b,c,r);Body(b,c,false);
   Need(c.Body.Contains("[源正文缺失；不生成替代对话]")&&!c.Body.Contains("本页没有来源选项"),"existing missing-body distinction");
   Need(c.Rows.Any(x=>x.Name=="NewNpcReadBack"&&x.Enabled),"back remains available");
   bool br=b.TryRead(b.Generation,"NewNpcReadBack",out var bk,out int bp),cr=c.TryRead(c.Generation,"NewNpcReadBack",out var ck,out int cp);
   Need(br&&cr,"back positive");
   Need(bk==ck&&bp==cp&&ck==""&&cp==0,"back callback unchanged");
  });
  Check("source_status_and_inspection_text_preserved",()=>
  {
   var b=new Before();var c=new Current();var r=Menu() with{Lines=["原文 NpcName / PlayerName","原文第二行"],NpcName="另一 NPC"};
   var ids=new HashSet<uint>{1205};const string reason="上次只读观察，不是任务资格";
   b.Show(r,true,true,true,reason,true,ids);c.Show(r,true,true,true,reason,true,ids);Body(b,c,true);
   Need(c.Body.Contains("原文 NpcName / PlayerName")&&c.Body.Contains(reason)&&c.Body.EndsWith(Notice),"source/status intact");
  });
  Check("notice_recomputed_on_replace_close_and_reopen",()=>
  {
   var b=new Before();var c=new Current();var empty=Menu();Show(b,c,empty);Show(b,c,empty);Body(b,c,true);
   Need(c.Body.Split(Notice).Length==2,"one notice after repeated show");
   Show(b,c,empty with{Choices=[new("service:b","B","Function")]});Body(b,c,false);Need(!c.Body.Contains("本页没有来源选项"),"notice removed on nonempty replacement");
   Need(b.Close()&&c.Close(),"close positive");SameState(b,c);Need(c.Body==""&&b.Body=="","close clears display");
   Show(b,c,empty with{NpcName="新 NPC",MenuToken="new-menu"});Body(b,c,true);Need(c.Body.StartsWith("新 NPC\n"),"new accepted data only");
  });
  Check("invalid_contract_rejections_unchanged",()=>
  {
   var valid=Menu();
   foreach(var bad in new[]{valid with{ExecutionEnabled=true},valid with{Version=99},valid with{Kind="Unknown"},valid with{ChoiceKey="not-menu"},valid with{Page=1},valid with{Lines=null!},valid with{Choices=null!},valid with{Choices=[new("same","A","Function"),new("same","B","Function")]}})
   {
    var b=new Before();var c=new Current();Show(b,c,valid);
    bool br=false,cr=false;
    try{b.Show(bad);}catch(InvalidDataException){br=true;}
    try{c.Show(bad);}catch(InvalidDataException){cr=true;}
    Need(br&&cr,"same invalid contract rejected");Body(b,c,true);
   }
  });
  Console.WriteLine("PASS 6 controlled empty-menu model groups; whole before/candidate Model with synthetic DTO; no View/catalog/Main/network");
  return 0;
 }
}
