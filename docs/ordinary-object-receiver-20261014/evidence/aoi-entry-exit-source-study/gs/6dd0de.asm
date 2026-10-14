
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006dd0de <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12dd4>:
  6dd0de:	55                                              	push   rbp
  6dd0df:	48 89 e5                                        	mov    rbp,rsp
  6dd0e2:	48 83 ec 30                                     	sub    rsp,0x30
  6dd0e6:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  6dd0ea:	89 75 e4                                        	mov    DWORD PTR [rbp-0x1c],esi
  6dd0ed:	89 55 e0                                        	mov    DWORD PTR [rbp-0x20],edx
  6dd0f0:	89 4d dc                                        	mov    DWORD PTR [rbp-0x24],ecx
  6dd0f3:	83 7d dc 00                                     	cmp    DWORD PTR [rbp-0x24],0x0
  6dd0f7:	0f 8e 7a 01 00 00                               	jle    6dd277 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12f6d>
  6dd0fd:	48 8b 05 4c e1 7a 01                            	mov    rax,QWORD PTR [rip+0x17ae14c]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  6dd104:	8b 40 08                                        	mov    eax,DWORD PTR [rax+0x8]
  6dd107:	3b 45 dc                                        	cmp    eax,DWORD PTR [rbp-0x24]
  6dd10a:	0f 8e 6a 01 00 00                               	jle    6dd27a <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12f70>
  6dd110:	48 8b 05 b1 13 7b 01                            	mov    rax,QWORD PTR [rip+0x17b13b1]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6dd117:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  6dd11e:	8b 55 dc                                        	mov    edx,DWORD PTR [rbp-0x24]
  6dd121:	89 d6                                           	mov    esi,edx
  6dd123:	48 89 c7                                        	mov    rdi,rax
  6dd126:	e8 03 e3 dd ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  6dd12b:	48 89 45 f8                                     	mov    QWORD PTR [rbp-0x8],rax
  6dd12f:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  6dd133:	ba 00 00 00 00                                  	mov    edx,0x0
  6dd138:	be 01 00 00 00                                  	mov    esi,0x1
  6dd13d:	48 89 c7                                        	mov    rdi,rax
  6dd140:	e8 f9 2a f2 ff                                  	call   5ffc3e <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6aa>
  6dd145:	83 7d e4 ff                                     	cmp    DWORD PTR [rbp-0x1c],0xffffffff
  6dd149:	75 3d                                           	jne    6dd188 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12e7e>
  6dd14b:	83 7d e0 00                                     	cmp    DWORD PTR [rbp-0x20],0x0
  6dd14f:	0f 88 28 01 00 00                               	js     6dd27d <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12f73>
  6dd155:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6dd159:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  6dd15d:	8b 45 e0                                        	mov    eax,DWORD PTR [rbp-0x20]
  6dd160:	48 98                                           	cdqe
  6dd162:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  6dd169:	48 01 c2                                        	add    rdx,rax
  6dd16c:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  6dd16f:	89 c6                                           	mov    esi,eax
  6dd171:	48 89 d7                                        	mov    rdi,rdx
  6dd174:	e8 83 1e ff ff                                  	call   6ceffc <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4cf2>
  6dd179:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  6dd17d:	8b 55 e0                                        	mov    edx,DWORD PTR [rbp-0x20]
  6dd180:	89 50 7c                                        	mov    DWORD PTR [rax+0x7c],edx
  6dd183:	e9 f6 00 00 00                                  	jmp    6dd27e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12f74>
  6dd188:	83 7d e4 fe                                     	cmp    DWORD PTR [rbp-0x1c],0xfffffffe
  6dd18c:	75 26                                           	jne    6dd1b4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12eaa>
  6dd18e:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  6dd192:	48 05 f0 00 00 00                               	add    rax,0xf0
  6dd198:	48 89 c7                                        	mov    rdi,rax
  6dd19b:	e8 a4 51 e1 ff                                  	call   4f2344 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x94c2>
  6dd1a0:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  6dd1a4:	48 05 f0 00 00 00                               	add    rax,0xf0
  6dd1aa:	48 89 c7                                        	mov    rdi,rax
  6dd1ad:	e8 fa b3 ff ff                                  	call   6d85ac <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe2a2>
  6dd1b2:	eb 55                                           	jmp    6dd209 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12eff>
  6dd1b4:	83 7d e4 00                                     	cmp    DWORD PTR [rbp-0x1c],0x0
  6dd1b8:	78 4f                                           	js     6dd209 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12eff>
  6dd1ba:	48 8b 05 a7 0d 7b 01                            	mov    rax,QWORD PTR [rip+0x17b0da7]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  6dd1c1:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  6dd1c4:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  6dd1c8:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  6dd1cb:	48 98                                           	cdqe
  6dd1cd:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  6dd1d4:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6dd1d8:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  6dd1dc:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  6dd1df:	48 98                                           	cdqe
  6dd1e1:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  6dd1e8:	48 01 c2                                        	add    rdx,rax
  6dd1eb:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  6dd1ee:	89 c6                                           	mov    esi,eax
  6dd1f0:	48 89 d7                                        	mov    rdi,rdx
  6dd1f3:	e8 da 1e ff ff                                  	call   6cf0d2 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4dc8>
  6dd1f8:	83 7d e0 fe                                     	cmp    DWORD PTR [rbp-0x20],0xfffffffe
  6dd1fc:	74 0b                                           	je     6dd209 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12eff>
  6dd1fe:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  6dd202:	c7 40 7c ff ff ff ff                            	mov    DWORD PTR [rax+0x7c],0xffffffff
  6dd209:	83 7d e0 00                                     	cmp    DWORD PTR [rbp-0x20],0x0
  6dd20d:	78 30                                           	js     6dd23f <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12f35>
  6dd20f:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6dd213:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  6dd217:	8b 45 e0                                        	mov    eax,DWORD PTR [rbp-0x20]
  6dd21a:	48 98                                           	cdqe
  6dd21c:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  6dd223:	48 01 c2                                        	add    rdx,rax
  6dd226:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  6dd229:	89 c6                                           	mov    esi,eax
  6dd22b:	48 89 d7                                        	mov    rdi,rdx
  6dd22e:	e8 c9 1d ff ff                                  	call   6ceffc <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4cf2>
  6dd233:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  6dd237:	8b 55 e0                                        	mov    edx,DWORD PTR [rbp-0x20]
  6dd23a:	89 50 7c                                        	mov    DWORD PTR [rax+0x7c],edx
  6dd23d:	eb 3f                                           	jmp    6dd27e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12f74>
  6dd23f:	83 7d e0 fe                                     	cmp    DWORD PTR [rbp-0x20],0xfffffffe
  6dd243:	75 39                                           	jne    6dd27e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12f74>
  6dd245:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  6dd249:	48 8d 90 f0 00 00 00                            	lea    rdx,[rax+0xf0]
  6dd250:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6dd254:	48 83 c0 68                                     	add    rax,0x68
  6dd258:	48 89 d6                                        	mov    rsi,rdx
  6dd25b:	48 89 c7                                        	mov    rdi,rax
  6dd25e:	e8 ad 75 df ff                                  	call   4d4810 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15796>
  6dd263:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  6dd267:	48 05 f0 00 00 00                               	add    rax,0xf0
  6dd26d:	48 89 c7                                        	mov    rdi,rax
  6dd270:	e8 1b b3 ff ff                                  	call   6d8590 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe286>
  6dd275:	eb 07                                           	jmp    6dd27e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12f74>
  6dd277:	90                                              	nop
  6dd278:	eb 04                                           	jmp    6dd27e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12f74>
  6dd27a:	90                                              	nop
  6dd27b:	eb 01                                           	jmp    6dd27e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12f74>
  6dd27d:	90                                              	nop
  6dd27e:	c9                                              	leave
  6dd27f:	c3                                              	ret
