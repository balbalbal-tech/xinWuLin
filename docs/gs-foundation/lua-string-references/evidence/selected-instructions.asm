# Fixed original static evidence. Nearby symbol labels are not recovered function names.

# two string reference caller and next stdio boundary

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f99271 <lua_dostring@@Base+0xf931>:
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
  f9929e:	48 8b 15 c3 4d c8 00 	mov    rdx,QWORD PTR [rip+0xc84dc3]        # 1c1e068 <luaT_eventname@@Base+0x3c8>
  f992a5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f992a9:	48 89 d6             	mov    rsi,rdx
  f992ac:	48 89 c7             	mov    rdi,rax
  f992af:	e8 38 c8 fe ff       	call   f85aec <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x41a8>
  f992b4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f992b8:	be 01 00 00 00       	mov    esi,0x1
  f992bd:	48 89 c7             	mov    rdi,rax
  f992c0:	e8 b2 d1 fe ff       	call   f86477 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4b33>
  f992c5:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f992c9:	89 42 04             	mov    DWORD PTR [rdx+0x4],eax
  f992cc:	48 8b 0d 8d 4d c8 00 	mov    rcx,QWORD PTR [rip+0xc84d8d]        # 1c1e060 <luaT_eventname@@Base+0x3c0>
  f992d3:	48 8b 05 2e 4d ef 00 	mov    rax,QWORD PTR [rip+0xef4d2e]        # 1e8e008 <stdin@GLIBC_2.2.5>
  f992da:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f992dd:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  f992e1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f992e5:	48 89 de             	mov    rsi,rbx
  f992e8:	48 89 c7             	mov    rdi,rax
  f992eb:	e8 25 e5 ff ff       	call   f97815 <lua_dostring@@Base+0xded5>


# reference save original array count copy marker and pop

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


# existing reference release free-link stores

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


# original growvector no-allocation branch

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


# reference capacity rounding

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8b0a0 <lua_dostring@@Base+0x1760>:
  f8b0a0:	55                   	push   rbp
  f8b0a1:	48 89 e5             	mov    rbp,rsp
  f8b0a4:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8b0a8:	48 c7 45 f8 04 00 00 	mov    QWORD PTR [rbp-0x8],0x4
  f8b0af:	00 
  f8b0b0:	eb 04                	jmp    f8b0b6 <lua_dostring@@Base+0x1776>
  f8b0b2:	48 d1 65 f8          	shl    QWORD PTR [rbp-0x8],1
  f8b0b6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b0ba:	48 3b 45 e8          	cmp    rax,QWORD PTR [rbp-0x18]
  f8b0be:	76 f2                	jbe    f8b0b2 <lua_dostring@@Base+0x1772>
  f8b0c0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b0c4:	c9                   	leave
  f8b0c5:	c3                   	ret


# existing string push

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


# actual cold reference array initialization

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e67d <lua_dostring@@Base+0x4d3d>:
  f8e67d:	48 c7 80 98 00 00 00 	mov    QWORD PTR [rax+0x98],0x0
  f8e684:	00 00 00 00 
  f8e688:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e68c:	c7 80 a0 00 00 00 00 	mov    DWORD PTR [rax+0xa0],0x0
  f8e693:	00 00 00 
  f8e696:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e69a:	c7 80 a4 00 00 00 ff 	mov    DWORD PTR [rax+0xa4],0xffffffff
  f8e6a1:	ff ff ff 

