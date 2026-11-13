using System.Text.Json;
using Jianxia2.Client.Business.ConfiguredWorld;
public static class Program
{
    private sealed record Row(string Id,string Kind,bool Current,bool Available,bool Selected,bool Sent,bool Multiple,string Code,string? Selection,string Group,string Text,string Color,bool CanConfirm,bool? CanCancel);
    private sealed class MustNotEnumerate : IEnumerable<NewConfiguredPortalFeedbackOption>
    {
        public IEnumerator<NewConfiguredPortalFeedbackOption> GetEnumerator()=>throw new InvalidOperationException("retired group enumerated");
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()=>GetEnumerator();
    }
    private static void Need(bool value,string message){if(!value)throw new InvalidOperationException(message);}
    public static void Main(string[] args)
    {
        Need(args.Length==1&&(args[0]=="baseline"||args[0]=="candidate"),"exact mode label");
        // Mode labels the output only. It changes neither test inputs nor expected behavior.
        var rows=new List<Row>();bool[] bits=[false,true];string[] codes=["","target_not_navigable","unknown_fixture_code"];
        int index=0;
        foreach(bool current in bits)foreach(bool available in bits)foreach(bool selected in bits)foreach(bool sent in bits)foreach(bool multiple in bits)foreach(string code in codes)
        {
            var v=NewConfiguredPortalFeedback.Read(current,available,code,selected,sent,multiple);
            Need(!v.CanConfirm||current&&available&&!selected&&!sent,"Read confirmation admission");
            if(!current)Need(v.Text==""&&v.Color=="ffffff"&&!v.CanConfirm,"retired Read");
            else if(sent)Need(v.Color=="ffffff"&&!v.CanConfirm,"sent Read gate");
            else if(!available)Need(v.Color=="e1b36b"&&!v.CanConfirm,"blocked Read gate");
            else if(selected)Need(v.Color=="a8ffbb"&&!v.CanConfirm,"selected Read gate");
            else Need(v.Color=="72dfff"&&v.CanConfirm,"ready Read gate");
            rows.Add(new($"read:{index++:D3}","Read",current,available,selected,sent,multiple,code,null,"",v.Text,v.Color,v.CanConfirm,null));
        }
        (string Name,NewConfiguredPortalFeedbackOption[] Options)[] groups=[
            ("empty",[]),
            ("single_ready",[new("a",true,"")]),
            ("single_blocked",[new("a",false,"target_not_navigable")]),
            ("mixed",[new("a",false,"target_not_navigable"),new("b",true,"")]),
            ("all_blocked",[new("a",false,"target_not_navigable"),new("b",false,"source_map_unknown")]),
            ("all_ready",[new("a",true,""),new("b",true,"")])];
        string?[] selections=[null,"a","b","missing"];index=0;
        foreach(var group in groups)foreach(bool current in bits)foreach(bool sent in bits)foreach(string? selection in selections)
        {
            var v=NewConfiguredPortalFeedback.ReadGroup(current,group.Options,selection,sent);
            if(!current||group.Options.Length==0)Need(v.Text==""&&v.Color=="ffffff"&&!v.CanConfirm,"retired/empty group");
            if(sent)Need(!v.CanConfirm,"group sent gate");
            rows.Add(new($"group:{index++:D3}","ReadGroup",current,false,false,sent,false,"",selection,group.Name,v.Text,v.Color,v.CanConfirm,null));
        }
        var retired=NewConfiguredPortalFeedback.ReadGroup(false,new MustNotEnumerate(),null,true);
        Need(retired.Text==""&&retired.Color=="ffffff"&&!retired.CanConfirm,"retired no enumeration");
        rows.Add(new("group:poison","ReadGroup",false,false,false,true,false,"",null,"poison",retired.Text,retired.Color,retired.CanConfirm,null));
        index=0;
        foreach(bool selected in bits)foreach(bool sent in bits)
        {
            bool cancel=NewConfiguredPortalFeedback.CanCancelIntent(selected,sent);
            Need(cancel==(selected&&!sent),"cancel only unsent selected");
            rows.Add(new($"cancel:{index++:D3}","CanCancelIntent",false,false,selected,sent,false,"",null,"","","",false,cancel));
        }
        Need(rows.Count==197&&rows.Select(x=>x.Id).Distinct().Count()==197,"complete stable matrix");
        Console.WriteLine(JsonSerializer.Serialize(new {Schema="portal-feedback-full-file-matrix-v1",Mode=args[0],Count=rows.Count,Rows=rows}));
    }
}
