
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000053942e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b60>:
  53942e:	55                                              	push   rbp
  53942f:	48 89 e5                                        	mov    rbp,rsp
  539432:	48 83 ec 10                                     	sub    rsp,0x10
  539436:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  53943a:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53943e:	48 89 c7                                        	mov    rdi,rax
  539441:	e8 32 06 00 00                                  	call   539a78 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81aa>
  539446:	c9                                              	leave
  539447:	c3                                              	ret
