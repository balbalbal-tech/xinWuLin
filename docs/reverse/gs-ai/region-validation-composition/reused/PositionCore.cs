namespace GsAiStaticRecovery.Position;

// New wrappers only; WorldAxis is the exact frozen recovered scalar source.
public sealed class PositionCore
{
    private readonly IPositionRoots roots;
    public PositionCore(IPositionRoots roots)
        =>this.roots=roots??throw new ArgumentNullException(nameof(roots));

    // 5FFC8A..5FFD12. Native outputs are two DWORD stores, not a Point return ABI.
    public void Position5FFC8A(IPositionActorImage actor,IPositionI32Output x,IPositionI32Output y)
    {
        int fractionY=actor.ReadI32(0x90);
        int fractionX=actor.ReadI32(0x8c);
        int cellY=actor.ReadI32(0x84);
        int cellX=actor.ReadI32(0x80);
        int region=actor.ReadI32(0x7c);
        IPositionWorldTable worlds=roots.ReadWorldTable5FFCCF();
        int worldIndex=actor.ReadI32(0x74);
        IPositionWorldImage? world=worlds.AtByteOffset((long)worldIndex*0xc70);
        Convert6D99D0(world,region,cellX,cellY,fractionX,fractionY,x,y);
    }

    // 6D99D0..6D9A8B. Signed region check, TWO region-base reads, X then Y stores.
    public static void Convert6D99D0(IPositionWorldImage? world,int region,
        int cellX,int cellY,int fractionX,int fractionY,IPositionI32Output x,IPositionI32Output y)
    {
        if(region<0){x.WriteI32(0);y.WriteI32(0);return;}
        if(world!.ReadI32(0x28)<=region){x.WriteI32(0);y.WriteI32(0);return;}
        long regionOffset=(long)region*0x1f88;
        IPositionRegionTable xRegions=world.ReadRegions18();
        int originX=xRegions.AtByteOffset(regionOffset).ReadI32(0x168);
        IPositionRegionTable yRegions=world.ReadRegions18();
        int originY=yRegions.AtByteOffset(regionOffset).ReadI32(0x16c);
        int xValue=RecoveredAiScalarLeaves.WorldAxis(originX,cellX,fractionX);
        int yValue=RecoveredAiScalarLeaves.WorldAxis(originY,cellY,fractionY);
        x.WriteI32(xValue);
        y.WriteI32(yValue);
    }

    // Optional managed value marshaling for the original callers' private output
    // slots. Not an extra native function or a production/root adapter.
    public Position32 PositionValue5FFC8A(IPositionActorImage actor)
    {
        var x=new CapturedOutput();var y=new CapturedOutput();
        Position5FFC8A(actor,x,y);
        return new(x.ReadWritten(),y.ReadWritten());
    }
    private sealed class CapturedOutput:IPositionI32Output
    {
        private int? value;
        public void WriteI32(int v)=>value=v;
        public int ReadWritten()=>value??throw new InvalidOperationException("Native projection did not write its output");
    }
}
