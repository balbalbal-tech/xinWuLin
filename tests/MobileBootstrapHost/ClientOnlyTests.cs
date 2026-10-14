using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Packet=Jianxia2.Shared.Packet;

// Synthetic protocol fixture ONLY. This never constructs BusinessServer, invokes
// Lua, imports a save or claims successful production Host integration.
internal static class ClientOnlyTests
{
    internal static async Task Run()
    {
        var checks=new List<string>();
        void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);checks.Add(name);}
        using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
        try
        {
            int port=((IPEndPoint)listener.LocalEndpoint).Port;
            using var client=new MobileBootstrapClient();
            var accept=listener.AcceptTcpClientAsync(stop.Token).AsTask();
            Check(await client.ConnectAsync("127.0.0.1",port),"production_connection_to_protocol_fixture");
            using var fixture=await accept;var stream=fixture.GetStream();
            string authId=client.SendControl(Op.AuthRegister,new AuthRequest{Username="synthetic_fixture",Password="synthetic_fixture_only"});
            var request=await FrameCodec.ReadAsync(stream,stop.Token);
            Check(request?.Opcode==Op.AuthRegister&&request.Json<AuthRequest>().RequestId==authId,"existing_json_control_serialization_retained");
            await Send(Op.AuthResult,WireJson.Encode(new AuthResult{RequestId=authId,RuntimeMode=MobileBootstrapClient.ExpectedRuntimeMode,Success=true}));
            await PumpUntil(()=>client.Phase==MobileBootstrapPhase.Authenticated);
            string selectId=client.SendControl(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=7});
            var selected=await FrameCodec.ReadAsync(stream,stop.Token);
            Check(selected?.Opcode==Op.CharacterSelect&&selected.Json<CharacterSelectRequest>().CharacterId==7,"selection_control_uses_production_send");
            await Send(Op.Result,WireJson.Encode(new ActionResult{RequestId=selectId,RequestOpcode=Op.CharacterSelect,Success=true}));
            var hero=ObjGuid.Create(7,11);var instance=InstGuid.Create(1,25,1);
            var load=MobileWorldCodec.EncodeLoadMap(new(hero,instance,new(1,2,3,0)));
            await Send(load.Opcode,load.Payload,fragment:true);
            await PumpUntil(()=>client.Phase==MobileBootstrapPhase.Loading);
            Check(client.Objects.Count==0&&client.LoadCount==1,"44_does_not_create_entities_before_ready");
            long epoch=client.ScopeEpoch;
            Check(!client.CompleteMapLoad(epoch-1)&&client.CompleteMapLoad(epoch)&&!client.CompleteMapLoad(epoch),"loader_epoch_and_single_ready_guard");
            var ready=await FrameCodec.ReadAsync(stream,stop.Token);
            Check(ready is{Opcode:45}&&ready.Payload.Length==0,"binary45_exact_empty_payload_same_production_socket");
            var enter=MobileWorldCodec.EncodeEnterMap(new(hero,instance,new(1,2,3),new(0,0,1)));
            await Send(enter.Opcode,enter.Payload);
            // Explicit synthetic codec values, not a renderable/source projection.
            var heroBody=new HeroCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=instance,ModelId=0}};
            var hp=MobileWorldCodec.EncodeCreateObject(new(hero,heroBody),hero);await Send(hp.Opcode,hp.Payload);
            var npc=ObjGuid.Create(9,10);var npcBody=new CreatureCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=instance,ModelId=1}};
            var np=MobileWorldCodec.EncodeCreateObject(new(npc,npcBody),hero);await Send(np.Opcode,np.Payload);
            await PumpUntil(()=>client.Objects.Count==2);
            Check(client.HeroGuid==hero&&client.Objects[hero].Body is HeroCreateBody&&client.Objects[npc].Body is CreatureCreateBody,"42_binds_hero82_schema_without_invented_flag");
            var remove=MobileWorldCodec.EncodeRemoveObject(npc);await Send(remove.Opcode,remove.Payload);await PumpUntil(()=>client.Objects.Count==1);
            Check(client.RemoveCount==1,"83_removes_named_entity_only");
            await Send(remove.Opcode,remove.Payload);await Task.Delay(15);client.Pump();
            Check(client.RemoveCount==1&&client.Objects.ContainsKey(hero),"duplicate83_does_not_remove_other_object");
            await Send(2014,WireJson.Encode(new EmptyRequest{RequestId="forbidden"}));
            await PumpUntil(()=>client.Phase==MobileBootstrapPhase.Failed);
            Check(client.Failure=="mobile_profile_forbids_world_opcode"&&client.Objects.Count==0,"legacy_world_opcode_fails_closed_without_json_parser_fallback");
            Check(client.ControlReplies.IsEmpty,"failed_scope_discards_unconsumed_control_replies");
            var nextAccept=listener.AcceptTcpClientAsync(stop.Token).AsTask();
            Check(await client.ConnectAsync("127.0.0.1",port),"reconnect_reuses_production_generation_fence");
            using var fixture2=await nextAccept;var stream2=fixture2.GetStream();
            Check(client.ScopeEpoch>epoch&&!client.CompleteMapLoad(epoch),"old_map_completion_cannot_enter_reconnected_scope");
            string reusedId=client.SendControl(Op.AuthRegister,new AuthRequest{RequestId=authId,Username="fixture2",Password="fixture2"});
            _=await FrameCodec.ReadAsync(stream2,stop.Token);
            await FrameCodec.WriteAsync(stream2,Op.AuthResult,WireJson.Encode(new AuthResult{RequestId=reusedId,RuntimeMode=MobileBootstrapClient.ExpectedRuntimeMode,Success=true}),stop.Token);
            await PumpUntil(()=>client.Phase==MobileBootstrapPhase.Authenticated);
            Check(client.ControlReplies.Count==1,"new_connection_control_reply_is_retained_until_consumed");
            // Do not consume the old reply: directly reconnect while authenticated.
            var thirdAccept=listener.AcceptTcpClientAsync(stop.Token).AsTask();
            bool thirdConnected=await client.ConnectAsync("127.0.0.1",port);
            using var fixture3=await thirdAccept;var stream3=fixture3.GetStream();
            string badId=client.SendControl(Op.AuthRegister,new AuthRequest{RequestId=authId,Username="fixture3",Password="fixture3"});
            _=await FrameCodec.ReadAsync(stream3,stop.Token);
            Check(thirdConnected&&badId==authId&&client.ControlReplies.IsEmpty,"reconnect_clears_unconsumed_reply_and_reused_id_waits_for_new_response");
            await FrameCodec.WriteAsync(stream3,Op.AuthResult,WireJson.Encode(new AuthResult{RequestId=badId,RuntimeMode="gs-business-lua55-online-v1",Success=true}),stop.Token);
            await PumpUntil(()=>client.Phase==MobileBootstrapPhase.Failed);
            Check(client.Failure=="mobile_runtime_profile_mismatch","explicit_profile_mismatch_no_legacy_downgrade");
            foreach(var malformed in new (ushort Opcode,string Payload,string Test)[]
            {
                (Op.AuthResult,"{\"version\":1,\"requestId\":null}","auth_null_request_id_fails_closed_without_pump_exception"),
                (Op.Result,"{\"version\":1,\"requestId\":null}","result_null_request_id_fails_closed_without_pump_exception"),
                (Op.Pong,"{\"version\":1,\"requestId\":null}","pong_null_request_id_fails_closed_without_pump_exception"),
                (Op.AuthResult,"{\"version\":2,\"requestId\":\"v2\"}","unsupported_control_version_fails_closed"),
                (Op.AuthResult,"{\"version\":1,\"requestId\":\""+new string('a',65)+"\"}","oversized_control_request_id_fails_closed")
            })
            {
                using var malformedClient=new MobileBootstrapClient();
                var malformedAccept=listener.AcceptTcpClientAsync(stop.Token).AsTask();
                if(!await malformedClient.ConnectAsync("127.0.0.1",port))throw new InvalidOperationException("malformed_fixture_connect");
                using var malformedFixture=await malformedAccept;
                await FrameCodec.WriteAsync(malformedFixture.GetStream(),malformed.Opcode,System.Text.Encoding.UTF8.GetBytes(malformed.Payload),stop.Token);
                while(malformedClient.Phase!=MobileBootstrapPhase.Failed)
                {stop.Token.ThrowIfCancellationRequested();malformedClient.Pump();await Task.Delay(1,stop.Token);}
                Check(malformedClient.Failure=="mobile_control_metadata_invalid"&&malformedClient.ControlReplies.IsEmpty,malformed.Test);
            }
            Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",tests=checks.Count,passed=checks,kind="CLIENT_PROTOCOL_FIXTURE_ONLY",productionHostRun=false,nativeLuaLoaded=false}));

            async Task PumpUntil(Func<bool> predicate)
            {
                while(!predicate()){stop.Token.ThrowIfCancellationRequested();client.Pump();await Task.Delay(1,stop.Token);}
            }
            async Task Send(ushort op,byte[] payload,bool fragment=false)
            {
                byte[] frame=FrameCodec.Encode(op,payload);
                if(fragment){await stream.WriteAsync(frame.AsMemory(0,2),stop.Token);await Task.Delay(2,stop.Token);await stream.WriteAsync(frame.AsMemory(2),stop.Token);}
                else await stream.WriteAsync(frame,stop.Token);
            }
        }
        finally{listener.Stop();}
    }
}
