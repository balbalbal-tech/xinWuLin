from pathlib import Path
import subprocess,json,hashlib,os
r=Path(__file__).resolve().parent;p=r/'source/server/GS/PlayerPreCheckerNotifications/Recovered_PlayerPreCheckerNotifications.cs';original=p.read_bytes()
mutations=[
 ('notify-opcode','packet[0] = 0x32;','packet[0] = 0x33;','notify exact packed six byte raw payload'),
 ('notify-padding','stackalloc byte[6]','stackalloc byte[7]','notify exact packed six byte raw payload'),
 ('subtype-checked','unchecked((byte)subtype)','checked((byte)subtype)','notify subtype truncates all upper bits'),
 ('value-big-endian','WriteInt32LittleEndian(packet[2..6], capturedValue)','WriteInt32BigEndian(packet[2..6], capturedValue)','notify exact packed six byte raw payload'),
 ('captured-link-lost','sender.Invoke(capturedSender, capturedLink, packet);','sender.Invoke(capturedSender, 0, packet);','notify exact packed six byte raw payload'),
 ('notify-cache-sender','if (ReadSender() == 0) return;\n        ulong capturedSender = ReadSender(); // fresh GOT and pointer, no second guard','ulong capturedSender = ReadSender();\n        if (capturedSender == 0) return;','notify fresh second global and sender are invocation identity'),
 ('notify-second-zero-guard','sender.Invoke(capturedSender, capturedLink, packet);','if (capturedSender != 0) sender.Invoke(capturedSender, capturedLink, packet);','notify first nonzero second zero still invokes boundary'),
 ('notify-drop-first-guard','if (ReadSender() == 0) return;\n        ulong capturedSender = ReadSender(); // fresh GOT and pointer, no second guard','ulong capturedSender = ReadSender(); // MUTATION lacks first zero skip','notify first sender zero is normal single probe skip'),
 ('status-opcode','packet[0] = 0x8d;','packet[0] = 0x8e;','status exact packed thirteen byte raw fields'),
 ('status-padding','stackalloc byte[13]','stackalloc byte[14]','status exact packed thirteen byte raw fields'),
 ('status-wrong-field','packet[5..9], memory.Read32(checked(player + 0x683c))','packet[5..9], memory.Read32(checked(player + 0x6838))','status exact packed thirteen byte raw fields'),
 ('status-fields-out-of-order','BinaryPrimitives.WriteUInt32LittleEndian(packet[1..5], memory.Read32(checked(player + 0x6838)));\n        BinaryPrimitives.WriteUInt32LittleEndian(packet[5..9], memory.Read32(checked(player + 0x683c)));','BinaryPrimitives.WriteUInt32LittleEndian(packet[5..9], memory.Read32(checked(player + 0x683c)));\n        BinaryPrimitives.WriteUInt32LittleEndian(packet[1..5], memory.Read32(checked(player + 0x6838)));','status reads fields before probes and final link after second sender'),
 ('status-probe-before-payload','packet[0] = 0x8d;','packet[0] = 0x8d;\n        if (ReadSender() == 0) return;','status unknown payload fails before even zero sender probe'),
 ('status-cache-sender','if (ReadSender() == 0) return; // payload reads have already occurred\n        ulong capturedSender = ReadSender();','ulong capturedSender = ReadSender();\n        if (capturedSender == 0) return;','status fresh second sender from different global'),
 ('status-early-link','ulong capturedSender = ReadSender();\n        int recipient = unchecked((int)memory.Read32(checked(player + 0x2fc))); // AFTER second sender','int recipient = unchecked((int)memory.Read32(checked(player + 0x2fc)));\n        ulong capturedSender = ReadSender();','status reads fields before probes and final link after second sender'),
 ('status-negative-link-filter','sender.Invoke(capturedSender, recipient, packet);','if (recipient >= 0) sender.Invoke(capturedSender, recipient, packet);','status negative recipient is not filtered'),
 ('status-second-zero-before-link','ulong capturedSender = ReadSender();\n        int recipient','ulong capturedSender = ReadSender();\n        if (capturedSender == 0) return;\n        int recipient','status second zero missing recipient fails before Invoke'),
 ('status-second-zero-before-invoke','sender.Invoke(capturedSender, recipient, packet);','if (capturedSender != 0) sender.Invoke(capturedSender, recipient, packet);','status second zero still reads recipient then invokes zero'),
 ('status-null-player-shortcut','public void Status64926e(ulong sourceThis, ulong player)\n    {','public void Status64926e(ulong sourceThis, ulong player)\n    {\n        if (player == 0) return;','status no implicit Player null guard'),
 ('adapter-notify-noop','=> notifications.Notify64f77a(sourceThis, link, subtype, value);','=> _ = sourceThis;','real daily caller sends32 before latch clear and counter'),
 ('adapter-status-noop','=> notifications.Status64926e(sourceThis, player);','=> _ = sourceThis;','date reset does not fabricate zero status fields'),
 ('adapter-first-business-noop','=> remaining.Call4e6e18(player, savedRegionTime);','=> _ = player;','remaining business exception still stops at reached boundary'),
 ('adapter-second-business-noop','=> remaining.Call4e6ea8(player, savedRegionTime);','=> _ = player;','remaining timed business calls retain saved T and order'),
 ('adapter-level-business-noop','=> remaining.Call4e6c82(player);','=> _ = player;','remaining level business call stays mandatory'),
]
env=os.environ.copy();env.update(DOTNET_CLI_HOME=str(r/'dotnet-home'),NUGET_PACKAGES=str(r/'nuget-packages'),MSBUILDDISABLENODEREUSE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1')
d='/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet';results=[]
try:
 for name,before,after,failure in mutations:
  source=original.decode();assert source.count(before)==1,(name,source.count(before));p.write_text(source.replace(before,after))
  with (r/f'logs/negative-{name}-build.log').open('w') as f:
   build=subprocess.run([d,'build','source/tests/GsPlayerPreCheckerNotifications/GsPlayerPreCheckerNotifications.csproj','-c','Debug','--configfile','source/NuGet.Config','-m:1','-nr:false','-p:UseSharedCompilation=false'],cwd=r,env=env,stdout=f,stderr=subprocess.STDOUT).returncode
  assert build==0,(name,'build failed')
  dll=r/'source/tests/GsPlayerPreCheckerNotifications/bin/Debug/net8.0/GsPlayerPreCheckerNotifications.dll';module=dll.parent/'GsFoundation.PlayerPreCheckerNotifications.dll'
  with (r/f'logs/negative-{name}-run.log').open('w') as f:code=subprocess.run([d,str(dll)],cwd=r,env=env,stdout=f,stderr=subprocess.STDOUT).returncode
  log=(r/f'logs/negative-{name}-run.log').read_text();assert code==1 and f'FAIL {failure}:' in log,(name,code,log)
  results.append({'mutation':name,'buildExit':build,'runExit':code,'expectedFailure':failure,'sourceSha256':hashlib.sha256(p.read_bytes()).hexdigest(),'testDllSha256':hashlib.sha256(dll.read_bytes()).hexdigest(),'mutatedModuleDllSha256':hashlib.sha256(module.read_bytes()).hexdigest()})
  (r/'logs/negatives.json').write_text(json.dumps(results,indent=2)+'\n');print('KILLED',name,flush=True)
finally:p.write_bytes(original)
print('killed',len(results),'mutations; original source restored')
