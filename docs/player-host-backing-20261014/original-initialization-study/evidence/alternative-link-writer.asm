
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000067d52c <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x237a>:
  67d52c:	55                                              	push   rbp
  67d52d:	48 89 e5                                        	mov    rbp,rsp
  67d530:	48 83 ec 50                                     	sub    rsp,0x50
  67d534:	48 89 7d c8                                     	mov    QWORD PTR [rbp-0x38],rdi
  67d538:	89 75 c4                                        	mov    DWORD PTR [rbp-0x3c],esi
  67d53b:	48 89 55 b8                                     	mov    QWORD PTR [rbp-0x48],rdx
  67d53f:	48 89 4d b0                                     	mov    QWORD PTR [rbp-0x50],rcx
  67d543:	c7 45 ec 00 00 00 00                            	mov    DWORD PTR [rbp-0x14],0x0
  67d54a:	8b 45 c4                                        	mov    eax,DWORD PTR [rbp-0x3c]
  67d54d:	83 f8 01                                        	cmp    eax,0x1
  67d550:	0f 85 13 01 00 00                               	jne    67d669 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x24b7>
  67d556:	48 c7 45 d0 00 00 00 00                         	mov    QWORD PTR [rbp-0x30],0x0
  67d55e:	48 c7 45 d8 00 00 00 00                         	mov    QWORD PTR [rbp-0x28],0x0
  67d566:	c7 45 d0 09 00 00 00                            	mov    DWORD PTR [rbp-0x30],0x9
  67d56d:	66 c7 45 d4 0e 00                               	mov    WORD PTR [rbp-0x2c],0xe
  67d573:	66 c7 45 d6 09 00                               	mov    WORD PTR [rbp-0x2a],0x9
  67d579:	c6 45 d8 0e                                     	mov    BYTE PTR [rbp-0x28],0xe
  67d57d:	48 8b 55 d0                                     	mov    rdx,QWORD PTR [rbp-0x30]
  67d581:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  67d585:	48 89 d6                                        	mov    rsi,rdx
  67d588:	48 89 c2                                        	mov    rdx,rax
  67d58b:	48 8b 05 36 0f 81 01                            	mov    rax,QWORD PTR [rip+0x1810f36]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67d592:	48 8d 78 28                                     	lea    rdi,[rax+0x28]
  67d596:	e8 57 dd e4 ff                                  	call   4cb2f2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc278>
  67d59b:	48 89 45 f0                                     	mov    QWORD PTR [rbp-0x10],rax
  67d59f:	48 83 7d f0 00                                  	cmp    QWORD PTR [rbp-0x10],0x0
  67d5a4:	0f 84 bf 00 00 00                               	je     67d669 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x24b7>
  67d5aa:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  67d5ae:	8b 90 78 01 00 00                               	mov    edx,DWORD PTR [rax+0x178]
  67d5b4:	48 8b 05 0d 0f 81 01                            	mov    rax,QWORD PTR [rip+0x1810f0d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67d5bb:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  67d5c2:	89 d6                                           	mov    esi,edx
  67d5c4:	48 89 c7                                        	mov    rdi,rax
  67d5c7:	e8 62 de e3 ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  67d5cc:	48 89 45 f8                                     	mov    QWORD PTR [rbp-0x8],rax
  67d5d0:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  67d5d4:	0f b6 00                                        	movzx  eax,BYTE PTR [rax]
  67d5d7:	84 c0                                           	test   al,al
  67d5d9:	74 25                                           	je     67d600 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x244e>
  67d5db:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  67d5df:	48 83 c0 1f                                     	add    rax,0x1f
  67d5e3:	c6 00 00                                        	mov    BYTE PTR [rax],0x0
  67d5e6:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  67d5ea:	48 8b 55 f8                                     	mov    rdx,QWORD PTR [rbp-0x8]
  67d5ee:	48 81 c2 ac 00 00 00                            	add    rdx,0xac
  67d5f5:	48 89 c6                                        	mov    rsi,rax
  67d5f8:	48 89 d7                                        	mov    rdi,rdx
  67d5fb:	e8 e8 dd dc ff                                  	call   44b3e8 <strcpy@plt>
  67d600:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  67d604:	89 c2                                           	mov    edx,eax
  67d606:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  67d60a:	89 90 fc 02 00 00                               	mov    DWORD PTR [rax+0x2fc],edx
  67d610:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  67d614:	41 b9 00 00 00 00                               	mov    r9d,0x0
  67d61a:	41 b8 00 90 01 00                               	mov    r8d,0x19000
  67d620:	b9 00 c8 00 00                                  	mov    ecx,0xc800
  67d625:	ba 01 00 00 00                                  	mov    edx,0x1
  67d62a:	48 89 c6                                        	mov    rsi,rax
  67d62d:	48 8b 05 b4 f3 80 01                            	mov    rax,QWORD PTR [rip+0x180f3b4]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  67d634:	48 8d b8 20 34 00 00                            	lea    rdi,[rax+0x3420]
  67d63b:	e8 9a 30 fc ff                                  	call   6406da <_ZN11KResListSvrD1Ev@@Base+0x1652a>
  67d640:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  67d644:	48 89 c6                                        	mov    rsi,rax
  67d647:	48 8b 05 9a f3 80 01                            	mov    rax,QWORD PTR [rip+0x180f39a]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  67d64e:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  67d655:	e8 54 b5 fc ff                                  	call   648bae <_ZN11KResListSvrD1Ev@@Base+0x1e9fe>
  67d65a:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  67d65e:	48 89 c7                                        	mov    rdi,rax
  67d661:	e8 8e f8 e5 ff                                  	call   4dcef4 <_ZN12KNpcTemplateD1Ev@@Base+0x474a>
  67d666:	89 45 ec                                        	mov    DWORD PTR [rbp-0x14],eax
  67d669:	8b 45 ec                                        	mov    eax,DWORD PTR [rbp-0x14]
  67d66c:	c9                                              	leave
  67d66d:	c3                                              	ret
