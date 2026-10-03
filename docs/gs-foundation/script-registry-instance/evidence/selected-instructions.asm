# Static original selected instructions. Nearest symbol plus offset is not a recovered method name.

# global receiver constructor argument

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004b9b66 <Decrypt@@Base+0xc397>:
  4b9b66:	be 10 27 00 00       	mov    esi,0x2710
  4b9b6b:	48 8b 05 2e 37 9d 01 	mov    rax,QWORD PTR [rip+0x19d372e]        # 1e8d2a0 <g_LuaScript@@Base-0x283de0>
  4b9b72:	48 89 c7             	mov    rdi,rax
  4b9b75:	e8 4a bd 23 00       	call   6f58c4 <_ZN12KSubWorldSetD1Ev@@Base+0xebae>

# sort wrapper constructor

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006f58c4 <_ZN12KSubWorldSetD1Ev@@Base+0xebae>:
  6f58c4:	55                   	push   rbp
  6f58c5:	48 89 e5             	mov    rbp,rsp
  6f58c8:	48 83 ec 10          	sub    rsp,0x10
  6f58cc:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6f58d0:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  6f58d3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6f58d7:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  6f58da:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  6f58dd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6f58e1:	48 89 c7             	mov    rdi,rax
  6f58e4:	e8 1d 00 00 00       	call   6f5906 <_ZN11KSortScriptD1Ev@@Base+0x1a>
  6f58e9:	c9                   	leave
  6f58ea:	c3                   	ret

# host state initialization

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f67f46 <_ZN8KMemListD1Ev@@Base+0x7304>:
  f67f46:	55                   	push   rbp
  f67f47:	48 89 e5             	mov    rbp,rsp
  f67f4a:	48 83 ec 10          	sub    rsp,0x10
  f67f4e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f67f52:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67f56:	8b 40 48             	mov    eax,DWORD PTR [rax+0x48]
  f67f59:	89 c7                	mov    edi,eax
  f67f5b:	e8 30 66 02 00       	call   f8e590 <lua_dostring@@Base+0x4c50>
  f67f60:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f67f64:	48 89 02             	mov    QWORD PTR [rdx],rax
  f67f67:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67f6b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67f6e:	48 85 c0             	test   rax,rax
  f67f71:	74 72                	je     f67fe5 <_ZN8KMemListD1Ev@@Base+0x73a3>
  f67f73:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67f77:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67f7a:	48 89 c7             	mov    rdi,rax
  f67f7d:	e8 4e ec 02 00       	call   f96bd0 <lua_dostring@@Base+0xd290>
  f67f82:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67f86:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67f89:	48 89 c7             	mov    rdi,rax
  f67f8c:	e8 2a 14 03 00       	call   f993bb <lua_dostring@@Base+0xfa7b>
  f67f91:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67f95:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67f98:	48 89 c7             	mov    rdi,rax
  f67f9b:	e8 ef 3d 03 00       	call   f9bd8f <lua_dostring@@Base+0x1244f>
  f67fa0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67fa4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67fa7:	48 89 c7             	mov    rdi,rax
  f67faa:	e8 87 1c 03 00       	call   f99c36 <lua_dostring@@Base+0x102f6>
  f67faf:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67fb3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67fb6:	48 89 c7             	mov    rdi,rax
  f67fb9:	e8 26 d2 ff ff       	call   f651e4 <_ZN8KMemListD1Ev@@Base+0x45a2>
  f67fbe:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f67fc2:	48 89 42 38          	mov    QWORD PTR [rdx+0x38],rax
  f67fc6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67fca:	48 8b 40 38          	mov    rax,QWORD PTR [rax+0x38]
  f67fce:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67fd1:	48 83 c0 10          	add    rax,0x10
  f67fd5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67fd8:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f67fdc:	48 8b 52 38          	mov    rdx,QWORD PTR [rdx+0x38]
  f67fe0:	48 89 d7             	mov    rdi,rdx
  f67fe3:	ff d0                	call   rax
  f67fe5:	c9                   	leave
  f67fe6:	c3                   	ret

# registration producer

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f68186 <_ZN8KMemListD1Ev@@Base+0x7544>:
  f68186:	55                   	push   rbp
  f68187:	48 89 e5             	mov    rbp,rsp
  f6818a:	48 83 ec 30          	sub    rsp,0x30
  f6818e:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f68192:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  f68196:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  f6819b:	74 0b                	je     f681a8 <_ZN8KMemListD1Ev@@Base+0x7566>
  f6819d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f681a1:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f681a4:	84 c0                	test   al,al
  f681a6:	75 0a                	jne    f681b2 <_ZN8KMemListD1Ev@@Base+0x7570>
  f681a8:	b8 00 00 00 00       	mov    eax,0x0
  f681ad:	e9 3b 01 00 00       	jmp    f682ed <_ZN8KMemListD1Ev@@Base+0x76ab>
  f681b2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f681b6:	48 89 c7             	mov    rdi,rax
  f681b9:	e8 4d e6 fe ff       	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  f681be:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f681c1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f681c5:	48 8d 50 08          	lea    rdx,[rax+0x8]
  f681c9:	48 8d 45 ec          	lea    rax,[rbp-0x14]
  f681cd:	48 89 c6             	mov    rsi,rax
  f681d0:	48 89 d7             	mov    rdi,rdx
  f681d3:	e8 fe 07 00 00       	call   f689d6 <_ZN8KMemListD1Ev@@Base+0x7d94>
  f681d8:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f681dc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f681e0:	48 83 c0 08          	add    rax,0x8
  f681e4:	48 89 c7             	mov    rdi,rax
  f681e7:	e8 56 07 00 00       	call   f68942 <_ZN8KMemListD1Ev@@Base+0x7d00>
  f681ec:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f681f0:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  f681f4:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  f681f8:	48 89 d6             	mov    rsi,rdx
  f681fb:	48 89 c7             	mov    rdi,rax
  f681fe:	e8 59 07 00 00       	call   f6895c <_ZN8KMemListD1Ev@@Base+0x7d1a>
  f68203:	84 c0                	test   al,al
  f68205:	74 15                	je     f6821c <_ZN8KMemListD1Ev@@Base+0x75da>
  f68207:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  f6820b:	48 89 c7             	mov    rdi,rax
  f6820e:	e8 93 07 00 00       	call   f689a6 <_ZN8KMemListD1Ev@@Base+0x7d64>
  f68213:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f68217:	e9 d1 00 00 00       	jmp    f682ed <_ZN8KMemListD1Ev@@Base+0x76ab>
  f6821c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f68220:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f68223:	48 89 c7             	mov    rdi,rax
  f68226:	e8 b9 cf ff ff       	call   f651e4 <_ZN8KMemListD1Ev@@Base+0x45a2>
  f6822b:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f6822f:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f68234:	74 6a                	je     f682a0 <_ZN8KMemListD1Ev@@Base+0x765e>
  f68236:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f6823a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f6823d:	48 83 c0 48          	add    rax,0x48
  f68241:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f68244:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  f68248:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f6824c:	48 89 ce             	mov    rsi,rcx
  f6824f:	48 89 d7             	mov    rdi,rdx
  f68252:	ff d0                	call   rax
  f68254:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f68258:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f6825b:	48 83 c0 10          	add    rax,0x10
  f6825f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f68262:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f68266:	48 89 d7             	mov    rdi,rdx
  f68269:	ff d0                	call   rax
  f6826b:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  f6826e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f68272:	89 d6                	mov    esi,edx
  f68274:	48 89 c7             	mov    rdi,rax
  f68277:	e8 90 fa ff ff       	call   f67d0c <_ZN8KMemListD1Ev@@Base+0x70ca>
  f6827c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f68280:	48 8d 50 08          	lea    rdx,[rax+0x8]
  f68284:	48 8d 45 ec          	lea    rax,[rbp-0x14]
  f68288:	48 89 c6             	mov    rsi,rax
  f6828b:	48 89 d7             	mov    rdi,rdx
  f6828e:	e8 69 07 00 00       	call   f689fc <_ZN8KMemListD1Ev@@Base+0x7dba>
  f68293:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f68297:	48 89 10             	mov    QWORD PTR [rax],rdx
  f6829a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f6829e:	eb 4d                	jmp    f682ed <_ZN8KMemListD1Ev@@Base+0x76ab>
  f682a0:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f682a5:	74 26                	je     f682cd <_ZN8KMemListD1Ev@@Base+0x768b>
  f682a7:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f682ac:	74 17                	je     f682c5 <_ZN8KMemListD1Ev@@Base+0x7683>
  f682ae:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f682b2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f682b5:	48 83 c0 08          	add    rax,0x8
  f682b9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f682bc:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f682c0:	48 89 d7             	mov    rdi,rdx
  f682c3:	ff d0                	call   rax
  f682c5:	48 c7 45 f8 00 00 00 	mov    QWORD PTR [rbp-0x8],0x0
  f682cc:	00 
  f682cd:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  f682d0:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f682d4:	48 89 c6             	mov    rsi,rax
  f682d7:	48 8d 3d 9a 47 61 00 	lea    rdi,[rip+0x61479a]        # 157ca78 <__lzo_copyright@@Base+0x51f35>
  f682de:	b8 00 00 00 00       	mov    eax,0x0
  f682e3:	e8 80 2b 4e ff       	call   44ae68 <printf@plt>
  f682e8:	b8 00 00 00 00       	mov    eax,0x0
  f682ed:	c9                   	leave
  f682ee:	c3                   	ret

# KLua constructor

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f65000 <_ZN8KMemListD1Ev@@Base+0x43be>:
  f65000:	55                   	push   rbp
  f65001:	48 89 e5             	mov    rbp,rsp
  f65004:	41 54                	push   r12
  f65006:	53                   	push   rbx
  f65007:	48 83 ec 20          	sub    rsp,0x20
  f6500b:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f6500f:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  f65013:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f65017:	48 8b 15 72 8e f2 00 	mov    rdx,QWORD PTR [rip+0xf28e72]        # 1e8de90 <_ZTV4KLua@@Base+0x266fb0>
  f6501e:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  f65022:	48 89 10             	mov    QWORD PTR [rax],rdx
  f65025:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f65029:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  f65030:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f65034:	c7 80 0c 01 00 00 00 	mov    DWORD PTR [rax+0x10c],0x0
  f6503b:	00 00 00 
  f6503e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f65042:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  f65046:	48 89 90 10 01 00 00 	mov    QWORD PTR [rax+0x110],rdx
  f6504d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f65051:	c7 80 18 01 00 00 00 	mov    DWORD PTR [rax+0x118],0x0
  f65058:	00 00 00 
  f6505b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f6505f:	c7 80 1c 01 00 00 00 	mov    DWORD PTR [rax+0x11c],0x0
  f65066:	00 00 00 
  f65069:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f6506d:	48 05 20 01 00 00    	add    rax,0x120
  f65073:	48 89 c7             	mov    rdi,rax
  f65076:	e8 3b 57 55 ff       	call   4ba7b6 <Decrypt@@Base+0xcfe7>
  f6507b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f6507f:	c6 40 0c 00          	mov    BYTE PTR [rax+0xc],0x0
  f65083:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f65087:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f6508e:	48 85 c0             	test   rax,rax
  f65091:	74 5e                	je     f650f1 <_ZN8KMemListD1Ev@@Base+0x44af>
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
  f650ef:	eb 3f                	jmp    f65130 <_ZN8KMemListD1Ev@@Base+0x44ee>
  f650f1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f650f5:	48 8d 35 94 76 61 00 	lea    rsi,[rip+0x617694]        # 157c790 <__lzo_copyright@@Base+0x51c4d>
  f650fc:	48 89 c7             	mov    rdi,rax
  f650ff:	b8 00 00 00 00       	mov    eax,0x0
  f65104:	e8 27 27 00 00       	call   f67830 <_ZN8KMemListD1Ev@@Base+0x6bee>
  f65109:	eb 25                	jmp    f65130 <_ZN8KMemListD1Ev@@Base+0x44ee>
  f6510b:	89 d3                	mov    ebx,edx
  f6510d:	49 89 c4             	mov    r12,rax
  f65110:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f65114:	48 05 20 01 00 00    	add    rax,0x120
  f6511a:	48 89 c7             	mov    rdi,rax
  f6511d:	e8 98 50 55 ff       	call   4ba1ba <Decrypt@@Base+0xc9eb>
  f65122:	4c 89 e0             	mov    rax,r12
  f65125:	48 63 d3             	movsxd rdx,ebx
  f65128:	48 89 c7             	mov    rdi,rax
  f6512b:	e8 f8 66 4e ff       	call   44b828 <_Unwind_Resume@plt>
  f65130:	48 83 c4 20          	add    rsp,0x20
  f65134:	5b                   	pop    rbx
  f65135:	41 5c                	pop    r12
  f65137:	c9                   	leave
  f65138:	c3                   	ret

# KLua reset

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f67678 <_ZN8KMemListD1Ev@@Base+0x6a36>:
  f67678:	55                   	push   rbp
  f67679:	48 89 e5             	mov    rbp,rsp
  f6767c:	48 83 ec 10          	sub    rsp,0x10
  f67680:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f67684:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67688:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f6768f:	48 85 c0             	test   rax,rax
  f67692:	74 2d                	je     f676c1 <_ZN8KMemListD1Ev@@Base+0x6a7f>
  f67694:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67698:	8b 80 18 01 00 00    	mov    eax,DWORD PTR [rax+0x118]
  f6769e:	85 c0                	test   eax,eax
  f676a0:	7e 1f                	jle    f676c1 <_ZN8KMemListD1Ev@@Base+0x6a7f>
  f676a2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f676a6:	8b 90 18 01 00 00    	mov    edx,DWORD PTR [rax+0x118]
  f676ac:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f676b0:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f676b7:	89 d6                	mov    esi,edx
  f676b9:	48 89 c7             	mov    rdi,rax
  f676bc:	e8 76 f6 01 00       	call   f86d37 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x53f3>
  f676c1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f676c5:	c7 40 08 01 00 00 00 	mov    DWORD PTR [rax+0x8],0x1
  f676cc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f676d0:	48 05 20 01 00 00    	add    rax,0x120
  f676d6:	48 89 c7             	mov    rdi,rax
  f676d9:	e8 7e 6f c1 ff       	call   b7e65c <_ZN10KEquipShopD1Ev@@Base+0x7908>
  f676de:	b8 01 00 00 00       	mov    eax,0x1
  f676e3:	c9                   	leave
  f676e4:	c3                   	ret

# membership wrapper

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006f654c <_ZN11KSortScriptD1Ev@@Base+0xc60>:
  6f654c:	55                   	push   rbp
  6f654d:	48 89 e5             	mov    rbp,rsp
  6f6550:	48 83 ec 10          	sub    rsp,0x10
  6f6554:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6f6558:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  6f655c:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  6f6561:	74 0b                	je     6f656e <_ZN11KSortScriptD1Ev@@Base+0xc82>
  6f6563:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6f6567:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6f656a:	84 c0                	test   al,al
  6f656c:	75 07                	jne    6f6575 <_ZN11KSortScriptD1Ev@@Base+0xc89>
  6f656e:	b8 00 00 00 00       	mov    eax,0x0
  6f6573:	eb 16                	jmp    6f658b <_ZN11KSortScriptD1Ev@@Base+0xc9f>
  6f6575:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6f6579:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6f657c:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  6f6580:	48 89 d6             	mov    rsi,rdx
  6f6583:	48 89 c7             	mov    rdi,rax
  6f6586:	e8 91 1e 87 00       	call   f6841c <_ZN8KMemListD1Ev@@Base+0x77da>
  6f658b:	c9                   	leave
  6f658c:	c3                   	ret

# membership query

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f6841c <_ZN8KMemListD1Ev@@Base+0x77da>:
  f6841c:	55                   	push   rbp
  f6841d:	48 89 e5             	mov    rbp,rsp
  f68420:	48 83 ec 40          	sub    rsp,0x40
  f68424:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  f68428:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  f6842c:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  f68430:	48 89 c7             	mov    rdi,rax
  f68433:	e8 d3 e3 fe ff       	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  f68438:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  f6843b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f6843f:	48 83 c0 08          	add    rax,0x8
  f68443:	48 89 c7             	mov    rdi,rax
  f68446:	e8 f7 04 00 00       	call   f68942 <_ZN8KMemListD1Ev@@Base+0x7d00>
  f6844b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f6844f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f68453:	48 8d 50 08          	lea    rdx,[rax+0x8]
  f68457:	48 8d 45 dc          	lea    rax,[rbp-0x24]
  f6845b:	48 89 c6             	mov    rsi,rax
  f6845e:	48 89 d7             	mov    rdi,rdx
  f68461:	e8 70 05 00 00       	call   f689d6 <_ZN8KMemListD1Ev@@Base+0x7d94>
  f68466:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f6846a:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  f6846e:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  f68472:	48 89 d6             	mov    rsi,rdx
  f68475:	48 89 c7             	mov    rdi,rax
  f68478:	e8 df 04 00 00       	call   f6895c <_ZN8KMemListD1Ev@@Base+0x7d1a>
  f6847d:	0f b6 c0             	movzx  eax,al
  f68480:	c9                   	leave
  f68481:	c3                   	ret

# stack-size interpretation and extra state fields

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e38b <lua_dostring@@Base+0x4a4b>:
  f8e38b:	55                   	push   rbp
  f8e38c:	48 89 e5             	mov    rbp,rsp
  f8e38f:	53                   	push   rbx
  f8e390:	48 83 ec 28          	sub    rsp,0x28
  f8e394:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f8e398:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  f8e39c:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  f8e3a3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8e3a7:	8b 00                	mov    eax,DWORD PTR [rax]
  f8e3a9:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f8e3ac:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  f8e3b0:	75 09                	jne    f8e3bb <lua_dostring@@Base+0x4a7b>
  f8e3b2:	c7 45 ec 00 04 00 00 	mov    DWORD PTR [rbp-0x14],0x400
  f8e3b9:	eb 04                	jmp    f8e3bf <lua_dostring@@Base+0x4a7f>
  f8e3bb:	83 45 ec 14          	add    DWORD PTR [rbp-0x14],0x14
  f8e3bf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e3c3:	c7 80 dc 00 00 00 00 	mov    DWORD PTR [rax+0xdc],0x1400
  f8e3ca:	14 00 00 
  f8e3cd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e3d1:	8b 80 dc 00 00 00    	mov    eax,DWORD PTR [rax+0xdc]
  f8e3d7:	48 63 d0             	movsxd rdx,eax
  f8e3da:	48 89 d0             	mov    rax,rdx
  f8e3dd:	48 01 c0             	add    rax,rax
  f8e3e0:	48 01 d0             	add    rax,rdx
  f8e3e3:	48 c1 e0 03          	shl    rax,0x3
  f8e3e7:	48 89 c2             	mov    rdx,rax
  f8e3ea:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e3ee:	be 00 00 00 00       	mov    esi,0x0
  f8e3f3:	48 89 c7             	mov    rdi,rax
  f8e3f6:	e8 0d cc ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8e3fb:	48 89 c2             	mov    rdx,rax
  f8e3fe:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e402:	48 89 90 e0 00 00 00 	mov    QWORD PTR [rax+0xe0],rdx

# three exported hook setters

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f870de <lua_setcallhook@@Base>:
  f870de:	55                   	push   rbp
  f870df:	48 89 e5             	mov    rbp,rsp
  f870e2:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f870e6:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f870ea:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f870ee:	48 8b 80 b8 00 00 00 	mov    rax,QWORD PTR [rax+0xb8]
  f870f5:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f870f9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f870fd:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f87101:	48 89 90 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],rdx
  f87108:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8710c:	c9                   	leave
  f8710d:	c3                   	ret

0000000000f8710e <lua_setlinehook@@Base>:
  f8710e:	55                   	push   rbp
  f8710f:	48 89 e5             	mov    rbp,rsp
  f87112:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f87116:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f8711a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8711e:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  f87125:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f87129:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8712d:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f87131:	48 89 90 c0 00 00 00 	mov    QWORD PTR [rax+0xc0],rdx
  f87138:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8713c:	c9                   	leave
  f8713d:	c3                   	ret

0000000000f8713e <lua_settraphook@@Base>:
  f8713e:	55                   	push   rbp
  f8713f:	48 89 e5             	mov    rbp,rsp
  f87142:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f87146:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f8714a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8714e:	48 8b 80 c8 00 00 00 	mov    rax,QWORD PTR [rax+0xc8]
  f87155:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f87159:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8715d:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f87161:	48 89 90 c8 00 00 00 	mov    QWORD PTR [rax+0xc8],rdx
  f87168:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8716c:	c9                   	leave
  f8716d:	c3                   	ret
