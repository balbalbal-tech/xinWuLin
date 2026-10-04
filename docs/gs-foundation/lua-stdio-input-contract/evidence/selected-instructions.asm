# Static inspection only. Nearby objdump symbol labels are not inferred function names.

# first stdin caller

<input>/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f992cc <lua_dostring@@Base+0xf98c>:
  f992cc:	48 8b 0d 8d 4d c8 00 	mov    rcx,QWORD PTR [rip+0xc84d8d]        # 1c1e060 <luaT_eventname@@Base+0x3c0>
  f992d3:	48 8b 05 2e 4d ef 00 	mov    rax,QWORD PTR [rip+0xef4d2e]        # 1e8e008 <stdin@GLIBC_2.2.5>
  f992da:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f992dd:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  f992e1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f992e5:	48 89 de             	mov    rsi,rbx
  f992e8:	48 89 c7             	mov    rdi,rax
  f992eb:	e8 25 e5 ff ff       	call   f97815 <lua_dostring@@Base+0xded5>


# wrapper

<input>/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f97815 <lua_dostring@@Base+0xded5>:
  f97815:	55                   	push   rbp
  f97816:	48 89 e5             	mov    rbp,rsp
  f97819:	48 83 ec 20          	sub    rsp,0x20
  f9781d:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f97821:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f97825:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  f97829:	48 89 4d e0          	mov    QWORD PTR [rbp-0x20],rcx
  f9782d:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f97831:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  f97834:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  f97838:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f9783c:	48 89 ce             	mov    rsi,rcx
  f9783f:	48 89 c7             	mov    rdi,rax
  f97842:	e8 19 e3 fe ff       	call   f85b60 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x421c>
  f97847:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f9784b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f9784f:	48 89 d6             	mov    rsi,rdx
  f97852:	48 89 c7             	mov    rdi,rax
  f97855:	e8 c9 e9 fe ff       	call   f86223 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x48df>
  f9785a:	c9                   	leave
  f9785b:	c3                   	ret


# tag validation and userdata push

<input>/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f85b60 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x421c>:
  f85b60:	55                   	push   rbp
  f85b61:	48 89 e5             	mov    rbp,rsp
  f85b64:	53                   	push   rbx
  f85b65:	48 83 ec 28          	sub    rsp,0x28
  f85b69:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f85b6d:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f85b71:	89 55 dc             	mov    DWORD PTR [rbp-0x24],edx
  f85b74:	83 7d dc ff          	cmp    DWORD PTR [rbp-0x24],0xffffffff
  f85b78:	74 36                	je     f85bb0 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x426c>
  f85b7a:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  f85b7e:	74 30                	je     f85bb0 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x426c>
  f85b80:	83 7d dc 05          	cmp    DWORD PTR [rbp-0x24],0x5
  f85b84:	7e 0f                	jle    f85b95 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4251>
  f85b86:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85b8a:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  f85b90:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  f85b93:	7d 1b                	jge    f85bb0 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x426c>
  f85b95:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  f85b98:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85b9c:	48 8d 35 5d 95 5f 00 	lea    rsi,[rip+0x5f955d]        # 157f100 <__ucl_copyright@@Base+0x20c0>
  f85ba3:	48 89 c7             	mov    rdi,rax
  f85ba6:	b8 00 00 00 00       	mov    eax,0x0
  f85bab:	e8 27 57 00 00       	call   f8b2d7 <lua_dostring@@Base+0x1997>
  f85bb0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85bb4:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  f85bb7:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  f85bba:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  f85bbe:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85bc2:	48 89 ce             	mov    rsi,rcx
  f85bc5:	48 89 c7             	mov    rdi,rax
  f85bc8:	e8 e5 93 00 00       	call   f8efb2 <lua_dostring@@Base+0x5672>
  f85bcd:	48 89 43 08          	mov    QWORD PTR [rbx+0x8],rax
  f85bd1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85bd5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f85bd8:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  f85bde:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85be2:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f85be5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85be9:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f85bed:	48 39 c2             	cmp    rdx,rax
  f85bf0:	75 11                	jne    f85c03 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x42bf>
  f85bf2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85bf6:	be 01 00 00 00       	mov    esi,0x1
  f85bfb:	48 89 c7             	mov    rdi,rax
  f85bfe:	e8 c7 30 00 00       	call   f88cca <lua_settraphook@@Base+0x1b8c>
  f85c03:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85c07:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f85c0a:	48 8d 50 10          	lea    rdx,[rax+0x10]
  f85c0e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85c12:	48 89 10             	mov    QWORD PTR [rax],rdx
  f85c15:	48 83 c4 28          	add    rsp,0x28
  f85c19:	5b                   	pop    rbx
  f85c1a:	c9                   	leave
  f85c1b:	c3                   	ret


# pointer and tag lookup

<input>/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8efb2 <lua_dostring@@Base+0x5672>:
  f8efb2:	55                   	push   rbp
  f8efb3:	48 89 e5             	mov    rbp,rsp
  f8efb6:	48 83 ec 30          	sub    rsp,0x30
  f8efba:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8efbe:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f8efc2:	89 55 dc             	mov    DWORD PTR [rbp-0x24],edx
  f8efc5:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8efc9:	48 c1 e8 03          	shr    rax,0x3
  f8efcd:	89 c2                	mov    edx,eax
  f8efcf:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8efd3:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  f8efd6:	83 e8 01             	sub    eax,0x1
  f8efd9:	21 d0                	and    eax,edx
  f8efdb:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  f8efde:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8efe2:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  f8efe9:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  f8efec:	48 63 d2             	movsxd rdx,edx
  f8efef:	48 c1 e2 03          	shl    rdx,0x3
  f8eff3:	48 01 d0             	add    rax,rdx
  f8eff6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8eff9:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8effd:	eb 31                	jmp    f8f030 <lua_dostring@@Base+0x56f0>
  f8efff:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f003:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8f007:	48 3b 45 e0          	cmp    rax,QWORD PTR [rbp-0x20]
  f8f00b:	75 17                	jne    f8f024 <lua_dostring@@Base+0x56e4>
  f8f00d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f011:	8b 00                	mov    eax,DWORD PTR [rax]
  f8f013:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  f8f016:	74 06                	je     f8f01e <lua_dostring@@Base+0x56de>
  f8f018:	83 7d dc ff          	cmp    DWORD PTR [rbp-0x24],0xffffffff
  f8f01c:	75 06                	jne    f8f024 <lua_dostring@@Base+0x56e4>
  f8f01e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f022:	eb 3f                	jmp    f8f063 <lua_dostring@@Base+0x5723>
  f8f024:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f028:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  f8f02c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f030:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f8f035:	75 c8                	jne    f8efff <lua_dostring@@Base+0x56bf>
  f8f037:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f8f03b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f03f:	be 00 00 00 00       	mov    esi,0x0
  f8f044:	48 89 c7             	mov    rdi,rax
  f8f047:	e8 82 fe ff ff       	call   f8eece <lua_dostring@@Base+0x558e>
  f8f04c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f050:	83 7d dc ff          	cmp    DWORD PTR [rbp-0x24],0xffffffff
  f8f054:	74 09                	je     f8f05f <lua_dostring@@Base+0x571f>
  f8f056:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f05a:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  f8f05d:	89 10                	mov    DWORD PTR [rax],edx
  f8f05f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f063:	c9                   	leave
  f8f064:	c3                   	ret


# userdata allocation header and insertion

<input>/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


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


# userdata insertion and resize call

<input>/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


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


# bucket resize both hash branches

<input>/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8eb3a <lua_dostring@@Base+0x51fa>:
  f8eb3a:	55                   	push   rbp
  f8eb3b:	48 89 e5             	mov    rbp,rsp
  f8eb3e:	53                   	push   rbx
  f8eb3f:	48 83 ec 58          	sub    rsp,0x58
  f8eb43:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  f8eb47:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  f8eb4b:	89 55 ac             	mov    DWORD PTR [rbp-0x54],edx
  f8eb4e:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  f8eb51:	48 98                	cdqe
  f8eb53:	48 8d 14 c5 00 00 00 	lea    rdx,[rax*8+0x0]
  f8eb5a:	00 
  f8eb5b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f8eb5f:	be 00 00 00 00       	mov    esi,0x0
  f8eb64:	48 89 c7             	mov    rdi,rax
  f8eb67:	e8 9c c4 ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8eb6c:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  f8eb70:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  f8eb77:	eb 18                	jmp    f8eb91 <lua_dostring@@Base+0x5251>
  f8eb79:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  f8eb7c:	48 98                	cdqe
  f8eb7e:	48 c1 e0 03          	shl    rax,0x3
  f8eb82:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  f8eb86:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  f8eb8d:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  f8eb91:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  f8eb94:	3b 45 ac             	cmp    eax,DWORD PTR [rbp-0x54]
  f8eb97:	7c e0                	jl     f8eb79 <lua_dostring@@Base+0x5239>
  f8eb99:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  f8eba0:	e9 9f 00 00 00       	jmp    f8ec44 <lua_dostring@@Base+0x5304>
  f8eba5:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  f8eba9:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f8ebad:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  f8ebb0:	48 63 d2             	movsxd rdx,edx
  f8ebb3:	48 c1 e2 03          	shl    rdx,0x3
  f8ebb7:	48 01 d0             	add    rax,rdx
  f8ebba:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8ebbd:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  f8ebc1:	eb 76                	jmp    f8ec39 <lua_dostring@@Base+0x52f9>
  f8ebc3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8ebc7:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  f8ebcb:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  f8ebcf:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f8ebd3:	48 83 c0 58          	add    rax,0x58
  f8ebd7:	48 3b 45 b0          	cmp    rax,QWORD PTR [rbp-0x50]
  f8ebdb:	75 09                	jne    f8ebe6 <lua_dostring@@Base+0x52a6>
  f8ebdd:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8ebe1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8ebe4:	eb 0c                	jmp    f8ebf2 <lua_dostring@@Base+0x52b2>
  f8ebe6:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8ebea:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8ebee:	48 c1 e8 03          	shr    rax,0x3
  f8ebf2:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f8ebf6:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8ebfa:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  f8ebfd:	83 ea 01             	sub    edx,0x1
  f8ec00:	21 d0                	and    eax,edx
  f8ec02:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f8ec05:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f8ec08:	48 98                	cdqe
  f8ec0a:	48 c1 e0 03          	shl    rax,0x3
  f8ec0e:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  f8ec12:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f8ec15:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8ec19:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  f8ec1d:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f8ec20:	48 98                	cdqe
  f8ec22:	48 c1 e0 03          	shl    rax,0x3
  f8ec26:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  f8ec2a:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  f8ec2e:	48 89 10             	mov    QWORD PTR [rax],rdx
  f8ec31:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ec35:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  f8ec39:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  f8ec3e:	75 83                	jne    f8ebc3 <lua_dostring@@Base+0x5283>
  f8ec40:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  f8ec44:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  f8ec48:	8b 00                	mov    eax,DWORD PTR [rax]
  f8ec4a:	3b 45 cc             	cmp    eax,DWORD PTR [rbp-0x34]
  f8ec4d:	0f 8f 52 ff ff ff    	jg     f8eba5 <lua_dostring@@Base+0x5265>
  f8ec53:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  f8ec57:	48 8b 48 10          	mov    rcx,QWORD PTR [rax+0x10]
  f8ec5b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f8ec5f:	ba 00 00 00 00       	mov    edx,0x0
  f8ec64:	48 89 ce             	mov    rsi,rcx
  f8ec67:	48 89 c7             	mov    rdi,rax
  f8ec6a:	e8 99 c3 ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8ec6f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f8ec73:	48 8b 90 b0 00 00 00 	mov    rdx,QWORD PTR [rax+0xb0]
  f8ec7a:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  f8ec7e:	8b 00                	mov    eax,DWORD PTR [rax]
  f8ec80:	8b 4d ac             	mov    ecx,DWORD PTR [rbp-0x54]
  f8ec83:	89 cb                	mov    ebx,ecx
  f8ec85:	29 c3                	sub    ebx,eax
  f8ec87:	89 d8                	mov    eax,ebx
  f8ec89:	48 98                	cdqe
  f8ec8b:	48 c1 e0 03          	shl    rax,0x3
  f8ec8f:	48 01 c2             	add    rdx,rax
  f8ec92:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f8ec96:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  f8ec9d:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  f8eca1:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  f8eca4:	89 10                	mov    DWORD PTR [rax],edx
  f8eca6:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  f8ecaa:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  f8ecae:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f8ecb2:	48 83 c4 58          	add    rsp,0x58
  f8ecb6:	5b                   	pop    rbx
  f8ecb7:	c9                   	leave
  f8ecb8:	c3                   	ret


# global set and captured pop

<input>/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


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


# explicit close helper

<input>/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f978e3 <lua_dostring@@Base+0xdfa3>:
  f978e3:	55                   	push   rbp
  f978e4:	48 89 e5             	mov    rbp,rsp
  f978e7:	48 83 ec 20          	sub    rsp,0x20
  f978eb:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f978ef:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f978f3:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  f978f7:	48 8b 05 0a 67 ef 00 	mov    rax,QWORD PTR [rip+0xef670a]        # 1e8e008 <stdin@GLIBC_2.2.5>
  f978fe:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f97901:	48 39 45 e8          	cmp    QWORD PTR [rbp-0x18],rax
  f97905:	74 20                	je     f97927 <lua_dostring@@Base+0xdfe7>
  f97907:	48 8b 05 fa 3a ef 00 	mov    rax,QWORD PTR [rip+0xef3afa]        # 1e8b408 <stdout@GLIBC_2.2.5>
  f9790e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f97911:	48 39 45 e8          	cmp    QWORD PTR [rbp-0x18],rax
  f97915:	74 10                	je     f97927 <lua_dostring@@Base+0xdfe7>
  f97917:	48 8b 05 aa 3e ef 00 	mov    rax,QWORD PTR [rip+0xef3eaa]        # 1e8b7c8 <stderr@GLIBC_2.2.5>
  f9791e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f97921:	48 39 45 e8          	cmp    QWORD PTR [rbp-0x18],rax
  f97925:	75 07                	jne    f9792e <lua_dostring@@Base+0xdfee>
  f97927:	b8 01 00 00 00       	mov    eax,0x1
  f9792c:	eb 43                	jmp    f97971 <lua_dostring@@Base+0xe031>
  f9792e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f97932:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  f97935:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  f97939:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f9793d:	48 89 ce             	mov    rsi,rcx
  f97940:	48 89 c7             	mov    rdi,rax
  f97943:	e8 18 e2 fe ff       	call   f85b60 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x421c>
  f97948:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f9794c:	8b 50 0c             	mov    edx,DWORD PTR [rax+0xc]
  f9794f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f97953:	89 d6                	mov    esi,edx
  f97955:	48 89 c7             	mov    rdi,rax
  f97958:	e8 6e ed fe ff       	call   f866cb <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4d87>
  f9795d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f97961:	48 89 c7             	mov    rdi,rax
  f97964:	e8 cf 3a 4b ff       	call   44b438 <fclose@plt>
  f97969:	85 c0                	test   eax,eax
  f9796b:	0f 94 c0             	sete   al
  f9796e:	0f b6 c0             	movzx  eax,al
  f97971:	c9                   	leave
  f97972:	c3                   	ret


# gc close helper

<input>/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f979e5 <lua_dostring@@Base+0xe0a5>:
  f979e5:	55                   	push   rbp
  f979e6:	48 89 e5             	mov    rbp,rsp
  f979e9:	48 83 ec 20          	sub    rsp,0x20
  f979ed:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f979f1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f979f5:	be ff ff ff ff       	mov    esi,0xffffffff
  f979fa:	48 89 c7             	mov    rdi,rax
  f979fd:	e8 17 de fe ff       	call   f85819 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3ed5>
  f97a02:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f97a06:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  f97a0a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f97a0e:	ba 01 00 00 00       	mov    edx,0x1
  f97a13:	48 89 ce             	mov    rsi,rcx
  f97a16:	48 89 c7             	mov    rdi,rax
  f97a19:	e8 01 fd ff ff       	call   f9771f <lua_dostring@@Base+0xdddf>
  f97a1e:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f97a22:	48 8b 05 df 65 ef 00 	mov    rax,QWORD PTR [rip+0xef65df]        # 1e8e008 <stdin@GLIBC_2.2.5>
  f97a29:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f97a2c:	48 39 45 f8          	cmp    QWORD PTR [rbp-0x8],rax
  f97a30:	74 2c                	je     f97a5e <lua_dostring@@Base+0xe11e>
  f97a32:	48 8b 05 cf 39 ef 00 	mov    rax,QWORD PTR [rip+0xef39cf]        # 1e8b408 <stdout@GLIBC_2.2.5>
  f97a39:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f97a3c:	48 39 45 f8          	cmp    QWORD PTR [rbp-0x8],rax
  f97a40:	74 1c                	je     f97a5e <lua_dostring@@Base+0xe11e>
  f97a42:	48 8b 05 7f 3d ef 00 	mov    rax,QWORD PTR [rip+0xef3d7f]        # 1e8b7c8 <stderr@GLIBC_2.2.5>
  f97a49:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f97a4c:	48 39 45 f8          	cmp    QWORD PTR [rbp-0x8],rax
  f97a50:	74 0c                	je     f97a5e <lua_dostring@@Base+0xe11e>
  f97a52:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f97a56:	48 89 c7             	mov    rdi,rax
  f97a59:	e8 da 39 4b ff       	call   44b438 <fclose@plt>
  f97a5e:	b8 00 00 00 00       	mov    eax,0x0
  f97a63:	c9                   	leave
  f97a64:	c3                   	ret


# nonstandard close retag store

<input>/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f866cb <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4d87>:
  f866cb:	55                   	push   rbp
  f866cc:	48 89 e5             	mov    rbp,rsp
  f866cf:	48 83 ec 10          	sub    rsp,0x10
  f866d3:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f866d7:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  f866da:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  f866dd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f866e1:	89 d6                	mov    esi,edx
  f866e3:	48 89 c7             	mov    rdi,rax
  f866e6:	e8 02 99 00 00       	call   f8ffed <lua_dostring@@Base+0x66ad>
  f866eb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f866ef:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f866f2:	48 83 e8 10          	sub    rax,0x10
  f866f6:	8b 00                	mov    eax,DWORD PTR [rax]
  f866f8:	85 c0                	test   eax,eax
  f866fa:	74 1c                	je     f86718 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4dd4>
  f866fc:	83 f8 04             	cmp    eax,0x4
  f866ff:	75 2d                	jne    f8672e <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4dea>
  f86701:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f86705:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f86708:	48 83 e8 10          	sub    rax,0x10
  f8670c:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f86710:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  f86713:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  f86716:	eb 49                	jmp    f86761 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4e1d>
  f86718:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8671c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8671f:	48 83 e8 10          	sub    rax,0x10
  f86723:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f86727:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  f8672a:	89 10                	mov    DWORD PTR [rax],edx
  f8672c:	eb 33                	jmp    f86761 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4e1d>
  f8672e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f86732:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f86735:	48 83 e8 10          	sub    rax,0x10
  f86739:	8b 10                	mov    edx,DWORD PTR [rax]
  f8673b:	48 8b 05 6e 6e f0 00 	mov    rax,QWORD PTR [rip+0xf06e6e]        # 1e8d5b0 <luaO_typenames@@Base+0x26f950>
  f86742:	48 63 d2             	movsxd rdx,edx
  f86745:	48 8b 14 d0          	mov    rdx,QWORD PTR [rax+rdx*8]
  f86749:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8674d:	48 8d 35 ec 89 5f 00 	lea    rsi,[rip+0x5f89ec]        # 157f140 <__ucl_copyright@@Base+0x2100>
  f86754:	48 89 c7             	mov    rdi,rax
  f86757:	b8 00 00 00 00       	mov    eax,0x0
  f8675c:	e8 76 4b 00 00       	call   f8b2d7 <lua_dostring@@Base+0x1997>
  f86761:	c9                   	leave
  f86762:	c3                   	ret


# later dependencies only

<input>/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f992f0 <lua_dostring@@Base+0xf9b0>:
  f992f0:	48 8b 0d 71 4d c8 00 	mov    rcx,QWORD PTR [rip+0xc84d71]        # 1c1e068 <luaT_eventname@@Base+0x3c8>
  f992f7:	48 8b 05 0a 21 ef 00 	mov    rax,QWORD PTR [rip+0xef210a]        # 1e8b408 <stdout@GLIBC_2.2.5>
  f992fe:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f99301:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  f99305:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f99309:	48 89 de             	mov    rsi,rbx
  f9930c:	48 89 c7             	mov    rdi,rax
  f9930f:	e8 01 e5 ff ff       	call   f97815 <lua_dostring@@Base+0xded5>
  f99314:	48 8b 05 ed 4c ef 00 	mov    rax,QWORD PTR [rip+0xef4ced]        # 1e8e008 <stdin@GLIBC_2.2.5>
  f9931b:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f9931e:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  f99322:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f99326:	48 8d 0d 4b 78 5e 00 	lea    rcx,[rip+0x5e784b]        # 1580b78 <luaO_nilobject@@Base+0x1708>
  f9932d:	48 89 de             	mov    rsi,rbx
  f99330:	48 89 c7             	mov    rdi,rax
  f99333:	e8 dd e4 ff ff       	call   f97815 <lua_dostring@@Base+0xded5>
  f99338:	48 8b 05 c9 20 ef 00 	mov    rax,QWORD PTR [rip+0xef20c9]        # 1e8b408 <stdout@GLIBC_2.2.5>
  f9933f:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f99342:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  f99346:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f9934a:	48 8d 0d 2e 78 5e 00 	lea    rcx,[rip+0x5e782e]        # 1580b7f <luaO_nilobject@@Base+0x170f>
  f99351:	48 89 de             	mov    rsi,rbx
  f99354:	48 89 c7             	mov    rdi,rax
  f99357:	e8 b9 e4 ff ff       	call   f97815 <lua_dostring@@Base+0xded5>
  f9935c:	48 8b 05 65 24 ef 00 	mov    rax,QWORD PTR [rip+0xef2465]        # 1e8b7c8 <stderr@GLIBC_2.2.5>
  f99363:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f99366:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  f9936a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f9936e:	48 8d 0d 12 78 5e 00 	lea    rcx,[rip+0x5e7812]        # 1580b87 <luaO_nilobject@@Base+0x1717>
  f99375:	48 89 de             	mov    rsi,rbx
  f99378:	48 89 c7             	mov    rdi,rax
  f9937b:	e8 95 e4 ff ff       	call   f97815 <lua_dostring@@Base+0xded5>
  f99380:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f99384:	ba 01 00 00 00       	mov    edx,0x1
  f99389:	48 8d 35 55 e6 ff ff 	lea    rsi,[rip+0xffffffffffffe655]        # f979e5 <lua_dostring@@Base+0xe0a5>
  f99390:	48 89 c7             	mov    rdi,rax
  f99393:	e8 9d c7 fe ff       	call   f85b35 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x41f1>
  f99398:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f9939c:	8b 48 08             	mov    ecx,DWORD PTR [rax+0x8]
  f9939f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f993a3:	48 8d 15 e5 77 5e 00 	lea    rdx,[rip+0x5e77e5]        # 1580b8f <luaO_nilobject@@Base+0x171f>
  f993aa:	89 ce                	mov    esi,ecx
  f993ac:	48 89 c7             	mov    rdi,rax
  f993af:	e8 5b 6e ff ff       	call   f9020f <lua_dostring@@Base+0x68cf>
  f993b4:	48 83 c4 28          	add    rsp,0x28
  f993b8:	5b                   	pop    rbx
  f993b9:	c9                   	leave
  f993ba:	c3                   	ret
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

