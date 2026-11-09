from pathlib import Path
import hashlib,json
r=Path(__file__).resolve().parents[2]
main=(r/'client/Business/New_ConfiguredWorldMain.cs').read_text();basic=(r/'client/Business/New_ConfiguredWorldMain.BasicAttack.cs').read_text();click=(r/'client/Business/New_ConfiguredWorldMain.ClickAttack.cs').read_text()
a=basic.index('    private bool HandleCancelBasicAttackShortcut');b=basic.index('    private bool HandleBasicAttackShortcut',a);body=basic[a:b]
assert 'Pressed:true,Echo:false,Keycode:Key.Escape' in body
for gate in ['All31CombatEnabled!=true','key.CtrlPressed','key.AltPressed','key.MetaPressed','key.ShiftPressed','BasicAttackTextFocused','BasicAttackModalOpen']:assert gate in body
assert 'CancelClickAttack();ClearBasicAttackSelection();presentation.SelectNewCombatTarget(0);' in body
for forbidden in ['SendAsync','AttackAll31Monster','all31Client.Reset','queuedMove=','position=','pendingPortal=']:assert forbidden not in body
order=[main.index(s) for s in ['if(RecordedQuestJournalOpen)','if(TrainingEquipmentOpen)','if(CharacterOpen)','if(InventoryOpen)','NewConfiguredPortalFeedback.CanCancelIntent','if(HandleCancelBasicAttackShortcut(input))','if(HandleNearestBasicAttackShortcut(input))','if(HandleBasicAttackShortcut(input))']];assert order==sorted(order)
assert 'private void ClearBasicAttackSelection(){basicAttackSelection.Clear();RefreshBasicAttackBar();}' in basic
assert 'private void CancelClickAttack(){clickAttack.Cancel();clickAttackGoal=null;clickAttackIssuedRequest=null;clickAttackIssuedOwner=null;}' in click
visual=(r/'client/Business/ConfiguredWorld/NewConfiguredWorldPresentation.Combat.cs').read_text();assert 'value.Actor.SetSelected(id == entityId && value.Row.Alive)' in visual
print(json.dumps({'kind':'static_Main_input_priority_cancel_and_visual_contract_NOT_input_or_renderer_execution','passed':True,'handlerSha256':hashlib.sha256(body.encode()).hexdigest()}))
