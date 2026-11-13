using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;

static class Program
{
    static void Need(bool ok,string label){if(!ok)throw new Exception(label);}
    static NewConfiguredNpcReadResult Preview(int page,int pages,string key="source:A",string text="source-text") =>
        new(1,new('a',64),1,1,1,25,100024830,24830,1001,1,new('b',64),30,
            "synthetic NPC",new('c',64),"SourcePreview",key,"preview title",[text],[],page,pages);
    static NewConfiguredNpcReadResult Menu() => Preview(0,1) with
        {Kind="Menu",ChoiceKey="",Title="menu title",Lines=["menu-text"],Choices=[new("source:B","source B","service")]};
    static NewConfiguredNpcReadModel.Row Row(NewConfiguredNpcReadModel m,string name) => m.Rows.Single(x=>x.Name==name);
    static void Rejected(NewConfiguredNpcReadModel m,long generation,string name,string label)
    {
        long before=m.Generation;string body=m.Body;var rows=m.Rows;bool pending=m.Pending;
        Need(!m.TryRead(generation,name,out string key,out int page)&&key==""&&page==0,label);
        Need(m.Generation==before&&m.Body==body&&ReferenceEquals(m.Rows,rows)&&m.Pending==pending&&m.IsOpen,label+" preserves model");
    }
    static void ReadOnce(NewConfiguredNpcReadModel m,string row,string key,int page)
    {
        long generation=m.Generation;string body=m.Body;var rows=m.Rows;
        Need(m.TryRead(generation,row,out string actualKey,out int actualPage)&&actualKey==key&&actualPage==page,row+" exact key/page");
        Need(m.Pending&&m.Generation==generation&&m.Body==body&&ReferenceEquals(m.Rows,rows),row+" only sets pending");
        Rejected(m,generation,row,row+" duplicate pending");
        Rejected(m,generation,"NewNpcReadBack",row+" alternative pending");
    }
    static void PreviewPaging()
    {
        var m=new NewConfiguredNpcReadModel();
        for(int p=0;p<3;p++)
        {
            var value=Preview(p,3);m.Show(value);
            Need(m.Body.Contains($"第 {p+1}/3 页")&&m.Body.EndsWith("source-text"),"exact preview page and text");
            Need(m.Rows.Count==(p==1?5:4)&&!m.Rows.Any(x=>x.Name.StartsWith("NewNpcReadChoice_")),"only navigation/disabled/close rows");
            Need(m.Rows.Any(x=>x.Name=="NewNpcReadPrevious")==(p>0),"previous boundary");
            Need(m.Rows.Any(x=>x.Name=="NewNpcReadNext")==(p<2),"next boundary");
            var back=Row(m,"NewNpcReadBack");Need(back.Key==""&&back.Page==0&&back.Enabled&&!back.Closes,"back is menu page zero");
            Need(!Row(m,"NewNpcReadExecutionDisabled").Enabled&&Row(m,"NewNpcReadClose").Closes,"no execution action");
            var actions=new List<(string Name,string Key,int Page)>{("NewNpcReadBack","",0)};
            if(p>0)actions.Add(("NewNpcReadPrevious","source:A",p-1));
            if(p<2)actions.Add(("NewNpcReadNext","source:A",p+1));
            foreach(var action in actions){m.Show(value);ReadOnce(m,action.Name,action.Key,action.Page);}
        }
        m.Show(Menu());
        Need(!m.Pending&&!m.Rows.Any(x=>x.Name=="NewNpcReadBack"||x.Name=="NewNpcReadPrevious"||x.Name=="NewNpcReadNext"),"menu replaces preview navigation");
        Need(m.Body.Contains("menu-text")&&!m.Body.Contains("source-text"),"menu replaces preview body");
        ReadOnce(m,"NewNpcReadChoice_0","source:B",0);
        Console.WriteLine("CHECK source_preview_page_edges_back_and_pending");
    }
    static void Replacement()
    {
        var m=new NewConfiguredNpcReadModel();m.Show(Preview(2,4,"source:A","old-source"));
        long old=m.Generation;Need(Row(m,"NewNpcReadNext").Page==3,"positive old next");
        m.Show(Preview(0,1,"source:B","new-source"));
        Need(m.Generation==old+1&&!m.Pending&&m.Rows.Count==3,"new one-page view");
        Need(!m.Rows.Any(x=>x.Name=="NewNpcReadNext"||x.Name=="NewNpcReadPrevious"),"obsolete page rows removed");
        Need(m.Body.Contains("第 1/1 页")&&m.Body.EndsWith("new-source")&&!m.Body.Contains("old-source"),"new body replaces old");
        Rejected(m,old,"NewNpcReadNext","retired next generation");
        Rejected(m,old,"NewNpcReadBack","retired same-name back");
        Rejected(m,m.Generation,"NewNpcReadNext","absent current next");
        long onePage=m.Generation;ReadOnce(m,"NewNpcReadBack","",0);
        m.Show(Preview(0,2,"source:C","third-source"));
        Need(!m.Pending&&m.Generation==onePage+1,"new synthetic snapshot clears pending");
        Rejected(m,onePage,"NewNpcReadBack","previous one-page callback");
        ReadOnce(m,"NewNpcReadNext","source:C",1);
        long generation=m.Generation;var rows=m.Rows;string body=m.Body;bool pending=m.Pending;
        foreach(var bad in new[]{Preview(2,2),Preview(-1,2),Preview(0,0)})
        {
            bool rejected=false;try{m.Show(bad);}catch(InvalidDataException){rejected=true;}
            Need(rejected,"invalid page contract rejected");
            Need(m.Generation==generation&&ReferenceEquals(m.Rows,rows)&&m.Body==body&&m.Pending==pending&&m.IsOpen,"rejected DTO preserves current model");
        }
        Console.WriteLine("CHECK source_preview_replacement_and_invalid_page_contract");
    }
    public static void Main()
    {
        PreviewPaging();Replacement();
        Console.WriteLine("PASS 2 SOURCE_PREVIEW_MODEL_CHECKS");
    }
}
