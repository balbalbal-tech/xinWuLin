namespace Jianxia2.Client.Business;

// Read-only client projection of the Host's current fetter deadline. The
// countdown never grants or removes the status; only a newer Host snapshot can.
internal sealed class ActiveSkillTargetStatusClock(Func<long> monotonicMilliseconds)
{
    private uint _character;
    private int _characterGeneration, _targetGeneration;
    private long _targetId, _deadline, _serverSample, _sampleAt, _latestAt;
    private bool _hasSample;

    internal long Observe(uint character,int characterGeneration,long targetId,int targetGeneration,
        int fetterCount,long deadline,long serverTime)
    {
        long now=Math.Max(_latestAt,monotonicMilliseconds());_latestAt=now;
        if(character==0||characterGeneration<=0||targetId<=0||targetGeneration<=0||fetterCount<=0||
            deadline<=0||serverTime<0||deadline<=serverTime)
        {Reset();return 0;}

        bool same=_hasSample&&character==_character&&characterGeneration==_characterGeneration&&
            targetId==_targetId&&targetGeneration==_targetGeneration;
        if(!same)
        {
            _character=character;_characterGeneration=characterGeneration;_targetId=targetId;_targetGeneration=targetGeneration;
            _deadline=deadline;_serverSample=serverTime;_sampleAt=now;_hasSample=true;
        }
        else if(serverTime>=_serverSample&&(serverTime>_serverSample||deadline!=_deadline))
        {
            _deadline=deadline;_serverSample=serverTime;_sampleAt=now;
        }

        long elapsed=now>=_sampleAt?now-_sampleAt:0;
        long duration=_deadline>_serverSample?_deadline-_serverSample:0;
        return elapsed>=duration?0:duration-elapsed;
    }

    internal void Reset()
    {
        _hasSample=false;_character=0;_characterGeneration=_targetGeneration=0;
        _targetId=_deadline=_serverSample=_sampleAt=0;
    }
}
