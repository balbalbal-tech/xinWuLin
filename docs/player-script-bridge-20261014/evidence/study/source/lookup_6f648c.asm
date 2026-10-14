
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006f648c <_ZN11KSortScriptD1Ev@@Base+0xba0>:
  6f648c:	55                                              	push   rbp
  6f648d:	48 89 e5                                        	mov    rbp,rsp
  6f6490:	48 83 ec 20                                     	sub    rsp,0x20
  6f6494:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  6f6498:	48 89 75 e0                                     	mov    QWORD PTR [rbp-0x20],rsi
  6f649c:	48 83 7d e0 00                                  	cmp    QWORD PTR [rbp-0x20],0x0
  6f64a1:	74 0b                                           	je     6f64ae <_ZN11KSortScriptD1Ev@@Base+0xbc2>
  6f64a3:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  6f64a7:	0f b6 00                                        	movzx  eax,BYTE PTR [rax]
  6f64aa:	84 c0                                           	test   al,al
  6f64ac:	75 0a                                           	jne    6f64b8 <_ZN11KSortScriptD1Ev@@Base+0xbcc>
  6f64ae:	b8 00 00 00 00                                  	mov    eax,0x0
  6f64b3:	e9 91 00 00 00                                  	jmp    6f6549 <_ZN11KSortScriptD1Ev@@Base+0xc5d>
  6f64b8:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  6f64bc:	48 89 c7                                        	mov    rdi,rax
  6f64bf:	e8 47 03 86 00                                  	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  6f64c4:	89 45 f4                                        	mov    DWORD PTR [rbp-0xc],eax
  6f64c7:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6f64cb:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  6f64ce:	8b 55 f4                                        	mov    edx,DWORD PTR [rbp-0xc]
  6f64d1:	89 d6                                           	mov    esi,edx
  6f64d3:	48 89 c7                                        	mov    rdi,rax
  6f64d6:	e8 27 1e 87 00                                  	call   f68302 <_ZN8KMemListD1Ev@@Base+0x76c0>
  6f64db:	48 89 45 f8                                     	mov    QWORD PTR [rbp-0x8],rax
  6f64df:	48 83 7d f8 00                                  	cmp    QWORD PTR [rbp-0x8],0x0
  6f64e4:	75 53                                           	jne    6f6539 <_ZN11KSortScriptD1Ev@@Base+0xc4d>
  6f64e6:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6f64ea:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  6f64ed:	48 8b 55 e0                                     	mov    rdx,QWORD PTR [rbp-0x20]
  6f64f1:	48 89 d6                                        	mov    rsi,rdx
  6f64f4:	48 89 c7                                        	mov    rdi,rax
  6f64f7:	e8 8a 1c 87 00                                  	call   f68186 <_ZN8KMemListD1Ev@@Base+0x7544>
  6f64fc:	48 89 45 f8                                     	mov    QWORD PTR [rbp-0x8],rax
  6f6500:	48 83 7d f8 00                                  	cmp    QWORD PTR [rbp-0x8],0x0
  6f6505:	74 1b                                           	je     6f6522 <_ZN11KSortScriptD1Ev@@Base+0xc36>
  6f6507:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  6f650b:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  6f650e:	48 83 c0 20                                     	add    rax,0x20
  6f6512:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  6f6515:	48 8b 55 f8                                     	mov    rdx,QWORD PTR [rbp-0x8]
  6f6519:	48 89 d7                                        	mov    rdi,rdx
  6f651c:	ff d0                                           	call   rax
  6f651e:	85 c0                                           	test   eax,eax
  6f6520:	75 07                                           	jne    6f6529 <_ZN11KSortScriptD1Ev@@Base+0xc3d>
  6f6522:	b8 01 00 00 00                                  	mov    eax,0x1
  6f6527:	eb 05                                           	jmp    6f652e <_ZN11KSortScriptD1Ev@@Base+0xc42>
  6f6529:	b8 00 00 00 00                                  	mov    eax,0x0
  6f652e:	84 c0                                           	test   al,al
  6f6530:	74 07                                           	je     6f6539 <_ZN11KSortScriptD1Ev@@Base+0xc4d>
  6f6532:	b8 00 00 00 00                                  	mov    eax,0x0
  6f6537:	eb 10                                           	jmp    6f6549 <_ZN11KSortScriptD1Ev@@Base+0xc5d>
  6f6539:	48 8b 05 20 79 79 01                            	mov    rax,QWORD PTR [rip+0x1797920]        # 1e8de60 <g_dwLastGetScriptID@@Base-0x9644c0>
  6f6540:	8b 55 f4                                        	mov    edx,DWORD PTR [rbp-0xc]
  6f6543:	89 10                                           	mov    DWORD PTR [rax],edx
  6f6545:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  6f6549:	c9                                              	leave
  6f654a:	c3                                              	ret
