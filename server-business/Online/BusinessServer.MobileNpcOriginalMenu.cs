using System.Text;
using Jianxia2.BusinessScripts;
using Jianxia2.MobileWorldProtocol;
using PlayerIssuedSayMenu=Jianxia2.Server.GS.WalkStep.NewMobileRuntimeRegistry.PlayerIssuedSayMenu;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // NEW cross-version projection of an actually committed original Say menu.
    // The outer real RPC owns sequence/completion and must supply its live guard.
    // This method neither invokes the compatibility learning service nor sends41.
    internal void SendMobileOriginalSayMenu(MobilePlayerSenderLease lease,NpcTalkTargetLease target,
        PlayerIssuedSayMenu menu,Action validateRequest)
    {
        ArgumentNullException.ThrowIfNull(lease);ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(menu);ArgumentNullException.ThrowIfNull(validateRequest);
        if(!Monitor.IsEntered(_gate)||_mobileOptions?.EnableNpcDialogueTest!=true||!MobileBoundedPortalLifetimeEnabled)
            throw new InvalidOperationException("mobile_original_menu_scope");
        var peer=ValidateMobilePlayerSender(lease);
        validateRequest();target.ValidateLive();
        lease.Registry.ValidateIssuedPlayerSayMenu(lease.Runtime,menu);

        // Snapshot the immutable receipt once, then encode every packet before
        // enqueueing the first. Source callback names never leave the core owner.
        ReadOnlyMemory<byte> name=target.ReadNameBytes();
        ReadOnlyMemory<byte> title=menu.TitleBytes;
        IReadOnlyList<ReadOnlyMemory<byte>> labels=menu.DisplayLabels;
        if(labels.Count>50)throw new InvalidOperationException("mobile_original_menu_option_domain");
        var packets=new Packet[checked(labels.Count+3)];
        packets[0]=MobileWorldCodec.EncodeNpcMenuCommand(new(242));
        packets[1]=MobileWorldCodec.EncodeNpcMenuCommand(new(230,DecodeOriginalSayText(name)));
        packets[2]=MobileWorldCodec.EncodeNpcMenuCommand(new(229,DecodeOriginalSayText(title)));
        for(int i=0;i<labels.Count;i++)
            packets[i+3]=MobileWorldCodec.EncodeNpcMenuCommand(new(228,DecodeOriginalSayText(labels[i]),i));

        validateRequest();target.ValidateLive();
        lease.Registry.ValidateIssuedPlayerSayMenu(lease.Runtime,menu);
        if(!ReferenceEquals(ValidateMobilePlayerSender(lease),peer))
            throw new InvalidOperationException("mobile_original_menu_sender_changed");
        // No await or unlock: packet order follows the actual captured peer FIFO.
        // If encoding fails, no partial menu was enqueued; committed core state is
        // still not rolled back. Say0 clears this display, not source saved slots.
        foreach(Packet packet in packets)SendMobile(peer,packet);
    }

    private static string DecodeOriginalSayText(ReadOnlyMemory<byte> bytes)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback).GetString(bytes.Span);
    }
}
