namespace Jianxia2.SourceComponents;
public enum HeldMovementBoundary { IdentityUnavailable, TerrainQueryUnsupported, TemplateUnavailable, SubstepBoundary, ProjectionBoundary, NeighborBoundary, CrossRegionUnsupported, MigrationObservationUnavailable, PositionCommitted }
public readonly record struct HeldMovementResult(HeldMovementBoundary Boundary,int? NativeSubstepReturn,MissileCellFields? Position);
public sealed partial class MissileCreationSlice
{
    // NEW finite same-region execution domain. Template/selector/terrain/collision are observations.
    public HeldMovementResult MoveHeldSameRegion(int index,ReleaseTemplateObservation? template,
        byte? terrainAl,int checkCollision,byte? collisionAl,int step,int? selector21,
        IReadOnlyDictionary<RegionNeighborKey,int> neighbors)
        =>MoveHeldCore(index,template,terrainAl,checkCollision,collisionAl,step,selector21,neighbors,false);
    // NEW finite same-world domain: both regions must be bound and destination currently nonzero.
    public HeldMovementResult MoveHeldWithBoundMigration(int index,ReleaseTemplateObservation? template,
        byte? terrainAl,int checkCollision,byte? collisionAl,int step,int? selector21,
        IReadOnlyDictionary<RegionNeighborKey,int> neighbors)
        =>MoveHeldCore(index,template,terrainAl,checkCollision,collisionAl,step,selector21,neighbors,true);
    private HeldMovementResult MoveHeldCore(int index,ReleaseTemplateObservation? template,
        byte? terrainAl,int checkCollision,byte? collisionAl,int step,int? selector21,
        IReadOnlyDictionary<RegionNeighborKey,int> neighbors,bool allowMigration)
    {
        RequireLive();ArgumentNullException.ThrowIfNull(neighbors);
        if(index<=0||index>=bodies.Length||Read(bodies[index],0x2c)!=index)
            return new(HeldMovementBoundary.IdentityUnavailable,null,null);
        var b=bodies[index];
        if(template is not{} t||t.TemplateId!=Read(b,0x28))return new(HeldMovementBoundary.TemplateUnavailable,null,null);
        var before=new MissileCellFields(Read(b,0x90),Read(b,0x94),Read(b,0x98),Read(b,0x9c),Read(b,0xa0));
        var member=membership.Inspect(index);
        if(Read(b,0x3c)!=world||member.Region!=before.Region90||member.MembershipCount!=1||Read(b,0x114)!=1)
            throw new InvalidOperationException("Canonical held same-world object required");
        var move=MissileMoveSubstep.Inspect(new(t.Field20,terrainAl,checkCollision,collisionAl,step,b[0x24],Read(b,0xa8),Read(b,0xa4)));
        if(move.Boundary!=MoveSubstepBoundary.PositionUpdate)return new(HeldMovementBoundary.SubstepBoundary,move.NativeReturn,null);
        var projection=MissileCellProjection.Inspect(before,selector21,move.DeltaX!.Value,move.DeltaY!.Value);
        if(projection.Boundary!=CellProjectionBoundary.RegionResolution)
        {
            int? result=projection.Boundary==CellProjectionBoundary.ReturnZero?2:projection.Boundary==CellProjectionBoundary.ReturnOneWithoutWrite?0:null;
            return new(HeldMovementBoundary.ProjectionBoundary,result,null);
        }
        var resolution=MissileRegionResolution.Inspect(projection.Locals!.Value,neighbors);
        if(resolution.Boundary!=RegionResolutionBoundary.CommitFieldsBoundary)
            return new(HeldMovementBoundary.NeighborBoundary,resolution.Boundary==RegionResolutionBoundary.ReturnZero?2:null,null);
        var after=resolution.CommitFields!.Value;
        bool migrating=after.Region90!=before.Region90;
        if(migrating)
        {
            if(!allowMigration)return new(HeldMovementBoundary.CrossRegionUnsupported,null,null);
            if(!readiness.TryGetValue(after.Region90,out bool targetReady))return new(HeldMovementBoundary.MigrationObservationUnavailable,null,null);
            if(dynamicReadiness.TryGetValue(after.Region90,out var activity))targetReady=activity.AllowsMissileCreation;
            if(!targetReady)return new(HeldMovementBoundary.MigrationObservationUnavailable,null,null);
        }
        // Original e27019..e2704d writes precede caller migration; preflight above is NEW.
        faulted=true;
        Write(b,0x90,after.Region90);Write(b,0x94,after.Cell94);Write(b,0x98,after.Cell98);
        Write(b,0x9c,after.Fraction9c);Write(b,0xa0,after.FractionA0);
        if(migrating)
        {
            membership.RefreshRegionObservation(after.Region90,true); // confirmed immediately above
            if(membership.Move(index,before.Region90,after.Region90)!=MissileMigrationOutcome.Migrated)
                throw new InvalidOperationException("Preflighted migration did not complete");
            Write(b,0x114,membership.Inspect(index).MembershipCount);
        }
        faulted=false;
        return new(HeldMovementBoundary.PositionCommitted,0,after);
    }
}
