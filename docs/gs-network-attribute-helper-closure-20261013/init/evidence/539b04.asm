
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000539b04 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8236>:
  539b04:	55                                              	push   rbp
  539b05:	48 89 e5                                        	mov    rbp,rsp
  539b08:	48 83 ec 10                                     	sub    rsp,0x10
  539b0c:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  539b10:	48 89 75 f0                                     	mov    QWORD PTR [rbp-0x10],rsi
  539b14:	48 8b 55 f0                                     	mov    rdx,QWORD PTR [rbp-0x10]
  539b18:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  539b1c:	48 89 d6                                        	mov    rsi,rdx
  539b1f:	48 89 c7                                        	mov    rdi,rax
  539b22:	e8 4d 02 00 00                                  	call   539d74 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84a6>
  539b27:	c9                                              	leave
  539b28:	c3                                              	ret
