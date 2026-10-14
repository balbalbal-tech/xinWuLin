
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000053b546 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c78>:
  53b546:	55                                              	push   rbp
  53b547:	48 89 e5                                        	mov    rbp,rsp
  53b54a:	48 83 ec 20                                     	sub    rsp,0x20
  53b54e:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  53b552:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  53b556:	0f b6 40 08                                     	movzx  eax,BYTE PTR [rax+0x8]
  53b55a:	3c 01                                           	cmp    al,0x1
  53b55c:	75 39                                           	jne    53b597 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9cc9>
  53b55e:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  53b562:	8b 00                                           	mov    eax,DWORD PTR [rax]
  53b564:	85 c0                                           	test   eax,eax
  53b566:	7e 2f                                           	jle    53b597 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9cc9>
  53b568:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  53b56c:	8b 10                                           	mov    edx,DWORD PTR [rax]
  53b56e:	48 8b 05 53 2f 95 01                            	mov    rax,QWORD PTR [rip+0x1952f53]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  53b575:	48 8b 80 f0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9f0]
  53b57c:	89 d6                                           	mov    esi,edx
  53b57e:	48 89 c7                                        	mov    rdi,rax
  53b581:	e8 24 5f 00 00                                  	call   5414aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xfbdc>
  53b586:	48 89 45 f8                                     	mov    QWORD PTR [rbp-0x8],rax
  53b58a:	48 83 7d f8 00                                  	cmp    QWORD PTR [rbp-0x8],0x0
  53b58f:	74 06                                           	je     53b597 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9cc9>
  53b591:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53b595:	eb 05                                           	jmp    53b59c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9cce>
  53b597:	b8 00 00 00 00                                  	mov    eax,0x0
  53b59c:	c9                                              	leave
  53b59d:	c3                                              	ret
