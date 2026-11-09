namespace Jianxia2.SourceComponents;
public enum ObservedSimulationBoundary { IdentityUnavailable, TemplateUnavailable, QueryDomainUnsupported, SubstepBoundary, ProjectionBoundary, NeighborBoundary, PredictedPosition }
public readonly record struct ObservedSimulationResult(ObservedSimulationBoundary Boundary,int? NativeSubstepReturn,
    MissileCellFields? PredictedPosition,JoinedTerrainDiagnostic? TerrainEvidence);
public sealed partial class MissileCreationSlice
{
    /// <summary>Read-only finite prediction. Joined evidence never becomes authorization to write.
    /// Does not invoke collision effects, migrate nodes or mutate the actual held body.</summary>
    public ObservedSimulationResult SimulateObservedMovement(int index,ReleaseTemplateObservation? template,
        MissileJoinedTerrainProbe terrain,int checkCollision,byte? collisionAl,int step,int? selector21,
        IReadOnlyDictionary<RegionNeighborKey,int> neighbors)
    {
        RequireLive();ArgumentNullException.ThrowIfNull(terrain);ArgumentNullException.ThrowIfNull(neighbors);
        if(index<=0||index>=bodies.Length||Read(bodies[index],0x2c)!=index)return new(ObservedSimulationBoundary.IdentityUnavailable,null,null,null);
        var b=bodies[index];
        if(template is not{} t||t.TemplateId!=Read(b,0x28))return new(ObservedSimulationBoundary.TemplateUnavailable,null,null,null);
        var position=new MissileCellFields(Read(b,0x90),Read(b,0x94),Read(b,0x98),Read(b,0x9c),Read(b,0xa0));
        JoinedTerrainDiagnostic? evidence=null;byte? al=null;
        if(t.Field20!=2)
        {
            if(position.Cell94<0||position.Cell94>15||position.Cell98<0||position.Cell98>31||position.Fraction9c<0||position.Fraction9c>=32768||position.FractionA0<0||position.FractionA0>=32768)
                return new(ObservedSimulationBoundary.QueryDomainUnsupported,null,null,null);
            var read=terrain.Inspect(position.Cell94,position.Cell98,position.Fraction9c>>10,position.FractionA0>>10);
            if(read.StaticIdentity.World!=world||Read(b,0x3c)!=world||read.StaticIdentity.Region!=position.Region90)
                throw new InvalidOperationException("Observed terrain does not match held missile world/region");
            evidence=read;al=read.Terrain;
        }
        var move=MissileMoveSubstep.Inspect(new(t.Field20,al,checkCollision,collisionAl,step,b[0x24],Read(b,0xa8),Read(b,0xa4)));
        if(move.Boundary!=MoveSubstepBoundary.PositionUpdate)return new(ObservedSimulationBoundary.SubstepBoundary,move.NativeReturn,null,evidence);
        var projection=MissileCellProjection.Inspect(position,selector21,move.DeltaX!.Value,move.DeltaY!.Value);
        if(projection.Boundary!=CellProjectionBoundary.RegionResolution)
            return new(ObservedSimulationBoundary.ProjectionBoundary,projection.Boundary==CellProjectionBoundary.ReturnOneWithoutWrite?0:projection.Boundary==CellProjectionBoundary.ReturnZero?2:null,null,evidence);
        var resolved=MissileRegionResolution.Inspect(projection.Locals!.Value,neighbors);
        if(resolved.Boundary!=RegionResolutionBoundary.CommitFieldsBoundary)return new(ObservedSimulationBoundary.NeighborBoundary,resolved.Boundary==RegionResolutionBoundary.ReturnZero?2:null,null,evidence);
        return new(ObservedSimulationBoundary.PredictedPosition,0,resolved.CommitFields,evidence);
    }
}
