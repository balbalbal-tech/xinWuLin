
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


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
  664a05:	83 bd a4 f7 ff ff 00                            	cmp    DWORD PTR [rbp-0x85c],0x0
  664a0c:	0f 89 d5 00 00 00                               	jns    664ae7 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x1ef>
  664a12:	c7 85 fc fd ff ff 00 00 00 00                   	mov    DWORD PTR [rbp-0x204],0x0
  664a1c:	8b 85 a4 f7 ff ff                               	mov    eax,DWORD PTR [rbp-0x85c]
  664a22:	89 c2                                           	mov    edx,eax
  664a24:	f7 da                                           	neg    edx
  664a26:	48 8b 05 9b 9a 82 01                            	mov    rax,QWORD PTR [rip+0x1829a9b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  664a2d:	48 8b 80 a8 07 13 00                            	mov    rax,QWORD PTR [rax+0x1307a8]
  664a34:	89 d6                                           	mov    esi,edx
  664a36:	48 89 c7                                        	mov    rdi,rax
  664a39:	e8 a2 09 e7 ff                                  	call   4d53e0 <_ZN9KBlueBossD1Ev@@Base+0x8fa>
  664a3e:	48 89 85 00 fe ff ff                            	mov    QWORD PTR [rbp-0x200],rax
  664a45:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664a4c:	8b 48 02                                        	mov    ecx,DWORD PTR [rax+0x2]
  664a4f:	48 8b 85 00 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x200]
  664a56:	8b 50 7c                                        	mov    edx,DWORD PTR [rax+0x7c]
  664a59:	48 8b 85 00 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x200]
  664a60:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  664a63:	89 c6                                           	mov    esi,eax
  664a65:	48 8b 05 7c 7f 82 01                            	mov    rax,QWORD PTR [rip+0x1827f7c]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  664a6c:	48 8d b8 20 34 00 00                            	lea    rdi,[rax+0x3420]
  664a73:	e8 92 c9 fd ff                                  	call   64140a <_ZN11KResListSvrD1Ev@@Base+0x1725a>
  664a78:	89 85 fc fd ff ff                               	mov    DWORD PTR [rbp-0x204],eax
  664a7e:	83 bd fc fd ff ff 00                            	cmp    DWORD PTR [rbp-0x204],0x0
  664a85:	0f 8e 8c 35 00 00                               	jle    668017 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x371f>
  664a8b:	48 8b 05 36 9a 82 01                            	mov    rax,QWORD PTR [rip+0x1829a36]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  664a92:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  664a99:	8b 95 fc fd ff ff                               	mov    edx,DWORD PTR [rbp-0x204]
  664a9f:	89 d6                                           	mov    esi,edx
  664aa1:	48 89 c7                                        	mov    rdi,rax
  664aa4:	e8 85 69 e5 ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  664aa9:	48 89 85 08 fe ff ff                            	mov    QWORD PTR [rbp-0x1f8],rax
  664ab0:	48 83 bd 08 fe ff ff 00                         	cmp    QWORD PTR [rbp-0x1f8],0x0
  664ab8:	0f 84 5f 35 00 00                               	je     66801d <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3725>
  664abe:	48 8b 85 08 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1f8]
  664ac5:	48 8b 95 00 fe ff ff                            	mov    rdx,QWORD PTR [rbp-0x200]
  664acc:	48 89 c6                                        	mov    rsi,rax
  664acf:	48 8b 05 12 7f 82 01                            	mov    rax,QWORD PTR [rip+0x1827f12]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  664ad6:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  664add:	e8 28 56 fe ff                                  	call   64a10a <_ZN11KResListSvrD1Ev@@Base+0x1ff5a>
  664ae2:	e9 48 36 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  664ae7:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  664aee:	48 89 c7                                        	mov    rdi,rax
  664af1:	e8 5c e9 e7 ff                                  	call   4e3452 <_ZN12KNpcTemplateD1Ev@@Base+0xaca8>
  664af6:	48 89 85 f0 fd ff ff                            	mov    QWORD PTR [rbp-0x210],rax
  664afd:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664b04:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  664b07:	89 c6                                           	mov    esi,eax
  664b09:	48 8b 05 b8 99 82 01                            	mov    rax,QWORD PTR [rip+0x18299b8]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  664b10:	48 8d 78 28                                     	lea    rdi,[rax+0x28]
  664b14:	e8 05 93 e6 ff                                  	call   4cde1e <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xeda4>
  664b19:	89 85 e4 fd ff ff                               	mov    DWORD PTR [rbp-0x21c],eax
  664b1f:	83 bd e4 fd ff ff 00                            	cmp    DWORD PTR [rbp-0x21c],0x0
  664b26:	0f 8e f7 34 00 00                               	jle    668023 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x372b>
  664b2c:	48 8b 05 95 99 82 01                            	mov    rax,QWORD PTR [rip+0x1829995]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  664b33:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  664b3a:	8b 95 e4 fd ff ff                               	mov    edx,DWORD PTR [rbp-0x21c]
  664b40:	89 d6                                           	mov    esi,edx
  664b42:	48 89 c7                                        	mov    rdi,rax
  664b45:	e8 e4 68 e5 ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  664b4a:	48 89 85 e8 fd ff ff                            	mov    QWORD PTR [rbp-0x218],rax
  664b51:	48 83 bd e8 fd ff ff 00                         	cmp    QWORD PTR [rbp-0x218],0x0
  664b59:	0f 84 ca 34 00 00                               	je     668029 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3731>
  664b5f:	48 8b 85 e8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x218]
  664b66:	48 89 c7                                        	mov    rdi,rax
  664b69:	e8 ac c0 f6 ff                                  	call   5d0c1a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f34c>
  664b6e:	85 c0                                           	test   eax,eax
  664b70:	0f 95 c0                                        	setne  al
  664b73:	84 c0                                           	test   al,al
  664b75:	74 26                                           	je     664b9d <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2a5>
  664b77:	48 8b 95 d8 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x228]
  664b7e:	48 8b 85 e8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x218]
  664b85:	48 89 d6                                        	mov    rsi,rdx
  664b88:	48 89 c7                                        	mov    rdi,rax
  664b8b:	e8 6c c2 f6 ff                                  	call   5d0dfc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f52e>
  664b90:	85 c0                                           	test   eax,eax
  664b92:	0f 95 c0                                        	setne  al
  664b95:	84 c0                                           	test   al,al
  664b97:	0f 85 92 34 00 00                               	jne    66802f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3737>
  664b9d:	48 8b 85 e8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x218]
  664ba4:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  664bab:	48 89 c6                                        	mov    rsi,rax
  664bae:	48 8b 05 33 7e 82 01                            	mov    rax,QWORD PTR [rip+0x1827e33]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  664bb5:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  664bbc:	e8 df 49 fe ff                                  	call   6495a0 <_ZN11KResListSvrD1Ev@@Base+0x1f3f0>
  664bc1:	48 8b 85 e8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x218]
  664bc8:	48 8d 90 c0 01 00 00                            	lea    rdx,[rax+0x1c0]
  664bcf:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  664bd6:	48 89 c6                                        	mov    rsi,rax
  664bd9:	48 89 d7                                        	mov    rdi,rdx
  664bdc:	e8 33 82 fa ff                                  	call   60ce14 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xd880>
  664be1:	48 8b 85 e8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x218]
  664be8:	48 89 c7                                        	mov    rdi,rax
  664beb:	e8 a4 af f9 ff                                  	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  664bf0:	48 89 85 10 fe ff ff                            	mov    QWORD PTR [rbp-0x1f0],rax
  664bf7:	48 83 bd 10 fe ff ff 00                         	cmp    QWORD PTR [rbp-0x1f0],0x0
  664bff:	0f 84 30 34 00 00                               	je     668035 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x373d>
  664c05:	48 8b 85 10 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1f0]
  664c0c:	48 8d 90 f0 5c 00 00                            	lea    rdx,[rax+0x5cf0]
  664c13:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  664c1a:	48 89 c6                                        	mov    rsi,rax
  664c1d:	48 89 d7                                        	mov    rdi,rdx
  664c20:	e8 3f ad ec ff                                  	call   52f964 <_ZN15KPlayerEventManD1Ev@@Base+0x1f90e>
  664c25:	e9 05 35 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  664c2a:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664c31:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  664c34:	89 c6                                           	mov    esi,eax
  664c36:	48 8b 05 8b 98 82 01                            	mov    rax,QWORD PTR [rip+0x182988b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  664c3d:	48 8d 78 28                                     	lea    rdi,[rax+0x28]
  664c41:	e8 d8 91 e6 ff                                  	call   4cde1e <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xeda4>
  664c46:	89 85 1c fe ff ff                               	mov    DWORD PTR [rbp-0x1e4],eax
  664c4c:	83 bd 1c fe ff ff 00                            	cmp    DWORD PTR [rbp-0x1e4],0x0
  664c53:	0f 8e e2 33 00 00                               	jle    66803b <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3743>
  664c59:	48 8b 05 68 98 82 01                            	mov    rax,QWORD PTR [rip+0x1829868]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  664c60:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  664c67:	8b 95 1c fe ff ff                               	mov    edx,DWORD PTR [rbp-0x1e4]
  664c6d:	89 d6                                           	mov    esi,edx
  664c6f:	48 89 c7                                        	mov    rdi,rax
  664c72:	e8 b7 67 e5 ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  664c77:	48 89 85 20 fe ff ff                            	mov    QWORD PTR [rbp-0x1e0],rax
  664c7e:	48 83 bd 20 fe ff ff 00                         	cmp    QWORD PTR [rbp-0x1e0],0x0
  664c86:	0f 84 b5 33 00 00                               	je     668041 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3749>
  664c8c:	48 8b 85 20 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1e0]
  664c93:	48 8d 90 c0 01 00 00                            	lea    rdx,[rax+0x1c0]
  664c9a:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  664ca1:	48 89 c6                                        	mov    rsi,rax
  664ca4:	48 89 d7                                        	mov    rdi,rdx
  664ca7:	e8 68 81 fa ff                                  	call   60ce14 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xd880>
  664cac:	48 8b 85 20 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1e0]
  664cb3:	48 89 c7                                        	mov    rdi,rax
  664cb6:	e8 d9 ae f9 ff                                  	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  664cbb:	48 89 85 28 fe ff ff                            	mov    QWORD PTR [rbp-0x1d8],rax
  664cc2:	48 83 bd 28 fe ff ff 00                         	cmp    QWORD PTR [rbp-0x1d8],0x0
  664cca:	0f 84 77 33 00 00                               	je     668047 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x374f>
  664cd0:	48 8b 85 28 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1d8]
  664cd7:	48 8d 90 f0 5c 00 00                            	lea    rdx,[rax+0x5cf0]
  664cde:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  664ce5:	48 89 c6                                        	mov    rsi,rax
  664ce8:	48 89 d7                                        	mov    rdi,rdx
  664ceb:	e8 74 ac ec ff                                  	call   52f964 <_ZN15KPlayerEventManD1Ev@@Base+0x1f90e>
  664cf0:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  664cf7:	48 8b 85 28 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1d8]
  664cfe:	48 89 c6                                        	mov    rsi,rax
  664d01:	48 8b 05 e0 7c 82 01                            	mov    rax,QWORD PTR [rip+0x1827ce0]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  664d08:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  664d0f:	e8 4c c6 fe ff                                  	call   651360 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x6840>
  664d14:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  664d1b:	48 8b 85 28 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1d8]
  664d22:	48 89 c6                                        	mov    rsi,rax
  664d25:	48 8b 05 bc 7c 82 01                            	mov    rax,QWORD PTR [rip+0x1827cbc]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  664d2c:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  664d33:	e8 3c c8 fe ff                                  	call   651574 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x6a54>
  664d38:	e9 f2 33 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  664d3d:	83 bd a4 f7 ff ff 00                            	cmp    DWORD PTR [rbp-0x85c],0x0
  664d44:	79 48                                           	jns    664d8e <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x496>
  664d46:	8b 85 a4 f7 ff ff                               	mov    eax,DWORD PTR [rbp-0x85c]
  664d4c:	89 c2                                           	mov    edx,eax
  664d4e:	f7 da                                           	neg    edx
  664d50:	48 8b 05 71 97 82 01                            	mov    rax,QWORD PTR [rip+0x1829771]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  664d57:	48 8b 80 a8 07 13 00                            	mov    rax,QWORD PTR [rax+0x1307a8]
  664d5e:	89 d6                                           	mov    esi,edx
  664d60:	48 89 c7                                        	mov    rdi,rax
  664d63:	e8 78 06 e7 ff                                  	call   4d53e0 <_ZN9KBlueBossD1Ev@@Base+0x8fa>
  664d68:	8b 90 50 01 00 00                               	mov    edx,DWORD PTR [rax+0x150]
  664d6e:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664d75:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  664d78:	89 c6                                           	mov    esi,eax
  664d7a:	48 8b 05 9f 75 82 01                            	mov    rax,QWORD PTR [rip+0x182759f]        # 1e8c320 <g_ObjSet@@Base-0xb4da40>
  664d81:	48 89 c7                                        	mov    rdi,rax
  664d84:	e8 61 d7 14 00                                  	call   7b24ea <_ZN10KObjectSetD1Ev@@Base+0x8b2>
  664d89:	e9 a1 33 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  664d8e:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  664d95:	8b 90 fc 02 00 00                               	mov    edx,DWORD PTR [rax+0x2fc]
  664d9b:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664da2:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  664da5:	89 c6                                           	mov    esi,eax
  664da7:	48 8b 05 72 75 82 01                            	mov    rax,QWORD PTR [rip+0x1827572]        # 1e8c320 <g_ObjSet@@Base-0xb4da40>
  664dae:	48 89 c7                                        	mov    rdi,rax
  664db1:	e8 34 d7 14 00                                  	call   7b24ea <_ZN10KObjectSetD1Ev@@Base+0x8b2>
  664db6:	e9 74 33 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  664dbb:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664dc2:	8b 50 02                                        	mov    edx,DWORD PTR [rax+0x2]
  664dc5:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  664dcc:	89 d6                                           	mov    esi,edx
  664dce:	48 89 c7                                        	mov    rdi,rax
  664dd1:	e8 86 8d e7 ff                                  	call   4ddb5c <_ZN12KNpcTemplateD1Ev@@Base+0x53b2>
  664dd6:	e9 54 33 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  664ddb:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664de2:	0f b6 40 04                                     	movzx  eax,BYTE PTR [rax+0x4]
  664de6:	0f b6 c8                                        	movzx  ecx,al
  664de9:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664df0:	0f b6 40 03                                     	movzx  eax,BYTE PTR [rax+0x3]
  664df4:	0f b6 d0                                        	movzx  edx,al
  664df7:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664dfe:	0f b6 40 02                                     	movzx  eax,BYTE PTR [rax+0x2]
  664e02:	0f b6 c0                                        	movzx  eax,al
  664e05:	48 8b 9d d0 fd ff ff                            	mov    rbx,QWORD PTR [rbp-0x230]
  664e0c:	48 81 c3 a8 03 00 00                            	add    rbx,0x3a8
  664e13:	89 c6                                           	mov    esi,eax
  664e15:	48 89 df                                        	mov    rdi,rbx
  664e18:	e8 21 00 10 00                                  	call   764e3e <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x3526a>
  664e1d:	e9 0d 33 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  664e22:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664e29:	0f b6 40 04                                     	movzx  eax,BYTE PTR [rax+0x4]
  664e2d:	0f b6 d8                                        	movzx  ebx,al
  664e30:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664e37:	0f b6 40 03                                     	movzx  eax,BYTE PTR [rax+0x3]
  664e3b:	0f b6 c8                                        	movzx  ecx,al
  664e3e:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664e45:	0f b6 40 02                                     	movzx  eax,BYTE PTR [rax+0x2]
  664e49:	0f b6 d0                                        	movzx  edx,al
  664e4c:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  664e53:	41 89 d8                                        	mov    r8d,ebx
  664e56:	48 89 c6                                        	mov    rsi,rax
  664e59:	48 8b 05 68 96 82 01                            	mov    rax,QWORD PTR [rip+0x1829668]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  664e60:	48 8d b8 88 e2 12 00                            	lea    rdi,[rax+0x12e288]
  664e67:	e8 32 e1 2d 00                                  	call   942f9e <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x14cb3>
  664e6c:	e9 be 32 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  664e71:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664e78:	8b 50 02                                        	mov    edx,DWORD PTR [rax+0x2]
  664e7b:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  664e82:	89 d6                                           	mov    esi,edx
  664e84:	48 89 c7                                        	mov    rdi,rax
  664e87:	e8 f8 86 e7 ff                                  	call   4dd584 <_ZN12KNpcTemplateD1Ev@@Base+0x4dda>
  664e8c:	e9 9e 32 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  664e91:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664e98:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  664e9b:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  664ea2:	48 81 c2 a8 03 00 00                            	add    rdx,0x3a8
  664ea9:	89 c6                                           	mov    esi,eax
  664eab:	48 89 d7                                        	mov    rdi,rdx
  664eae:	e8 63 0f 10 00                                  	call   765e16 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x36242>
  664eb3:	89 85 30 fe ff ff                               	mov    DWORD PTR [rbp-0x1d0],eax
  664eb9:	83 bd 30 fe ff ff 00                            	cmp    DWORD PTR [rbp-0x1d0],0x0
  664ec0:	0f 8e 87 31 00 00                               	jle    66804d <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3755>
  664ec6:	8b 85 30 fe ff ff                               	mov    eax,DWORD PTR [rbp-0x1d0]
  664ecc:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  664ed3:	48 63 d0                                        	movsxd rdx,eax
  664ed6:	48 89 d0                                        	mov    rax,rdx
  664ed9:	48 c1 e0 02                                     	shl    rax,0x2
  664edd:	48 01 d0                                        	add    rax,rdx
  664ee0:	48 c1 e0 02                                     	shl    rax,0x2
  664ee4:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  664ee8:	48 05 40 06 00 00                               	add    rax,0x640
  664eee:	8b 40 10                                        	mov    eax,DWORD PTR [rax+0x10]
  664ef1:	89 85 34 fe ff ff                               	mov    DWORD PTR [rbp-0x1cc],eax
  664ef7:	83 bd 34 fe ff ff 00                            	cmp    DWORD PTR [rbp-0x1cc],0x0
  664efe:	0f 8e 4f 31 00 00                               	jle    668053 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x375b>
  664f04:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  664f0b:	8b 90 5c 03 00 00                               	mov    edx,DWORD PTR [rax+0x35c]
  664f11:	8b 8d 34 fe ff ff                               	mov    ecx,DWORD PTR [rbp-0x1cc]
  664f17:	8b 85 a4 f7 ff ff                               	mov    eax,DWORD PTR [rbp-0x85c]
  664f1d:	89 c6                                           	mov    esi,eax
  664f1f:	48 8b 05 8a 47 82 01                            	mov    rax,QWORD PTR [rip+0x182478a]        # 1e896b0 <g_BuySell@@Base-0x989490>
  664f26:	48 89 c7                                        	mov    rdi,rax
  664f29:	e8 be 89 09 00                                  	call   6fd8ec <_ZN8KBuySellD1Ev@@Base+0x15a2>
  664f2e:	e9 fc 31 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  664f33:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664f3a:	8b 50 02                                        	mov    edx,DWORD PTR [rax+0x2]
  664f3d:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  664f44:	89 d6                                           	mov    esi,edx
  664f46:	48 89 c7                                        	mov    rdi,rax
  664f49:	e8 48 c7 e7 ff                                  	call   4e1696 <_ZN12KNpcTemplateD1Ev@@Base+0x8eec>
  664f4e:	e9 dc 31 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  664f53:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  664f5a:	48 89 c7                                        	mov    rdi,rax
  664f5d:	e8 de c0 e7 ff                                  	call   4e1040 <_ZN12KNpcTemplateD1Ev@@Base+0x8896>
  664f62:	e9 c8 31 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  664f67:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  664f6e:	48 05 f0 5c 00 00                               	add    rax,0x5cf0
  664f74:	48 89 c7                                        	mov    rdi,rax
  664f77:	e8 36 ab ec ff                                  	call   52fab2 <_ZN15KPlayerEventManD1Ev@@Base+0x1fa5c>
  664f7c:	e9 ae 31 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  664f81:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664f88:	8b 50 02                                        	mov    edx,DWORD PTR [rax+0x2]
  664f8b:	8b 85 a4 f7 ff ff                               	mov    eax,DWORD PTR [rbp-0x85c]
  664f91:	b9 00 00 00 00                                  	mov    ecx,0x0
  664f96:	89 c6                                           	mov    esi,eax
  664f98:	48 8b 05 29 95 82 01                            	mov    rax,QWORD PTR [rip+0x1829529]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  664f9f:	48 8d b8 e0 ce 12 00                            	lea    rdi,[rax+0x12cee0]
  664fa6:	e8 67 b1 1e 00                                  	call   850112 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x16ed8>
  664fab:	e9 7f 31 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  664fb0:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664fb7:	8b 50 02                                        	mov    edx,DWORD PTR [rax+0x2]
  664fba:	8b 85 a4 f7 ff ff                               	mov    eax,DWORD PTR [rbp-0x85c]
  664fc0:	b9 01 00 00 00                                  	mov    ecx,0x1
  664fc5:	89 c6                                           	mov    esi,eax
  664fc7:	48 8b 05 fa 94 82 01                            	mov    rax,QWORD PTR [rip+0x18294fa]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  664fce:	48 8d b8 e0 ce 12 00                            	lea    rdi,[rax+0x12cee0]
  664fd5:	e8 38 b1 1e 00                                  	call   850112 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x16ed8>
  664fda:	e9 50 31 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  664fdf:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  664fe6:	8b 50 02                                        	mov    edx,DWORD PTR [rax+0x2]
  664fe9:	8b 85 a4 f7 ff ff                               	mov    eax,DWORD PTR [rbp-0x85c]
  664fef:	b9 02 00 00 00                                  	mov    ecx,0x2
  664ff4:	89 c6                                           	mov    esi,eax
  664ff6:	48 8b 05 cb 94 82 01                            	mov    rax,QWORD PTR [rip+0x18294cb]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  664ffd:	48 8d b8 e0 ce 12 00                            	lea    rdi,[rax+0x12cee0]
  665004:	e8 09 b1 1e 00                                  	call   850112 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x16ed8>
  665009:	e9 21 31 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66500e:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665015:	8b 50 02                                        	mov    edx,DWORD PTR [rax+0x2]
  665018:	8b 85 a4 f7 ff ff                               	mov    eax,DWORD PTR [rbp-0x85c]
  66501e:	b9 ff ff ff ff                                  	mov    ecx,0xffffffff
  665023:	89 c6                                           	mov    esi,eax
  665025:	48 8b 05 9c 94 82 01                            	mov    rax,QWORD PTR [rip+0x182949c]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  66502c:	48 8d b8 e0 ce 12 00                            	lea    rdi,[rax+0x12cee0]
  665033:	e8 5c cd 1e 00                                  	call   851d94 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x18b5a>
  665038:	e9 f2 30 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66503d:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665044:	8b 50 02                                        	mov    edx,DWORD PTR [rax+0x2]
  665047:	8b 85 a4 f7 ff ff                               	mov    eax,DWORD PTR [rbp-0x85c]
  66504d:	b9 fd ff ff ff                                  	mov    ecx,0xfffffffd
  665052:	89 c6                                           	mov    esi,eax
  665054:	48 8b 05 6d 94 82 01                            	mov    rax,QWORD PTR [rip+0x182946d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  66505b:	48 8d b8 e0 ce 12 00                            	lea    rdi,[rax+0x12cee0]
  665062:	e8 2d cd 1e 00                                  	call   851d94 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x18b5a>
  665067:	e9 c3 30 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66506c:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665073:	8b 50 02                                        	mov    edx,DWORD PTR [rax+0x2]
  665076:	8b 85 a4 f7 ff ff                               	mov    eax,DWORD PTR [rbp-0x85c]
  66507c:	b9 fc ff ff ff                                  	mov    ecx,0xfffffffc
  665081:	89 c6                                           	mov    esi,eax
  665083:	48 8b 05 3e 94 82 01                            	mov    rax,QWORD PTR [rip+0x182943e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  66508a:	48 8d b8 e0 ce 12 00                            	lea    rdi,[rax+0x12cee0]
  665091:	e8 fe cc 1e 00                                  	call   851d94 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x18b5a>
  665096:	e9 94 30 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66509b:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6650a2:	8b 50 02                                        	mov    edx,DWORD PTR [rax+0x2]
  6650a5:	8b 85 a4 f7 ff ff                               	mov    eax,DWORD PTR [rbp-0x85c]
  6650ab:	b9 03 00 00 00                                  	mov    ecx,0x3
  6650b0:	89 c6                                           	mov    esi,eax
  6650b2:	48 8b 05 0f 94 82 01                            	mov    rax,QWORD PTR [rip+0x182940f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6650b9:	48 8d b8 e0 ce 12 00                            	lea    rdi,[rax+0x12cee0]
  6650c0:	e8 4d b0 1e 00                                  	call   850112 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x16ed8>
  6650c5:	e9 65 30 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6650ca:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  6650d1:	8b 90 78 01 00 00                               	mov    edx,DWORD PTR [rax+0x178]
  6650d7:	48 8b 05 ea 93 82 01                            	mov    rax,QWORD PTR [rip+0x18293ea]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6650de:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  6650e5:	89 d6                                           	mov    esi,edx
  6650e7:	48 89 c7                                        	mov    rdi,rax
  6650ea:	e8 3f 63 e5 ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  6650ef:	48 89 85 38 fe ff ff                            	mov    QWORD PTR [rbp-0x1c8],rax
  6650f6:	48 8b 85 38 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1c8]
  6650fd:	0f b6 80 d2 00 00 00                            	movzx  eax,BYTE PTR [rax+0xd2]
  665104:	0f be c0                                        	movsx  eax,al
  665107:	89 85 40 fe ff ff                               	mov    DWORD PTR [rbp-0x1c0],eax
  66510d:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665114:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  665117:	89 85 44 fe ff ff                               	mov    DWORD PTR [rbp-0x1bc],eax
  66511d:	48 c7 85 b0 fc ff ff 00 00 00 00                	mov    QWORD PTR [rbp-0x350],0x0
  665128:	48 8d 9d b8 fc ff ff                            	lea    rbx,[rbp-0x348]
  66512f:	b8 00 00 00 00                                  	mov    eax,0x0
  665134:	ba 09 00 00 00                                  	mov    edx,0x9
  665139:	48 89 df                                        	mov    rdi,rbx
  66513c:	48 89 d1                                        	mov    rcx,rdx
  66513f:	f3 48 ab                                        	rep stos QWORD PTR es:[rdi],rax
  665142:	83 bd 40 fe ff ff 20                            	cmp    DWORD PTR [rbp-0x1c0],0x20
  665149:	0f 87 d7 02 00 00                               	ja     665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  66514f:	8b 85 40 fe ff ff                               	mov    eax,DWORD PTR [rbp-0x1c0]
  665155:	48 8d 14 85 00 00 00 00                         	lea    rdx,[rax*4+0x0]
  66515d:	48 8d 05 18 61 d4 00                            	lea    rax,[rip+0xd46118]        # 13ab27c <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47d7c>
  665164:	8b 04 02                                        	mov    eax,DWORD PTR [rdx+rax*1]
  665167:	48 63 d0                                        	movsxd rdx,eax
  66516a:	48 8d 05 0b 61 d4 00                            	lea    rax,[rip+0xd4610b]        # 13ab27c <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47d7c>
  665171:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  665175:	ff e0                                           	jmp    rax
  665177:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  66517e:	ba 23 00 00 00                                  	mov    edx,0x23
  665183:	48 8d 35 76 58 d4 00                            	lea    rsi,[rip+0xd45876]        # 13aaa00 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47500>
  66518a:	48 89 c7                                        	mov    rdi,rax
  66518d:	e8 36 6e de ff                                  	call   44bfc8 <memcpy@plt>
  665192:	e9 8f 02 00 00                                  	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  665197:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  66519e:	ba 23 00 00 00                                  	mov    edx,0x23
  6651a3:	48 8d 35 7e 58 d4 00                            	lea    rsi,[rip+0xd4587e]        # 13aaa28 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47528>
  6651aa:	48 89 c7                                        	mov    rdi,rax
  6651ad:	e8 16 6e de ff                                  	call   44bfc8 <memcpy@plt>
  6651b2:	e9 6f 02 00 00                                  	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  6651b7:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  6651be:	ba 23 00 00 00                                  	mov    edx,0x23
  6651c3:	48 8d 35 86 58 d4 00                            	lea    rsi,[rip+0xd45886]        # 13aaa50 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47550>
  6651ca:	48 89 c7                                        	mov    rdi,rax
  6651cd:	e8 f6 6d de ff                                  	call   44bfc8 <memcpy@plt>
  6651d2:	e9 4f 02 00 00                                  	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  6651d7:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  6651de:	ba 25 00 00 00                                  	mov    edx,0x25
  6651e3:	48 8d 35 8e 58 d4 00                            	lea    rsi,[rip+0xd4588e]        # 13aaa78 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47578>
  6651ea:	48 89 c7                                        	mov    rdi,rax
  6651ed:	e8 d6 6d de ff                                  	call   44bfc8 <memcpy@plt>
  6651f2:	e9 2f 02 00 00                                  	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  6651f7:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  6651fe:	ba 25 00 00 00                                  	mov    edx,0x25
  665203:	48 8d 35 96 58 d4 00                            	lea    rsi,[rip+0xd45896]        # 13aaaa0 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x475a0>
  66520a:	48 89 c7                                        	mov    rdi,rax
  66520d:	e8 b6 6d de ff                                  	call   44bfc8 <memcpy@plt>
  665212:	e9 0f 02 00 00                                  	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  665217:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  66521e:	ba 27 00 00 00                                  	mov    edx,0x27
  665223:	48 8d 35 9e 58 d4 00                            	lea    rsi,[rip+0xd4589e]        # 13aaac8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x475c8>
  66522a:	48 89 c7                                        	mov    rdi,rax
  66522d:	e8 96 6d de ff                                  	call   44bfc8 <memcpy@plt>
  665232:	e9 ef 01 00 00                                  	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  665237:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  66523e:	ba 27 00 00 00                                  	mov    edx,0x27
  665243:	48 8d 35 a6 58 d4 00                            	lea    rsi,[rip+0xd458a6]        # 13aaaf0 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x475f0>
  66524a:	48 89 c7                                        	mov    rdi,rax
  66524d:	e8 76 6d de ff                                  	call   44bfc8 <memcpy@plt>
  665252:	e9 cf 01 00 00                                  	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  665257:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  66525e:	ba 25 00 00 00                                  	mov    edx,0x25
  665263:	48 8d 35 ae 58 d4 00                            	lea    rsi,[rip+0xd458ae]        # 13aab18 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47618>
  66526a:	48 89 c7                                        	mov    rdi,rax
  66526d:	e8 56 6d de ff                                  	call   44bfc8 <memcpy@plt>
  665272:	e9 af 01 00 00                                  	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  665277:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  66527e:	ba 25 00 00 00                                  	mov    edx,0x25
  665283:	48 8d 35 b6 58 d4 00                            	lea    rsi,[rip+0xd458b6]        # 13aab40 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47640>
  66528a:	48 89 c7                                        	mov    rdi,rax
  66528d:	e8 36 6d de ff                                  	call   44bfc8 <memcpy@plt>
  665292:	e9 8f 01 00 00                                  	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  665297:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  66529e:	ba 27 00 00 00                                  	mov    edx,0x27
  6652a3:	48 8d 35 be 58 d4 00                            	lea    rsi,[rip+0xd458be]        # 13aab68 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47668>
  6652aa:	48 89 c7                                        	mov    rdi,rax
  6652ad:	e8 16 6d de ff                                  	call   44bfc8 <memcpy@plt>
  6652b2:	e9 6f 01 00 00                                  	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  6652b7:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  6652be:	ba 27 00 00 00                                  	mov    edx,0x27
  6652c3:	48 8d 35 c6 58 d4 00                            	lea    rsi,[rip+0xd458c6]        # 13aab90 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47690>
  6652ca:	48 89 c7                                        	mov    rdi,rax
  6652cd:	e8 f6 6c de ff                                  	call   44bfc8 <memcpy@plt>
  6652d2:	e9 4f 01 00 00                                  	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  6652d7:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  6652de:	ba 29 00 00 00                                  	mov    edx,0x29
  6652e3:	48 8d 35 ce 58 d4 00                            	lea    rsi,[rip+0xd458ce]        # 13aabb8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x476b8>
  6652ea:	48 89 c7                                        	mov    rdi,rax
  6652ed:	e8 d6 6c de ff                                  	call   44bfc8 <memcpy@plt>
  6652f2:	e9 2f 01 00 00                                  	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  6652f7:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  6652fe:	ba 29 00 00 00                                  	mov    edx,0x29
  665303:	48 8d 35 de 58 d4 00                            	lea    rsi,[rip+0xd458de]        # 13aabe8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x476e8>
  66530a:	48 89 c7                                        	mov    rdi,rax
  66530d:	e8 b6 6c de ff                                  	call   44bfc8 <memcpy@plt>
  665312:	e9 0f 01 00 00                                  	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  665317:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  66531e:	ba 23 00 00 00                                  	mov    edx,0x23
  665323:	48 8d 35 ee 58 d4 00                            	lea    rsi,[rip+0xd458ee]        # 13aac18 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47718>
  66532a:	48 89 c7                                        	mov    rdi,rax
  66532d:	e8 96 6c de ff                                  	call   44bfc8 <memcpy@plt>
  665332:	e9 ef 00 00 00                                  	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  665337:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  66533e:	ba 25 00 00 00                                  	mov    edx,0x25
  665343:	48 8d 35 f6 58 d4 00                            	lea    rsi,[rip+0xd458f6]        # 13aac40 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47740>
  66534a:	48 89 c7                                        	mov    rdi,rax
  66534d:	e8 76 6c de ff                                  	call   44bfc8 <memcpy@plt>
  665352:	e9 cf 00 00 00                                  	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  665357:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  66535e:	ba 23 00 00 00                                  	mov    edx,0x23
  665363:	48 8d 35 fe 58 d4 00                            	lea    rsi,[rip+0xd458fe]        # 13aac68 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47768>
  66536a:	48 89 c7                                        	mov    rdi,rax
  66536d:	e8 56 6c de ff                                  	call   44bfc8 <memcpy@plt>
  665372:	e9 af 00 00 00                                  	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  665377:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  66537e:	ba 23 00 00 00                                  	mov    edx,0x23
  665383:	48 8d 35 06 59 d4 00                            	lea    rsi,[rip+0xd45906]        # 13aac90 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47790>
  66538a:	48 89 c7                                        	mov    rdi,rax
  66538d:	e8 36 6c de ff                                  	call   44bfc8 <memcpy@plt>
  665392:	e9 8f 00 00 00                                  	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  665397:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  66539e:	ba 23 00 00 00                                  	mov    edx,0x23
  6653a3:	48 8d 35 0e 59 d4 00                            	lea    rsi,[rip+0xd4590e]        # 13aacb8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x477b8>
  6653aa:	48 89 c7                                        	mov    rdi,rax
  6653ad:	e8 16 6c de ff                                  	call   44bfc8 <memcpy@plt>
  6653b2:	eb 72                                           	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  6653b4:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  6653bb:	ba 21 00 00 00                                  	mov    edx,0x21
  6653c0:	48 8d 35 19 59 d4 00                            	lea    rsi,[rip+0xd45919]        # 13aace0 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x477e0>
  6653c7:	48 89 c7                                        	mov    rdi,rax
  6653ca:	e8 f9 6b de ff                                  	call   44bfc8 <memcpy@plt>
  6653cf:	eb 55                                           	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  6653d1:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  6653d8:	ba 23 00 00 00                                  	mov    edx,0x23
  6653dd:	48 8d 35 24 59 d4 00                            	lea    rsi,[rip+0xd45924]        # 13aad08 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47808>
  6653e4:	48 89 c7                                        	mov    rdi,rax
  6653e7:	e8 dc 6b de ff                                  	call   44bfc8 <memcpy@plt>
  6653ec:	eb 38                                           	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  6653ee:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  6653f5:	ba 23 00 00 00                                  	mov    edx,0x23
  6653fa:	48 8d 35 2f 59 d4 00                            	lea    rsi,[rip+0xd4592f]        # 13aad30 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47830>
  665401:	48 89 c7                                        	mov    rdi,rax
  665404:	e8 bf 6b de ff                                  	call   44bfc8 <memcpy@plt>
  665409:	eb 1b                                           	jmp    665426 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb2e>
  66540b:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  665412:	ba 23 00 00 00                                  	mov    edx,0x23
  665417:	48 8d 35 3a 59 d4 00                            	lea    rsi,[rip+0xd4593a]        # 13aad58 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47858>
  66541e:	48 89 c7                                        	mov    rdi,rax
  665421:	e8 a2 6b de ff                                  	call   44bfc8 <memcpy@plt>
  665426:	48 c7 85 48 fe ff ff 00 00 00 00                	mov    QWORD PTR [rbp-0x1b8],0x0
  665431:	0f b6 85 b0 fc ff ff                            	movzx  eax,BYTE PTR [rbp-0x350]
  665438:	84 c0                                           	test   al,al
  66543a:	0f 84 19 2c 00 00                               	je     668059 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3761>
  665440:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  665447:	48 89 c6                                        	mov    rsi,rax
  66544a:	48 8b 05 4f 7e 82 01                            	mov    rax,QWORD PTR [rip+0x1827e4f]        # 1e8d2a0 <g_LuaScript@@Base-0x283de0>
  665451:	48 89 c7                                        	mov    rdi,rax
  665454:	e8 33 10 09 00                                  	call   6f648c <_ZN11KSortScriptD1Ev@@Base+0xba0>
  665459:	48 89 85 48 fe ff ff                            	mov    QWORD PTR [rbp-0x1b8],rax
  665460:	48 83 bd 48 fe ff ff 00                         	cmp    QWORD PTR [rbp-0x1b8],0x0
  665468:	75 2a                                           	jne    665494 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xb9c>
  66546a:	48 8b 05 4f 7d 82 01                            	mov    rax,QWORD PTR [rip+0x1827d4f]        # 1e8d1c0 <g_strTable@@Base-0x2a77220>
  665471:	48 8d 80 00 55 03 00                            	lea    rax,[rax+0x35500]
  665478:	48 8d 95 b0 fc ff ff                            	lea    rdx,[rbp-0x350]
  66547f:	48 89 d6                                        	mov    rsi,rdx
  665482:	48 89 c7                                        	mov    rdi,rax
  665485:	b8 00 00 00 00                                  	mov    eax,0x0
  66548a:	e8 d5 9a 8f 00                                  	call   f5ef64 <_ZN9KPackListD1Ev@@Base+0x80c>
  66548f:	e9 9b 2c 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  665494:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  66549b:	48 89 c7                                        	mov    rdi,rax
  66549e:	e8 68 13 8f 00                                  	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  6654a3:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  6654aa:	89 82 a8 75 08 00                               	mov    DWORD PTR [rdx+0x875a8],eax
  6654b0:	c7 85 bc fd ff ff 01 00 00 00                   	mov    DWORD PTR [rbp-0x244],0x1
  6654ba:	48 8d 95 bc fd ff ff                            	lea    rdx,[rbp-0x244]
  6654c1:	48 8b 85 48 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1b8]
  6654c8:	48 89 d6                                        	mov    rsi,rdx
  6654cb:	48 89 c7                                        	mov    rdi,rax
  6654ce:	e8 7b 24 90 00                                  	call   f6794e <_ZN8KMemListD1Ev@@Base+0x6d0c>
  6654d3:	f2 0f 2a 85 a4 f7 ff ff                         	cvtsi2sd xmm0,DWORD PTR [rbp-0x85c]
  6654db:	48 8b 85 48 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1b8]
  6654e2:	48 89 c7                                        	mov    rdi,rax
  6654e5:	e8 bc 26 90 00                                  	call   f67ba6 <_ZN8KMemListD1Ev@@Base+0x6f64>
  6654ea:	48 8b 85 48 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1b8]
  6654f1:	48 8d 35 83 58 d4 00                            	lea    rsi,[rip+0xd45883]        # 13aad7b <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x4787b>
  6654f8:	48 89 c7                                        	mov    rdi,rax
  6654fb:	e8 aa 25 90 00                                  	call   f67aaa <_ZN8KMemListD1Ev@@Base+0x6e68>
  665500:	48 8b 85 48 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1b8]
  665507:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  66550a:	48 83 c0 38                                     	add    rax,0x38
  66550e:	48 8b 18                                        	mov    rbx,QWORD PTR [rax]
  665511:	8b 95 44 fe ff ff                               	mov    edx,DWORD PTR [rbp-0x1bc]
  665517:	48 8b 85 48 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1b8]
  66551e:	41 89 d0                                        	mov    r8d,edx
  665521:	48 8d 0d bb 53 d4 00                            	lea    rcx,[rip+0xd453bb]        # 13aa8e3 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x473e3>
  665528:	ba 00 00 00 00                                  	mov    edx,0x0
  66552d:	48 8d 35 53 58 d4 00                            	lea    rsi,[rip+0xd45853]        # 13aad87 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47887>
  665534:	48 89 c7                                        	mov    rdi,rax
  665537:	b8 00 00 00 00                                  	mov    eax,0x0
  66553c:	ff d3                                           	call   rbx
  66553e:	8b 95 bc fd ff ff                               	mov    edx,DWORD PTR [rbp-0x244]
  665544:	48 8b 85 48 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1b8]
  66554b:	89 d6                                           	mov    esi,edx
  66554d:	48 89 c7                                        	mov    rdi,rax
  665550:	e8 39 24 90 00                                  	call   f6798e <_ZN8KMemListD1Ev@@Base+0x6d4c>
  665555:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  66555c:	8b 95 44 fe ff ff                               	mov    edx,DWORD PTR [rbp-0x1bc]
  665562:	89 90 a0 71 08 00                               	mov    DWORD PTR [rax+0x871a0],edx
  665568:	e9 c2 2b 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66556d:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665574:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  665577:	c1 e8 18                                        	shr    eax,0x18
  66557a:	89 85 54 fe ff ff                               	mov    DWORD PTR [rbp-0x1ac],eax
  665580:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665587:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  66558a:	c1 e8 10                                        	shr    eax,0x10
  66558d:	25 ff 00 00 00                                  	and    eax,0xff
  665592:	89 85 58 fe ff ff                               	mov    DWORD PTR [rbp-0x1a8],eax
  665598:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  66559f:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  6655a2:	c1 e8 08                                        	shr    eax,0x8
  6655a5:	25 ff 00 00 00                                  	and    eax,0xff
  6655aa:	89 85 5c fe ff ff                               	mov    DWORD PTR [rbp-0x1a4],eax
  6655b0:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6655b7:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  6655ba:	25 ff 00 00 00                                  	and    eax,0xff
  6655bf:	89 85 60 fe ff ff                               	mov    DWORD PTR [rbp-0x1a0],eax
  6655c5:	83 bd 58 fe ff ff 00                            	cmp    DWORD PTR [rbp-0x1a8],0x0
  6655cc:	0f 88 8d 2a 00 00                               	js     66805f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3767>
  6655d2:	83 bd 58 fe ff ff 18                            	cmp    DWORD PTR [rbp-0x1a8],0x18
  6655d9:	0f 8f 86 2a 00 00                               	jg     668065 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x376d>
  6655df:	8b 85 58 fe ff ff                               	mov    eax,DWORD PTR [rbp-0x1a8]
  6655e5:	48 63 d0                                        	movsxd rdx,eax
  6655e8:	48 89 d0                                        	mov    rax,rdx
  6655eb:	48 01 c0                                        	add    rax,rax
  6655ee:	48 01 d0                                        	add    rax,rdx
  6655f1:	48 c1 e0 03                                     	shl    rax,0x3
  6655f5:	48 05 f0 03 00 00                               	add    rax,0x3f0
  6655fb:	48 03 85 d0 fd ff ff                            	add    rax,QWORD PTR [rbp-0x230]
  665602:	48 8d 48 08                                     	lea    rcx,[rax+0x8]
  665606:	8b 95 5c fe ff ff                               	mov    edx,DWORD PTR [rbp-0x1a4]
  66560c:	8b 85 60 fe ff ff                               	mov    eax,DWORD PTR [rbp-0x1a0]
  665612:	89 c6                                           	mov    esi,eax
  665614:	48 89 cf                                        	mov    rdi,rcx
  665617:	e8 fe e9 0d 00                                  	call   74401a <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x14446>
  66561c:	89 85 64 fe ff ff                               	mov    DWORD PTR [rbp-0x19c],eax
  665622:	83 bd 64 fe ff ff 00                            	cmp    DWORD PTR [rbp-0x19c],0x0
  665629:	0f 8e 3c 2a 00 00                               	jle    66806b <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3773>
  66562f:	8b 85 64 fe ff ff                               	mov    eax,DWORD PTR [rbp-0x19c]
  665635:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  66563c:	48 63 d0                                        	movsxd rdx,eax
  66563f:	48 89 d0                                        	mov    rax,rdx
  665642:	48 c1 e0 02                                     	shl    rax,0x2
  665646:	48 01 d0                                        	add    rax,rdx
  665649:	48 c1 e0 02                                     	shl    rax,0x2
  66564d:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  665651:	48 05 40 06 00 00                               	add    rax,0x640
  665657:	8b 50 10                                        	mov    edx,DWORD PTR [rax+0x10]
  66565a:	48 8b 05 67 8e 82 01                            	mov    rax,QWORD PTR [rip+0x1828e67]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  665661:	48 8b 80 f8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9f8]
  665668:	89 d6                                           	mov    esi,edx
  66566a:	48 89 c7                                        	mov    rdi,rax
  66566d:	e8 0e e8 e8 ff                                  	call   4f3e80 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xada>
  665672:	48 89 85 68 fe ff ff                            	mov    QWORD PTR [rbp-0x198],rax
  665679:	48 83 bd 68 fe ff ff 00                         	cmp    QWORD PTR [rbp-0x198],0x0
  665681:	0f 84 ea 29 00 00                               	je     668071 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3779>
  665687:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  66568e:	0f b6 40 01                                     	movzx  eax,BYTE PTR [rax+0x1]
  665692:	3c 0c                                           	cmp    al,0xc
  665694:	75 27                                           	jne    6656bd <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xdc5>
  665696:	48 8b 85 68 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x198]
  66569d:	48 89 c7                                        	mov    rdi,rax
  6656a0:	e8 25 48 e5 ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  6656a5:	89 c2                                           	mov    edx,eax
  6656a7:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  6656ae:	89 d6                                           	mov    esi,edx
  6656b0:	48 89 c7                                        	mov    rdi,rax
  6656b3:	e8 d6 92 e7 ff                                  	call   4de98e <_ZN12KNpcTemplateD1Ev@@Base+0x61e4>
  6656b8:	e9 72 2a 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6656bd:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6656c4:	0f b6 40 01                                     	movzx  eax,BYTE PTR [rax+0x1]
  6656c8:	3c 10                                           	cmp    al,0x10
  6656ca:	75 2a                                           	jne    6656f6 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xdfe>
  6656cc:	48 8b 85 68 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x198]
  6656d3:	48 89 c7                                        	mov    rdi,rax
  6656d6:	e8 ef 47 e5 ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  6656db:	89 c2                                           	mov    edx,eax
  6656dd:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  6656e4:	be 01 00 00 00                                  	mov    esi,0x1
  6656e9:	48 89 c7                                        	mov    rdi,rax
  6656ec:	e8 cb 98 e7 ff                                  	call   4defbc <_ZN12KNpcTemplateD1Ev@@Base+0x6812>
  6656f1:	e9 39 2a 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6656f6:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6656fd:	0f b6 40 01                                     	movzx  eax,BYTE PTR [rax+0x1]
  665701:	3c 11                                           	cmp    al,0x11
  665703:	75 30                                           	jne    665735 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xe3d>
  665705:	83 bd 54 fe ff ff 00                            	cmp    DWORD PTR [rbp-0x1ac],0x0
  66570c:	75 27                                           	jne    665735 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xe3d>
  66570e:	48 8b 85 68 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x198]
  665715:	48 89 c7                                        	mov    rdi,rax
  665718:	e8 ad 47 e5 ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  66571d:	89 c2                                           	mov    edx,eax
  66571f:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665726:	be 02 00 00 00                                  	mov    esi,0x2
  66572b:	48 89 c7                                        	mov    rdi,rax
  66572e:	e8 89 98 e7 ff                                  	call   4defbc <_ZN12KNpcTemplateD1Ev@@Base+0x6812>
  665733:	eb 7c                                           	jmp    6657b1 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xeb9>
  665735:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  66573c:	0f b6 40 01                                     	movzx  eax,BYTE PTR [rax+0x1]
  665740:	3c 11                                           	cmp    al,0x11
  665742:	75 30                                           	jne    665774 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xe7c>
  665744:	83 bd 54 fe ff ff 01                            	cmp    DWORD PTR [rbp-0x1ac],0x1
  66574b:	75 27                                           	jne    665774 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xe7c>
  66574d:	48 8b 85 68 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x198]
  665754:	48 89 c7                                        	mov    rdi,rax
  665757:	e8 6e 47 e5 ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  66575c:	89 c2                                           	mov    edx,eax
  66575e:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665765:	be 04 00 00 00                                  	mov    esi,0x4
  66576a:	48 89 c7                                        	mov    rdi,rax
  66576d:	e8 4a 98 e7 ff                                  	call   4defbc <_ZN12KNpcTemplateD1Ev@@Base+0x6812>
  665772:	eb 3d                                           	jmp    6657b1 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xeb9>
  665774:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  66577b:	0f b6 40 01                                     	movzx  eax,BYTE PTR [rax+0x1]
  66577f:	3c 12                                           	cmp    al,0x12
  665781:	0f 85 f0 28 00 00                               	jne    668077 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x377f>
  665787:	48 8b 85 68 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x198]
  66578e:	48 89 c7                                        	mov    rdi,rax
  665791:	e8 34 47 e5 ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  665796:	89 c2                                           	mov    edx,eax
  665798:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  66579f:	be 03 00 00 00                                  	mov    esi,0x3
  6657a4:	48 89 c7                                        	mov    rdi,rax
  6657a7:	e8 10 98 e7 ff                                  	call   4defbc <_ZN12KNpcTemplateD1Ev@@Base+0x6812>
  6657ac:	e9 7e 29 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6657b1:	e9 79 29 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6657b6:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6657bd:	0f b7 40 04                                     	movzx  eax,WORD PTR [rax+0x4]
  6657c1:	0f b7 d0                                        	movzx  edx,ax
  6657c4:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6657cb:	0f b7 40 02                                     	movzx  eax,WORD PTR [rax+0x2]
  6657cf:	0f b6 c0                                        	movzx  eax,al
  6657d2:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  6657d9:	48 8d 99 c0 00 00 00                            	lea    rbx,[rcx+0xc0]
  6657e0:	b9 00 00 00 00                                  	mov    ecx,0x0
  6657e5:	89 c6                                           	mov    esi,eax
  6657e7:	48 89 df                                        	mov    rdi,rbx
  6657ea:	e8 b3 b1 fc ff                                  	call   6309a2 <_ZN11KResListSvrD1Ev@@Base+0x67f2>
  6657ef:	e9 3b 29 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6657f4:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6657fb:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  6657fe:	89 c2                                           	mov    edx,eax
  665800:	81 e2 ff ff ff 00                               	and    edx,0xffffff
  665806:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  66580d:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  665810:	c1 e8 18                                        	shr    eax,0x18
  665813:	89 c1                                           	mov    ecx,eax
  665815:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  66581c:	89 ce                                           	mov    esi,ecx
  66581e:	48 89 c7                                        	mov    rdi,rax
  665821:	e8 f8 fe e7 ff                                  	call   4e571e <_ZN12KNpcTemplateD1Ev@@Base+0xcf74>
  665826:	e9 04 29 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66582b:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665832:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  665835:	89 c2                                           	mov    edx,eax
  665837:	81 e2 ff ff ff 00                               	and    edx,0xffffff
  66583d:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665844:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  665847:	c1 e8 18                                        	shr    eax,0x18
  66584a:	89 c1                                           	mov    ecx,eax
  66584c:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665853:	89 ce                                           	mov    esi,ecx
  665855:	48 89 c7                                        	mov    rdi,rax
  665858:	e8 19 01 e8 ff                                  	call   4e5976 <_ZN12KNpcTemplateD1Ev@@Base+0xd1cc>
  66585d:	e9 cd 28 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  665862:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665869:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  66586c:	89 85 70 fe ff ff                               	mov    DWORD PTR [rbp-0x190],eax
  665872:	48 8d 05 0f 4a 02 02                            	lea    rax,[rip+0x2024a0f]        # 268a288 <g_ProtocolProcess@@Base+0x20f48>
  665879:	0f b6 00                                        	movzx  eax,BYTE PTR [rax]
  66587c:	84 c0                                           	test   al,al
  66587e:	75 5e                                           	jne    6658de <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xfe6>
  665880:	48 8d 3d 01 4a 02 02                            	lea    rdi,[rip+0x2024a01]        # 268a288 <g_ProtocolProcess@@Base+0x20f48>
  665887:	e8 6c 5a de ff                                  	call   44b2f8 <__cxa_guard_acquire@plt>
  66588c:	85 c0                                           	test   eax,eax
  66588e:	0f 95 c0                                        	setne  al
  665891:	84 c0                                           	test   al,al
  665893:	74 49                                           	je     6658de <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xfe6>
  665895:	bb 00 00 00 00                                  	mov    ebx,0x0
  66589a:	48 8d 3d f7 54 d4 00                            	lea    rdi,[rip+0xd454f7]        # 13aad98 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47898>
  6658a1:	e8 65 0f 8f 00                                  	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  6658a6:	89 05 e4 49 02 02                               	mov    DWORD PTR [rip+0x20249e4],eax        # 268a290 <g_ProtocolProcess@@Base+0x20f50>
  6658ac:	48 8d 3d d5 49 02 02                            	lea    rdi,[rip+0x20249d5]        # 268a288 <g_ProtocolProcess@@Base+0x20f48>
  6658b3:	e8 90 5d de ff                                  	call   44b648 <__cxa_guard_release@plt>
  6658b8:	eb 24                                           	jmp    6658de <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xfe6>
  6658ba:	41 89 d4                                        	mov    r12d,edx
  6658bd:	49 89 c5                                        	mov    r13,rax
  6658c0:	84 db                                           	test   bl,bl
  6658c2:	75 0c                                           	jne    6658d0 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0xfd8>
  6658c4:	48 8d 3d bd 49 02 02                            	lea    rdi,[rip+0x20249bd]        # 268a288 <g_ProtocolProcess@@Base+0x20f48>
  6658cb:	e8 48 5b de ff                                  	call   44b418 <__cxa_guard_abort@plt>
  6658d0:	4c 89 e8                                        	mov    rax,r13
  6658d3:	49 63 d4                                        	movsxd rdx,r12d
  6658d6:	48 89 c7                                        	mov    rdi,rax
  6658d9:	e8 4a 5f de ff                                  	call   44b828 <_Unwind_Resume@plt>
  6658de:	8b 05 ac 49 02 02                               	mov    eax,DWORD PTR [rip+0x20249ac]        # 268a290 <g_ProtocolProcess@@Base+0x20f50>
  6658e4:	89 c2                                           	mov    edx,eax
  6658e6:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  6658ed:	8b 8d 70 fe ff ff                               	mov    ecx,DWORD PTR [rbp-0x190]
  6658f3:	89 0c 24                                        	mov    DWORD PTR [rsp],ecx
  6658f6:	4c 8d 0d e6 4f d4 00                            	lea    r9,[rip+0xd44fe6]        # 13aa8e3 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x473e3>
  6658fd:	41 b8 00 00 00 00                               	mov    r8d,0x0
  665903:	48 8d 0d b6 54 d4 00                            	lea    rcx,[rip+0xd454b6]        # 13aadc0 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x478c0>
  66590a:	48 89 c6                                        	mov    rsi,rax
  66590d:	48 8b 05 d4 70 82 01                            	mov    rax,QWORD PTR [rip+0x18270d4]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  665914:	48 89 c7                                        	mov    rdi,rax
  665917:	b8 00 00 00 00                                  	mov    eax,0x0
  66591c:	e8 19 c9 e4 ff                                  	call   4b223a <Decrypt@@Base+0x4a6b>
  665921:	e9 09 28 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  665926:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  66592d:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  665930:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  665937:	48 81 c2 a8 03 00 00                            	add    rdx,0x3a8
  66593e:	89 c6                                           	mov    esi,eax
  665940:	48 89 d7                                        	mov    rdi,rdx
  665943:	e8 ce 04 10 00                                  	call   765e16 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x36242>
  665948:	89 85 74 fe ff ff                               	mov    DWORD PTR [rbp-0x18c],eax
  66594e:	83 bd 74 fe ff ff 00                            	cmp    DWORD PTR [rbp-0x18c],0x0
  665955:	0f 8e 22 27 00 00                               	jle    66807d <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3785>
  66595b:	8b 95 74 fe ff ff                               	mov    edx,DWORD PTR [rbp-0x18c]
  665961:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665968:	89 d6                                           	mov    esi,edx
  66596a:	48 89 c7                                        	mov    rdi,rax
  66596d:	e8 64 0b e8 ff                                  	call   4e64d6 <_ZN12KNpcTemplateD1Ev@@Base+0xdd2c>
  665972:	e9 b8 27 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  665977:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  66597e:	8b 50 02                                        	mov    edx,DWORD PTR [rax+0x2]
  665981:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665988:	89 d6                                           	mov    esi,edx
  66598a:	48 89 c7                                        	mov    rdi,rax
  66598d:	e8 34 0f e8 ff                                  	call   4e68c6 <_ZN12KNpcTemplateD1Ev@@Base+0xe11c>
  665992:	e9 98 27 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  665997:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  66599e:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  6659a1:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  6659a8:	48 81 c2 28 73 08 00                            	add    rdx,0x87328
  6659af:	89 c6                                           	mov    esi,eax
  6659b1:	48 89 d7                                        	mov    rdi,rdx
  6659b4:	e8 63 18 29 00                                  	call   8f721c <_ZN18KAntiBotSignConfigD1Ev@@Base+0x7976>
  6659b9:	e9 71 27 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6659be:	48 8b 05 03 8b 82 01                            	mov    rax,QWORD PTR [rip+0x1828b03]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6659c5:	0f b6 80 cd 09 13 00                            	movzx  eax,BYTE PTR [rax+0x1309cd]
  6659cc:	83 f0 01                                        	xor    eax,0x1
  6659cf:	84 c0                                           	test   al,al
  6659d1:	0f 85 ac 26 00 00                               	jne    668083 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x378b>
  6659d7:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  6659de:	48 89 c7                                        	mov    rdi,rax
  6659e1:	e8 6c da e7 ff                                  	call   4e3452 <_ZN12KNpcTemplateD1Ev@@Base+0xaca8>
  6659e6:	48 89 85 78 fe ff ff                            	mov    QWORD PTR [rbp-0x188],rax
  6659ed:	48 83 bd 78 fe ff ff 00                         	cmp    QWORD PTR [rbp-0x188],0x0
  6659f5:	0f 84 8e 26 00 00                               	je     668089 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3791>
  6659fb:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665a02:	8b 58 02                                        	mov    ebx,DWORD PTR [rax+0x2]
  665a05:	48 8b 85 78 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x188]
  665a0c:	48 89 c7                                        	mov    rdi,rax
  665a0f:	e8 b6 44 e5 ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  665a14:	39 c3                                           	cmp    ebx,eax
  665a16:	0f 94 c0                                        	sete   al
  665a19:	84 c0                                           	test   al,al
  665a1b:	0f 85 6e 26 00 00                               	jne    66808f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3797>
  665a21:	48 8b 85 78 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x188]
  665a28:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  665a2b:	85 c0                                           	test   eax,eax
  665a2d:	0f 88 62 26 00 00                               	js     668095 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x379d>
  665a33:	48 8b 85 78 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x188]
  665a3a:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  665a3d:	89 85 84 fe ff ff                               	mov    DWORD PTR [rbp-0x17c],eax
  665a43:	48 8b 85 78 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x188]
  665a4a:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  665a4d:	89 85 88 fe ff ff                               	mov    DWORD PTR [rbp-0x178],eax
  665a53:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665a5a:	8b 48 02                                        	mov    ecx,DWORD PTR [rax+0x2]
  665a5d:	8b 95 88 fe ff ff                               	mov    edx,DWORD PTR [rbp-0x178]
  665a63:	8b 85 84 fe ff ff                               	mov    eax,DWORD PTR [rbp-0x17c]
  665a69:	89 c6                                           	mov    esi,eax
  665a6b:	48 8b 05 76 6f 82 01                            	mov    rax,QWORD PTR [rip+0x1826f76]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  665a72:	48 8d b8 20 34 00 00                            	lea    rdi,[rax+0x3420]
  665a79:	e8 32 bd fd ff                                  	call   6417b0 <_ZN11KResListSvrD1Ev@@Base+0x17600>
  665a7e:	89 85 8c fe ff ff                               	mov    DWORD PTR [rbp-0x174],eax
  665a84:	83 bd 8c fe ff ff 00                            	cmp    DWORD PTR [rbp-0x174],0x0
  665a8b:	0f 8e 0a 26 00 00                               	jle    66809b <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37a3>
  665a91:	48 8b 05 30 8a 82 01                            	mov    rax,QWORD PTR [rip+0x1828a30]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  665a98:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  665a9f:	8b 95 8c fe ff ff                               	mov    edx,DWORD PTR [rbp-0x174]
  665aa5:	89 d6                                           	mov    esi,edx
  665aa7:	48 89 c7                                        	mov    rdi,rax
  665aaa:	e8 8d f4 e6 ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  665aaf:	48 89 85 90 fe ff ff                            	mov    QWORD PTR [rbp-0x170],rax
  665ab6:	48 83 bd 90 fe ff ff 00                         	cmp    QWORD PTR [rbp-0x170],0x0
  665abe:	0f 84 dd 25 00 00                               	je     6680a1 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37a9>
  665ac4:	48 8b 85 90 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x170]
  665acb:	48 8d 90 28 73 08 00                            	lea    rdx,[rax+0x87328]
  665ad2:	48 8b 85 78 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x188]
  665ad9:	48 89 c6                                        	mov    rsi,rax
  665adc:	48 89 d7                                        	mov    rdi,rdx
  665adf:	e8 c2 f9 28 00                                  	call   8f54a6 <_ZN18KAntiBotSignConfigD1Ev@@Base+0x5c00>
  665ae4:	e9 46 26 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  665ae9:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665af0:	48 8d 90 48 51 00 00                            	lea    rdx,[rax+0x5148]
  665af7:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665afe:	48 89 c6                                        	mov    rsi,rax
  665b01:	48 89 d7                                        	mov    rdi,rdx
  665b04:	e8 c3 c5 ed ff                                  	call   5420cc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x107fe>
  665b09:	e9 21 26 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  665b0e:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665b15:	48 8d 90 48 51 00 00                            	lea    rdx,[rax+0x5148]
  665b1c:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665b23:	48 89 c6                                        	mov    rsi,rax
  665b26:	48 89 d7                                        	mov    rdi,rdx
  665b29:	e8 ce c6 ed ff                                  	call   5421fc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1092e>
  665b2e:	e9 fc 25 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  665b33:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665b3a:	48 8d 90 48 51 00 00                            	lea    rdx,[rax+0x5148]
  665b41:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665b48:	48 89 c6                                        	mov    rsi,rax
  665b4b:	48 89 d7                                        	mov    rdi,rdx
  665b4e:	e8 d9 c7 ed ff                                  	call   54232c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x10a5e>
  665b53:	e9 d7 25 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  665b58:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665b5f:	48 89 c7                                        	mov    rdi,rax
  665b62:	e8 eb d8 e7 ff                                  	call   4e3452 <_ZN12KNpcTemplateD1Ev@@Base+0xaca8>
  665b67:	48 89 85 98 fe ff ff                            	mov    QWORD PTR [rbp-0x168],rax
  665b6e:	48 83 bd 98 fe ff ff 00                         	cmp    QWORD PTR [rbp-0x168],0x0
  665b76:	0f 84 2b 25 00 00                               	je     6680a7 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37af>
  665b7c:	48 8b 85 98 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x168]
  665b83:	8b 40 70                                        	mov    eax,DWORD PTR [rax+0x70]
  665b86:	89 c6                                           	mov    esi,eax
  665b88:	48 8b 05 d9 83 82 01                            	mov    rax,QWORD PTR [rip+0x18283d9]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  665b8f:	48 89 c7                                        	mov    rdi,rax
  665b92:	e8 47 2f 08 00                                  	call   6e8ade <_ZN12KSubWorldSetD1Ev@@Base+0x1dc8>
  665b97:	0f b6 40 01                                     	movzx  eax,BYTE PTR [rax+0x1]
  665b9b:	84 c0                                           	test   al,al
  665b9d:	0f 9e c0                                        	setle  al
  665ba0:	84 c0                                           	test   al,al
  665ba2:	74 63                                           	je     665c07 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x130f>
  665ba4:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665bab:	44 8b a0 28 10 09 00                            	mov    r12d,DWORD PTR [rax+0x91028]
  665bb2:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665bb9:	44 8b b0 0c 10 09 00                            	mov    r14d,DWORD PTR [rax+0x9100c]
  665bc0:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665bc7:	44 8b a8 08 10 09 00                            	mov    r13d,DWORD PTR [rax+0x91008]
  665bce:	48 8b 9d d0 fd ff ff                            	mov    rbx,QWORD PTR [rbp-0x230]
  665bd5:	e8 80 7a 70 00                                  	call   d6d65a <_ZN12KEventCenterD1Ev@@Base+0xf2>
  665bda:	44 89 24 24                                     	mov    DWORD PTR [rsp],r12d
  665bde:	45 89 f1                                        	mov    r9d,r14d
  665be1:	45 89 e8                                        	mov    r8d,r13d
  665be4:	48 8d 0d ed 51 d4 00                            	lea    rcx,[rip+0xd451ed]        # 13aadd8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x478d8>
  665beb:	48 8d 15 06 52 d4 00                            	lea    rdx,[rip+0xd45206]        # 13aadf8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x478f8>
  665bf2:	48 89 de                                        	mov    rsi,rbx
  665bf5:	48 89 c7                                        	mov    rdi,rax
  665bf8:	b8 00 00 00 00                                  	mov    eax,0x0
  665bfd:	e8 72 7b 70 00                                  	call   d6d774 <_ZN12KEventCenterD1Ev@@Base+0x20c>
  665c02:	e9 28 25 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  665c07:	48 8b 05 b2 75 82 01                            	mov    rax,QWORD PTR [rip+0x18275b2]        # 1e8d1c0 <g_strTable@@Base-0x2a77220>
  665c0e:	48 8d 80 00 c0 05 00                            	lea    rax,[rax+0x5c000]
  665c15:	48 89 c7                                        	mov    rdi,rax
  665c18:	e8 bb 57 de ff                                  	call   44b3d8 <strlen@plt>
  665c1d:	41 89 c5                                        	mov    r13d,eax
  665c20:	48 8b 05 99 75 82 01                            	mov    rax,QWORD PTR [rip+0x1827599]        # 1e8d1c0 <g_strTable@@Base-0x2a77220>
  665c27:	4c 8d a0 00 c0 05 00                            	lea    r12,[rax+0x5c000]
  665c2e:	48 8b 05 8b 75 82 01                            	mov    rax,QWORD PTR [rip+0x182758b]        # 1e8d1c0 <g_strTable@@Base-0x2a77220>
  665c35:	48 8d 98 00 b5 02 00                            	lea    rbx,[rax+0x2b500]
  665c3c:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665c43:	48 89 c7                                        	mov    rdi,rax
  665c46:	e8 a9 72 e7 ff                                  	call   4dcef4 <_ZN12KNpcTemplateD1Ev@@Base+0x474a>
  665c4b:	44 89 e9                                        	mov    ecx,r13d
  665c4e:	4c 89 e2                                        	mov    rdx,r12
  665c51:	48 89 de                                        	mov    rsi,rbx
  665c54:	89 c7                                           	mov    edi,eax
  665c56:	e8 11 e1 09 00                                  	call   703d6c <_ZN8KBuySellD1Ev@@Base+0x7a22>
  665c5b:	e9 cf 24 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  665c60:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665c67:	be 10 00 00 00                                  	mov    esi,0x10
  665c6c:	48 89 c7                                        	mov    rdi,rax
  665c6f:	e8 44 ed e6 ff                                  	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  665c74:	85 c0                                           	test   eax,eax
  665c76:	0f 94 c0                                        	sete   al
  665c79:	84 c0                                           	test   al,al
  665c7b:	0f 84 2c 24 00 00                               	je     6680ad <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37b5>
  665c81:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665c88:	48 89 c7                                        	mov    rdi,rax
  665c8b:	e8 3e 75 e7 ff                                  	call   4dd1ce <_ZN12KNpcTemplateD1Ev@@Base+0x4a24>
  665c90:	e9 9a 24 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  665c95:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665c9c:	be 00 00 08 00                                  	mov    esi,0x80000
  665ca1:	48 89 c7                                        	mov    rdi,rax
  665ca4:	e8 0f ed e6 ff                                  	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  665ca9:	85 c0                                           	test   eax,eax
  665cab:	0f 94 c0                                        	sete   al
  665cae:	84 c0                                           	test   al,al
  665cb0:	0f 84 fa 23 00 00                               	je     6680b0 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37b8>
  665cb6:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665cbd:	ba 00 00 00 00                                  	mov    edx,0x0
  665cc2:	be 00 00 04 00                                  	mov    esi,0x40000
  665cc7:	48 89 c7                                        	mov    rdi,rax
  665cca:	e8 d9 71 e7 ff                                  	call   4dcea8 <_ZN12KNpcTemplateD1Ev@@Base+0x46fe>
  665ccf:	e9 5b 24 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  665cd4:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665cdb:	be 00 80 00 00                                  	mov    esi,0x8000
  665ce0:	48 89 c7                                        	mov    rdi,rax
  665ce3:	e8 d0 ec e6 ff                                  	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  665ce8:	85 c0                                           	test   eax,eax
  665cea:	0f 94 c0                                        	sete   al
  665ced:	84 c0                                           	test   al,al
  665cef:	0f 84 be 23 00 00                               	je     6680b3 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37bb>
  665cf5:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665cfc:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  665cff:	83 e0 01                                        	and    eax,0x1
  665d02:	84 c0                                           	test   al,al
  665d04:	74 13                                           	je     665d19 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x1421>
  665d06:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665d0d:	c7 80 08 10 09 00 01 00 00 00                   	mov    DWORD PTR [rax+0x91008],0x1
  665d17:	eb 11                                           	jmp    665d2a <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x1432>
  665d19:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665d20:	c7 80 08 10 09 00 00 00 00 00                   	mov    DWORD PTR [rax+0x91008],0x0
  665d2a:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665d31:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  665d34:	83 e0 02                                        	and    eax,0x2
  665d37:	85 c0                                           	test   eax,eax
  665d39:	74 13                                           	je     665d4e <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x1456>
  665d3b:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665d42:	c7 80 0c 10 09 00 01 00 00 00                   	mov    DWORD PTR [rax+0x9100c],0x1
  665d4c:	eb 11                                           	jmp    665d5f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x1467>
  665d4e:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665d55:	c7 80 0c 10 09 00 00 00 00 00                   	mov    DWORD PTR [rax+0x9100c],0x0
  665d5f:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665d66:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  665d69:	83 e0 40                                        	and    eax,0x40
  665d6c:	85 c0                                           	test   eax,eax
  665d6e:	74 13                                           	je     665d83 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x148b>
  665d70:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665d77:	c7 80 10 10 09 00 01 00 00 00                   	mov    DWORD PTR [rax+0x91010],0x1
  665d81:	eb 11                                           	jmp    665d94 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x149c>
  665d83:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665d8a:	c7 80 10 10 09 00 00 00 00 00                   	mov    DWORD PTR [rax+0x91010],0x0
  665d94:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665d9b:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  665d9e:	83 e0 08                                        	and    eax,0x8
  665da1:	85 c0                                           	test   eax,eax
  665da3:	74 13                                           	je     665db8 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x14c0>
  665da5:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665dac:	c7 80 18 10 09 00 01 00 00 00                   	mov    DWORD PTR [rax+0x91018],0x1
  665db6:	eb 11                                           	jmp    665dc9 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x14d1>
  665db8:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665dbf:	c7 80 18 10 09 00 00 00 00 00                   	mov    DWORD PTR [rax+0x91018],0x0
  665dc9:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665dd0:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  665dd3:	83 e0 10                                        	and    eax,0x10
  665dd6:	85 c0                                           	test   eax,eax
  665dd8:	74 13                                           	je     665ded <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x14f5>
  665dda:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665de1:	c7 80 1c 10 09 00 01 00 00 00                   	mov    DWORD PTR [rax+0x9101c],0x1
  665deb:	eb 11                                           	jmp    665dfe <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x1506>
  665ded:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665df4:	c7 80 1c 10 09 00 00 00 00 00                   	mov    DWORD PTR [rax+0x9101c],0x0
  665dfe:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665e05:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  665e08:	83 e0 20                                        	and    eax,0x20
  665e0b:	85 c0                                           	test   eax,eax
  665e0d:	74 13                                           	je     665e22 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x152a>
  665e0f:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665e16:	c7 80 20 10 09 00 01 00 00 00                   	mov    DWORD PTR [rax+0x91020],0x1
  665e20:	eb 11                                           	jmp    665e33 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x153b>
  665e22:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665e29:	c7 80 20 10 09 00 00 00 00 00                   	mov    DWORD PTR [rax+0x91020],0x0
  665e33:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665e3a:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  665e3d:	25 80 00 00 00                                  	and    eax,0x80
  665e42:	85 c0                                           	test   eax,eax
  665e44:	74 13                                           	je     665e59 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x1561>
  665e46:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665e4d:	c7 80 14 10 09 00 01 00 00 00                   	mov    DWORD PTR [rax+0x91014],0x1
  665e57:	eb 11                                           	jmp    665e6a <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x1572>
  665e59:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665e60:	c7 80 14 10 09 00 00 00 00 00                   	mov    DWORD PTR [rax+0x91014],0x0
  665e6a:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665e71:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  665e74:	25 00 01 00 00                                  	and    eax,0x100
  665e79:	85 c0                                           	test   eax,eax
  665e7b:	74 13                                           	je     665e90 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x1598>
  665e7d:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665e84:	c7 80 24 10 09 00 01 00 00 00                   	mov    DWORD PTR [rax+0x91024],0x1
  665e8e:	eb 11                                           	jmp    665ea1 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x15a9>
  665e90:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665e97:	c7 80 24 10 09 00 00 00 00 00                   	mov    DWORD PTR [rax+0x91024],0x0
  665ea1:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665ea8:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  665eab:	25 00 02 00 00                                  	and    eax,0x200
  665eb0:	85 c0                                           	test   eax,eax
  665eb2:	74 13                                           	je     665ec7 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x15cf>
  665eb4:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665ebb:	c7 80 28 10 09 00 01 00 00 00                   	mov    DWORD PTR [rax+0x91028],0x1
  665ec5:	eb 11                                           	jmp    665ed8 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x15e0>
  665ec7:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665ece:	c7 80 28 10 09 00 00 00 00 00                   	mov    DWORD PTR [rax+0x91028],0x0
  665ed8:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665edf:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  665ee2:	25 00 10 00 00                                  	and    eax,0x1000
  665ee7:	85 c0                                           	test   eax,eax
  665ee9:	74 16                                           	je     665f01 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x1609>
  665eeb:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665ef2:	c7 80 2c 10 09 00 01 00 00 00                   	mov    DWORD PTR [rax+0x9102c],0x1
  665efc:	e9 2e 22 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  665f01:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665f08:	c7 80 2c 10 09 00 00 00 00 00                   	mov    DWORD PTR [rax+0x9102c],0x0
  665f12:	e9 18 22 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  665f17:	48 8b 05 aa 85 82 01                            	mov    rax,QWORD PTR [rip+0x18285aa]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  665f1e:	8b 80 e4 2c 17 00                               	mov    eax,DWORD PTR [rax+0x172ce4]
  665f24:	8d 50 01                                        	lea    edx,[rax+0x1]
  665f27:	48 8b 05 9a 85 82 01                            	mov    rax,QWORD PTR [rip+0x182859a]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  665f2e:	89 90 e4 2c 17 00                               	mov    DWORD PTR [rax+0x172ce4],edx
  665f34:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665f3b:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  665f3e:	85 c0                                           	test   eax,eax
  665f40:	0f 84 70 21 00 00                               	je     6680b6 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37be>
  665f46:	48 8b 05 7b 85 82 01                            	mov    rax,QWORD PTR [rip+0x182857b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  665f4d:	8b 80 e8 2c 17 00                               	mov    eax,DWORD PTR [rax+0x172ce8]
  665f53:	8d 50 01                                        	lea    edx,[rax+0x1]
  665f56:	48 8b 05 6b 85 82 01                            	mov    rax,QWORD PTR [rip+0x182856b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  665f5d:	89 90 e8 2c 17 00                               	mov    DWORD PTR [rax+0x172ce8],edx
  665f63:	e9 c7 21 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  665f68:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665f6f:	8b 90 78 01 00 00                               	mov    edx,DWORD PTR [rax+0x178]
  665f75:	48 8b 05 4c 85 82 01                            	mov    rax,QWORD PTR [rip+0x182854c]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  665f7c:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  665f83:	89 d6                                           	mov    esi,edx
  665f85:	48 89 c7                                        	mov    rdi,rax
  665f88:	e8 a1 54 e5 ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  665f8d:	48 89 85 a0 fe ff ff                            	mov    QWORD PTR [rbp-0x160],rax
  665f94:	48 83 bd a0 fe ff ff 00                         	cmp    QWORD PTR [rbp-0x160],0x0
  665f9c:	0f 84 17 21 00 00                               	je     6680b9 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37c1>
  665fa2:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665fa9:	48 89 c7                                        	mov    rdi,rax
  665fac:	e8 2b 3f e5 ff                                  	call   4b9edc <Decrypt@@Base+0xc70d>
  665fb1:	89 c2                                           	mov    edx,eax
  665fb3:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  665fba:	48 8d 35 3b 4e d4 00                            	lea    rsi,[rip+0xd44e3b]        # 13aadfc <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x478fc>
  665fc1:	48 89 c7                                        	mov    rdi,rax
  665fc4:	b8 00 00 00 00                                  	mov    eax,0x0
  665fc9:	e8 ea 5f de ff                                  	call   44bfb8 <sprintf@plt>
  665fce:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  665fd5:	8b 50 02                                        	mov    edx,DWORD PTR [rax+0x2]
  665fd8:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  665fdf:	48 8d 98 a8 75 08 00                            	lea    rbx,[rax+0x875a8]
  665fe6:	48 8d 8d b0 fc ff ff                            	lea    rcx,[rbp-0x350]
  665fed:	8b 85 a4 f7 ff ff                               	mov    eax,DWORD PTR [rbp-0x85c]
  665ff3:	41 b9 00 00 00 00                               	mov    r9d,0x0
  665ff9:	49 89 c8                                        	mov    r8,rcx
  665ffc:	89 d1                                           	mov    ecx,edx
  665ffe:	89 c2                                           	mov    edx,eax
  666000:	be 00 00 00 00                                  	mov    esi,0x0
  666005:	48 89 df                                        	mov    rdi,rbx
  666008:	e8 17 a0 40 00                                  	call   a70024 <_ZN16KPlayerTitleData9CreateInsEv@@Base+0x1896e>
  66600d:	e9 1d 21 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  666012:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  666019:	0f b6 40 03                                     	movzx  eax,BYTE PTR [rax+0x3]
  66601d:	0f b6 c8                                        	movzx  ecx,al
  666020:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  666027:	0f b6 40 02                                     	movzx  eax,BYTE PTR [rax+0x2]
  66602b:	0f b6 d0                                        	movzx  edx,al
  66602e:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666035:	48 89 c6                                        	mov    rsi,rax
  666038:	48 8b 05 89 84 82 01                            	mov    rax,QWORD PTR [rip+0x1828489]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  66603f:	48 8d b8 e8 09 13 00                            	lea    rdi,[rax+0x1309e8]
  666046:	e8 db 46 31 00                                  	call   97a726 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x4c43b>
  66604b:	e9 df 20 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  666050:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666057:	48 89 c6                                        	mov    rsi,rax
  66605a:	48 8b 05 67 84 82 01                            	mov    rax,QWORD PTR [rip+0x1828467]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  666061:	48 8d b8 e8 09 13 00                            	lea    rdi,[rax+0x1309e8]
  666068:	e8 ef 44 31 00                                  	call   97a55c <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x4c271>
  66606d:	e9 bd 20 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  666072:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  666079:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  66607c:	89 85 ac fe ff ff                               	mov    DWORD PTR [rbp-0x154],eax
  666082:	8b 85 ac fe ff ff                               	mov    eax,DWORD PTR [rbp-0x154]
  666088:	41 b8 00 00 00 00                               	mov    r8d,0x0
  66608e:	b9 01 00 00 00                                  	mov    ecx,0x1
  666093:	ba 01 00 00 00                                  	mov    edx,0x1
  666098:	89 c6                                           	mov    esi,eax
  66609a:	48 8b 05 7f 78 82 01                            	mov    rax,QWORD PTR [rip+0x182787f]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  6660a1:	48 89 c7                                        	mov    rdi,rax
  6660a4:	e8 97 a0 05 00                                  	call   6c0140 <_ZN13KSkillManagerD1Ev@@Base+0x1e44>
  6660a9:	48 89 85 b0 fe ff ff                            	mov    QWORD PTR [rbp-0x150],rax
  6660b0:	48 83 bd b0 fe ff ff 00                         	cmp    QWORD PTR [rbp-0x150],0x0
  6660b8:	0f 84 fe 1f 00 00                               	je     6680bc <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37c4>
  6660be:	48 8b 85 b0 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x150]
  6660c5:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  6660c8:	48 83 c0 30                                     	add    rax,0x30
  6660cc:	48 8b 18                                        	mov    rbx,QWORD PTR [rax]
  6660cf:	4c 8d a5 b0 f7 ff ff                            	lea    r12,[rbp-0x850]
  6660d6:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  6660dd:	48 89 c7                                        	mov    rdi,rax
  6660e0:	e8 0f 6e e7 ff                                  	call   4dcef4 <_ZN12KNpcTemplateD1Ev@@Base+0x474a>
  6660e5:	48 63 d0                                        	movsxd rdx,eax
  6660e8:	48 8b 85 b0 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x150]
  6660ef:	4c 89 e1                                        	mov    rcx,r12
  6660f2:	be 06 00 00 00                                  	mov    esi,0x6
  6660f7:	48 89 c7                                        	mov    rdi,rax
  6660fa:	ff d3                                           	call   rbx
  6660fc:	89 85 b8 fe ff ff                               	mov    DWORD PTR [rbp-0x148],eax
  666102:	8b 8d b8 fe ff ff                               	mov    ecx,DWORD PTR [rbp-0x148]
  666108:	48 8d 95 b0 f7 ff ff                            	lea    rdx,[rbp-0x850]
  66610f:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666116:	48 89 c6                                        	mov    rsi,rax
  666119:	48 8b 05 c8 68 82 01                            	mov    rax,QWORD PTR [rip+0x18268c8]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  666120:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  666127:	e8 2c a3 fe ff                                  	call   650458 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x5938>
  66612c:	e9 fe 1f 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  666131:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  666138:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  66613b:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  666142:	48 81 c2 a8 03 00 00                            	add    rdx,0x3a8
  666149:	89 c6                                           	mov    esi,eax
  66614b:	48 89 d7                                        	mov    rdi,rdx
  66614e:	e8 c3 fc 0f 00                                  	call   765e16 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x36242>
  666153:	89 85 bc fe ff ff                               	mov    DWORD PTR [rbp-0x144],eax
  666159:	83 bd bc fe ff ff 00                            	cmp    DWORD PTR [rbp-0x144],0x0
  666160:	0f 8e 59 1f 00 00                               	jle    6680bf <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37c7>
  666166:	8b 85 bc fe ff ff                               	mov    eax,DWORD PTR [rbp-0x144]
  66616c:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  666173:	48 63 d0                                        	movsxd rdx,eax
  666176:	48 89 d0                                        	mov    rax,rdx
  666179:	48 c1 e0 02                                     	shl    rax,0x2
  66617d:	48 01 d0                                        	add    rax,rdx
  666180:	48 c1 e0 02                                     	shl    rax,0x2
  666184:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  666188:	48 05 40 06 00 00                               	add    rax,0x640
  66618e:	8b 50 10                                        	mov    edx,DWORD PTR [rax+0x10]
  666191:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666198:	41 b9 00 00 00 00                               	mov    r9d,0x0
  66619e:	41 89 d0                                        	mov    r8d,edx
  6661a1:	48 8d 0d 57 4c d4 00                            	lea    rcx,[rip+0xd44c57]        # 13aadff <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x478ff>
  6661a8:	48 8d 15 61 4c d4 00                            	lea    rdx,[rip+0xd44c61]        # 13aae10 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47910>
  6661af:	48 89 c6                                        	mov    rsi,rax
  6661b2:	48 8b 05 2f 68 82 01                            	mov    rax,QWORD PTR [rip+0x182682f]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  6661b9:	48 89 c7                                        	mov    rdi,rax
  6661bc:	e8 c5 ba e4 ff                                  	call   4b1c86 <Decrypt@@Base+0x44b7>
  6661c1:	e9 69 1f 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6661c6:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6661cd:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  6661d0:	85 c0                                           	test   eax,eax
  6661d2:	74 1c                                           	je     6661f0 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x18f8>
  6661d4:	48 8b 05 ed 82 82 01                            	mov    rax,QWORD PTR [rip+0x18282ed]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6661db:	8b 50 1c                                        	mov    edx,DWORD PTR [rax+0x1c]
  6661de:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  6661e5:	89 90 a4 71 08 00                               	mov    DWORD PTR [rax+0x871a4],edx
  6661eb:	e9 3f 1f 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6661f0:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  6661f7:	c7 80 a4 71 08 00 00 00 00 00                   	mov    DWORD PTR [rax+0x871a4],0x0
  666201:	e9 29 1f 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  666206:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  66620d:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  666210:	89 85 c0 fe ff ff                               	mov    DWORD PTR [rbp-0x140],eax
  666216:	8b 85 c0 fe ff ff                               	mov    eax,DWORD PTR [rbp-0x140]
  66621c:	c1 e8 10                                        	shr    eax,0x10
  66621f:	25 ff 00 00 00                                  	and    eax,0xff
  666224:	89 85 c4 fe ff ff                               	mov    DWORD PTR [rbp-0x13c],eax
  66622a:	8b 85 c0 fe ff ff                               	mov    eax,DWORD PTR [rbp-0x140]
  666230:	c1 e8 08                                        	shr    eax,0x8
  666233:	25 ff 00 00 00                                  	and    eax,0xff
  666238:	89 85 c8 fe ff ff                               	mov    DWORD PTR [rbp-0x138],eax
  66623e:	8b 85 c0 fe ff ff                               	mov    eax,DWORD PTR [rbp-0x140]
  666244:	25 ff 00 00 00                                  	and    eax,0xff
  666249:	89 85 cc fe ff ff                               	mov    DWORD PTR [rbp-0x134],eax
  66624f:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  666256:	48 89 c7                                        	mov    rdi,rax
  666259:	e8 48 c3 00 00                                  	call   6725a6 <_ZN16KProtocolProcess14C2S_ActiveCodeEiPhi@@Base+0x5ee2>
  66625e:	83 bd c4 fe ff ff 00                            	cmp    DWORD PTR [rbp-0x13c],0x0
  666265:	75 1d                                           	jne    666284 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x198c>
  666267:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  66626e:	ba 1f 00 00 00                                  	mov    edx,0x1f
  666273:	48 8d 35 bd 4b d4 00                            	lea    rsi,[rip+0xd44bbd]        # 13aae37 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47937>
  66627a:	48 89 c7                                        	mov    rdi,rax
  66627d:	e8 86 4d de ff                                  	call   44b008 <strncpy@plt>
  666282:	eb 28                                           	jmp    6662ac <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x19b4>
  666284:	83 bd c4 fe ff ff 01                            	cmp    DWORD PTR [rbp-0x13c],0x1
  66628b:	0f 85 31 1e 00 00                               	jne    6680c2 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37ca>
  666291:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  666298:	ba 1f 00 00 00                                  	mov    edx,0x1f
  66629d:	48 8d 35 a6 4b d4 00                            	lea    rsi,[rip+0xd44ba6]        # 13aae4a <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x4794a>
  6662a4:	48 89 c7                                        	mov    rdi,rax
  6662a7:	e8 5c 4d de ff                                  	call   44b008 <strncpy@plt>
  6662ac:	8b 85 c8 fe ff ff                               	mov    eax,DWORD PTR [rbp-0x138]
  6662b2:	89 85 d0 fc ff ff                               	mov    DWORD PTR [rbp-0x330],eax
  6662b8:	8b 85 cc fe ff ff                               	mov    eax,DWORD PTR [rbp-0x134]
  6662be:	89 85 d4 fc ff ff                               	mov    DWORD PTR [rbp-0x32c],eax
  6662c4:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  6662cb:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  6662d2:	48 89 c6                                        	mov    rsi,rax
  6662d5:	48 8b 05 84 6a 82 01                            	mov    rax,QWORD PTR [rip+0x1826a84]        # 1e8cd60 <g_BattleRankView@@Base-0x16472a0>
  6662dc:	48 89 c7                                        	mov    rdi,rax
  6662df:	e8 58 6b 3c 00                                  	call   a2ce3c <_ZN9KChatCtrlD1Ev@@Base+0x46660>
  6662e4:	48 89 85 d0 fe ff ff                            	mov    QWORD PTR [rbp-0x130],rax
  6662eb:	48 83 bd d0 fe ff ff 00                         	cmp    QWORD PTR [rbp-0x130],0x0
  6662f3:	0f 84 cc 1d 00 00                               	je     6680c5 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37cd>
  6662f9:	48 8d 95 b0 f7 ff ff                            	lea    rdx,[rbp-0x850]
  666300:	48 8b 85 d0 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x130]
  666307:	48 89 d6                                        	mov    rsi,rdx
  66630a:	48 89 c7                                        	mov    rdi,rax
  66630d:	e8 64 66 3c 00                                  	call   a2c976 <_ZN9KChatCtrlD1Ev@@Base+0x4619a>
  666312:	89 85 dc fe ff ff                               	mov    DWORD PTR [rbp-0x124],eax
  666318:	8b 8d dc fe ff ff                               	mov    ecx,DWORD PTR [rbp-0x124]
  66631e:	48 8d 95 b0 f7 ff ff                            	lea    rdx,[rbp-0x850]
  666325:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  66632c:	48 89 c6                                        	mov    rsi,rax
  66632f:	48 8b 05 b2 66 82 01                            	mov    rax,QWORD PTR [rip+0x18266b2]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  666336:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  66633d:	e8 60 a2 fe ff                                  	call   6505a2 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x5a82>
  666342:	e9 e8 1d 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  666347:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  66634e:	48 89 c7                                        	mov    rdi,rax
  666351:	e8 fc d0 e7 ff                                  	call   4e3452 <_ZN12KNpcTemplateD1Ev@@Base+0xaca8>
  666356:	48 89 85 e0 fe ff ff                            	mov    QWORD PTR [rbp-0x120],rax
  66635d:	48 83 bd e0 fe ff ff 00                         	cmp    QWORD PTR [rbp-0x120],0x0
  666365:	0f 84 5d 1d 00 00                               	je     6680c8 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37d0>
  66636b:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  666372:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  666375:	89 85 e8 fe ff ff                               	mov    DWORD PTR [rbp-0x118],eax
  66637b:	c7 85 ec fe ff ff 00 00 00 00                   	mov    DWORD PTR [rbp-0x114],0x0
  666385:	8b 85 e8 fe ff ff                               	mov    eax,DWORD PTR [rbp-0x118]
  66638b:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  666392:	48 81 c2 a8 03 00 00                            	add    rdx,0x3a8
  666399:	89 c6                                           	mov    esi,eax
  66639b:	48 89 d7                                        	mov    rdi,rdx
  66639e:	e8 73 fa 0f 00                                  	call   765e16 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x36242>
  6663a3:	89 85 f0 fe ff ff                               	mov    DWORD PTR [rbp-0x110],eax
  6663a9:	8b 85 f0 fe ff ff                               	mov    eax,DWORD PTR [rbp-0x110]
  6663af:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  6663b6:	48 63 d0                                        	movsxd rdx,eax
  6663b9:	48 89 d0                                        	mov    rax,rdx
  6663bc:	48 c1 e0 02                                     	shl    rax,0x2
  6663c0:	48 01 d0                                        	add    rax,rdx
  6663c3:	48 c1 e0 02                                     	shl    rax,0x2
  6663c7:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  6663cb:	48 05 40 06 00 00                               	add    rax,0x640
  6663d1:	8b 40 10                                        	mov    eax,DWORD PTR [rax+0x10]
  6663d4:	89 85 f4 fe ff ff                               	mov    DWORD PTR [rbp-0x10c],eax
  6663da:	83 bd f4 fe ff ff 00                            	cmp    DWORD PTR [rbp-0x10c],0x0
  6663e1:	0f 8e e4 1c 00 00                               	jle    6680cb <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37d3>
  6663e7:	48 8b 05 da 80 82 01                            	mov    rax,QWORD PTR [rip+0x18280da]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6663ee:	48 8b 80 f8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9f8]
  6663f5:	8b 95 f4 fe ff ff                               	mov    edx,DWORD PTR [rbp-0x10c]
  6663fb:	89 d6                                           	mov    esi,edx
  6663fd:	48 89 c7                                        	mov    rdi,rax
  666400:	e8 7b da e8 ff                                  	call   4f3e80 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xada>
  666405:	48 89 85 f8 fe ff ff                            	mov    QWORD PTR [rbp-0x108],rax
  66640c:	48 83 bd f8 fe ff ff 00                         	cmp    QWORD PTR [rbp-0x108],0x0
  666414:	0f 84 b4 1c 00 00                               	je     6680ce <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37d6>
  66641a:	48 8d 3d 3f 4a d4 00                            	lea    rdi,[rip+0xd44a3f]        # 13aae60 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47960>
  666421:	e8 e5 03 8f 00                                  	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  666426:	89 85 00 ff ff ff                               	mov    DWORD PTR [rbp-0x100],eax
  66642c:	48 8b 85 f8 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x108]
  666433:	be 40 00 00 00                                  	mov    esi,0x40
  666438:	48 89 c7                                        	mov    rdi,rax
  66643b:	e8 dc 3a e5 ff                                  	call   4b9f1c <Decrypt@@Base+0xc74d>
  666440:	85 c0                                           	test   eax,eax
  666442:	0f 95 c0                                        	setne  al
  666445:	84 c0                                           	test   al,al
  666447:	74 37                                           	je     666480 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x1b88>
  666449:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666450:	8b 95 00 ff ff ff                               	mov    edx,DWORD PTR [rbp-0x100]
  666456:	41 b9 00 00 00 00                               	mov    r9d,0x0
  66645c:	41 b8 00 00 00 00                               	mov    r8d,0x0
  666462:	48 8d 0d 1f 4a d4 00                            	lea    rcx,[rip+0xd44a1f]        # 13aae88 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47988>
  666469:	48 89 c6                                        	mov    rsi,rax
  66646c:	48 8b 05 75 65 82 01                            	mov    rax,QWORD PTR [rip+0x1826575]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  666473:	48 89 c7                                        	mov    rdi,rax
  666476:	e8 33 b9 e4 ff                                  	call   4b1dae <Decrypt@@Base+0x45df>
  66647b:	e9 af 1c 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  666480:	48 8b 85 f8 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x108]
  666487:	be 20 00 00 00                                  	mov    esi,0x20
  66648c:	48 89 c7                                        	mov    rdi,rax
  66648f:	e8 88 3a e5 ff                                  	call   4b9f1c <Decrypt@@Base+0xc74d>
  666494:	89 c3                                           	mov    ebx,eax
  666496:	48 8b 85 f8 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x108]
  66649d:	48 89 c7                                        	mov    rdi,rax
  6664a0:	e8 37 3a e5 ff                                  	call   4b9edc <Decrypt@@Base+0xc70d>
  6664a5:	48 8b b5 d0 fd ff ff                            	mov    rsi,QWORD PTR [rbp-0x230]
  6664ac:	8b 95 00 ff ff ff                               	mov    edx,DWORD PTR [rbp-0x100]
  6664b2:	89 5c 24 08                                     	mov    DWORD PTR [rsp+0x8],ebx
  6664b6:	89 04 24                                        	mov    DWORD PTR [rsp],eax
  6664b9:	4c 8d 0d 81 44 d4 00                            	lea    r9,[rip+0xd44481]        # 13aa941 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47441>
  6664c0:	41 b8 01 00 00 00                               	mov    r8d,0x1
  6664c6:	48 8d 0d c6 49 d4 00                            	lea    rcx,[rip+0xd449c6]        # 13aae93 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47993>
  6664cd:	48 8b 05 14 65 82 01                            	mov    rax,QWORD PTR [rip+0x1826514]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  6664d4:	48 89 c7                                        	mov    rdi,rax
  6664d7:	b8 00 00 00 00                                  	mov    eax,0x0
  6664dc:	e8 59 bd e4 ff                                  	call   4b223a <Decrypt@@Base+0x4a6b>
  6664e1:	89 85 ec fe ff ff                               	mov    DWORD PTR [rbp-0x114],eax
  6664e7:	83 bd ec fe ff ff 00                            	cmp    DWORD PTR [rbp-0x114],0x0
  6664ee:	0f 84 dd 1b 00 00                               	je     6680d1 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37d9>
  6664f4:	48 8b 85 e0 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x120]
  6664fb:	8b 80 10 11 00 00                               	mov    eax,DWORD PTR [rax+0x1110]
  666501:	83 f8 01                                        	cmp    eax,0x1
  666504:	0f 85 ca 1b 00 00                               	jne    6680d4 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37dc>
  66650a:	48 8b 85 f8 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x108]
  666511:	ba 01 00 00 00                                  	mov    edx,0x1
  666516:	be 20 00 00 00                                  	mov    esi,0x20
  66651b:	48 89 c7                                        	mov    rdi,rax
  66651e:	e8 c3 69 0e 00                                  	call   74cee6 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d312>
  666523:	8b 85 f0 fe ff ff                               	mov    eax,DWORD PTR [rbp-0x110]
  666529:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  666530:	48 63 d0                                        	movsxd rdx,eax
  666533:	48 89 d0                                        	mov    rax,rdx
  666536:	48 c1 e0 02                                     	shl    rax,0x2
  66653a:	48 01 d0                                        	add    rax,rdx
  66653d:	48 c1 e0 02                                     	shl    rax,0x2
  666541:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  666545:	48 05 40 06 00 00                               	add    rax,0x640
  66654b:	44 8b 68 1c                                     	mov    r13d,DWORD PTR [rax+0x1c]
  66654f:	8b 85 f0 fe ff ff                               	mov    eax,DWORD PTR [rbp-0x110]
  666555:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  66655c:	48 63 d0                                        	movsxd rdx,eax
  66655f:	48 89 d0                                        	mov    rax,rdx
  666562:	48 c1 e0 02                                     	shl    rax,0x2
  666566:	48 01 d0                                        	add    rax,rdx
  666569:	48 c1 e0 02                                     	shl    rax,0x2
  66656d:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  666571:	48 05 40 06 00 00                               	add    rax,0x640
  666577:	44 8b 60 18                                     	mov    r12d,DWORD PTR [rax+0x18]
  66657b:	8b 85 f0 fe ff ff                               	mov    eax,DWORD PTR [rbp-0x110]
  666581:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  666588:	48 63 d0                                        	movsxd rdx,eax
  66658b:	48 89 d0                                        	mov    rax,rdx
  66658e:	48 c1 e0 02                                     	shl    rax,0x2
  666592:	48 01 d0                                        	add    rax,rdx
  666595:	48 c1 e0 02                                     	shl    rax,0x2
  666599:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  66659d:	48 05 40 06 00 00                               	add    rax,0x640
  6665a3:	8b 58 14                                        	mov    ebx,DWORD PTR [rax+0x14]
  6665a6:	48 8b 85 f8 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x108]
  6665ad:	48 89 c7                                        	mov    rdi,rax
  6665b0:	e8 27 39 e5 ff                                  	call   4b9edc <Decrypt@@Base+0xc70d>
  6665b5:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  6665bc:	c7 44 24 08 00 00 00 00                         	mov    DWORD PTR [rsp+0x8],0x0
  6665c4:	c7 04 24 01 00 00 00                            	mov    DWORD PTR [rsp],0x1
  6665cb:	49 89 d1                                        	mov    r9,rdx
  6665ce:	45 89 e8                                        	mov    r8d,r13d
  6665d1:	44 89 e1                                        	mov    ecx,r12d
  6665d4:	89 da                                           	mov    edx,ebx
  6665d6:	89 c6                                           	mov    esi,eax
  6665d8:	48 8b 05 09 64 82 01                            	mov    rax,QWORD PTR [rip+0x1826409]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  6665df:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  6665e6:	e8 37 4e fe ff                                  	call   64b422 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x902>
  6665eb:	e9 3f 1b 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6665f0:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6665f7:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  6665fa:	89 85 04 ff ff ff                               	mov    DWORD PTR [rbp-0xfc],eax
  666600:	8b 85 04 ff ff ff                               	mov    eax,DWORD PTR [rbp-0xfc]
  666606:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  66660d:	48 81 c2 a8 03 00 00                            	add    rdx,0x3a8
  666614:	89 c6                                           	mov    esi,eax
  666616:	48 89 d7                                        	mov    rdi,rdx
  666619:	e8 f8 f7 0f 00                                  	call   765e16 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x36242>
  66661e:	89 85 08 ff ff ff                               	mov    DWORD PTR [rbp-0xf8],eax
  666624:	8b 85 08 ff ff ff                               	mov    eax,DWORD PTR [rbp-0xf8]
  66662a:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  666631:	48 63 d0                                        	movsxd rdx,eax
  666634:	48 89 d0                                        	mov    rax,rdx
  666637:	48 c1 e0 02                                     	shl    rax,0x2
  66663b:	48 01 d0                                        	add    rax,rdx
  66663e:	48 c1 e0 02                                     	shl    rax,0x2
  666642:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  666646:	48 05 40 06 00 00                               	add    rax,0x640
  66664c:	8b 40 10                                        	mov    eax,DWORD PTR [rax+0x10]
  66664f:	89 85 0c ff ff ff                               	mov    DWORD PTR [rbp-0xf4],eax
  666655:	83 bd 0c ff ff ff 00                            	cmp    DWORD PTR [rbp-0xf4],0x0
  66665c:	0f 8e 75 1a 00 00                               	jle    6680d7 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37df>
  666662:	48 8b 05 5f 7e 82 01                            	mov    rax,QWORD PTR [rip+0x1827e5f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  666669:	48 8b 80 f8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9f8]
  666670:	8b 95 0c ff ff ff                               	mov    edx,DWORD PTR [rbp-0xf4]
  666676:	89 d6                                           	mov    esi,edx
  666678:	48 89 c7                                        	mov    rdi,rax
  66667b:	e8 00 d8 e8 ff                                  	call   4f3e80 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xada>
  666680:	48 89 85 10 ff ff ff                            	mov    QWORD PTR [rbp-0xf0],rax
  666687:	48 83 bd 10 ff ff ff 00                         	cmp    QWORD PTR [rbp-0xf0],0x0
  66668f:	0f 84 45 1a 00 00                               	je     6680da <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37e2>
  666695:	48 8b 85 10 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xf0]
  66669c:	b9 00 00 00 00                                  	mov    ecx,0x0
  6666a1:	ba 00 00 00 00                                  	mov    edx,0x0
  6666a6:	be 08 00 00 00                                  	mov    esi,0x8
  6666ab:	48 89 c7                                        	mov    rdi,rax
  6666ae:	e8 93 78 0e 00                                  	call   74df46 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1e372>
  6666b3:	85 c0                                           	test   eax,eax
  6666b5:	0f 95 c0                                        	setne  al
  6666b8:	84 c0                                           	test   al,al
  6666ba:	0f 84 1d 1a 00 00                               	je     6680dd <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37e5>
  6666c0:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6666c7:	0f b6 40 01                                     	movzx  eax,BYTE PTR [rax+0x1]
  6666cb:	3c 29                                           	cmp    al,0x29
  6666cd:	0f 85 af 00 00 00                               	jne    666782 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x1e8a>
  6666d3:	48 8b 85 10 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xf0]
  6666da:	48 89 c7                                        	mov    rdi,rax
  6666dd:	e8 38 6a 0e 00                                  	call   74d11a <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d546>
  6666e2:	0f b6 00                                        	movzx  eax,BYTE PTR [rax]
  6666e5:	84 c0                                           	test   al,al
  6666e7:	0f 95 c0                                        	setne  al
  6666ea:	84 c0                                           	test   al,al
  6666ec:	74 36                                           	je     666724 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x1e2c>
  6666ee:	48 8b 85 d8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x228]
  6666f5:	48 8d 98 ac 00 00 00                            	lea    rbx,[rax+0xac]
  6666fc:	48 8b 85 10 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xf0]
  666703:	48 89 c7                                        	mov    rdi,rax
  666706:	e8 0f 6a 0e 00                                  	call   74d11a <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d546>
  66670b:	48 89 de                                        	mov    rsi,rbx
  66670e:	48 89 c7                                        	mov    rdi,rax
  666711:	e8 02 55 de ff                                  	call   44bc18 <strcmp@plt>
  666716:	85 c0                                           	test   eax,eax
  666718:	0f 95 c0                                        	setne  al
  66671b:	84 c0                                           	test   al,al
  66671d:	74 26                                           	je     666745 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x1e4d>
  66671f:	e9 0b 1a 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  666724:	48 8b 85 10 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xf0]
  66672b:	be 40 00 00 00                                  	mov    esi,0x40
  666730:	48 89 c7                                        	mov    rdi,rax
  666733:	e8 e4 37 e5 ff                                  	call   4b9f1c <Decrypt@@Base+0xc74d>
  666738:	85 c0                                           	test   eax,eax
  66673a:	0f 95 c0                                        	setne  al
  66673d:	84 c0                                           	test   al,al
  66673f:	0f 85 9b 19 00 00                               	jne    6680e0 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37e8>
  666745:	48 8b 85 d8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x228]
  66674c:	0f b7 80 d6 00 00 00                            	movzx  eax,WORD PTR [rax+0xd6]
  666753:	66 83 f8 45                                     	cmp    ax,0x45
  666757:	0f 8e 86 19 00 00                               	jle    6680e3 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37eb>
  66675d:	48 8b 85 d8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x228]
  666764:	48 8d 88 ac 00 00 00                            	lea    rcx,[rax+0xac]
  66676b:	48 8b 85 10 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xf0]
  666772:	ba 00 00 00 00                                  	mov    edx,0x0
  666777:	48 89 ce                                        	mov    rsi,rcx
  66677a:	48 89 c7                                        	mov    rdi,rax
  66677d:	e8 48 69 0e 00                                  	call   74d0ca <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d4f6>
  666782:	48 8b 95 10 ff ff ff                            	mov    rdx,QWORD PTR [rbp-0xf0]
  666789:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666790:	49 89 d0                                        	mov    r8,rdx
  666793:	b9 00 00 00 00                                  	mov    ecx,0x0
  666798:	48 89 c2                                        	mov    rdx,rax
  66679b:	be 00 00 00 00                                  	mov    esi,0x0
  6667a0:	48 8b 05 21 7d 82 01                            	mov    rax,QWORD PTR [rip+0x1827d21]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6667a7:	48 8d b8 a8 2e 1a 00                            	lea    rdi,[rax+0x1a2ea8]
  6667ae:	e8 5d cf 49 00                                  	call   b03710 <_ZN19KGestConventionRankD1Ev@@Base+0x8edc>
  6667b3:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  6667ba:	48 05 f8 74 08 00                               	add    rax,0x874f8
  6667c0:	48 89 c7                                        	mov    rdi,rax
  6667c3:	e8 fe 46 ee ff                                  	call   54aec6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x195f8>
  6667c8:	89 85 1c ff ff ff                               	mov    DWORD PTR [rbp-0xe4],eax
  6667ce:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  6667d5:	48 8d 90 f8 74 08 00                            	lea    rdx,[rax+0x874f8]
  6667dc:	48 8b 85 10 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xf0]
  6667e3:	48 89 c6                                        	mov    rsi,rax
  6667e6:	48 89 d7                                        	mov    rdi,rdx
  6667e9:	e8 f0 ed 3b 00                                  	call   a255de <_ZN9KChatCtrlD1Ev@@Base+0x3ee02>
  6667ee:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  6667f5:	48 8d 90 f8 74 08 00                            	lea    rdx,[rax+0x874f8]
  6667fc:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666803:	48 89 c6                                        	mov    rsi,rax
  666806:	48 89 d7                                        	mov    rdi,rdx
  666809:	e8 7a ed 3b 00                                  	call   a25588 <_ZN9KChatCtrlD1Ev@@Base+0x3edac>
  66680e:	89 85 20 ff ff ff                               	mov    DWORD PTR [rbp-0xe0],eax
  666814:	83 bd 1c ff ff ff 00                            	cmp    DWORD PTR [rbp-0xe4],0x0
  66681b:	0f 84 dd 00 00 00                               	je     6668fe <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2006>
  666821:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666828:	48 89 c7                                        	mov    rdi,rax
  66682b:	e8 22 cc e7 ff                                  	call   4e3452 <_ZN12KNpcTemplateD1Ev@@Base+0xaca8>
  666830:	48 89 85 28 ff ff ff                            	mov    QWORD PTR [rbp-0xd8],rax
  666837:	48 83 bd 28 ff ff ff 00                         	cmp    QWORD PTR [rbp-0xd8],0x0
  66683f:	0f 84 b9 00 00 00                               	je     6668fe <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2006>
  666845:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  66684c:	0f b6 40 01                                     	movzx  eax,BYTE PTR [rax+0x1]
  666850:	3c 29                                           	cmp    al,0x29
  666852:	75 56                                           	jne    6668aa <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x1fb2>
  666854:	48 8b 85 10 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xf0]
  66685b:	48 89 c7                                        	mov    rdi,rax
  66685e:	e8 53 68 0e 00                                  	call   74d0b6 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d4e2>
  666863:	48 8b 95 28 ff ff ff                            	mov    rdx,QWORD PTR [rbp-0xd8]
  66686a:	48 8d 8a ac 00 00 00                            	lea    rcx,[rdx+0xac]
  666871:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  666878:	48 81 c2 80 03 00 00                            	add    rdx,0x380
  66687f:	49 89 c1                                        	mov    r9,rax
  666882:	49 89 c8                                        	mov    r8,rcx
  666885:	48 89 d1                                        	mov    rcx,rdx
  666888:	48 8d 15 11 46 d4 00                            	lea    rdx,[rip+0xd44611]        # 13aaea0 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x479a0>
  66688f:	be 01 00 00 00                                  	mov    esi,0x1
  666894:	48 8b 05 6d 72 82 01                            	mov    rax,QWORD PTR [rip+0x182726d]        # 1e8db08 <g_PlayerActionLog@@Base-0x2c6f78>
  66689b:	48 89 c7                                        	mov    rdi,rax
  66689e:	b8 00 00 00 00                                  	mov    eax,0x0
  6668a3:	e8 ae 8e 8f 00                                  	call   f5f756 <_ZN8KLogFileD1Ev@@Base+0x5b6>
  6668a8:	eb 54                                           	jmp    6668fe <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2006>
  6668aa:	48 8b 85 10 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xf0]
  6668b1:	48 89 c7                                        	mov    rdi,rax
  6668b4:	e8 fd 67 0e 00                                  	call   74d0b6 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d4e2>
  6668b9:	48 8b 95 28 ff ff ff                            	mov    rdx,QWORD PTR [rbp-0xd8]
  6668c0:	48 8d 8a ac 00 00 00                            	lea    rcx,[rdx+0xac]
  6668c7:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  6668ce:	48 81 c2 80 03 00 00                            	add    rdx,0x380
  6668d5:	49 89 c1                                        	mov    r9,rax
  6668d8:	49 89 c8                                        	mov    r8,rcx
  6668db:	48 89 d1                                        	mov    rcx,rdx
  6668de:	48 8d 15 f3 45 d4 00                            	lea    rdx,[rip+0xd445f3]        # 13aaed8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x479d8>
  6668e5:	be 01 00 00 00                                  	mov    esi,0x1
  6668ea:	48 8b 05 17 72 82 01                            	mov    rax,QWORD PTR [rip+0x1827217]        # 1e8db08 <g_PlayerActionLog@@Base-0x2c6f78>
  6668f1:	48 89 c7                                        	mov    rdi,rax
  6668f4:	b8 00 00 00 00                                  	mov    eax,0x0
  6668f9:	e8 58 8e 8f 00                                  	call   f5f756 <_ZN8KLogFileD1Ev@@Base+0x5b6>
  6668fe:	48 c7 85 b0 fc ff ff 00 00 00 00                	mov    QWORD PTR [rbp-0x350],0x0
  666909:	48 8d 9d b8 fc ff ff                            	lea    rbx,[rbp-0x348]
  666910:	b8 00 00 00 00                                  	mov    eax,0x0
  666915:	ba 1f 00 00 00                                  	mov    edx,0x1f
  66691a:	48 89 df                                        	mov    rdi,rbx
  66691d:	48 89 d1                                        	mov    rcx,rdx
  666920:	f3 48 ab                                        	rep stos QWORD PTR es:[rdi],rax
  666923:	48 8b 85 10 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xf0]
  66692a:	44 8b b0 70 05 00 00                            	mov    r14d,DWORD PTR [rax+0x570]
  666931:	48 8b 85 10 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xf0]
  666938:	48 89 c7                                        	mov    rdi,rax
  66693b:	e8 7e 66 0e 00                                  	call   74cfbe <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d3ea>
  666940:	41 89 c5                                        	mov    r13d,eax
  666943:	48 8b 85 10 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xf0]
  66694a:	48 89 c7                                        	mov    rdi,rax
  66694d:	e8 34 66 0e 00                                  	call   74cf86 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d3b2>
  666952:	41 89 c4                                        	mov    r12d,eax
  666955:	48 8b 85 10 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xf0]
  66695c:	48 89 c7                                        	mov    rdi,rax
  66695f:	e8 ec 65 0e 00                                  	call   74cf50 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d37c>
  666964:	89 c3                                           	mov    ebx,eax
  666966:	48 8b 85 10 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xf0]
  66696d:	48 89 c7                                        	mov    rdi,rax
  666970:	e8 41 67 0e 00                                  	call   74d0b6 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d4e2>
  666975:	48 89 c2                                        	mov    rdx,rax
  666978:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  66697f:	48 8b 80 80 01 00 00                            	mov    rax,QWORD PTR [rax+0x180]
  666986:	48 8d b0 ac 00 00 00                            	lea    rsi,[rax+0xac]
  66698d:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666994:	48 8d 88 80 03 00 00                            	lea    rcx,[rax+0x380]
  66699b:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  6669a2:	44 89 74 24 18                                  	mov    DWORD PTR [rsp+0x18],r14d
  6669a7:	44 89 6c 24 10                                  	mov    DWORD PTR [rsp+0x10],r13d
  6669ac:	44 89 64 24 08                                  	mov    DWORD PTR [rsp+0x8],r12d
  6669b1:	89 1c 24                                        	mov    DWORD PTR [rsp],ebx
  6669b4:	49 89 d1                                        	mov    r9,rdx
  6669b7:	49 89 f0                                        	mov    r8,rsi
  6669ba:	48 8d 15 4f 45 d4 00                            	lea    rdx,[rip+0xd4454f]        # 13aaf10 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47a10>
  6669c1:	48 8d 35 58 45 d4 00                            	lea    rsi,[rip+0xd44558]        # 13aaf20 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47a20>
  6669c8:	48 89 c7                                        	mov    rdi,rax
  6669cb:	b8 00 00 00 00                                  	mov    eax,0x0
  6669d0:	e8 e3 55 de ff                                  	call   44bfb8 <sprintf@plt>
  6669d5:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  6669dc:	b9 ff ff ff ff                                  	mov    ecx,0xffffffff
  6669e1:	48 89 c2                                        	mov    rdx,rax
  6669e4:	be 01 00 00 00                                  	mov    esi,0x1
  6669e9:	48 8b 05 08 6f 82 01                            	mov    rax,QWORD PTR [rip+0x1826f08]        # 1e8d8f8 <g_ScriptLogFile@@Base-0x2837a8>
  6669f0:	48 89 c7                                        	mov    rdi,rax
  6669f3:	e8 4a 89 8f 00                                  	call   f5f342 <_ZN8KLogFileD1Ev@@Base+0x1a2>
  6669f8:	c7 85 24 ff ff ff 00 00 00 00                   	mov    DWORD PTR [rbp-0xdc],0x0
  666a02:	83 bd 20 ff ff ff 00                            	cmp    DWORD PTR [rbp-0xe0],0x0
  666a09:	7e 41                                           	jle    666a4c <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2154>
  666a0b:	8b 85 20 ff ff ff                               	mov    eax,DWORD PTR [rbp-0xe0]
  666a11:	c1 e0 10                                        	shl    eax,0x10
  666a14:	83 c8 04                                        	or     eax,0x4
  666a17:	89 85 24 ff ff ff                               	mov    DWORD PTR [rbp-0xdc],eax
  666a1d:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666a24:	8b 80 fc 02 00 00                               	mov    eax,DWORD PTR [rax+0x2fc]
  666a2a:	8b 95 24 ff ff ff                               	mov    edx,DWORD PTR [rbp-0xdc]
  666a30:	89 d1                                           	mov    ecx,edx
  666a32:	ba 2b 00 00 00                                  	mov    edx,0x2b
  666a37:	89 c6                                           	mov    esi,eax
  666a39:	48 8b 05 a8 5f 82 01                            	mov    rax,QWORD PTR [rip+0x1825fa8]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  666a40:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  666a47:	e8 2e 8d fe ff                                  	call   64f77a <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4c5a>
  666a4c:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666a53:	48 05 f8 74 08 00                               	add    rax,0x874f8
  666a59:	48 89 c7                                        	mov    rdi,rax
  666a5c:	e8 49 ef 3b 00                                  	call   a259aa <_ZN9KChatCtrlD1Ev@@Base+0x3f1ce>
  666a61:	89 85 20 ff ff ff                               	mov    DWORD PTR [rbp-0xe0],eax
  666a67:	8b 95 20 ff ff ff                               	mov    edx,DWORD PTR [rbp-0xe0]
  666a6d:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666a74:	be 00 00 00 04                                  	mov    esi,0x4000000
  666a79:	48 89 c7                                        	mov    rdi,rax
  666a7c:	e8 27 64 e7 ff                                  	call   4dcea8 <_ZN12KNpcTemplateD1Ev@@Base+0x46fe>
  666a81:	8b 85 20 ff ff ff                               	mov    eax,DWORD PTR [rbp-0xe0]
  666a87:	c1 e0 10                                        	shl    eax,0x10
  666a8a:	83 c8 07                                        	or     eax,0x7
  666a8d:	89 85 24 ff ff ff                               	mov    DWORD PTR [rbp-0xdc],eax
  666a93:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666a9a:	8b 80 fc 02 00 00                               	mov    eax,DWORD PTR [rax+0x2fc]
  666aa0:	8b 95 24 ff ff ff                               	mov    edx,DWORD PTR [rbp-0xdc]
  666aa6:	89 d1                                           	mov    ecx,edx
  666aa8:	ba 2b 00 00 00                                  	mov    edx,0x2b
  666aad:	89 c6                                           	mov    esi,eax
  666aaf:	48 8b 05 32 5f 82 01                            	mov    rax,QWORD PTR [rip+0x1825f32]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  666ab6:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  666abd:	e8 b8 8c fe ff                                  	call   64f77a <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4c5a>
  666ac2:	48 8b 85 10 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xf0]
  666ac9:	48 89 c7                                        	mov    rdi,rax
  666acc:	e8 f9 33 e5 ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  666ad1:	89 c2                                           	mov    edx,eax
  666ad3:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666ada:	8b 80 fc 02 00 00                               	mov    eax,DWORD PTR [rax+0x2fc]
  666ae0:	89 d1                                           	mov    ecx,edx
  666ae2:	ba 2d 00 00 00                                  	mov    edx,0x2d
  666ae7:	89 c6                                           	mov    esi,eax
  666ae9:	48 8b 05 f8 5e 82 01                            	mov    rax,QWORD PTR [rip+0x1825ef8]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  666af0:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  666af7:	e8 7e 8c fe ff                                  	call   64f77a <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4c5a>
  666afc:	48 8b 85 10 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xf0]
  666b03:	ba 01 00 00 00                                  	mov    edx,0x1
  666b08:	be 40 00 00 00                                  	mov    esi,0x40
  666b0d:	48 89 c7                                        	mov    rdi,rax
  666b10:	e8 d1 63 0e 00                                  	call   74cee6 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d312>
  666b15:	48 8b 85 10 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xf0]
  666b1c:	ba 00 00 00 00                                  	mov    edx,0x0
  666b21:	be 80 00 00 00                                  	mov    esi,0x80
  666b26:	48 89 c7                                        	mov    rdi,rax
  666b29:	e8 b8 63 0e 00                                  	call   74cee6 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d312>
  666b2e:	8b 85 08 ff ff ff                               	mov    eax,DWORD PTR [rbp-0xf8]
  666b34:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  666b3b:	48 63 d0                                        	movsxd rdx,eax
  666b3e:	48 89 d0                                        	mov    rax,rdx
  666b41:	48 c1 e0 02                                     	shl    rax,0x2
  666b45:	48 01 d0                                        	add    rax,rdx
  666b48:	48 c1 e0 02                                     	shl    rax,0x2
  666b4c:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  666b50:	48 05 40 06 00 00                               	add    rax,0x640
  666b56:	8b 58 1c                                        	mov    ebx,DWORD PTR [rax+0x1c]
  666b59:	8b 85 08 ff ff ff                               	mov    eax,DWORD PTR [rbp-0xf8]
  666b5f:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  666b66:	48 63 d0                                        	movsxd rdx,eax
  666b69:	48 89 d0                                        	mov    rax,rdx
  666b6c:	48 c1 e0 02                                     	shl    rax,0x2
  666b70:	48 01 d0                                        	add    rax,rdx
  666b73:	48 c1 e0 02                                     	shl    rax,0x2
  666b77:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  666b7b:	48 05 40 06 00 00                               	add    rax,0x640
  666b81:	8b 48 18                                        	mov    ecx,DWORD PTR [rax+0x18]
  666b84:	8b 85 08 ff ff ff                               	mov    eax,DWORD PTR [rbp-0xf8]
  666b8a:	48 8b b5 d0 fd ff ff                            	mov    rsi,QWORD PTR [rbp-0x230]
  666b91:	48 63 d0                                        	movsxd rdx,eax
  666b94:	48 89 d0                                        	mov    rax,rdx
  666b97:	48 c1 e0 02                                     	shl    rax,0x2
  666b9b:	48 01 d0                                        	add    rax,rdx
  666b9e:	48 c1 e0 02                                     	shl    rax,0x2
  666ba2:	48 8d 04 06                                     	lea    rax,[rsi+rax*1]
  666ba6:	48 05 40 06 00 00                               	add    rax,0x640
  666bac:	8b 50 14                                        	mov    edx,DWORD PTR [rax+0x14]
  666baf:	48 8b b5 d0 fd ff ff                            	mov    rsi,QWORD PTR [rbp-0x230]
  666bb6:	8b 85 0c ff ff ff                               	mov    eax,DWORD PTR [rbp-0xf4]
  666bbc:	c7 44 24 08 00 00 00 00                         	mov    DWORD PTR [rsp+0x8],0x0
  666bc4:	c7 04 24 01 00 00 00                            	mov    DWORD PTR [rsp],0x1
  666bcb:	49 89 f1                                        	mov    r9,rsi
  666bce:	41 89 d8                                        	mov    r8d,ebx
  666bd1:	89 c6                                           	mov    esi,eax
  666bd3:	48 8b 05 0e 5e 82 01                            	mov    rax,QWORD PTR [rip+0x1825e0e]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  666bda:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  666be1:	e8 3c 48 fe ff                                  	call   64b422 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x902>
  666be6:	e9 44 15 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  666beb:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666bf2:	be 00 00 00 02                                  	mov    esi,0x2000000
  666bf7:	48 89 c7                                        	mov    rdi,rax
  666bfa:	e8 b9 dd e6 ff                                  	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  666bff:	85 c0                                           	test   eax,eax
  666c01:	0f 94 c0                                        	sete   al
  666c04:	84 c0                                           	test   al,al
  666c06:	74 3e                                           	je     666c46 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x234e>
  666c08:	c7 85 4c ff ff ff 06 00 00 00                   	mov    DWORD PTR [rbp-0xb4],0x6
  666c12:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666c19:	8b 80 fc 02 00 00                               	mov    eax,DWORD PTR [rax+0x2fc]
  666c1f:	8b 95 4c ff ff ff                               	mov    edx,DWORD PTR [rbp-0xb4]
  666c25:	89 d1                                           	mov    ecx,edx
  666c27:	ba 2b 00 00 00                                  	mov    edx,0x2b
  666c2c:	89 c6                                           	mov    esi,eax
  666c2e:	48 8b 05 b3 5d 82 01                            	mov    rax,QWORD PTR [rip+0x1825db3]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  666c35:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  666c3c:	e8 39 8b fe ff                                  	call   64f77a <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4c5a>
  666c41:	e9 e9 14 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  666c46:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  666c4d:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  666c50:	89 85 34 ff ff ff                               	mov    DWORD PTR [rbp-0xcc],eax
  666c56:	8b 85 34 ff ff ff                               	mov    eax,DWORD PTR [rbp-0xcc]
  666c5c:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  666c63:	48 81 c2 a8 03 00 00                            	add    rdx,0x3a8
  666c6a:	89 c6                                           	mov    esi,eax
  666c6c:	48 89 d7                                        	mov    rdi,rdx
  666c6f:	e8 a2 f1 0f 00                                  	call   765e16 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x36242>
  666c74:	89 85 38 ff ff ff                               	mov    DWORD PTR [rbp-0xc8],eax
  666c7a:	8b 85 38 ff ff ff                               	mov    eax,DWORD PTR [rbp-0xc8]
  666c80:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  666c87:	48 63 d0                                        	movsxd rdx,eax
  666c8a:	48 89 d0                                        	mov    rax,rdx
  666c8d:	48 c1 e0 02                                     	shl    rax,0x2
  666c91:	48 01 d0                                        	add    rax,rdx
  666c94:	48 c1 e0 02                                     	shl    rax,0x2
  666c98:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  666c9c:	48 05 40 06 00 00                               	add    rax,0x640
  666ca2:	8b 40 10                                        	mov    eax,DWORD PTR [rax+0x10]
  666ca5:	89 85 3c ff ff ff                               	mov    DWORD PTR [rbp-0xc4],eax
  666cab:	83 bd 3c ff ff ff 00                            	cmp    DWORD PTR [rbp-0xc4],0x0
  666cb2:	0f 8e 2e 14 00 00                               	jle    6680e6 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37ee>
  666cb8:	48 8b 05 09 78 82 01                            	mov    rax,QWORD PTR [rip+0x1827809]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  666cbf:	48 8b 80 f8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9f8]
  666cc6:	8b 95 3c ff ff ff                               	mov    edx,DWORD PTR [rbp-0xc4]
  666ccc:	89 d6                                           	mov    esi,edx
  666cce:	48 89 c7                                        	mov    rdi,rax
  666cd1:	e8 aa d1 e8 ff                                  	call   4f3e80 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xada>
  666cd6:	48 89 85 40 ff ff ff                            	mov    QWORD PTR [rbp-0xc0],rax
  666cdd:	48 83 bd 40 ff ff ff 00                         	cmp    QWORD PTR [rbp-0xc0],0x0
  666ce5:	74 37                                           	je     666d1e <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2426>
  666ce7:	48 8b 85 40 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xc0]
  666cee:	be 40 00 00 00                                  	mov    esi,0x40
  666cf3:	48 89 c7                                        	mov    rdi,rax
  666cf6:	e8 21 32 e5 ff                                  	call   4b9f1c <Decrypt@@Base+0xc74d>
  666cfb:	85 c0                                           	test   eax,eax
  666cfd:	74 1f                                           	je     666d1e <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2426>
  666cff:	48 8b 85 40 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xc0]
  666d06:	be 80 00 00 00                                  	mov    esi,0x80
  666d0b:	48 89 c7                                        	mov    rdi,rax
  666d0e:	e8 09 32 e5 ff                                  	call   4b9f1c <Decrypt@@Base+0xc74d>
  666d13:	85 c0                                           	test   eax,eax
  666d15:	75 07                                           	jne    666d1e <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2426>
  666d17:	b8 01 00 00 00                                  	mov    eax,0x1
  666d1c:	eb 05                                           	jmp    666d23 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x242b>
  666d1e:	b8 00 00 00 00                                  	mov    eax,0x0
  666d23:	84 c0                                           	test   al,al
  666d25:	0f 84 be 13 00 00                               	je     6680e9 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37f1>
  666d2b:	48 8b 85 40 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xc0]
  666d32:	48 89 c7                                        	mov    rdi,rax
  666d35:	e8 e0 63 0e 00                                  	call   74d11a <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d546>
  666d3a:	48 89 85 50 ff ff ff                            	mov    QWORD PTR [rbp-0xb0],rax
  666d41:	48 83 bd 50 ff ff ff 00                         	cmp    QWORD PTR [rbp-0xb0],0x0
  666d49:	74 32                                           	je     666d7d <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2485>
  666d4b:	48 8b 85 50 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xb0]
  666d52:	0f b6 00                                        	movzx  eax,BYTE PTR [rax]
  666d55:	84 c0                                           	test   al,al
  666d57:	74 24                                           	je     666d7d <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2485>
  666d59:	48 8b 85 d8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x228]
  666d60:	48 8d 90 ac 00 00 00                            	lea    rdx,[rax+0xac]
  666d67:	48 8b 85 50 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xb0]
  666d6e:	48 89 d6                                        	mov    rsi,rdx
  666d71:	48 89 c7                                        	mov    rdi,rax
  666d74:	e8 9f 4e de ff                                  	call   44bc18 <strcmp@plt>
  666d79:	85 c0                                           	test   eax,eax
  666d7b:	75 2b                                           	jne    666da8 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x24b0>
  666d7d:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666d84:	48 8d 90 f8 74 08 00                            	lea    rdx,[rax+0x874f8]
  666d8b:	48 8b 85 40 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xc0]
  666d92:	48 89 c6                                        	mov    rsi,rax
  666d95:	48 89 d7                                        	mov    rdi,rdx
  666d98:	e8 55 ea 3b 00                                  	call   a257f2 <_ZN9KChatCtrlD1Ev@@Base+0x3f016>
  666d9d:	85 c0                                           	test   eax,eax
  666d9f:	74 07                                           	je     666da8 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x24b0>
  666da1:	b8 01 00 00 00                                  	mov    eax,0x1
  666da6:	eb 05                                           	jmp    666dad <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x24b5>
  666da8:	b8 00 00 00 00                                  	mov    eax,0x0
  666dad:	84 c0                                           	test   al,al
  666daf:	0f 84 37 13 00 00                               	je     6680ec <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37f4>
  666db5:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666dbc:	ba 01 00 00 00                                  	mov    edx,0x1
  666dc1:	be 00 00 00 04                                  	mov    esi,0x4000000
  666dc6:	48 89 c7                                        	mov    rdi,rax
  666dc9:	e8 da 60 e7 ff                                  	call   4dcea8 <_ZN12KNpcTemplateD1Ev@@Base+0x46fe>
  666dce:	c7 85 5c ff ff ff 07 00 01 00                   	mov    DWORD PTR [rbp-0xa4],0x10007
  666dd8:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666ddf:	8b 80 fc 02 00 00                               	mov    eax,DWORD PTR [rax+0x2fc]
  666de5:	8b 95 5c ff ff ff                               	mov    edx,DWORD PTR [rbp-0xa4]
  666deb:	89 d1                                           	mov    ecx,edx
  666ded:	ba 2b 00 00 00                                  	mov    edx,0x2b
  666df2:	89 c6                                           	mov    esi,eax
  666df4:	48 8b 05 ed 5b 82 01                            	mov    rax,QWORD PTR [rip+0x1825bed]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  666dfb:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  666e02:	e8 73 89 fe ff                                  	call   64f77a <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4c5a>
  666e07:	48 c7 85 b0 fc ff ff 00 00 00 00                	mov    QWORD PTR [rbp-0x350],0x0
  666e12:	48 8d 9d b8 fc ff ff                            	lea    rbx,[rbp-0x348]
  666e19:	b8 00 00 00 00                                  	mov    eax,0x0
  666e1e:	ba 1f 00 00 00                                  	mov    edx,0x1f
  666e23:	48 89 df                                        	mov    rdi,rbx
  666e26:	48 89 d1                                        	mov    rcx,rdx
  666e29:	f3 48 ab                                        	rep stos QWORD PTR es:[rdi],rax
  666e2c:	48 8b 85 40 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xc0]
  666e33:	44 8b b0 70 05 00 00                            	mov    r14d,DWORD PTR [rax+0x570]
  666e3a:	48 8b 85 40 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xc0]
  666e41:	48 89 c7                                        	mov    rdi,rax
  666e44:	e8 75 61 0e 00                                  	call   74cfbe <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d3ea>
  666e49:	41 89 c5                                        	mov    r13d,eax
  666e4c:	48 8b 85 40 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xc0]
  666e53:	48 89 c7                                        	mov    rdi,rax
  666e56:	e8 2b 61 0e 00                                  	call   74cf86 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d3b2>
  666e5b:	41 89 c4                                        	mov    r12d,eax
  666e5e:	48 8b 85 40 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xc0]
  666e65:	48 89 c7                                        	mov    rdi,rax
  666e68:	e8 e3 60 0e 00                                  	call   74cf50 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d37c>
  666e6d:	89 c3                                           	mov    ebx,eax
  666e6f:	48 8b 85 40 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xc0]
  666e76:	48 89 c7                                        	mov    rdi,rax
  666e79:	e8 38 62 0e 00                                  	call   74d0b6 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d4e2>
  666e7e:	48 89 c2                                        	mov    rdx,rax
  666e81:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666e88:	48 8b 80 80 01 00 00                            	mov    rax,QWORD PTR [rax+0x180]
  666e8f:	48 8d b0 ac 00 00 00                            	lea    rsi,[rax+0xac]
  666e96:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666e9d:	48 8d 88 80 03 00 00                            	lea    rcx,[rax+0x380]
  666ea4:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  666eab:	44 89 74 24 18                                  	mov    DWORD PTR [rsp+0x18],r14d
  666eb0:	44 89 6c 24 10                                  	mov    DWORD PTR [rsp+0x10],r13d
  666eb5:	44 89 64 24 08                                  	mov    DWORD PTR [rsp+0x8],r12d
  666eba:	89 1c 24                                        	mov    DWORD PTR [rsp],ebx
  666ebd:	49 89 d1                                        	mov    r9,rdx
  666ec0:	49 89 f0                                        	mov    r8,rsi
  666ec3:	48 8d 15 a1 40 d4 00                            	lea    rdx,[rip+0xd440a1]        # 13aaf6b <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47a6b>
  666eca:	48 8d 35 4f 40 d4 00                            	lea    rsi,[rip+0xd4404f]        # 13aaf20 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47a20>
  666ed1:	48 89 c7                                        	mov    rdi,rax
  666ed4:	b8 00 00 00 00                                  	mov    eax,0x0
  666ed9:	e8 da 50 de ff                                  	call   44bfb8 <sprintf@plt>
  666ede:	48 8d 85 b0 fc ff ff                            	lea    rax,[rbp-0x350]
  666ee5:	b9 ff ff ff ff                                  	mov    ecx,0xffffffff
  666eea:	48 89 c2                                        	mov    rdx,rax
  666eed:	be 01 00 00 00                                  	mov    esi,0x1
  666ef2:	48 8b 05 ff 69 82 01                            	mov    rax,QWORD PTR [rip+0x18269ff]        # 1e8d8f8 <g_ScriptLogFile@@Base-0x2837a8>
  666ef9:	48 89 c7                                        	mov    rdi,rax
  666efc:	e8 41 84 8f 00                                  	call   f5f342 <_ZN8KLogFileD1Ev@@Base+0x1a2>
  666f01:	48 8b 85 40 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xc0]
  666f08:	ba 01 00 00 00                                  	mov    edx,0x1
  666f0d:	be 80 00 00 00                                  	mov    esi,0x80
  666f12:	48 89 c7                                        	mov    rdi,rax
  666f15:	e8 cc 5f 0e 00                                  	call   74cee6 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d312>
  666f1a:	8b 85 38 ff ff ff                               	mov    eax,DWORD PTR [rbp-0xc8]
  666f20:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  666f27:	48 63 d0                                        	movsxd rdx,eax
  666f2a:	48 89 d0                                        	mov    rax,rdx
  666f2d:	48 c1 e0 02                                     	shl    rax,0x2
  666f31:	48 01 d0                                        	add    rax,rdx
  666f34:	48 c1 e0 02                                     	shl    rax,0x2
  666f38:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  666f3c:	48 05 40 06 00 00                               	add    rax,0x640
  666f42:	8b 58 1c                                        	mov    ebx,DWORD PTR [rax+0x1c]
  666f45:	8b 85 38 ff ff ff                               	mov    eax,DWORD PTR [rbp-0xc8]
  666f4b:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  666f52:	48 63 d0                                        	movsxd rdx,eax
  666f55:	48 89 d0                                        	mov    rax,rdx
  666f58:	48 c1 e0 02                                     	shl    rax,0x2
  666f5c:	48 01 d0                                        	add    rax,rdx
  666f5f:	48 c1 e0 02                                     	shl    rax,0x2
  666f63:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  666f67:	48 05 40 06 00 00                               	add    rax,0x640
  666f6d:	8b 48 18                                        	mov    ecx,DWORD PTR [rax+0x18]
  666f70:	8b 85 38 ff ff ff                               	mov    eax,DWORD PTR [rbp-0xc8]
  666f76:	48 8b b5 d0 fd ff ff                            	mov    rsi,QWORD PTR [rbp-0x230]
  666f7d:	48 63 d0                                        	movsxd rdx,eax
  666f80:	48 89 d0                                        	mov    rax,rdx
  666f83:	48 c1 e0 02                                     	shl    rax,0x2
  666f87:	48 01 d0                                        	add    rax,rdx
  666f8a:	48 c1 e0 02                                     	shl    rax,0x2
  666f8e:	48 8d 04 06                                     	lea    rax,[rsi+rax*1]
  666f92:	48 05 40 06 00 00                               	add    rax,0x640
  666f98:	8b 50 14                                        	mov    edx,DWORD PTR [rax+0x14]
  666f9b:	48 8b b5 d0 fd ff ff                            	mov    rsi,QWORD PTR [rbp-0x230]
  666fa2:	8b 85 3c ff ff ff                               	mov    eax,DWORD PTR [rbp-0xc4]
  666fa8:	c7 44 24 08 00 00 00 00                         	mov    DWORD PTR [rsp+0x8],0x0
  666fb0:	c7 04 24 01 00 00 00                            	mov    DWORD PTR [rsp],0x1
  666fb7:	49 89 f1                                        	mov    r9,rsi
  666fba:	41 89 d8                                        	mov    r8d,ebx
  666fbd:	89 c6                                           	mov    esi,eax
  666fbf:	48 8b 05 22 5a 82 01                            	mov    rax,QWORD PTR [rip+0x1825a22]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  666fc6:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  666fcd:	e8 50 44 fe ff                                  	call   64b422 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x902>
  666fd2:	c7 85 5c ff ff ff 0a 00 01 00                   	mov    DWORD PTR [rbp-0xa4],0x1000a
  666fdc:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  666fe3:	8b 80 fc 02 00 00                               	mov    eax,DWORD PTR [rax+0x2fc]
  666fe9:	8b 95 5c ff ff ff                               	mov    edx,DWORD PTR [rbp-0xa4]
  666fef:	89 d1                                           	mov    ecx,edx
  666ff1:	ba 2b 00 00 00                                  	mov    edx,0x2b
  666ff6:	89 c6                                           	mov    esi,eax
  666ff8:	48 8b 05 e9 59 82 01                            	mov    rax,QWORD PTR [rip+0x18259e9]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  666fff:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  667006:	e8 6f 87 fe ff                                  	call   64f77a <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4c5a>
  66700b:	e9 1f 11 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667010:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667017:	48 89 c7                                        	mov    rdi,rax
  66701a:	e8 33 c4 e7 ff                                  	call   4e3452 <_ZN12KNpcTemplateD1Ev@@Base+0xaca8>
  66701f:	48 89 85 60 ff ff ff                            	mov    QWORD PTR [rbp-0xa0],rax
  667026:	48 83 bd 60 ff ff ff 00                         	cmp    QWORD PTR [rbp-0xa0],0x0
  66702e:	0f 84 bb 10 00 00                               	je     6680ef <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37f7>
  667034:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  66703b:	8b 80 d8 0b 09 00                               	mov    eax,DWORD PTR [rax+0x90bd8]
  667041:	25 ff ff 00 00                                  	and    eax,0xffff
  667046:	83 f8 02                                        	cmp    eax,0x2
  667049:	0f 85 a3 10 00 00                               	jne    6680f2 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37fa>
  66704f:	48 8d 3d 2a 3f d4 00                            	lea    rdi,[rip+0xd43f2a]        # 13aaf80 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47a80>
  667056:	e8 b0 f7 8e 00                                  	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  66705b:	89 85 68 ff ff ff                               	mov    DWORD PTR [rbp-0x98],eax
  667061:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667068:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  66706b:	89 85 6c ff ff ff                               	mov    DWORD PTR [rbp-0x94],eax
  667071:	48 c7 85 70 ff ff ff 00 00 00 00                	mov    QWORD PTR [rbp-0x90],0x0
  66707c:	48 8b 05 45 74 82 01                            	mov    rax,QWORD PTR [rip+0x1827445]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  667083:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  66708a:	8b 95 6c ff ff ff                               	mov    edx,DWORD PTR [rbp-0x94]
  667090:	89 d6                                           	mov    esi,edx
  667092:	48 89 c7                                        	mov    rdi,rax
  667095:	e8 38 a5 ed ff                                  	call   5415d2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xfd04>
  66709a:	89 85 7c ff ff ff                               	mov    DWORD PTR [rbp-0x84],eax
  6670a0:	83 bd 7c ff ff ff 00                            	cmp    DWORD PTR [rbp-0x84],0x0
  6670a7:	7e 25                                           	jle    6670ce <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x27d6>
  6670a9:	48 8b 05 18 74 82 01                            	mov    rax,QWORD PTR [rip+0x1827418]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6670b0:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  6670b7:	8b 95 7c ff ff ff                               	mov    edx,DWORD PTR [rbp-0x84]
  6670bd:	89 d6                                           	mov    esi,edx
  6670bf:	48 89 c7                                        	mov    rdi,rax
  6670c2:	e8 75 de e6 ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  6670c7:	48 89 85 70 ff ff ff                            	mov    QWORD PTR [rbp-0x90],rax
  6670ce:	48 83 bd 70 ff ff ff 00                         	cmp    QWORD PTR [rbp-0x90],0x0
  6670d6:	0f 84 19 10 00 00                               	je     6680f5 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x37fd>
  6670dc:	48 8b 85 70 ff ff ff                            	mov    rax,QWORD PTR [rbp-0x90]
  6670e3:	48 89 c7                                        	mov    rdi,rax
  6670e6:	e8 f1 2d e5 ff                                  	call   4b9edc <Decrypt@@Base+0xc70d>
  6670eb:	48 8b 9d d0 fd ff ff                            	mov    rbx,QWORD PTR [rbp-0x230]
  6670f2:	8b 95 68 ff ff ff                               	mov    edx,DWORD PTR [rbp-0x98]
  6670f8:	89 04 24                                        	mov    DWORD PTR [rsp],eax
  6670fb:	4c 8d 0d e1 37 d4 00                            	lea    r9,[rip+0xd437e1]        # 13aa8e3 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x473e3>
  667102:	41 b8 00 00 00 00                               	mov    r8d,0x0
  667108:	48 8d 0d 9f 3e d4 00                            	lea    rcx,[rip+0xd43e9f]        # 13aafae <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47aae>
  66710f:	48 89 de                                        	mov    rsi,rbx
  667112:	48 8b 05 cf 58 82 01                            	mov    rax,QWORD PTR [rip+0x18258cf]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  667119:	48 89 c7                                        	mov    rdi,rax
  66711c:	b8 00 00 00 00                                  	mov    eax,0x0
  667121:	e8 14 b1 e4 ff                                  	call   4b223a <Decrypt@@Base+0x4a6b>
  667126:	e9 04 10 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66712b:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667132:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667135:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  66713c:	48 81 c2 a8 03 00 00                            	add    rdx,0x3a8
  667143:	89 c6                                           	mov    esi,eax
  667145:	48 89 d7                                        	mov    rdi,rdx
  667148:	e8 93 6c 10 00                                  	call   76dde0 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x3e20c>
  66714d:	e9 dd 0f 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667152:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667159:	48 05 a8 03 00 00                               	add    rax,0x3a8
  66715f:	48 89 c7                                        	mov    rdi,rax
  667162:	e8 59 6e 10 00                                  	call   76dfc0 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x3e3ec>
  667167:	e9 c3 0f 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66716c:	48 8d 3d 45 3e d4 00                            	lea    rdi,[rip+0xd43e45]        # 13aafb8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47ab8>
  667173:	e8 93 f6 8e 00                                  	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  667178:	89 45 80                                        	mov    DWORD PTR [rbp-0x80],eax
  66717b:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667182:	8b 48 02                                        	mov    ecx,DWORD PTR [rax+0x2]
  667185:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  66718c:	8b 55 80                                        	mov    edx,DWORD PTR [rbp-0x80]
  66718f:	89 0c 24                                        	mov    DWORD PTR [rsp],ecx
  667192:	4c 8d 0d 4a 37 d4 00                            	lea    r9,[rip+0xd4374a]        # 13aa8e3 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x473e3>
  667199:	41 b8 00 00 00 00                               	mov    r8d,0x0
  66719f:	48 8d 0d 36 3e d4 00                            	lea    rcx,[rip+0xd43e36]        # 13aafdc <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47adc>
  6671a6:	48 89 c6                                        	mov    rsi,rax
  6671a9:	48 8b 05 38 58 82 01                            	mov    rax,QWORD PTR [rip+0x1825838]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  6671b0:	48 89 c7                                        	mov    rdi,rax
  6671b3:	b8 00 00 00 00                                  	mov    eax,0x0
  6671b8:	e8 7d b0 e4 ff                                  	call   4b223a <Decrypt@@Base+0x4a6b>
  6671bd:	e9 6d 0f 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6671c2:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6671c9:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  6671cc:	85 c0                                           	test   eax,eax
  6671ce:	75 14                                           	jne    6671e4 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x28ec>
  6671d0:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  6671d7:	48 89 c7                                        	mov    rdi,rax
  6671da:	e8 11 10 45 00                                  	call   ab81f0 <_ZNSt6vectorIN15KPlayerMomentum18MomentumChangeRuleESaIS1_EED1Ev@@Base+0x23382>
  6671df:	e9 4b 0f 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6671e4:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  6671eb:	be 00 00 00 00                                  	mov    esi,0x0
  6671f0:	48 89 c7                                        	mov    rdi,rax
  6671f3:	e8 0e 0e 45 00                                  	call   ab8006 <_ZNSt6vectorIN15KPlayerMomentum18MomentumChangeRuleESaIS1_EED1Ev@@Base+0x23198>
  6671f8:	e9 32 0f 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6671fd:	c7 45 84 00 00 00 00                            	mov    DWORD PTR [rbp-0x7c],0x0
  667204:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  66720b:	48 89 c7                                        	mov    rdi,rax
  66720e:	e8 3f c2 e7 ff                                  	call   4e3452 <_ZN12KNpcTemplateD1Ev@@Base+0xaca8>
  667213:	48 89 45 88                                     	mov    QWORD PTR [rbp-0x78],rax
  667217:	48 83 7d 88 00                                  	cmp    QWORD PTR [rbp-0x78],0x0
  66721c:	0f 84 2e 01 00 00                               	je     667350 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2a58>
  667222:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667229:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  66722c:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  667233:	48 81 c2 a8 03 00 00                            	add    rdx,0x3a8
  66723a:	89 c6                                           	mov    esi,eax
  66723c:	48 89 d7                                        	mov    rdi,rdx
  66723f:	e8 d2 eb 0f 00                                  	call   765e16 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x36242>
  667244:	89 45 90                                        	mov    DWORD PTR [rbp-0x70],eax
  667247:	83 7d 90 00                                     	cmp    DWORD PTR [rbp-0x70],0x0
  66724b:	0f 84 a7 0e 00 00                               	je     6680f8 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3800>
  667251:	8b 45 90                                        	mov    eax,DWORD PTR [rbp-0x70]
  667254:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  66725b:	48 63 d0                                        	movsxd rdx,eax
  66725e:	48 89 d0                                        	mov    rax,rdx
  667261:	48 c1 e0 02                                     	shl    rax,0x2
  667265:	48 01 d0                                        	add    rax,rdx
  667268:	48 c1 e0 02                                     	shl    rax,0x2
  66726c:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  667270:	48 05 40 06 00 00                               	add    rax,0x640
  667276:	8b 40 10                                        	mov    eax,DWORD PTR [rax+0x10]
  667279:	89 45 94                                        	mov    DWORD PTR [rbp-0x6c],eax
  66727c:	48 8b 05 45 72 82 01                            	mov    rax,QWORD PTR [rip+0x1827245]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  667283:	48 8b 80 f8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9f8]
  66728a:	8b 55 94                                        	mov    edx,DWORD PTR [rbp-0x6c]
  66728d:	89 d6                                           	mov    esi,edx
  66728f:	48 89 c7                                        	mov    rdi,rax
  667292:	e8 e9 cb e8 ff                                  	call   4f3e80 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xada>
  667297:	48 89 45 98                                     	mov    QWORD PTR [rbp-0x68],rax
  66729b:	48 83 7d 98 00                                  	cmp    QWORD PTR [rbp-0x68],0x0
  6672a0:	0f 84 94 00 00 00                               	je     66733a <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2a42>
  6672a6:	48 8b 45 98                                     	mov    rax,QWORD PTR [rbp-0x68]
  6672aa:	48 89 c7                                        	mov    rdi,rax
  6672ad:	e8 0c 5d 0e 00                                  	call   74cfbe <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d3ea>
  6672b2:	41 89 c4                                        	mov    r12d,eax
  6672b5:	48 8b 45 98                                     	mov    rax,QWORD PTR [rbp-0x68]
  6672b9:	48 89 c7                                        	mov    rdi,rax
  6672bc:	e8 c5 5c 0e 00                                  	call   74cf86 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d3b2>
  6672c1:	89 c3                                           	mov    ebx,eax
  6672c3:	48 8b 45 98                                     	mov    rax,QWORD PTR [rbp-0x68]
  6672c7:	48 89 c7                                        	mov    rdi,rax
  6672ca:	e8 81 5c 0e 00                                  	call   74cf50 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d37c>
  6672cf:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  6672d6:	8b 8a 4c 11 09 00                               	mov    ecx,DWORD PTR [rdx+0x9114c]
  6672dc:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  6672e3:	8b 92 48 11 09 00                               	mov    edx,DWORD PTR [rdx+0x91148]
  6672e9:	48 8b b5 d0 fd ff ff                            	mov    rsi,QWORD PTR [rbp-0x230]
  6672f0:	44 89 64 24 20                                  	mov    DWORD PTR [rsp+0x20],r12d
  6672f5:	89 5c 24 18                                     	mov    DWORD PTR [rsp+0x18],ebx
  6672f9:	89 44 24 10                                     	mov    DWORD PTR [rsp+0x10],eax
  6672fd:	8b 45 94                                        	mov    eax,DWORD PTR [rbp-0x6c]
  667300:	89 44 24 08                                     	mov    DWORD PTR [rsp+0x8],eax
  667304:	89 0c 24                                        	mov    DWORD PTR [rsp],ecx
  667307:	4c 8d 0d d3 3c d4 00                            	lea    r9,[rip+0xd43cd3]        # 13aafe1 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47ae1>
  66730e:	41 b8 01 00 00 00                               	mov    r8d,0x1
  667314:	48 8d 0d cc 3c d4 00                            	lea    rcx,[rip+0xd43ccc]        # 13aafe7 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47ae7>
  66731b:	48 8b 05 c6 56 82 01                            	mov    rax,QWORD PTR [rip+0x18256c6]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  667322:	48 89 c7                                        	mov    rdi,rax
  667325:	b8 00 00 00 00                                  	mov    eax,0x0
  66732a:	e8 0b af e4 ff                                  	call   4b223a <Decrypt@@Base+0x4a6b>
  66732f:	85 c0                                           	test   eax,eax
  667331:	74 07                                           	je     66733a <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2a42>
  667333:	b8 01 00 00 00                                  	mov    eax,0x1
  667338:	eb 05                                           	jmp    66733f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2a47>
  66733a:	b8 00 00 00 00                                  	mov    eax,0x0
  66733f:	84 c0                                           	test   al,al
  667341:	74 0d                                           	je     667350 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2a58>
  667343:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  667347:	8b 80 10 11 00 00                               	mov    eax,DWORD PTR [rax+0x1110]
  66734d:	89 45 84                                        	mov    DWORD PTR [rbp-0x7c],eax
  667350:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667357:	8b 48 02                                        	mov    ecx,DWORD PTR [rax+0x2]
  66735a:	8b 55 84                                        	mov    edx,DWORD PTR [rbp-0x7c]
  66735d:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667364:	8b 80 fc 02 00 00                               	mov    eax,DWORD PTR [rax+0x2fc]
  66736a:	41 89 c8                                        	mov    r8d,ecx
  66736d:	89 d1                                           	mov    ecx,edx
  66736f:	ba 11 00 00 00                                  	mov    edx,0x11
  667374:	89 c6                                           	mov    esi,eax
  667376:	48 8b 05 6b 56 82 01                            	mov    rax,QWORD PTR [rip+0x182566b]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  66737d:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  667384:	e8 55 84 fe ff                                  	call   64f7de <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4cbe>
  667389:	e9 a1 0d 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66738e:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667395:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667398:	85 c0                                           	test   eax,eax
  66739a:	75 1a                                           	jne    6673b6 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2abe>
  66739c:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  6673a3:	48 05 30 11 09 00                               	add    rax,0x91130
  6673a9:	48 89 c7                                        	mov    rdi,rax
  6673ac:	e8 a9 d3 e8 ff                                  	call   4f475a <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x13b4>
  6673b1:	e9 79 0d 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6673b6:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6673bd:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  6673c0:	83 f8 01                                        	cmp    eax,0x1
  6673c3:	0f 85 32 0d 00 00                               	jne    6680fb <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3803>
  6673c9:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  6673d0:	48 89 c7                                        	mov    rdi,rax
  6673d3:	e8 7a c0 e7 ff                                  	call   4e3452 <_ZN12KNpcTemplateD1Ev@@Base+0xaca8>
  6673d8:	48 89 45 a0                                     	mov    QWORD PTR [rbp-0x60],rax
  6673dc:	c7 45 ac 00 00 00 00                            	mov    DWORD PTR [rbp-0x54],0x0
  6673e3:	48 8d 85 b0 fd ff ff                            	lea    rax,[rbp-0x250]
  6673ea:	48 89 c7                                        	mov    rdi,rax
  6673ed:	e8 2e b7 00 00                                  	call   672b20 <_ZN16KProtocolProcess14C2S_ActiveCodeEiPhi@@Base+0x645c>
  6673f2:	48 83 7d a0 00                                  	cmp    QWORD PTR [rbp-0x60],0x0
  6673f7:	0f 84 4e 02 00 00                               	je     66764b <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2d53>
  6673fd:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667404:	48 05 a8 03 00 00                               	add    rax,0x3a8
  66740a:	48 89 c7                                        	mov    rdi,rax
  66740d:	e8 42 61 10 00                                  	call   76d554 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x3d980>
  667412:	89 45 ac                                        	mov    DWORD PTR [rbp-0x54],eax
  667415:	8b 45 ac                                        	mov    eax,DWORD PTR [rbp-0x54]
  667418:	83 e0 02                                        	and    eax,0x2
  66741b:	85 c0                                           	test   eax,eax
  66741d:	0f 84 2f 02 00 00                               	je     667652 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2d5a>
  667423:	8b 45 ac                                        	mov    eax,DWORD PTR [rbp-0x54]
  667426:	83 e0 08                                        	and    eax,0x8
  667429:	85 c0                                           	test   eax,eax
  66742b:	0f 84 21 02 00 00                               	je     667652 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2d5a>
  667431:	8b 45 ac                                        	mov    eax,DWORD PTR [rbp-0x54]
  667434:	83 e0 01                                        	and    eax,0x1
  667437:	84 c0                                           	test   al,al
  667439:	0f 85 13 02 00 00                               	jne    667652 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2d5a>
  66743f:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667446:	48 05 30 11 09 00                               	add    rax,0x91130
  66744c:	48 89 c7                                        	mov    rdi,rax
  66744f:	e8 4e 40 fb ff                                  	call   61b4a2 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x1bf0e>
  667454:	48 89 85 b0 fd ff ff                            	mov    QWORD PTR [rbp-0x250],rax
  66745b:	e9 5d 01 00 00                                  	jmp    6675bd <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2cc5>
  667460:	48 8d 85 b0 fd ff ff                            	lea    rax,[rbp-0x250]
  667467:	48 89 c7                                        	mov    rdi,rax
  66746a:	e8 57 3f fb ff                                  	call   61b3c6 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x1be32>
  66746f:	8b 00                                           	mov    eax,DWORD PTR [rax]
  667471:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  667478:	48 81 c2 a8 03 00 00                            	add    rdx,0x3a8
  66747f:	89 c6                                           	mov    esi,eax
  667481:	48 89 d7                                        	mov    rdi,rdx
  667484:	e8 8d e9 0f 00                                  	call   765e16 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x36242>
  667489:	89 45 b0                                        	mov    DWORD PTR [rbp-0x50],eax
  66748c:	83 7d b0 00                                     	cmp    DWORD PTR [rbp-0x50],0x0
  667490:	0f 84 b8 01 00 00                               	je     66764e <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2d56>
  667496:	8b 45 b0                                        	mov    eax,DWORD PTR [rbp-0x50]
  667499:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  6674a0:	48 63 d0                                        	movsxd rdx,eax
  6674a3:	48 89 d0                                        	mov    rax,rdx
  6674a6:	48 c1 e0 02                                     	shl    rax,0x2
  6674aa:	48 01 d0                                        	add    rax,rdx
  6674ad:	48 c1 e0 02                                     	shl    rax,0x2
  6674b1:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  6674b5:	48 05 40 06 00 00                               	add    rax,0x640
  6674bb:	8b 40 10                                        	mov    eax,DWORD PTR [rax+0x10]
  6674be:	89 45 b4                                        	mov    DWORD PTR [rbp-0x4c],eax
  6674c1:	48 8b 05 00 70 82 01                            	mov    rax,QWORD PTR [rip+0x1827000]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6674c8:	48 8b 80 f8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9f8]
  6674cf:	8b 55 b4                                        	mov    edx,DWORD PTR [rbp-0x4c]
  6674d2:	89 d6                                           	mov    esi,edx
  6674d4:	48 89 c7                                        	mov    rdi,rax
  6674d7:	e8 a4 c9 e8 ff                                  	call   4f3e80 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xada>
  6674dc:	48 89 45 b8                                     	mov    QWORD PTR [rbp-0x48],rax
  6674e0:	48 83 7d b8 00                                  	cmp    QWORD PTR [rbp-0x48],0x0
  6674e5:	0f 84 a2 00 00 00                               	je     66758d <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2c95>
  6674eb:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  6674ef:	48 89 c7                                        	mov    rdi,rax
  6674f2:	e8 c7 5a 0e 00                                  	call   74cfbe <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d3ea>
  6674f7:	41 89 c4                                        	mov    r12d,eax
  6674fa:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  6674fe:	48 89 c7                                        	mov    rdi,rax
  667501:	e8 80 5a 0e 00                                  	call   74cf86 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d3b2>
  667506:	89 c3                                           	mov    ebx,eax
  667508:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  66750c:	48 89 c7                                        	mov    rdi,rax
  66750f:	e8 3c 5a 0e 00                                  	call   74cf50 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d37c>
  667514:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  66751b:	8b 8a 4c 11 09 00                               	mov    ecx,DWORD PTR [rdx+0x9114c]
  667521:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  667528:	8b 92 48 11 09 00                               	mov    edx,DWORD PTR [rdx+0x91148]
  66752e:	48 8b b5 d0 fd ff ff                            	mov    rsi,QWORD PTR [rbp-0x230]
  667535:	44 89 64 24 20                                  	mov    DWORD PTR [rsp+0x20],r12d
  66753a:	89 5c 24 18                                     	mov    DWORD PTR [rsp+0x18],ebx
  66753e:	89 44 24 10                                     	mov    DWORD PTR [rsp+0x10],eax
  667542:	8b 45 b4                                        	mov    eax,DWORD PTR [rbp-0x4c]
  667545:	89 44 24 08                                     	mov    DWORD PTR [rsp+0x8],eax
  667549:	89 0c 24                                        	mov    DWORD PTR [rsp],ecx
  66754c:	4c 8d 0d 8e 3a d4 00                            	lea    r9,[rip+0xd43a8e]        # 13aafe1 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47ae1>
  667553:	41 b8 01 00 00 00                               	mov    r8d,0x1
  667559:	48 8d 0d 87 3a d4 00                            	lea    rcx,[rip+0xd43a87]        # 13aafe7 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47ae7>
  667560:	48 8b 05 81 54 82 01                            	mov    rax,QWORD PTR [rip+0x1825481]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  667567:	48 89 c7                                        	mov    rdi,rax
  66756a:	b8 00 00 00 00                                  	mov    eax,0x0
  66756f:	e8 c6 ac e4 ff                                  	call   4b223a <Decrypt@@Base+0x4a6b>
  667574:	85 c0                                           	test   eax,eax
  667576:	74 15                                           	je     66758d <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2c95>
  667578:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  66757c:	8b 80 10 11 00 00                               	mov    eax,DWORD PTR [rax+0x1110]
  667582:	85 c0                                           	test   eax,eax
  667584:	75 07                                           	jne    66758d <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2c95>
  667586:	b8 01 00 00 00                                  	mov    eax,0x1
  66758b:	eb 05                                           	jmp    667592 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2c9a>
  66758d:	b8 00 00 00 00                                  	mov    eax,0x0
  667592:	84 c0                                           	test   al,al
  667594:	0f 85 b7 00 00 00                               	jne    667651 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2d59>
  66759a:	48 8d 85 b0 fd ff ff                            	lea    rax,[rbp-0x250]
  6675a1:	48 89 c7                                        	mov    rdi,rax
  6675a4:	e8 1d 3e fb ff                                  	call   61b3c6 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x1be32>
  6675a9:	8b 55 b4                                        	mov    edx,DWORD PTR [rbp-0x4c]
  6675ac:	89 10                                           	mov    DWORD PTR [rax],edx
  6675ae:	48 8d 85 b0 fd ff ff                            	lea    rax,[rbp-0x250]
  6675b5:	48 89 c7                                        	mov    rdi,rax
  6675b8:	e8 b5 b5 00 00                                  	call   672b72 <_ZN16KProtocolProcess14C2S_ActiveCodeEiPhi@@Base+0x64ae>
  6675bd:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  6675c4:	48 05 30 11 09 00                               	add    rax,0x91130
  6675ca:	48 89 c7                                        	mov    rdi,rax
  6675cd:	e8 d0 19 fb ff                                  	call   618fa2 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x19a0e>
  6675d2:	48 89 85 c0 fd ff ff                            	mov    QWORD PTR [rbp-0x240],rax
  6675d9:	48 8d 95 c0 fd ff ff                            	lea    rdx,[rbp-0x240]
  6675e0:	48 8d 85 b0 fd ff ff                            	lea    rax,[rbp-0x250]
  6675e7:	48 89 d6                                        	mov    rsi,rdx
  6675ea:	48 89 c7                                        	mov    rdi,rax
  6675ed:	e8 43 b5 00 00                                  	call   672b35 <_ZN16KProtocolProcess14C2S_ActiveCodeEiPhi@@Base+0x6471>
  6675f2:	84 c0                                           	test   al,al
  6675f4:	0f 85 66 fe ff ff                               	jne    667460 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2b68>
  6675fa:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667601:	8b 88 4c 11 09 00                               	mov    ecx,DWORD PTR [rax+0x9114c]
  667607:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  66760e:	8b 90 48 11 09 00                               	mov    edx,DWORD PTR [rax+0x91148]
  667614:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  66761b:	89 0c 24                                        	mov    DWORD PTR [rsp],ecx
  66761e:	4c 8d 0d be 32 d4 00                            	lea    r9,[rip+0xd432be]        # 13aa8e3 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x473e3>
  667625:	41 b8 01 00 00 00                               	mov    r8d,0x1
  66762b:	48 8d 0d c2 39 d4 00                            	lea    rcx,[rip+0xd439c2]        # 13aaff4 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47af4>
  667632:	48 89 c6                                        	mov    rsi,rax
  667635:	48 8b 05 ac 53 82 01                            	mov    rax,QWORD PTR [rip+0x18253ac]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  66763c:	48 89 c7                                        	mov    rdi,rax
  66763f:	b8 00 00 00 00                                  	mov    eax,0x0
  667644:	e8 f1 ab e4 ff                                  	call   4b223a <Decrypt@@Base+0x4a6b>
  667649:	eb 07                                           	jmp    667652 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2d5a>
  66764b:	90                                              	nop
  66764c:	eb 04                                           	jmp    667652 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2d5a>
  66764e:	90                                              	nop
  66764f:	eb 01                                           	jmp    667652 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x2d5a>
  667651:	90                                              	nop
  667652:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667659:	48 05 30 11 09 00                               	add    rax,0x91130
  66765f:	48 89 c7                                        	mov    rdi,rax
  667662:	e8 f3 d0 e8 ff                                  	call   4f475a <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x13b4>
  667667:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  66766e:	c7 80 48 11 09 00 00 00 00 00                   	mov    DWORD PTR [rax+0x91148],0x0
  667678:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  66767f:	c7 80 4c 11 09 00 00 00 00 00                   	mov    DWORD PTR [rax+0x9114c],0x0
  667689:	e9 a1 0a 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66768e:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667695:	48 05 30 11 09 00                               	add    rax,0x91130
  66769b:	48 89 c7                                        	mov    rdi,rax
  66769e:	e8 db f6 e8 ff                                  	call   4f6d7e <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x39d8>
  6676a3:	48 83 f8 1d                                     	cmp    rax,0x1d
  6676a7:	0f 97 c0                                        	seta   al
  6676aa:	84 c0                                           	test   al,al
  6676ac:	0f 85 4c 0a 00 00                               	jne    6680fe <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3806>
  6676b2:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6676b9:	48 8d 50 02                                     	lea    rdx,[rax+0x2]
  6676bd:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  6676c4:	48 05 30 11 09 00                               	add    rax,0x91130
  6676ca:	48 89 d6                                        	mov    rsi,rdx
  6676cd:	48 89 c7                                        	mov    rdi,rax
  6676d0:	e8 9b ff fa ff                                  	call   617670 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x180dc>
  6676d5:	e9 55 0a 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6676da:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6676e1:	8b 50 02                                        	mov    edx,DWORD PTR [rax+0x2]
  6676e4:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  6676eb:	48 89 c6                                        	mov    rsi,rax
  6676ee:	48 8b 05 d3 6d 82 01                            	mov    rax,QWORD PTR [rip+0x1826dd3]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6676f5:	48 8d b8 c8 e8 12 00                            	lea    rdi,[rax+0x12e8c8]
  6676fc:	e8 f9 3c 49 00                                  	call   afb3fa <_ZN19KGestConventionRankD1Ev@@Base+0xbc6>
  667701:	e9 29 0a 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667706:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  66770d:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667710:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  667717:	48 81 c2 88 0e 09 00                            	add    rdx,0x90e88
  66771e:	89 c6                                           	mov    esi,eax
  667720:	48 89 d7                                        	mov    rdi,rdx
  667723:	e8 e8 2c e8 ff                                  	call   4ea410 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x158e>
  667728:	e9 02 0a 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66772d:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667734:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667737:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  66773e:	48 81 c2 88 0e 09 00                            	add    rdx,0x90e88
  667745:	89 c6                                           	mov    esi,eax
  667747:	48 89 d7                                        	mov    rdi,rdx
  66774a:	e8 3d 2e e8 ff                                  	call   4ea58c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x170a>
  66774f:	e9 db 09 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667754:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  66775b:	ba 00 00 00 00                                  	mov    edx,0x0
  667760:	48 89 c6                                        	mov    rsi,rax
  667763:	48 8b 05 06 3d 82 01                            	mov    rax,QWORD PTR [rip+0x1823d06]        # 1e8b470 <g_kTmzTongData@@Base-0x1b63370>
  66776a:	48 89 c7                                        	mov    rdi,rax
  66776d:	e8 5e b1 4f 00                                  	call   b628d0 <_ZN12KTmzTongDataD1Ev@@Base+0x626>
  667772:	e9 b8 09 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667777:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  66777e:	ba 00 00 00 00                                  	mov    edx,0x0
  667783:	48 89 c6                                        	mov    rsi,rax
  667786:	48 8b 05 9b 25 82 01                            	mov    rax,QWORD PTR [rip+0x182259b]        # 1e89d28 <g_kTmzTongRankData@@Base-0x1b85338>
  66778d:	48 89 c7                                        	mov    rdi,rax
  667790:	e8 4b 2b 50 00                                  	call   b6a2e0 <_ZN16KTmzTongRankDataD1Ev@@Base+0x4d6>
  667795:	e9 95 09 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66779a:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6677a1:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  6677a4:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  6677ab:	48 81 c2 58 11 09 00                            	add    rdx,0x91158
  6677b2:	89 c6                                           	mov    esi,eax
  6677b4:	48 89 d7                                        	mov    rdi,rdx
  6677b7:	e8 b4 57 52 00                                  	call   b8cf70 <_ZN7KPetCfgD1Ev@@Base+0xae20>
  6677bc:	e9 6e 09 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6677c1:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6677c8:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  6677cb:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  6677d2:	48 81 c2 58 11 09 00                            	add    rdx,0x91158
  6677d9:	89 c6                                           	mov    esi,eax
  6677db:	48 89 d7                                        	mov    rdi,rdx
  6677de:	e8 a3 5c 52 00                                  	call   b8d486 <_ZN7KPetCfgD1Ev@@Base+0xb336>
  6677e3:	e9 47 09 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6677e8:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6677ef:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  6677f2:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  6677f9:	48 81 c2 58 11 09 00                            	add    rdx,0x91158
  667800:	89 c6                                           	mov    esi,eax
  667802:	48 89 d7                                        	mov    rdi,rdx
  667805:	e8 12 67 52 00                                  	call   b8df1c <_ZN7KPetCfgD1Ev@@Base+0xbdcc>
  66780a:	e9 20 09 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66780f:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667816:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667819:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  667820:	48 81 c2 58 11 09 00                            	add    rdx,0x91158
  667827:	89 c6                                           	mov    esi,eax
  667829:	48 89 d7                                        	mov    rdi,rdx
  66782c:	e8 67 69 52 00                                  	call   b8e198 <_ZN7KPetCfgD1Ev@@Base+0xc048>
  667831:	e9 f9 08 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667836:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  66783d:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667840:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  667847:	48 81 c2 58 11 09 00                            	add    rdx,0x91158
  66784e:	89 c6                                           	mov    esi,eax
  667850:	48 89 d7                                        	mov    rdi,rdx
  667853:	e8 d0 69 52 00                                  	call   b8e228 <_ZN7KPetCfgD1Ev@@Base+0xc0d8>
  667858:	e9 d2 08 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66785d:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667864:	48 05 58 11 09 00                               	add    rax,0x91158
  66786a:	48 89 c7                                        	mov    rdi,rax
  66786d:	e8 0c 41 52 00                                  	call   b8b97e <_ZN7KPetCfgD1Ev@@Base+0x982e>
  667872:	e9 b8 08 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667877:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  66787e:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667881:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  667888:	48 8d 8a 68 11 09 00                            	lea    rcx,[rdx+0x91168]
  66788f:	ba 00 00 00 00                                  	mov    edx,0x0
  667894:	89 c6                                           	mov    esi,eax
  667896:	48 89 cf                                        	mov    rdi,rcx
  667899:	e8 aa fa 52 00                                  	call   b97348 <_ZN7KPetCfgD1Ev@@Base+0x151f8>
  66789e:	e9 8c 08 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6678a3:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6678aa:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  6678ad:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  6678b4:	48 81 c2 68 11 09 00                            	add    rdx,0x91168
  6678bb:	89 c6                                           	mov    esi,eax
  6678bd:	48 89 d7                                        	mov    rdi,rdx
  6678c0:	e8 dd 14 53 00                                  	call   b98da2 <_ZN7KPetCfgD1Ev@@Base+0x16c52>
  6678c5:	e9 65 08 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6678ca:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  6678d1:	48 05 68 11 09 00                               	add    rax,0x91168
  6678d7:	48 89 c7                                        	mov    rdi,rax
  6678da:	e8 bf 18 53 00                                  	call   b9919e <_ZN7KPetCfgD1Ev@@Base+0x1704e>
  6678df:	e9 4b 08 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6678e4:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6678eb:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  6678ee:	89 c3                                           	mov    ebx,eax
  6678f0:	e8 a7 a7 54 00                                  	call   bb209c <_ZN13KSystemSwitchD1Ev@@Base+0x6368>
  6678f5:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  6678fc:	89 da                                           	mov    edx,ebx
  6678fe:	48 89 ce                                        	mov    rsi,rcx
  667901:	48 89 c7                                        	mov    rdi,rax
  667904:	e8 dd ad 54 00                                  	call   bb26e6 <_ZN17KCommonEnhanceMgrD1Ev@@Base+0x584>
  667909:	e9 21 08 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66790e:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667915:	8b 58 02                                        	mov    ebx,DWORD PTR [rax+0x2]
  667918:	e8 7f a7 54 00                                  	call   bb209c <_ZN13KSystemSwitchD1Ev@@Base+0x6368>
  66791d:	89 de                                           	mov    esi,ebx
  66791f:	48 89 c7                                        	mov    rdi,rax
  667922:	e8 5d ad 54 00                                  	call   bb2684 <_ZN17KCommonEnhanceMgrD1Ev@@Base+0x522>
  667927:	48 89 45 c0                                     	mov    QWORD PTR [rbp-0x40],rax
  66792b:	48 83 7d c0 00                                  	cmp    QWORD PTR [rbp-0x40],0x0
  667930:	74 2b                                           	je     66795d <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3065>
  667932:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  667936:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  667939:	48 83 c0 20                                     	add    rax,0x20
  66793d:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  667940:	48 8b 9d d0 fd ff ff                            	mov    rbx,QWORD PTR [rbp-0x230]
  667947:	48 8b 4d c0                                     	mov    rcx,QWORD PTR [rbp-0x40]
  66794b:	ba 00 00 00 00                                  	mov    edx,0x0
  667950:	48 89 de                                        	mov    rsi,rbx
  667953:	48 89 cf                                        	mov    rdi,rcx
  667956:	ff d0                                           	call   rax
  667958:	e9 d2 07 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66795d:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667964:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667967:	89 c2                                           	mov    edx,eax
  667969:	48 8d 35 88 2f d4 00                            	lea    rsi,[rip+0xd42f88]        # 13aa8f8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x473f8>
  667970:	bf 03 00 00 00                                  	mov    edi,0x3
  667975:	b8 00 00 00 00                                  	mov    eax,0x0
  66797a:	e8 1d 89 8f 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  66797f:	e9 ab 07 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667984:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  66798b:	8b 50 02                                        	mov    edx,DWORD PTR [rax+0x2]
  66798e:	8b 85 a4 f7 ff ff                               	mov    eax,DWORD PTR [rbp-0x85c]
  667994:	89 c6                                           	mov    esi,eax
  667996:	48 8b 05 2b 6b 82 01                            	mov    rax,QWORD PTR [rip+0x1826b2b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  66799d:	48 8d b8 a8 e9 12 00                            	lea    rdi,[rax+0x12e9a8]
  6679a4:	e8 e9 ee 55 00                                  	call   bc6892 <_ZN19KPlayerRegularClearD1Ev@@Base+0xe11a>
  6679a9:	e9 81 07 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6679ae:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6679b5:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  6679b8:	85 c0                                           	test   eax,eax
  6679ba:	74 07                                           	je     6679c3 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x30cb>
  6679bc:	b8 01 00 00 00                                  	mov    eax,0x1
  6679c1:	eb 05                                           	jmp    6679c8 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x30d0>
  6679c3:	b8 00 00 00 00                                  	mov    eax,0x0
  6679c8:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  6679cf:	89 c6                                           	mov    esi,eax
  6679d1:	48 89 d7                                        	mov    rdi,rdx
  6679d4:	e8 c3 02 e8 ff                                  	call   4e7c9c <_ZN12KNpcTemplateD1Ev@@Base+0xf4f2>
  6679d9:	e9 51 07 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6679de:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  6679e5:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  6679e8:	89 c3                                           	mov    ebx,eax
  6679ea:	e8 41 fd 60 00                                  	call   c77730 <_ZN13KEnergySystemD1Ev@@Base+0x34>
  6679ef:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  6679f6:	89 da                                           	mov    edx,ebx
  6679f8:	48 89 ce                                        	mov    rsi,rcx
  6679fb:	48 89 c7                                        	mov    rdi,rax
  6679fe:	e8 33 05 61 00                                  	call   c77f36 <_ZN15KEquipEvolutionD1Ev@@Base+0x75a>
  667a03:	e9 27 07 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667a08:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667a0f:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667a12:	89 c3                                           	mov    ebx,eax
  667a14:	e8 17 fd 60 00                                  	call   c77730 <_ZN13KEnergySystemD1Ev@@Base+0x34>
  667a19:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  667a20:	89 da                                           	mov    edx,ebx
  667a22:	48 89 ce                                        	mov    rsi,rcx
  667a25:	48 89 c7                                        	mov    rdi,rax
  667a28:	e8 5d 07 61 00                                  	call   c7818a <_ZN15KEquipEvolutionD1Ev@@Base+0x9ae>
  667a2d:	e9 fd 06 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667a32:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667a39:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667a3c:	89 c3                                           	mov    ebx,eax
  667a3e:	e8 ed fc 60 00                                  	call   c77730 <_ZN13KEnergySystemD1Ev@@Base+0x34>
  667a43:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  667a4a:	89 da                                           	mov    edx,ebx
  667a4c:	48 89 ce                                        	mov    rsi,rcx
  667a4f:	48 89 c7                                        	mov    rdi,rax
  667a52:	e8 db 0c 61 00                                  	call   c78732 <_ZN15KEquipEvolutionD1Ev@@Base+0xf56>
  667a57:	e9 d3 06 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667a5c:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667a63:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667a66:	89 c3                                           	mov    ebx,eax
  667a68:	e8 4f 9f 68 00                                  	call   cf19bc <_ZN15KXvXRankManagerD1Ev@@Base+0x42>
  667a6d:	89 de                                           	mov    esi,ebx
  667a6f:	48 89 c7                                        	mov    rdi,rax
  667a72:	e8 0d a4 68 00                                  	call   cf1e84 <_ZN15KXvXRankManagerD1Ev@@Base+0x50a>
  667a77:	48 89 45 c8                                     	mov    QWORD PTR [rbp-0x38],rax
  667a7b:	48 83 7d c8 00                                  	cmp    QWORD PTR [rbp-0x38],0x0
  667a80:	0f 84 7b 06 00 00                               	je     668101 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3809>
  667a86:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  667a8d:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  667a91:	ba 00 00 00 00                                  	mov    edx,0x0
  667a96:	48 89 ce                                        	mov    rsi,rcx
  667a99:	48 89 c7                                        	mov    rdi,rax
  667a9c:	e8 69 39 68 00                                  	call   ceb40a <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x4b51c>
  667aa1:	e9 89 06 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667aa6:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667aad:	48 05 28 5f 00 00                               	add    rax,0x5f28
  667ab3:	48 89 c7                                        	mov    rdi,rax
  667ab6:	e8 8b 3a ed ff                                  	call   53b546 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c78>
  667abb:	48 89 45 d0                                     	mov    QWORD PTR [rbp-0x30],rax
  667abf:	48 83 7d d0 00                                  	cmp    QWORD PTR [rbp-0x30],0x0
  667ac4:	0f 84 3a 06 00 00                               	je     668104 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x380c>
  667aca:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  667ad1:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  667ad5:	48 89 d6                                        	mov    rsi,rdx
  667ad8:	48 89 c7                                        	mov    rdi,rax
  667adb:	e8 28 6c ee ff                                  	call   54e708 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1ce3a>
  667ae0:	e9 4a 06 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667ae5:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667aec:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667aef:	85 c0                                           	test   eax,eax
  667af1:	0f 85 10 06 00 00                               	jne    668107 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x380f>
  667af7:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667afe:	48 05 50 2a 09 00                               	add    rax,0x92a50
  667b04:	48 89 c7                                        	mov    rdi,rax
  667b07:	e8 54 46 6a 00                                  	call   d0c160 <_ZN13KSystemNoticeD1Ev@@Base+0x90ee>
  667b0c:	e9 1e 06 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667b11:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667b18:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667b1b:	85 c0                                           	test   eax,eax
  667b1d:	0f 85 e7 05 00 00                               	jne    66810a <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3812>
  667b23:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667b2a:	48 05 50 2a 09 00                               	add    rax,0x92a50
  667b30:	48 89 c7                                        	mov    rdi,rax
  667b33:	e8 4e 46 6a 00                                  	call   d0c186 <_ZN13KSystemNoticeD1Ev@@Base+0x9114>
  667b38:	e9 f2 05 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667b3d:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667b44:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667b47:	85 c0                                           	test   eax,eax
  667b49:	0f 85 be 05 00 00                               	jne    66810d <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3815>
  667b4f:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667b56:	48 05 50 2a 09 00                               	add    rax,0x92a50
  667b5c:	48 89 c7                                        	mov    rdi,rax
  667b5f:	e8 d2 45 6a 00                                  	call   d0c136 <_ZN13KSystemNoticeD1Ev@@Base+0x90c4>
  667b64:	e9 c6 05 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667b69:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667b70:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667b73:	85 c0                                           	test   eax,eax
  667b75:	0f 85 95 05 00 00                               	jne    668110 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3818>
  667b7b:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667b82:	48 05 50 2a 09 00                               	add    rax,0x92a50
  667b88:	48 89 c7                                        	mov    rdi,rax
  667b8b:	e8 98 46 6a 00                                  	call   d0c228 <_ZN13KSystemNoticeD1Ev@@Base+0x91b6>
  667b90:	e9 9a 05 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667b95:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667b9c:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667b9f:	85 c0                                           	test   eax,eax
  667ba1:	0f 85 6c 05 00 00                               	jne    668113 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x381b>
  667ba7:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667bae:	48 05 50 2a 09 00                               	add    rax,0x92a50
  667bb4:	48 89 c7                                        	mov    rdi,rax
  667bb7:	e8 48 48 6a 00                                  	call   d0c404 <_ZN13KSystemNoticeD1Ev@@Base+0x9392>
  667bbc:	e9 6e 05 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667bc1:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667bc8:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667bcb:	85 c0                                           	test   eax,eax
  667bcd:	0f 85 43 05 00 00                               	jne    668116 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x381e>
  667bd3:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667bda:	48 05 50 2a 09 00                               	add    rax,0x92a50
  667be0:	48 89 c7                                        	mov    rdi,rax
  667be3:	e8 62 4f 6a 00                                  	call   d0cb4a <_ZN13KSystemNoticeD1Ev@@Base+0x9ad8>
  667be8:	e9 42 05 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667bed:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667bf4:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667bf7:	85 c0                                           	test   eax,eax
  667bf9:	0f 85 1a 05 00 00                               	jne    668119 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3821>
  667bff:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667c06:	48 05 50 2a 09 00                               	add    rax,0x92a50
  667c0c:	48 89 c7                                        	mov    rdi,rax
  667c0f:	e8 06 4a 6a 00                                  	call   d0c61a <_ZN13KSystemNoticeD1Ev@@Base+0x95a8>
  667c14:	e9 16 05 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667c19:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667c20:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667c23:	85 c0                                           	test   eax,eax
  667c25:	0f 85 f1 04 00 00                               	jne    66811c <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3824>
  667c2b:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667c32:	48 05 50 2a 09 00                               	add    rax,0x92a50
  667c38:	48 89 c7                                        	mov    rdi,rax
  667c3b:	e8 4a 4b 6a 00                                  	call   d0c78a <_ZN13KSystemNoticeD1Ev@@Base+0x9718>
  667c40:	e9 ea 04 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667c45:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667c4c:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667c4f:	85 c0                                           	test   eax,eax
  667c51:	0f 85 c8 04 00 00                               	jne    66811f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3827>
  667c57:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667c5e:	48 05 50 2a 09 00                               	add    rax,0x92a50
  667c64:	48 89 c7                                        	mov    rdi,rax
  667c67:	e8 00 4c 6a 00                                  	call   d0c86c <_ZN13KSystemNoticeD1Ev@@Base+0x97fa>
  667c6c:	e9 be 04 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667c71:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667c78:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667c7b:	85 c0                                           	test   eax,eax
  667c7d:	0f 85 9f 04 00 00                               	jne    668122 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x382a>
  667c83:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667c8a:	48 05 50 2a 09 00                               	add    rax,0x92a50
  667c90:	48 89 c7                                        	mov    rdi,rax
  667c93:	e8 28 4c 6a 00                                  	call   d0c8c0 <_ZN13KSystemNoticeD1Ev@@Base+0x984e>
  667c98:	e9 92 04 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667c9d:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667ca4:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667ca7:	85 c0                                           	test   eax,eax
  667ca9:	0f 85 76 04 00 00                               	jne    668125 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x382d>
  667caf:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667cb6:	48 05 50 2a 09 00                               	add    rax,0x92a50
  667cbc:	48 89 c7                                        	mov    rdi,rax
  667cbf:	e8 50 4c 6a 00                                  	call   d0c914 <_ZN13KSystemNoticeD1Ev@@Base+0x98a2>
  667cc4:	e9 66 04 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667cc9:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667cd0:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667cd3:	85 c0                                           	test   eax,eax
  667cd5:	0f 85 4d 04 00 00                               	jne    668128 <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3830>
  667cdb:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667ce2:	48 05 50 2a 09 00                               	add    rax,0x92a50
  667ce8:	48 89 c7                                        	mov    rdi,rax
  667ceb:	e8 6a 4c 6a 00                                  	call   d0c95a <_ZN13KSystemNoticeD1Ev@@Base+0x98e8>
  667cf0:	e9 3a 04 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667cf5:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667cfc:	48 05 a8 2a 09 00                               	add    rax,0x92aa8
  667d02:	48 89 c7                                        	mov    rdi,rax
  667d05:	e8 66 37 6b 00                                  	call   d1b470 <_ZN15KLuckyBoxConfigD1Ev@@Base+0x472>
  667d0a:	e9 20 04 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667d0f:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667d16:	48 05 70 2c 09 00                               	add    rax,0x92c70
  667d1c:	48 89 c7                                        	mov    rdi,rax
  667d1f:	e8 02 a9 6b 00                                  	call   d22626 <_ZN13KJbzBoxConfigD1Ev@@Base+0x480>
  667d24:	e9 06 04 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667d29:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667d30:	0f b7 40 04                                     	movzx  eax,WORD PTR [rax+0x4]
  667d34:	0f b7 d0                                        	movzx  edx,ax
  667d37:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667d3e:	0f b7 40 02                                     	movzx  eax,WORD PTR [rax+0x2]
  667d42:	0f b7 c0                                        	movzx  eax,ax
  667d45:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  667d4c:	48 81 c1 a8 2a 09 00                            	add    rcx,0x92aa8
  667d53:	89 c6                                           	mov    esi,eax
  667d55:	48 89 cf                                        	mov    rdi,rcx
  667d58:	e8 cd 37 6b 00                                  	call   d1b52a <_ZN15KLuckyBoxConfigD1Ev@@Base+0x52c>
  667d5d:	e9 cd 03 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667d62:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667d69:	0f b7 40 04                                     	movzx  eax,WORD PTR [rax+0x4]
  667d6d:	0f b7 d0                                        	movzx  edx,ax
  667d70:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667d77:	0f b7 40 02                                     	movzx  eax,WORD PTR [rax+0x2]
  667d7b:	0f b7 c0                                        	movzx  eax,ax
  667d7e:	48 8b 8d d0 fd ff ff                            	mov    rcx,QWORD PTR [rbp-0x230]
  667d85:	48 81 c1 70 2c 09 00                            	add    rcx,0x92c70
  667d8c:	89 c6                                           	mov    esi,eax
  667d8e:	48 89 cf                                        	mov    rdi,rcx
  667d91:	e8 4a a9 6b 00                                  	call   d226e0 <_ZN13KJbzBoxConfigD1Ev@@Base+0x53a>
  667d96:	e9 94 03 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667d9b:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667da2:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667da5:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  667dac:	48 81 c2 38 2e 09 00                            	add    rdx,0x92e38
  667db3:	89 c6                                           	mov    esi,eax
  667db5:	48 89 d7                                        	mov    rdi,rdx
  667db8:	e8 63 86 6c 00                                  	call   d30420 <_ZN19KEquipRecycleConfigD1Ev@@Base+0x1694>
  667dbd:	e9 6d 03 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667dc2:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667dc9:	0f b7 40 04                                     	movzx  eax,WORD PTR [rax+0x4]
  667dcd:	44 0f b7 e8                                     	movzx  r13d,ax
  667dd1:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667dd8:	0f b7 40 02                                     	movzx  eax,WORD PTR [rax+0x2]
  667ddc:	44 0f b7 e0                                     	movzx  r12d,ax
  667de0:	e8 47 3e 54 00                                  	call   babc2c <_ZN12KMeridianCfgD1Ev@@Base+0xca46>
  667de5:	48 8b 9d d0 fd ff ff                            	mov    rbx,QWORD PTR [rbp-0x230]
  667dec:	44 89 e9                                        	mov    ecx,r13d
  667def:	44 89 e2                                        	mov    edx,r12d
  667df2:	48 89 de                                        	mov    rsi,rbx
  667df5:	48 89 c7                                        	mov    rdi,rax
  667df8:	e8 25 41 54 00                                  	call   babf22 <_ZN13KSystemSwitchD1Ev@@Base+0x1ee>
  667dfd:	e9 2d 03 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667e02:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667e09:	8b 58 02                                        	mov    ebx,DWORD PTR [rax+0x2]
  667e0c:	48 8d 3d f5 31 d4 00                            	lea    rdi,[rip+0xd431f5]        # 13ab008 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47b08>
  667e13:	e8 f3 e9 8e 00                                  	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  667e18:	89 c2                                           	mov    edx,eax
  667e1a:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667e21:	89 1c 24                                        	mov    DWORD PTR [rsp],ebx
  667e24:	4c 8d 0d b8 2a d4 00                            	lea    r9,[rip+0xd42ab8]        # 13aa8e3 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x473e3>
  667e2b:	41 b8 01 00 00 00                               	mov    r8d,0x1
  667e31:	48 8d 0d f5 31 d4 00                            	lea    rcx,[rip+0xd431f5]        # 13ab02d <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47b2d>
  667e38:	48 89 c6                                        	mov    rsi,rax
  667e3b:	48 8b 05 a6 4b 82 01                            	mov    rax,QWORD PTR [rip+0x1824ba6]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  667e42:	48 89 c7                                        	mov    rdi,rax
  667e45:	b8 00 00 00 00                                  	mov    eax,0x0
  667e4a:	e8 eb a3 e4 ff                                  	call   4b223a <Decrypt@@Base+0x4a6b>
  667e4f:	e9 db 02 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667e54:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667e5b:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667e5e:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  667e65:	48 81 c2 58 11 09 00                            	add    rdx,0x91158
  667e6c:	89 c6                                           	mov    esi,eax
  667e6e:	48 89 d7                                        	mov    rdi,rdx
  667e71:	e8 46 7d 52 00                                  	call   b8fbbc <_ZN7KPetCfgD1Ev@@Base+0xda6c>
  667e76:	e9 b4 02 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667e7b:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667e82:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667e85:	89 c3                                           	mov    ebx,eax
  667e87:	e8 08 26 e5 ff                                  	call   4ba494 <Decrypt@@Base+0xccc5>
  667e8c:	89 de                                           	mov    esi,ebx
  667e8e:	48 89 c7                                        	mov    rdi,rax
  667e91:	e8 b4 e6 73 00                                  	call   da654a <_ZN4KMisD1Ev@@Base+0x2dd78>
  667e96:	48 89 45 d8                                     	mov    QWORD PTR [rbp-0x28],rax
  667e9a:	48 83 7d d8 00                                  	cmp    QWORD PTR [rbp-0x28],0x0
  667e9f:	0f 84 86 02 00 00                               	je     66812b <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3833>
  667ea5:	48 8b 95 d0 fd ff ff                            	mov    rdx,QWORD PTR [rbp-0x230]
  667eac:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  667eb0:	48 89 d6                                        	mov    rsi,rdx
  667eb3:	48 89 c7                                        	mov    rdi,rax
  667eb6:	e8 bd 49 74 00                                  	call   dac878 <_ZN4KMisD1Ev@@Base+0x340a6>
  667ebb:	e9 6f 02 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667ec0:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667ec7:	48 8b 80 80 01 00 00                            	mov    rax,QWORD PTR [rax+0x180]
  667ece:	48 85 c0                                        	test   rax,rax
  667ed1:	0f 84 57 02 00 00                               	je     66812e <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3836>
  667ed7:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667ede:	48 8d 90 b8 10 09 00                            	lea    rdx,[rax+0x910b8]
  667ee5:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667eec:	48 89 c6                                        	mov    rsi,rax
  667eef:	48 89 d7                                        	mov    rdi,rdx
  667ef2:	e8 13 5d 13 00                                  	call   79dc0a <_ZN13KItemTemplateD1Ev@@Base+0x13c20>
  667ef7:	e9 33 02 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667efc:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667f03:	ba 03 00 00 00                                  	mov    edx,0x3
  667f08:	48 8d 35 27 31 d4 00                            	lea    rsi,[rip+0xd43127]        # 13ab036 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47b36>
  667f0f:	48 89 c7                                        	mov    rdi,rax
  667f12:	e8 09 fb e7 ff                                  	call   4e7a20 <_ZN12KNpcTemplateD1Ev@@Base+0xf276>
  667f17:	e9 13 02 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667f1c:	48 8d 3d f5 29 d4 00                            	lea    rdi,[rip+0xd429f5]        # 13aa918 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47418>
  667f23:	e8 e3 e8 8e 00                                  	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  667f28:	89 c2                                           	mov    edx,eax
  667f2a:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667f31:	41 b9 00 00 00 00                               	mov    r9d,0x0
  667f37:	41 b8 00 00 00 00                               	mov    r8d,0x0
  667f3d:	48 8d 0d 0b 31 d4 00                            	lea    rcx,[rip+0xd4310b]        # 13ab04f <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47b4f>
  667f44:	48 89 c6                                        	mov    rsi,rax
  667f47:	48 8b 05 9a 4a 82 01                            	mov    rax,QWORD PTR [rip+0x1824a9a]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  667f4e:	48 89 c7                                        	mov    rdi,rax
  667f51:	e8 58 9e e4 ff                                  	call   4b1dae <Decrypt@@Base+0x45df>
  667f56:	e9 d4 01 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667f5b:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667f62:	8b 40 02                                        	mov    eax,DWORD PTR [rax+0x2]
  667f65:	89 c3                                           	mov    ebx,eax
  667f67:	48 8d 3d fa 30 d4 00                            	lea    rdi,[rip+0xd430fa]        # 13ab068 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47b68>
  667f6e:	e8 98 e8 8e 00                                  	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  667f73:	89 c2                                           	mov    edx,eax
  667f75:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667f7c:	89 1c 24                                        	mov    DWORD PTR [rsp],ebx
  667f7f:	4c 8d 0d 5d 29 d4 00                            	lea    r9,[rip+0xd4295d]        # 13aa8e3 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x473e3>
  667f86:	41 b8 00 00 00 00                               	mov    r8d,0x0
  667f8c:	48 8d 0d f8 30 d4 00                            	lea    rcx,[rip+0xd430f8]        # 13ab08b <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47b8b>
  667f93:	48 89 c6                                        	mov    rsi,rax
  667f96:	48 8b 05 4b 4a 82 01                            	mov    rax,QWORD PTR [rip+0x1824a4b]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  667f9d:	48 89 c7                                        	mov    rdi,rax
  667fa0:	b8 00 00 00 00                                  	mov    eax,0x0
  667fa5:	e8 90 a2 e4 ff                                  	call   4b223a <Decrypt@@Base+0x4a6b>
  667faa:	e9 80 01 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667faf:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667fb6:	8b 48 02                                        	mov    ecx,DWORD PTR [rax+0x2]
  667fb9:	48 8b 85 c8 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x238]
  667fc0:	0f b6 40 01                                     	movzx  eax,BYTE PTR [rax+0x1]
  667fc4:	0f b6 d0                                        	movzx  edx,al
  667fc7:	48 8b 85 d0 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x230]
  667fce:	48 05 80 03 00 00                               	add    rax,0x380
  667fd4:	41 89 c9                                        	mov    r9d,ecx
  667fd7:	41 89 d0                                        	mov    r8d,edx
  667fda:	48 89 c1                                        	mov    rcx,rax
  667fdd:	48 8d 15 8c 4f d4 00                            	lea    rdx,[rip+0xd44f8c]        # 13acf70 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x49a70>
  667fe4:	48 8d 35 ad 30 d4 00                            	lea    rsi,[rip+0xd430ad]        # 13ab098 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x47b98>
  667feb:	bf 03 00 00 01                                  	mov    edi,0x1000003
  667ff0:	b8 00 00 00 00                                  	mov    eax,0x0
  667ff5:	e8 a2 82 8f 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  667ffa:	e9 30 01 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  667fff:	90                                              	nop
  668000:	e9 2a 01 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668005:	90                                              	nop
  668006:	e9 24 01 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66800b:	90                                              	nop
  66800c:	e9 1e 01 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668011:	90                                              	nop
  668012:	e9 18 01 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668017:	90                                              	nop
  668018:	e9 12 01 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66801d:	90                                              	nop
  66801e:	e9 0c 01 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668023:	90                                              	nop
  668024:	e9 06 01 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668029:	90                                              	nop
  66802a:	e9 00 01 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66802f:	90                                              	nop
  668030:	e9 fa 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668035:	90                                              	nop
  668036:	e9 f4 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66803b:	90                                              	nop
  66803c:	e9 ee 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668041:	90                                              	nop
  668042:	e9 e8 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668047:	90                                              	nop
  668048:	e9 e2 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66804d:	90                                              	nop
  66804e:	e9 dc 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668053:	90                                              	nop
  668054:	e9 d6 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668059:	90                                              	nop
  66805a:	e9 d0 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66805f:	90                                              	nop
  668060:	e9 ca 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668065:	90                                              	nop
  668066:	e9 c4 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66806b:	90                                              	nop
  66806c:	e9 be 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668071:	90                                              	nop
  668072:	e9 b8 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668077:	90                                              	nop
  668078:	e9 b2 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66807d:	90                                              	nop
  66807e:	e9 ac 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668083:	90                                              	nop
  668084:	e9 a6 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668089:	90                                              	nop
  66808a:	e9 a0 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66808f:	90                                              	nop
  668090:	e9 9a 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668095:	90                                              	nop
  668096:	e9 94 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66809b:	90                                              	nop
  66809c:	e9 8e 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680a1:	90                                              	nop
  6680a2:	e9 88 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680a7:	90                                              	nop
  6680a8:	e9 82 00 00 00                                  	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680ad:	90                                              	nop
  6680ae:	eb 7f                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680b0:	90                                              	nop
  6680b1:	eb 7c                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680b3:	90                                              	nop
  6680b4:	eb 79                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680b6:	90                                              	nop
  6680b7:	eb 76                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680b9:	90                                              	nop
  6680ba:	eb 73                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680bc:	90                                              	nop
  6680bd:	eb 70                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680bf:	90                                              	nop
  6680c0:	eb 6d                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680c2:	90                                              	nop
  6680c3:	eb 6a                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680c5:	90                                              	nop
  6680c6:	eb 67                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680c8:	90                                              	nop
  6680c9:	eb 64                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680cb:	90                                              	nop
  6680cc:	eb 61                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680ce:	90                                              	nop
  6680cf:	eb 5e                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680d1:	90                                              	nop
  6680d2:	eb 5b                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680d4:	90                                              	nop
  6680d5:	eb 58                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680d7:	90                                              	nop
  6680d8:	eb 55                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680da:	90                                              	nop
  6680db:	eb 52                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680dd:	90                                              	nop
  6680de:	eb 4f                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680e0:	90                                              	nop
  6680e1:	eb 4c                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680e3:	90                                              	nop
  6680e4:	eb 49                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680e6:	90                                              	nop
  6680e7:	eb 46                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680e9:	90                                              	nop
  6680ea:	eb 43                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680ec:	90                                              	nop
  6680ed:	eb 40                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680ef:	90                                              	nop
  6680f0:	eb 3d                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680f2:	90                                              	nop
  6680f3:	eb 3a                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680f5:	90                                              	nop
  6680f6:	eb 37                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680f8:	90                                              	nop
  6680f9:	eb 34                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680fb:	90                                              	nop
  6680fc:	eb 31                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  6680fe:	90                                              	nop
  6680ff:	eb 2e                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668101:	90                                              	nop
  668102:	eb 2b                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668104:	90                                              	nop
  668105:	eb 28                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668107:	90                                              	nop
  668108:	eb 25                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66810a:	90                                              	nop
  66810b:	eb 22                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66810d:	90                                              	nop
  66810e:	eb 1f                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668110:	90                                              	nop
  668111:	eb 1c                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668113:	90                                              	nop
  668114:	eb 19                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668116:	90                                              	nop
  668117:	eb 16                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668119:	90                                              	nop
  66811a:	eb 13                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66811c:	90                                              	nop
  66811d:	eb 10                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66811f:	90                                              	nop
  668120:	eb 0d                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668122:	90                                              	nop
  668123:	eb 0a                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668125:	90                                              	nop
  668126:	eb 07                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  668128:	90                                              	nop
  668129:	eb 04                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66812b:	90                                              	nop
  66812c:	eb 01                                           	jmp    66812f <_ZN16KProtocolProcess10C2S_NotifyEiPhi@@Base+0x3837>
  66812e:	90                                              	nop
  66812f:	48 81 c4 80 08 00 00                            	add    rsp,0x880
  668136:	5b                                              	pop    rbx
  668137:	41 5c                                           	pop    r12
  668139:	41 5d                                           	pop    r13
  66813b:	41 5e                                           	pop    r14
  66813d:	c9                                              	leave
  66813e:	c3                                              	ret
