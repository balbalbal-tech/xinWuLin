
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000539292 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79c4>:
  539292:	55                                              	push   rbp
  539293:	48 89 e5                                        	mov    rbp,rsp
  539296:	48 83 ec 10                                     	sub    rsp,0x10
  53929a:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  53929e:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5392a2:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  5392a5:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5392a9:	48 89 d6                                        	mov    rsi,rdx
  5392ac:	48 89 c7                                        	mov    rdi,rax
  5392af:	e8 5a 02 00 00                                  	call   53950e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7c40>
  5392b4:	c9                                              	leave
  5392b5:	c3                                              	ret
