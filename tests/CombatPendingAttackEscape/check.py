from pathlib import Path
root=Path(__file__).resolve().parents[2]
main=(root/'client/Business/BusinessMain.CombatTest.cs').read_text()
block=main[main.index('    private bool CombatTestInput('):main.index('    // A saved test view')]
assert block.index('if(!CombatTestOwner)')<block.index('CancelCombatTestNpc()')<block.index('CombatTestAdditionalInput')<block.index('CancelPendingCombatTestAttackInput(input)')<block.index('return CombatTestTargetInput(input)')
helper=(root/'client/Business/BusinessMain.CombatTestCancelInput.cs').read_text()
for forbidden in ['SendAsync(', 'Send(', 'MoveAdventure(', 'SelectCombatTestTarget(', 'StopAdventure(']: assert forbidden not in helper
for required in ['_ui.TextFocused','_ui.ModalOpen','GetWindow().HasFocus()','_combatTestCancelledEscapeHeld','_combatTestClickAttack.PendingAttack','_combatTestSkillApproachOwner is null']:
 assert required in helper
print('PASS static: caller order, context guards and no transport/target mutation in the new helper. Not native input validation.')
