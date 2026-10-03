# Static bounded instructions. Nearest-symbol labels are not recovered function names.

# complete fresh table producer

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8f6e8 <lua_dostring@@Base+0x5da8>:
  f8f6e8:	55                   	push   rbp
  f8f6e9:	48 89 e5             	mov    rbp,rsp
  f8f6ec:	48 83 ec 20          	sub    rsp,0x20
  f8f6f0:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8f6f4:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  f8f6f7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f6fb:	ba 28 00 00 00       	mov    edx,0x28
  f8f700:	be 00 00 00 00       	mov    esi,0x0
  f8f705:	48 89 c7             	mov    rdi,rax
  f8f708:	e8 fb b8 ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8f70d:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f711:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f715:	c7 40 08 04 00 00 00 	mov    DWORD PTR [rax+0x8],0x4
  f8f71c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f720:	48 8b 50 50          	mov    rdx,QWORD PTR [rax+0x50]
  f8f724:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f728:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  f8f72c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f730:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f8f734:	48 89 50 50          	mov    QWORD PTR [rax+0x50],rdx
  f8f738:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f73c:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f8f740:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f8f744:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f748:	c7 40 0c 00 00 00 00 	mov    DWORD PTR [rax+0xc],0x0
  f8f74f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f753:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  f8f75a:	48 8d 50 28          	lea    rdx,[rax+0x28]
  f8f75e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f762:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  f8f769:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f76d:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  f8f774:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f8f777:	48 98                	cdqe
  f8f779:	48 89 c7             	mov    rdi,rax
  f8f77c:	e8 1f b9 ff ff       	call   f8b0a0 <lua_dostring@@Base+0x1760>
  f8f781:	48 89 c2             	mov    rdx,rax
  f8f784:	48 8b 4d f8          	mov    rcx,QWORD PTR [rbp-0x8]
  f8f788:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f78c:	48 89 ce             	mov    rsi,rcx
  f8f78f:	48 89 c7             	mov    rdi,rax
  f8f792:	e8 f0 fd ff ff       	call   f8f587 <lua_dostring@@Base+0x5c47>
  f8f797:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f79b:	c9                   	leave
  f8f79c:	c3                   	ret

# complete node vector helper

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8f587 <lua_dostring@@Base+0x5c47>:
  f8f587:	55                   	push   rbp
  f8f588:	48 89 e5             	mov    rbp,rsp
  f8f58b:	53                   	push   rbx
  f8f58c:	48 83 ec 38          	sub    rsp,0x38
  f8f590:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f8f594:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  f8f598:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  f8f59c:	48 81 7d c8 fd ff ff 	cmp    QWORD PTR [rbp-0x38],0x7ffffffd
  f8f5a3:	7f 
  f8f5a4:	76 13                	jbe    f8f5b9 <lua_dostring@@Base+0x5c79>
  f8f5a6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f5aa:	48 8d 35 91 02 5f 00 	lea    rsi,[rip+0x5f0291]        # 157f842 <luaO_nilobject@@Base+0x3d2>
  f8f5b1:	48 89 c7             	mov    rdi,rax
  f8f5b4:	e8 7f a4 ff ff       	call   f89a38 <lua_dostring@@Base+0xf8>
  f8f5b9:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  f8f5bd:	48 89 d0             	mov    rax,rdx
  f8f5c0:	48 c1 e0 02          	shl    rax,0x2
  f8f5c4:	48 01 d0             	add    rax,rdx
  f8f5c7:	48 c1 e0 03          	shl    rax,0x3
  f8f5cb:	48 89 c2             	mov    rdx,rax
  f8f5ce:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f5d2:	be 00 00 00 00       	mov    esi,0x0
  f8f5d7:	48 89 c7             	mov    rdi,rax
  f8f5da:	e8 29 ba ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8f5df:	48 89 c2             	mov    rdx,rax
  f8f5e2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f5e6:	48 89 10             	mov    QWORD PTR [rax],rdx
  f8f5e9:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  f8f5f0:	eb 74                	jmp    f8f666 <lua_dostring@@Base+0x5d26>
  f8f5f2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f5f6:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  f8f5f9:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f8f5fc:	48 63 d0             	movsxd rdx,eax
  f8f5ff:	48 89 d0             	mov    rax,rdx
  f8f602:	48 c1 e0 02          	shl    rax,0x2
  f8f606:	48 01 d0             	add    rax,rdx
  f8f609:	48 c1 e0 03          	shl    rax,0x3
  f8f60d:	48 01 c1             	add    rcx,rax
  f8f610:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f614:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  f8f617:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f8f61a:	48 63 d0             	movsxd rdx,eax
  f8f61d:	48 89 d0             	mov    rax,rdx
  f8f620:	48 c1 e0 02          	shl    rax,0x2
  f8f624:	48 01 d0             	add    rax,rdx
  f8f627:	48 c1 e0 03          	shl    rax,0x3
  f8f62b:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  f8f62f:	c7 40 10 01 00 00 00 	mov    DWORD PTR [rax+0x10],0x1
  f8f636:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  f8f639:	89 01                	mov    DWORD PTR [rcx],eax
  f8f63b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f63f:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  f8f642:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f8f645:	48 63 d0             	movsxd rdx,eax
  f8f648:	48 89 d0             	mov    rax,rdx
  f8f64b:	48 c1 e0 02          	shl    rax,0x2
  f8f64f:	48 01 d0             	add    rax,rdx
  f8f652:	48 c1 e0 03          	shl    rax,0x3
  f8f656:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8f65a:	48 c7 40 20 00 00 00 	mov    QWORD PTR [rax+0x20],0x0
  f8f661:	00 
  f8f662:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  f8f666:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8f66a:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  f8f66d:	7f 83                	jg     f8f5f2 <lua_dostring@@Base+0x5cb2>
  f8f66f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f673:	48 8b 88 b0 00 00 00 	mov    rcx,QWORD PTR [rax+0xb0]
  f8f67a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f67e:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f8f681:	48 98                	cdqe
  f8f683:	48 f7 d0             	not    rax
  f8f686:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  f8f68a:	48 8d 50 01          	lea    rdx,[rax+0x1]
  f8f68e:	48 89 d0             	mov    rax,rdx
  f8f691:	48 c1 e0 02          	shl    rax,0x2
  f8f695:	48 01 d0             	add    rax,rdx
  f8f698:	48 c1 e0 03          	shl    rax,0x3
  f8f69c:	48 8d 14 01          	lea    rdx,[rcx+rax*1]
  f8f6a0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f6a4:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  f8f6ab:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8f6af:	89 c2                	mov    edx,eax
  f8f6b1:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f6b5:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  f8f6b8:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f6bc:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  f8f6bf:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8f6c3:	48 8d 50 ff          	lea    rdx,[rax-0x1]
  f8f6c7:	48 89 d0             	mov    rax,rdx
  f8f6ca:	48 c1 e0 02          	shl    rax,0x2
  f8f6ce:	48 01 d0             	add    rax,rdx
  f8f6d1:	48 c1 e0 03          	shl    rax,0x3
  f8f6d5:	48 8d 14 01          	lea    rdx,[rcx+rax*1]
  f8f6d9:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f6dd:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f8f6e1:	48 83 c4 38          	add    rsp,0x38
  f8f6e5:	5b                   	pop    rbx
  f8f6e6:	c9                   	leave
  f8f6e7:	c3                   	ret

# complete strict power of two helper

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8b0a0 <lua_dostring@@Base+0x1760>:
  f8b0a0:	55                   	push   rbp
  f8b0a1:	48 89 e5             	mov    rbp,rsp
  f8b0a4:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8b0a8:	48 c7 45 f8 04 00 00 	mov    QWORD PTR [rbp-0x8],0x4
  f8b0af:	00 
  f8b0b0:	eb 04                	jmp    f8b0b6 <lua_dostring@@Base+0x1776>
  f8b0b2:	48 d1 65 f8          	shl    QWORD PTR [rbp-0x8],1
  f8b0b6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b0ba:	48 3b 45 e8          	cmp    rax,QWORD PTR [rbp-0x18]
  f8b0be:	76 f2                	jbe    f8b0b2 <lua_dostring@@Base+0x1772>
  f8b0c0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b0c4:	c9                   	leave
  f8b0c5:	c3                   	ret

# allocator normal and error branches

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8b008 <lua_dostring@@Base+0x16c8>:
  f8b008:	55                   	push   rbp
  f8b009:	48 89 e5             	mov    rbp,rsp
  f8b00c:	48 83 ec 20          	sub    rsp,0x20
  f8b010:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f8b014:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f8b018:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  f8b01c:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f8b021:	75 1b                	jne    f8b03e <lua_dostring@@Base+0x16fe>
  f8b023:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b027:	48 89 c7             	mov    rdi,rax
  f8b02a:	e8 91 93 3c 00       	call   13543c0 <_ZdaPv@@Base>
  f8b02f:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  f8b036:	00 
  f8b037:	b8 00 00 00 00       	mov    eax,0x0
  f8b03c:	eb 5d                	jmp    f8b09b <lua_dostring@@Base+0x175b>
  f8b03e:	48 83 7d e8 fc       	cmp    QWORD PTR [rbp-0x18],0xfffffffffffffffc
  f8b043:	76 13                	jbe    f8b058 <lua_dostring@@Base+0x1718>
  f8b045:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b049:	48 8d 35 f8 43 5f 00 	lea    rsi,[rip+0x5f43f8]        # 157f448 <__ucl_copyright@@Base+0x2408>
  f8b050:	48 89 c7             	mov    rdi,rax
  f8b053:	e8 e0 e9 ff ff       	call   f89a38 <lua_dostring@@Base+0xf8>
  f8b058:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f8b05c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b060:	48 89 d6             	mov    rsi,rdx
  f8b063:	48 89 c7             	mov    rdi,rax
  f8b066:	e8 65 a4 3c 00       	call   13554d0 <__libc_realloc@@Base>
  f8b06b:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8b06f:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  f8b074:	75 21                	jne    f8b097 <lua_dostring@@Base+0x1757>
  f8b076:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f8b07b:	74 13                	je     f8b090 <lua_dostring@@Base+0x1750>
  f8b07d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b081:	be 04 00 00 00       	mov    esi,0x4
  f8b086:	48 89 c7             	mov    rdi,rax
  f8b089:	e8 e7 e9 ff ff       	call   f89a75 <lua_dostring@@Base+0x135>
  f8b08e:	eb 07                	jmp    f8b097 <lua_dostring@@Base+0x1757>
  f8b090:	b8 00 00 00 00       	mov    eax,0x0
  f8b095:	eb 04                	jmp    f8b09b <lua_dostring@@Base+0x175b>
  f8b097:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b09b:	c9                   	leave
  f8b09c:	c3                   	ret

# error message and transfer boundaries

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f89a38 <lua_dostring@@Base+0xf8>:
  f89a38:	55                   	push   rbp
  f89a39:	48 89 e5             	mov    rbp,rsp
  f89a3c:	48 83 ec 10          	sub    rsp,0x10
  f89a40:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f89a44:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f89a48:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  f89a4d:	74 13                	je     f89a62 <lua_dostring@@Base+0x122>
  f89a4f:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f89a53:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f89a57:	48 89 d6             	mov    rsi,rdx
  f89a5a:	48 89 c7             	mov    rdi,rax
  f89a5d:	e8 1c ff ff ff       	call   f8997e <lua_dostring@@Base+0x3e>
  f89a62:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f89a66:	be 01 00 00 00       	mov    esi,0x1
  f89a6b:	48 89 c7             	mov    rdi,rax
  f89a6e:	e8 02 00 00 00       	call   f89a75 <lua_dostring@@Base+0x135>
  f89a73:	c9                   	leave
  f89a74:	c3                   	ret
  f89a75:	55                   	push   rbp
  f89a76:	48 89 e5             	mov    rbp,rsp
  f89a79:	48 83 ec 50          	sub    rsp,0x50
  f89a7d:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  f89a81:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  f89a84:	48 c7 45 f8 00 00 00 	mov    QWORD PTR [rbp-0x8],0x0
  f89a8b:	00 
  f89a8c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f89a90:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  f89a94:	48 85 c0             	test   rax,rax
  f89a97:	74 26                	je     f89abf <lua_dostring@@Base+0x17f>
  f89a99:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f89a9d:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  f89aa1:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  f89aa4:	89 90 d0 00 00 00    	mov    DWORD PTR [rax+0xd0],edx
  f89aaa:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f89aae:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  f89ab2:	be 01 00 00 00       	mov    esi,0x1
  f89ab7:	48 89 c7             	mov    rdi,rax
  f89aba:	e8 d9 1e 4c ff       	call   44b998 <longjmp@plt>
  f89abf:	83 7d b4 04          	cmp    DWORD PTR [rbp-0x4c],0x4
  f89ac3:	74 13                	je     f89ad8 <lua_dostring@@Base+0x198>
  f89ac5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f89ac9:	48 8d 35 2b 59 5f 00 	lea    rsi,[rip+0x5f592b]        # 157f3fb <__ucl_copyright@@Base+0x23bb>
  f89ad0:	48 89 c7             	mov    rdi,rax
  f89ad3:	e8 a6 fe ff ff       	call   f8997e <lua_dostring@@Base+0x3e>
  f89ad8:	48 8d 15 38 59 5f 00 	lea    rdx,[rip+0x5f5938]        # 157f417 <__ucl_copyright@@Base+0x23d7>
  f89adf:	48 8d 05 34 59 5f 00 	lea    rax,[rip+0x5f5934]        # 157f41a <__ucl_copyright@@Base+0x23da>
  f89ae6:	48 89 d6             	mov    rsi,rdx
  f89ae9:	48 89 c7             	mov    rdi,rax
  f89aec:	e8 17 27 4c ff       	call   44c208 <fopen@plt>
  f89af1:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f89af5:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f89afa:	0f 84 9b 00 00 00    	je     f89b9b <lua_dostring@@Base+0x25b>
  f89b00:	c7 45 c0 4c 55 41 20 	mov    DWORD PTR [rbp-0x40],0x2041554c
  f89b07:	c7 45 c4 45 52 52 4f 	mov    DWORD PTR [rbp-0x3c],0x4f525245
  f89b0e:	c7 45 c8 52 21 21 21 	mov    DWORD PTR [rbp-0x38],0x21212152
  f89b15:	c7 45 cc 21 21 21 21 	mov    DWORD PTR [rbp-0x34],0x21212121
  f89b1c:	c7 45 d0 21 21 21 21 	mov    DWORD PTR [rbp-0x30],0x21212121
  f89b23:	c7 45 d4 21 21 21 21 	mov    DWORD PTR [rbp-0x2c],0x21212121
  f89b2a:	c7 45 d8 21 21 21 21 	mov    DWORD PTR [rbp-0x28],0x21212121
  f89b31:	c7 45 dc 21 21 21 21 	mov    DWORD PTR [rbp-0x24],0x21212121
  f89b38:	c7 45 e0 21 21 21 20 	mov    DWORD PTR [rbp-0x20],0x20212121
  f89b3f:	c7 45 e4 62 72 65 61 	mov    DWORD PTR [rbp-0x1c],0x61657262
  f89b46:	c7 45 e8 6b 72 75 6e 	mov    DWORD PTR [rbp-0x18],0x6e75726b
  f89b4d:	66 c7 45 ec 0a 00    	mov    WORD PTR [rbp-0x14],0xa
  f89b53:	48 8b 05 46 0b f0 00 	mov    rax,QWORD PTR [rip+0xf00b46]        # 1e8a6a0 <printf_w@@Base-0x12780>
  f89b5a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f89b5d:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  f89b61:	48 89 c7             	mov    rdi,rax
  f89b64:	b8 00 00 00 00       	mov    eax,0x0
  f89b69:	ff d2                	call   rdx
  f89b6b:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  f89b6f:	48 89 c7             	mov    rdi,rax
  f89b72:	e8 61 18 4c ff       	call   44b3d8 <strlen@plt>
  f89b77:	48 89 c2             	mov    rdx,rax
  f89b7a:	48 8b 4d f8          	mov    rcx,QWORD PTR [rbp-0x8]
  f89b7e:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  f89b82:	be 01 00 00 00       	mov    esi,0x1
  f89b87:	48 89 c7             	mov    rdi,rax
  f89b8a:	e8 e9 24 4c ff       	call   44c078 <fwrite@plt>
  f89b8f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f89b93:	48 89 c7             	mov    rdi,rax
  f89b96:	e8 9d 18 4c ff       	call   44b438 <fclose@plt>
  f89b9b:	c9                   	leave
  f89b9c:	c3                   	ret

# later collector table-chain consumer, not implemented

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8a8c6 <lua_dostring@@Base+0xf86>:
  f8a8c6:	55                   	push   rbp
  f8a8c7:	48 89 e5             	mov    rbp,rsp
  f8a8ca:	48 83 ec 20          	sub    rsp,0x20
  f8a8ce:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8a8d2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8a8d6:	48 83 c0 50          	add    rax,0x50
  f8a8da:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8a8de:	eb 4a                	jmp    f8a92a <lua_dostring@@Base+0xfea>
  f8a8e0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8a8e4:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f8a8e8:	48 3b 45 f8          	cmp    rax,QWORD PTR [rbp-0x8]
  f8a8ec:	74 1a                	je     f8a908 <lua_dostring@@Base+0xfc8>
  f8a8ee:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8a8f2:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f8a8f6:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f8a8fa:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8a8fe:	48 83 c0 18          	add    rax,0x18
  f8a902:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8a906:	eb 22                	jmp    f8a92a <lua_dostring@@Base+0xfea>
  f8a908:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8a90c:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  f8a910:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8a914:	48 89 10             	mov    QWORD PTR [rax],rdx
  f8a917:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f8a91b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8a91f:	48 89 d6             	mov    rsi,rdx
  f8a922:	48 89 c7             	mov    rdi,rax
  f8a925:	e8 73 4e 00 00       	call   f8f79d <lua_dostring@@Base+0x5e5d>
  f8a92a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8a92e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8a931:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8a935:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f8a93a:	75 a4                	jne    f8a8e0 <lua_dostring@@Base+0xfa0>
  f8a93c:	c9                   	leave
  f8a93d:	c3                   	ret
