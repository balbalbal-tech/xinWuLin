
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000080e140 <_ZN8KPiPCoreD1Ev@@Base+0x32a>:
  80e140:	55                                              	push   rbp
  80e141:	48 89 e5                                        	mov    rbp,rsp
  80e144:	53                                              	push   rbx
  80e145:	48 83 ec 28                                     	sub    rsp,0x28
  80e149:	48 89 7d d8                                     	mov    QWORD PTR [rbp-0x28],rdi
  80e14d:	48 89 75 d0                                     	mov    QWORD PTR [rbp-0x30],rsi
  80e151:	c7 45 ec 00 00 00 00                            	mov    DWORD PTR [rbp-0x14],0x0
  80e158:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  80e15c:	8b 40 29                                        	mov    eax,DWORD PTR [rax+0x29]
  80e15f:	85 c0                                           	test   eax,eax
  80e161:	74 47                                           	je     80e1aa <_ZN8KPiPCoreD1Ev@@Base+0x394>
  80e163:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  80e167:	0f b6 40 2d                                     	movzx  eax,BYTE PTR [rax+0x2d]
  80e16b:	84 c0                                           	test   al,al
  80e16d:	74 3b                                           	je     80e1aa <_ZN8KPiPCoreD1Ev@@Base+0x394>
  80e16f:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  80e173:	8b 70 25                                        	mov    esi,DWORD PTR [rax+0x25]
  80e176:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  80e17a:	48 8d 48 2d                                     	lea    rcx,[rax+0x2d]
  80e17e:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  80e182:	8b 40 29                                        	mov    eax,DWORD PTR [rax+0x29]
  80e185:	89 c2                                           	mov    edx,eax
  80e187:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  80e18b:	48 8d 58 15                                     	lea    rbx,[rax+0x15]
  80e18f:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  80e193:	48 8b 40 08                                     	mov    rax,QWORD PTR [rax+0x8]
  80e197:	41 89 f0                                        	mov    r8d,esi
  80e19a:	48 89 de                                        	mov    rsi,rbx
  80e19d:	48 89 c7                                        	mov    rdi,rax
  80e1a0:	e8 29 6b e6 ff                                  	call   674cce <_ZN16iCoreServerShellD1Ev@@Base+0xfae>
  80e1a5:	89 45 ec                                        	mov    DWORD PTR [rbp-0x14],eax
  80e1a8:	eb 3a                                           	jmp    80e1e4 <_ZN8KPiPCoreD1Ev@@Base+0x3ce>
  80e1aa:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  80e1ae:	8b 40 11                                        	mov    eax,DWORD PTR [rax+0x11]
  80e1b1:	89 c6                                           	mov    esi,eax
  80e1b3:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  80e1b7:	8b 40 0d                                        	mov    eax,DWORD PTR [rax+0xd]
  80e1ba:	89 c1                                           	mov    ecx,eax
  80e1bc:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  80e1c0:	8b 50 05                                        	mov    edx,DWORD PTR [rax+0x5]
  80e1c3:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  80e1c7:	48 8d 58 15                                     	lea    rbx,[rax+0x15]
  80e1cb:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  80e1cf:	48 8b 40 08                                     	mov    rax,QWORD PTR [rax+0x8]
  80e1d3:	41 89 f0                                        	mov    r8d,esi
  80e1d6:	48 89 de                                        	mov    rsi,rbx
  80e1d9:	48 89 c7                                        	mov    rdi,rax
  80e1dc:	e8 65 6a e6 ff                                  	call   674c46 <_ZN16iCoreServerShellD1Ev@@Base+0xf26>
  80e1e1:	89 45 ec                                        	mov    DWORD PTR [rbp-0x14],eax
  80e1e4:	8b 45 ec                                        	mov    eax,DWORD PTR [rbp-0x14]
  80e1e7:	48 83 c4 28                                     	add    rsp,0x28
  80e1eb:	5b                                              	pop    rbx
  80e1ec:	c9                                              	leave
  80e1ed:	c3                                              	ret
