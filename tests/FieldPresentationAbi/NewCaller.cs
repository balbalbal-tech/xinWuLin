using Jianxia2.Shared.ConfiguredWorld;
using System.Security.Cryptography;
var scope=new NewFieldMapScopedScope(1,9,NewConfiguredWorldContract.RuntimeMapId(9),1,new string('a',32),new string('b',64));
var poll=new NewFieldMapScopedPoll(4,NewConfiguredMapScopedFieldPresentation.Mode,1,scope,1,0);
var pose=new NewFieldMapScopedPose(1,1185,4058,1,1,1,0,0,false,"NEW-Chase","SourceBoundOriginal");
var cue=new NewFieldMapScopedCue(1,1,1,1,1,74,1,"act","SourceBoundOriginal",0,500,500);
var fact=new NewFieldWindupPresentationRow(1,1,1,1,1,1,1,0,500);
var legacy=NewConfiguredMapScopedFieldPresentation.Split(poll,1,new[]{pose},new[]{cue});
var explicitNull=NewConfiguredMapScopedFieldPresentation.Split(poll,1,new[]{pose},new[]{cue},null);
if(!NewConfiguredMapScopedFieldPresentation.Encode(legacy[0]).SequenceEqual(NewConfiguredMapScopedFieldPresentation.Encode(explicitNull[0])))throw new Exception("legacy_null_bytes");
var parts=NewConfiguredMapScopedFieldPresentation.Split(poll,1,new[]{pose},new[]{cue},new[]{fact});
if(parts[0].Windups is not {Length:1}||parts[0].Windups[0]!=fact)throw new Exception("lost_windup");
var decoded=NewConfiguredMapScopedFieldPresentation.Decode(NewConfiguredMapScopedFieldPresentation.Encode(parts[0]));
if(decoded.Windups is not {Length:1}||decoded.Windups[0]!=fact)throw new Exception("roundtrip_windup");
try{_=NewConfiguredMapScopedFieldPresentation.Split(poll,1,new[]{pose},new[]{cue},new[]{fact with{RemainingMilliseconds=0}});throw new Exception("invalid_accepted");}catch(InvalidDataException){}
Console.WriteLine("PASS_NEW_FIVE_PARAMETER_REGRESSION 4 checks");
