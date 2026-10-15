using Jianxia2.Server.GS.GlobalMissionArray;
int checks = 0;
void Check(bool value) { if (!value) throw new Exception($"check {checks + 1}"); ++checks; }
void Throws<T>(Action action) where T : Exception { try { action(); } catch (T) { ++checks; return; } throw new Exception("missing rejection"); }
var owner = new Recovered_GlobalMissionArray();
Check(owner.ActiveCountAt6ef0ce() == 0);
Check(owner.FreeChainCount == 49 && owner.ActiveChainCount == 0);
int cursor = 0;
for (int expected = 49; expected >= 1; --expected) { cursor = owner.ReadFreeSuccessor(cursor); if (cursor != expected) throw new Exception("free order"); }
Check(owner.ReadFreeSuccessor(cursor) == 0);
Check(owner.ReadActiveSuccessor(0) == 0);
Check(owner.ReadFreeSuccessor(-1) == 0 && owner.ReadFreeSuccessor(50) == 0);
Check(owner.ReadConstructedByte(8) == 49 && owner.ReadConstructedByte(0x10) == 49);
for (int i = 0x18; i < 0x1b0; ++i) if (owner.ReadConstructedByte(i) != 0) throw new Exception("pointer clear");
for (int i = 0x1d0; i < 0xb30; ++i) if (owner.ReadConstructedByte(i) != 0) throw new Exception("derived clear");
Check(true);
Throws<ArgumentOutOfRangeException>(() => owner.ReadConstructedByte(0x1b0));
Check(owner.RunNeverOpenedAt6eeb1e() == 0 && owner.RunNeverOpenedAt6eeb1e() == 0);
Throws<NotSupportedException>(() => owner.RequestOpenUnsupported(7));
Check(owner.ActiveCountAt6ef0ce() == 0 && owner.FreeChainCount == 49);
Throws<InvalidOperationException>(() => owner.RunNeverOpenedAt6eeb1e());
Check(new Recovered_GlobalMissionArray().RunNeverOpenedAt6eeb1e() == 0);
Console.WriteLine($"PASS {checks} checks");
