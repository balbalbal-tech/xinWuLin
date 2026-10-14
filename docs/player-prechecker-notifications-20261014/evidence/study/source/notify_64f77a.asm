
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000064f77a <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4c5a>:
  64f77a:	55                                              	push   rbp
  64f77b:	48 89 e5                                        	mov    rbp,rsp
  64f77e:	53                                              	push   rbx
  64f77f:	48 83 ec 38                                     	sub    rsp,0x38
  64f783:	48 89 7d d8                                     	mov    QWORD PTR [rbp-0x28],rdi
  64f787:	89 75 d4                                        	mov    DWORD PTR [rbp-0x2c],esi
  64f78a:	89 d0                                           	mov    eax,edx
  64f78c:	89 4d cc                                        	mov    DWORD PTR [rbp-0x34],ecx
  64f78f:	88 45 d0                                        	mov    BYTE PTR [rbp-0x30],al
  64f792:	c6 45 e0 32                                     	mov    BYTE PTR [rbp-0x20],0x32
  64f796:	0f b6 45 d0                                     	movzx  eax,BYTE PTR [rbp-0x30]
  64f79a:	88 45 e1                                        	mov    BYTE PTR [rbp-0x1f],al
  64f79d:	8b 45 cc                                        	mov    eax,DWORD PTR [rbp-0x34]
  64f7a0:	89 45 e2                                        	mov    DWORD PTR [rbp-0x1e],eax
  64f7a3:	48 8b 05 1e ed 83 01                            	mov    rax,QWORD PTR [rip+0x183ed1e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64f7aa:	48 8b 80 20 0b 13 00                            	mov    rax,QWORD PTR [rax+0x130b20]
  64f7b1:	48 85 c0                                        	test   rax,rax
  64f7b4:	74 21                                           	je     64f7d7 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4cb7>
  64f7b6:	48 8b 05 0b ed 83 01                            	mov    rax,QWORD PTR [rip+0x183ed0b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64f7bd:	48 8b 80 20 0b 13 00                            	mov    rax,QWORD PTR [rax+0x130b20]
  64f7c4:	48 8d 5d e0                                     	lea    rbx,[rbp-0x20]
  64f7c8:	8b 4d d4                                        	mov    ecx,DWORD PTR [rbp-0x2c]
  64f7cb:	ba 06 00 00 00                                  	mov    edx,0x6
  64f7d0:	48 89 de                                        	mov    rsi,rbx
  64f7d3:	89 cf                                           	mov    edi,ecx
  64f7d5:	ff d0                                           	call   rax
  64f7d7:	48 83 c4 38                                     	add    rsp,0x38
  64f7db:	5b                                              	pop    rbx
  64f7dc:	c9                                              	leave
  64f7dd:	c3                                              	ret
