
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004dc0c2 <_ZN12KNpcTemplateD1Ev@@Base+0x3918>:
  4dc0c2:	55                                              	push   rbp
  4dc0c3:	48 89 e5                                        	mov    rbp,rsp
  4dc0c6:	53                                              	push   rbx
  4dc0c7:	48 83 ec 78                                     	sub    rsp,0x78
  4dc0cb:	48 89 7d 88                                     	mov    QWORD PTR [rbp-0x78],rdi
  4dc0cf:	48 89 75 80                                     	mov    QWORD PTR [rbp-0x80],rsi
  4dc0d3:	48 8b 45 80                                     	mov    rax,QWORD PTR [rbp-0x80]
  4dc0d7:	48 8d 88 30 49 ff ff                            	lea    rcx,[rax-0xb6d0]
  4dc0de:	48 ba 57 29 51 ce a0 c8 45 18                   	movabs rdx,0x1845c8a0ce512957
  4dc0e8:	48 89 c8                                        	mov    rax,rcx
  4dc0eb:	48 f7 ea                                        	imul   rdx
  4dc0ee:	48 c1 fa 0d                                     	sar    rdx,0xd
  4dc0f2:	48 89 c8                                        	mov    rax,rcx
  4dc0f5:	48 c1 f8 3f                                     	sar    rax,0x3f
  4dc0f9:	48 89 d3                                        	mov    rbx,rdx
  4dc0fc:	48 29 c3                                        	sub    rbx,rax
  4dc0ff:	48 89 d8                                        	mov    rax,rbx
  4dc102:	48 69 c0 80 51 01 00                            	imul   rax,rax,0x15180
  4dc109:	48 89 ca                                        	mov    rdx,rcx
  4dc10c:	48 29 c2                                        	sub    rdx,rax
  4dc10f:	48 89 d0                                        	mov    rax,rdx
  4dc112:	48 85 c0                                        	test   rax,rax
  4dc115:	75 70                                           	jne    4dc187 <_ZN12KNpcTemplateD1Ev@@Base+0x39dd>
  4dc117:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc11b:	0f b6 80 bc 00 00 00                            	movzx  eax,BYTE PTR [rax+0xbc]
  4dc122:	84 c0                                           	test   al,al
  4dc124:	74 6c                                           	je     4dc192 <_ZN12KNpcTemplateD1Ev@@Base+0x39e8>
  4dc126:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc12a:	8b 80 fc 02 00 00                               	mov    eax,DWORD PTR [rax+0x2fc]
  4dc130:	85 c0                                           	test   eax,eax
  4dc132:	78 5e                                           	js     4dc192 <_ZN12KNpcTemplateD1Ev@@Base+0x39e8>
  4dc134:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc138:	8b 80 fc 02 00 00                               	mov    eax,DWORD PTR [rax+0x2fc]
  4dc13e:	b9 00 00 00 00                                  	mov    ecx,0x0
  4dc143:	ba 22 00 00 00                                  	mov    edx,0x22
  4dc148:	89 c6                                           	mov    esi,eax
  4dc14a:	48 8b 05 97 08 9b 01                            	mov    rax,QWORD PTR [rip+0x19b0897]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4dc151:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  4dc158:	e8 1d 36 17 00                                  	call   64f77a <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4c5a>
  4dc15d:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc161:	c6 80 bc 00 00 00 00                            	mov    BYTE PTR [rax+0xbc],0x0
  4dc168:	48 8b 05 59 23 9b 01                            	mov    rax,QWORD PTR [rip+0x19b2359]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc16f:	8b 80 e0 2c 17 00                               	mov    eax,DWORD PTR [rax+0x172ce0]
  4dc175:	8d 50 01                                        	lea    edx,[rax+0x1]
  4dc178:	48 8b 05 49 23 9b 01                            	mov    rax,QWORD PTR [rip+0x19b2349]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc17f:	89 90 e0 2c 17 00                               	mov    DWORD PTR [rax+0x172ce0],edx
  4dc185:	eb 0b                                           	jmp    4dc192 <_ZN12KNpcTemplateD1Ev@@Base+0x39e8>
  4dc187:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc18b:	c6 80 bc 00 00 00 01                            	mov    BYTE PTR [rax+0xbc],0x1
