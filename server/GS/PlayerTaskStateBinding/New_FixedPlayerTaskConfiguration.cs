using System.Security.Cryptography;
using System.Text;
using Recovered.GS.Configuration;

namespace Jianxia2.Server.GS.PlayerTaskStateBinding;

/// NEW fixed-resource ownership. Reuses the recovered constructor, loader and
/// named-column parser; it is not a virtual filesystem or a Task value provider.
public sealed class New_FixedPlayerTaskConfiguration : IDisposable
{
    public const string SourceSha256="703bb89236cf50c6eca0d72a5ed34180d9c9630925aed6c1c1244820ea66cbcd";
    private const string ResourceName="Jianxia2.GS.PlayerTaskStateBinding.taskid_status.txt";
    private Recovered_PlayerTaskConfiguration? configuration;
    private New_FixedPlayerTaskConfiguration(Recovered_PlayerTaskConfiguration configuration)=>this.configuration=configuration;
    public Recovered_PlayerTaskConfiguration Configuration=>configuration??throw new ObjectDisposedException(nameof(New_FixedPlayerTaskConfiguration));

    public static New_FixedPlayerTaskConfiguration Load()
    {
        var configuration=Recovered_PlayerTaskConfiguration.Recovered_ConstructAt7e6d76(
            Recovered_PlayerTaskConfiguration.NativeSingletonAddress,new FixedTableFactory());
        try
        {
            // Source loader returns zero even on its normal successful path.
            _=configuration.Recovered_LoadAt7e6da4();
            if(configuration.New_LoadPhase!=New_TaskConfigurationLoadPhase.CompletedWithTable)
                throw new InvalidDataException("player_task_table_not_loaded");
            return new(configuration);
        }
        catch{configuration.Dispose();throw;}
    }

    private sealed class FixedTableFactory:IExternal_PlayerTaskTableFactory
    {
        public IExternal_PlayerTaskTable OpenF5a0d4(string path,int option1,int option2)
        {
            if(path!=Recovered_PlayerTaskConfiguration.TablePath||option1!=0||option2!=0)
                throw new NotSupportedException("Only the source taskid_status path/options are bound.");
            using var stream=typeof(New_FixedPlayerTaskConfiguration).Assembly.GetManifestResourceStream(ResourceName)
                ??throw new InvalidDataException("player_task_table_resource_missing");
            using var bytes=new MemoryStream();stream.CopyTo(bytes);var input=bytes.ToArray();
            if(input.Length!=139423||!string.Equals(Convert.ToHexString(SHA256.HashData(input)),SourceSha256,StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("player_task_table_resource_identity");
            return new FixedTable(new KTabFile(input,Recovered_TableInputForm.ConfirmedPlainBytes));
        }
    }

    private sealed class FixedTable(KTabFile table):IExternal_PlayerTaskTable
    {
        private KTabFile? held=table;
        private KTabFile Live=>held??throw new ObjectDisposedException(nameof(FixedTable));
        public int GetHeight()=>Live.Recovered_RowCount;
        public int GetNamedInteger(int row,string column,int defaultValue,ref int value,int nameFlag)
        {
            var current=Live;
            if(nameFlag!=1||column.Any(c=>c>127))throw new NotSupportedException("Source named ASCII column lookup required.");
            int index=current.Recovered_FindColumn(Encoding.ASCII.GetBytes(column));
            var result=current.Recovered_GetInteger(row,index,defaultValue);
            value=result.Value;return result.Status;
        }
        public void Release(){_=Live;held=null;}
    }

    public void Dispose()
    {
        var owned=configuration;configuration=null;owned?.Dispose();
    }
}
