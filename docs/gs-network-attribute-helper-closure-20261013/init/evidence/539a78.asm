
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000539a78 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81aa>:
  539a78:	55                                              	push   rbp
  539a79:	48 89 e5                                        	mov    rbp,rsp
  539a7c:	48 83 ec 10                                     	sub    rsp,0x10
  539a80:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  539a84:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  539a88:	48 89 c7                                        	mov    rdi,rax
  539a8b:	e8 9e 02 00 00                                  	call   539d2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8460>
  539a90:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  539a94:	48 c7 00 00 00 00 00                            	mov    QWORD PTR [rax],0x0
  539a9b:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  539a9f:	48 c7 40 08 00 00 00 00                         	mov    QWORD PTR [rax+0x8],0x0
  539aa7:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  539aab:	48 c7 40 10 00 00 00 00                         	mov    QWORD PTR [rax+0x10],0x0
  539ab3:	c9                                              	leave
  539ab4:	c3                                              	ret
