from pathlib import Path
T=Path(__file__).resolve().parents[1]
m=(T/'overlay/client/Business/New_ConfiguredWorldMain.cs').read_text();c=(T/'overlay/client/Business/New_ConfiguredGuide1203Client.cs').read_text();s=(T/'overlay/client/Business/New_ConfiguredGuide1203ClientState.cs').read_text();n=(T/'overlay/client/UI/NewConfiguredNpcReadModel.cs').read_text()
checks={
 'only explicitGuideEnabled context': 'options?.GuideEnabled==true&&combatJoined&&guideServerGeneration>0' in m,
 'purebinarypacket notJSON request': 'connection.SendPacketAsync(new Packet(NewConfiguredGuide1203Protocol.Action,NewConfiguredGuide1203Protocol.Encode(q)))' in m,
 'Join mode andpolicy': '(join.GuideMode??"")' in m and '(join.GuidePolicyId??"")' in m,
 'Join servergeneration required': 'join.GuideConnectionGeneration is null or <=0' in m,
 'authenticate only afterJoin': 'AcceptPosition(join.Position);if(GuideContext is{} guideContext)guide1203.Authenticate(guideContext)' in m,
 'one finalrosterACK beforeRead': 'await transport.SendAsync(NewConfiguredWorldEntryProtocol.RosterAck' in m and 'page.Page==page.Pages-1&&nextPage==pages&&ready&&GuideContext' in m,
 'readupdates noTaskForm': 'return new("State",r.Code)' in s,
 'Read cannotgrantcap orreceipt': 'read_must_not_authorize_or_claim_reward' in s,
 'oldmodes1203menu readonly': 'bool quest1203InspectionEnabled = false' in n,
 'explicitNPCsource choiceonly': 'options?.GuideEnabled==true&&key is "quest:1203:publisher" or "quest:1203:verifier"' in m,
 'menu wording nooriginalstoryclaim': '暂不执行原陪同/战斗剧情' in n,
 'worldmodals capture attacks': '!questClient.IsOpen&&!quest1202.IsOpen&&!guide1203.IsOpen' in m,
 'Move closesNpc andcancels': 'private void Move(double x,double z,bool preservePortal=false)\n    {\n        CloseNpc();' in m and 'guide1203?.Cancel(true)' in m,
 'M duringtask cancels': 'quest1202.IsOpen||guide1203.IsOpen' in m and 'Keycode:Key.M}){CloseNpc();worldMap.Toggle()' in m,
 'focusout cancels noRead untilfocusin': 'focused=false;Cancel(true);refreshRequested=false' in c and 'if(!focused||!admitted||!refreshRequested' in c,
 'disconnect clearsguide state': 'guide1203?.Invalidate();guideServerGeneration=0;combatJoined=false' in m,
 'entryOpen only serverActive': 'state.View?.Phase!="Active"' in c and 'state.Open(c,NewConfiguredGuideAction.Explore,null)' in c,
 'explicitConfirm separate': 'private void Confirm(NewQuest1203ViewIntent intent)' in c and 'state.Confirm(c,intent)' in c,
 'currenttotalRead nonreward wording': '服务器存档；非本次发奖凭证' in c,
 'hostuncertain fatalreset': 'host_mapping_uncertain' in s and 'world_changed_after_authority' in s and 'host_session_closed' in s and 'commit_outcome_unknown_no_retry' in s,
 'SourceNpc equality actualroster': 'currentNpc==expectedNpc&&r.SourceNpc==expectedNpc' in s,
 'Guide vsNPC hashdomain': 'CanonicalDecodedLandmarkRowSha256' in s and 'BinarySpawnRowSha256' in s,
 'no authority/storageDLL clientreference': all(x not in (T/'build/client/Client.csproj').read_text() for x in ['NewGuide1203.Authority','NewWorldGuide1203.Aggregate','new-world-quest1203-authority-adapter','new-world-quest1203-aggregate']),
}
for k,v in checks.items():print(('PASS ' if v else 'FAIL ')+k)
assert all(checks.values());print('RESULT',len(checks),'static boundaries PASS; notengineproof')
