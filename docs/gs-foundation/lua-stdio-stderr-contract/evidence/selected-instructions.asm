; stderr-and-following-boundary

SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f9935c <lua_dostring@@Base+0xfa1c>:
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

; stdio-wrapper

SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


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

; userdata-stack-push

SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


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

; external-header-and-lookup

SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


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

; userdata-bucket-insert

SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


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

; fresh-node-allocation

SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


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

; count-rehash-and-key-placement

SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8f819 <lua_dostring@@Base+0x5ed9>:
  f8f819:	55                   	push   rbp
  f8f81a:	48 89 e5             	mov    rbp,rsp
  f8f81d:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f8f821:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f825:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8f828:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8f82c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f830:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f8f833:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  f8f836:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  f8f83d:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f8f844:	eb 28                	jmp    f8f86e <lua_dostring@@Base+0x5f2e>
  f8f846:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f8f849:	48 63 d0             	movsxd rdx,eax
  f8f84c:	48 89 d0             	mov    rax,rdx
  f8f84f:	48 c1 e0 02          	shl    rax,0x2
  f8f853:	48 01 d0             	add    rax,rdx
  f8f856:	48 c1 e0 03          	shl    rax,0x3
  f8f85a:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  f8f85e:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  f8f861:	83 f8 01             	cmp    eax,0x1
  f8f864:	74 04                	je     f8f86a <lua_dostring@@Base+0x5f2a>
  f8f866:	83 45 f8 01          	add    DWORD PTR [rbp-0x8],0x1
  f8f86a:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f8f86e:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f8f871:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  f8f874:	7c d0                	jl     f8f846 <lua_dostring@@Base+0x5f06>
  f8f876:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  f8f879:	c9                   	leave
  f8f87a:	c3                   	ret
  f8f87b:	55                   	push   rbp
  f8f87c:	48 89 e5             	mov    rbp,rsp
  f8f87f:	48 83 ec 30          	sub    rsp,0x30
  f8f883:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f8f887:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  f8f88b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f88f:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f8f892:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  f8f895:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f899:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8f89c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8f8a0:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f8a4:	48 89 c7             	mov    rdi,rax
  f8f8a7:	e8 6d ff ff ff       	call   f8f819 <lua_dostring@@Base+0x5ed9>
  f8f8ac:	89 45 f0             	mov    DWORD PTR [rbp-0x10],eax
  f8f8af:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f8f8b2:	8d 50 03             	lea    edx,[rax+0x3]
  f8f8b5:	85 c0                	test   eax,eax
  f8f8b7:	0f 48 c2             	cmovs  eax,edx
  f8f8ba:	c1 f8 02             	sar    eax,0x2
  f8f8bd:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f8f8c0:	89 d1                	mov    ecx,edx
  f8f8c2:	29 c1                	sub    ecx,eax
  f8f8c4:	89 c8                	mov    eax,ecx
  f8f8c6:	3b 45 f0             	cmp    eax,DWORD PTR [rbp-0x10]
  f8f8c9:	7f 1e                	jg     f8f8e9 <lua_dostring@@Base+0x5fa9>
  f8f8cb:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f8f8ce:	48 98                	cdqe
  f8f8d0:	48 8d 14 00          	lea    rdx,[rax+rax*1]
  f8f8d4:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  f8f8d8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f8dc:	48 89 ce             	mov    rsi,rcx
  f8f8df:	48 89 c7             	mov    rdi,rax
  f8f8e2:	e8 a0 fc ff ff       	call   f8f587 <lua_dostring@@Base+0x5c47>
  f8f8e7:	eb 52                	jmp    f8f93b <lua_dostring@@Base+0x5ffb>
  f8f8e9:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f8f8ec:	8d 50 03             	lea    edx,[rax+0x3]
  f8f8ef:	85 c0                	test   eax,eax
  f8f8f1:	0f 48 c2             	cmovs  eax,edx
  f8f8f4:	c1 f8 02             	sar    eax,0x2
  f8f8f7:	3b 45 f0             	cmp    eax,DWORD PTR [rbp-0x10]
  f8f8fa:	7c 26                	jl     f8f922 <lua_dostring@@Base+0x5fe2>
  f8f8fc:	83 7d e4 04          	cmp    DWORD PTR [rbp-0x1c],0x4
  f8f900:	7e 20                	jle    f8f922 <lua_dostring@@Base+0x5fe2>
  f8f902:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f8f905:	48 98                	cdqe
  f8f907:	48 89 c2             	mov    rdx,rax
  f8f90a:	48 d1 ea             	shr    rdx,1
  f8f90d:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  f8f911:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f915:	48 89 ce             	mov    rsi,rcx
  f8f918:	48 89 c7             	mov    rdi,rax
  f8f91b:	e8 67 fc ff ff       	call   f8f587 <lua_dostring@@Base+0x5c47>
  f8f920:	eb 19                	jmp    f8f93b <lua_dostring@@Base+0x5ffb>
  f8f922:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f8f925:	48 63 d0             	movsxd rdx,eax
  f8f928:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  f8f92c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f930:	48 89 ce             	mov    rsi,rcx
  f8f933:	48 89 c7             	mov    rdi,rax
  f8f936:	e8 4c fc ff ff       	call   f8f587 <lua_dostring@@Base+0x5c47>
  f8f93b:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  f8f942:	eb 56                	jmp    f8f99a <lua_dostring@@Base+0x605a>
  f8f944:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  f8f947:	48 63 d0             	movsxd rdx,eax
  f8f94a:	48 89 d0             	mov    rax,rdx
  f8f94d:	48 c1 e0 02          	shl    rax,0x2
  f8f951:	48 01 d0             	add    rax,rdx
  f8f954:	48 c1 e0 03          	shl    rax,0x3
  f8f958:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  f8f95c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f960:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f964:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  f8f967:	83 f8 01             	cmp    eax,0x1
  f8f96a:	74 2a                	je     f8f996 <lua_dostring@@Base+0x6056>
  f8f96c:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f8f970:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  f8f974:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f978:	48 89 ce             	mov    rsi,rcx
  f8f97b:	48 89 c7             	mov    rdi,rax
  f8f97e:	e8 39 00 00 00       	call   f8f9bc <lua_dostring@@Base+0x607c>
  f8f983:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f8f987:	48 8b 4a 10          	mov    rcx,QWORD PTR [rdx+0x10]
  f8f98b:	48 89 08             	mov    QWORD PTR [rax],rcx
  f8f98e:	48 8b 52 18          	mov    rdx,QWORD PTR [rdx+0x18]
  f8f992:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f8f996:	83 45 f4 01          	add    DWORD PTR [rbp-0xc],0x1
  f8f99a:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  f8f99d:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  f8f9a0:	7c a2                	jl     f8f944 <lua_dostring@@Base+0x6004>
  f8f9a2:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  f8f9a6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f9aa:	ba 00 00 00 00       	mov    edx,0x0
  f8f9af:	48 89 ce             	mov    rsi,rcx
  f8f9b2:	48 89 c7             	mov    rdi,rax
  f8f9b5:	e8 4e b6 ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8f9ba:	c9                   	leave
  f8f9bb:	c3                   	ret
  f8f9bc:	55                   	push   rbp
  f8f9bd:	48 89 e5             	mov    rbp,rsp
  f8f9c0:	48 83 ec 40          	sub    rsp,0x40
  f8f9c4:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f8f9c8:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  f8f9cc:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  f8f9d0:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  f8f9d4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f9d8:	48 89 d6             	mov    rsi,rdx
  f8f9db:	48 89 c7             	mov    rdi,rax
  f8f9de:	e8 f9 f6 ff ff       	call   f8f0dc <lua_dostring@@Base+0x579c>
  f8f9e3:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8f9e7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f9eb:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8f9ef:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f8f9f4:	75 13                	jne    f8fa09 <lua_dostring@@Base+0x60c9>
  f8f9f6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f9fa:	48 8d 35 17 fe 5e 00 	lea    rsi,[rip+0x5efe17]        # 157f818 <luaO_nilobject@@Base+0x3a8>
  f8fa01:	48 89 c7             	mov    rdi,rax
  f8fa04:	e8 2f a0 ff ff       	call   f89a38 <lua_dostring@@Base+0xf8>
  f8fa09:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f8fa0d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8fa11:	48 89 d6             	mov    rsi,rdx
  f8fa14:	48 89 c7             	mov    rdi,rax
  f8fa17:	e8 aa b6 ff ff       	call   f8b0c6 <lua_dostring@@Base+0x1786>
  f8fa1c:	85 c0                	test   eax,eax
  f8fa1e:	74 0d                	je     f8fa2d <lua_dostring@@Base+0x60ed>
  f8fa20:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8fa24:	48 83 c0 10          	add    rax,0x10
  f8fa28:	e9 69 01 00 00       	jmp    f8fb96 <lua_dostring@@Base+0x6256>
  f8fa2d:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8fa31:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f8fa35:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8fa39:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  f8fa3e:	75 c9                	jne    f8fa09 <lua_dostring@@Base+0x60c9>
  f8fa40:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fa44:	8b 00                	mov    eax,DWORD PTR [rax]
  f8fa46:	83 f8 01             	cmp    eax,0x1
  f8fa49:	0f 84 c3 00 00 00    	je     f8fb12 <lua_dostring@@Base+0x61d2>
  f8fa4f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fa53:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f8fa57:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8fa5b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fa5f:	48 3b 45 f0          	cmp    rax,QWORD PTR [rbp-0x10]
  f8fa63:	0f 86 85 00 00 00    	jbe    f8faee <lua_dostring@@Base+0x61ae>
  f8fa69:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f8fa6d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fa71:	48 89 d6             	mov    rsi,rdx
  f8fa74:	48 89 c7             	mov    rdi,rax
  f8fa77:	e8 60 f6 ff ff       	call   f8f0dc <lua_dostring@@Base+0x579c>
  f8fa7c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8fa80:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8fa84:	48 3b 45 e8          	cmp    rax,QWORD PTR [rbp-0x18]
  f8fa88:	74 64                	je     f8faee <lua_dostring@@Base+0x61ae>
  f8fa8a:	eb 0c                	jmp    f8fa98 <lua_dostring@@Base+0x6158>
  f8fa8c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8fa90:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f8fa94:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8fa98:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8fa9c:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f8faa0:	48 3b 45 e8          	cmp    rax,QWORD PTR [rbp-0x18]
  f8faa4:	75 e6                	jne    f8fa8c <lua_dostring@@Base+0x614c>
  f8faa6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8faaa:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f8faae:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f8fab2:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8fab6:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f8faba:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  f8fabd:	48 89 08             	mov    QWORD PTR [rax],rcx
  f8fac0:	48 8b 4a 08          	mov    rcx,QWORD PTR [rdx+0x8]
  f8fac4:	48 89 48 08          	mov    QWORD PTR [rax+0x8],rcx
  f8fac8:	48 8b 4a 10          	mov    rcx,QWORD PTR [rdx+0x10]
  f8facc:	48 89 48 10          	mov    QWORD PTR [rax+0x10],rcx
  f8fad0:	48 8b 4a 18          	mov    rcx,QWORD PTR [rdx+0x18]
  f8fad4:	48 89 48 18          	mov    QWORD PTR [rax+0x18],rcx
  f8fad8:	48 8b 52 20          	mov    rdx,QWORD PTR [rdx+0x20]
  f8fadc:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f8fae0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fae4:	48 c7 40 20 00 00 00 	mov    QWORD PTR [rax+0x20],0x0
  f8faeb:	00 
  f8faec:	eb 24                	jmp    f8fb12 <lua_dostring@@Base+0x61d2>
  f8faee:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8faf2:	48 8b 50 20          	mov    rdx,QWORD PTR [rax+0x20]
  f8faf6:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8fafa:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f8fafe:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fb02:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f8fb06:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f8fb0a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8fb0e:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8fb12:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fb16:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  f8fb1a:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  f8fb1d:	48 89 08             	mov    QWORD PTR [rax],rcx
  f8fb20:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
  f8fb24:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f8fb28:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fb2c:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f8fb30:	8b 00                	mov    eax,DWORD PTR [rax]
  f8fb32:	83 f8 01             	cmp    eax,0x1
  f8fb35:	75 0a                	jne    f8fb41 <lua_dostring@@Base+0x6201>
  f8fb37:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fb3b:	48 83 c0 10          	add    rax,0x10
  f8fb3f:	eb 55                	jmp    f8fb96 <lua_dostring@@Base+0x6256>
  f8fb41:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fb45:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  f8fb49:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fb4d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8fb50:	48 39 c2             	cmp    rdx,rax
  f8fb53:	74 16                	je     f8fb6b <lua_dostring@@Base+0x622b>
  f8fb55:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fb59:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f8fb5d:	48 8d 50 d8          	lea    rdx,[rax-0x28]
  f8fb61:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fb65:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f8fb69:	eb bd                	jmp    f8fb28 <lua_dostring@@Base+0x61e8>
  f8fb6b:	90                   	nop
  f8fb6c:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  f8fb70:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8fb74:	48 89 d6             	mov    rsi,rdx
  f8fb77:	48 89 c7             	mov    rdi,rax
  f8fb7a:	e8 fc fc ff ff       	call   f8f87b <lua_dostring@@Base+0x5f3b>
  f8fb7f:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  f8fb83:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  f8fb87:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8fb8b:	48 89 ce             	mov    rsi,rcx
  f8fb8e:	48 89 c7             	mov    rdi,rax
  f8fb91:	e8 26 fe ff ff       	call   f8f9bc <lua_dostring@@Base+0x607c>
  f8fb96:	c9                   	leave
  f8fb97:	c3                   	ret

; global-capture-and-pop

SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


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

; global-tag-dispatch-and-value-copy

SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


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

; string-key-main-position

SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8f0dc <lua_dostring@@Base+0x579c>:
  f8f0dc:	55                   	push   rbp
  f8f0dd:	48 89 e5             	mov    rbp,rsp
  f8f0e0:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8f0e4:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f8f0e8:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f0ec:	8b 00                	mov    eax,DWORD PTR [rax]
  f8f0ee:	83 f8 07             	cmp    eax,0x7
  f8f0f1:	0f 87 8d 00 00 00    	ja     f8f184 <lua_dostring@@Base+0x5844>
  f8f0f7:	89 c0                	mov    eax,eax
  f8f0f9:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  f8f100:	00 
  f8f101:	48 8d 05 f0 06 5f 00 	lea    rax,[rip+0x5f06f0]        # 157f7f8 <luaO_nilobject@@Base+0x388>
  f8f108:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  f8f10b:	48 63 d0             	movsxd rdx,eax
  f8f10e:	48 8d 05 e3 06 5f 00 	lea    rax,[rip+0x5f06e3]        # 157f7f8 <luaO_nilobject@@Base+0x388>
  f8f115:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f8f119:	ff e0                	jmp    rax
  f8f11b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f11f:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8f123:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f127:	eb 62                	jmp    f8f18b <lua_dostring@@Base+0x584b>
  f8f129:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f12d:	f2 0f 10 40 08       	movsd  xmm0,QWORD PTR [rax+0x8]
  f8f132:	f2 48 0f 2c c0       	cvttsd2si rax,xmm0
  f8f137:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f13b:	eb 4e                	jmp    f8f18b <lua_dostring@@Base+0x584b>
  f8f13d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f141:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8f145:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8f148:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f14c:	eb 3d                	jmp    f8f18b <lua_dostring@@Base+0x584b>
  f8f14e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f152:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8f156:	48 c1 e8 03          	shr    rax,0x3
  f8f15a:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f15e:	eb 2b                	jmp    f8f18b <lua_dostring@@Base+0x584b>
  f8f160:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f164:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8f168:	48 c1 e8 03          	shr    rax,0x3
  f8f16c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f170:	eb 19                	jmp    f8f18b <lua_dostring@@Base+0x584b>
  f8f172:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f176:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8f17a:	48 c1 e8 03          	shr    rax,0x3
  f8f17e:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f182:	eb 07                	jmp    f8f18b <lua_dostring@@Base+0x584b>
  f8f184:	b8 00 00 00 00       	mov    eax,0x0
  f8f189:	eb 2c                	jmp    f8f1b7 <lua_dostring@@Base+0x5877>
  f8f18b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f18f:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  f8f192:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f196:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f8f199:	83 e8 01             	sub    eax,0x1
  f8f19c:	48 98                	cdqe
  f8f19e:	48 89 c2             	mov    rdx,rax
  f8f1a1:	48 23 55 f8          	and    rdx,QWORD PTR [rbp-0x8]
  f8f1a5:	48 89 d0             	mov    rax,rdx
  f8f1a8:	48 c1 e0 02          	shl    rax,0x2
  f8f1ac:	48 01 d0             	add    rax,rdx
  f8f1af:	48 c1 e0 03          	shl    rax,0x3
  f8f1b3:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8f1b7:	c9                   	leave
  f8f1b8:	c3                   	ret

; string-intern

SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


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

; future-event-registration-not-executed

SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f9020f <lua_dostring@@Base+0x68cf>:
  f9020f:	55                   	push   rbp
  f90210:	48 89 e5             	mov    rbp,rsp
  f90213:	53                   	push   rbx
  f90214:	48 83 ec 38          	sub    rsp,0x38
  f90218:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f9021c:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  f9021f:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  f90223:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  f90226:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  f9022a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f9022e:	48 89 ce             	mov    rsi,rcx
  f90231:	48 89 c7             	mov    rdi,rax
  f90234:	e8 ce fa ff ff       	call   f8fd07 <lua_dostring@@Base+0x63c7>
  f90239:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f9023c:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  f9023f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f90243:	89 d6                	mov    esi,edx
  f90245:	48 89 c7             	mov    rdi,rax
  f90248:	e8 5f fd ff ff       	call   f8ffac <lua_dostring@@Base+0x666c>
  f9024d:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  f90250:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  f90253:	89 d6                	mov    esi,edx
  f90255:	89 c7                	mov    edi,eax
  f90257:	e8 3a fb ff ff       	call   f8fd96 <lua_dostring@@Base+0x6456>
  f9025c:	85 c0                	test   eax,eax
  f9025e:	75 59                	jne    f902b9 <lua_dostring@@Base+0x6979>
  f90260:	83 7d d4 04          	cmp    DWORD PTR [rbp-0x2c],0x4
  f90264:	74 06                	je     f9026c <lua_dostring@@Base+0x692c>
  f90266:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  f9026a:	75 09                	jne    f90275 <lua_dostring@@Base+0x6935>
  f9026c:	48 8d 05 78 f7 5e 00 	lea    rax,[rip+0x5ef778]        # 157f9eb <luaO_nilobject@@Base+0x57b>
  f90273:	eb 07                	jmp    f9027c <lua_dostring@@Base+0x693c>
  f90275:	48 8d 05 1e f7 5e 00 	lea    rax,[rip+0x5ef71e]        # 157f99a <luaO_nilobject@@Base+0x52a>
  f9027c:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  f9027f:	48 8b 15 2a d3 ef 00 	mov    rdx,QWORD PTR [rip+0xefd32a]        # 1e8d5b0 <luaO_typenames@@Base+0x26f950>
  f90286:	48 63 c9             	movsxd rcx,ecx
  f90289:	48 8b 0c ca          	mov    rcx,QWORD PTR [rdx+rcx*8]
  f9028d:	8b 5d ec             	mov    ebx,DWORD PTR [rbp-0x14]
  f90290:	48 8b 15 19 d0 ef 00 	mov    rdx,QWORD PTR [rip+0xefd019]        # 1e8d2b0 <luaT_eventname@@Base+0x26f610>
  f90297:	48 63 db             	movsxd rbx,ebx
  f9029a:	48 8b 14 da          	mov    rdx,QWORD PTR [rdx+rbx*8]
  f9029e:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  f902a2:	49 89 c0             	mov    r8,rax
  f902a5:	48 8d 35 54 f7 5e 00 	lea    rsi,[rip+0x5ef754]        # 157fa00 <luaO_nilobject@@Base+0x590>
  f902ac:	48 89 df             	mov    rdi,rbx
  f902af:	b8 00 00 00 00       	mov    eax,0x0
  f902b4:	e8 1e b0 ff ff       	call   f8b2d7 <lua_dostring@@Base+0x1997>
  f902b9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f902bd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f902c0:	48 83 e8 10          	sub    rax,0x10
  f902c4:	8b 00                	mov    eax,DWORD PTR [rax]
  f902c6:	83 f8 01             	cmp    eax,0x1
  f902c9:	74 07                	je     f902d2 <lua_dostring@@Base+0x6992>
  f902cb:	83 f8 05             	cmp    eax,0x5
  f902ce:	74 2a                	je     f902fa <lua_dostring@@Base+0x69ba>
  f902d0:	eb 5c                	jmp    f9032e <lua_dostring@@Base+0x69ee>
  f902d2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f902d6:	48 8b 80 88 00 00 00 	mov    rax,QWORD PTR [rax+0x88]
  f902dd:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  f902e0:	48 63 d2             	movsxd rdx,edx
  f902e3:	48 c1 e2 07          	shl    rdx,0x7
  f902e7:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  f902eb:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f902ee:	48 98                	cdqe
  f902f0:	48 c7 04 c2 00 00 00 	mov    QWORD PTR [rdx+rax*8],0x0
  f902f7:	00 
  f902f8:	eb 47                	jmp    f90341 <lua_dostring@@Base+0x6a01>
  f902fa:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f902fe:	48 8b 80 88 00 00 00 	mov    rax,QWORD PTR [rax+0x88]
  f90305:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  f90308:	48 63 d2             	movsxd rdx,edx
  f9030b:	48 c1 e2 07          	shl    rdx,0x7
  f9030f:	48 8d 0c 10          	lea    rcx,[rax+rdx*1]
  f90313:	8b 5d ec             	mov    ebx,DWORD PTR [rbp-0x14]
  f90316:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f9031a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f9031d:	48 83 e8 10          	sub    rax,0x10
  f90321:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f90325:	48 63 c3             	movsxd rax,ebx
  f90328:	48 89 14 c1          	mov    QWORD PTR [rcx+rax*8],rdx
  f9032c:	eb 13                	jmp    f90341 <lua_dostring@@Base+0x6a01>
  f9032e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f90332:	48 8d 35 ff f6 5e 00 	lea    rsi,[rip+0x5ef6ff]        # 157fa38 <luaO_nilobject@@Base+0x5c8>
  f90339:	48 89 c7             	mov    rdi,rax
  f9033c:	e8 f7 96 ff ff       	call   f89a38 <lua_dostring@@Base+0xf8>
  f90341:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f90345:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f90348:	48 8d 50 f0          	lea    rdx,[rax-0x10]
  f9034c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f90350:	48 89 10             	mov    QWORD PTR [rax],rdx
  f90353:	48 83 c4 38          	add    rsp,0x38
  f90357:	5b                   	pop    rbx
  f90358:	c9                   	leave
  f90359:	c3                   	ret

; enclosing-library-return-not-reached

SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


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

; source-string-hash

SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8eacf <lua_dostring@@Base+0x518f>:
  f8eacf:	55                   	push   rbp
  f8ead0:	48 89 e5             	mov    rbp,rsp
  f8ead3:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8ead7:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f8eadb:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8eadf:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8eae3:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8eae7:	48 c1 e8 05          	shr    rax,0x5
  f8eaeb:	48 83 c8 01          	or     rax,0x1
  f8eaef:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8eaf3:	eb 35                	jmp    f8eb2a <lua_dostring@@Base+0x51ea>
  f8eaf5:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8eaf9:	48 89 c2             	mov    rdx,rax
  f8eafc:	48 c1 e2 05          	shl    rdx,0x5
  f8eb00:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8eb04:	48 c1 e8 02          	shr    rax,0x2
  f8eb08:	48 01 c2             	add    rdx,rax
  f8eb0b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8eb0f:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f8eb12:	0f b6 c0             	movzx  eax,al
  f8eb15:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f8eb19:	48 31 45 f0          	xor    QWORD PTR [rbp-0x10],rax
  f8eb1d:	48 83 45 e8 01       	add    QWORD PTR [rbp-0x18],0x1
  f8eb22:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8eb26:	48 29 45 e0          	sub    QWORD PTR [rbp-0x20],rax
  f8eb2a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8eb2e:	48 3b 45 f8          	cmp    rax,QWORD PTR [rbp-0x8]
  f8eb32:	73 c1                	jae    f8eaf5 <lua_dostring@@Base+0x51b5>
  f8eb34:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8eb38:	c9                   	leave
  f8eb39:	c3                   	ret
