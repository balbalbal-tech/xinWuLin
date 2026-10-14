
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000064e55c <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3a3c>:
  64e55c:	55                                              	push   rbp
  64e55d:	48 89 e5                                        	mov    rbp,rsp
  64e560:	53                                              	push   rbx
  64e561:	48 83 ec 28                                     	sub    rsp,0x28
  64e565:	48 89 7d d8                                     	mov    QWORD PTR [rbp-0x28],rdi
  64e569:	89 75 d4                                        	mov    DWORD PTR [rbp-0x2c],esi
  64e56c:	89 55 d0                                        	mov    DWORD PTR [rbp-0x30],edx
  64e56f:	c6 45 e0 60                                     	mov    BYTE PTR [rbp-0x20],0x60
  64e573:	48 8b 05 4e ff 83 01                            	mov    rax,QWORD PTR [rip+0x183ff4e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64e57a:	8b 40 1c                                        	mov    eax,DWORD PTR [rax+0x1c]
  64e57d:	89 45 e1                                        	mov    DWORD PTR [rbp-0x1f],eax
  64e580:	48 8b 05 41 ff 83 01                            	mov    rax,QWORD PTR [rip+0x183ff41]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64e587:	48 8b 80 20 0b 13 00                            	mov    rax,QWORD PTR [rax+0x130b20]
  64e58e:	48 85 c0                                        	test   rax,rax
  64e591:	74 21                                           	je     64e5b4 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3a94>
  64e593:	48 8b 05 2e ff 83 01                            	mov    rax,QWORD PTR [rip+0x183ff2e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64e59a:	48 8b 80 20 0b 13 00                            	mov    rax,QWORD PTR [rax+0x130b20]
  64e5a1:	48 8d 5d e0                                     	lea    rbx,[rbp-0x20]
  64e5a5:	8b 4d d4                                        	mov    ecx,DWORD PTR [rbp-0x2c]
  64e5a8:	ba 05 00 00 00                                  	mov    edx,0x5
  64e5ad:	48 89 de                                        	mov    rsi,rbx
  64e5b0:	89 cf                                           	mov    edi,ecx
  64e5b2:	ff d0                                           	call   rax
  64e5b4:	48 83 c4 28                                     	add    rsp,0x28
  64e5b8:	5b                                              	pop    rbx
  64e5b9:	c9                                              	leave
  64e5ba:	c3                                              	ret
