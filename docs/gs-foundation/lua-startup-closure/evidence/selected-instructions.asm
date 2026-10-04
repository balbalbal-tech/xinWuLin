# Bounded original evidence. Neighboring symbols do not name these functions.

# complete startup wrapper stores no executed callback

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f85b35 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x41f1>:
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

# closure wrapper assigns function and kind after push returns

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f92498 <lua_dostring@@Base+0x8b58>:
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

# actual closure capture and stack producer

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

# complete closure allocation and chain publication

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

# actual root48 null producer

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e644 <lua_dostring@@Base+0x4d04>:
  f8e644:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e648:	48 c7 40 48 00 00 00 	mov    QWORD PTR [rax+0x48],0x0
  f8e64f:	00 

# actual startup fixed identity and following global write

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e55e <lua_dostring@@Base+0x4c1e>:
  f8e55e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e562:	ba 00 00 00 00       	mov    edx,0x0
  f8e567:	48 8d 35 ba fd ff ff 	lea    rsi,[rip+0xfffffffffffffdba]        # f8e328 <lua_dostring@@Base+0x49e8>
  f8e56e:	48 89 c7             	mov    rdi,rax
  f8e571:	e8 bf 75 ff ff       	call   f85b35 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x41f1>
  f8e576:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e57a:	48 8d 35 67 12 5f 00 	lea    rsi,[rip+0x5f1267]        # 157f7e8 <luaO_nilobject@@Base+0x378>
  f8e581:	48 89 c7             	mov    rdi,rax
  f8e584:	e8 9a 7c ff ff       	call   f86223 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x48df>

# unexecuted diagnostic function body

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e328 <lua_dostring@@Base+0x49e8>:
  f8e328:	55                   	push   rbp
  f8e329:	48 89 e5             	mov    rbp,rsp
  f8e32c:	48 83 ec 20          	sub    rsp,0x20
  f8e330:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8e334:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8e338:	be 01 00 00 00       	mov    esi,0x1
  f8e33d:	48 89 c7             	mov    rdi,rax
  f8e340:	e8 b5 73 ff ff       	call   f856fa <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3db6>
  f8e345:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8e349:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f8e34e:	75 0b                	jne    f8e35b <lua_dostring@@Base+0x4a1b>
  f8e350:	48 8d 05 79 14 5f 00 	lea    rax,[rip+0x5f1479]        # 157f7d0 <luaO_nilobject@@Base+0x360>
  f8e357:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8e35b:	48 8b 05 86 bd ef 00 	mov    rax,QWORD PTR [rip+0xefbd86]        # 1e8a0e8 <fprintf_w@@Base-0x12d30>
  f8e362:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  f8e365:	48 8b 05 5c d4 ef 00 	mov    rax,QWORD PTR [rip+0xefd45c]        # 1e8b7c8 <stderr@GLIBC_2.2.5>
  f8e36c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8e36f:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f8e373:	48 8d 35 63 14 5f 00 	lea    rsi,[rip+0x5f1463]        # 157f7dd <luaO_nilobject@@Base+0x36d>
  f8e37a:	48 89 c7             	mov    rdi,rax
  f8e37d:	b8 00 00 00 00       	mov    eax,0x0
  f8e382:	ff d1                	call   rcx
  f8e384:	b8 00 00 00 00       	mov    eax,0x0
  f8e389:	c9                   	leave
  f8e38a:	c3                   	ret

# already recovered full-stack error prefix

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

# already recovered allocator normal/error boundaries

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

# actual outer protected invocation call

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e725 <lua_dostring@@Base+0x4de5>:
  f8e725:	48 8d 55 ec          	lea    rdx,[rbp-0x14]
  f8e729:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e72d:	48 8d 35 57 fc ff ff 	lea    rsi,[rip+0xfffffffffffffc57]        # f8e38b <lua_dostring@@Base+0x4a4b>
  f8e734:	48 89 c7             	mov    rdi,rax
  f8e737:	e8 61 b4 ff ff       	call   f89b9d <lua_dostring@@Base+0x25d>
  f8e73c:	85 c0                	test   eax,eax
  f8e73e:	74 13                	je     f8e753 <lua_dostring@@Base+0x4e13>
  f8e740:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e744:	48 89 c7             	mov    rdi,rax
  f8e747:	e8 27 00 00 00       	call   f8e773 <lua_dostring@@Base+0x4e33>
  f8e74c:	b8 00 00 00 00       	mov    eax,0x0
  f8e751:	eb 1e                	jmp    f8e771 <lua_dostring@@Base+0x4e31>

# actual protected function with setjmp and indirect call

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f89b9d <lua_dostring@@Base+0x25d>:
  f89b9d:	55                   	push   rbp
  f89b9e:	48 89 e5             	mov    rbp,rsp
  f89ba1:	48 81 ec 10 01 00 00 	sub    rsp,0x110
  f89ba8:	48 89 bd 08 ff ff ff 	mov    QWORD PTR [rbp-0xf8],rdi
  f89baf:	48 89 b5 00 ff ff ff 	mov    QWORD PTR [rbp-0x100],rsi
  f89bb6:	48 89 95 f8 fe ff ff 	mov    QWORD PTR [rbp-0x108],rdx
  f89bbd:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89bc4:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f89bc8:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f89bcc:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89bd3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f89bd6:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f89bda:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  f89be1:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89be8:	8b 80 d0 00 00 00    	mov    eax,DWORD PTR [rax+0xd0]
  f89bee:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  f89bf1:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  f89bf8:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89bff:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  f89c03:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  f89c07:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89c0e:	48 8d 95 10 ff ff ff 	lea    rdx,[rbp-0xf0]
  f89c15:	48 89 50 28          	mov    QWORD PTR [rax+0x28],rdx
  f89c19:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89c20:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  f89c26:	85 c0                	test   eax,eax
  f89c28:	79 21                	jns    f89c4b <lua_dostring@@Base+0x30b>
  f89c2a:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89c31:	8b 90 d8 00 00 00    	mov    edx,DWORD PTR [rax+0xd8]
  f89c37:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89c3e:	89 90 e8 00 00 00    	mov    DWORD PTR [rax+0xe8],edx
  f89c44:	c7 45 f8 01 00 00 00 	mov    DWORD PTR [rbp-0x8],0x1
  f89c4b:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  f89c52:	48 89 c7             	mov    rdi,rax
  f89c55:	e8 8e 13 4c ff       	call   44afe8 <_setjmp@plt>
  f89c5a:	85 c0                	test   eax,eax
  f89c5c:	75 1f                	jne    f89c7d <lua_dostring@@Base+0x33d>
  f89c5e:	48 8b 8d f8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x108]
  f89c65:	48 8b 95 08 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xf8]
  f89c6c:	48 8b 85 00 ff ff ff 	mov    rax,QWORD PTR [rbp-0x100]
  f89c73:	48 89 ce             	mov    rsi,rcx
  f89c76:	48 89 d7             	mov    rdi,rdx
  f89c79:	ff d0                	call   rax
  f89c7b:	eb 3c                	jmp    f89cb9 <lua_dostring@@Base+0x379>
  f89c7d:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89c84:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  f89c87:	89 90 d0 00 00 00    	mov    DWORD PTR [rax+0xd0],edx
  f89c8d:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89c94:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f89c98:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f89c9c:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89ca3:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f89ca7:	48 89 10             	mov    QWORD PTR [rax],rdx
  f89caa:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89cb1:	48 89 c7             	mov    rdi,rax
  f89cb4:	e8 bf f0 ff ff       	call   f88d78 <lua_settraphook@@Base+0x1c3a>
  f89cb9:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f89cbd:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89cc4:	48 89 50 28          	mov    QWORD PTR [rax+0x28],rdx
  f89cc8:	83 7d f8 00          	cmp    DWORD PTR [rbp-0x8],0x0
  f89ccc:	74 11                	je     f89cdf <lua_dostring@@Base+0x39f>
  f89cce:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89cd5:	c7 80 e8 00 00 00 ff 	mov    DWORD PTR [rax+0xe8],0xffffffff
  f89cdc:	ff ff ff 
  f89cdf:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  f89ce2:	c9                   	leave
  f89ce3:	c3                   	ret
