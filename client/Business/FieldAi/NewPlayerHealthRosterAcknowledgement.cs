namespace Jianxia2.Client.Business.FieldAi;
// Local presentation prerequisite only, not server authentication or a receive acknowledgement.
// Only Main's successfully awaited LAST RosterAck send completes the bound entry.
internal sealed class NewPlayerHealthRosterAcknowledgement
{
 private long connectionGeneration,mapEpoch;private object? transport;private bool complete;
 internal void Bind(long generation,object connection,long epoch)
 {ArgumentNullException.ThrowIfNull(connection);if(generation<1||epoch<1)throw new InvalidDataException("player_health_roster_ack_scope");connectionGeneration=generation;transport=connection;mapEpoch=epoch;complete=false;}
 internal bool Complete(long generation,object connection,long epoch)
 {if(transport is null||generation!=connectionGeneration||!ReferenceEquals(connection,transport)||epoch!=mapEpoch)return false;complete=true;return true;}
 internal bool Matches(long generation,object connection,long epoch)=>complete&&transport is not null&&generation==connectionGeneration&&ReferenceEquals(connection,transport)&&epoch==mapEpoch;
 internal void Clear(){transport=null;connectionGeneration=mapEpoch=0;complete=false;}
}
