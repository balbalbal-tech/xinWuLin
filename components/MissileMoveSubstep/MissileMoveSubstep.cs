namespace Jianxia2.SourceComponents;

public enum MoveSubstepBoundary { TemplateUnknown, TerrainUnknown, CollisionUnknown, FieldsUnknown, PositionUpdate, Returned }
public readonly record struct MoveSubstepObservation(int? Template20, byte? TerrainReturnAl,
    int CheckCollisionArgument, byte? CollisionReturnAl, int StepArgument,
    byte? Field24, int? FieldA8, int? FieldA4);
public readonly record struct MoveSubstepResult(MoveSubstepBoundary Boundary,int? NativeReturn,int? DeltaX,int? DeltaY);

/// <summary>e250ba..e2523c branch/displacement slice; supplied observations only.
/// No template lookup, terrain query, collision callback or actual position write.</summary>
public static class MissileMoveSubstep
{
    public static MoveSubstepResult Inspect(MoveSubstepObservation o)
    {
        if(o.Template20 is not int type)return new(MoveSubstepBoundary.TemplateUnknown,null,null,null);
        if(type!=2)
        {
            if(o.TerrainReturnAl is not byte terrain)return new(MoveSubstepBoundary.TerrainUnknown,null,null,null);
            if(terrain is 1 or 3)return Returned(2);
            if(o.CheckCollisionArgument!=0)
            {
                if(o.CollisionReturnAl is not byte collision)return new(MoveSubstepBoundary.CollisionUnknown,null,null,null);
                if(collision!=0)return Returned(1);
            }
        }
        if(o.Field24 is not byte raw)return new(MoveSubstepBoundary.FieldsUnknown,null,null,null);
        if(o.StepArgument==0&&raw!=0)return Returned(0);
        int kind=unchecked((sbyte)raw);
        if(kind is <1 or >3)return new(MoveSubstepBoundary.PositionUpdate,null,0,0);
        if(o.FieldA8 is not int dx||o.FieldA4 is not int dy)return new(MoveSubstepBoundary.FieldsUnknown,null,null,null);
        return new(MoveSubstepBoundary.PositionUpdate,null,unchecked(dx*o.StepArgument),unchecked(dy*o.StepArgument));
    }
    // e25241 xor EAX,1 then test AL: exact low-byte1, not general nonzero.
    public static int FinishObservedPositionUpdate(byte returnedAl)=>returnedAl==1?0:2;
    private static MoveSubstepResult Returned(int value)=>new(MoveSubstepBoundary.Returned,value,null,null);
}
