namespace Jianxia2.SourceComponents;
public sealed partial class MissileCreationSlice
{
    // e250ba passes zero offsets to6d9e28: probe CURRENT position before movement.
    // NEW canonical domain avoids unimplemented query-neighbor normalization.
    public HeldMovementResult MoveHeldWithCellProbe(int index,ReleaseTemplateObservation? template,
        Func<MissileCellQuery,MissileCellLayerObservation> observeCell,int checkCollision,
        byte? collisionAl,int step,int? selector21,IReadOnlyDictionary<RegionNeighborKey,int> neighbors)
    {
        RequireLive();ArgumentNullException.ThrowIfNull(observeCell);
        if(index<=0||index>=bodies.Length||Read(bodies[index],0x2c)!=index)
            return new(HeldMovementBoundary.IdentityUnavailable,null,null);
        var b=bodies[index];
        if(template is not{} t||t.TemplateId!=Read(b,0x28))return new(HeldMovementBoundary.TemplateUnavailable,null,null);
        byte? terrain=null;
        if(t.Field20!=2)
        {
            int region=Read(b,0x90),x=Read(b,0x94),y=Read(b,0x98),fx=Read(b,0x9c),fy=Read(b,0xa0);
            if(region<0||x<0||x>15||y<0||y>31||fx<0||fx>=32768||fy<0||fy>=32768)
                return new(HeldMovementBoundary.TerrainQueryUnsupported,null,null);
            terrain=MissileCellProbe.Inspect(observeCell(new(region,x,y)),fx>>10,fy>>10);
        }
        return MoveHeldWithBoundMigration(index,template,terrain,checkCollision,collisionAl,step,selector21,neighbors);
    }
}
