using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessScripts;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.SystemTimeTask;
using Recovered.GS.Configuration;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // Explicit local test-domain driver. Full Host Poll cannot yet run all
    // configured BOSS/mission tasks; none are skipped by this finite owner.
    internal ScheduledAnnouncementTestDriver CreateScheduledAnnouncementTestDriver(string sourceDirectory,string exactTaskTable)
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);
            if(!MobileMetricEnabled||_unpublishedRecoveryRequired)throw new InvalidOperationException("scheduled_mobile_test_domain_required");
            return new(this,sourceDirectory,exactTaskTable);
        }
    }
    internal sealed class ScheduledAnnouncementTestDriver : IExternal_SystemTimeTaskCalls,IDisposable
    {
        private readonly BusinessServer host;
        private readonly New_ScheduledAnnouncementScripts scripts;
        private readonly Recovered_SystemTimeTask schedule;
        private bool disposed;
        private static readonly Encoding Gbk=CreateGbk();
        private static Encoding CreateGbk(){Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);return Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);}
        internal ScheduledAnnouncementTestDriver(BusinessServer host,string directory,string tablePath)
        {
            this.host=host;
            byte[] table=File.ReadAllBytes(tablePath);
            if(!Convert.ToHexString(SHA256.HashData(table)).Equals("bd35e2bbced0d165f0ea7f992cadede3d8cdbda91a9ea887257a055de7658f8f",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("system_time_table_pin_required");
            scripts=new(directory,Broadcast,LogLuaFailure);schedule=new(this);
            try{schedule.Load(new KTabFile(table,Recovered_TableInputForm.ConfirmedPlainBytes));}
            catch{scripts.Dispose();throw;}
        }
        internal int Advance(int capturedHour,int capturedMinute)
        {
            lock(host._gate)
            {
                Require();
                try{return schedule.AdvanceAtD5f93a(capturedHour,capturedMinute);}
                catch{Dispose();throw;}
            }
        }
        private void Require()
        {
            ObjectDisposedException.ThrowIf(disposed,this);ObjectDisposedException.ThrowIf(host._disposed,host);
            if(!Monitor.IsEntered(host._gate)||host._unpublishedRecoveryRequired)throw new InvalidOperationException("scheduled_host_owner_closed");
        }
        private void Broadcast(byte[] originalText)
        {
            Require();
            string text=Gbk.GetString(originalText);var packet=MobileWorldCodec.EncodeSystemAnnouncement(text);
            // 703D6C EDI=0 traverses actual online Player links, not map AOI.
            // NEW mobile domain uses the live Player/connection pair, Ready only.
            foreach(var peer in host._peers.Values)
                if(peer.MobileWorld is{Ready:true,PlayerConnection:{} lease}&&host.MobileAuthority(peer)&&
                   host.TryValidateMobilePlayerSender(lease,out var actual)&&ReferenceEquals(actual,peer))
                    SendMobile(peer,packet);
        }
        public uint ReadFreshFrame(){Require();return host.ReadMobileSaveOwnerFrame();}
        public void LogDispatch(Recovered_SystemTimeEntry entry,uint frame){Require();Console.WriteLine($"Scheduled original task row {entry.SourceRow}, script {entry.ScriptId}, frame {frame}.");}
        public void Execute7eda68(uint scriptId,string function,ReadOnlyMemory<byte> argument,int rawEcx){Require();scripts.Execute7eda68(scriptId,function,argument,rawEcx);}
        public void LogClockRegression(int oldHour,int oldMinute,int hour,int minute){Require();Console.WriteLine($"Scheduled clock regression {oldHour}:{oldMinute} -> {hour}:{minute}.");}
        public void LogLoaded(int actualEntries,int sourceRows){Require();Console.WriteLine($"Scheduled original table loaded {actualEntries}/{sourceRows} entries.");}
        private void LogLuaFailure(string error){Require();Console.WriteLine(error);}
        public void Dispose(){lock(host._gate){if(disposed)return;scripts.Dispose();disposed=true;}}
    }
}
