
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000e61b16 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x56292>:
  e61b16:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  e61b1a:	48 8d 88 f0 5c 00 00                            	lea    rcx,[rax+0x5cf0]
  e61b21:	48 8b 55 e8                                     	mov    rdx,QWORD PTR [rbp-0x18]
  e61b25:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  e61b29:	48 89 c6                                        	mov    rsi,rax
  e61b2c:	48 89 cf                                        	mov    rdi,rcx
  e61b2f:	e8 94 f7 6c ff                                  	call   5312c8 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x312>
