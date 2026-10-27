using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text.Json;
using XinWuLin.GenericNewQuest;
// Captured from the existing published GenericNewQuestCore60ece, not from the new recovery component.
public static class LegacyByteGolden
{
    public const string ExpectedSha256="f3c56a0390a60c078153bc554e1c91bdaf9db5be5a66676deeee00984425a8ea";
    public static byte[] Bytes()
    {
        var world=new WorldContext("golden-character",7,1,9,12,1,2,0,0,0,true);
        var npc=new NpcIdentity(100013421,13421,1003,1,new string('a',64));
        var monster=new MonsterIdentity(200000001,1,2001,1,new string('b',64));
        var death=new ConfirmedDeath("fixed-death",world.CharacterId,1,9,3,monster);
        var quest=new QuestState(1204,new string('c',64),QuestPhase.Completed,1,new string('d',32),2);
        var reward=new RewardReceipt(1204,quest.InstanceId,quest.SourceSha256,70,new string('e',64));
        var aggregate=new Aggregate(world.CharacterId,new string('f',64),3,world,ImmutableArray.Create(quest),ImmutableArray<DeathConsumption>.Empty,ImmutableArray.Create(reward));
        var tx=new QuestTransaction(new string('1',32),"Submit",2,new string('2',64),aggregate,Policy.Hash(aggregate),"");tx=tx with{TransactionSha256=Policy.Hash(tx)};
        return JsonSerializer.SerializeToUtf8Bytes(new{Policy.Version,World=world,Npc=npc,Monster=monster,Death=death,Consumed=new DeathConsumption(death,1205,new string('3',32)),Quest=quest,Reward=reward,Aggregate=aggregate,Transaction=tx,Ack=new JournalAck(CommitStatus.Applied,tx.TransactionSha256,tx.AfterSha256),Result=new OperationResult("Applied",aggregate,reward.ReceiptId),Actions=Enum.GetValues<ActionKind>(),Phases=Enum.GetValues<QuestPhase>(),Statuses=Enum.GetValues<CommitStatus>()});
    }
    public static string Hash()=>Convert.ToHexString(SHA256.HashData(Bytes())).ToLowerInvariant();
    public static void Verify(){if(Hash()!=ExpectedSha256)throw new InvalidDataException("legacy_contract_byte_golden_changed");}
}
