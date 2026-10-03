# Bounded static disassembly. Nearest symbol+offset is NOT a recovered function name.

# complete selection leaf

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f86ce1 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x539d>:
  f86ce1:	55                   	push   rbp
  f86ce2:	48 89 e5             	mov    rbp,rsp
  f86ce5:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f86ce9:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  f86cec:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  f86cf0:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  f86cf4:	78 0f                	js     f86d05 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x53c1>
  f86cf6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f86cfa:	8b 80 d4 00 00 00    	mov    eax,DWORD PTR [rax+0xd4]
  f86d00:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  f86d03:	7f 07                	jg     f86d0c <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x53c8>
  f86d05:	b8 ff ff ff ff       	mov    eax,0xffffffff
  f86d0a:	eb 29                	jmp    f86d35 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x53f1>
  f86d0c:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f86d11:	74 10                	je     f86d23 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x53df>
  f86d13:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f86d17:	8b 90 d8 00 00 00    	mov    edx,DWORD PTR [rax+0xd8]
  f86d1d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f86d21:	89 10                	mov    DWORD PTR [rax],edx
  f86d23:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f86d27:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  f86d2a:	89 90 d8 00 00 00    	mov    DWORD PTR [rax+0xd8],edx
  f86d30:	b8 00 00 00 00       	mov    eax,0x0
  f86d35:	c9                   	leave
  f86d36:	c3                   	ret

# adjacent current selection getter, not implemented here

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f86ccd <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x5389>:
  f86ccd:	55                   	push   rbp
  f86cce:	48 89 e5             	mov    rbp,rsp
  f86cd1:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f86cd5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f86cd9:	8b 80 d8 00 00 00    	mov    eax,DWORD PTR [rax+0xd8]
  f86cdf:	c9                   	leave
  f86ce0:	c3                   	ret

# initializer context allocation and final two-word stores

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e3bf <lua_dostring@@Base+0x4a7f>:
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
  f8e409:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  f8e410:	e9 a9 00 00 00       	jmp    f8e4be <lua_dostring@@Base+0x4b7e>
  f8e415:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e419:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f8e420:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  f8e423:	48 63 d0             	movsxd rdx,eax
  f8e426:	48 89 d0             	mov    rax,rdx
  f8e429:	48 01 c0             	add    rax,rax
  f8e42c:	48 01 d0             	add    rax,rdx
  f8e42f:	48 c1 e0 03          	shl    rax,0x3
  f8e433:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8e437:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  f8e43e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e442:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f8e449:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  f8e44c:	48 63 d0             	movsxd rdx,eax
  f8e44f:	48 89 d0             	mov    rax,rdx
  f8e452:	48 01 c0             	add    rax,rax
  f8e455:	48 01 d0             	add    rax,rdx
  f8e458:	48 c1 e0 03          	shl    rax,0x3
  f8e45c:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8e460:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  f8e467:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e46b:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f8e472:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  f8e475:	48 63 d0             	movsxd rdx,eax
  f8e478:	48 89 d0             	mov    rax,rdx
  f8e47b:	48 01 c0             	add    rax,rax
  f8e47e:	48 01 d0             	add    rax,rdx
  f8e481:	48 c1 e0 03          	shl    rax,0x3
  f8e485:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8e489:	48 c7 40 08 00 00 00 	mov    QWORD PTR [rax+0x8],0x0
  f8e490:	00 
  f8e491:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e495:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f8e49c:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  f8e49f:	48 63 d0             	movsxd rdx,eax
  f8e4a2:	48 89 d0             	mov    rax,rdx
  f8e4a5:	48 01 c0             	add    rax,rax
  f8e4a8:	48 01 d0             	add    rax,rdx
  f8e4ab:	48 c1 e0 03          	shl    rax,0x3
  f8e4af:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8e4b3:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  f8e4ba:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  f8e4be:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e4c2:	8b 80 dc 00 00 00    	mov    eax,DWORD PTR [rax+0xdc]
  f8e4c8:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  f8e4cb:	0f 8f 44 ff ff ff    	jg     f8e415 <lua_dostring@@Base+0x4ad5>
  f8e4d1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e4d5:	48 8b 98 e0 00 00 00 	mov    rbx,QWORD PTR [rax+0xe0]
  f8e4dc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e4e0:	be 10 00 00 00       	mov    esi,0x10
  f8e4e5:	48 89 c7             	mov    rdi,rax
  f8e4e8:	e8 fb 11 00 00       	call   f8f6e8 <lua_dostring@@Base+0x5da8>
  f8e4ed:	48 89 03             	mov    QWORD PTR [rbx],rax
  f8e4f0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e4f4:	c7 80 d4 00 00 00 01 	mov    DWORD PTR [rax+0xd4],0x1
  f8e4fb:	00 00 00 
  f8e4fe:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e502:	c7 80 d8 00 00 00 00 	mov    DWORD PTR [rax+0xd8],0x0
  f8e509:	00 00 00 

# KLua producer call sequence and restore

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
