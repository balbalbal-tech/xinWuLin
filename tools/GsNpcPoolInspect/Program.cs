using System.Buffers.Binary;using System.Runtime.CompilerServices;using System.Security.Cryptography;using System.Text.Json;using System.Text.Json.Serialization;
using Jianxia2.GS;using Jianxia2.Server.GS.Actors;using Jianxia2.Server.GS.Files;using Jianxia2.Server.GS.ConfigNpcPool;
[assembly:InternalsVisibleTo("GsNpcPoolInspect.Tests")]
namespace Jianxia2.Tools.GsNpcPoolInspect;
internal sealed record InputDigest(int Bytes,string Sha256);
internal sealed record InitializationSummary(New_NpcColdInitializationStatus Status,int? OriginalInitializerReturn,string? NewFailure,int CompletedConstructors,int PublishedSlots);
internal sealed record HeldSummary(Recovered_NpcColdPoolState State,New_NpcBlockAccounting Accounting,string ActualStorageDigest,int HeldSlots,int ReservedZeroSlots,int UnmaterializedSlots);
internal sealed record CleanupSummary(int ReleasedActualRoots,int UnlinkedRoots,int PreviouslyReleasedRoots,long ChildLiveBytesAfter,bool OwnershipViolationObserved,int ReleaseOrderCount,string ReleaseOrderSha256,bool OriginalNpcDestructorsExecuted,bool OriginalPoolCleanupExecuted);
internal sealed class Report
{
 public string Cli=>"GsNpcPoolInspect: NEW explicit owned-pool lifecycle probe";public bool ServerReady=>false;public bool FullServerReady=>false;
 public bool Success{get;set;}public int ExitCode{get;set;}=2;public string Stage{get;set;}="Arguments";public string? ErrorType{get;set;}public string? Error{get;set;}
 public string Usage=>"--settings-pak ABS_SETTINGS_S_PAK | --package-directory ABS_DIRECTORY; --profile ABS_GAME_SETTING_INI [--capacity-check-full] [--max-owned-roots 0..1990]";
 public InputDigest? OriginalPackage{get;set;}public InputDigest? OverrideFile{get;set;}public Recovered_NpcMaximumObservation? OriginalConfiguration{get;set;}public Recovered_NpcMaximumObservation? EffectiveConfiguration{get;set;}
 public string PreflightPolicy=>"NEW compact reader with MaximumOwnedRoots=0; no roots may be constructed";public InitializationSummary? OriginalPreflight{get;set;}public InitializationSummary? EffectivePreflight{get;set;}
 public bool Complete2000ProfileVerified{get;set;}public string SelectedStorageProfile=>"NEW compact runtime";public New_NpcColdPoolLimits? SelectedLimits{get;set;}public InitializationSummary? Initialization{get;set;}
 public HeldSummary? FirstBlock{get;set;}public HeldSummary? FinalHeldState{get;set;}public bool FullCapacityRequested{get;set;}public int ActualReservations{get;set;}public bool ObservedFull{get;set;}
 public bool CleanupAttempted{get;set;}public CleanupSummary? Cleanup{get;set;}public bool CleanupVerified{get;set;}public bool LiveOwnerReturned=>false;
 public bool SourceIndexSetupPerformed=>false;public bool SourceIdentityAssigned=>false;public bool ActorActivated=>false;public bool AiBodyExecuted=>false;public bool WorldRegistered=>false;
}
internal enum Fault { None,AfterConstruction,AfterFirstReservation }
internal static class Program
{
 private static readonly JsonSerializerOptions Json=new(){WriteIndented=true,Converters={new JsonStringEnumConverter()}};
 private static byte[] VirtualPath=>"\\settings\\game_setting.ini"u8.ToArray();
 private const string OriginalMemberSha="d23ccd853b3b1f3372d82257155a7208414f827c5b438f5a9087824b6589d264",ProfileSha="1eca4abab64e1807227cb9affee0115f5ea140b5075deab78d6cdd3667069fa8";
 internal static string Sha(ReadOnlySpan<byte> b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
 public static int Main(string[] args)
 {
  var r=Execute(args);try{Console.WriteLine(JsonSerializer.Serialize(r,Json));return r.ExitCode;}catch(IOException){return 74;}
 }
 private static InitializationSummary? Summary(New_NpcColdInitializationResult? x)=>x is {} v?new(v.Status,v.OriginalInitializerReturn,v.NewFailure,v.FirstBlock?.CompletedConstructors??0,v.FirstBlock?.PublishedSlots??0):null;
 private static void Fail(Report r,int exit,string stage,string message,string? type=null){r.Success=false;r.ExitCode=exit;r.Stage=stage;r.Error=message;r.ErrorType=type;}
 internal static Report Execute(string[] args,Fault fault=Fault.None)
 {
  var r=new Report();Recovered_ColdNpcPool? owner=null;bool workCompleted=false;int expectedOwned=0;
  try
  {
   var o=ExplicitInput.Parse(args);r.FullCapacityRequested=o.Full;r.Stage="ExplicitHostRead";
   byte[] package=ExplicitInput.Read(o.SettingsPak,ExplicitInput.MaximumPakBytes);r.OriginalPackage=new(package.Length,Sha(package));byte[] profile=ExplicitInput.Read(o.Profile,ExplicitInput.MaximumProfileBytes);r.OverrideFile=new(profile.Length,Sha(profile));
   r.Stage="PackageMount";var pak=new Recovered_KapkArchive(package);var mounts=new[]{new Recovered_PakMount(2,"cli-original-settings-pak",pak)};var original=new Recovered_GsFileSource(mounts,[]);
   var defaults=New_CompactRuntimeColdNpcPool.New_CompactRuntimeDefaultLimits();var preflight=defaults with{BlockLimits=defaults.BlockLimits! with{MaximumOwnedRoots=0}};
   r.Stage="OriginalConfigPreflight";var old=New_CompactRuntimeConfigNpcPool.New_InitializeFromFileSource(original,preflight).Result;r.OriginalConfiguration=old.Observation;r.OriginalPreflight=Summary(old.PoolInitialization);
   if(old.OwnedPool is not null){owner=old.OwnedPool;throw new InvalidOperationException("Zero-root preflight unexpectedly returned an owner");}
   if(old.Observation.GetterCallsCompleted!=7||old.Observation.OriginalGlobalConfigLoaderReturn!=1){Fail(r,2,"OriginalConfigRejected",old.NewFailure??old.Status.ToString());return r;}
   var effective=new Recovered_GsFileSource(mounts,[new(VirtualPath,profile,"cli-complete-2000-deployment-profile")]);
   r.Stage="OverrideConfigPreflight";var inspected=New_CompactRuntimeConfigNpcPool.New_InitializeFromFileSource(effective,preflight).Result;r.EffectiveConfiguration=inspected.Observation;r.EffectivePreflight=Summary(inspected.PoolInitialization);
   if(inspected.OwnedPool is not null){owner=inspected.OwnedPool;throw new InvalidOperationException("Zero-root preflight unexpectedly returned an owner");}
   if(inspected.Observation.GetterCallsCompleted!=7||inspected.Observation.OriginalGlobalConfigLoaderReturn!=1){Fail(r,2,"OverrideConfigRejected",inspected.NewFailure??inspected.Status.ToString());return r;}
   // This tool is intentionally for the complete proved deployment profile, not an arbitrary
   // maximum or INI import. The actual read observations above survive a policy refusal.
   var originalBytes=original.Read(VirtualPath).Bytes;
   if(originalBytes.Length!=141||Sha(originalBytes)!=OriginalMemberSha){Fail(r,2,"OriginalReferenceMismatch","Selected original member differs from the pinned complete source configuration");return r;}
   var marker="MaxNpcCount=60000"u8;int at=originalBytes.AsSpan().IndexOf(marker);byte[] expected=[..originalBytes.AsSpan(0,at),.."MaxNpcCount=2000"u8,..originalBytes.AsSpan(at+marker.Length)];
   if(profile.Length!=140||Sha(profile)!=ProfileSha||!profile.AsSpan().SequenceEqual(expected)){Fail(r,2,"CompleteProfileRejected","Require the complete original configuration with only MaxNpcCount changed to2000; actual source value and preflight refusal are preserved");return r;}
   r.Complete2000ProfileVerified=true;r.SelectedLimits=defaults with{BlockLimits=defaults.BlockLimits! with{MaximumOwnedRoots=o.MaximumOwnedRoots}};
   r.Stage="ActualInitialization";var made=New_CompactRuntimeConfigNpcPool.New_InitializeFromFileSource(effective,r.SelectedLimits);owner=made.OwnedPool;r.Initialization=Summary(made.Result.PoolInitialization);
   if(owner is null){Fail(r,2,"PoolInitializationRejected",made.Result.NewFailure??made.Result.Status.ToString());return r;}
   expectedOwned=199;r.FirstBlock=Capture(owner);if(fault==Fault.AfterConstruction)throw new InvalidOperationException("NEW test fault after actual first-block construction");
   if(o.Full)
   {
    r.Stage="ActualFullReservation";for(int i=0;i<=1990;i++){
     var a=owner.Recovered_ReserveLocalIndexAt4d5f80();if(a.Status==New_NpcColdReservationStatus.Full){r.ObservedFull=true;break;}
     if(a.Status!=New_NpcColdReservationStatus.ReservedLocalIndex){Fail(r,2,"CapacityReservationStopped",a.BlockMaterialization?.NewFailure??a.Status.ToString());return r;}
     r.ActualReservations++;expectedOwned=owner.ReadCurrentState().ActualOwnedRoots;if(fault==Fault.AfterFirstReservation)throw new InvalidOperationException("NEW test fault after actual local reservation");
    }
    if(!r.ObservedFull||r.ActualReservations!=1990)throw new InvalidOperationException("Actual full-capacity invariant failed");
   }
   r.FinalHeldState=Capture(owner);expectedOwned=r.FinalHeldState.State.ActualOwnedRoots;workCompleted=true;r.Stage="OwnedStateCaptured";
  }
  catch(ArgumentException ex){Fail(r,64,r.Stage,"Invalid parameters or explicit ordinary-file contract",ex.GetType().Name);}
  catch(Exception ex)when(ex is IOException or UnauthorizedAccessException){Fail(r,66,r.Stage,"Explicit host input could not be read",ex.GetType().Name);}
  catch(Recovered_KapkException ex){Fail(r,2,r.Stage,"Selected package input was rejected; no fallback",ex.GetType().Name);}
  catch(Exception ex)when(ex is InvalidOperationException or OutOfMemoryException){Fail(r,70,r.Stage,"NEW managed operation stopped",ex.GetType().Name);}
  finally
  {
   if(owner is not null){r.CleanupAttempted=true;try{
    // Capture on a partial operation too. Failure here must not prevent actual owner release.
    try{expectedOwned=owner.ReadCurrentState().ActualOwnedRoots;r.FinalHeldState??=Capture(owner);}catch(Exception ex)when(ex is InvalidOperationException or OutOfMemoryException){Fail(r,70,"HeldStateCaptureFailed","Unable to capture held state before cleanup",ex.GetType().Name);workCompleted=false;}
    var released=owner.New_DisposeOwnedRoots();owner=null;
    r.Cleanup=new(released.ReleasedActualRoots,released.UnlinkedRoots,released.PreviouslyReleasedRoots,released.ChildLiveBytesAfter,released.OwnershipViolationObserved,released.ReverseOwnerReleaseRawIndices.Count,ReleaseDigest(released.ReverseOwnerReleaseRawIndices),released.OriginalNpcDestructorsExecuted,released.OriginalPoolCleanupExecuted);
    r.CleanupVerified=released.ReleasedActualRoots==expectedOwned&&released.UnlinkedRoots==expectedOwned&&released.PreviouslyReleasedRoots==0&&released.ChildLiveBytesAfter==0&&!released.OwnershipViolationObserved;
    if(!r.CleanupVerified){Fail(r,70,"CleanupVerificationFailed","Actual cleanup receipt did not match held ownership");workCompleted=false;}
   }catch(Exception ex)when(ex is InvalidOperationException or OutOfMemoryException){Fail(r,70,"CleanupFailed","Actual owner cleanup or receipt projection failed",ex.GetType().Name);workCompleted=false;}}
   if(workCompleted&&r.CleanupVerified){r.Success=true;r.ExitCode=0;r.Stage="ActualOwnershipReleased";}
  }
  return r;
 }
 private static string ReleaseDigest(IReadOnlyList<int> indices)
 {
  using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);Span<byte> slot=stackalloc byte[4];foreach(int raw in indices){BinaryPrimitives.WriteInt32LittleEndian(slot,raw);hash.AppendData(slot);}return Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
 }
 private static HeldSummary Capture(Recovered_ColdNpcPool owner)
 {
  var state=owner.ReadCurrentState();var accounting=owner.ReadActualBlockAccounting();using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);Span<byte> bytes=stackalloc byte[24];int held=0,zero=0,missing=0;
  for(int raw=0;raw<state.TotalAt08;raw++){
   bytes.Clear();var s=owner.Recovered_InspectRawStorageIndex(raw);BinaryPrimitives.WriteInt32LittleEndian(bytes,raw);BinaryPrimitives.WriteInt32LittleEndian(bytes[4..],(int)s.State);
   if(s.BorrowedActualRoot is {} root){held++;BinaryPrimitives.WriteInt32LittleEndian(bytes[8..],root.CurrentIndexAt0c);BinaryPrimitives.WriteUInt32LittleEndian(bytes[12..],root.CurrentIdentityAt08);BinaryPrimitives.WriteInt32LittleEndian(bytes[16..],root.CurrentKindAt15c);BinaryPrimitives.WriteUInt32LittleEndian(bytes[20..],root.CurrentFrameStampAt18e8);}else if(s.State==New_OwnedNpcStorageState.ReservedBlockZero)zero++;else if(s.State==New_OwnedNpcStorageState.UnmaterializedBlock)missing++;hash.AppendData(bytes);
  }
  return new(state,accounting,Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant(),held,zero,missing);
 }
}
