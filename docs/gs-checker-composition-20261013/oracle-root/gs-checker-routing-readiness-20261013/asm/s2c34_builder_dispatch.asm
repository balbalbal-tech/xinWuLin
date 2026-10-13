
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000064c262 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x1742>:
  64c262:	55                   	push   rbp
  64c263:	48 89 e5             	mov    rbp,rsp
  64c266:	53                   	push   rbx
  64c267:	48 81 ec f8 00 00 00 	sub    rsp,0xf8
  64c26e:	48 89 bd 28 ff ff ff 	mov    QWORD PTR [rbp-0xd8],rdi
  64c275:	48 89 b5 20 ff ff ff 	mov    QWORD PTR [rbp-0xe0],rsi
  64c27c:	89 95 1c ff ff ff    	mov    DWORD PTR [rbp-0xe4],edx
  64c282:	48 89 8d 10 ff ff ff 	mov    QWORD PTR [rbp-0xf0],rcx
  64c289:	44 89 85 0c ff ff ff 	mov    DWORD PTR [rbp-0xf4],r8d
  64c290:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  64c296:	83 e8 01             	sub    eax,0x1
  64c299:	48 98                	cdqe
  64c29b:	c1 e0 02             	shl    eax,0x2
  64c29e:	83 c0 0d             	add    eax,0xd
  64c2a1:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  64c2a4:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  64c2ab:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  64c2af:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  64c2b4:	0f 84 3b 01 00 00    	je     64c3f5 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x18d5>
  64c2ba:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  64c2be:	c6 00 34             	mov    BYTE PTR [rax],0x34
  64c2c1:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  64c2c4:	83 e8 01             	sub    eax,0x1
  64c2c7:	89 c2                	mov    edx,eax
  64c2c9:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  64c2cd:	89 50 01             	mov    DWORD PTR [rax+0x1],edx
  64c2d0:	48 8b 85 10 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf0]
  64c2d7:	48 89 c7             	mov    rdi,rax
  64c2da:	e8 eb db e6 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  64c2df:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  64c2e3:	89 42 05             	mov    DWORD PTR [rdx+0x5],eax
  64c2e6:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  64c2ea:	48 83 c0 09          	add    rax,0x9
  64c2ee:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  64c2f2:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  64c2f9:	eb 48                	jmp    64c343 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x1823>
  64c2fb:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  64c2fe:	48 98                	cdqe
  64c300:	48 c1 e0 02          	shl    rax,0x2
  64c304:	48 03 85 20 ff ff ff 	add    rax,QWORD PTR [rbp-0xe0]
  64c30b:	0f b7 10             	movzx  edx,WORD PTR [rax]
  64c30e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64c312:	66 89 10             	mov    WORD PTR [rax],dx
  64c315:	48 83 45 d8 02       	add    QWORD PTR [rbp-0x28],0x2
  64c31a:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  64c31d:	48 98                	cdqe
  64c31f:	48 01 c0             	add    rax,rax
  64c322:	48 83 c0 01          	add    rax,0x1
  64c326:	48 01 c0             	add    rax,rax
  64c329:	48 03 85 20 ff ff ff 	add    rax,QWORD PTR [rbp-0xe0]
  64c330:	0f b7 10             	movzx  edx,WORD PTR [rax]
  64c333:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64c337:	66 89 10             	mov    WORD PTR [rax],dx
  64c33a:	48 83 45 d8 02       	add    QWORD PTR [rbp-0x28],0x2
  64c33f:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  64c343:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  64c346:	3b 85 1c ff ff ff    	cmp    eax,DWORD PTR [rbp-0xe4]
  64c34c:	0f 9c c0             	setl   al
  64c34f:	84 c0                	test   al,al
  64c351:	75 a8                	jne    64c2fb <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x17db>
  64c353:	83 bd 0c ff ff ff 00 	cmp    DWORD PTR [rbp-0xf4],0x0
  64c35a:	74 28                	je     64c384 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x1864>
  64c35c:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  64c35f:	48 8b 9d 10 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xf0]
  64c366:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  64c36a:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  64c371:	41 b8 64 00 00 00    	mov    r8d,0x64
  64c377:	48 89 de             	mov    rsi,rbx
  64c37a:	48 89 c7             	mov    rdi,rax
  64c37d:	e8 c8 c0 ff ff       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  64c382:	eb 71                	jmp    64c3f5 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x18d5>
  64c384:	48 8b 85 10 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf0]
  64c38b:	48 89 c7             	mov    rdi,rax
  64c38e:	e8 5b db e6 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  64c393:	85 c0                	test   eax,eax
  64c395:	0f 95 c0             	setne  al
  64c398:	84 c0                	test   al,al
  64c39a:	74 59                	je     64c3f5 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x18d5>
  64c39c:	48 8b 85 10 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf0]
  64c3a3:	48 89 c7             	mov    rdi,rax
  64c3a6:	e8 e9 37 fb ff       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  64c3ab:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  64c3af:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  64c3b4:	74 3f                	je     64c3f5 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x18d5>
  64c3b6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64c3ba:	8b 80 78 01 00 00    	mov    eax,DWORD PTR [rax+0x178]
  64c3c0:	85 c0                	test   eax,eax
  64c3c2:	74 31                	je     64c3f5 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x18d5>
  64c3c4:	48 8b 05 fd 20 84 01 	mov    rax,QWORD PTR [rip+0x18420fd]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64c3cb:	48 8b 98 20 0b 13 00 	mov    rbx,QWORD PTR [rax+0x130b20]
  64c3d2:	48 8b 85 10 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf0]
  64c3d9:	48 89 c7             	mov    rdi,rax
  64c3dc:	e8 b3 37 fb ff       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  64c3e1:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  64c3e7:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  64c3ea:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  64c3ee:	48 89 ce             	mov    rsi,rcx
  64c3f1:	89 c7                	mov    edi,eax
  64c3f3:	ff d3                	call   rbx
  64c3f5:	48 81 c4 f8 00 00 00 	add    rsp,0xf8
  64c3fc:	5b                   	pop    rbx
  64c3fd:	c9                   	leave
  64c3fe:	c3                   	ret
