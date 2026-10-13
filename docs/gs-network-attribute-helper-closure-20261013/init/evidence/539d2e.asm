
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000539d2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8460>:
  539d2e:	55                                              	push   rbp
  539d2f:	48 89 e5                                        	mov    rbp,rsp
  539d32:	48 83 ec 10                                     	sub    rsp,0x10
  539d36:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  539d3a:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  539d3e:	48 89 c7                                        	mov    rdi,rax
  539d41:	e8 84 01 00 00                                  	call   539eca <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85fc>
  539d46:	c9                                              	leave
  539d47:	c3                                              	ret
