
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000054b412 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x19b44>:
  54b412:	55                                              	push   rbp
  54b413:	48 89 e5                                        	mov    rbp,rsp
  54b416:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  54b41a:	89 75 e4                                        	mov    DWORD PTR [rbp-0x1c],esi
  54b41d:	c7 45 fc 00 00 00 00                            	mov    DWORD PTR [rbp-0x4],0x0
  54b424:	eb 20                                           	jmp    54b446 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x19b78>
  54b426:	8b 55 fc                                        	mov    edx,DWORD PTR [rbp-0x4]
  54b429:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  54b42d:	48 63 d2                                        	movsxd rdx,edx
  54b430:	48 83 c2 44                                     	add    rdx,0x44
  54b434:	8b 44 90 0c                                     	mov    eax,DWORD PTR [rax+rdx*4+0xc]
  54b438:	3b 45 e4                                        	cmp    eax,DWORD PTR [rbp-0x1c]
  54b43b:	75 05                                           	jne    54b442 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x19b74>
  54b43d:	8b 45 fc                                        	mov    eax,DWORD PTR [rbp-0x4]
  54b440:	eb 14                                           	jmp    54b456 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x19b88>
  54b442:	83 45 fc 01                                     	add    DWORD PTR [rbp-0x4],0x1
  54b446:	83 7d fc 07                                     	cmp    DWORD PTR [rbp-0x4],0x7
  54b44a:	0f 9e c0                                        	setle  al
  54b44d:	84 c0                                           	test   al,al
  54b44f:	75 d5                                           	jne    54b426 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x19b58>
  54b451:	b8 ff ff ff ff                                  	mov    eax,0xffffffff
  54b456:	c9                                              	leave
  54b457:	c3                                              	ret
