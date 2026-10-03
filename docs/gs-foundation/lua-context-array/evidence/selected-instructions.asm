# Static selected instructions. Address-qualified names do not infer C++ symbols.

# complete producer and its three normal calls

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f86a67 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x5123>:
  f86a67:	55                   	push   rbp
  f86a68:	48 89 e5             	mov    rbp,rsp
  f86a6b:	53                   	push   rbx
  f86a6c:	48 83 ec 38          	sub    rsp,0x38
  f86a70:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f86a74:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  f86a78:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  f86a7c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86a80:	8b 90 d4 00 00 00    	mov    edx,DWORD PTR [rax+0xd4]
  f86a86:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86a8a:	8b 80 dc 00 00 00    	mov    eax,DWORD PTR [rax+0xdc]
  f86a90:	39 c2                	cmp    edx,eax
  f86a92:	0f 85 0c 01 00 00    	jne    f86ba4 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x5260>
  f86a98:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86a9c:	8b 90 dc 00 00 00    	mov    edx,DWORD PTR [rax+0xdc]
  f86aa2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86aa6:	8b 80 dc 00 00 00    	mov    eax,DWORD PTR [rax+0xdc]
  f86aac:	89 c1                	mov    ecx,eax
  f86aae:	c1 e9 1f             	shr    ecx,0x1f
  f86ab1:	8d 04 01             	lea    eax,[rcx+rax*1]
  f86ab4:	d1 f8                	sar    eax,1
  f86ab6:	8d 04 02             	lea    eax,[rdx+rax*1]
  f86ab9:	83 c0 01             	add    eax,0x1
  f86abc:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  f86abf:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f86ac2:	48 63 d0             	movsxd rdx,eax
  f86ac5:	48 89 d0             	mov    rax,rdx
  f86ac8:	48 01 c0             	add    rax,rax
  f86acb:	48 01 d0             	add    rax,rdx
  f86ace:	48 c1 e0 03          	shl    rax,0x3
  f86ad2:	48 89 c2             	mov    rdx,rax
  f86ad5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86ad9:	be 00 00 00 00       	mov    esi,0x0
  f86ade:	48 89 c7             	mov    rdi,rax
  f86ae1:	e8 22 45 00 00       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f86ae6:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f86aea:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f86aef:	75 0a                	jne    f86afb <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x51b7>
  f86af1:	b8 ff ff ff ff       	mov    eax,0xffffffff
  f86af6:	e9 cb 01 00 00       	jmp    f86cc6 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x5382>
  f86afb:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  f86b02:	eb 56                	jmp    f86b5a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x5216>
  f86b04:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  f86b07:	48 63 d0             	movsxd rdx,eax
  f86b0a:	48 89 d0             	mov    rax,rdx
  f86b0d:	48 01 c0             	add    rax,rax
  f86b10:	48 01 d0             	add    rax,rdx
  f86b13:	48 c1 e0 03          	shl    rax,0x3
  f86b17:	48 89 c2             	mov    rdx,rax
  f86b1a:	48 03 55 e8          	add    rdx,QWORD PTR [rbp-0x18]
  f86b1e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86b22:	48 8b 98 e0 00 00 00 	mov    rbx,QWORD PTR [rax+0xe0]
  f86b29:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  f86b2c:	48 63 c8             	movsxd rcx,eax
  f86b2f:	48 89 c8             	mov    rax,rcx
  f86b32:	48 01 c0             	add    rax,rax
  f86b35:	48 01 c8             	add    rax,rcx
  f86b38:	48 c1 e0 03          	shl    rax,0x3
  f86b3c:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  f86b40:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  f86b43:	48 89 0a             	mov    QWORD PTR [rdx],rcx
  f86b46:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  f86b4a:	48 89 4a 08          	mov    QWORD PTR [rdx+0x8],rcx
  f86b4e:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f86b52:	48 89 42 10          	mov    QWORD PTR [rdx+0x10],rax
  f86b56:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  f86b5a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86b5e:	8b 80 d4 00 00 00    	mov    eax,DWORD PTR [rax+0xd4]
  f86b64:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  f86b67:	7f 9b                	jg     f86b04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x51c0>
  f86b69:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86b6d:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f86b74:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86b78:	ba 00 00 00 00       	mov    edx,0x0
  f86b7d:	48 89 ce             	mov    rsi,rcx
  f86b80:	48 89 c7             	mov    rdi,rax
  f86b83:	e8 80 44 00 00       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f86b88:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86b8c:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f86b90:	48 89 90 e0 00 00 00 	mov    QWORD PTR [rax+0xe0],rdx
  f86b97:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86b9b:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f86b9e:	89 90 dc 00 00 00    	mov    DWORD PTR [rax+0xdc],edx
  f86ba4:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  f86ba9:	74 10                	je     f86bbb <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x5277>
  f86bab:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86baf:	8b 90 d8 00 00 00    	mov    edx,DWORD PTR [rax+0xd8]
  f86bb5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f86bb9:	89 10                	mov    DWORD PTR [rax],edx
  f86bbb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86bbf:	8b 80 d4 00 00 00    	mov    eax,DWORD PTR [rax+0xd4]
  f86bc5:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f86bc9:	89 82 d8 00 00 00    	mov    DWORD PTR [rdx+0xd8],eax
  f86bcf:	8d 50 01             	lea    edx,[rax+0x1]
  f86bd2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86bd6:	89 90 d4 00 00 00    	mov    DWORD PTR [rax+0xd4],edx
  f86bdc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86be0:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f86be7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86beb:	8b 80 d8 00 00 00    	mov    eax,DWORD PTR [rax+0xd8]
  f86bf1:	48 63 d0             	movsxd rdx,eax
  f86bf4:	48 89 d0             	mov    rax,rdx
  f86bf7:	48 01 c0             	add    rax,rax
  f86bfa:	48 01 d0             	add    rax,rdx
  f86bfd:	48 c1 e0 03          	shl    rax,0x3
  f86c01:	48 8d 1c 01          	lea    rbx,[rcx+rax*1]
  f86c05:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86c09:	be 10 00 00 00       	mov    esi,0x10
  f86c0e:	48 89 c7             	mov    rdi,rax
  f86c11:	e8 d2 8a 00 00       	call   f8f6e8 <lua_dostring@@Base+0x5da8>
  f86c16:	48 89 03             	mov    QWORD PTR [rbx],rax
  f86c19:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86c1d:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f86c24:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86c28:	8b 80 d8 00 00 00    	mov    eax,DWORD PTR [rax+0xd8]
  f86c2e:	48 63 d0             	movsxd rdx,eax
  f86c31:	48 89 d0             	mov    rax,rdx
  f86c34:	48 01 c0             	add    rax,rax
  f86c37:	48 01 d0             	add    rax,rdx
  f86c3a:	48 c1 e0 03          	shl    rax,0x3
  f86c3e:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f86c42:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  f86c49:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86c4d:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f86c54:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86c58:	8b 80 d8 00 00 00    	mov    eax,DWORD PTR [rax+0xd8]
  f86c5e:	48 63 d0             	movsxd rdx,eax
  f86c61:	48 89 d0             	mov    rax,rdx
  f86c64:	48 01 c0             	add    rax,rax
  f86c67:	48 01 d0             	add    rax,rdx
  f86c6a:	48 c1 e0 03          	shl    rax,0x3
  f86c6e:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f86c72:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  f86c79:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86c7d:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f86c84:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86c88:	8b 80 d8 00 00 00    	mov    eax,DWORD PTR [rax+0xd8]
  f86c8e:	48 63 d0             	movsxd rdx,eax
  f86c91:	48 89 d0             	mov    rax,rdx
  f86c94:	48 01 c0             	add    rax,rax
  f86c97:	48 01 d0             	add    rax,rdx
  f86c9a:	48 c1 e0 03          	shl    rax,0x3
  f86c9e:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f86ca2:	48 c7 40 08 00 00 00 	mov    QWORD PTR [rax+0x8],0x0
  f86ca9:	00 
  f86caa:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  f86caf:	74 10                	je     f86cc1 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x537d>
  f86cb1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86cb5:	8b 90 d8 00 00 00    	mov    edx,DWORD PTR [rax+0xd8]
  f86cbb:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f86cbf:	89 10                	mov    DWORD PTR [rax],edx
  f86cc1:	b8 00 00 00 00       	mov    eax,0x0
  f86cc6:	48 83 c4 38          	add    rsp,0x38
  f86cca:	5b                   	pop    rbx
  f86ccb:	c9                   	leave
  f86ccc:	c3                   	ret

# KLua distinct output locations

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f65093 <_ZN8KMemListD1Ev@@Base+0x4451>:
  f65093:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f65097:	c7 40 08 01 00 00 00 	mov    DWORD PTR [rax+0x8],0x1
  f6509e:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  f650a5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f650a9:	48 8d 88 18 01 00 00 	lea    rcx,[rax+0x118]
  f650b0:	48 8d 55 ec          	lea    rdx,[rbp-0x14]
  f650b4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f650b8:	48 89 ce             	mov    rsi,rcx
  f650bb:	48 89 c7             	mov    rdi,rax
  f650be:	e8 a4 19 02 00       	call   f86a67 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x5123>
  f650c3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f650c7:	48 89 c7             	mov    rdi,rax
  f650ca:	e8 24 ae 02 00       	call   f8fef3 <lua_dostring@@Base+0x65b3>
  f650cf:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f650d3:	89 82 0c 01 00 00    	mov    DWORD PTR [rdx+0x10c],eax
  f650d9:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  f650dc:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f650e0:	ba 00 00 00 00       	mov    edx,0x0
  f650e5:	89 ce                	mov    esi,ecx
  f650e7:	48 89 c7             	mov    rdi,rax
  f650ea:	e8 f2 1b 02 00       	call   f86ce1 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x539d>

# outer current-zero before protected initialization

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e717 <lua_dostring@@Base+0x4dd7>:
  f8e717:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e71b:	c7 80 d8 00 00 00 00 	mov    DWORD PTR [rax+0xd8],0x0
  f8e722:	00 00 00 
  f8e725:	48 8d 55 ec          	lea    rdx,[rbp-0x14]
  f8e729:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e72d:	48 8d 35 57 fc ff ff 	lea    rsi,[rip+0xfffffffffffffc57]        # f8e38b <lua_dostring@@Base+0x4a4b>
  f8e734:	48 89 c7             	mov    rdi,rax
  f8e737:	e8 61 b4 ff ff       	call   f89b9d <lua_dostring@@Base+0x25d>
