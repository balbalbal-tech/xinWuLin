# Fixed original static evidence. Nearby symbol labels are not recovered function names.

# userdata allocation and fixed header

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8eece <lua_dostring@@Base+0x558e>:
  f8eece:	55                   	push   rbp
  f8eecf:	48 89 e5             	mov    rbp,rsp
  f8eed2:	53                   	push   rbx
  f8eed3:	48 83 ec 38          	sub    rsp,0x38
  f8eed7:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f8eedb:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  f8eedf:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  f8eee3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8eee7:	48 8d 50 28          	lea    rdx,[rax+0x28]
  f8eeeb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8eeef:	be 00 00 00 00       	mov    esi,0x0
  f8eef4:	48 89 c7             	mov    rdi,rax
  f8eef7:	e8 0c c1 ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8eefc:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f8ef00:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8ef04:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8ef08:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ef0c:	c7 40 20 00 00 00 00 	mov    DWORD PTR [rax+0x20],0x0
  f8ef13:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ef17:	48 c7 40 18 00 00 00 	mov    QWORD PTR [rax+0x18],0x0
  f8ef1e:	00 
  f8ef1f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ef23:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  f8ef27:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f8ef2b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ef2f:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  f8ef35:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  f8ef3a:	75 0a                	jne    f8ef46 <lua_dostring@@Base+0x5606>
  f8ef3c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8ef40:	48 83 c0 28          	add    rax,0x28
  f8ef44:	eb 04                	jmp    f8ef4a <lua_dostring@@Base+0x560a>
  f8ef46:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8ef4a:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f8ef4e:	48 89 42 08          	mov    QWORD PTR [rdx+0x8],rax
  f8ef52:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ef56:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  f8ef5d:	48 03 45 d0          	add    rax,QWORD PTR [rbp-0x30]
  f8ef61:	48 8d 50 25          	lea    rdx,[rax+0x25]
  f8ef65:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ef69:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  f8ef70:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ef74:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8ef78:	48 c1 e8 03          	shr    rax,0x3
  f8ef7c:	89 c2                	mov    edx,eax
  f8ef7e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ef82:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  f8ef85:	83 e8 01             	sub    eax,0x1
  f8ef88:	89 d1                	mov    ecx,edx
  f8ef8a:	21 c1                	and    ecx,eax
  f8ef8c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ef90:	48 8d 58 70          	lea    rbx,[rax+0x70]
  f8ef94:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f8ef98:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ef9c:	48 89 de             	mov    rsi,rbx
  f8ef9f:	48 89 c7             	mov    rdi,rax
  f8efa2:	e8 12 fd ff ff       	call   f8ecb9 <lua_dostring@@Base+0x5379>
  f8efa7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8efab:	48 83 c4 38          	add    rsp,0x38
  f8efaf:	5b                   	pop    rbx
  f8efb0:	c9                   	leave
  f8efb1:	c3                   	ret


# same userdata bucket insertion and count branch

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8ecb9 <lua_dostring@@Base+0x5379>:
  f8ecb9:	55                   	push   rbp
  f8ecba:	48 89 e5             	mov    rbp,rsp
  f8ecbd:	48 83 ec 20          	sub    rsp,0x20
  f8ecc1:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f8ecc5:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f8ecc9:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  f8eccd:	89 4d e4             	mov    DWORD PTR [rbp-0x1c],ecx
  f8ecd0:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ecd4:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f8ecd8:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f8ecdb:	48 63 d2             	movsxd rdx,edx
  f8ecde:	48 c1 e2 03          	shl    rdx,0x3
  f8ece2:	48 01 d0             	add    rax,rdx
  f8ece5:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f8ece8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ecec:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  f8ecf0:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ecf4:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f8ecf8:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f8ecfb:	48 63 d2             	movsxd rdx,edx
  f8ecfe:	48 c1 e2 03          	shl    rdx,0x3
  f8ed02:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  f8ed06:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ed0a:	48 89 02             	mov    QWORD PTR [rdx],rax
  f8ed0d:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ed11:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8ed15:	48 8d 50 01          	lea    rdx,[rax+0x1]
  f8ed19:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ed1d:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f8ed21:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ed25:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f8ed29:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ed2d:	8b 00                	mov    eax,DWORD PTR [rax]
  f8ed2f:	48 98                	cdqe
  f8ed31:	48 39 c2             	cmp    rdx,rax
  f8ed34:	76 29                	jbe    f8ed5f <lua_dostring@@Base+0x541f>
  f8ed36:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ed3a:	8b 00                	mov    eax,DWORD PTR [rax]
  f8ed3c:	3d fd ff ff 3f       	cmp    eax,0x3ffffffd
  f8ed41:	7f 1c                	jg     f8ed5f <lua_dostring@@Base+0x541f>
  f8ed43:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ed47:	8b 00                	mov    eax,DWORD PTR [rax]
  f8ed49:	8d 14 00             	lea    edx,[rax+rax*1]
  f8ed4c:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  f8ed50:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8ed54:	48 89 ce             	mov    rsi,rcx
  f8ed57:	48 89 c7             	mov    rdi,rax
  f8ed5a:	e8 db fd ff ff       	call   f8eb3a <lua_dostring@@Base+0x51fa>
  f8ed5f:	c9                   	leave
  f8ed60:	c3                   	ret


# userdata object stack push and payload return

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f869de <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x509a>:
  f869de:	55                   	push   rbp
  f869df:	48 89 e5             	mov    rbp,rsp
  f869e2:	48 83 ec 20          	sub    rsp,0x20
  f869e6:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f869ea:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f869ee:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  f869f2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f869f6:	ba 00 00 00 00       	mov    edx,0x0
  f869fb:	48 89 ce             	mov    rsi,rcx
  f869fe:	48 89 c7             	mov    rdi,rax
  f86a01:	e8 c8 84 00 00       	call   f8eece <lua_dostring@@Base+0x558e>
  f86a06:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f86a0a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f86a0e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f86a11:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f86a15:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f86a19:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f86a1d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f86a20:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  f86a26:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f86a2a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f86a2d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f86a31:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f86a35:	48 39 c2             	cmp    rdx,rax
  f86a38:	75 11                	jne    f86a4b <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x5107>
  f86a3a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f86a3e:	be 01 00 00 00       	mov    esi,0x1
  f86a43:	48 89 c7             	mov    rdi,rax
  f86a46:	e8 7f 22 00 00       	call   f88cca <lua_settraphook@@Base+0x1b8c>
  f86a4b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f86a4f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f86a52:	48 8d 50 10          	lea    rdx,[rax+0x10]
  f86a56:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f86a5a:	48 89 10             	mov    QWORD PTR [rax],rdx
  f86a5d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f86a61:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f86a65:	c9                   	leave
  f86a66:	c3                   	ret


# actual caller two tags and next copy

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f991b3 <lua_dostring@@Base+0xf873>:
  f991b3:	55                   	push   rbp
  f991b4:	48 89 e5             	mov    rbp,rsp
  f991b7:	53                   	push   rbx
  f991b8:	48 83 ec 28          	sub    rsp,0x28
  f991bc:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f991c0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f991c4:	be 10 00 00 00       	mov    esi,0x10
  f991c9:	48 89 c7             	mov    rdi,rax
  f991cc:	e8 0d d8 fe ff       	call   f869de <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x509a>
  f991d1:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f991d5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f991d9:	48 89 c7             	mov    rdi,rax
  f991dc:	e8 12 6d ff ff       	call   f8fef3 <lua_dostring@@Base+0x65b3>
  f991e1:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f991e5:	89 42 08             	mov    DWORD PTR [rdx+0x8],eax
  f991e8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f991ec:	48 89 c7             	mov    rdi,rax
  f991ef:	e8 ff 6c ff ff       	call   f8fef3 <lua_dostring@@Base+0x65b3>
  f991f4:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f991f8:	89 42 0c             	mov    DWORD PTR [rdx+0xc],eax
  f991fb:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  f99202:	eb 67                	jmp    f9926b <lua_dostring@@Base+0xf92b>
  f99204:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f99208:	be ff ff ff ff       	mov    esi,0xffffffff
  f9920d:	48 89 c7             	mov    rdi,rax
  f99210:	e8 50 c1 fe ff       	call   f85365 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3a21>


# existing tag append normal path

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8fef3 <lua_dostring@@Base+0x65b3>:
  f8fef3:	55                   	push   rbp
  f8fef4:	48 89 e5             	mov    rbp,rsp
  f8fef7:	53                   	push   rbx
  f8fef8:	48 83 ec 28          	sub    rsp,0x28
  f8fefc:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8ff00:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff04:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  f8ff0a:	48 63 d0             	movsxd rdx,eax
  f8ff0d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff11:	48 8b 98 88 00 00 00 	mov    rbx,QWORD PTR [rax+0x88]
  f8ff18:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff1c:	48 c7 04 24 fd ff ff 	mov    QWORD PTR [rsp],0x7ffffffd
  f8ff23:	7f 
  f8ff24:	4c 8d 0d 70 fa 5e 00 	lea    r9,[rip+0x5efa70]        # 157f99b <luaO_nilobject@@Base+0x52b>
  f8ff2b:	41 b8 80 00 00 00    	mov    r8d,0x80
  f8ff31:	b9 01 00 00 00       	mov    ecx,0x1
  f8ff36:	48 89 de             	mov    rsi,rbx
  f8ff39:	48 89 c7             	mov    rdi,rax
  f8ff3c:	e8 1f b0 ff ff       	call   f8af60 <lua_dostring@@Base+0x1620>
  f8ff41:	48 89 c2             	mov    rdx,rax
  f8ff44:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff48:	48 89 90 88 00 00 00 	mov    QWORD PTR [rax+0x88],rdx
  f8ff4f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff53:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  f8ff5a:	48 8d 90 80 00 00 00 	lea    rdx,[rax+0x80]
  f8ff61:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff65:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  f8ff6c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff70:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  f8ff76:	8d 50 01             	lea    edx,[rax+0x1]
  f8ff79:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff7d:	89 90 90 00 00 00    	mov    DWORD PTR [rax+0x90],edx
  f8ff83:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff87:	8b 90 90 00 00 00    	mov    edx,DWORD PTR [rax+0x90]
  f8ff8d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff91:	89 d6                	mov    esi,edx
  f8ff93:	48 89 c7             	mov    rdi,rax
  f8ff96:	e8 3f fe ff ff       	call   f8fdda <lua_dostring@@Base+0x649a>
  f8ff9b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff9f:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  f8ffa5:	48 83 c4 28          	add    rsp,0x28
  f8ffa9:	5b                   	pop    rbx
  f8ffaa:	c9                   	leave
  f8ffab:	c3                   	ret


# stack limit failure prefixes

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f88cca <lua_settraphook@@Base+0x1b8c>:
  f88cca:	55                   	push   rbp
  f88ccb:	48 89 e5             	mov    rbp,rsp
  f88cce:	48 83 ec 10          	sub    rsp,0x10
  f88cd2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f88cd6:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  f88cd9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88cdd:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f88ce1:	48 89 c2             	mov    rdx,rax
  f88ce4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88ce8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f88ceb:	48 89 d1             	mov    rcx,rdx
  f88cee:	48 29 c1             	sub    rcx,rax
  f88cf1:	48 89 c8             	mov    rax,rcx
  f88cf4:	48 c1 f8 04          	sar    rax,0x4
  f88cf8:	48 89 c2             	mov    rdx,rax
  f88cfb:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  f88cfe:	48 98                	cdqe
  f88d00:	48 39 c2             	cmp    rdx,rax
  f88d03:	7f 71                	jg     f88d76 <lua_settraphook@@Base+0x1c38>
  f88d05:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88d09:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f88d0d:	48 89 c2             	mov    rdx,rax
  f88d10:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88d14:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f88d18:	48 89 d1             	mov    rcx,rdx
  f88d1b:	48 29 c1             	sub    rcx,rax
  f88d1e:	48 89 c8             	mov    rax,rcx
  f88d21:	48 c1 f8 04          	sar    rax,0x4
  f88d25:	48 89 c2             	mov    rdx,rax
  f88d28:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88d2c:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  f88d2f:	83 e8 01             	sub    eax,0x1
  f88d32:	48 98                	cdqe
  f88d34:	48 39 c2             	cmp    rdx,rax
  f88d37:	7e 13                	jle    f88d4c <lua_settraphook@@Base+0x1c0e>
  f88d39:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88d3d:	be 05 00 00 00       	mov    esi,0x5
  f88d42:	48 89 c7             	mov    rdi,rax
  f88d45:	e8 2b 0d 00 00       	call   f89a75 <lua_dostring@@Base+0x135>
  f88d4a:	eb 2a                	jmp    f88d76 <lua_settraphook@@Base+0x1c38>
  f88d4c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88d50:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f88d54:	48 8d 90 80 02 00 00 	lea    rdx,[rax+0x280]
  f88d5b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88d5f:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f88d63:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88d67:	48 8d 35 4e 66 5f 00 	lea    rsi,[rip+0x5f664e]        # 157f3bc <__ucl_copyright@@Base+0x237c>
  f88d6e:	48 89 c7             	mov    rdi,rax
  f88d71:	e8 c2 0c 00 00       	call   f89a38 <lua_dostring@@Base+0xf8>
  f88d76:	c9                   	leave
  f88d77:	c3                   	ret


# native sweep eligibility and pending-tag-chain transfer

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8aab8 <lua_dostring@@Base+0x1178>:
  f8aab8:	55                   	push   rbp
  f8aab9:	48 89 e5             	mov    rbp,rsp
  f8aabc:	48 83 ec 30          	sub    rsp,0x30
  f8aac0:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f8aac4:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  f8aac7:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  f8aace:	e9 04 01 00 00       	jmp    f8abd7 <lua_dostring@@Base+0x1297>
  f8aad3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8aad7:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  f8aade:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f8aae1:	48 63 d2             	movsxd rdx,edx
  f8aae4:	48 c1 e2 03          	shl    rdx,0x3
  f8aae8:	48 01 d0             	add    rax,rdx
  f8aaeb:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8aaef:	e9 c9 00 00 00       	jmp    f8abbd <lua_dostring@@Base+0x127d>
  f8aaf4:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8aaf8:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  f8aafb:	85 c0                	test   eax,eax
  f8aafd:	74 22                	je     f8ab21 <lua_dostring@@Base+0x11e1>
  f8aaff:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  f8ab03:	75 1c                	jne    f8ab21 <lua_dostring@@Base+0x11e1>
  f8ab05:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ab09:	c7 40 20 00 00 00 00 	mov    DWORD PTR [rax+0x20],0x0
  f8ab10:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ab14:	48 83 c0 18          	add    rax,0x18
  f8ab18:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8ab1c:	e9 9c 00 00 00       	jmp    f8abbd <lua_dostring@@Base+0x127d>
  f8ab21:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ab25:	8b 00                	mov    eax,DWORD PTR [rax]
  f8ab27:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  f8ab2a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ab2e:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  f8ab32:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ab36:	48 89 10             	mov    QWORD PTR [rax],rdx
  f8ab39:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ab3d:	48 8b 80 88 00 00 00 	mov    rax,QWORD PTR [rax+0x88]
  f8ab44:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  f8ab47:	48 63 d2             	movsxd rdx,edx
  f8ab4a:	48 c1 e2 07          	shl    rdx,0x7
  f8ab4e:	48 01 d0             	add    rax,rdx
  f8ab51:	48 8b 50 78          	mov    rdx,QWORD PTR [rax+0x78]
  f8ab55:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ab59:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  f8ab5d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ab61:	48 8b 80 88 00 00 00 	mov    rax,QWORD PTR [rax+0x88]
  f8ab68:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  f8ab6b:	48 63 d2             	movsxd rdx,edx
  f8ab6e:	48 c1 e2 07          	shl    rdx,0x7
  f8ab72:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  f8ab76:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ab7a:	48 89 42 78          	mov    QWORD PTR [rdx+0x78],rax
  f8ab7e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ab82:	48 8b 90 b0 00 00 00 	mov    rdx,QWORD PTR [rax+0xb0]
  f8ab89:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ab8d:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f8ab91:	48 89 d1             	mov    rcx,rdx
  f8ab94:	48 29 c1             	sub    rcx,rax
  f8ab97:	48 89 c8             	mov    rax,rcx
  f8ab9a:	48 8d 50 db          	lea    rdx,[rax-0x25]
  f8ab9e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8aba2:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  f8aba9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8abad:	48 8b 40 78          	mov    rax,QWORD PTR [rax+0x78]
  f8abb1:	48 8d 50 ff          	lea    rdx,[rax-0x1]
  f8abb5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8abb9:	48 89 50 78          	mov    QWORD PTR [rax+0x78],rdx
  f8abbd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8abc1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8abc4:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8abc8:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  f8abcd:	0f 85 21 ff ff ff    	jne    f8aaf4 <lua_dostring@@Base+0x11b4>
  f8abd3:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  f8abd7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8abdb:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  f8abde:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  f8abe1:	0f 8f ec fe ff ff    	jg     f8aad3 <lua_dostring@@Base+0x1193>
  f8abe7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8abeb:	48 8d 50 70          	lea    rdx,[rax+0x70]
  f8abef:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8abf3:	48 89 d6             	mov    rsi,rdx
  f8abf6:	48 89 c7             	mov    rdi,rax
  f8abf9:	e8 40 fd ff ff       	call   f8a93e <lua_dostring@@Base+0xffe>
  f8abfe:	c9                   	leave
  f8abff:	c3                   	ret


# native finalizer slot lookup and actual base free

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8ac93 <lua_dostring@@Base+0x1353>:
  f8ac93:	55                   	push   rbp
  f8ac94:	48 89 e5             	mov    rbp,rsp
  f8ac97:	53                   	push   rbx
  f8ac98:	48 83 ec 28          	sub    rsp,0x28
  f8ac9c:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f8aca0:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  f8aca4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8aca8:	48 8b 98 88 00 00 00 	mov    rbx,QWORD PTR [rax+0x88]
  f8acaf:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8acb3:	48 89 c7             	mov    rdi,rax
  f8acb6:	e8 1d 54 00 00       	call   f900d8 <lua_dostring@@Base+0x6798>
  f8acbb:	48 98                	cdqe
  f8acbd:	48 c1 e0 07          	shl    rax,0x7
  f8acc1:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  f8acc5:	48 8b 40 68          	mov    rax,QWORD PTR [rax+0x68]
  f8acc9:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f8accd:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  f8acd2:	0f 84 a3 00 00 00    	je     f8ad7b <lua_dostring@@Base+0x143b>
  f8acd8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8acdc:	8b 80 d0 00 00 00    	mov    eax,DWORD PTR [rax+0xd0]
  f8ace2:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f8ace5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ace9:	c7 80 d0 00 00 00 00 	mov    DWORD PTR [rax+0xd0],0x0
  f8acf0:	00 00 00 
  f8acf3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8acf7:	be 02 00 00 00       	mov    esi,0x2
  f8acfc:	48 89 c7             	mov    rdi,rax
  f8acff:	e8 c6 df ff ff       	call   f88cca <lua_settraphook@@Base+0x1b8c>
  f8ad04:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ad08:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8ad0b:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f8ad0f:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f8ad13:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ad17:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8ad1a:	c7 00 05 00 00 00    	mov    DWORD PTR [rax],0x5
  f8ad20:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ad24:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8ad27:	48 8d 50 10          	lea    rdx,[rax+0x10]
  f8ad2b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8ad2f:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  f8ad32:	48 89 0a             	mov    QWORD PTR [rdx],rcx
  f8ad35:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8ad39:	48 89 42 08          	mov    QWORD PTR [rdx+0x8],rax
  f8ad3d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ad41:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8ad44:	48 8d 50 20          	lea    rdx,[rax+0x20]
  f8ad48:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ad4c:	48 89 10             	mov    QWORD PTR [rax],rdx
  f8ad4f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ad53:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8ad56:	48 8d 48 e0          	lea    rcx,[rax-0x20]
  f8ad5a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ad5e:	ba 00 00 00 00       	mov    edx,0x0
  f8ad63:	48 89 ce             	mov    rsi,rcx
  f8ad66:	48 89 c7             	mov    rdi,rax
  f8ad69:	e8 74 e4 ff ff       	call   f891e2 <lua_settraphook@@Base+0x20a4>
  f8ad6e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ad72:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  f8ad75:	89 90 d0 00 00 00    	mov    DWORD PTR [rax+0xd0],edx
  f8ad7b:	48 83 c4 28          	add    rsp,0x28
  f8ad7f:	5b                   	pop    rbx
  f8ad80:	c9                   	leave
  f8ad81:	c3                   	ret
  f8ad82:	55                   	push   rbp
  f8ad83:	48 89 e5             	mov    rbp,rsp
  f8ad86:	48 83 ec 30          	sub    rsp,0x30
  f8ad8a:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f8ad8e:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  f8ad95:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ad99:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  f8ada0:	48 8d 14 00          	lea    rdx,[rax+rax*1]
  f8ada4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ada8:	48 89 90 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],rdx
  f8adaf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8adb3:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  f8adb9:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  f8adbc:	e9 8a 00 00 00       	jmp    f8ae4b <lua_dostring@@Base+0x150b>
  f8adc1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8adc5:	48 8b 80 88 00 00 00 	mov    rax,QWORD PTR [rax+0x88]
  f8adcc:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  f8adcf:	48 63 d2             	movsxd rdx,edx
  f8add2:	48 c1 e2 07          	shl    rdx,0x7
  f8add6:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  f8adda:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8adde:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  f8ade2:	48 89 42 78          	mov    QWORD PTR [rdx+0x78],rax
  f8ade6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8adea:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8adee:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  f8adf2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8adf6:	48 89 d6             	mov    rsi,rdx
  f8adf9:	48 89 c7             	mov    rdi,rax
  f8adfc:	e8 92 fe ff ff       	call   f8ac93 <lua_dostring@@Base+0x1353>
  f8ae01:	48 8b 4d f8          	mov    rcx,QWORD PTR [rbp-0x8]
  f8ae05:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ae09:	ba 00 00 00 00       	mov    edx,0x0
  f8ae0e:	48 89 ce             	mov    rsi,rcx
  f8ae11:	48 89 c7             	mov    rdi,rax
  f8ae14:	e8 ef 01 00 00       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8ae19:	eb 01                	jmp    f8ae1c <lua_dostring@@Base+0x14dc>
  f8ae1b:	90                   	nop
  f8ae1c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ae20:	48 8b 80 88 00 00 00 	mov    rax,QWORD PTR [rax+0x88]
  f8ae27:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  f8ae2a:	48 63 d2             	movsxd rdx,edx
  f8ae2d:	48 c1 e2 07          	shl    rdx,0x7
  f8ae31:	48 01 d0             	add    rax,rdx
  f8ae34:	48 8b 40 78          	mov    rax,QWORD PTR [rax+0x78]
  f8ae38:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8ae3c:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f8ae41:	0f 85 7a ff ff ff    	jne    f8adc1 <lua_dostring@@Base+0x1481>
  f8ae47:	83 6d f4 01          	sub    DWORD PTR [rbp-0xc],0x1
  f8ae4b:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  f8ae4f:	79 ca                	jns    f8ae1b <lua_dostring@@Base+0x14db>
  f8ae51:	c9                   	leave
  f8ae52:	c3                   	ret


# native free wrapper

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


# userdata stack mark dispatch

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8a43c <lua_dostring@@Base+0xafc>:
  f8a43c:	55                   	push   rbp
  f8a43d:	48 89 e5             	mov    rbp,rsp
  f8a440:	48 83 ec 10          	sub    rsp,0x10
  f8a444:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f8a448:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f8a44c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8a450:	8b 00                	mov    eax,DWORD PTR [rax]
  f8a452:	83 f8 06             	cmp    eax,0x6
  f8a455:	0f 87 bb 00 00 00    	ja     f8a516 <lua_dostring@@Base+0xbd6>
  f8a45b:	89 c0                	mov    eax,eax
  f8a45d:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  f8a464:	00 
  f8a465:	48 8d 05 c0 4f 5f 00 	lea    rax,[rip+0x5f4fc0]        # 157f42c <__ucl_copyright@@Base+0x23ec>
  f8a46c:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  f8a46f:	48 63 d0             	movsxd rdx,eax
  f8a472:	48 8d 05 b3 4f 5f 00 	lea    rax,[rip+0x5f4fb3]        # 157f42c <__ucl_copyright@@Base+0x23ec>
  f8a479:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f8a47d:	ff e0                	jmp    rax
  f8a47f:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8a483:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8a487:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  f8a48a:	85 c0                	test   eax,eax
  f8a48c:	0f 85 83 00 00 00    	jne    f8a515 <lua_dostring@@Base+0xbd5>
  f8a492:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8a496:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8a49a:	c7 40 20 01 00 00 00 	mov    DWORD PTR [rax+0x20],0x1
  f8a4a1:	eb 73                	jmp    f8a516 <lua_dostring@@Base+0xbd6>
  f8a4a3:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8a4a7:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8a4ab:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f8a4ae:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8a4b2:	48 89 d6             	mov    rsi,rdx
  f8a4b5:	48 89 c7             	mov    rdi,rax
  f8a4b8:	e8 a6 fe ff ff       	call   f8a363 <lua_dostring@@Base+0xa23>
  f8a4bd:	eb 57                	jmp    f8a516 <lua_dostring@@Base+0xbd6>
  f8a4bf:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8a4c3:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f8a4c7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8a4cb:	48 89 d6             	mov    rsi,rdx
  f8a4ce:	48 89 c7             	mov    rdi,rax
  f8a4d1:	e8 8d fe ff ff       	call   f8a363 <lua_dostring@@Base+0xa23>
  f8a4d6:	eb 3e                	jmp    f8a516 <lua_dostring@@Base+0xbd6>
  f8a4d8:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8a4dc:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8a4e0:	48 8b 50 20          	mov    rdx,QWORD PTR [rax+0x20]
  f8a4e4:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8a4e8:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8a4ec:	48 39 c2             	cmp    rdx,rax
  f8a4ef:	75 25                	jne    f8a516 <lua_dostring@@Base+0xbd6>
  f8a4f1:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8a4f5:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8a4f9:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f8a4fd:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  f8a500:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f8a504:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8a508:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f8a50c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8a510:	48 89 10             	mov    QWORD PTR [rax],rdx
  f8a513:	eb 01                	jmp    f8a516 <lua_dostring@@Base+0xbd6>
  f8a515:	90                   	nop
  f8a516:	c9                   	leave
  f8a517:	c3                   	ret

