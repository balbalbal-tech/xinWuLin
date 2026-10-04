# Fixed original static evidence. Nearby symbol labels are not recovered function names.

# userdata nine-entry caller and following reference boundary

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f991fb <lua_dostring@@Base+0xf8bb>:
  f991fb:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  f99202:	eb 67                	jmp    f9926b <lua_dostring@@Base+0xf92b>
  f99204:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f99208:	be ff ff ff ff       	mov    esi,0xffffffff
  f9920d:	48 89 c7             	mov    rdi,rax
  f99210:	e8 50 c1 fe ff       	call   f85365 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3a21>
  f99215:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f99218:	89 c0                	mov    eax,eax
  f9921a:	48 89 c2             	mov    rdx,rax
  f9921d:	48 c1 e2 04          	shl    rdx,0x4
  f99221:	48 8d 05 18 4f c8 00 	lea    rax,[rip+0xc84f18]        # 1c1e140 <luaT_eventname@@Base+0x4a0>
  f99228:	48 8b 4c 02 08       	mov    rcx,QWORD PTR [rdx+rax*1+0x8]
  f9922d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f99231:	ba 01 00 00 00       	mov    edx,0x1
  f99236:	48 89 ce             	mov    rsi,rcx
  f99239:	48 89 c7             	mov    rdi,rax
  f9923c:	e8 f4 c8 fe ff       	call   f85b35 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x41f1>
  f99241:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f99244:	89 c0                	mov    eax,eax
  f99246:	48 89 c2             	mov    rdx,rax
  f99249:	48 c1 e2 04          	shl    rdx,0x4
  f9924d:	48 8d 05 ec 4e c8 00 	lea    rax,[rip+0xc84eec]        # 1c1e140 <luaT_eventname@@Base+0x4a0>
  f99254:	48 8b 14 02          	mov    rdx,QWORD PTR [rdx+rax*1]
  f99258:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f9925c:	48 89 d6             	mov    rsi,rdx
  f9925f:	48 89 c7             	mov    rdi,rax
  f99262:	e8 bc cf fe ff       	call   f86223 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x48df>
  f99267:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  f9926b:	83 7d ec 08          	cmp    DWORD PTR [rbp-0x14],0x8
  f9926f:	76 93                	jbe    f99204 <lua_dostring@@Base+0xf8c4>
  f99271:	48 8b 15 e8 4d c8 00 	mov    rdx,QWORD PTR [rip+0xc84de8]        # 1c1e060 <luaT_eventname@@Base+0x3c0>
  f99278:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f9927c:	48 89 d6             	mov    rsi,rdx
  f9927f:	48 89 c7             	mov    rdi,rax
  f99282:	e8 65 c8 fe ff       	call   f85aec <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x41a8>
  f99287:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f9928b:	be 01 00 00 00       	mov    esi,0x1
  f99290:	48 89 c7             	mov    rdi,rax
  f99293:	e8 df d1 fe ff       	call   f86477 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4b33>
  f99298:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f9929c:	89 02                	mov    DWORD PTR [rdx],eax


# actual negative stack index resolution

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f84bcc <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3288>:
  f84bcc:	55                   	push   rbp
  f84bcd:	48 89 e5             	mov    rbp,rsp
  f84bd0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f84bd4:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  f84bd7:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  f84bdb:	78 1b                	js     f84bf8 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x32b4>
  f84bdd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f84be1:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f84be5:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  f84be8:	48 63 d2             	movsxd rdx,edx
  f84beb:	48 83 ea 01          	sub    rdx,0x1
  f84bef:	48 c1 e2 04          	shl    rdx,0x4
  f84bf3:	48 01 d0             	add    rax,rdx
  f84bf6:	eb 14                	jmp    f84c0c <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x32c8>
  f84bf8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f84bfc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f84bff:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  f84c02:	48 63 d2             	movsxd rdx,edx
  f84c05:	48 c1 e2 04          	shl    rdx,0x4
  f84c09:	48 01 d0             	add    rax,rdx
  f84c0c:	c9                   	leave
  f84c0d:	c3                   	ret


# two-word stack duplication and limit order

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f85365 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3a21>:
  f85365:	55                   	push   rbp
  f85366:	48 89 e5             	mov    rbp,rsp
  f85369:	53                   	push   rbx
  f8536a:	48 83 ec 18          	sub    rsp,0x18
  f8536e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f85372:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  f85375:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85379:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  f8537c:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f8537f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f85383:	89 d6                	mov    esi,edx
  f85385:	48 89 c7             	mov    rdi,rax
  f85388:	e8 3f f8 ff ff       	call   f84bcc <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3288>
  f8538d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f85390:	48 89 13             	mov    QWORD PTR [rbx],rdx
  f85393:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f85397:	48 89 43 08          	mov    QWORD PTR [rbx+0x8],rax
  f8539b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8539f:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f853a2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f853a6:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f853aa:	48 39 c2             	cmp    rdx,rax
  f853ad:	75 11                	jne    f853c0 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3a7c>
  f853af:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f853b3:	be 01 00 00 00       	mov    esi,0x1
  f853b8:	48 89 c7             	mov    rdi,rax
  f853bb:	e8 0a 39 00 00       	call   f88cca <lua_settraphook@@Base+0x1b8c>
  f853c0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f853c4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f853c7:	48 8d 50 10          	lea    rdx,[rax+0x10]
  f853cb:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f853cf:	48 89 10             	mov    QWORD PTR [rax],rdx
  f853d2:	48 83 c4 18          	add    rsp,0x18
  f853d6:	5b                   	pop    rbx
  f853d7:	c9                   	leave
  f853d8:	c3                   	ret


# closure nup wrapper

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


# closure allocation publication and charge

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


# one-upvalue consume copy and function writes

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


# global assignment captured pop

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


# string C wrapper and push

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


# global actual value copy layers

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
  f92d54:	e9                   	.byte 0xe9


# key-placement collision and relocation

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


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
  f8fb8e:	48                   	rex.W
  f8fb8f:	89                   	.byte 0x89

