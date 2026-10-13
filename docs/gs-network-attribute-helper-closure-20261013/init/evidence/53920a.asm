
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000053920a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x793c>:
  53920a:	55                                              	push   rbp
  53920b:	48 89 e5                                        	mov    rbp,rsp
  53920e:	48 83 ec 10                                     	sub    rsp,0x10
  539212:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  539216:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53921a:	48 89 c7                                        	mov    rdi,rax
  53921d:	e8 0c 02 00 00                                  	call   53942e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b60>
  539222:	c9                                              	leave
  539223:	c3                                              	ret
