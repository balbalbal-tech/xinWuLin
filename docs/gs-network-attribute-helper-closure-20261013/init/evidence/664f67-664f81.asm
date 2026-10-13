
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000664f67 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x66f>:
  664f67:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  664f6e:	48 05 f0 5c 00 00                               	add    rax,0x5cf0
  664f74:	48 89 c7                                        	mov    rdi,rax
  664f77:	e8 36 ab ec ff                                  	call   52fab2 <_ZN15KPlayerEventManD1Ev@@Base+0x1fa5c>
  664f7c:	e9 ae 31 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
