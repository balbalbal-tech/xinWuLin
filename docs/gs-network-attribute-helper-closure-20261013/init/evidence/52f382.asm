
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000052f382 <_ZN15KPlayerEventManD1Ev@@Base+0x1f32c>:
  52f382:	55                                              	push   rbp
  52f383:	48 89 e5                                        	mov    rbp,rsp
  52f386:	48 83 ec 10                                     	sub    rsp,0x10
  52f38a:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  52f38e:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  52f392:	48 05 50 01 00 00                               	add    rax,0x150
  52f398:	48 89 c7                                        	mov    rdi,rax
  52f39b:	e8 84 9e 00 00                                  	call   539224 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7956>
  52f3a0:	c9                                              	leave
  52f3a1:	c3                                              	ret
