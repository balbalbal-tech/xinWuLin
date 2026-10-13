
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005330c8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x17fa>:
  5330c8:	55                   	push   rbp
  5330c9:	48 89 e5             	mov    rbp,rsp
  5330cc:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5330d0:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  5330d3:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  5330d6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5330da:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  5330e1:	3c 04                	cmp    al,0x4
  5330e3:	7e 0a                	jle    5330ef <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1821>
  5330e5:	b8 00 00 00 00       	mov    eax,0x0
  5330ea:	e9 b9 00 00 00       	jmp    5331a8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18da>
  5330ef:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5330f2:	8b 05 b0 24 96 01    	mov    eax,DWORD PTR [rip+0x19624b0]        # 1e955a8 <_ZN16KPlayerSyncCheck13ms_eSyncTypesE@@Base+0x48>
  5330f8:	89 d1                	mov    ecx,edx
  5330fa:	29 c1                	sub    ecx,eax
  5330fc:	89 c8                	mov    eax,ecx
  5330fe:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  533101:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  533105:	78 0b                	js     533112 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1844>
  533107:	8b 05 9f 24 96 01    	mov    eax,DWORD PTR [rip+0x196249f]        # 1e955ac <_ZN16KPlayerSyncCheck13ms_eSyncTypesE@@Base+0x4c>
  53310d:	39 45 fc             	cmp    DWORD PTR [rbp-0x4],eax
  533110:	7e 0a                	jle    53311c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x184e>
  533112:	b8 00 00 00 00       	mov    eax,0x0
  533117:	e9 8c 00 00 00       	jmp    5331a8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18da>
  53311c:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  53311f:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  533122:	89 c2                	mov    edx,eax
  533124:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  533128:	48 63 c9             	movsxd rcx,ecx
  53312b:	48 81 c1 b0 00 00 00 	add    rcx,0xb0
  533132:	66 89 54 48 08       	mov    WORD PTR [rax+rcx*2+0x8],dx
  533137:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  53313b:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  533142:	0f be c0             	movsx  eax,al
  533145:	8d 0c 00             	lea    ecx,[rax+rax*1]
  533148:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  53314b:	89 c2                	mov    edx,eax
  53314d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  533151:	48 63 c9             	movsxd rcx,ecx
  533154:	48 81 c1 d0 00 00 00 	add    rcx,0xd0
  53315b:	66 89 54 48 08       	mov    WORD PTR [rax+rcx*2+0x8],dx
  533160:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  533164:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  53316b:	0f be c0             	movsx  eax,al
  53316e:	01 c0                	add    eax,eax
  533170:	8d 48 01             	lea    ecx,[rax+0x1]
  533173:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  533176:	89 c2                	mov    edx,eax
  533178:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  53317c:	48 63 c9             	movsxd rcx,ecx
  53317f:	48 81 c1 d0 00 00 00 	add    rcx,0xd0
  533186:	66 89 54 48 08       	mov    WORD PTR [rax+rcx*2+0x8],dx
  53318b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  53318f:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  533196:	8d 50 01             	lea    edx,[rax+0x1]
  533199:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  53319d:	88 90 bc 01 00 00    	mov    BYTE PTR [rax+0x1bc],dl
  5331a3:	b8 01 00 00 00       	mov    eax,0x1
  5331a8:	c9                   	leave
  5331a9:	c3                   	ret
