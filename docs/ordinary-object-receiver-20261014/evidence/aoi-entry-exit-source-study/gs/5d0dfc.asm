
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005d0dfc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f52e>:
  5d0dfc:	55                                              	push   rbp
  5d0dfd:	48 89 e5                                        	mov    rbp,rsp
  5d0e00:	53                                              	push   rbx
  5d0e01:	48 83 ec 38                                     	sub    rsp,0x38
  5d0e05:	48 89 7d c8                                     	mov    QWORD PTR [rbp-0x38],rdi
  5d0e09:	48 89 75 c0                                     	mov    QWORD PTR [rbp-0x40],rsi
  5d0e0d:	48 83 7d c0 00                                  	cmp    QWORD PTR [rbp-0x40],0x0
  5d0e12:	75 0a                                           	jne    5d0e1e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f550>
  5d0e14:	b8 00 00 00 00                                  	mov    eax,0x0
  5d0e19:	e9 46 01 00 00                                  	jmp    5d0f64 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f696>
  5d0e1e:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  5d0e22:	48 3b 45 c0                                     	cmp    rax,QWORD PTR [rbp-0x40]
  5d0e26:	75 0a                                           	jne    5d0e32 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f564>
  5d0e28:	b8 01 00 00 00                                  	mov    eax,0x1
  5d0e2d:	e9 32 01 00 00                                  	jmp    5d0f64 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f696>
  5d0e32:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  5d0e36:	8b 98 ec 00 00 00                               	mov    ebx,DWORD PTR [rax+0xec]
  5d0e3c:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  5d0e40:	48 89 c7                                        	mov    rdi,rax
  5d0e43:	e8 82 90 ee ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  5d0e48:	39 c3                                           	cmp    ebx,eax
  5d0e4a:	0f 94 c0                                        	sete   al
  5d0e4d:	84 c0                                           	test   al,al
  5d0e4f:	74 0a                                           	je     5d0e5b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f58d>
  5d0e51:	b8 01 00 00 00                                  	mov    eax,0x1
  5d0e56:	e9 09 01 00 00                                  	jmp    5d0f64 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f696>
  5d0e5b:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  5d0e5f:	8b 98 ec 00 00 00                               	mov    ebx,DWORD PTR [rax+0xec]
  5d0e65:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  5d0e69:	48 89 c7                                        	mov    rdi,rax
  5d0e6c:	e8 59 90 ee ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  5d0e71:	39 c3                                           	cmp    ebx,eax
  5d0e73:	0f 94 c0                                        	sete   al
  5d0e76:	84 c0                                           	test   al,al
  5d0e78:	74 0a                                           	je     5d0e84 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f5b6>
  5d0e7a:	b8 01 00 00 00                                  	mov    eax,0x1
  5d0e7f:	e9 e0 00 00 00                                  	jmp    5d0f64 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f696>
  5d0e84:	48 c7 45 d8 00 00 00 00                         	mov    QWORD PTR [rbp-0x28],0x0
  5d0e8c:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  5d0e90:	48 89 45 e0                                     	mov    QWORD PTR [rbp-0x20],rax
  5d0e94:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  5d0e98:	48 89 c7                                        	mov    rdi,rax
  5d0e9b:	e8 f4 ec 02 00                                  	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5d0ea0:	48 89 45 e8                                     	mov    QWORD PTR [rbp-0x18],rax
  5d0ea4:	48 83 7d e8 00                                  	cmp    QWORD PTR [rbp-0x18],0x0
  5d0ea9:	75 0e                                           	jne    5d0eb9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f5eb>
  5d0eab:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  5d0eaf:	48 89 c7                                        	mov    rdi,rax
  5d0eb2:	e8 dd ec 02 00                                  	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5d0eb7:	eb 04                                           	jmp    5d0ebd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f5ef>
  5d0eb9:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  5d0ebd:	48 89 45 e8                                     	mov    QWORD PTR [rbp-0x18],rax
  5d0ec1:	48 83 7d e8 00                                  	cmp    QWORD PTR [rbp-0x18],0x0
  5d0ec6:	74 20                                           	je     5d0ee8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f61a>
  5d0ec8:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  5d0ecc:	48 05 28 5f 00 00                               	add    rax,0x5f28
  5d0ed2:	48 89 c7                                        	mov    rdi,rax
  5d0ed5:	e8 6c a6 f6 ff                                  	call   53b546 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c78>
  5d0eda:	48 89 45 d8                                     	mov    QWORD PTR [rbp-0x28],rax
  5d0ede:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  5d0ee2:	48 89 45 e0                                     	mov    QWORD PTR [rbp-0x20],rax
  5d0ee6:	eb 01                                           	jmp    5d0ee9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f61b>
  5d0ee8:	90                                              	nop
  5d0ee9:	48 83 7d d8 00                                  	cmp    QWORD PTR [rbp-0x28],0x0
  5d0eee:	74 2c                                           	je     5d0f1c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f64e>
  5d0ef0:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  5d0ef4:	48 89 c7                                        	mov    rdi,rax
  5d0ef7:	e8 ce 8f ee ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  5d0efc:	89 c2                                           	mov    edx,eax
  5d0efe:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5d0f02:	89 d6                                           	mov    esi,edx
  5d0f04:	48 89 c7                                        	mov    rdi,rax
  5d0f07:	e8 4c a5 f7 ff                                  	call   54b458 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x19b8a>
  5d0f0c:	85 c0                                           	test   eax,eax
  5d0f0e:	0f 94 c0                                        	sete   al
  5d0f11:	84 c0                                           	test   al,al
  5d0f13:	75 0a                                           	jne    5d0f1f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f651>
  5d0f15:	b8 01 00 00 00                                  	mov    eax,0x1
  5d0f1a:	eb 48                                           	jmp    5d0f64 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f696>
  5d0f1c:	90                                              	nop
  5d0f1d:	eb 01                                           	jmp    5d0f20 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f652>
  5d0f1f:	90                                              	nop
  5d0f20:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  5d0f24:	48 89 c7                                        	mov    rdi,rax
  5d0f27:	e8 88 00 00 00                                  	call   5d0fb4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f6e6>
  5d0f2c:	85 c0                                           	test   eax,eax
  5d0f2e:	0f 95 c0                                        	setne  al
  5d0f31:	84 c0                                           	test   al,al
  5d0f33:	74 2a                                           	je     5d0f5f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f691>
  5d0f35:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  5d0f39:	48 89 c7                                        	mov    rdi,rax
  5d0f3c:	e8 e3 fd ff ff                                  	call   5d0d24 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f456>
  5d0f41:	89 c3                                           	mov    ebx,eax
  5d0f43:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  5d0f47:	48 89 c7                                        	mov    rdi,rax
  5d0f4a:	e8 d5 fd ff ff                                  	call   5d0d24 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f456>
  5d0f4f:	39 c3                                           	cmp    ebx,eax
  5d0f51:	0f 94 c0                                        	sete   al
  5d0f54:	84 c0                                           	test   al,al
  5d0f56:	74 07                                           	je     5d0f5f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f691>
  5d0f58:	b8 01 00 00 00                                  	mov    eax,0x1
  5d0f5d:	eb 05                                           	jmp    5d0f64 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f696>
  5d0f5f:	b8 00 00 00 00                                  	mov    eax,0x0
  5d0f64:	48 83 c4 38                                     	add    rsp,0x38
  5d0f68:	5b                                              	pop    rbx
  5d0f69:	c9                                              	leave
  5d0f6a:	c3                                              	ret
