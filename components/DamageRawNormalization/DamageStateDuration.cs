namespace Jianxia2.SourceComponents;
public interface IDamageStateDurationCalls
{
    int Family5d739c(int skillId);
    int Source990Get4f3770(int key);
    int ReadFrame1c();
    int SkillSelector10(int selector);
    int SourceAttribute(int id);
    int TargetAttribute(int id);
    int TargetIndex0c();
    void Register70f3a4(StateRegistrationCall call);
}
public readonly record struct StateRegistrationCall(int TargetIndex,int SkillId,int Level,
    ReadOnlyMemory<byte> Items,int Count,int Duration,int Argument8,int Argument9,int Argument10,
    int SourceIndex,int Argument12,int Argument13);
public enum StateDurationStop { NoAcceptedItems, ZeroDuration, RegistrationCalled }
public sealed class DamageStateDuration
{
    public bool Started{get;private set;} public bool Faulted{get;private set;}
    public int? Duration{get;private set;}
    public StateDurationStop RunReached5c58cf(int acceptedCount,int savedSkillType,int skillId,
        int sharedDurationD4,int level,int reachedSourceIndex,ReadOnlyMemory<byte> acceptedItems,
        IDamageStateDurationCalls calls)
    {
        if(Started)throw new InvalidOperationException("NEW one-shot duration continuation.");
        if(acceptedCount<0||acceptedCount>20||acceptedItems.Length<acceptedCount*8)
            throw new ArgumentException("NEW complete finite accepted-item domain.");
        Started=true;
        try
        {
            if(acceptedCount==0)return StateDurationStop.NoAcceptedItems;
            int duration;
            if(savedSkillType==3||savedSkillType==25)duration=-1;
            else if(calls.Source990Get4f3770(calls.Family5d739c(skillId))>65534)
                duration=unchecked(int.MaxValue-calls.ReadFrame1c());
            else
            {
                duration=sharedDurationD4;int percent=0;
                int selector18=calls.SkillSelector10(0x18);
                if(selector18==0)percent=unchecked(percent+calls.TargetAttribute(0x3f));
                else if(selector18==1){int first=calls.TargetAttribute(0x3e);percent=unchecked(percent+unchecked(first-calls.TargetAttribute(0x115)));}
                percent=unchecked(percent+calls.SourceAttribute(0x10c));
                percent=unchecked(percent-calls.SourceAttribute(0x10d));
                percent=unchecked(percent-calls.TargetAttribute(0x11a));
                percent=unchecked(percent+calls.Source990Get4f3770(calls.Family5d739c(skillId)));
                int selector6=calls.SkillSelector10(6);
                if(selector6==8)percent=unchecked(percent+calls.SourceAttribute(0xdc));
                else if(selector6==10)percent=unchecked(percent+calls.SourceAttribute(0xdd));
                else if(selector6>15&&selector6<=19)percent=unchecked(percent+calls.SourceAttribute(0x170));
                if(savedSkillType==10)percent=unchecked(percent+calls.SourceAttribute(0x7d));
                percent=unchecked(percent*calls.SkillSelector10(0x22))/1000;
                duration=unchecked(duration*unchecked(100+percent))/100;
                if(duration>0)
                {
                    int maximum=unchecked(calls.SkillSelector10(0x23)*18);
                    if(maximum>0&&duration>maximum)duration=maximum;
                }
                else if(duration<0)duration=0;
            }
            Duration=duration;
            int argument12=calls.SkillSelector10(7)==0?1:0;
            if(duration==0)return StateDurationStop.ZeroDuration;
            int outputSkill=calls.SkillSelector10(0);
            int target=calls.TargetIndex0c();
            calls.Register70f3a4(new(target,outputSkill,level,acceptedItems,acceptedCount,duration,1,1,0,reachedSourceIndex,argument12,0));
            return StateDurationStop.RegistrationCalled;
        }
        catch{Faulted=true;throw;}
    }
}
