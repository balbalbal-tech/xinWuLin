
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004dc288 <_ZN12KNpcTemplateD1Ev@@Base+0x3ade>:
  4dc288:	48 8b 05 39 22 9b 01                            	mov    rax,QWORD PTR [rip+0x19b2239]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc28f:	8b 48 1c                                        	mov    ecx,DWORD PTR [rax+0x1c]
  4dc292:	ba 49 d6 b9 f2                                  	mov    edx,0xf2b9d649
  4dc297:	89 c8                                           	mov    eax,ecx
  4dc299:	f7 ea                                           	imul   edx
  4dc29b:	8d 04 0a                                        	lea    eax,[rdx+rcx*1]
  4dc29e:	89 c2                                           	mov    edx,eax
  4dc2a0:	c1 fa 0a                                        	sar    edx,0xa
  4dc2a3:	89 c8                                           	mov    eax,ecx
  4dc2a5:	c1 f8 1f                                        	sar    eax,0x1f
  4dc2a8:	89 d3                                           	mov    ebx,edx
  4dc2aa:	29 c3                                           	sub    ebx,eax
  4dc2ac:	89 d8                                           	mov    eax,ebx
  4dc2ae:	69 c0 38 04 00 00                               	imul   eax,eax,0x438
  4dc2b4:	89 ca                                           	mov    edx,ecx
  4dc2b6:	29 c2                                           	sub    edx,eax
  4dc2b8:	89 d0                                           	mov    eax,edx
  4dc2ba:	85 c0                                           	test   eax,eax
  4dc2bc:	75 32                                           	jne    4dc2f0 <_ZN12KNpcTemplateD1Ev@@Base+0x3b46>
  4dc2be:	48 8b 05 03 22 9b 01                            	mov    rax,QWORD PTR [rip+0x19b2203]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc2c5:	8b 40 24                                        	mov    eax,DWORD PTR [rax+0x24]
  4dc2c8:	89 c2                                           	mov    edx,eax
  4dc2ca:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc2ce:	8b 80 fc 02 00 00                               	mov    eax,DWORD PTR [rax+0x2fc]
  4dc2d4:	89 d1                                           	mov    ecx,edx
  4dc2d6:	ba 46 00 00 00                                  	mov    edx,0x46
  4dc2db:	89 c6                                           	mov    esi,eax
  4dc2dd:	48 8b 05 04 07 9b 01                            	mov    rax,QWORD PTR [rip+0x19b0704]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4dc2e4:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  4dc2eb:	e8 8a 34 17 00                                  	call   64f77a <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4c5a>
