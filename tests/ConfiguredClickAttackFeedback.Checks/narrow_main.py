"""Pure byte transformations only. Does not read/write Git or any target itself."""
LABEL=b'    private Label status=null!;private string? pendingPortal;private bool travelSent;'
HEADER=LABEL.replace(b'private Label ',b'private HeaderStatusLabel ')
BEFORE=b"""    private void Move(double x,double z,bool preservePortal=false)
    {
        worldMap?.ClearPointWalkFeedback();
        if(taskNavigationOwnCall==0)CancelRecordedTaskNavigation();
        CancelClickAttack();"""
AFTER=BEFORE.replace(b'CancelClickAttack();',b'CancelClickAttackForUserAction();')
def from_combat_main(data):
 assert data.count(HEADER)==1 and LABEL not in data
 assert data.count(BEFORE)==1 and AFTER not in data
 return data.replace(BEFORE,AFTER)
def from_published_main(data):
 assert data.count(LABEL)==1 and HEADER not in data
 return from_combat_main(data.replace(LABEL,HEADER))
