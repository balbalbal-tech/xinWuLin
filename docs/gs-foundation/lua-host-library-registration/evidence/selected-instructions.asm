# Fixed original static evidence. Nearby symbol labels are not recovered function names.

# host wrapper fixed11 then userdata setup

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f993bb <lua_dostring@@Base+0xfa7b>:
  f993bb:	55                   	push   rbp
  f993bc:	48 89 e5             	mov    rbp,rsp
  f993bf:	48 83 ec 10          	sub    rsp,0x10
  f993c3:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f993c7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f993cb:	ba 0b 00 00 00       	mov    edx,0xb
  f993d0:	48 8d 35 a9 4c c8 00 	lea    rsi,[rip+0xc84ca9]        # 1c1e080 <luaT_eventname@@Base+0x3e0>
  f993d7:	48 89 c7             	mov    rdi,rax
  f993da:	e8 74 67 00 00       	call   f9fb53 <lua_dostring@@Base+0x16213>
  f993df:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f993e3:	48 89 c7             	mov    rdi,rax
  f993e6:	e8 c8 fd ff ff       	call   f991b3 <lua_dostring@@Base+0xf873>
  f993eb:	c9                   	leave
  f993ec:	c3                   	ret


# shared original nup0 registration loop

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f9fb53 <lua_dostring@@Base+0x16213>:
  f9fb53:	55                   	push   rbp
  f9fb54:	48 89 e5             	mov    rbp,rsp
  f9fb57:	48 83 ec 30          	sub    rsp,0x30
  f9fb5b:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f9fb5f:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f9fb63:	89 55 dc             	mov    DWORD PTR [rbp-0x24],edx
  f9fb66:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f9fb6d:	eb 48                	jmp    f9fbb7 <lua_dostring@@Base+0x16277>
  f9fb6f:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f9fb72:	48 98                	cdqe
  f9fb74:	48 c1 e0 04          	shl    rax,0x4
  f9fb78:	48 03 45 e0          	add    rax,QWORD PTR [rbp-0x20]
  f9fb7c:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  f9fb80:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f9fb84:	ba 00 00 00 00       	mov    edx,0x0
  f9fb89:	48 89 ce             	mov    rsi,rcx
  f9fb8c:	48 89 c7             	mov    rdi,rax
  f9fb8f:	e8 a1 5f fe ff       	call   f85b35 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x41f1>
  f9fb94:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f9fb97:	48 98                	cdqe
  f9fb99:	48 c1 e0 04          	shl    rax,0x4
  f9fb9d:	48 03 45 e0          	add    rax,QWORD PTR [rbp-0x20]
  f9fba1:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f9fba4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f9fba8:	48 89 d6             	mov    rsi,rdx
  f9fbab:	48 89 c7             	mov    rdi,rax
  f9fbae:	e8 70 66 fe ff       	call   f86223 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x48df>
  f9fbb3:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f9fbb7:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f9fbba:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  f9fbbd:	7c b0                	jl     f9fb6f <lua_dostring@@Base+0x1622f>
  f9fbbf:	c9                   	leave
  f9fbc0:	c3                   	ret


# next actual userdata argument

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


# nup1 exact allocation and source publication

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f89ce4 <lua_dostring@@Base+0x3a4>:
  f89ce4:	55                   	push   rbp
  f89ce5:	48 89 e5             	mov    rbp,rsp
  f89ce8:	48 83 ec 20          	sub    rsp,0x20
  f89cec:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f89cf0:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  f89cf3:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f89cf6:	48 98                	cdqe
  f89cf8:	48 83 c0 02          	add    rax,0x2
  f89cfc:	48 c1 e0 04          	shl    rax,0x4
  f89d00:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f89d04:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f89d08:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f89d0c:	be 00 00 00 00       	mov    esi,0x0
  f89d11:	48 89 c7             	mov    rdi,rax
  f89d14:	e8 ef 12 00 00       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f89d19:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f89d1d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f89d21:	48 8b 50 48          	mov    rdx,QWORD PTR [rax+0x48]
  f89d25:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f89d29:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f89d2d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f89d31:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f89d35:	48 89 50 48          	mov    QWORD PTR [rax+0x48],rdx
  f89d39:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f89d3d:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f89d41:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f89d45:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f89d48:	89 c2                	mov    edx,eax
  f89d4a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f89d4e:	66 89 50 1a          	mov    WORD PTR [rax+0x1a],dx
  f89d52:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f89d56:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  f89d5d:	48 89 c2             	mov    rdx,rax
  f89d60:	48 03 55 f0          	add    rdx,QWORD PTR [rbp-0x10]
  f89d64:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f89d68:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  f89d6f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f89d73:	c9                   	leave
  f89d74:	c3                   	ret


# base return to next host call

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f67f73 <_ZN8KMemListD1Ev@@Base+0x7331>:
  f67f73:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67f77:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67f7a:	48 89 c7             	mov    rdi,rax
  f67f7d:	e8 4e ec 02 00       	call   f96bd0 <lua_dostring@@Base+0xd290>
  f67f82:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67f86:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67f89:	48 89 c7             	mov    rdi,rax
  f67f8c:	e8 2a 14 03 00       	call   f993bb <lua_dostring@@Base+0xfa7b>


# non-null string push and nup wrapper

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f85a6a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4126>:
  f85a6a:	55                   	push   rbp
  f85a6b:	48 89 e5             	mov    rbp,rsp
  f85a6e:	53                   	push   rbx
  f85a6f:	48 83 ec 28          	sub    rsp,0x28
  f85a73:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f85a77:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f85a7b:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  f85a7f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85a83:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  f85a86:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f85a8a:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  f85a8e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85a92:	48 89 ce             	mov    rsi,rcx
  f85a95:	48 89 c7             	mov    rdi,rax
  f85a98:	e8 c4 92 00 00       	call   f8ed61 <lua_dostring@@Base+0x5421>
  f85a9d:	48 89 43 08          	mov    QWORD PTR [rbx+0x8],rax
  f85aa1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85aa5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f85aa8:	c7 00 03 00 00 00    	mov    DWORD PTR [rax],0x3
  f85aae:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85ab2:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f85ab5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85ab9:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f85abd:	48 39 c2             	cmp    rdx,rax
  f85ac0:	75 11                	jne    f85ad3 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x418f>
  f85ac2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85ac6:	be 01 00 00 00       	mov    esi,0x1
  f85acb:	48 89 c7             	mov    rdi,rax
  f85ace:	e8 f7 31 00 00       	call   f88cca <lua_settraphook@@Base+0x1b8c>
  f85ad3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85ad7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f85ada:	48 8d 50 10          	lea    rdx,[rax+0x10]
  f85ade:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85ae2:	48 89 10             	mov    QWORD PTR [rax],rdx
  f85ae5:	48 83 c4 28          	add    rsp,0x28
  f85ae9:	5b                   	pop    rbx
  f85aea:	c9                   	leave
  f85aeb:	c3                   	ret
  f85aec:	55                   	push   rbp
  f85aed:	48 89 e5             	mov    rbp,rsp
  f85af0:	48 83 ec 10          	sub    rsp,0x10
  f85af4:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f85af8:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f85afc:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  f85b01:	75 0e                	jne    f85b11 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x41cd>
  f85b03:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f85b07:	48 89 c7             	mov    rdi,rax
  f85b0a:	e8 a3 fe ff ff       	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  f85b0f:	eb 22                	jmp    f85b33 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x41ef>
  f85b11:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f85b15:	48 89 c7             	mov    rdi,rax
  f85b18:	e8 bb 58 4c ff       	call   44b3d8 <strlen@plt>
  f85b1d:	48 89 c2             	mov    rdx,rax
  f85b20:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  f85b24:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f85b28:	48 89 ce             	mov    rsi,rcx
  f85b2b:	48 89 c7             	mov    rdi,rax
  f85b2e:	e8 37 ff ff ff       	call   f85a6a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4126>
  f85b33:	c9                   	leave
  f85b34:	c3                   	ret
  f85b35:	55                   	push   rbp
  f85b36:	48 89 e5             	mov    rbp,rsp
  f85b39:	48 83 ec 20          	sub    rsp,0x20
  f85b3d:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f85b41:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f85b45:	89 55 ec             	mov    DWORD PTR [rbp-0x14],edx
  f85b48:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  f85b4b:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  f85b4f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f85b53:	48 89 ce             	mov    rsi,rcx
  f85b56:	48 89 c7             	mov    rdi,rax
  f85b59:	e8 3a c9 00 00       	call   f92498 <lua_dostring@@Base+0x8b58>
  f85b5e:	c9                   	leave
  f85b5f:	c3                   	ret


# strlen intern wrapper

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8f065 <lua_dostring@@Base+0x5725>:
  f8f065:	55                   	push   rbp
  f8f066:	48 89 e5             	mov    rbp,rsp
  f8f069:	48 83 ec 10          	sub    rsp,0x10
  f8f06d:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f8f071:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f8f075:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8f079:	48 89 c7             	mov    rdi,rax
  f8f07c:	e8 57 c3 4b ff       	call   44b3d8 <strlen@plt>
  f8f081:	48 89 c2             	mov    rdx,rax
  f8f084:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  f8f088:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f08c:	48 89 ce             	mov    rsi,rcx
  f8f08f:	48 89 c7             	mov    rdi,rax
  f8f092:	e8 ca fc ff ff       	call   f8ed61 <lua_dostring@@Base+0x5421>
  f8f097:	c9                   	leave
  f8f098:	c3                   	ret


# actual string allocation and source accounting

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8ed61 <lua_dostring@@Base+0x5421>:
  f8ed61:	55                   	push   rbp
  f8ed62:	48 89 e5             	mov    rbp,rsp
  f8ed65:	53                   	push   rbx
  f8ed66:	48 83 ec 48          	sub    rsp,0x48
  f8ed6a:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  f8ed6e:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  f8ed72:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  f8ed76:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f8ed7a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  f8ed7e:	48 89 d6             	mov    rsi,rdx
  f8ed81:	48 89 c7             	mov    rdi,rax
  f8ed84:	e8 46 fd ff ff       	call   f8eacf <lua_dostring@@Base+0x518f>
  f8ed89:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  f8ed8d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ed91:	89 c2                	mov    edx,eax
  f8ed93:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8ed97:	8b 40 58             	mov    eax,DWORD PTR [rax+0x58]
  f8ed9a:	83 e8 01             	sub    eax,0x1
  f8ed9d:	21 d0                	and    eax,edx
  f8ed9f:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  f8eda2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8eda6:	48 8b 40 68          	mov    rax,QWORD PTR [rax+0x68]
  f8edaa:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f8edad:	48 63 d2             	movsxd rdx,edx
  f8edb0:	48 c1 e2 03          	shl    rdx,0x3
  f8edb4:	48 01 d0             	add    rax,rdx
  f8edb7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8edba:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8edbe:	eb 42                	jmp    f8ee02 <lua_dostring@@Base+0x54c2>
  f8edc0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8edc4:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f8edc8:	48 3b 45 b8          	cmp    rax,QWORD PTR [rbp-0x48]
  f8edcc:	75 28                	jne    f8edf6 <lua_dostring@@Base+0x54b6>
  f8edce:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8edd2:	48 8d 48 24          	lea    rcx,[rax+0x24]
  f8edd6:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f8edda:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  f8edde:	48 89 ce             	mov    rsi,rcx
  f8ede1:	48 89 c7             	mov    rdi,rax
  f8ede4:	e8 af d2 4b ff       	call   44c098 <memcmp@plt>
  f8ede9:	85 c0                	test   eax,eax
  f8edeb:	75 09                	jne    f8edf6 <lua_dostring@@Base+0x54b6>
  f8eded:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8edf1:	e9 d1 00 00 00       	jmp    f8eec7 <lua_dostring@@Base+0x5587>
  f8edf6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8edfa:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  f8edfe:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8ee02:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f8ee07:	75 b7                	jne    f8edc0 <lua_dostring@@Base+0x5480>
  f8ee09:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f8ee0d:	48 8d 50 25          	lea    rdx,[rax+0x25]
  f8ee11:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8ee15:	be 00 00 00 00       	mov    esi,0x0
  f8ee1a:	48 89 c7             	mov    rdi,rax
  f8ee1d:	e8 e6 c1 ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8ee22:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8ee26:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ee2a:	c7 40 20 00 00 00 00 	mov    DWORD PTR [rax+0x20],0x0
  f8ee31:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ee35:	48 c7 40 18 00 00 00 	mov    QWORD PTR [rax+0x18],0x0
  f8ee3c:	00 
  f8ee3d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ee41:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f8ee45:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f8ee49:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ee4d:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f8ee51:	48 89 10             	mov    QWORD PTR [rax],rdx
  f8ee54:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ee58:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  f8ee5f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ee63:	48 8d 48 24          	lea    rcx,[rax+0x24]
  f8ee67:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f8ee6b:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  f8ee6f:	48 89 c6             	mov    rsi,rax
  f8ee72:	48 89 cf             	mov    rdi,rcx
  f8ee75:	e8 4e d1 4b ff       	call   44bfc8 <memcpy@plt>
  f8ee7a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f8ee7e:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f8ee82:	c6 44 02 24 00       	mov    BYTE PTR [rdx+rax*1+0x24],0x0
  f8ee87:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8ee8b:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  f8ee92:	48 03 45 b8          	add    rax,QWORD PTR [rbp-0x48]
  f8ee96:	48 8d 50 25          	lea    rdx,[rax+0x25]
  f8ee9a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8ee9e:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  f8eea5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8eea9:	48 8d 58 58          	lea    rbx,[rax+0x58]
  f8eead:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  f8eeb0:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f8eeb4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8eeb8:	48 89 de             	mov    rsi,rbx
  f8eebb:	48 89 c7             	mov    rdi,rax
  f8eebe:	e8 f6 fd ff ff       	call   f8ecb9 <lua_dostring@@Base+0x5379>
  f8eec3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8eec7:	48 83 c4 48          	add    rsp,0x48
  f8eecb:	5b                   	pop    rbx
  f8eecc:	c9                   	leave
  f8eecd:	c3                   	ret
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
  f8ef9f:	48                   	rex.W


# global capture/pop

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f86223 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x48df>:
  f86223:	55                   	push   rbp
  f86224:	48 89 e5             	mov    rbp,rsp
  f86227:	48 83 ec 20          	sub    rsp,0x20
  f8622b:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8622f:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f86233:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f86237:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8623a:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8623e:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f86242:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f86246:	48 89 d6             	mov    rsi,rdx
  f86249:	48 89 c7             	mov    rdi,rax
  f8624c:	e8 14 8e 00 00       	call   f8f065 <lua_dostring@@Base+0x5725>
  f86251:	48 89 c2             	mov    rdx,rax
  f86254:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f86258:	48 89 d6             	mov    rsi,rdx
  f8625b:	48 89 c7             	mov    rdi,rax
  f8625e:	e8 da c9 00 00       	call   f92c3d <lua_dostring@@Base+0x92fd>
  f86263:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f86267:	48 8d 50 f0          	lea    rdx,[rax-0x10]
  f8626b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8626f:	48 89 10             	mov    QWORD PTR [rax],rdx
  f86272:	c9                   	leave
  f86273:	c3                   	ret


# same context global dispatch and value copy

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f92c3d <lua_dostring@@Base+0x92fd>:
  f92c3d:	55                   	push   rbp
  f92c3e:	48 89 e5             	mov    rbp,rsp
  f92c41:	53                   	push   rbx
  f92c42:	48 83 ec 48          	sub    rsp,0x48
  f92c46:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  f92c4a:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  f92c4e:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  f92c55:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  f92c59:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  f92c5d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92c61:	48 89 ce             	mov    rsi,rcx
  f92c64:	48 89 c7             	mov    rdi,rax
  f92c67:	e8 4e fd ff ff       	call   f929ba <lua_dostring@@Base+0x907a>
  f92c6c:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  f92c70:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92c74:	48 8b 98 88 00 00 00 	mov    rbx,QWORD PTR [rax+0x88]
  f92c7b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f92c7f:	48 89 c7             	mov    rdi,rax
  f92c82:	e8 51 d4 ff ff       	call   f900d8 <lua_dostring@@Base+0x6798>
  f92c87:	48 98                	cdqe
  f92c89:	48 c1 e0 07          	shl    rax,0x7
  f92c8d:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  f92c91:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f92c95:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f92c99:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  f92c9e:	0f 85 b5 00 00 00    	jne    f92d59 <lua_dostring@@Base+0x9419>
  f92ca4:	48 8b 05 6d 9e ef 00 	mov    rax,QWORD PTR [rip+0xef9e6d]        # 1e8cb18 <luaO_nilobject@@Base+0x90d6a8>
  f92cab:	48 39 45 d8          	cmp    QWORD PTR [rbp-0x28],rax
  f92caf:	74 34                	je     f92ce5 <lua_dostring@@Base+0x93a5>
  f92cb1:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92cb5:	8b 90 d8 00 00 00    	mov    edx,DWORD PTR [rax+0xd8]
  f92cbb:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  f92cbe:	39 c2                	cmp    edx,eax
  f92cc0:	75 23                	jne    f92ce5 <lua_dostring@@Base+0x93a5>
  f92cc2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92cc6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f92cc9:	48 8d 50 f0          	lea    rdx,[rax-0x10]
  f92ccd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f92cd1:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  f92cd4:	48 89 08             	mov    QWORD PTR [rax],rcx
  f92cd7:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
  f92cdb:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f92cdf:	90                   	nop
  f92ce0:	e9 37 01 00 00       	jmp    f92e1c <lua_dostring@@Base+0x94dc>
  f92ce5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92ce9:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f92cf0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92cf4:	8b 80 d8 00 00 00    	mov    eax,DWORD PTR [rax+0xd8]
  f92cfa:	48 63 d0             	movsxd rdx,eax
  f92cfd:	48 89 d0             	mov    rax,rdx
  f92d00:	48 01 c0             	add    rax,rax
  f92d03:	48 01 d0             	add    rax,rdx
  f92d06:	48 c1 e0 03          	shl    rax,0x3
  f92d0a:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f92d0e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f92d11:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f92d15:	c7 45 c0 03 00 00 00 	mov    DWORD PTR [rbp-0x40],0x3
  f92d1c:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  f92d20:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  f92d24:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  f92d28:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  f92d2c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92d30:	48 89 ce             	mov    rsi,rcx
  f92d33:	48 89 c7             	mov    rdi,rax
  f92d36:	e8 81 cc ff ff       	call   f8f9bc <lua_dostring@@Base+0x607c>
  f92d3b:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f92d3f:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  f92d42:	48 83 ea 10          	sub    rdx,0x10
  f92d46:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  f92d49:	48 89 08             	mov    QWORD PTR [rax],rcx
  f92d4c:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
  f92d50:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f92d54:	e9 c3 00 00 00       	jmp    f92e1c <lua_dostring@@Base+0x94dc>


# base literal and compatibility tail

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f96b4b <lua_dostring@@Base+0xd20b>:
  f96b4b:	55                   	push   rbp
  f96b4c:	48 89 e5             	mov    rbp,rsp
  f96b4f:	48 83 ec 20          	sub    rsp,0x20
  f96b53:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f96b57:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f96b5e:	eb 68                	jmp    f96bc8 <lua_dostring@@Base+0xd288>
  f96b60:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f96b63:	48 98                	cdqe
  f96b65:	48 89 c2             	mov    rdx,rax
  f96b68:	48 c1 e2 04          	shl    rdx,0x4
  f96b6c:	48 8d 05 cd 71 c8 00 	lea    rax,[rip+0xc871cd]        # 1c1dd40 <luaT_eventname@@Base+0xa0>
  f96b73:	48 8b 14 02          	mov    rdx,QWORD PTR [rdx+rax*1]
  f96b77:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f96b7b:	48 89 d6             	mov    rsi,rdx
  f96b7e:	48 89 c7             	mov    rdi,rax
  f96b81:	e8 66 ef fe ff       	call   f85aec <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x41a8>
  f96b86:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f96b8a:	ba 01 00 00 00       	mov    edx,0x1
  f96b8f:	48 8d 35 76 ff ff ff 	lea    rsi,[rip+0xffffffffffffff76]        # f96b0c <lua_dostring@@Base+0xd1cc>
  f96b96:	48 89 c7             	mov    rdi,rax
  f96b99:	e8 97 ef fe ff       	call   f85b35 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x41f1>
  f96b9e:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f96ba1:	48 98                	cdqe
  f96ba3:	48 89 c2             	mov    rdx,rax
  f96ba6:	48 c1 e2 04          	shl    rdx,0x4
  f96baa:	48 8d 05 8f 71 c8 00 	lea    rax,[rip+0xc8718f]        # 1c1dd40 <luaT_eventname@@Base+0xa0>
  f96bb1:	48 8b 14 02          	mov    rdx,QWORD PTR [rdx+rax*1]
  f96bb5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f96bb9:	48 89 d6             	mov    rsi,rdx
  f96bbc:	48 89 c7             	mov    rdi,rax
  f96bbf:	e8 5f f6 fe ff       	call   f86223 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x48df>
  f96bc4:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f96bc8:	83 7d fc 03          	cmp    DWORD PTR [rbp-0x4],0x3
  f96bcc:	7e 92                	jle    f96b60 <lua_dostring@@Base+0xd220>
  f96bce:	c9                   	leave
  f96bcf:	c3                   	ret
  f96bd0:	55                   	push   rbp
  f96bd1:	48 89 e5             	mov    rbp,rsp
  f96bd4:	48 83 ec 10          	sub    rsp,0x10
  f96bd8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f96bdc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f96be0:	ba 23 00 00 00       	mov    edx,0x23
  f96be5:	48 8d 35 94 71 c8 00 	lea    rsi,[rip+0xc87194]        # 1c1dd80 <luaT_eventname@@Base+0xe0>
  f96bec:	48 89 c7             	mov    rdi,rax
  f96bef:	e8 5f 8f 00 00       	call   f9fb53 <lua_dostring@@Base+0x16213>
  f96bf4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f96bf8:	48 8d 35 a1 99 5e 00 	lea    rsi,[rip+0x5e99a1]        # 15805a0 <luaO_nilobject@@Base+0x1130>
  f96bff:	48 89 c7             	mov    rdi,rax
  f96c02:	e8 e5 ee fe ff       	call   f85aec <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x41a8>
  f96c07:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f96c0b:	48 8d 35 96 99 5e 00 	lea    rsi,[rip+0x5e9996]        # 15805a8 <luaO_nilobject@@Base+0x1138>
  f96c12:	48 89 c7             	mov    rdi,rax
  f96c15:	e8 09 f6 fe ff       	call   f86223 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x48df>
  f96c1a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f96c1e:	48 89 c7             	mov    rdi,rax
  f96c21:	e8 25 ff ff ff       	call   f96b4b <lua_dostring@@Base+0xd20b>
  f96c26:	c9                   	leave
  f96c27:	c3                   	ret


# next unimplemented upvalue copy

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f923ae <lua_dostring@@Base+0x8a6e>:
  f923ae:	55                   	push   rbp
  f923af:	48 89 e5             	mov    rbp,rsp
  f923b2:	53                   	push   rbx
  f923b3:	48 83 ec 28          	sub    rsp,0x28
  f923b7:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f923bb:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  f923be:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  f923c1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f923c5:	89 d6                	mov    esi,edx
  f923c7:	48 89 c7             	mov    rdi,rax
  f923ca:	e8 15 79 ff ff       	call   f89ce4 <lua_dostring@@Base+0x3a4>
  f923cf:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f923d3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f923d7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f923da:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  f923dd:	48 63 d2             	movsxd rdx,edx
  f923e0:	48 c1 e2 04          	shl    rdx,0x4
  f923e4:	48 f7 da             	neg    rdx
  f923e7:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  f923eb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f923ef:	48 89 10             	mov    QWORD PTR [rax],rdx
  f923f2:	eb 37                	jmp    f9242b <lua_dostring@@Base+0x8aeb>
  f923f4:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  f923f7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f923fb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f923fe:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  f92401:	48 63 c9             	movsxd rcx,ecx
  f92404:	48 c1 e1 04          	shl    rcx,0x4
  f92408:	48 8d 0c 08          	lea    rcx,[rax+rcx*1]
  f9240c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f92410:	48 63 d2             	movsxd rdx,edx
  f92413:	48 83 c2 02          	add    rdx,0x2
  f92417:	48 c1 e2 04          	shl    rdx,0x4
  f9241b:	48 8b 19             	mov    rbx,QWORD PTR [rcx]
  f9241e:	48 89 1c 02          	mov    QWORD PTR [rdx+rax*1],rbx
  f92422:	48 8b 49 08          	mov    rcx,QWORD PTR [rcx+0x8]
  f92426:	48 89 4c 02 08       	mov    QWORD PTR [rdx+rax*1+0x8],rcx
  f9242b:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  f9242f:	0f 95 c0             	setne  al
  f92432:	83 6d d4 01          	sub    DWORD PTR [rbp-0x2c],0x1
  f92436:	84 c0                	test   al,al
  f92438:	75 ba                	jne    f923f4 <lua_dostring@@Base+0x8ab4>
  f9243a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f9243e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f92441:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f92445:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f92449:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f9244d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f92450:	c7 00 05 00 00 00    	mov    DWORD PTR [rax],0x5
  f92456:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f9245a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f9245d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f92461:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f92465:	48 39 c2             	cmp    rdx,rax
  f92468:	75 11                	jne    f9247b <lua_dostring@@Base+0x8b3b>
  f9246a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f9246e:	be 01 00 00 00       	mov    esi,0x1
  f92473:	48 89 c7             	mov    rdi,rax
  f92476:	e8 4f 68 ff ff       	call   f88cca <lua_settraphook@@Base+0x1b8c>
  f9247b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f9247f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f92482:	48 8d 50 10          	lea    rdx,[rax+0x10]
  f92486:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f9248a:	48 89 10             	mov    QWORD PTR [rax],rdx
  f9248d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f92491:	48 83 c4 28          	add    rsp,0x28
  f92495:	5b                   	pop    rbx
  f92496:	c9                   	leave
  f92497:	c3                   	ret
  f92498:	55                   	push   rbp
  f92499:	48 89 e5             	mov    rbp,rsp
  f9249c:	48 83 ec 30          	sub    rsp,0x30
  f924a0:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f924a4:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f924a8:	89 55 dc             	mov    DWORD PTR [rbp-0x24],edx
  f924ab:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  f924ae:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f924b2:	89 d6                	mov    esi,edx
  f924b4:	48 89 c7             	mov    rdi,rax
  f924b7:	e8 f2 fe ff ff       	call   f923ae <lua_dostring@@Base+0x8a6e>
  f924bc:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f924c0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f924c4:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f924c8:	48 89 10             	mov    QWORD PTR [rax],rdx
  f924cb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f924cf:	66 c7 40 18 01 00    	mov    WORD PTR [rax+0x18],0x1
  f924d5:	c9                   	leave
  f924d6:	c3                   	ret


# stack full error prefix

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


# global source tag selector

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f900d8 <lua_dostring@@Base+0x6798>:
  f900d8:	55                   	push   rbp
  f900d9:	48 89 e5             	mov    rbp,rsp
  f900dc:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f900e0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f900e4:	8b 00                	mov    eax,DWORD PTR [rax]
  f900e6:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  f900e9:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f900ec:	85 c0                	test   eax,eax
  f900ee:	74 07                	je     f900f7 <lua_dostring@@Base+0x67b7>
  f900f0:	83 f8 04             	cmp    eax,0x4
  f900f3:	74 0e                	je     f90103 <lua_dostring@@Base+0x67c3>
  f900f5:	eb 19                	jmp    f90110 <lua_dostring@@Base+0x67d0>
  f900f7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f900fb:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f900ff:	8b 00                	mov    eax,DWORD PTR [rax]
  f90101:	eb 10                	jmp    f90113 <lua_dostring@@Base+0x67d3>
  f90103:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f90107:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f9010b:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  f9010e:	eb 03                	jmp    f90113 <lua_dostring@@Base+0x67d3>
  f90110:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f90113:	c9                   	leave
  f90114:	c3                   	ret

