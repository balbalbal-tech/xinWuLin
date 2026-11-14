from pathlib import Path
r=Path(__file__).resolve().parents[2]
s=(r/'client/Business/New_ConfiguredWorldMain.OrdinaryWarning.cs').read_text()
hook='ObserveReadOnlyItineraryDispatch(request);'
send='await transport.SendAsync(NewConfiguredWorldContract.TravelRequest,request);'
assert s.count(hook)==s.count(send)==1
assert s.index('if(!cancelled)')<s.index(hook)<s.index(send)
assert s.index('taskNavigation.Dispatch(request)')<s.index(hook)
a=(r/'client/Business/New_ConfiguredWorldMain.ReadOnlyItinerary.cs').read_text()
assert all(x not in a for x in ['SendAsync(', 'SendPacket', 'taskNavigation.Start(', 'taskNavigation.Cancel(', 'SelectPortal(', 'RequestNpcInteraction(', 'FlushMove('])
assert 'catch(Exception)' in a and '不改变既有发送' in a
assert 'nextPage!=pages' in a and '!NpcApproachAdmitted' in a and 'mountedEpoch!=at.Epoch' in a
assert 'SourceRecordSha256==e.SourceRecordSha256' in a and 's.Generation,s.Alive' in a
v=(r/'client/UI/ConfiguredWorldMapView.cs').read_text()
assert v.count('BuildReadOnlyItinerary(column,generation,catalog);')==1
assert v.count('AddReadOnlyItineraryTarget(_content,generation,catalog,selected.Id);')==1
print('PASS read-only wiring; original opcode/request send retained after existing fences; roster/source gates; no task authority calls (source only)')

m=(r/'client/Business/New_ConfiguredWorldMain.cs').read_text()
assert 'readOnlyItinerary.Stop(' not in m, 'generic rejected cannot terminate itinerary'

assert 'catch{RetireNavigation();throw;}' in s and 'readOnlyItinerary.ObserveWriteUnknown()' not in s
