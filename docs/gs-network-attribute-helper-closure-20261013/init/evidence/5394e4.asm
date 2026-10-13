
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005394e4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7c16>:
  5394e4:	55                                              	push   rbp
  5394e5:	48 89 e5                                        	mov    rbp,rsp
  5394e8:	48 83 ec 20                                     	sub    rsp,0x20
  5394ec:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  5394f0:	48 89 75 f0                                     	mov    QWORD PTR [rbp-0x10],rsi
  5394f4:	48 89 55 e8                                     	mov    QWORD PTR [rbp-0x18],rdx
  5394f8:	48 8b 55 f0                                     	mov    rdx,QWORD PTR [rbp-0x10]
  5394fc:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  539500:	48 89 d6                                        	mov    rsi,rdx
  539503:	48 89 c7                                        	mov    rdi,rax
  539506:	e8 f9 05 00 00                                  	call   539b04 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8236>
  53950b:	c9                                              	leave
  53950c:	c3                                              	ret
