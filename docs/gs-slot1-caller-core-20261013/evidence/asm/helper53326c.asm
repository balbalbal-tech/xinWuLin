
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000053326c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x199e>:
  53326c:	55                   	push   rbp
  53326d:	48 89 e5             	mov    rbp,rsp
  533270:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  533274:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  533277:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  53327b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  53327f:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  533286:	3c 04                	cmp    al,0x4
  533288:	7e 0a                	jle    533294 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x19c6>
  53328a:	b8 00 00 00 00       	mov    eax,0x0
  53328f:	e9 b4 01 00 00       	jmp    533448 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1b7a>
  533294:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  533297:	83 f8 0f             	cmp    eax,0xf
  53329a:	0f 85 a3 01 00 00    	jne    533443 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1b75>
  5332a0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5332a4:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  5332ab:	0f be c0             	movsx  eax,al
  5332ae:	ba 05 00 00 00       	mov    edx,0x5
  5332b3:	89 d1                	mov    ecx,edx
  5332b5:	29 c1                	sub    ecx,eax
  5332b7:	89 c8                	mov    eax,ecx
  5332b9:	83 f8 03             	cmp    eax,0x3
  5332bc:	0f 8e 7a 01 00 00    	jle    53343c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1b6e>
  5332c2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5332c6:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  5332ca:	48 89 90 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],rdx
  5332d1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5332d5:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  5332dc:	0f be c0             	movsx  eax,al
  5332df:	8d 14 00             	lea    edx,[rax+rax*1]
  5332e2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5332e6:	48 63 d2             	movsxd rdx,edx
  5332e9:	48 81 c2 d0 00 00 00 	add    rdx,0xd0
  5332f0:	66 c7 44 50 08 0a 00 	mov    WORD PTR [rax+rdx*2+0x8],0xa
  5332f7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5332fb:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  533302:	0f be c0             	movsx  eax,al
  533305:	01 c0                	add    eax,eax
  533307:	8d 48 01             	lea    ecx,[rax+0x1]
  53330a:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  53330e:	48 b8 00 00 00 00 ff ff 00 00 	movabs rax,0xffff00000000
  533318:	48 21 d0             	and    rax,rdx
  53331b:	48 c1 e8 20          	shr    rax,0x20
  53331f:	89 c2                	mov    edx,eax
  533321:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  533325:	48 63 c9             	movsxd rcx,ecx
  533328:	48 81 c1 d0 00 00 00 	add    rcx,0xd0
  53332f:	66 89 54 48 08       	mov    WORD PTR [rax+rcx*2+0x8],dx
  533334:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  533338:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  53333f:	8d 50 01             	lea    edx,[rax+0x1]
  533342:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  533346:	88 90 bc 01 00 00    	mov    BYTE PTR [rax+0x1bc],dl
  53334c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  533350:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  533357:	0f be c0             	movsx  eax,al
  53335a:	8d 14 00             	lea    edx,[rax+rax*1]
  53335d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  533361:	48 63 d2             	movsxd rdx,edx
  533364:	48 81 c2 d0 00 00 00 	add    rdx,0xd0
  53336b:	66 c7 44 50 08 0e 00 	mov    WORD PTR [rax+rdx*2+0x8],0xe
  533372:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  533376:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  53337d:	0f be c0             	movsx  eax,al
  533380:	01 c0                	add    eax,eax
  533382:	8d 48 01             	lea    ecx,[rax+0x1]
  533385:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  533389:	25 00 00 ff ff       	and    eax,0xffff0000
  53338e:	48 c1 e8 10          	shr    rax,0x10
  533392:	89 c2                	mov    edx,eax
  533394:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  533398:	48 63 c9             	movsxd rcx,ecx
  53339b:	48 81 c1 d0 00 00 00 	add    rcx,0xd0
  5333a2:	66 89 54 48 08       	mov    WORD PTR [rax+rcx*2+0x8],dx
  5333a7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5333ab:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  5333b2:	8d 50 01             	lea    edx,[rax+0x1]
  5333b5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5333b9:	88 90 bc 01 00 00    	mov    BYTE PTR [rax+0x1bc],dl
  5333bf:	48 81 65 e8 ff ff 00 00 	and    QWORD PTR [rbp-0x18],0xffff
  5333c7:	90                   	nop
  5333c8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5333cc:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  5333d3:	0f be c0             	movsx  eax,al
  5333d6:	8d 0c 00             	lea    ecx,[rax+rax*1]
  5333d9:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  5333dc:	89 c2                	mov    edx,eax
  5333de:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5333e2:	48 63 c9             	movsxd rcx,ecx
  5333e5:	48 81 c1 d0 00 00 00 	add    rcx,0xd0
  5333ec:	66 89 54 48 08       	mov    WORD PTR [rax+rcx*2+0x8],dx
  5333f1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5333f5:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  5333fc:	0f be c0             	movsx  eax,al
  5333ff:	01 c0                	add    eax,eax
  533401:	8d 48 01             	lea    ecx,[rax+0x1]
  533404:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  533408:	89 c2                	mov    edx,eax
  53340a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  53340e:	48 63 c9             	movsxd rcx,ecx
  533411:	48 81 c1 d0 00 00 00 	add    rcx,0xd0
  533418:	66 89 54 48 08       	mov    WORD PTR [rax+rcx*2+0x8],dx
  53341d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  533421:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  533428:	8d 50 01             	lea    edx,[rax+0x1]
  53342b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  53342f:	88 90 bc 01 00 00    	mov    BYTE PTR [rax+0x1bc],dl
  533435:	b8 01 00 00 00       	mov    eax,0x1
  53343a:	eb 0c                	jmp    533448 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1b7a>
  53343c:	b8 00 00 00 00       	mov    eax,0x0
  533441:	eb 05                	jmp    533448 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1b7a>
  533443:	b8 00 00 00 00       	mov    eax,0x0
  533448:	c9                   	leave
  533449:	c3                   	ret
