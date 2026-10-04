# next caller and GC boundary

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

# same wrapper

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

# push captured slot/type/top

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

# payload/tag lookup and miss allocation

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

# count-driven userdata growth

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

# userdata/string bucket resize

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

# key insertion/free scan

<input>/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8f9bc <lua_dostring@@Base+0x607c>:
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

# non-nil count and capacity selection

<input>/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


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
