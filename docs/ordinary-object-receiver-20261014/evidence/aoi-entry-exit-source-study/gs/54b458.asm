
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000054b458 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x19b8a>:
  54b458:	55                                              	push   rbp
  54b459:	48 89 e5                                        	mov    rbp,rsp
  54b45c:	48 83 ec 10                                     	sub    rsp,0x10
  54b460:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  54b464:	89 75 f4                                        	mov    DWORD PTR [rbp-0xc],esi
  54b467:	8b 55 f4                                        	mov    edx,DWORD PTR [rbp-0xc]
  54b46a:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  54b46e:	89 d6                                           	mov    esi,edx
  54b470:	48 89 c7                                        	mov    rdi,rax
  54b473:	e8 9a ff ff ff                                  	call   54b412 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x19b44>
  54b478:	83 f8 ff                                        	cmp    eax,0xffffffff
  54b47b:	0f 95 c0                                        	setne  al
  54b47e:	84 c0                                           	test   al,al
  54b480:	74 07                                           	je     54b489 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x19bbb>
  54b482:	b8 01 00 00 00                                  	mov    eax,0x1
  54b487:	eb 05                                           	jmp    54b48e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x19bc0>
  54b489:	b8 00 00 00 00                                  	mov    eax,0x0
  54b48e:	c9                                              	leave
  54b48f:	c3                                              	ret
