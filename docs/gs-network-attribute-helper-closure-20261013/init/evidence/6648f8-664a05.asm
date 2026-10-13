
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006648f8 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base>:
  6648f8:	55                                              	push   rbp
  6648f9:	48 89 e5                                        	mov    rbp,rsp
  6648fc:	41 56                                           	push   r14
  6648fe:	41 55                                           	push   r13
  664900:	41 54                                           	push   r12
  664902:	53                                              	push   rbx
  664903:	48 81 ec 80 08 00 00                            	sub    rsp,0x880
  66490a:	48 89 bd a8 f7 ff ff                            	mov    QWORD PTR [rbp-0x858],rdi
  664911:	89 b5 a4 f7 ff ff                               	mov    DWORD PTR [rbp-0x85c],esi
  664917:	48 89 95 98 f7 ff ff                            	mov    QWORD PTR [rbp-0x868],rdx
  66491e:	89 8d 94 f7 ff ff                               	mov    DWORD PTR [rbp-0x86c],ecx
  664924:	48 8b 85 98 f7 ff ff                            	mov    rax,QWORD PTR [rbp-0x868]
  66492b:	48 89 85 c8 fd ff ff                            	mov    QWORD PTR [rbp-0x238],rax
  664932:	83 bd a4 f7 ff ff 00                            	cmp    DWORD PTR [rbp-0x85c],0x0
  664939:	7f 22                                           	jg     66495d <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x65>
  66493b:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664942:	0f b6 40 01                                     	movzx  eax,BYTE PTR [rax+0x1]
  664946:	84 c0                                           	test   al,al
  664948:	74 13                                           	je     66495d <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x65>
  66494a:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664951:	0f b6 40 01                                     	movzx  eax,BYTE PTR [rax+0x1]
  664955:	3c 08                                           	cmp    al,0x8
  664957:	0f 85 a2 36 00 00                               	jne    667fff <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3707>
  66495d:	48 8b 05 64 9b 82 01                            	mov    rax,QWORD PTR [rip+0x1829b64]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  664964:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  66496b:	8b 95 a4 f7 ff ff                               	mov    edx,DWORD PTR [rbp-0x85c]
  664971:	89 d6                                           	mov    esi,edx
  664973:	48 89 c7                                        	mov    rdi,rax
  664976:	e8 c1 05 e7 ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  66497b:	48 89 85 d0 fd ff ff                            	mov    QWORD PTR [rbp-0x230],rax
  664982:	48 83 bd d0 fd ff ff 00                         	cmp    QWORD PTR [rbp-0x230],0x0
  66498a:	0f 84 75 36 00 00                               	je     668005 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x370d>
  664990:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  664997:	8b 90 78 01 00 00                               	mov    edx,DWORD PTR [rax+0x178]
  66499d:	48 8b 05 24 9b 82 01                            	mov    rax,QWORD PTR [rip+0x1829b24]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6649a4:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  6649ab:	89 d6                                           	mov    esi,edx
  6649ad:	48 89 c7                                        	mov    rdi,rax
  6649b0:	e8 79 6a e5 ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  6649b5:	48 89 85 d8 fd ff ff                            	mov    QWORD PTR [rbp-0x228],rax
  6649bc:	48 83 bd d8 fd ff ff 00                         	cmp    QWORD PTR [rbp-0x228],0x0
  6649c4:	0f 84 41 36 00 00                               	je     66800b <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3713>
  6649ca:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6649d1:	0f b6 40 01                                     	movzx  eax,BYTE PTR [rax+0x1]
  6649d5:	0f b6 c0                                        	movzx  eax,al
  6649d8:	83 f8 6e                                        	cmp    eax,0x6e
  6649db:	0f 87 ce 35 00 00                               	ja     667faf <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x36b7>
  6649e1:	89 c0                                           	mov    eax,eax
  6649e3:	48 8d 14 85 00 00 00 00                         	lea    rdx,[rax*4+0x0]
  6649eb:	48 8d 05 ce 66 d4 00                            	lea    rax,[rip+0xd466ce]        # 13ab0c0 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47bc0>
  6649f2:	8b 04 02                                        	mov    eax,DWORD PTR [rdx+rax*1]
  6649f5:	48 63 d0                                        	movsxd rdx,eax
  6649f8:	48 8d 05 c1 66 d4 00                            	lea    rax,[rip+0xd466c1]        # 13ab0c0 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47bc0>
  6649ff:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  664a03:	ff e0                                           	jmp    rax
