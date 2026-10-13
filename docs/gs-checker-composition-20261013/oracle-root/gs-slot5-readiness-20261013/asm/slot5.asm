
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000530a04 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base>:
  530a04:	55                                              	push   rbp
  530a05:	48 89 e5                                        	mov    rbp,rsp
  530a08:	48 83 ec 60                                     	sub    rsp,0x60
  530a0c:	48 89 7d a8                                     	mov    QWORD PTR [rbp-0x58],rdi
  530a10:	48 89 75 a0                                     	mov    QWORD PTR [rbp-0x60],rsi
  530a14:	48 c7 45 b8 00 00 00 00                         	mov    QWORD PTR [rbp-0x48],0x0
  530a1c:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  530a20:	48 89 c7                                        	mov    rdi,rax
  530a23:	e8 c6 94 f8 ff                                  	call   4b9eee <Decrypt@@Base+0xc71f>
  530a28:	85 c0                                           	test   eax,eax
  530a2a:	0f 95 c0                                        	setne  al
  530a2d:	84 c0                                           	test   al,al
  530a2f:	74 10                                           	je     530a41 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x3d>
  530a31:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  530a35:	48 89 c7                                        	mov    rdi,rax
  530a38:	e8 57 f1 0c 00                                  	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  530a3d:	48 89 45 b8                                     	mov    QWORD PTR [rbp-0x48],rax
  530a41:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  530a45:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530a4b:	be 92 00 00 00                                  	mov    esi,0x92
  530a50:	48 89 c7                                        	mov    rdi,rax
  530a53:	e8 e2 3d fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530a58:	89 45 c0                                        	mov    DWORD PTR [rbp-0x40],eax
  530a5b:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530a5f:	0f b7 80 06 01 00 00                            	movzx  eax,WORD PTR [rax+0x106]
  530a66:	98                                              	cwde
  530a67:	3b 45 c0                                        	cmp    eax,DWORD PTR [rbp-0x40]
  530a6a:	74 21                                           	je     530a8d <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x89>
  530a6c:	8b 55 c0                                        	mov    edx,DWORD PTR [rbp-0x40]
  530a6f:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530a73:	be 42 00 00 00                                  	mov    esi,0x42
  530a78:	48 89 c7                                        	mov    rdi,rax
  530a7b:	e8 ae 20 00 00                                  	call   532b2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1260>
  530a80:	85 c0                                           	test   eax,eax
  530a82:	0f 94 c0                                        	sete   al
  530a85:	84 c0                                           	test   al,al
  530a87:	0f 85 f6 04 00 00                               	jne    530f83 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x57f>
  530a8d:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  530a91:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530a97:	be a2 00 00 00                                  	mov    esi,0xa2
  530a9c:	48 89 c7                                        	mov    rdi,rax
  530a9f:	e8 96 3d fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530aa4:	89 45 c4                                        	mov    DWORD PTR [rbp-0x3c],eax
  530aa7:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530aab:	0f b7 80 08 01 00 00                            	movzx  eax,WORD PTR [rax+0x108]
  530ab2:	98                                              	cwde
  530ab3:	3b 45 c4                                        	cmp    eax,DWORD PTR [rbp-0x3c]
  530ab6:	74 21                                           	je     530ad9 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0xd5>
  530ab8:	8b 55 c4                                        	mov    edx,DWORD PTR [rbp-0x3c]
  530abb:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530abf:	be 43 00 00 00                                  	mov    esi,0x43
  530ac4:	48 89 c7                                        	mov    rdi,rax
  530ac7:	e8 62 20 00 00                                  	call   532b2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1260>
  530acc:	85 c0                                           	test   eax,eax
  530ace:	0f 94 c0                                        	sete   al
  530ad1:	84 c0                                           	test   al,al
  530ad3:	0f 85 ad 04 00 00                               	jne    530f86 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x582>
  530ad9:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  530add:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530ae3:	be 3c 00 00 00                                  	mov    esi,0x3c
  530ae8:	48 89 c7                                        	mov    rdi,rax
  530aeb:	e8 4a 3d fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530af0:	89 45 c8                                        	mov    DWORD PTR [rbp-0x38],eax
  530af3:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530af7:	8b 80 0c 01 00 00                               	mov    eax,DWORD PTR [rax+0x10c]
  530afd:	3b 45 c8                                        	cmp    eax,DWORD PTR [rbp-0x38]
  530b00:	74 21                                           	je     530b23 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x11f>
  530b02:	8b 55 c8                                        	mov    edx,DWORD PTR [rbp-0x38]
  530b05:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530b09:	be 44 00 00 00                                  	mov    esi,0x44
  530b0e:	48 89 c7                                        	mov    rdi,rax
  530b11:	e8 18 20 00 00                                  	call   532b2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1260>
  530b16:	85 c0                                           	test   eax,eax
  530b18:	0f 94 c0                                        	sete   al
  530b1b:	84 c0                                           	test   al,al
  530b1d:	0f 85 66 04 00 00                               	jne    530f89 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x585>
  530b23:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530b27:	8b 90 14 01 00 00                               	mov    edx,DWORD PTR [rax+0x114]
  530b2d:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  530b31:	8b 80 90 2a 09 00                               	mov    eax,DWORD PTR [rax+0x92a90]
  530b37:	39 c2                                           	cmp    edx,eax
  530b39:	74 28                                           	je     530b63 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x15f>
  530b3b:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  530b3f:	8b 90 90 2a 09 00                               	mov    edx,DWORD PTR [rax+0x92a90]
  530b45:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530b49:	be 47 00 00 00                                  	mov    esi,0x47
  530b4e:	48 89 c7                                        	mov    rdi,rax
  530b51:	e8 d8 1f 00 00                                  	call   532b2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1260>
  530b56:	85 c0                                           	test   eax,eax
  530b58:	0f 94 c0                                        	sete   al
  530b5b:	84 c0                                           	test   al,al
  530b5d:	0f 85 29 04 00 00                               	jne    530f8c <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x588>
  530b63:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  530b67:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530b6d:	be 33 00 00 00                                  	mov    esi,0x33
  530b72:	48 89 c7                                        	mov    rdi,rax
  530b75:	e8 c0 3c fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530b7a:	89 45 cc                                        	mov    DWORD PTR [rbp-0x34],eax
  530b7d:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530b81:	0f b7 80 10 01 00 00                            	movzx  eax,WORD PTR [rax+0x110]
  530b88:	98                                              	cwde
  530b89:	3b 45 cc                                        	cmp    eax,DWORD PTR [rbp-0x34]
  530b8c:	74 21                                           	je     530baf <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x1ab>
  530b8e:	8b 55 cc                                        	mov    edx,DWORD PTR [rbp-0x34]
  530b91:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530b95:	be 48 00 00 00                                  	mov    esi,0x48
  530b9a:	48 89 c7                                        	mov    rdi,rax
  530b9d:	e8 8c 1f 00 00                                  	call   532b2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1260>
  530ba2:	85 c0                                           	test   eax,eax
  530ba4:	0f 94 c0                                        	sete   al
  530ba7:	84 c0                                           	test   al,al
  530ba9:	0f 85 e0 03 00 00                               	jne    530f8f <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x58b>
  530baf:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  530bb3:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530bb9:	be 35 00 00 00                                  	mov    esi,0x35
  530bbe:	48 89 c7                                        	mov    rdi,rax
  530bc1:	e8 74 3c fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530bc6:	89 45 d0                                        	mov    DWORD PTR [rbp-0x30],eax
  530bc9:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530bcd:	0f b7 80 18 01 00 00                            	movzx  eax,WORD PTR [rax+0x118]
  530bd4:	98                                              	cwde
  530bd5:	3b 45 d0                                        	cmp    eax,DWORD PTR [rbp-0x30]
  530bd8:	74 21                                           	je     530bfb <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x1f7>
  530bda:	8b 55 d0                                        	mov    edx,DWORD PTR [rbp-0x30]
  530bdd:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530be1:	be 4a 00 00 00                                  	mov    esi,0x4a
  530be6:	48 89 c7                                        	mov    rdi,rax
  530be9:	e8 40 1f 00 00                                  	call   532b2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1260>
  530bee:	85 c0                                           	test   eax,eax
  530bf0:	0f 94 c0                                        	sete   al
  530bf3:	84 c0                                           	test   al,al
  530bf5:	0f 85 97 03 00 00                               	jne    530f92 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x58e>
  530bfb:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  530bff:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530c05:	be 34 00 00 00                                  	mov    esi,0x34
  530c0a:	48 89 c7                                        	mov    rdi,rax
  530c0d:	e8 28 3c fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530c12:	89 45 d4                                        	mov    DWORD PTR [rbp-0x2c],eax
  530c15:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530c19:	0f b7 80 1a 01 00 00                            	movzx  eax,WORD PTR [rax+0x11a]
  530c20:	98                                              	cwde
  530c21:	3b 45 d4                                        	cmp    eax,DWORD PTR [rbp-0x2c]
  530c24:	74 21                                           	je     530c47 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x243>
  530c26:	8b 55 d4                                        	mov    edx,DWORD PTR [rbp-0x2c]
  530c29:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530c2d:	be 4b 00 00 00                                  	mov    esi,0x4b
  530c32:	48 89 c7                                        	mov    rdi,rax
  530c35:	e8 f4 1e 00 00                                  	call   532b2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1260>
  530c3a:	85 c0                                           	test   eax,eax
  530c3c:	0f 94 c0                                        	sete   al
  530c3f:	84 c0                                           	test   al,al
  530c41:	0f 85 4e 03 00 00                               	jne    530f95 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x591>
  530c47:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  530c4b:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530c51:	be b4 00 00 00                                  	mov    esi,0xb4
  530c56:	48 89 c7                                        	mov    rdi,rax
  530c59:	e8 dc 3b fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530c5e:	89 45 d8                                        	mov    DWORD PTR [rbp-0x28],eax
  530c61:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530c65:	0f b7 80 1c 01 00 00                            	movzx  eax,WORD PTR [rax+0x11c]
  530c6c:	98                                              	cwde
  530c6d:	3b 45 d8                                        	cmp    eax,DWORD PTR [rbp-0x28]
  530c70:	74 21                                           	je     530c93 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x28f>
  530c72:	8b 55 d8                                        	mov    edx,DWORD PTR [rbp-0x28]
  530c75:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530c79:	be 4d 00 00 00                                  	mov    esi,0x4d
  530c7e:	48 89 c7                                        	mov    rdi,rax
  530c81:	e8 a8 1e 00 00                                  	call   532b2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1260>
  530c86:	85 c0                                           	test   eax,eax
  530c88:	0f 94 c0                                        	sete   al
  530c8b:	84 c0                                           	test   al,al
  530c8d:	0f 85 05 03 00 00                               	jne    530f98 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x594>
  530c93:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  530c97:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530c9d:	be b3 00 00 00                                  	mov    esi,0xb3
  530ca2:	48 89 c7                                        	mov    rdi,rax
  530ca5:	e8 90 3b fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530caa:	89 45 dc                                        	mov    DWORD PTR [rbp-0x24],eax
  530cad:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530cb1:	0f b7 80 1e 01 00 00                            	movzx  eax,WORD PTR [rax+0x11e]
  530cb8:	98                                              	cwde
  530cb9:	3b 45 dc                                        	cmp    eax,DWORD PTR [rbp-0x24]
  530cbc:	74 21                                           	je     530cdf <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x2db>
  530cbe:	8b 55 dc                                        	mov    edx,DWORD PTR [rbp-0x24]
  530cc1:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530cc5:	be 4e 00 00 00                                  	mov    esi,0x4e
  530cca:	48 89 c7                                        	mov    rdi,rax
  530ccd:	e8 5c 1e 00 00                                  	call   532b2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1260>
  530cd2:	85 c0                                           	test   eax,eax
  530cd4:	0f 94 c0                                        	sete   al
  530cd7:	84 c0                                           	test   al,al
  530cd9:	0f 85 bc 02 00 00                               	jne    530f9b <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x597>
  530cdf:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  530ce3:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530ce9:	be ca 01 00 00                                  	mov    esi,0x1ca
  530cee:	48 89 c7                                        	mov    rdi,rax
  530cf1:	e8 44 3b fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530cf6:	89 45 e0                                        	mov    DWORD PTR [rbp-0x20],eax
  530cf9:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530cfd:	0f b7 80 20 01 00 00                            	movzx  eax,WORD PTR [rax+0x120]
  530d04:	98                                              	cwde
  530d05:	3b 45 e0                                        	cmp    eax,DWORD PTR [rbp-0x20]
  530d08:	74 21                                           	je     530d2b <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x327>
  530d0a:	8b 55 e0                                        	mov    edx,DWORD PTR [rbp-0x20]
  530d0d:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530d11:	be 82 00 00 00                                  	mov    esi,0x82
  530d16:	48 89 c7                                        	mov    rdi,rax
  530d19:	e8 10 1e 00 00                                  	call   532b2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1260>
  530d1e:	85 c0                                           	test   eax,eax
  530d20:	0f 94 c0                                        	sete   al
  530d23:	84 c0                                           	test   al,al
  530d25:	0f 85 73 02 00 00                               	jne    530f9e <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x59a>
  530d2b:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  530d2f:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530d35:	be cd 01 00 00                                  	mov    esi,0x1cd
  530d3a:	48 89 c7                                        	mov    rdi,rax
  530d3d:	e8 f8 3a fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530d42:	89 45 e4                                        	mov    DWORD PTR [rbp-0x1c],eax
  530d45:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530d49:	0f b7 80 22 01 00 00                            	movzx  eax,WORD PTR [rax+0x122]
  530d50:	98                                              	cwde
  530d51:	3b 45 e4                                        	cmp    eax,DWORD PTR [rbp-0x1c]
  530d54:	74 21                                           	je     530d77 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x373>
  530d56:	8b 55 e4                                        	mov    edx,DWORD PTR [rbp-0x1c]
  530d59:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530d5d:	be 83 00 00 00                                  	mov    esi,0x83
  530d62:	48 89 c7                                        	mov    rdi,rax
  530d65:	e8 c4 1d 00 00                                  	call   532b2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1260>
  530d6a:	85 c0                                           	test   eax,eax
  530d6c:	0f 94 c0                                        	sete   al
  530d6f:	84 c0                                           	test   al,al
  530d71:	0f 85 2a 02 00 00                               	jne    530fa1 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x59d>
  530d77:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  530d7b:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530d81:	be cb 01 00 00                                  	mov    esi,0x1cb
  530d86:	48 89 c7                                        	mov    rdi,rax
  530d89:	e8 ac 3a fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530d8e:	89 45 e8                                        	mov    DWORD PTR [rbp-0x18],eax
  530d91:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530d95:	0f b7 80 24 01 00 00                            	movzx  eax,WORD PTR [rax+0x124]
  530d9c:	98                                              	cwde
  530d9d:	3b 45 e8                                        	cmp    eax,DWORD PTR [rbp-0x18]
  530da0:	74 21                                           	je     530dc3 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x3bf>
  530da2:	8b 55 e8                                        	mov    edx,DWORD PTR [rbp-0x18]
  530da5:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530da9:	be 84 00 00 00                                  	mov    esi,0x84
  530dae:	48 89 c7                                        	mov    rdi,rax
  530db1:	e8 78 1d 00 00                                  	call   532b2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1260>
  530db6:	85 c0                                           	test   eax,eax
  530db8:	0f 94 c0                                        	sete   al
  530dbb:	84 c0                                           	test   al,al
  530dbd:	0f 85 e1 01 00 00                               	jne    530fa4 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5a0>
  530dc3:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  530dc7:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530dcd:	be ce 01 00 00                                  	mov    esi,0x1ce
  530dd2:	48 89 c7                                        	mov    rdi,rax
  530dd5:	e8 60 3a fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530dda:	89 45 ec                                        	mov    DWORD PTR [rbp-0x14],eax
  530ddd:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530de1:	0f b7 80 26 01 00 00                            	movzx  eax,WORD PTR [rax+0x126]
  530de8:	98                                              	cwde
  530de9:	3b 45 ec                                        	cmp    eax,DWORD PTR [rbp-0x14]
  530dec:	74 21                                           	je     530e0f <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x40b>
  530dee:	8b 55 ec                                        	mov    edx,DWORD PTR [rbp-0x14]
  530df1:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530df5:	be 85 00 00 00                                  	mov    esi,0x85
  530dfa:	48 89 c7                                        	mov    rdi,rax
  530dfd:	e8 2c 1d 00 00                                  	call   532b2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1260>
  530e02:	85 c0                                           	test   eax,eax
  530e04:	0f 94 c0                                        	sete   al
  530e07:	84 c0                                           	test   al,al
  530e09:	0f 85 98 01 00 00                               	jne    530fa7 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5a3>
  530e0f:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  530e13:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530e19:	be d0 01 00 00                                  	mov    esi,0x1d0
  530e1e:	48 89 c7                                        	mov    rdi,rax
  530e21:	e8 14 3a fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530e26:	89 45 f0                                        	mov    DWORD PTR [rbp-0x10],eax
  530e29:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530e2d:	0f b7 80 2c 01 00 00                            	movzx  eax,WORD PTR [rax+0x12c]
  530e34:	98                                              	cwde
  530e35:	3b 45 f0                                        	cmp    eax,DWORD PTR [rbp-0x10]
  530e38:	74 21                                           	je     530e5b <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x457>
  530e3a:	8b 55 f0                                        	mov    edx,DWORD PTR [rbp-0x10]
  530e3d:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530e41:	be 86 00 00 00                                  	mov    esi,0x86
  530e46:	48 89 c7                                        	mov    rdi,rax
  530e49:	e8 e0 1c 00 00                                  	call   532b2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1260>
  530e4e:	85 c0                                           	test   eax,eax
  530e50:	0f 94 c0                                        	sete   al
  530e53:	84 c0                                           	test   al,al
  530e55:	0f 85 4f 01 00 00                               	jne    530faa <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5a6>
  530e5b:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  530e5f:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530e65:	be d2 01 00 00                                  	mov    esi,0x1d2
  530e6a:	48 89 c7                                        	mov    rdi,rax
  530e6d:	e8 c8 39 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530e72:	89 45 f4                                        	mov    DWORD PTR [rbp-0xc],eax
  530e75:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530e79:	0f b7 80 2e 01 00 00                            	movzx  eax,WORD PTR [rax+0x12e]
  530e80:	98                                              	cwde
  530e81:	3b 45 f4                                        	cmp    eax,DWORD PTR [rbp-0xc]
  530e84:	74 21                                           	je     530ea7 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x4a3>
  530e86:	8b 55 f4                                        	mov    edx,DWORD PTR [rbp-0xc]
  530e89:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530e8d:	be 87 00 00 00                                  	mov    esi,0x87
  530e92:	48 89 c7                                        	mov    rdi,rax
  530e95:	e8 94 1c 00 00                                  	call   532b2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1260>
  530e9a:	85 c0                                           	test   eax,eax
  530e9c:	0f 94 c0                                        	sete   al
  530e9f:	84 c0                                           	test   al,al
  530ea1:	0f 85 06 01 00 00                               	jne    530fad <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5a9>
  530ea7:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  530eab:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530eb1:	be 0e 01 00 00                                  	mov    esi,0x10e
  530eb6:	48 89 c7                                        	mov    rdi,rax
  530eb9:	e8 7c 39 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530ebe:	89 45 f8                                        	mov    DWORD PTR [rbp-0x8],eax
  530ec1:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530ec5:	0f b7 80 30 01 00 00                            	movzx  eax,WORD PTR [rax+0x130]
  530ecc:	98                                              	cwde
  530ecd:	3b 45 f8                                        	cmp    eax,DWORD PTR [rbp-0x8]
  530ed0:	74 21                                           	je     530ef3 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x4ef>
  530ed2:	8b 55 f8                                        	mov    edx,DWORD PTR [rbp-0x8]
  530ed5:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530ed9:	be 88 00 00 00                                  	mov    esi,0x88
  530ede:	48 89 c7                                        	mov    rdi,rax
  530ee1:	e8 48 1c 00 00                                  	call   532b2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1260>
  530ee6:	85 c0                                           	test   eax,eax
  530ee8:	0f 94 c0                                        	sete   al
  530eeb:	84 c0                                           	test   al,al
  530eed:	0f 85 bd 00 00 00                               	jne    530fb0 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5ac>
  530ef3:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  530ef7:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530efd:	be db 01 00 00                                  	mov    esi,0x1db
  530f02:	48 89 c7                                        	mov    rdi,rax
  530f05:	e8 30 39 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530f0a:	89 45 fc                                        	mov    DWORD PTR [rbp-0x4],eax
  530f0d:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530f11:	0f b7 80 28 01 00 00                            	movzx  eax,WORD PTR [rax+0x128]
  530f18:	98                                              	cwde
  530f19:	3b 45 fc                                        	cmp    eax,DWORD PTR [rbp-0x4]
  530f1c:	74 1d                                           	je     530f3b <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x537>
  530f1e:	8b 55 fc                                        	mov    edx,DWORD PTR [rbp-0x4]
  530f21:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530f25:	be 89 00 00 00                                  	mov    esi,0x89
  530f2a:	48 89 c7                                        	mov    rdi,rax
  530f2d:	e8 fc 1b 00 00                                  	call   532b2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1260>
  530f32:	85 c0                                           	test   eax,eax
  530f34:	0f 94 c0                                        	sete   al
  530f37:	84 c0                                           	test   al,al
  530f39:	75 78                                           	jne    530fb3 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5af>
  530f3b:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  530f3f:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530f45:	be dc 01 00 00                                  	mov    esi,0x1dc
  530f4a:	48 89 c7                                        	mov    rdi,rax
  530f4d:	e8 e8 38 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530f52:	89 45 fc                                        	mov    DWORD PTR [rbp-0x4],eax
  530f55:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530f59:	0f b7 80 2a 01 00 00                            	movzx  eax,WORD PTR [rax+0x12a]
  530f60:	98                                              	cwde
  530f61:	3b 45 fc                                        	cmp    eax,DWORD PTR [rbp-0x4]
  530f64:	74 4e                                           	je     530fb4 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5b0>
  530f66:	8b 55 fc                                        	mov    edx,DWORD PTR [rbp-0x4]
  530f69:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  530f6d:	be 8a 00 00 00                                  	mov    esi,0x8a
  530f72:	48 89 c7                                        	mov    rdi,rax
  530f75:	e8 b4 1b 00 00                                  	call   532b2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1260>
  530f7a:	85 c0                                           	test   eax,eax
  530f7c:	0f 94 c0                                        	sete   al
  530f7f:	84 c0                                           	test   al,al
  530f81:	eb 31                                           	jmp    530fb4 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5b0>
  530f83:	90                                              	nop
  530f84:	eb 2e                                           	jmp    530fb4 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5b0>
  530f86:	90                                              	nop
  530f87:	eb 2b                                           	jmp    530fb4 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5b0>
  530f89:	90                                              	nop
  530f8a:	eb 28                                           	jmp    530fb4 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5b0>
  530f8c:	90                                              	nop
  530f8d:	eb 25                                           	jmp    530fb4 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5b0>
  530f8f:	90                                              	nop
  530f90:	eb 22                                           	jmp    530fb4 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5b0>
  530f92:	90                                              	nop
  530f93:	eb 1f                                           	jmp    530fb4 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5b0>
  530f95:	90                                              	nop
  530f96:	eb 1c                                           	jmp    530fb4 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5b0>
  530f98:	90                                              	nop
  530f99:	eb 19                                           	jmp    530fb4 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5b0>
  530f9b:	90                                              	nop
  530f9c:	eb 16                                           	jmp    530fb4 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5b0>
  530f9e:	90                                              	nop
  530f9f:	eb 13                                           	jmp    530fb4 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5b0>
  530fa1:	90                                              	nop
  530fa2:	eb 10                                           	jmp    530fb4 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5b0>
  530fa4:	90                                              	nop
  530fa5:	eb 0d                                           	jmp    530fb4 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5b0>
  530fa7:	90                                              	nop
  530fa8:	eb 0a                                           	jmp    530fb4 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5b0>
  530faa:	90                                              	nop
  530fab:	eb 07                                           	jmp    530fb4 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5b0>
  530fad:	90                                              	nop
  530fae:	eb 04                                           	jmp    530fb4 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5b0>
  530fb0:	90                                              	nop
  530fb1:	eb 01                                           	jmp    530fb4 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x5b0>
  530fb3:	90                                              	nop
  530fb4:	c9                                              	leave
  530fb5:	c3                                              	ret
