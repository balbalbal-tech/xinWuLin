using System.Buffers.Binary;
using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.PlayerTaskSetter;
namespace Jianxia2.Server.GS.PlayerTaskStateBinding;

/// Mandatory real source table acquisition. Null means an observed native open
/// failure, never unknown input or an unimplemented provider. Unknown paths throw.
/// No filesystem, transformation, native table parser or fabricated rows supplied.
public interface IExternal_PlayerTaskTableFactory
{
    IExternal_PlayerTaskTable? OpenF5a0d4(string path,int option1,int option2);
}
/// Calls correspond to the source table vtable. A named integer lookup must
/// perform the observed lookup/conversion, including writing default on missing
/// or empty cells. A return status is not permission to omit the output write.
/// Implementations must throw when unavailable, not return default fabricated data.
public interface IExternal_PlayerTaskTable
{
    int GetHeight(); // vtable+0x28
    int GetNamedInteger(int row,string column,int defaultValue,ref int value,int nameFlag); // +0x48
    void Release(); // +0x08; required on normal and source exceptional cleanup
}

/// NEW owned finite byte region. CLR zero allocation does not mark a byte known.
/// This is a managed representation extent, never sizeof/native allocation proof.
internal sealed class New_KnownTaskRegion : IDisposable
{
    internal ulong Address { get; }
    internal ulong End { get; }
    internal int Length { get; }
    private byte[]? bytes;
    private bool[]? known;
    internal New_KnownTaskRegion(ulong address,int length)
    {
        if(address==0)throw new ArgumentOutOfRangeException(nameof(address));
        End=checked(address+(ulong)length);Address=address;Length=length;
        bytes=new byte[length];known=new bool[length];
    }
    internal void EnsureLive(){if(bytes is null)throw new ObjectDisposedException(nameof(New_KnownTaskRegion));}
    private void Range(int offset,int width)
    {EnsureLive();if(offset<0||width<0||offset>Length-width)throw new ArgumentOutOfRangeException(nameof(offset));}
    private ReadOnlySpan<byte> Read(int offset,int width)
    {
        Range(offset,width);
        for(int i=offset;i<offset+width;i++)if(!known![i])throw new InvalidOperationException("Source byte is not initialized.");
        return bytes!.AsSpan(offset,width);
    }
    internal byte? Observe(int offset){Range(offset,1);return known![offset]?bytes![offset]:null;}
    internal byte Read8(int offset)=>Read(offset,1)[0];
    internal uint Read32(int offset)=>BinaryPrimitives.ReadUInt32LittleEndian(Read(offset,4));
    internal ulong Read64(int offset)=>BinaryPrimitives.ReadUInt64LittleEndian(Read(offset,8));
    internal void Fill(int offset,int length,byte value)
    {Range(offset,length);bytes!.AsSpan(offset,length).Fill(value);known!.AsSpan(offset,length).Fill(true);}
    internal void Write8(int offset,byte value){Range(offset,1);bytes![offset]=value;known![offset]=true;}
    internal void Write32(int offset,uint value)
    {Range(offset,4);BinaryPrimitives.WriteUInt32LittleEndian(bytes!.AsSpan(offset,4),value);known!.AsSpan(offset,4).Fill(true);}
    internal void Write64(int offset,ulong value)
    {Range(offset,8);BinaryPrimitives.WriteUInt64LittleEndian(bytes!.AsSpan(offset,8),value);known!.AsSpan(offset,8).Fill(true);}
    public void Dispose()
    {
        if(bytes is null)return;
        // NEW managed lifetime cleanup, not a recovered native task destructor.
        Array.Clear(bytes);Array.Clear(known!);bytes=null;known=null;
    }
}

/// Separately owned writable task state. It does not borrow/copy the existing
/// PlayerCohort6838 observation-only object. Adapters share this exact object.
public sealed class Recovered_PlayerTaskStorage : IDisposable
{
    public const ulong PlayerTaskOffset=0x68f8;
    public const int RepresentedExtent=0x40810;
    internal New_KnownTaskRegion Region { get; }
    public ulong Address=>Region.Address;
    public int New_Flag40800WriteCount { get; private set; }
    private Recovered_PlayerTaskStorage(ulong address){Region=new(address,RepresentedExtent);}
    public static Recovered_PlayerTaskStorage Recovered_ConstructAt7e6104(ulong taskAddress)
    {
        var state=new Recovered_PlayerTaskStorage(taskAddress);
        state.Recovered_InitializeAt7e612a();
        state.WriteFlag00(); // 7e6120 repeats the reset write
        return state;
    }
    private void WriteFlag00(){Region.Write8(0x40800,0);New_Flag40800WriteCount=unchecked(New_Flag40800WriteCount+1);}
    public void Recovered_InitializeAt7e612a()
    {
        Recovered_ResetAt7e6154();
        Region.Write64(0x40808,0); // constructor helper, not reset
    }
    public void Recovered_ResetAt7e6154()
    {
        Region.Fill(0,0x40000,0);
        Region.Fill(0x40000,0x800,0);
        WriteFlag00();
        Region.Write8(0x40801,1);
        Region.Write32(0x40804,0);
        // +40802/+40803 untouched; owner +40808 untouched.
    }
    public void Recovered_ClearAuxiliaryAt7e61b8()=>Region.Fill(0x40000,0x800,0);
    public void Recovered_BindOwnerAt4d9512(ulong player)
    {
        Region.EnsureLive();
        // NEW mapping guard: this explicit enclosing-Player store may only bind
        // its actual member M=P+68f8. No eager constructor owner=P assumption.
        if(player==0||checked(player+PlayerTaskOffset)!=Address)throw new ArgumentException("Player/task identity mismatch.",nameof(player));
        Region.Write64(0x40808,player);
    }
    public byte? ObserveRelativeByte(int offset)=>Region.Observe(offset);
    public void Dispose()=>Region.Dispose();
}

public enum New_TaskConfigurationLoadPhase { ConstructedOnly, Entered, CompletedWithoutTable, CompletedWithTable, Faulted }
/// Source table constructor/load/reset plus an explicit NEW setter-provider gate.
/// This object is an explicitly supplied singleton mapping, not a recovered C++
/// lazy guard, process singleton, file watcher or proof of real input availability.
public sealed class Recovered_PlayerTaskConfiguration : IExternal_PlayerTaskConfiguration,IDisposable
{
    public const ulong NativeSingletonAddress=0x2aed0e0;
    public const string TablePath="\\settings\\player\\taskid_status.txt";
    public const int RepresentedExtent=0x80000;
    internal New_KnownTaskRegion Region { get; }
    private readonly IExternal_PlayerTaskTableFactory factory;
    public ulong Address=>Region.Address;
    public New_TaskConfigurationLoadPhase New_LoadPhase { get; private set; }
    private Recovered_PlayerTaskConfiguration(ulong address,IExternal_PlayerTaskTableFactory factory)
    {this.factory=factory??throw new ArgumentNullException(nameof(factory));Region=new(address,RepresentedExtent);}
    public static Recovered_PlayerTaskConfiguration Recovered_ConstructAt7e6d76(ulong address,IExternal_PlayerTaskTableFactory factory)
    {
        var config=new Recovered_PlayerTaskConfiguration(address,factory);
        config.Region.Fill(0,RepresentedExtent,0);
        return config;
    }
    public ulong GetConfiguration7e6cd4()
    {
        Region.EnsureLive();
        // NEW fail-closed adapter policy, DIFFERENT from source 7e6cd4: native
        // construction-only zeros CAN be read before loading. Do not claim that
        // source loader ran merely because this object's constructor completed.
        if(New_LoadPhase is not (New_TaskConfigurationLoadPhase.CompletedWithoutTable or New_TaskConfigurationLoadPhase.CompletedWithTable))
            throw new InvalidOperationException("A normally completed explicit load attempt is required by NEW adapter policy.");
        return Address;
    }
    public void Recovered_ResetAt7e70b4()=>Region.Fill(0,RepresentedExtent,0xff);
    public int Recovered_GetAccessAt7ed03c(int key)
    {
        Region.EnsureLive();
        if(key<0||key>65535)return -1;
        return unchecked((int)Region.Read32(checked(key*8)));
    }
    public int Recovered_LoadAt7e6da4()
    {
        Recovered_ResetAt7e70b4();
        New_LoadPhase=New_TaskConfigurationLoadPhase.Entered;
        IExternal_PlayerTaskTable? table=null;
        try
        {
            table=factory.OpenF5a0d4(TablePath,0,0);
            bool hadTable=table is not null;
            Exception? primaryFailure=null;
            try
            {
                if(table is not null)
                {
                    int height=table.GetHeight();
                    for(int row=3;row<=height;row=checked(row+1))
                    {
                        int key=0;
                        _=table.GetNamedInteger(row,"TaskId",0,ref key,1);
                        if(key<0||key>65535)continue;
                        int entry=checked(key*8);
                        int value=0;
                        _=table.GetNamedInteger(row,"RecycleVersion",0,ref value,1);
                        uint low27=unchecked((uint)value)&0x07ffffffu;
                        Region.Write32(entry+4,(Region.Read32(entry+4)&0xf8000000u)|low27);
                        _=table.GetNamedInteger(row,"AccessCode",0,ref value,1);
                        Region.Write32(entry,unchecked((uint)value));
                        _=table.GetNamedInteger(row,"ClientModify",0,ref value,1);
                        _=table.GetNamedInteger(row,"ClearFlag",0,ref value,1);
                        byte packed=unchecked((byte)((Region.Read8(entry+7)&0x87)|((value&15)<<3)));
                        Region.Write8(entry+7,packed);
                        Region.Write8(entry+7,unchecked((byte)((Region.Read8(entry+7)&0x7f)|(value!=0?0x80:0))));
                    }
                }
            }
            catch(Exception error){primaryFailure=error;throw;}
            finally
            {
                // Source normal cleanup 7e7014 and exceptional landing pad
                // 7e7030 both reach 4bab14 -> 4bba54 -> table vtable+8.
                // Null holder skips release. Held identity clears ONLY after
                // normal Release return; release failure propagates.
                if(table is not null)
                {
                    try{table.Release();}
                    catch(Exception cleanupFailure) when(primaryFailure is not null)
                    {
                        // NEW managed double-fault policy: preserve both errors.
                        // Native C++ double-exception behavior is not claimed.
                        throw new AggregateException("NEW task table cleanup double fault.",primaryFailure,cleanupFailure);
                    }
                    table=null;
                }
            }
            New_LoadPhase=hadTable?New_TaskConfigurationLoadPhase.CompletedWithTable:New_TaskConfigurationLoadPhase.CompletedWithoutTable;
            return 0; // source accumulator stays zero on every normal path
        }
        catch{New_LoadPhase=New_TaskConfigurationLoadPhase.Faulted;throw;}
    }
    public byte? ObserveRelativeByte(int offset)=>Region.Observe(offset);
    public void Dispose()=>Region.Dispose();
}

/// NEW explicit borrowed composition. Both adapters and setters access the same
/// task/config objects, not snapshots. The owners control disposal. Unrelated
/// memory stays mandatory; this class never invents Player, mission or global data.
public sealed class New_PlayerTaskSharedMemory : IExternal_PlayerCallbackMemory
{
    private readonly Recovered_PlayerTaskStorage task;
    private readonly Recovered_PlayerTaskConfiguration configuration;
    private readonly IExternal_PlayerCallbackMemory external;
    public New_PlayerTaskSharedMemory(Recovered_PlayerTaskStorage task,Recovered_PlayerTaskConfiguration configuration,IExternal_PlayerCallbackMemory external)
    {
        this.task=task??throw new ArgumentNullException(nameof(task));
        this.configuration=configuration??throw new ArgumentNullException(nameof(configuration));
        this.external=external??throw new ArgumentNullException(nameof(external));
        task.Region.EnsureLive();configuration.Region.EnsureLive();
        if(task.Region.Address<configuration.Region.End&&configuration.Region.Address<task.Region.End)
            throw new ArgumentException("Owned regions overlap.");
    }
    private New_KnownTaskRegion? Find(ulong address,int width)
    {
        ulong end=checked(address+(ulong)width);
        foreach(var region in new[]{task.Region,configuration.Region})
        {
            if(address<region.End&&region.Address<end)
            {
                if(address<region.Address||end>region.End)throw new InvalidOperationException("Access crosses an owned region boundary.");
                region.EnsureLive();return region;
            }
        }
        return null;
    }
    public uint Read32(ulong address)
    {var region=Find(address,4);return region is null?external.Read32(address):region.Read32(checked((int)(address-region.Address)));}
    public ulong Read64(ulong address)
    {var region=Find(address,8);return region is null?external.Read64(address):region.Read64(checked((int)(address-region.Address)));}
    public void Write32(ulong address,uint value)
    {var region=Find(address,4);if(region is null)external.Write32(address,value);else region.Write32(checked((int)(address-region.Address)),value);}
}

/// NEW sparse business-state bridge, not native522654 load or7e6212 setter.
/// Fresh constructor zeros never authorize an absent persisted key. The supplied
/// owner callback must validate its current lifetime and actual key on every read.
public sealed class New_PlayerSparseTaskReadBridge
{
    private readonly Recovered_PlayerTaskStorage task;
    private readonly Func<int,int> readCurrent;
    public Recovered_PlayerTaskConfiguration Configuration {get;}
    public New_PlayerSparseTaskReadBridge(Recovered_PlayerTaskStorage task,
        Recovered_PlayerTaskConfiguration configuration,Func<int,int> readCurrent)
    {
        this.task=task??throw new ArgumentNullException(nameof(task));
        Configuration=configuration??throw new ArgumentNullException(nameof(configuration));
        this.readCurrent=readCurrent??throw new ArgumentNullException(nameof(readCurrent));
        _=Configuration.GetConfiguration7e6cd4(); // same normally loaded Host instance
    }
    public int ReadWithoutMaterializing(int key)
    {
        task.Region.EnsureLive();
        if(key<0||key>65535)throw new ArgumentOutOfRangeException(nameof(key));
        return readCurrent(key);
    }
    public int ReadCurrent(int key)
    {
        task.Region.EnsureLive();
        if(key<0||key>65535)throw new ArgumentOutOfRangeException(nameof(key));
        int value=ReadWithoutMaterializing(key); // mandatory fresh authority/value; no missing=0
        task.Region.Write32(checked(key*4),unchecked((uint)value));
        return unchecked((int)task.Region.Read32(checked(key*4)));
    }
}

/// Expected NEW availability failure only. Identity/provider execution faults use
/// their original exceptions and must not be mistaken for an incomplete Player.
public sealed class New_PlayerTaskValueUnavailableException(int key,string reason):InvalidOperationException($"mobile_task_value_unavailable:{key}:{reason}")
{public int Key {get;}=key;public string Reason {get;}=reason;}
