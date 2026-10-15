namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // Trusted server-only invocation of the isolated source leaf. A live lease
    // establishes identity, not proof of reaching this point in full WorkA.
    // No timer, C2S command or automatic coordinator calls this method.
    internal void RunMobileChatTaskLeaf(MobilePlayerSenderLease lease)
    {
        lock(_gate)
        {
            var peer=ValidateMobilePlayerSender(lease);
            var scope=peer.MobileWorld!;
            var runtime=scope.Runtime!;
            ulong savedPlayer=lease.PlayerAddress;
            void Validate()
            {
                if(!ReferenceEquals(ValidateMobilePlayerSender(lease),peer)||
                    !ReferenceEquals(peer.MobileWorld,scope)||
                    !ReferenceEquals(scope.Runtime,runtime)||
                    !ReferenceEquals(scope.Registry,lease.Registry))
                    throw new InvalidOperationException("mobile_chat_task_scope_stale");
                var player=scope.Registry.InspectPlayerBacking(runtime);
                if(player.PlayerAddress!=savedPlayer||
                    !ReferenceEquals(player.PlayerLifetime,lease.PlayerLifetime))
                    throw new InvalidOperationException("mobile_chat_task_player_stale");
            }
            Validate();
            var leaves=CreateMobileChatTaskLeaves(lease);
            ulong manager=leaves.GetChatController4ba3c7();
            leaves.IncrementConfiguredTask9e6a6a(manager,savedPlayer);
            // Any exception after a committed setter prefix remains an exception;
            // this boundary neither rolls back nor retries the original operation.
            Validate();
        }
    }
}
