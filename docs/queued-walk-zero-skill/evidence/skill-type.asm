
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005d7250 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5982>:
  5d7250:	55                   	push   rbp
  5d7251:	48 89 e5             	mov    rbp,rsp
  5d7254:	48 83 ec 20          	sub    rsp,0x20
  5d7258:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5d725c:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  5d725f:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5d7262:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d7266:	89 d6                	mov    esi,edx
  5d7268:	48 89 c7             	mov    rdi,rax
  5d726b:	e8 06 02 00 00       	call   5d7476 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5ba8>
  5d7270:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  5d7273:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  5d7277:	79 07                	jns    5d7280 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa59b2>
  5d7279:	b8 ff ff ff ff       	mov    eax,0xffffffff
  5d727e:	eb 2c                	jmp    5d72ac <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa59de>
  5d7280:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d7284:	48 8b 88 c8 00 00 00 	mov    rcx,QWORD PTR [rax+0xc8]
  5d728b:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  5d728e:	48 63 d0             	movsxd rdx,eax
  5d7291:	48 89 d0             	mov    rax,rdx
  5d7294:	48 c1 e0 03          	shl    rax,0x3
  5d7298:	48 01 d0             	add    rax,rdx
  5d729b:	48 01 c0             	add    rax,rax
  5d729e:	48 01 d0             	add    rax,rdx
  5d72a1:	48 c1 e0 02          	shl    rax,0x2
  5d72a5:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5d72a9:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  5d72ac:	c9                   	leave
  5d72ad:	c3                   	ret
  5d72ae:	55                   	push   rbp
  5d72af:	48 89 e5             	mov    rbp,rsp
  5d72b2:	48 83 ec 20          	sub    rsp,0x20
  5d72b6:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5d72ba:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  5d72bd:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5d72c0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d72c4:	89 d6                	mov    esi,edx
  5d72c6:	48 89 c7             	mov    rdi,rax
  5d72c9:	e8 40 01 00 00       	call   5d740e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5b40>
  5d72ce:	85 c0                	test   eax,eax
  5d72d0:	0f 95 c0             	setne  al
  5d72d3:	84 c0                	test   al,al
  5d72d5:	74 5e                	je     5d7335 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5a67>
  5d72d7:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  5d72de:	eb 4a                	jmp    5d732a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5a5c>
