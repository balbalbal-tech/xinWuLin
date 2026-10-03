using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private RuntimeConfigurationProvenance? _sourceConfiguration;
    private string _sourceConfigurationAnnounced="";
    public string SourceConfigurationSummary
    {
        get
        {
            var c=_sourceConfiguration;if(c==null)return UnityRuntimeEnabled?"服务器未提供配置来源声明":"演示服务配置";
            var lines=new List<string>{"配置值来源："+c.ValueAuthority,c.Notice,$"修改字段数：{c.ChangedFieldCount}","提取基准："+c.SourceCommit};
            if(c.ConfigSha256.Length>0)lines.Add("配置摘要："+c.ConfigSha256[..Math.Min(32,c.ConfigSha256.Length)]+(c.ConfigSha256.Length>32?"\n"+c.ConfigSha256[32..]:""));
            foreach(var field in c.FieldOrigins.Take(4))lines.Add($"{field.Table}[{field.Id}].{field.Field}：{field.Origin}");
            if(c.FieldOriginsTruncated||c.FieldOrigins.Count>4)lines.Add($"以上仅列 {Math.Min(4,c.FieldOrigins.Count)} 项；完整差异以已核对的配置清单为准");
            lines.Add("战斗宿主规则另见气血/内力提示，不由配置来源字段证明为原版");return string.Join("\n",lines);
        }
    }
    private void SetSourceConfiguration(RuntimeConfigurationProvenance? configuration,bool authentication=false)
    {if(authentication)_sourceConfigurationAnnounced="";_sourceConfiguration=configuration;}
    private void SyncSourceConfiguration()
    {
        if(_sourceHud==null)return;
        if(_sourceHud.Component<Label>("$playerName")is {} name){name.TooltipText=SourceConfigurationSummary;name.MouseFilter=MouseFilterEnum.Pass;}
        var c=_sourceConfiguration;if(c?.ValueAuthority!="NEW-over-Unity")return;
        string key=c.ValueAuthority+":"+c.ConfigSha256+":"+c.ManifestSha256;if(key==_sourceConfigurationAnnounced)return;_sourceConfigurationAnnounced=key;
        // Keep the authored narrow labels unchanged. The full server Notice is
        // available on the original player-name control; one short source
        // Prompt prevents silently presenting edited fields as original values.
        SetStatus($"当前配置含 NEW 覆盖（{c.ChangedFieldCount} 项），详情请悬停角色名");
    }
}
