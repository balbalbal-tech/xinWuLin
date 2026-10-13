
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000531ff6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x728>:
  531ff6:	55                   	push   rbp
  531ff7:	48 89 e5             	mov    rbp,rsp
  531ffa:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  531ffe:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  532001:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  532004:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  532008:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  53200f:	3c 04                	cmp    al,0x4
  532011:	7e 0a                	jle    53201d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x74f>
  532013:	b8 00 00 00 00       	mov    eax,0x0
  532018:	e9 15 03 00 00       	jmp    532332 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa64>
  53201d:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  532020:	83 e8 0f             	sub    eax,0xf
  532023:	83 f8 32             	cmp    eax,0x32
  532026:	0f 87 8e 02 00 00    	ja     5322ba <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9ec>
  53202c:	89 c0                	mov    eax,eax
  53202e:	48 8d 14 85 00 00 00 00 	lea    rdx,[rax*4+0x0]
  532036:	48 8d 05 7b b8 e3 00 	lea    rax,[rip+0xe3b87b]        # 136d8b8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0xa3b8>
  53203d:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  532040:	48 63 d0             	movsxd rdx,eax
  532043:	48 8d 05 6e b8 e3 00 	lea    rax,[rip+0xe3b86e]        # 136d8b8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0xa3b8>
  53204a:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  53204e:	ff e0                	jmp    rax
  532050:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  532054:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  53205b:	0f be c0             	movsx  eax,al
  53205e:	ba 05 00 00 00       	mov    edx,0x5
  532063:	89 d1                	mov    ecx,edx
  532065:	29 c1                	sub    ecx,eax
  532067:	89 c8                	mov    eax,ecx
  532069:	83 f8 02             	cmp    eax,0x2
  53206c:	0f 8e 89 00 00 00    	jle    5320fb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82d>
  532072:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  532076:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  53207d:	0f be c0             	movsx  eax,al
  532080:	8d 14 00             	lea    edx,[rax+rax*1]
  532083:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  532087:	48 63 d2             	movsxd rdx,edx
  53208a:	48 81 c2 d0 00 00 00 	add    rdx,0xd0
  532091:	66 c7 44 50 08 0e 00 	mov    WORD PTR [rax+rdx*2+0x8],0xe
  532098:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  53209c:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  5320a3:	0f be c0             	movsx  eax,al
  5320a6:	01 c0                	add    eax,eax
  5320a8:	8d 48 01             	lea    ecx,[rax+0x1]
  5320ab:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  5320ae:	c1 e8 10             	shr    eax,0x10
  5320b1:	89 c2                	mov    edx,eax
  5320b3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5320b7:	48 63 c9             	movsxd rcx,ecx
  5320ba:	48 81 c1 d0 00 00 00 	add    rcx,0xd0
  5320c1:	66 89 54 48 08       	mov    WORD PTR [rax+rcx*2+0x8],dx
  5320c6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5320ca:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  5320d1:	8d 50 01             	lea    edx,[rax+0x1]
  5320d4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5320d8:	88 90 bc 01 00 00    	mov    BYTE PTR [rax+0x1bc],dl
  5320de:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  5320e1:	48 63 d0             	movsxd rdx,eax
  5320e4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5320e8:	48 89 90 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],rdx
  5320ef:	81 65 f0 ff ff 00 00 	and    DWORD PTR [rbp-0x10],0xffff
  5320f6:	e9 c6 01 00 00       	jmp    5322c1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f3>
  5320fb:	b8 00 00 00 00       	mov    eax,0x0
  532100:	e9 2d 02 00 00       	jmp    532332 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa64>
  532105:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  532109:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  532110:	0f be c0             	movsx  eax,al
  532113:	ba 05 00 00 00       	mov    edx,0x5
  532118:	89 d1                	mov    ecx,edx
  53211a:	29 c1                	sub    ecx,eax
  53211c:	89 c8                	mov    eax,ecx
  53211e:	83 f8 02             	cmp    eax,0x2
  532121:	0f 8e 85 00 00 00    	jle    5321ac <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8de>
  532127:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  53212b:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  532132:	0f be c0             	movsx  eax,al
  532135:	8d 14 00             	lea    edx,[rax+rax*1]
  532138:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  53213c:	48 63 d2             	movsxd rdx,edx
  53213f:	48 81 c2 d0 00 00 00 	add    rdx,0xd0
  532146:	66 c7 44 50 08 12 00 	mov    WORD PTR [rax+rdx*2+0x8],0x12
  53214d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  532151:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  532158:	0f be c0             	movsx  eax,al
  53215b:	01 c0                	add    eax,eax
  53215d:	8d 48 01             	lea    ecx,[rax+0x1]
  532160:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  532163:	c1 e8 10             	shr    eax,0x10
  532166:	89 c2                	mov    edx,eax
  532168:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  53216c:	48 63 c9             	movsxd rcx,ecx
  53216f:	48 81 c1 d0 00 00 00 	add    rcx,0xd0
  532176:	66 89 54 48 08       	mov    WORD PTR [rax+rcx*2+0x8],dx
  53217b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  53217f:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  532186:	8d 50 01             	lea    edx,[rax+0x1]
  532189:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  53218d:	88 90 bc 01 00 00    	mov    BYTE PTR [rax+0x1bc],dl
  532193:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  532197:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  53219a:	89 90 b0 00 00 00    	mov    DWORD PTR [rax+0xb0],edx
  5321a0:	81 65 f0 ff ff 00 00 	and    DWORD PTR [rbp-0x10],0xffff
  5321a7:	e9 15 01 00 00       	jmp    5322c1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f3>
  5321ac:	b8 00 00 00 00       	mov    eax,0x0
  5321b1:	e9 7c 01 00 00       	jmp    532332 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa64>
  5321b6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5321ba:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  5321c1:	0f be c0             	movsx  eax,al
  5321c4:	ba 05 00 00 00       	mov    edx,0x5
  5321c9:	89 d1                	mov    ecx,edx
  5321cb:	29 c1                	sub    ecx,eax
  5321cd:	89 c8                	mov    eax,ecx
  5321cf:	83 f8 02             	cmp    eax,0x2
  5321d2:	0f 8e 82 00 00 00    	jle    53225a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x98c>
  5321d8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5321dc:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  5321e3:	0f be c0             	movsx  eax,al
  5321e6:	8d 14 00             	lea    edx,[rax+rax*1]
  5321e9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5321ed:	48 63 d2             	movsxd rdx,edx
  5321f0:	48 81 c2 d0 00 00 00 	add    rdx,0xd0
  5321f7:	66 c7 44 50 08 16 00 	mov    WORD PTR [rax+rdx*2+0x8],0x16
  5321fe:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  532202:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  532209:	0f be c0             	movsx  eax,al
  53220c:	01 c0                	add    eax,eax
  53220e:	8d 48 01             	lea    ecx,[rax+0x1]
  532211:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  532214:	c1 e8 10             	shr    eax,0x10
  532217:	89 c2                	mov    edx,eax
  532219:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  53221d:	48 63 c9             	movsxd rcx,ecx
  532220:	48 81 c1 d0 00 00 00 	add    rcx,0xd0
  532227:	66 89 54 48 08       	mov    WORD PTR [rax+rcx*2+0x8],dx
  53222c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  532230:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  532237:	8d 50 01             	lea    edx,[rax+0x1]
  53223a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  53223e:	88 90 bc 01 00 00    	mov    BYTE PTR [rax+0x1bc],dl
  532244:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  532248:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  53224b:	89 90 b4 00 00 00    	mov    DWORD PTR [rax+0xb4],edx
  532251:	81 65 f0 ff ff 00 00 	and    DWORD PTR [rbp-0x10],0xffff
  532258:	eb 67                	jmp    5322c1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f3>
  53225a:	b8 00 00 00 00       	mov    eax,0x0
  53225f:	e9 ce 00 00 00       	jmp    532332 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa64>
  532264:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  532268:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  53226b:	89 90 b8 00 00 00    	mov    DWORD PTR [rax+0xb8],edx
  532271:	eb 4e                	jmp    5322c1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f3>
  532273:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  532276:	c1 f8 08             	sar    eax,0x8
  532279:	89 c2                	mov    edx,eax
  53227b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  53227f:	88 90 bc 00 00 00    	mov    BYTE PTR [rax+0xbc],dl
  532285:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  532288:	89 c2                	mov    edx,eax
  53228a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  53228e:	88 90 bd 00 00 00    	mov    BYTE PTR [rax+0xbd],dl
  532294:	eb 2b                	jmp    5322c1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f3>
  532296:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  532299:	89 c2                	mov    edx,eax
  53229b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  53229f:	66 89 90 be 00 00 00 	mov    WORD PTR [rax+0xbe],dx
  5322a6:	eb 19                	jmp    5322c1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f3>
  5322a8:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  5322ab:	89 c2                	mov    edx,eax
  5322ad:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5322b1:	66 89 90 c0 00 00 00 	mov    WORD PTR [rax+0xc0],dx
  5322b8:	eb 07                	jmp    5322c1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f3>
  5322ba:	b8 00 00 00 00       	mov    eax,0x0
  5322bf:	eb 71                	jmp    532332 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa64>
  5322c1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5322c5:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  5322cc:	0f be c0             	movsx  eax,al
  5322cf:	8d 0c 00             	lea    ecx,[rax+rax*1]
  5322d2:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  5322d5:	89 c2                	mov    edx,eax
  5322d7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5322db:	48 63 c9             	movsxd rcx,ecx
  5322de:	48 81 c1 d0 00 00 00 	add    rcx,0xd0
  5322e5:	66 89 54 48 08       	mov    WORD PTR [rax+rcx*2+0x8],dx
  5322ea:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5322ee:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  5322f5:	0f be c0             	movsx  eax,al
  5322f8:	01 c0                	add    eax,eax
  5322fa:	8d 48 01             	lea    ecx,[rax+0x1]
  5322fd:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  532300:	89 c2                	mov    edx,eax
  532302:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  532306:	48 63 c9             	movsxd rcx,ecx
  532309:	48 81 c1 d0 00 00 00 	add    rcx,0xd0
  532310:	66 89 54 48 08       	mov    WORD PTR [rax+rcx*2+0x8],dx
  532315:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  532319:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  532320:	8d 50 01             	lea    edx,[rax+0x1]
  532323:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  532327:	88 90 bc 01 00 00    	mov    BYTE PTR [rax+0x1bc],dl
  53232d:	b8 01 00 00 00       	mov    eax,0x1
  532332:	c9                   	leave
  532333:	c3                   	ret
