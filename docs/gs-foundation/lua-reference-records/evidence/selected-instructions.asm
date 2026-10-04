# Bounded original evidence. Neighboring symbols do not name these functions.

# complete reference record save and stack pop

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f86477 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4b33>:
  f86477:	55                   	push   rbp
  f86478:	48 89 e5             	mov    rbp,rsp
  f8647b:	53                   	push   rbx
  f8647c:	48 83 ec 38          	sub    rsp,0x38
  f86480:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f86484:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  f86487:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8648b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8648e:	48 83 e8 10          	sub    rax,0x10
  f86492:	8b 00                	mov    eax,DWORD PTR [rax]
  f86494:	83 f8 01             	cmp    eax,0x1
  f86497:	75 0c                	jne    f864a5 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4b61>
  f86499:	c7 45 ec ff ff ff ff 	mov    DWORD PTR [rbp-0x14],0xffffffff
  f864a0:	e9 45 01 00 00       	jmp    f865ea <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4ca6>
  f864a5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f864a9:	8b 80 a4 00 00 00    	mov    eax,DWORD PTR [rax+0xa4]
  f864af:	83 f8 ff             	cmp    eax,0xffffffff
  f864b2:	74 41                	je     f864f5 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4bb1>
  f864b4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f864b8:	8b 80 a4 00 00 00    	mov    eax,DWORD PTR [rax+0xa4]
  f864be:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f864c1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f864c5:	48 8b 88 98 00 00 00 	mov    rcx,QWORD PTR [rax+0x98]
  f864cc:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f864cf:	48 63 d0             	movsxd rdx,eax
  f864d2:	48 89 d0             	mov    rax,rdx
  f864d5:	48 01 c0             	add    rax,rax
  f864d8:	48 01 d0             	add    rax,rdx
  f864db:	48 c1 e0 03          	shl    rax,0x3
  f864df:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f864e3:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
  f864e6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f864ea:	89 90 a4 00 00 00    	mov    DWORD PTR [rax+0xa4],edx
  f864f0:	e9 83 00 00 00       	jmp    f86578 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4c34>
  f864f5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f864f9:	8b 80 a0 00 00 00    	mov    eax,DWORD PTR [rax+0xa0]
  f864ff:	48 63 d0             	movsxd rdx,eax
  f86502:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86506:	48 8b 98 98 00 00 00 	mov    rbx,QWORD PTR [rax+0x98]
  f8650d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86511:	48 c7 04 24 fd ff ff 	mov    QWORD PTR [rsp],0x7ffffffd
  f86518:	7f 
  f86519:	4c 8d 0d 00 8c 5f 00 	lea    r9,[rip+0x5f8c00]        # 157f120 <__ucl_copyright@@Base+0x20e0>
  f86520:	41 b8 18 00 00 00    	mov    r8d,0x18
  f86526:	b9 01 00 00 00       	mov    ecx,0x1
  f8652b:	48 89 de             	mov    rsi,rbx
  f8652e:	48 89 c7             	mov    rdi,rax
  f86531:	e8 2a 4a 00 00       	call   f8af60 <lua_dostring@@Base+0x1620>
  f86536:	48 89 c2             	mov    rdx,rax
  f86539:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8653d:	48 89 90 98 00 00 00 	mov    QWORD PTR [rax+0x98],rdx
  f86544:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86548:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  f8654f:	48 8d 50 18          	lea    rdx,[rax+0x18]
  f86553:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86557:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  f8655e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86562:	8b 80 a0 00 00 00    	mov    eax,DWORD PTR [rax+0xa0]
  f86568:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f8656b:	8d 50 01             	lea    edx,[rax+0x1]
  f8656e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f86572:	89 90 a0 00 00 00    	mov    DWORD PTR [rax+0xa0],edx
  f86578:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8657c:	48 8b 88 98 00 00 00 	mov    rcx,QWORD PTR [rax+0x98]
  f86583:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f86586:	48 63 d0             	movsxd rdx,eax
  f86589:	48 89 d0             	mov    rax,rdx
  f8658c:	48 01 c0             	add    rax,rax
  f8658f:	48 01 d0             	add    rax,rdx
  f86592:	48 c1 e0 03          	shl    rax,0x3
  f86596:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8659a:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f8659e:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  f865a1:	48 83 ea 10          	sub    rdx,0x10
  f865a5:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  f865a8:	48 89 08             	mov    QWORD PTR [rax],rcx
  f865ab:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
  f865af:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f865b3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f865b7:	48 8b 88 98 00 00 00 	mov    rcx,QWORD PTR [rax+0x98]
  f865be:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f865c1:	48 63 d0             	movsxd rdx,eax
  f865c4:	48 89 d0             	mov    rax,rdx
  f865c7:	48 01 c0             	add    rax,rax
  f865ca:	48 01 d0             	add    rax,rdx
  f865cd:	48 c1 e0 03          	shl    rax,0x3
  f865d1:	48 8d 14 01          	lea    rdx,[rcx+rax*1]
  f865d5:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  f865d9:	74 07                	je     f865e2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4c9e>
  f865db:	b8 fc ff ff ff       	mov    eax,0xfffffffc
  f865e0:	eb 05                	jmp    f865e7 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4ca3>
  f865e2:	b8 fe ff ff ff       	mov    eax,0xfffffffe
  f865e7:	89 42 10             	mov    DWORD PTR [rdx+0x10],eax
  f865ea:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f865ee:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f865f1:	48 8d 50 f0          	lea    rdx,[rax-0x10]
  f865f5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f865f9:	48 89 10             	mov    QWORD PTR [rax],rdx
  f865fc:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f865ff:	48 83 c4 38          	add    rsp,0x38
  f86603:	5b                   	pop    rbx
  f86604:	c9                   	leave
  f86605:	c3                   	ret

# complete negative guard and free-list release

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f86763 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4e1f>:
  f86763:	55                   	push   rbp
  f86764:	48 89 e5             	mov    rbp,rsp
  f86767:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f8676b:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  f8676e:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  f86772:	78 3c                	js     f867b0 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4e6c>
  f86774:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f86778:	48 8b 88 98 00 00 00 	mov    rcx,QWORD PTR [rax+0x98]
  f8677f:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  f86782:	48 63 d0             	movsxd rdx,eax
  f86785:	48 89 d0             	mov    rax,rdx
  f86788:	48 01 c0             	add    rax,rax
  f8678b:	48 01 d0             	add    rax,rdx
  f8678e:	48 c1 e0 03          	shl    rax,0x3
  f86792:	48 8d 14 01          	lea    rdx,[rcx+rax*1]
  f86796:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8679a:	8b 80 a4 00 00 00    	mov    eax,DWORD PTR [rax+0xa4]
  f867a0:	89 42 10             	mov    DWORD PTR [rdx+0x10],eax
  f867a3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f867a7:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  f867aa:	89 90 a4 00 00 00    	mov    DWORD PTR [rax+0xa4],edx
  f867b0:	c9                   	leave
  f867b1:	c3                   	ret

# three actual initial receiver field stores

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e679 <lua_dostring@@Base+0x4d39>:
  f8e679:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e67d:	48 c7 80 98 00 00 00 	mov    QWORD PTR [rax+0x98],0x0
  f8e684:	00 00 00 00 
  f8e688:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e68c:	c7 80 a0 00 00 00 00 	mov    DWORD PTR [rax+0xa0],0x0
  f8e693:	00 00 00 
  f8e696:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e69a:	c7 80 a4 00 00 00 ff 	mov    DWORD PTR [rax+0xa4],0xffffffff
  f8e6a1:	ff ff ff 

# already recovered growvector normal and error branches

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8af60 <lua_dostring@@Base+0x1620>:
  f8af60:	55                   	push   rbp
  f8af61:	48 89 e5             	mov    rbp,rsp
  f8af64:	48 83 ec 40          	sub    rsp,0x40
  f8af68:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8af6c:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f8af70:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  f8af74:	48 89 4d d0          	mov    QWORD PTR [rbp-0x30],rcx
  f8af78:	4c 89 45 c8          	mov    QWORD PTR [rbp-0x38],r8
  f8af7c:	4c 89 4d c0          	mov    QWORD PTR [rbp-0x40],r9
  f8af80:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8af84:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f8af88:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f8af8c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8af90:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8af94:	48 8b 55 10          	mov    rdx,QWORD PTR [rbp+0x10]
  f8af98:	48 89 d1             	mov    rcx,rdx
  f8af9b:	48 29 c1             	sub    rcx,rax
  f8af9e:	48 89 c8             	mov    rax,rcx
  f8afa1:	48 3b 45 d8          	cmp    rax,QWORD PTR [rbp-0x28]
  f8afa5:	77 13                	ja     f8afba <lua_dostring@@Base+0x167a>
  f8afa7:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  f8afab:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8afaf:	48 89 d6             	mov    rsi,rdx
  f8afb2:	48 89 c7             	mov    rdi,rax
  f8afb5:	e8 7e ea ff ff       	call   f89a38 <lua_dostring@@Base+0xf8>
  f8afba:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8afbe:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f8afc2:	48 31 d0             	xor    rax,rdx
  f8afc5:	48 3b 45 d8          	cmp    rax,QWORD PTR [rbp-0x28]
  f8afc9:	76 0e                	jbe    f8afd9 <lua_dostring@@Base+0x1699>
  f8afcb:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  f8afd0:	74 0d                	je     f8afdf <lua_dostring@@Base+0x169f>
  f8afd2:	48 83 7d f8 03       	cmp    QWORD PTR [rbp-0x8],0x3
  f8afd7:	77 06                	ja     f8afdf <lua_dostring@@Base+0x169f>
  f8afd9:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8afdd:	eb 27                	jmp    f8b006 <lua_dostring@@Base+0x16c6>
  f8afdf:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8afe3:	48 89 c7             	mov    rdi,rax
  f8afe6:	e8 b5 00 00 00       	call   f8b0a0 <lua_dostring@@Base+0x1760>
  f8afeb:	48 89 c2             	mov    rdx,rax
  f8afee:	48 0f af 55 c8       	imul   rdx,QWORD PTR [rbp-0x38]
  f8aff3:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  f8aff7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8affb:	48 89 ce             	mov    rsi,rcx
  f8affe:	48 89 c7             	mov    rdi,rax
  f8b001:	e8 02 00 00 00       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8b006:	c9                   	leave
  f8b007:	c3                   	ret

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

# actual startup new table then reference mode1

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e548 <lua_dostring@@Base+0x4c08>:
  f8e548:	e8 62 7c ff ff       	call   f861af <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x486b>
  f8e54d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e551:	be 01 00 00 00       	mov    esi,0x1
  f8e556:	48 89 c7             	mov    rdi,rax
  f8e559:	e8 19 7f ff ff       	call   f86477 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4b33>

# already recovered actual table-to-stack producer

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f861af <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x486b>:
  f861af:	55                   	push   rbp
  f861b0:	48 89 e5             	mov    rbp,rsp
  f861b3:	53                   	push   rbx
  f861b4:	48 83 ec 18          	sub    rsp,0x18
  f861b8:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f861bc:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f861c0:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  f861c3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f861c7:	be 00 00 00 00       	mov    esi,0x0
  f861cc:	48 89 c7             	mov    rdi,rax
  f861cf:	e8 14 95 00 00       	call   f8f6e8 <lua_dostring@@Base+0x5da8>
  f861d4:	48 89 43 08          	mov    QWORD PTR [rbx+0x8],rax
  f861d8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f861dc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f861df:	c7 00 04 00 00 00    	mov    DWORD PTR [rax],0x4
  f861e5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f861e9:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f861ec:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f861f0:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f861f4:	48 39 c2             	cmp    rdx,rax
  f861f7:	75 11                	jne    f8620a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x48c6>
  f861f9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f861fd:	be 01 00 00 00       	mov    esi,0x1
  f86202:	48 89 c7             	mov    rdi,rax
  f86205:	e8 c0 2a 00 00       	call   f88cca <lua_settraphook@@Base+0x1b8c>
  f8620a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8620e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f86211:	48 8d 50 10          	lea    rdx,[rax+0x10]
  f86215:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f86219:	48 89 10             	mov    QWORD PTR [rax],rdx
  f8621c:	48 83 c4 18          	add    rsp,0x18
  f86220:	5b                   	pop    rbx
  f86221:	c9                   	leave
  f86222:	c3                   	ret
