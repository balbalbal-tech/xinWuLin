namespace Jianxia2.Server.GS.SendBuffer;

// NEW value representation of a known, valid contiguous native buffer. This
// module neither owns memory nor sends bytes. Corrupt pointers/COM ownership are
// outside this bounded domain; allocation/socket observations are supplied.
public readonly record struct Recovered_BufferState(bool Allocated, bool ResizeInterface, uint Capacity, uint BufferedBytes);
public enum Recovered_AppendDecision { Reject, InitializeBuffer, AppendToBuffer, DrainBuffer, NeedDrainResult, AllocateOversizeBuffer }
public readonly record struct Recovered_InitializationObservation(bool Allocated, int? QueryHResult, bool? ResizeInterface, uint? ActualCapacity);
public readonly record struct Recovered_InitializationResult(bool? Success, Recovered_BufferState State, bool ReleaseNewBuffer, string Boundary);
public readonly record struct Recovered_DrainObservation(int? ResizeResult, int? SendResult, int? ResetResult);
public readonly record struct Recovered_DrainResult(bool? Success, Recovered_BufferState State,
    bool SendAttempted, bool SendAccepted, string Boundary);
public readonly record struct Recovered_OversizeObservation(bool Allocated, bool? DataPointer, int? SendResult);
public readonly record struct Recovered_OversizeResult(bool? Success, bool ReleaseTemporaryBuffer, bool SendAttempted, string Boundary);

public static class Recovered_SendBuffer
{
    private static void Validate(Recovered_BufferState state)
    {
        if(state.BufferedBytes>state.Capacity||!state.Allocated&&(state.ResizeInterface||state.Capacity!=0||state.BufferedBytes!=0))
            throw new ArgumentException("unknown_or_invalid_native_buffer_observation");
    }

    // 4A6942..4A6A62. The equality branch appends; an exactly full buffer is NOT
    // drained merely for becoming full. The next oversized append can drain it.
    public static Recovered_AppendDecision PlanAppendAt4A6906(Recovered_BufferState state,
        bool socketPresent, bool payloadPresent, uint length)
    {
        Validate(state);
        if(!socketPresent||!payloadPresent||length==0)return Recovered_AppendDecision.Reject;
        if(!state.Allocated)return Recovered_AppendDecision.InitializeBuffer;
        return (ulong)state.BufferedBytes+length<=state.Capacity
            ?Recovered_AppendDecision.AppendToBuffer:Recovered_AppendDecision.DrainBuffer;
    }

    // 4A697B allocation and 4A69CB QueryInterface remain opaque observations.
    // Failure after a new allocation releases it and zeros owner pointers at
    // 4A6BBD..4A6C63. HRESULT>=0, not HRESULT==0, passes the source branch.
    public static Recovered_InitializationResult ObserveInitializationAt4A697B(Recovered_InitializationObservation observation)
    {
        if(!observation.Allocated)return new(false,default,false,"allocation_failed");
        if(observation.QueryHResult is not int hr)return new(null,default,false,"query_result_unknown");
        if(hr<0)return new(false,default,true,"query_failed_release_new_buffer");
        if(observation.ResizeInterface is not bool resize||observation.ActualCapacity is not uint capacity)
            return new(null,default,false,"initialized_buffer_observation_unknown");
        return new(true,new(true,resize,capacity,0),false,"initialized");
    }

    // 4A6A7E..4A6AA1: only a successful drain permits considering the incoming
    // bytes. A payload larger than total capacity uses its own direct buffer.
    public static Recovered_AppendDecision PlanAfterDrainAt4A6A88(Recovered_BufferState state,
        uint length, bool? drainSucceeded)
    {
        Validate(state);
        if(drainSucceeded is null)return Recovered_AppendDecision.NeedDrainResult;
        if(!drainSucceeded.Value)return Recovered_AppendDecision.Reject;
        if(!state.Allocated||state.BufferedBytes!=0||length==0)throw new ArgumentException("invalid_post_drain_observation");
        return length<=state.Capacity?Recovered_AppendDecision.AppendToBuffer:Recovered_AppendDecision.AllocateOversizeBuffer;
    }

    // The caller copies actual bytes first. This pure result only describes the
    // source cursor advance at4A6B6D..4A6B7F for the proven bounded state.
    public static Recovered_BufferState AfterObservedCopyAt4A6B7F(Recovered_BufferState state,uint length)
    {
        Validate(state);
        if(!state.Allocated||length==0||(ulong)state.BufferedBytes+length>state.Capacity)
            throw new ArgumentException("copy_not_admitted");
        return state with{BufferedBytes=state.BufferedBytes+length};
    }

    // 4A6C74..4A6D4D. Unknown observations cannot become successful results.
    // Send==1 then reset!=0 are separate requirements. A failed reset AFTER an
    // accepted send retains the cursor; do not invent a retry/idempotence policy.
    public static Recovered_DrainResult ObserveDrainAt4A6C74(Recovered_BufferState state,
        bool socketPresent,Recovered_DrainObservation observation)
    {
        Validate(state);
        if(!socketPresent)return new(false,state,false,false,"socket_absent");
        if(!state.Allocated||state.BufferedBytes==0)return new(true,state,false,false,"empty");
        if(!state.ResizeInterface)return new(null,state,false,false,"native_null_resize_dereference_not_emulated");
        if(observation.ResizeResult is not int resize)return new(null,state,false,false,"resize_result_unknown");
        if(resize==0)return new(false,state,false,false,"resize_failed");
        if(observation.SendResult is not int send)return new(null,state,false,false,"send_result_unknown");
        if(send!=1)return new(false,state,true,false,"send_not_one");
        if(observation.ResetResult is not int reset)return new(null,state,true,true,"reset_result_unknown");
        if(reset==0)return new(false,state,true,true,"reset_failed");
        return new(true,state with{BufferedBytes=0},true,true,"drained");
    }

    // 4A6AAB..4A6B51 plus common temporary release4A6B97..4A6BBD.
    // This observation says nothing about remote delivery or socket encryption.
    public static Recovered_OversizeResult ObserveOversizeAt4A6AB4(Recovered_OversizeObservation observation)
    {
        if(!observation.Allocated)return new(false,false,false,"allocation_failed");
        if(observation.DataPointer is not bool data)return new(null,false,false,"data_pointer_unknown");
        if(!data)return new(false,true,false,"data_pointer_absent");
        if(observation.SendResult is not int send)return new(null,false,false,"send_result_unknown");
        return new(send==1,true,true,send==1?"direct_send_accepted":"direct_send_not_one");
    }

    // Common append-failure cleanup4A6BBD..4A6C63 only destroys an owner
    // allocated by this invocation. Existing buffered data is not rolled back.
    public static Recovered_BufferState AfterAppendFailureAt4A6BBD(Recovered_BufferState state,bool allocatedThisCall)
    {
        Validate(state);
        return allocatedThisCall?default:state;
    }

    // 49B88E validates a single recipient; unlike the drain wrapper, an invalid
    // append index NEVER means broadcast. Caller supplies the actual socket bit.
    public static bool AppendRecipientAt49B88E(int index,int count,bool socketPresent,bool payloadPresent)
        =>index>=0&&index<count&&socketPresent&&payloadPresent;
}
