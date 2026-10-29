
recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000e0a100 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x2050a>:
  e0a100:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  e0a107:	48 89 c7             	mov    rdi,rax
  e0a10a:	e8 ad a7 6c ff       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  e0a10f:	89 c3                	mov    ebx,eax
  e0a111:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a118:	48 89 c7             	mov    rdi,rax
  e0a11b:	e8 9c a7 6c ff       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  e0a120:	89 da                	mov    edx,ebx
  e0a122:	89 c6                	mov    esi,eax
  e0a124:	48 8b 05 9d 43 08 01 	mov    rax,QWORD PTR [rip+0x108439d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e0a12b:	48 8d 78 28          	lea    rdi,[rax+0x28]
  e0a12f:	e8 70 ff 6b ff       	call   4ca0a4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb02a>
  e0a134:	89 c3                	mov    ebx,eax
  e0a136:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a13d:	48 89 c7             	mov    rdi,rax
  e0a140:	e8 25 35 76 ff       	call   56d66a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x3bd9c>
  e0a145:	39 c3                	cmp    ebx,eax
  e0a147:	0f 9c c0             	setl   al
  e0a14a:	84 c0                	test   al,al
  e0a14c:	0f 84 7e 01 00 00    	je     e0a2d0 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x206da>
  e0a152:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  e0a155:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e0a158:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  e0a15e:	b9 00 00 00 00       	mov    ecx,0x0
  e0a163:	89 c6                	mov    esi,eax
  e0a165:	48 8b 05 b4 37 08 01 	mov    rax,QWORD PTR [rip+0x10837b4]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  e0a16c:	48 89 c7             	mov    rdi,rax
  e0a16f:	e8 cc 5f 8b ff       	call   6c0140 <_ZN13KSkillManagerD1Ev@@Base+0x1e44>
  e0a174:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  e0a178:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  e0a17d:	0f 84 46 01 00 00    	je     e0a2c9 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x206d3>
  e0a183:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e0a187:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0a18a:	48 83 c0 10          	add    rax,0x10
  e0a18e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0a191:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e0a195:	be 04 00 00 00       	mov    esi,0x4
  e0a19a:	48 89 d7             	mov    rdi,rdx
  e0a19d:	ff d0                	call   rax
  e0a19f:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  e0a1a2:	83 7d e8 03          	cmp    DWORD PTR [rbp-0x18],0x3
  e0a1a6:	74 2b                	je     e0a1d3 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x205dd>
  e0a1a8:	83 7d e8 19          	cmp    DWORD PTR [rbp-0x18],0x19
  e0a1ac:	74 25                	je     e0a1d3 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x205dd>
  e0a1ae:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  e0a1b2:	75 18                	jne    e0a1cc <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x205d6>
  e0a1b4:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a1bb:	be 07 00 00 00       	mov    esi,0x7
  e0a1c0:	48 89 c7             	mov    rdi,rax
  e0a1c3:	e8 3e a7 6c ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  e0a1c8:	85 c0                	test   eax,eax
  e0a1ca:	75 07                	jne    e0a1d3 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x205dd>
  e0a1cc:	b8 01 00 00 00       	mov    eax,0x1
  e0a1d1:	eb 05                	jmp    e0a1d8 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x205e2>
  e0a1d3:	b8 00 00 00 00       	mov    eax,0x0
  e0a1d8:	0f b6 c0             	movzx  eax,al
  e0a1db:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e0a1de:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  e0a1e2:	0f 84 e1 00 00 00    	je     e0a2c9 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x206d3>
  e0a1e8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e0a1ec:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0a1ef:	48 83 c0 18          	add    rax,0x18
  e0a1f3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0a1f6:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  e0a1f9:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  e0a1fd:	be 01 00 00 00       	mov    esi,0x1
  e0a202:	48 89 cf             	mov    rdi,rcx
  e0a205:	ff d0                	call   rax
  e0a207:	83 e0 02             	and    eax,0x2
  e0a20a:	85 c0                	test   eax,eax
  e0a20c:	0f 95 c0             	setne  al
  e0a20f:	84 c0                	test   al,al
  e0a211:	74 5c                	je     e0a26f <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x20679>
  e0a213:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  e0a216:	89 c2                	mov    edx,eax
  e0a218:	c1 e2 10             	shl    edx,0x10
  e0a21b:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e0a21e:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  e0a221:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a228:	48 89 c7             	mov    rdi,rax
  e0a22b:	e8 9a fc 6a ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  e0a230:	89 c2                	mov    edx,eax
  e0a232:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a239:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0a240:	00 
  e0a241:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0a248:	00 
  e0a249:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0a250:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0a256:	41 89 d8             	mov    r8d,ebx
  e0a259:	89 d1                	mov    ecx,edx
  e0a25b:	ba ff ff ff ff       	mov    edx,0xffffffff
  e0a260:	be 03 00 00 00       	mov    esi,0x3
  e0a265:	48 89 c7             	mov    rdi,rax
  e0a268:	e8 e5 27 7a ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e0a26d:	eb 5a                	jmp    e0a2c9 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x206d3>
  e0a26f:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  e0a272:	89 c2                	mov    edx,eax
  e0a274:	c1 e2 10             	shl    edx,0x10
  e0a277:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e0a27a:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  e0a27d:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  e0a284:	48 89 c7             	mov    rdi,rax
  e0a287:	e8 3e fc 6a ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  e0a28c:	89 c2                	mov    edx,eax
  e0a28e:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a295:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0a29c:	00 
  e0a29d:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0a2a4:	00 
  e0a2a5:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0a2ac:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0a2b2:	41 89 d8             	mov    r8d,ebx
  e0a2b5:	89 d1                	mov    ecx,edx
  e0a2b7:	ba ff ff ff ff       	mov    edx,0xffffffff
  e0a2bc:	be 03 00 00 00       	mov    esi,0x3
  e0a2c1:	48 89 c7             	mov    rdi,rax
  e0a2c4:	e8 89 27 7a ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e0a2c9:	c7 45 c4 01 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x1
  e0a2d0:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e0a2d3:	48 81 c4 d8 00 00 00 	add    rsp,0xd8
  e0a2da:	5b                   	pop    rbx
  e0a2db:	c9                   	leave
  e0a2dc:	c3                   	ret

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>:
  5aca52:	55                   	push   rbp
  5aca53:	48 89 e5             	mov    rbp,rsp
  5aca56:	53                   	push   rbx
  5aca57:	48 83 ec 58          	sub    rsp,0x58
  5aca5b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  5aca5f:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  5aca62:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  5aca65:	89 4d bc             	mov    DWORD PTR [rbp-0x44],ecx
  5aca68:	44 89 45 b8          	mov    DWORD PTR [rbp-0x48],r8d
  5aca6c:	44 89 4d b4          	mov    DWORD PTR [rbp-0x4c],r9d
  5aca70:	8b 55 18             	mov    edx,DWORD PTR [rbp+0x18]
  5aca73:	8b 45 20             	mov    eax,DWORD PTR [rbp+0x20]
  5aca76:	88 55 b0             	mov    BYTE PTR [rbp-0x50],dl
  5aca79:	88 45 ac             	mov    BYTE PTR [rbp-0x54],al
  5aca7c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5aca80:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5aca86:	25 00 00 10 00       	and    eax,0x100000
  5aca8b:	85 c0                	test   eax,eax
  5aca8d:	0f 85 41 02 00 00    	jne    5accd4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b406>
  5aca93:	8b 7d b4             	mov    edi,DWORD PTR [rbp-0x4c]
  5aca96:	8b 75 b8             	mov    esi,DWORD PTR [rbp-0x48]
  5aca99:	8b 4d bc             	mov    ecx,DWORD PTR [rbp-0x44]
  5aca9c:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  5aca9f:	8b 5d c4             	mov    ebx,DWORD PTR [rbp-0x3c]
  5acaa2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acaa6:	41 89 f9             	mov    r9d,edi
  5acaa9:	41 89 f0             	mov    r8d,esi
  5acaac:	89 de                	mov    esi,ebx
  5acaae:	48 89 c7             	mov    rdi,rax
  5acab1:	e8 2c 02 00 00       	call   5acce2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b414>
  5acab6:	85 c0                	test   eax,eax
  5acab8:	0f 94 c0             	sete   al
  5acabb:	84 c0                	test   al,al
  5acabd:	0f 85 14 02 00 00    	jne    5accd7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b409>
  5acac3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acac7:	48 89 c7             	mov    rdi,rax
  5acaca:	e8 39 d4 f0 ff       	call   4b9f08 <Decrypt@@Base+0xc739>
  5acacf:	89 c2                	mov    edx,eax
  5acad1:	48 8b 05 f0 19 8e 01 	mov    rax,QWORD PTR [rip+0x18e19f0]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5acad8:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5acadf:	89 d6                	mov    esi,edx
  5acae1:	48 89 c7             	mov    rdi,rax
  5acae4:	e8 53 84 f2 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  5acae9:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5acaed:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  5acaf2:	74 28                	je     5acb1c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b24e>
  5acaf4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5acaf8:	be 00 00 04 00       	mov    esi,0x40000
  5acafd:	48 89 c7             	mov    rdi,rax
  5acb00:	e8 b3 7e f2 ff       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  5acb05:	85 c0                	test   eax,eax
  5acb07:	74 13                	je     5acb1c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b24e>
  5acb09:	83 7d c4 08          	cmp    DWORD PTR [rbp-0x3c],0x8
  5acb0d:	74 0d                	je     5acb1c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b24e>
  5acb0f:	83 7d c4 09          	cmp    DWORD PTR [rbp-0x3c],0x9
  5acb13:	74 07                	je     5acb1c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b24e>
  5acb15:	b8 01 00 00 00       	mov    eax,0x1
  5acb1a:	eb 05                	jmp    5acb21 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b253>
  5acb1c:	b8 00 00 00 00       	mov    eax,0x0
  5acb21:	84 c0                	test   al,al
  5acb23:	0f 85 b1 01 00 00    	jne    5accda <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b40c>
  5acb29:	83 7d c4 02          	cmp    DWORD PTR [rbp-0x3c],0x2
  5acb2d:	0f 85 96 00 00 00    	jne    5acbc9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b2fb>
  5acb33:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acb37:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5acb3d:	83 f8 07             	cmp    eax,0x7
  5acb40:	0f 85 83 00 00 00    	jne    5acbc9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b2fb>
  5acb46:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acb4a:	48 89 c7             	mov    rdi,rax
  5acb4d:	e8 a6 a9 02 00       	call   5d74f8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5c2a>
  5acb52:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5acb56:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5acb5b:	74 56                	je     5acbb3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b2e5>
  5acb5d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5acb61:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5acb64:	48 83 c0 10          	add    rax,0x10
  5acb68:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5acb6b:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  5acb6f:	be 04 00 00 00       	mov    esi,0x4
  5acb74:	48 89 d7             	mov    rdi,rdx
  5acb77:	ff d0                	call   rax
  5acb79:	83 f8 14             	cmp    eax,0x14
  5acb7c:	75 35                	jne    5acbb3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b2e5>
  5acb7e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5acb82:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5acb85:	48 83 c0 18          	add    rax,0x18
  5acb89:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5acb8c:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  5acb90:	0f b6 92 8a 13 00 00 	movzx  edx,BYTE PTR [rdx+0x138a]
  5acb97:	0f be d2             	movsx  edx,dl
  5acb9a:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  5acb9e:	be 42 00 00 00       	mov    esi,0x42
  5acba3:	48 89 cf             	mov    rdi,rcx
  5acba6:	ff d0                	call   rax
  5acba8:	85 c0                	test   eax,eax
  5acbaa:	79 07                	jns    5acbb3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b2e5>
  5acbac:	b8 01 00 00 00       	mov    eax,0x1
  5acbb1:	eb 05                	jmp    5acbb8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b2ea>
  5acbb3:	b8 00 00 00 00       	mov    eax,0x0
  5acbb8:	84 c0                	test   al,al
  5acbba:	74 0d                	je     5acbc9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b2fb>
  5acbbc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acbc0:	8b 80 00 13 00 00    	mov    eax,DWORD PTR [rax+0x1300]
  5acbc6:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  5acbc9:	83 7d c4 08          	cmp    DWORD PTR [rbp-0x3c],0x8
  5acbcd:	74 06                	je     5acbd5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b307>
  5acbcf:	83 7d c4 09          	cmp    DWORD PTR [rbp-0x3c],0x9
  5acbd3:	75 12                	jne    5acbe7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b319>
  5acbd5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acbd9:	48 05 4c 14 00 00    	add    rax,0x144c
  5acbdf:	48 89 c7             	mov    rdi,rax
  5acbe2:	e8 43 df 02 00       	call   5dab2a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa925c>
  5acbe7:	83 7d c4 02          	cmp    DWORD PTR [rbp-0x3c],0x2
  5acbeb:	75 1c                	jne    5acc09 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b33b>
  5acbed:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acbf1:	be 17 00 00 00       	mov    esi,0x17
  5acbf6:	48 89 c7             	mov    rdi,rax
  5acbf9:	e8 08 7d f2 ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  5acbfe:	85 c0                	test   eax,eax
  5acc00:	74 07                	je     5acc09 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b33b>
  5acc02:	b8 01 00 00 00       	mov    eax,0x1
  5acc07:	eb 05                	jmp    5acc0e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b340>
  5acc09:	b8 00 00 00 00       	mov    eax,0x0
  5acc0e:	84 c0                	test   al,al
  5acc10:	74 0c                	je     5acc1e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b350>
  5acc12:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acc16:	48 89 c7             	mov    rdi,rax
  5acc19:	e8 22 ed 00 00       	call   5bb940 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a072>
  5acc1e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acc22:	48 05 4c 14 00 00    	add    rax,0x144c
  5acc28:	48 89 c7             	mov    rdi,rax
  5acc2b:	e8 dc dd 02 00       	call   5daa0c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa913e>
  5acc30:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5acc34:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5acc39:	0f 84 9c 00 00 00    	je     5accdb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b40d>
  5acc3f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5acc43:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  5acc46:	89 10                	mov    DWORD PTR [rax],edx
  5acc48:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5acc4c:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  5acc4f:	89 50 04             	mov    DWORD PTR [rax+0x4],edx
  5acc52:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5acc56:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  5acc59:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  5acc5c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5acc60:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  5acc63:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  5acc66:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5acc6a:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  5acc6d:	89 50 10             	mov    DWORD PTR [rax+0x10],edx
  5acc70:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5acc74:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  5acc77:	89 50 14             	mov    DWORD PTR [rax+0x14],edx
  5acc7a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acc7e:	48 89 c7             	mov    rdi,rax
  5acc81:	e8 68 d2 f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5acc86:	85 c0                	test   eax,eax
  5acc88:	0f 95 c0             	setne  al
  5acc8b:	84 c0                	test   al,al
  5acc8d:	74 1c                	je     5accab <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b3dd>
  5acc8f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acc93:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5acc99:	89 c2                	mov    edx,eax
  5acc9b:	81 e2 ff ff f7 ff    	and    edx,0xfff7ffff
  5acca1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acca5:	89 90 48 14 00 00    	mov    DWORD PTR [rax+0x1448],edx
  5accab:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5accaf:	48 89 c7             	mov    rdi,rax
  5accb2:	e8 ab 12 02 00       	call   5cdf62 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c694>
  5accb7:	48 8b 05 aa 12 8e 01 	mov    rax,QWORD PTR [rip+0x18e12aa]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5accbe:	48 89 c7             	mov    rdi,rax
  5accc1:	e8 c4 7d f2 ff       	call   4d4a8a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15a10>
  5accc6:	89 c2                	mov    edx,eax
  5accc8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acccc:	89 90 e4 18 00 00    	mov    DWORD PTR [rax+0x18e4],edx
  5accd2:	eb 07                	jmp    5accdb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b40d>
  5accd4:	90                   	nop
  5accd5:	eb 04                	jmp    5accdb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b40d>
  5accd7:	90                   	nop
  5accd8:	eb 01                	jmp    5accdb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b40d>
  5accda:	90                   	nop
  5accdb:	48 83 c4 58          	add    rsp,0x58
  5accdf:	5b                   	pop    rbx
  5acce0:	c9                   	leave
  5acce1:	c3                   	ret

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005af3cc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7dafe>:
  5af3cc:	55                   	push   rbp
  5af3cd:	48 89 e5             	mov    rbp,rsp
  5af3d0:	53                   	push   rbx
  5af3d1:	48 83 ec 68          	sub    rsp,0x68
  5af3d5:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  5af3d9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af3dd:	48 05 4c 14 00 00    	add    rax,0x144c
  5af3e3:	48 89 c7             	mov    rdi,rax
  5af3e6:	e8 a3 b6 02 00       	call   5daa8e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa91c0>
  5af3eb:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  5af3ef:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  5af3f4:	74 1e                	je     5af414 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7db46>
  5af3f6:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5af3fa:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af3fe:	48 89 d6             	mov    rsi,rdx
  5af401:	48 89 c7             	mov    rdi,rax
  5af404:	e8 e5 f5 ff ff       	call   5ae9ee <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7d120>
  5af409:	85 c0                	test   eax,eax
  5af40b:	74 07                	je     5af414 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7db46>
  5af40d:	b8 01 00 00 00       	mov    eax,0x1
  5af412:	eb 05                	jmp    5af419 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7db4b>
  5af414:	b8 00 00 00 00       	mov    eax,0x0
  5af419:	84 c0                	test   al,al
  5af41b:	0f 84 e7 06 00 00    	je     5afb08 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e23a>
  5af421:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af425:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5af429:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  5af42c:	48 89 88 f0 12 00 00 	mov    QWORD PTR [rax+0x12f0],rcx
  5af433:	48 8b 4a 08          	mov    rcx,QWORD PTR [rdx+0x8]
  5af437:	48 89 88 f8 12 00 00 	mov    QWORD PTR [rax+0x12f8],rcx
  5af43e:	48 8b 52 10          	mov    rdx,QWORD PTR [rdx+0x10]
  5af442:	48 89 90 00 13 00 00 	mov    QWORD PTR [rax+0x1300],rdx
  5af449:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af44d:	48 05 4c 14 00 00    	add    rax,0x144c
  5af453:	48 89 c7             	mov    rdi,rax
  5af456:	e8 71 b6 02 00       	call   5daacc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa91fe>
  5af45b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af45f:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5af463:	48 8b 8a f0 12 00 00 	mov    rcx,QWORD PTR [rdx+0x12f0]
  5af46a:	48 89 88 08 13 00 00 	mov    QWORD PTR [rax+0x1308],rcx
  5af471:	48 8b 8a f8 12 00 00 	mov    rcx,QWORD PTR [rdx+0x12f8]
  5af478:	48 89 88 10 13 00 00 	mov    QWORD PTR [rax+0x1310],rcx
  5af47f:	48 8b 92 00 13 00 00 	mov    rdx,QWORD PTR [rdx+0x1300]
  5af486:	48 89 90 18 13 00 00 	mov    QWORD PTR [rax+0x1318],rdx
  5af48d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af491:	48 89 c7             	mov    rdi,rax
  5af494:	e8 a5 ef ff ff       	call   5ae43e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cb70>
  5af499:	85 c0                	test   eax,eax
  5af49b:	0f 95 c0             	setne  al
  5af49e:	84 c0                	test   al,al
  5af4a0:	0f 84 65 06 00 00    	je     5afb0b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e23d>

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005ae43e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cb70>:
  5ae43e:	55                   	push   rbp
  5ae43f:	48 89 e5             	mov    rbp,rsp
  5ae442:	48 83 ec 30          	sub    rsp,0x30
  5ae446:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5ae44a:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  5ae451:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae455:	c6 80 58 01 00 00 00 	mov    BYTE PTR [rax+0x158],0x0
  5ae45c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae460:	48 8b 90 f0 12 00 00 	mov    rdx,QWORD PTR [rax+0x12f0]
  5ae467:	48 89 55 e0          	mov    QWORD PTR [rbp-0x20],rdx
  5ae46b:	48 8b 90 f8 12 00 00 	mov    rdx,QWORD PTR [rax+0x12f8]
  5ae472:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  5ae476:	48 8b 80 00 13 00 00 	mov    rax,QWORD PTR [rax+0x1300]
  5ae47d:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  5ae481:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae485:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5ae48b:	83 f8 1e             	cmp    eax,0x1e
  5ae48e:	0f 87 90 03 00 00    	ja     5ae824 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf56>
  5ae494:	89 c0                	mov    eax,eax
  5ae496:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  5ae49d:	00 
  5ae49e:	48 8d 05 6f 92 dd 00 	lea    rax,[rip+0xdd926f]        # 1387714 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x24214>
  5ae4a5:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  5ae4a8:	48 63 d0             	movsxd rdx,eax
  5ae4ab:	48 8d 05 62 92 dd 00 	lea    rax,[rip+0xdd9262]        # 1387714 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x24214>
  5ae4b2:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5ae4b6:	ff e0                	jmp    rax
  5ae4b8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae4bc:	48 89 c7             	mov    rdi,rax
  5ae4bf:	e8 b2 7d 00 00       	call   5b6276 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x849a8>
  5ae4c4:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae4c7:	e9 79 03 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae4cc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae4d0:	48 89 c7             	mov    rdi,rax
  5ae4d3:	e8 08 7f 00 00       	call   5b63e0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84b12>
  5ae4d8:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae4db:	e9 65 03 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae4e0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae4e4:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ae4ea:	83 f8 0d             	cmp    eax,0xd
  5ae4ed:	75 18                	jne    5ae507 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cc39>
  5ae4ef:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae4f3:	48 89 c7             	mov    rdi,rax
  5ae4f6:	e8 db 37 ff ff       	call   5a1cd6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x70408>
  5ae4fb:	83 f8 05             	cmp    eax,0x5
  5ae4fe:	75 07                	jne    5ae507 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cc39>
  5ae500:	b8 01 00 00 00       	mov    eax,0x1
  5ae505:	eb 05                	jmp    5ae50c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cc3e>
  5ae507:	b8 00 00 00 00       	mov    eax,0x0
  5ae50c:	84 c0                	test   al,al
  5ae50e:	0f 85 21 03 00 00    	jne    5ae835 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf67>
  5ae514:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae518:	48 89 c7             	mov    rdi,rax
  5ae51b:	e8 ec a2 00 00       	call   5b880c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86f3e>
  5ae520:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005b880c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86f3e>:
  5b880c:	55                   	push   rbp
  5b880d:	48 89 e5             	mov    rbp,rsp
  5b8810:	53                   	push   rbx
  5b8811:	48 81 ec 08 01 00 00 	sub    rsp,0x108
  5b8818:	48 89 bd 18 ff ff ff 	mov    QWORD PTR [rbp-0xe8],rdi
  5b881f:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8826:	8b 80 fc 12 00 00    	mov    eax,DWORD PTR [rax+0x12fc]
  5b882c:	25 ff ff 00 00       	and    eax,0xffff
  5b8831:	89 85 38 ff ff ff    	mov    DWORD PTR [rbp-0xc8],eax
  5b8837:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b883e:	8b 80 fc 12 00 00    	mov    eax,DWORD PTR [rax+0x12fc]
  5b8844:	c1 f8 10             	sar    eax,0x10
  5b8847:	25 ff 00 00 00       	and    eax,0xff
  5b884c:	89 85 3c ff ff ff    	mov    DWORD PTR [rbp-0xc4],eax
  5b8852:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8859:	48 89 c7             	mov    rdi,rax
  5b885c:	e8 33 73 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5b8861:	48 89 85 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rax
  5b8868:	48 83 bd 40 ff ff ff 	cmp    QWORD PTR [rbp-0xc0],0x0
  5b886f:	00 
  5b8870:	74 27                	je     5b8899 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86fcb>
  5b8872:	8b 8d 38 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xc8]
  5b8878:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  5b887f:	ba 00 00 00 00       	mov    edx,0x0
  5b8884:	89 ce                	mov    esi,ecx
  5b8886:	48 89 c7             	mov    rdi,rax
  5b8889:	e8 b4 37 f3 ff       	call   4ec042 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x31c0>
  5b888e:	85 c0                	test   eax,eax
  5b8890:	75 07                	jne    5b8899 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86fcb>
  5b8892:	b8 01 00 00 00       	mov    eax,0x1
  5b8897:	eb 05                	jmp    5b889e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86fd0>
  5b8899:	b8 00 00 00 00       	mov    eax,0x0
  5b889e:	84 c0                	test   al,al
  5b88a0:	74 0a                	je     5b88ac <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86fde>
  5b88a2:	b8 00 00 00 00       	mov    eax,0x0
  5b88a7:	e9 02 17 00 00       	jmp    5b9fae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x886e0>
  5b88ac:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b88b2:	8b 8d 38 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xc8]
  5b88b8:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b88bf:	89 ce                	mov    esi,ecx
  5b88c1:	48 89 c7             	mov    rdi,rax
  5b88c4:	e8 ed 73 00 00       	call   5bfcb6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e3e8>
  5b88c9:	85 c0                	test   eax,eax
  5b88cb:	0f 94 c0             	sete   al
  5b88ce:	84 c0                	test   al,al
  5b88d0:	74 0a                	je     5b88dc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8700e>
  5b88d2:	b8 00 00 00 00       	mov    eax,0x0
  5b88d7:	e9 d2 16 00 00       	jmp    5b9fae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x886e0>
  5b88dc:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b88e3:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b88e9:	be 77 01 00 00       	mov    esi,0x177
  5b88ee:	48 89 c7             	mov    rdi,rax
  5b88f1:	e8 44 bf f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b88f6:	85 c0                	test   eax,eax
  5b88f8:	0f 9f c0             	setg   al
  5b88fb:	84 c0                	test   al,al
  5b88fd:	0f 84 2d 01 00 00    	je     5b8a30 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87162>
  5b8903:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b890a:	c7 80 cc 18 00 00 00 	mov    DWORD PTR [rax+0x18cc],0x0
  5b8911:	00 00 00 
  5b8914:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b891b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b8921:	be 77 01 00 00       	mov    esi,0x177
  5b8926:	48 89 c7             	mov    rdi,rax
  5b8929:	e8 0c bf f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b892e:	48 8b 95 18 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe8]
  5b8935:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5b893c:	b9 00 00 00 00       	mov    ecx,0x0
  5b8941:	89 c2                	mov    edx,eax
  5b8943:	be 7a 01 00 00       	mov    esi,0x17a
  5b8948:	48 89 df             	mov    rdi,rbx
  5b894b:	e8 90 22 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b8950:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8957:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b895d:	be 9a 00 00 00       	mov    esi,0x9a
  5b8962:	48 89 c7             	mov    rdi,rax
  5b8965:	e8 d0 be f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b896a:	89 c3                	mov    ebx,eax
  5b896c:	c1 e3 08             	shl    ebx,0x8
  5b896f:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8976:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b897c:	be 99 00 00 00       	mov    esi,0x99
  5b8981:	48 89 c7             	mov    rdi,rax
  5b8984:	e8 b1 be f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b8989:	8d 04 03             	lea    eax,[rbx+rax*1]
  5b898c:	89 45 90             	mov    DWORD PTR [rbp-0x70],eax
  5b898f:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8996:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b899c:	48 89 c7             	mov    rdi,rax
  5b899f:	e8 80 1e 05 00       	call   60a824 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb290>
  5b89a4:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b89ab:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b89b1:	be 9a 00 00 00       	mov    esi,0x9a
  5b89b6:	48 89 c7             	mov    rdi,rax
  5b89b9:	e8 7c be f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b89be:	89 c3                	mov    ebx,eax
  5b89c0:	c1 e3 08             	shl    ebx,0x8
  5b89c3:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b89ca:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b89d0:	be 99 00 00 00       	mov    esi,0x99
  5b89d5:	48 89 c7             	mov    rdi,rax
  5b89d8:	e8 5d be f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b89dd:	8d 04 03             	lea    eax,[rbx+rax*1]
  5b89e0:	89 45 94             	mov    DWORD PTR [rbp-0x6c],eax
  5b89e3:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  5b89e6:	3b 45 90             	cmp    eax,DWORD PTR [rbp-0x70]
  5b89e9:	74 45                	je     5b8a30 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87162>
  5b89eb:	66 c7 85 20 ff ff ff 	mov    WORD PTR [rbp-0xe0],0x2c
  5b89f2:	2c 00 
  5b89f4:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  5b89f7:	66 89 85 22 ff ff ff 	mov    WORD PTR [rbp-0xde],ax
  5b89fe:	48 8b 95 18 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe8]
  5b8a05:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  5b8a0c:	41 b8 01 00 00 00    	mov    r8d,0x1
  5b8a12:	48 89 d1             	mov    rcx,rdx
  5b8a15:	ba 01 00 00 00       	mov    edx,0x1
  5b8a1a:	48 89 c6             	mov    rsi,rax
  5b8a1d:	48 8b 05 c4 3f 8d 01 	mov    rax,QWORD PTR [rip+0x18d3fc4]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b8a24:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5b8a2b:	e8 32 38 09 00       	call   64c262 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x1742>
  5b8a30:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8a37:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b8a3e:	98                   	cwde
  5b8a3f:	89 85 38 ff ff ff    	mov    DWORD PTR [rbp-0xc8],eax
  5b8a45:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8a4c:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5b8a53:	0f be c0             	movsx  eax,al
  5b8a56:	89 85 3c ff ff ff    	mov    DWORD PTR [rbp-0xc4],eax
  5b8a5c:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8a63:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5b8a6a:	0f be d0             	movsx  edx,al
  5b8a6d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8a74:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b8a7b:	98                   	cwde
  5b8a7c:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5b8a82:	b9 00 00 00 00       	mov    ecx,0x0
  5b8a87:	89 c6                	mov    esi,eax
  5b8a89:	48 8b 05 90 4e 8d 01 	mov    rax,QWORD PTR [rip+0x18d4e90]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5b8a90:	48 89 c7             	mov    rdi,rax
  5b8a93:	e8 a8 76 10 00       	call   6c0140 <_ZN13KSkillManagerD1Ev@@Base+0x1e44>
  5b8a98:	48 89 85 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rax
  5b8a9f:	48 83 bd 48 ff ff ff 	cmp    QWORD PTR [rbp-0xb8],0x0
  5b8aa6:	00 
  5b8aa7:	75 0a                	jne    5b8ab3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x871e5>
  5b8aa9:	b8 00 00 00 00       	mov    eax,0x0
  5b8aae:	e9 fb 14 00 00       	jmp    5b9fae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x886e0>
  5b8ab3:	c7 85 54 ff ff ff 00 	mov    DWORD PTR [rbp-0xac],0x0
  5b8aba:	00 00 00 
  5b8abd:	8b 85 54 ff ff ff    	mov    eax,DWORD PTR [rbp-0xac]
  5b8ac3:	0f b6 d0             	movzx  edx,al
  5b8ac6:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8acd:	89 d6                	mov    esi,edx
  5b8acf:	48 89 c7             	mov    rdi,rax
  5b8ad2:	e8 c5 eb 01 00       	call   5d769c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5dce>
  5b8ad7:	48 c7 85 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],0x0
  5b8ade:	00 00 00 00 
  5b8ae2:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8ae9:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5b8aef:	83 f8 ff             	cmp    eax,0xffffffff
  5b8af2:	75 6d                	jne    5b8b61 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87293>
  5b8af4:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8afb:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5b8b01:	89 c1                	mov    ecx,eax
  5b8b03:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8b0a:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5b8b0d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8b14:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5b8b17:	89 c6                	mov    esi,eax
  5b8b19:	48 8b 05 c8 3e 8d 01 	mov    rax,QWORD PTR [rip+0x18d3ec8]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b8b20:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5b8b27:	e8 de 88 08 00       	call   64140a <_ZN11KResListSvrD1Ev@@Base+0x1725a>
  5b8b2c:	89 45 98             	mov    DWORD PTR [rbp-0x68],eax
  5b8b2f:	83 7d 98 00          	cmp    DWORD PTR [rbp-0x68],0x0
  5b8b33:	7f 0a                	jg     5b8b3f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87271>
  5b8b35:	b8 00 00 00 00       	mov    eax,0x0
  5b8b3a:	e9 6f 14 00 00       	jmp    5b9fae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x886e0>
  5b8b3f:	48 8b 05 82 59 8d 01 	mov    rax,QWORD PTR [rip+0x18d5982]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b8b46:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b8b4d:	8b 55 98             	mov    edx,DWORD PTR [rbp-0x68]
  5b8b50:	89 d6                	mov    esi,edx
  5b8b52:	48 89 c7             	mov    rdi,rax
  5b8b55:	e8 d4 28 f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b8b5a:	48 89 85 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rax
  5b8b61:	48 c7 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],0x0
  5b8b68:	00 00 00 00 
  5b8b6c:	48 c7 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],0x0
  5b8b73:	00 00 00 00 
  5b8b77:	48 83 bd 58 ff ff ff 	cmp    QWORD PTR [rbp-0xa8],0x0
  5b8b7e:	00 
  5b8b7f:	74 1a                	je     5b8b9b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x872cd>
  5b8b81:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b8b88:	48 89 c7             	mov    rdi,rax
  5b8b8b:	e8 5e 13 f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b8b90:	85 c0                	test   eax,eax
  5b8b92:	74 07                	je     5b8b9b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x872cd>
  5b8b94:	b8 01 00 00 00       	mov    eax,0x1
  5b8b99:	eb 05                	jmp    5b8ba0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x872d2>
  5b8b9b:	b8 00 00 00 00       	mov    eax,0x0
  5b8ba0:	84 c0                	test   al,al
  5b8ba2:	74 30                	je     5b8bd4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87306>
  5b8ba4:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b8bab:	48 89 c7             	mov    rdi,rax
  5b8bae:	e8 55 13 f0 ff       	call   4b9f08 <Decrypt@@Base+0xc739>
  5b8bb3:	89 c2                	mov    edx,eax
  5b8bb5:	48 8b 05 0c 59 8d 01 	mov    rax,QWORD PTR [rip+0x18d590c]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b8bbc:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5b8bc3:	89 d6                	mov    esi,edx
  5b8bc5:	48 89 c7             	mov    rdi,rax
  5b8bc8:	e8 6f c3 f1 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  5b8bcd:	48 89 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rax
  5b8bd4:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8bdb:	48 89 c7             	mov    rdi,rax
  5b8bde:	e8 0b 13 f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b8be3:	85 c0                	test   eax,eax
  5b8be5:	0f 95 c0             	setne  al
  5b8be8:	84 c0                	test   al,al
  5b8bea:	74 30                	je     5b8c1c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8734e>
  5b8bec:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8bf3:	48 89 c7             	mov    rdi,rax
  5b8bf6:	e8 0d 13 f0 ff       	call   4b9f08 <Decrypt@@Base+0xc739>
  5b8bfb:	89 c2                	mov    edx,eax
  5b8bfd:	48 8b 05 c4 58 8d 01 	mov    rax,QWORD PTR [rip+0x18d58c4]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b8c04:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5b8c0b:	89 d6                	mov    esi,edx
  5b8c0d:	48 89 c7             	mov    rdi,rax
  5b8c10:	e8 27 c3 f1 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  5b8c15:	48 89 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rax
  5b8c1c:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8c23:	0f b6 80 41 14 00 00 	movzx  eax,BYTE PTR [rax+0x1441]
  5b8c2a:	84 c0                	test   al,al
  5b8c2c:	75 3c                	jne    5b8c6a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8739c>
  5b8c2e:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8c35:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  5b8c38:	0f be c8             	movsx  ecx,al
  5b8c3b:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8c42:	ba 01 00 00 00       	mov    edx,0x1
  5b8c47:	89 ce                	mov    esi,ecx
  5b8c49:	48 89 c7             	mov    rdi,rax
  5b8c4c:	e8 c1 e9 01 00       	call   5d7612 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5d44>
  5b8c51:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8c58:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  5b8c5b:	89 c2                	mov    edx,eax
  5b8c5d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8c64:	88 90 43 14 00 00    	mov    BYTE PTR [rax+0x1443],dl
  5b8c6a:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b8c71:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b8c74:	48 83 c0 10          	add    rax,0x10
  5b8c78:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b8c7b:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  5b8c82:	be 04 00 00 00       	mov    esi,0x4
  5b8c87:	48 89 d7             	mov    rdi,rdx
  5b8c8a:	ff d0                	call   rax
  5b8c8c:	89 85 74 ff ff ff    	mov    DWORD PTR [rbp-0x8c],eax
  5b8c92:	83 bd 74 ff ff ff 08 	cmp    DWORD PTR [rbp-0x8c],0x8
  5b8c99:	75 17                	jne    5b8cb2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x873e4>
  5b8c9b:	48 8b 05 26 58 8d 01 	mov    rax,QWORD PTR [rip+0x18d5826]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b8ca2:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5b8ca5:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8cac:	89 90 dc 18 00 00    	mov    DWORD PTR [rax+0x18dc],edx
  5b8cb2:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8cb9:	48 89 c7             	mov    rdi,rax
  5b8cbc:	e8 2d 12 f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b8cc1:	85 c0                	test   eax,eax
  5b8cc3:	0f 95 c0             	setne  al
  5b8cc6:	84 c0                	test   al,al
  5b8cc8:	0f 84 e8 02 00 00    	je     5b8fb6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x876e8>
  5b8cce:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8cd5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b8cdb:	be c1 00 00 00       	mov    esi,0xc1
  5b8ce0:	48 89 c7             	mov    rdi,rax
  5b8ce3:	e8 52 bb f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b8ce8:	83 e0 08             	and    eax,0x8
  5b8ceb:	85 c0                	test   eax,eax
  5b8ced:	75 2a                	jne    5b8d19 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8744b>
  5b8cef:	83 bd 74 ff ff ff 31 	cmp    DWORD PTR [rbp-0x8c],0x31
  5b8cf6:	7e 09                	jle    5b8d01 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87433>
  5b8cf8:	83 bd 74 ff ff ff 32 	cmp    DWORD PTR [rbp-0x8c],0x32
  5b8cff:	7e 18                	jle    5b8d19 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8744b>
  5b8d01:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8d08:	8b 80 00 13 00 00    	mov    eax,DWORD PTR [rax+0x1300]
  5b8d0e:	85 c0                	test   eax,eax
  5b8d10:	74 07                	je     5b8d19 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8744b>
  5b8d12:	b8 01 00 00 00       	mov    eax,0x1
  5b8d17:	eb 05                	jmp    5b8d1e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87450>
  5b8d19:	b8 00 00 00 00       	mov    eax,0x0
  5b8d1e:	84 c0                	test   al,al
  5b8d20:	0f 84 c4 02 00 00    	je     5b8fea <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8771c>
  5b8d26:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8d2d:	8b 80 00 13 00 00    	mov    eax,DWORD PTR [rax+0x1300]
  5b8d33:	88 45 9e             	mov    BYTE PTR [rbp-0x62],al
  5b8d36:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8d3d:	8b 80 00 13 00 00    	mov    eax,DWORD PTR [rax+0x1300]
  5b8d43:	c1 f8 08             	sar    eax,0x8
  5b8d46:	88 45 9f             	mov    BYTE PTR [rbp-0x61],al
  5b8d49:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8d50:	0f b6 80 40 14 00 00 	movzx  eax,BYTE PTR [rax+0x1440]
  5b8d57:	3a 45 9e             	cmp    al,BYTE PTR [rbp-0x62]
  5b8d5a:	0f 85 da 00 00 00    	jne    5b8e3a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8756c>
  5b8d60:	80 7d 9f 14          	cmp    BYTE PTR [rbp-0x61],0x14
  5b8d64:	77 17                	ja     5b8d7d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x874af>
  5b8d66:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8d6d:	0f b6 80 41 14 00 00 	movzx  eax,BYTE PTR [rax+0x1441]
  5b8d74:	3a 45 9f             	cmp    al,BYTE PTR [rbp-0x61]
  5b8d77:	0f 86 89 00 00 00    	jbe    5b8e06 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87538>
  5b8d7d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8d84:	be 00 00 00 00       	mov    esi,0x0
  5b8d89:	48 89 c7             	mov    rdi,rax
  5b8d8c:	e8 c9 53 01 00       	call   5ce15a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c88c>
  5b8d91:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8d98:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b8d9f:	98                   	cwde
  5b8da0:	89 c6                	mov    esi,eax
  5b8da2:	48 8b 05 77 4b 8d 01 	mov    rax,QWORD PTR [rip+0x18d4b77]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5b8da9:	48 89 c7             	mov    rdi,rax
  5b8dac:	e8 9f e4 01 00       	call   5d7250 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5982>
  5b8db1:	83 f8 0a             	cmp    eax,0xa
  5b8db4:	0f 94 c0             	sete   al
  5b8db7:	84 c0                	test   al,al
  5b8db9:	74 41                	je     5b8dfc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8752e>
  5b8dbb:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8dc2:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b8dc9:	48 0f bf c0          	movsx  rax,ax
  5b8dcd:	48 89 c2             	mov    rdx,rax
  5b8dd0:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8dd7:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b8dde:	41 b9 01 00 00 00    	mov    r9d,0x1
  5b8de4:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b8dea:	b9 00 00 00 00       	mov    ecx,0x0
  5b8def:	be 08 00 00 00       	mov    esi,0x8
  5b8df4:	48 89 c7             	mov    rdi,rax
  5b8df7:	e8 b4 23 ff ff       	call   5ab1b0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x798e2>
  5b8dfc:	b8 00 00 00 00       	mov    eax,0x0
  5b8e01:	e9 a8 11 00 00       	jmp    5b9fae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x886e0>
  5b8e06:	80 7d 9f 09          	cmp    BYTE PTR [rbp-0x61],0x9
  5b8e0a:	76 14                	jbe    5b8e20 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87552>
  5b8e0c:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8e13:	be 00 00 00 00       	mov    esi,0x0
  5b8e18:	48 89 c7             	mov    rdi,rax
  5b8e1b:	e8 3a 53 01 00       	call   5ce15a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c88c>
  5b8e20:	0f b6 55 9f          	movzx  edx,BYTE PTR [rbp-0x61]
  5b8e24:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8e2b:	89 d6                	mov    esi,edx
  5b8e2d:	48 89 c7             	mov    rdi,rax
  5b8e30:	e8 73 e7 01 00       	call   5d75a8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5cda>
  5b8e35:	e9 b0 01 00 00       	jmp    5b8fea <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8771c>
  5b8e3a:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8e41:	0f b6 80 43 14 00 00 	movzx  eax,BYTE PTR [rax+0x1443]
  5b8e48:	3a 45 9e             	cmp    al,BYTE PTR [rbp-0x62]
  5b8e4b:	0f 85 dc 00 00 00    	jne    5b8f2d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8765f>
  5b8e51:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8e58:	0f b6 80 44 14 00 00 	movzx  eax,BYTE PTR [rax+0x1444]
  5b8e5f:	83 f0 01             	xor    eax,0x1
  5b8e62:	84 c0                	test   al,al
  5b8e64:	0f 84 89 00 00 00    	je     5b8ef3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87625>
  5b8e6a:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8e71:	be 01 00 00 00       	mov    esi,0x1
  5b8e76:	48 89 c7             	mov    rdi,rax
  5b8e79:	e8 dc 52 01 00       	call   5ce15a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c88c>
  5b8e7e:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8e85:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b8e8c:	98                   	cwde
  5b8e8d:	89 c6                	mov    esi,eax
  5b8e8f:	48 8b 05 8a 4a 8d 01 	mov    rax,QWORD PTR [rip+0x18d4a8a]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5b8e96:	48 89 c7             	mov    rdi,rax
  5b8e99:	e8 b2 e3 01 00       	call   5d7250 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5982>
  5b8e9e:	83 f8 0a             	cmp    eax,0xa
  5b8ea1:	0f 94 c0             	sete   al
  5b8ea4:	84 c0                	test   al,al
  5b8ea6:	74 41                	je     5b8ee9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8761b>
  5b8ea8:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8eaf:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b8eb6:	48 0f bf c0          	movsx  rax,ax
  5b8eba:	48 89 c2             	mov    rdx,rax
  5b8ebd:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8ec4:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b8ecb:	41 b9 01 00 00 00    	mov    r9d,0x1
  5b8ed1:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b8ed7:	b9 00 00 00 00       	mov    ecx,0x0
  5b8edc:	be 08 00 00 00       	mov    esi,0x8
  5b8ee1:	48 89 c7             	mov    rdi,rax
  5b8ee4:	e8 c7 22 ff ff       	call   5ab1b0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x798e2>
  5b8ee9:	b8 00 00 00 00       	mov    eax,0x0
  5b8eee:	e9 bb 10 00 00       	jmp    5b9fae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x886e0>
  5b8ef3:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8efa:	0f b6 80 43 14 00 00 	movzx  eax,BYTE PTR [rax+0x1443]
  5b8f01:	0f be c8             	movsx  ecx,al
  5b8f04:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8f0b:	ba 01 00 00 00       	mov    edx,0x1
  5b8f10:	89 ce                	mov    esi,ecx
  5b8f12:	48 89 c7             	mov    rdi,rax
  5b8f15:	e8 f8 e6 01 00       	call   5d7612 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5d44>
  5b8f1a:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8f21:	c6 80 44 14 00 00 00 	mov    BYTE PTR [rax+0x1444],0x0
  5b8f28:	e9 bd 00 00 00       	jmp    5b8fea <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8771c>
  5b8f2d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8f34:	be 00 00 00 00       	mov    esi,0x0
  5b8f39:	48 89 c7             	mov    rdi,rax
  5b8f3c:	e8 19 52 01 00       	call   5ce15a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c88c>
  5b8f41:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8f48:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b8f4f:	98                   	cwde
  5b8f50:	89 c6                	mov    esi,eax
  5b8f52:	48 8b 05 c7 49 8d 01 	mov    rax,QWORD PTR [rip+0x18d49c7]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5b8f59:	48 89 c7             	mov    rdi,rax
  5b8f5c:	e8 ef e2 01 00       	call   5d7250 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5982>
  5b8f61:	83 f8 0a             	cmp    eax,0xa
  5b8f64:	0f 94 c0             	sete   al
  5b8f67:	84 c0                	test   al,al
  5b8f69:	74 41                	je     5b8fac <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x876de>
  5b8f6b:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8f72:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b8f79:	48 0f bf c0          	movsx  rax,ax
  5b8f7d:	48 89 c2             	mov    rdx,rax
  5b8f80:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8f87:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b8f8e:	41 b9 01 00 00 00    	mov    r9d,0x1
  5b8f94:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b8f9a:	b9 00 00 00 00       	mov    ecx,0x0
  5b8f9f:	be 08 00 00 00       	mov    esi,0x8
  5b8fa4:	48 89 c7             	mov    rdi,rax
  5b8fa7:	e8 04 22 ff ff       	call   5ab1b0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x798e2>
  5b8fac:	b8 00 00 00 00       	mov    eax,0x0
  5b8fb1:	e9 f8 0f 00 00       	jmp    5b9fae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x886e0>
  5b8fb6:	48 8b 05 ab 4f 8d 01 	mov    rax,QWORD PTR [rip+0x18d4fab]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5b8fbd:	48 89 c7             	mov    rdi,rax
  5b8fc0:	e8 c5 ba f1 ff       	call   4d4a8a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15a10>
  5b8fc5:	89 c7                	mov    edi,eax
  5b8fc7:	e8 cc 31 e9 ff       	call   44c198 <srand@plt>
  5b8fcc:	e8 17 2f e9 ff       	call   44bee8 <rand@plt>
  5b8fd1:	0f be c8             	movsx  ecx,al
  5b8fd4:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b8fdb:	ba 01 00 00 00       	mov    edx,0x1
  5b8fe0:	89 ce                	mov    esi,ecx
  5b8fe2:	48 89 c7             	mov    rdi,rax
  5b8fe5:	e8 28 e6 01 00       	call   5d7612 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5d44>
  5b8fea:	83 bd 74 ff ff ff 00 	cmp    DWORD PTR [rbp-0x8c],0x0
  5b8ff1:	0f 84 f8 00 00 00    	je     5b90ef <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87821>
  5b8ff7:	83 bd 74 ff ff ff 03 	cmp    DWORD PTR [rbp-0x8c],0x3
  5b8ffe:	0f 84 eb 00 00 00    	je     5b90ef <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87821>
  5b9004:	83 bd 74 ff ff ff 19 	cmp    DWORD PTR [rbp-0x8c],0x19
  5b900b:	0f 84 de 00 00 00    	je     5b90ef <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87821>
  5b9011:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9018:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b901e:	be 97 00 00 00       	mov    esi,0x97
  5b9023:	48 89 c7             	mov    rdi,rax
  5b9026:	e8 0f b8 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b902b:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  5b902e:	83 7d a0 00          	cmp    DWORD PTR [rbp-0x60],0x0
  5b9032:	7e 28                	jle    5b905c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8778e>
  5b9034:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  5b9037:	89 c2                	mov    edx,eax
  5b9039:	f7 da                	neg    edx
  5b903b:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9042:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9048:	b9 00 00 00 00       	mov    ecx,0x0
  5b904d:	be 97 00 00 00       	mov    esi,0x97
  5b9052:	48 89 c7             	mov    rdi,rax
  5b9055:	e8 86 1b 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b905a:	eb 24                	jmp    5b9080 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x877b2>
  5b905c:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9063:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9069:	b9 00 00 00 00       	mov    ecx,0x0
  5b906e:	ba 00 00 00 00       	mov    edx,0x0
  5b9073:	be 97 00 00 00       	mov    esi,0x97
  5b9078:	48 89 c7             	mov    rdi,rax
  5b907b:	e8 60 1b 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b9080:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9087:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b908d:	be 98 00 00 00       	mov    esi,0x98
  5b9092:	48 89 c7             	mov    rdi,rax
  5b9095:	e8 a0 b7 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b909a:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  5b909d:	83 7d a4 00          	cmp    DWORD PTR [rbp-0x5c],0x0
  5b90a1:	7e 28                	jle    5b90cb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x877fd>
  5b90a3:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  5b90a6:	89 c2                	mov    edx,eax
  5b90a8:	f7 da                	neg    edx
  5b90aa:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b90b1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b90b7:	b9 00 00 00 00       	mov    ecx,0x0
  5b90bc:	be 98 00 00 00       	mov    esi,0x98
  5b90c1:	48 89 c7             	mov    rdi,rax
  5b90c4:	e8 17 1b 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b90c9:	eb 24                	jmp    5b90ef <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87821>
  5b90cb:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b90d2:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b90d8:	b9 00 00 00 00       	mov    ecx,0x0
  5b90dd:	ba 00 00 00 00       	mov    edx,0x0
  5b90e2:	be 98 00 00 00       	mov    esi,0x98
  5b90e7:	48 89 c7             	mov    rdi,rax
  5b90ea:	e8 f1 1a 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b90ef:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b90f6:	48 05 c4 13 00 00    	add    rax,0x13c4
  5b90fc:	48 89 c7             	mov    rdi,rax
  5b90ff:	e8 02 de 01 00       	call   5d6f06 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5638>
  5b9104:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b910b:	c6 80 a0 13 00 00 00 	mov    BYTE PTR [rax+0x13a0],0x0
  5b9112:	83 bd 74 ff ff ff 06 	cmp    DWORD PTR [rbp-0x8c],0x6
  5b9119:	75 14                	jne    5b912f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87861>
  5b911b:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9122:	48 89 c7             	mov    rdi,rax
  5b9125:	e8 76 13 00 00       	call   5ba4a0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88bd2>
  5b912a:	e9 7f 0e 00 00       	jmp    5b9fae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x886e0>
  5b912f:	83 bd 74 ff ff ff 07 	cmp    DWORD PTR [rbp-0x8c],0x7
  5b9136:	74 09                	je     5b9141 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87873>
  5b9138:	83 bd 74 ff ff ff 0e 	cmp    DWORD PTR [rbp-0x8c],0xe
  5b913f:	75 14                	jne    5b9155 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87887>
  5b9141:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9148:	48 89 c7             	mov    rdi,rax
  5b914b:	e8 e4 13 00 00       	call   5ba534 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88c66>
  5b9150:	e9 59 0e 00 00       	jmp    5b9fae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x886e0>
  5b9155:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b915c:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b9163:	98                   	cwde
  5b9164:	89 c6                	mov    esi,eax
  5b9166:	48 8b 05 b3 47 8d 01 	mov    rax,QWORD PTR [rip+0x18d47b3]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5b916d:	48 89 c7             	mov    rdi,rax
  5b9170:	e8 db e0 01 00       	call   5d7250 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5982>
  5b9175:	83 f8 0b             	cmp    eax,0xb
  5b9178:	74 3e                	je     5b91b8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x878ea>
  5b917a:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9181:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b9188:	98                   	cwde
  5b9189:	89 c6                	mov    esi,eax
  5b918b:	48 8b 05 8e 47 8d 01 	mov    rax,QWORD PTR [rip+0x18d478e]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5b9192:	48 89 c7             	mov    rdi,rax
  5b9195:	e8 b6 e0 01 00       	call   5d7250 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5982>
  5b919a:	83 f8 0d             	cmp    eax,0xd
  5b919d:	74 19                	je     5b91b8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x878ea>
  5b919f:	83 bd 74 ff ff ff 31 	cmp    DWORD PTR [rbp-0x8c],0x31
  5b91a6:	7e 09                	jle    5b91b1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x878e3>
  5b91a8:	83 bd 74 ff ff ff 32 	cmp    DWORD PTR [rbp-0x8c],0x32
  5b91af:	7e 07                	jle    5b91b8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x878ea>
  5b91b1:	b8 01 00 00 00       	mov    eax,0x1
  5b91b6:	eb 05                	jmp    5b91bd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x878ef>
  5b91b8:	b8 00 00 00 00       	mov    eax,0x0
  5b91bd:	84 c0                	test   al,al
  5b91bf:	0f 84 18 01 00 00    	je     5b92dd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87a0f>
  5b91c5:	48 8b 05 fc 52 8d 01 	mov    rax,QWORD PTR [rip+0x18d52fc]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b91cc:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5b91cf:	89 c2                	mov    edx,eax
  5b91d1:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b91d8:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b91df:	98                   	cwde
  5b91e0:	48 8b 8d 18 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe8]
  5b91e7:	48 81 c1 d8 14 00 00 	add    rcx,0x14d8
  5b91ee:	89 c6                	mov    esi,eax
  5b91f0:	48 89 cf             	mov    rdi,rcx
  5b91f3:	e8 3a c2 0f 00       	call   6b5432 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xb650>
  5b91f8:	89 45 a8             	mov    DWORD PTR [rbp-0x58],eax
  5b91fb:	83 7d a8 00          	cmp    DWORD PTR [rbp-0x58],0x0
  5b91ff:	7e 0a                	jle    5b920b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8793d>
  5b9201:	b8 00 00 00 00       	mov    eax,0x0
  5b9206:	e9 a3 0d 00 00       	jmp    5b9fae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x886e0>
  5b920b:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9212:	48 8d b0 f8 12 00 00 	lea    rsi,[rax+0x12f8]
  5b9219:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9220:	48 8d 88 f4 12 00 00 	lea    rcx,[rax+0x12f4]
  5b9227:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b922e:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5b9231:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b9237:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b923e:	49 89 f0             	mov    r8,rsi
  5b9241:	89 de                	mov    esi,ebx
  5b9243:	48 89 c7             	mov    rdi,rax
  5b9246:	e8 2b 75 0e 00       	call   6a0776 <_ZN10KMissleSetD1Ev@@Base+0xb484>
  5b924b:	85 c0                	test   eax,eax
  5b924d:	0f 94 c0             	sete   al
  5b9250:	84 c0                	test   al,al
  5b9252:	74 0a                	je     5b925e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87990>
  5b9254:	b8 00 00 00 00       	mov    eax,0x0
  5b9259:	e9 50 0d 00 00       	jmp    5b9fae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x886e0>
  5b925e:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9265:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5b926b:	83 f8 ff             	cmp    eax,0xffffffff
  5b926e:	75 6d                	jne    5b92dd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87a0f>
  5b9270:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9277:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5b927d:	89 c1                	mov    ecx,eax
  5b927f:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9286:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5b9289:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9290:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5b9293:	89 c6                	mov    esi,eax
  5b9295:	48 8b 05 4c 37 8d 01 	mov    rax,QWORD PTR [rip+0x18d374c]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b929c:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5b92a3:	e8 62 81 08 00       	call   64140a <_ZN11KResListSvrD1Ev@@Base+0x1725a>
  5b92a8:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  5b92ab:	83 7d ac 00          	cmp    DWORD PTR [rbp-0x54],0x0
  5b92af:	7f 0a                	jg     5b92bb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x879ed>
  5b92b1:	b8 00 00 00 00       	mov    eax,0x0
  5b92b6:	e9 f3 0c 00 00       	jmp    5b9fae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x886e0>
  5b92bb:	48 8b 05 06 52 8d 01 	mov    rax,QWORD PTR [rip+0x18d5206]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b92c2:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b92c9:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  5b92cc:	89 d6                	mov    esi,edx
  5b92ce:	48 89 c7             	mov    rdi,rax
  5b92d1:	e8 58 21 f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b92d6:	48 89 85 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rax
  5b92dd:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b92e4:	48 89 c7             	mov    rdi,rax
  5b92e7:	e8 02 0c f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b92ec:	85 c0                	test   eax,eax
  5b92ee:	0f 95 c0             	setne  al
  5b92f1:	84 c0                	test   al,al
  5b92f3:	0f 84 4a 03 00 00    	je     5b9643 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87d75>
  5b92f9:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b9300:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9303:	48 83 c0 18          	add    rax,0x18
  5b9307:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b930a:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b9310:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  5b9317:	be 07 00 00 00       	mov    esi,0x7
  5b931c:	48 89 cf             	mov    rdi,rcx
  5b931f:	ff d0                	call   rax
  5b9321:	89 45 b0             	mov    DWORD PTR [rbp-0x50],eax
  5b9324:	83 7d b0 00          	cmp    DWORD PTR [rbp-0x50],0x0
  5b9328:	0f 84 ee 00 00 00    	je     5b941c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87b4e>
  5b932e:	c6 45 b7 01          	mov    BYTE PTR [rbp-0x49],0x1
  5b9332:	83 7d b0 00          	cmp    DWORD PTR [rbp-0x50],0x0
  5b9336:	79 07                	jns    5b933f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87a71>
  5b9338:	f7 5d b0             	neg    DWORD PTR [rbp-0x50]
  5b933b:	c6 45 b7 00          	mov    BYTE PTR [rbp-0x49],0x0
  5b933f:	80 7d b7 00          	cmp    BYTE PTR [rbp-0x49],0x0
  5b9343:	74 17                	je     5b935c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87a8e>
  5b9345:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b934c:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5b9353:	66 85 c0             	test   ax,ax
  5b9356:	7e 04                	jle    5b935c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87a8e>
  5b9358:	c6 45 b7 00          	mov    BYTE PTR [rbp-0x49],0x0
  5b935c:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9363:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9369:	be 0f 01 00 00       	mov    esi,0x10f
  5b936e:	48 89 c7             	mov    rdi,rax
  5b9371:	e8 c4 b4 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b9376:	01 45 b0             	add    DWORD PTR [rbp-0x50],eax
  5b9379:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9380:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9386:	be be 00 00 00       	mov    esi,0xbe
  5b938b:	48 89 c7             	mov    rdi,rax
  5b938e:	e8 a7 b4 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b9393:	3b 45 b0             	cmp    eax,DWORD PTR [rbp-0x50]
  5b9396:	0f 9c c0             	setl   al
  5b9399:	84 c0                	test   al,al
  5b939b:	74 1d                	je     5b93ba <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87aec>
  5b939d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b93a4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b93aa:	be be 00 00 00       	mov    esi,0xbe
  5b93af:	48 89 c7             	mov    rdi,rax
  5b93b2:	e8 83 b4 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b93b7:	89 45 b0             	mov    DWORD PTR [rbp-0x50],eax
  5b93ba:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b93c1:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  5b93c8:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  5b93cb:	b9 00 00 00 00       	mov    ecx,0x0
  5b93d0:	89 c2                	mov    edx,eax
  5b93d2:	be bc 00 00 00       	mov    esi,0xbc
  5b93d7:	48 89 df             	mov    rdi,rbx
  5b93da:	e8 01 18 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b93df:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b93e6:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b93ec:	be bd 00 00 00       	mov    esi,0xbd
  5b93f1:	48 89 c7             	mov    rdi,rax
  5b93f4:	e8 41 b4 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b93f9:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  5b93fc:	80 7d b7 00          	cmp    BYTE PTR [rbp-0x49],0x0
  5b9400:	0f 84 3d 02 00 00    	je     5b9643 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87d75>
  5b9406:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  5b9409:	3b 45 b0             	cmp    eax,DWORD PTR [rbp-0x50]
  5b940c:	0f 8c 31 02 00 00    	jl     5b9643 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87d75>
  5b9412:	b8 00 00 00 00       	mov    eax,0x0
  5b9417:	e9 92 0b 00 00       	jmp    5b9fae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x886e0>
  5b941c:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b9423:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9426:	48 83 c0 18          	add    rax,0x18
  5b942a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b942d:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b9433:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  5b943a:	be 02 00 00 00       	mov    esi,0x2
  5b943f:	48 89 cf             	mov    rdi,rcx
  5b9442:	ff d0                	call   rax
  5b9444:	85 c0                	test   eax,eax
  5b9446:	0f 9f c0             	setg   al
  5b9449:	84 c0                	test   al,al
  5b944b:	0f 84 f2 01 00 00    	je     5b9643 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87d75>
  5b9451:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9458:	8b 80 0c 13 00 00    	mov    eax,DWORD PTR [rax+0x130c]
  5b945e:	83 f8 ff             	cmp    eax,0xffffffff
  5b9461:	0f 85 99 00 00 00    	jne    5b9500 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87c32>
  5b9467:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b946e:	8b 80 10 13 00 00    	mov    eax,DWORD PTR [rax+0x1310]
  5b9474:	89 c1                	mov    ecx,eax
  5b9476:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b947d:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5b9480:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9487:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5b948a:	89 c6                	mov    esi,eax
  5b948c:	48 8b 05 55 35 8d 01 	mov    rax,QWORD PTR [rip+0x18d3555]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b9493:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5b949a:	e8 6b 7f 08 00       	call   64140a <_ZN11KResListSvrD1Ev@@Base+0x1725a>
  5b949f:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  5b94a2:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  5b94a6:	7e 58                	jle    5b9500 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87c32>
  5b94a8:	48 8b 05 19 50 8d 01 	mov    rax,QWORD PTR [rip+0x18d5019]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b94af:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b94b6:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  5b94b9:	89 d6                	mov    esi,edx
  5b94bb:	48 89 c7             	mov    rdi,rax
  5b94be:	e8 6b 1f f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b94c3:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5b94c7:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5b94cc:	74 32                	je     5b9500 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87c32>
  5b94ce:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5b94d2:	48 89 c7             	mov    rdi,rax
  5b94d5:	e8 14 0a f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b94da:	85 c0                	test   eax,eax
  5b94dc:	0f 94 c0             	sete   al
  5b94df:	84 c0                	test   al,al
  5b94e1:	74 1d                	je     5b9500 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87c32>
  5b94e3:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b94ea:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5b94ee:	48 81 c2 f8 0e 00 00 	add    rdx,0xef8
  5b94f5:	48 89 c6             	mov    rsi,rax
  5b94f8:	48 89 d7             	mov    rdi,rdx
  5b94fb:	e8 ae 27 fd ff       	call   58bcae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a3e0>
  5b9500:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9507:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b950d:	be bd 00 00 00       	mov    esi,0xbd
  5b9512:	48 89 c7             	mov    rdi,rax
  5b9515:	e8 20 b3 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b951a:	85 c0                	test   eax,eax
  5b951c:	0f 94 c0             	sete   al
  5b951f:	84 c0                	test   al,al
  5b9521:	0f 84 1c 01 00 00    	je     5b9643 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87d75>
  5b9527:	c6 45 cb 01          	mov    BYTE PTR [rbp-0x35],0x1
  5b952b:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9532:	66 c7 80 b8 18 00 00 	mov    WORD PTR [rax+0x18b8],0x0
  5b9539:	00 00 
  5b953b:	83 bd 74 ff ff ff 1e 	cmp    DWORD PTR [rbp-0x8c],0x1e
  5b9542:	0f 87 d8 00 00 00    	ja     5b9620 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87d52>
  5b9548:	8b 85 74 ff ff ff    	mov    eax,DWORD PTR [rbp-0x8c]
  5b954e:	48 98                	cdqe
  5b9550:	ba 01 00 00 00       	mov    edx,0x1
  5b9555:	48 89 d3             	mov    rbx,rdx
  5b9558:	89 c1                	mov    ecx,eax
  5b955a:	48 d3 e3             	shl    rbx,cl
  5b955d:	48 89 d8             	mov    rax,rbx
  5b9560:	48 89 c2             	mov    rdx,rax
  5b9563:	81 e2 06 83 1d 70    	and    edx,0x701d8306
  5b9569:	48 85 d2             	test   rdx,rdx
  5b956c:	75 0f                	jne    5b957d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87caf>
  5b956e:	25 00 04 80 00       	and    eax,0x800400
  5b9573:	48 85 c0             	test   rax,rax
  5b9576:	75 6a                	jne    5b95e2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87d14>
  5b9578:	e9 a3 00 00 00       	jmp    5b9620 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87d52>
  5b957d:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b9584:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9587:	48 83 c0 18          	add    rax,0x18
  5b958b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b958e:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b9594:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  5b959b:	be 41 00 00 00       	mov    esi,0x41
  5b95a0:	48 89 cf             	mov    rdi,rcx
  5b95a3:	ff d0                	call   rax
  5b95a5:	89 c1                	mov    ecx,eax
  5b95a7:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b95ae:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5b95b1:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b95b7:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b95be:	41 89 c8             	mov    r8d,ecx
  5b95c1:	b9 00 00 00 00       	mov    ecx,0x0
  5b95c6:	89 de                	mov    esi,ebx
  5b95c8:	48 89 c7             	mov    rdi,rax
  5b95cb:	e8 6c 12 0f 00       	call   6aa83c <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xa5a>
  5b95d0:	89 c2                	mov    edx,eax
  5b95d2:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b95d9:	66 89 90 b6 18 00 00 	mov    WORD PTR [rax+0x18b6],dx
  5b95e0:	eb 42                	jmp    5b9624 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87d56>
  5b95e2:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b95e9:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5b95ec:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b95f2:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b95f9:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5b95ff:	b9 00 00 00 00       	mov    ecx,0x0
  5b9604:	89 de                	mov    esi,ebx
  5b9606:	48 89 c7             	mov    rdi,rax
  5b9609:	e8 2e 12 0f 00       	call   6aa83c <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xa5a>
  5b960e:	89 c2                	mov    edx,eax
  5b9610:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9617:	66 89 90 b6 18 00 00 	mov    WORD PTR [rax+0x18b6],dx
  5b961e:	eb 04                	jmp    5b9624 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87d56>
  5b9620:	c6 45 cb 00          	mov    BYTE PTR [rbp-0x35],0x0
  5b9624:	80 7d cb 00          	cmp    BYTE PTR [rbp-0x35],0x0
  5b9628:	74 19                	je     5b9643 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87d75>
  5b962a:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9631:	ba 01 00 00 00       	mov    edx,0x1
  5b9636:	be 00 10 00 00       	mov    esi,0x1000
  5b963b:	48 89 c7             	mov    rdi,rax
  5b963e:	e8 55 fd fe ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  5b9643:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b964a:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b9651:	98                   	cwde
  5b9652:	89 c6                	mov    esi,eax
  5b9654:	48 8b 05 c5 42 8d 01 	mov    rax,QWORD PTR [rip+0x18d42c5]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5b965b:	48 89 c7             	mov    rdi,rax
  5b965e:	e8 4b dc 01 00       	call   5d72ae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa59e0>
  5b9663:	85 c0                	test   eax,eax
  5b9665:	0f 95 c0             	setne  al
  5b9668:	84 c0                	test   al,al
  5b966a:	74 4f                	je     5b96bb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87ded>
  5b966c:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9673:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9679:	be 9f 00 00 00       	mov    esi,0x9f
  5b967e:	48 89 c7             	mov    rdi,rax
  5b9681:	e8 b4 b1 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b9686:	89 c2                	mov    edx,eax
  5b9688:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b968f:	89 d6                	mov    esi,edx
  5b9691:	48 89 c7             	mov    rdi,rax
  5b9694:	e8 b1 df 01 00       	call   5d764a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5d7c>
  5b9699:	84 c0                	test   al,al
  5b969b:	74 10                	je     5b96ad <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87ddf>
  5b969d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b96a4:	c6 80 a0 13 00 00 01 	mov    BYTE PTR [rax+0x13a0],0x1
  5b96ab:	eb 0e                	jmp    5b96bb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87ded>
  5b96ad:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b96b4:	c6 80 a0 13 00 00 00 	mov    BYTE PTR [rax+0x13a0],0x0
  5b96bb:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b96c2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b96c5:	48 83 c0 20          	add    rax,0x20
  5b96c9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b96cc:	48 8b 8d 18 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe8]
  5b96d3:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b96d9:	48 8b 9d 48 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xb8]
  5b96e0:	be 10 00 00 00       	mov    esi,0x10
  5b96e5:	48 89 df             	mov    rdi,rbx
  5b96e8:	ff d0                	call   rax
  5b96ea:	89 85 78 ff ff ff    	mov    DWORD PTR [rbp-0x88],eax
  5b96f0:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b96f7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b96fa:	48 83 c0 18          	add    rax,0x18
  5b96fe:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9701:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b9707:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  5b970e:	be 11 00 00 00       	mov    esi,0x11
  5b9713:	48 89 cf             	mov    rdi,rcx
  5b9716:	ff d0                	call   rax
  5b9718:	89 85 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],eax
  5b971e:	83 bd 74 ff ff ff 14 	cmp    DWORD PTR [rbp-0x8c],0x14
  5b9725:	75 2d                	jne    5b9754 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87e86>
  5b9727:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b972e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9731:	48 83 c0 10          	add    rax,0x10
  5b9735:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9738:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  5b973f:	be 12 00 00 00       	mov    esi,0x12
  5b9744:	48 89 d7             	mov    rdi,rdx
  5b9747:	ff d0                	call   rax
  5b9749:	85 c0                	test   eax,eax
  5b974b:	7e 07                	jle    5b9754 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87e86>
  5b974d:	b8 01 00 00 00       	mov    eax,0x1
  5b9752:	eb 05                	jmp    5b9759 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87e8b>
  5b9754:	b8 00 00 00 00       	mov    eax,0x0
  5b9759:	84 c0                	test   al,al
  5b975b:	74 27                	je     5b9784 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87eb6>
  5b975d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9764:	c7 80 98 13 00 00 64 	mov    DWORD PTR [rax+0x1398],0x64
  5b976b:	00 00 00 
  5b976e:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9775:	c7 80 9c 13 00 00 64 	mov    DWORD PTR [rax+0x139c],0x64
  5b977c:	00 00 00 
  5b977f:	e9 d4 00 00 00       	jmp    5b9858 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87f8a>
  5b9784:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b978b:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5b978e:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b9794:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b979b:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5b97a1:	b9 00 00 00 00       	mov    ecx,0x0
  5b97a6:	89 de                	mov    esi,ebx
  5b97a8:	48 89 c7             	mov    rdi,rax
  5b97ab:	e8 8c 10 0f 00       	call   6aa83c <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xa5a>
  5b97b0:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5b97b3:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b97ba:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5b97bd:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  5b97c3:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b97ca:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5b97d0:	b9 01 00 00 00       	mov    ecx,0x1
  5b97d5:	89 de                	mov    esi,ebx
  5b97d7:	48 89 c7             	mov    rdi,rax
  5b97da:	e8 5d 10 0f 00       	call   6aa83c <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xa5a>
  5b97df:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5b97e2:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  5b97e6:	7e 23                	jle    5b980b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87f3d>
  5b97e8:	f3 0f 2a 85 78 ff ff 	cvtsi2ss xmm0,DWORD PTR [rbp-0x88]
  5b97ef:	ff 
  5b97f0:	f3 0f 2a 4d cc       	cvtsi2ss xmm1,DWORD PTR [rbp-0x34]
  5b97f5:	f3 0f 5e c1          	divss  xmm0,xmm1
  5b97f9:	f3 0f 10 0d a7 a1 dd 	movss  xmm1,DWORD PTR [rip+0xdda1a7]        # 13939a8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x304a8>
  5b9800:	00 
  5b9801:	f3 0f 59 c1          	mulss  xmm0,xmm1
  5b9805:	f3 0f 2c c0          	cvttss2si eax,xmm0
  5b9809:	eb 05                	jmp    5b9810 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87f42>
  5b980b:	b8 00 00 00 00       	mov    eax,0x0
  5b9810:	48 8b 95 18 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe8]
  5b9817:	89 82 98 13 00 00    	mov    DWORD PTR [rdx+0x1398],eax
  5b981d:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  5b9821:	7e 23                	jle    5b9846 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87f78>
  5b9823:	f3 0f 2a 85 7c ff ff 	cvtsi2ss xmm0,DWORD PTR [rbp-0x84]
  5b982a:	ff 
  5b982b:	f3 0f 2a 4d d0       	cvtsi2ss xmm1,DWORD PTR [rbp-0x30]
  5b9830:	f3 0f 5e c1          	divss  xmm0,xmm1
  5b9834:	f3 0f 10 0d 6c a1 dd 	movss  xmm1,DWORD PTR [rip+0xdda16c]        # 13939a8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x304a8>
  5b983b:	00 
  5b983c:	f3 0f 59 c1          	mulss  xmm0,xmm1
  5b9840:	f3 0f 2c c0          	cvttss2si eax,xmm0
  5b9844:	eb 05                	jmp    5b984b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87f7d>
  5b9846:	b8 00 00 00 00       	mov    eax,0x0
  5b984b:	48 8b 95 18 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe8]
  5b9852:	89 82 9c 13 00 00    	mov    DWORD PTR [rdx+0x139c],eax
  5b9858:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b985f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9862:	48 83 c0 10          	add    rax,0x10
  5b9866:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9869:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  5b9870:	be 04 00 00 00       	mov    esi,0x4
  5b9875:	48 89 d7             	mov    rdi,rdx
  5b9878:	ff d0                	call   rax
  5b987a:	83 f8 0a             	cmp    eax,0xa
  5b987d:	0f 94 c0             	sete   al
  5b9880:	84 c0                	test   al,al
  5b9882:	74 2f                	je     5b98b3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x87fe5>
  5b9884:	8b 85 3c ff ff ff    	mov    eax,DWORD PTR [rbp-0xc4]
  5b988a:	0f b6 d0             	movzx  edx,al
  5b988d:	8b 85 38 ff ff ff    	mov    eax,DWORD PTR [rbp-0xc8]
  5b9893:	98                   	cwde
  5b9894:	48 8b 8d 18 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe8]
  5b989b:	48 8d 99 d8 14 00 00 	lea    rbx,[rcx+0x14d8]
  5b98a2:	89 d1                	mov    ecx,edx
  5b98a4:	89 c2                	mov    edx,eax
  5b98a6:	be 03 00 00 00       	mov    esi,0x3
  5b98ab:	48 89 df             	mov    rdi,rbx
  5b98ae:	e8 61 a3 0f 00       	call   6b3c14 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x9e32>
  5b98b3:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b98ba:	8b 80 98 13 00 00    	mov    eax,DWORD PTR [rax+0x1398]
  5b98c0:	85 c0                	test   eax,eax
  5b98c2:	7e 2b                	jle    5b98ef <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88021>
  5b98c4:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  5b98ca:	6b c0 64             	imul   eax,eax,0x64
  5b98cd:	48 8b 95 18 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe8]
  5b98d4:	8b 92 98 13 00 00    	mov    edx,DWORD PTR [rdx+0x1398]
  5b98da:	89 95 0c ff ff ff    	mov    DWORD PTR [rbp-0xf4],edx
  5b98e0:	89 c2                	mov    edx,eax
  5b98e2:	c1 fa 1f             	sar    edx,0x1f
  5b98e5:	f7 bd 0c ff ff ff    	idiv   DWORD PTR [rbp-0xf4]
  5b98eb:	89 c1                	mov    ecx,eax
  5b98ed:	eb 05                	jmp    5b98f4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88026>
  5b98ef:	b9 00 00 00 00       	mov    ecx,0x0
  5b98f4:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b98fb:	8b 80 9c 13 00 00    	mov    eax,DWORD PTR [rax+0x139c]
  5b9901:	85 c0                	test   eax,eax
  5b9903:	7e 29                	jle    5b992e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88060>
  5b9905:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  5b990b:	6b c0 64             	imul   eax,eax,0x64
  5b990e:	48 8b 95 18 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe8]
  5b9915:	8b 92 9c 13 00 00    	mov    edx,DWORD PTR [rdx+0x139c]
  5b991b:	89 95 0c ff ff ff    	mov    DWORD PTR [rbp-0xf4],edx
  5b9921:	89 c2                	mov    edx,eax
  5b9923:	c1 fa 1f             	sar    edx,0x1f
  5b9926:	f7 bd 0c ff ff ff    	idiv   DWORD PTR [rbp-0xf4]
  5b992c:	eb 05                	jmp    5b9933 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88065>
  5b992e:	b8 00 00 00 00       	mov    eax,0x0
  5b9933:	8d 14 01             	lea    edx,[rcx+rax*1]
  5b9936:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b993d:	89 90 ac 18 00 00    	mov    DWORD PTR [rax+0x18ac],edx
  5b9943:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b994a:	c7 80 b0 18 00 00 00 	mov    DWORD PTR [rax+0x18b0],0x0
  5b9951:	00 00 00 
  5b9954:	83 bd 74 ff ff ff 0d 	cmp    DWORD PTR [rbp-0x8c],0xd
  5b995b:	0f 84 ae 00 00 00    	je     5b9a0f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88141>
  5b9961:	83 bd 74 ff ff ff 11 	cmp    DWORD PTR [rbp-0x8c],0x11
  5b9968:	74 09                	je     5b9973 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x880a5>
  5b996a:	83 bd 74 ff ff ff 14 	cmp    DWORD PTR [rbp-0x8c],0x14
  5b9971:	75 4b                	jne    5b99be <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x880f0>
  5b9973:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b997a:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5b9981:	0f be d0             	movsx  edx,al
  5b9984:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b998b:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b9992:	98                   	cwde
  5b9993:	48 8b 8d 18 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe8]
  5b999a:	48 8d 99 d8 14 00 00 	lea    rbx,[rcx+0x14d8]
  5b99a1:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b99a7:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b99ad:	b9 00 00 00 00       	mov    ecx,0x0
  5b99b2:	89 c6                	mov    esi,eax
  5b99b4:	48 89 df             	mov    rdi,rbx
  5b99b7:	e8 62 a8 0f 00       	call   6b421e <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xa43c>
  5b99bc:	eb 51                	jmp    5b9a0f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88141>
  5b99be:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b99c5:	8b 88 ac 18 00 00    	mov    ecx,DWORD PTR [rax+0x18ac]
  5b99cb:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b99d2:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5b99d9:	0f be d0             	movsx  edx,al
  5b99dc:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b99e3:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b99ea:	98                   	cwde
  5b99eb:	48 8b 9d 18 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xe8]
  5b99f2:	48 81 c3 d8 14 00 00 	add    rbx,0x14d8
  5b99f9:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b99ff:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b9a05:	89 c6                	mov    esi,eax
  5b9a07:	48 89 df             	mov    rdi,rbx
  5b9a0a:	e8 0f a8 0f 00       	call   6b421e <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xa43c>
  5b9a0f:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9a16:	48 8d 95 30 ff ff ff 	lea    rdx,[rbp-0xd0]
  5b9a1d:	48 8d 8d 34 ff ff ff 	lea    rcx,[rbp-0xcc]
  5b9a24:	48 89 ce             	mov    rsi,rcx
  5b9a27:	48 89 c7             	mov    rdi,rax
  5b9a2a:	e8 5b 62 04 00       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  5b9a2f:	c7 85 2c ff ff ff 00 	mov    DWORD PTR [rbp-0xd4],0x0
  5b9a36:	00 00 00 
  5b9a39:	c7 85 28 ff ff ff 00 	mov    DWORD PTR [rbp-0xd8],0x0
  5b9a40:	00 00 00 
  5b9a43:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9a4a:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5b9a50:	83 f8 ff             	cmp    eax,0xffffffff
  5b9a53:	75 39                	jne    5b9a8e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x881c0>
  5b9a55:	48 83 bd 58 ff ff ff 	cmp    QWORD PTR [rbp-0xa8],0x0
  5b9a5c:	00 
  5b9a5d:	74 25                	je     5b9a84 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x881b6>
  5b9a5f:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b9a66:	48 8d 95 28 ff ff ff 	lea    rdx,[rbp-0xd8]
  5b9a6d:	48 8d 8d 2c ff ff ff 	lea    rcx,[rbp-0xd4]
  5b9a74:	48 89 ce             	mov    rsi,rcx
  5b9a77:	48 89 c7             	mov    rdi,rax
  5b9a7a:	e8 0b 62 04 00       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  5b9a7f:	e9 f2 00 00 00       	jmp    5b9b76 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x882a8>
  5b9a84:	b8 00 00 00 00       	mov    eax,0x0
  5b9a89:	e9 20 05 00 00       	jmp    5b9fae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x886e0>
  5b9a8e:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9a95:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5b9a9b:	83 f8 fe             	cmp    eax,0xfffffffe
  5b9a9e:	0f 85 ac 00 00 00    	jne    5b9b50 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88282>
  5b9aa4:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9aab:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5b9ab1:	89 c6                	mov    esi,eax
  5b9ab3:	48 8b 05 46 45 8d 01 	mov    rax,QWORD PTR [rip+0x18d4546]        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  5b9aba:	48 89 c7             	mov    rdi,rax
  5b9abd:	e8 e6 dd 01 00       	call   5d78a8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5fda>
  5b9ac2:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  5b9ac5:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  5b9acc:	00 
  5b9acd:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  5b9ad1:	7e 4b                	jle    5b9b1e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88250>
  5b9ad3:	48 8b 05 76 17 8d 01 	mov    rax,QWORD PTR [rip+0x18d1776]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  5b9ada:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  5b9add:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  5b9ae0:	7e 3c                	jle    5b9b1e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88250>
  5b9ae2:	48 8b 05 17 45 8d 01 	mov    rax,QWORD PTR [rip+0x18d4517]        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  5b9ae9:	48 89 c7             	mov    rdi,rax
  5b9aec:	e8 e1 dd 01 00       	call   5d78d2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6004>
  5b9af1:	48 89 c1             	mov    rcx,rax
  5b9af4:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5b9af7:	48 63 d0             	movsxd rdx,eax
  5b9afa:	48 89 d0             	mov    rax,rdx
  5b9afd:	48 c1 e0 03          	shl    rax,0x3
  5b9b01:	48 01 d0             	add    rax,rdx
  5b9b04:	48 c1 e0 05          	shl    rax,0x5
  5b9b08:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5b9b0c:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5b9b10:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  5b9b15:	74 07                	je     5b9b1e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88250>
  5b9b17:	b8 01 00 00 00       	mov    eax,0x1
  5b9b1c:	eb 05                	jmp    5b9b23 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88255>
  5b9b1e:	b8 00 00 00 00       	mov    eax,0x0
  5b9b23:	84 c0                	test   al,al
  5b9b25:	74 1f                	je     5b9b46 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88278>
  5b9b27:	48 8d 95 28 ff ff ff 	lea    rdx,[rbp-0xd8]
  5b9b2e:	48 8d 8d 2c ff ff ff 	lea    rcx,[rbp-0xd4]
  5b9b35:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b9b39:	48 89 ce             	mov    rsi,rcx
  5b9b3c:	48 89 c7             	mov    rdi,rax
  5b9b3f:	e8 70 df 01 00       	call   5d7ab4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa61e6>
  5b9b44:	eb 30                	jmp    5b9b76 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x882a8>
  5b9b46:	b8 00 00 00 00       	mov    eax,0x0
  5b9b4b:	e9 5e 04 00 00       	jmp    5b9fae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x886e0>
  5b9b50:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9b57:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5b9b5d:	89 85 2c ff ff ff    	mov    DWORD PTR [rbp-0xd4],eax
  5b9b63:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9b6a:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5b9b70:	89 85 28 ff ff ff    	mov    DWORD PTR [rbp-0xd8],eax
  5b9b76:	8b 95 34 ff ff ff    	mov    edx,DWORD PTR [rbp-0xcc]
  5b9b7c:	8b 85 2c ff ff ff    	mov    eax,DWORD PTR [rbp-0xd4]
  5b9b82:	39 c2                	cmp    edx,eax
  5b9b84:	75 10                	jne    5b9b96 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x882c8>
  5b9b86:	8b 95 30 ff ff ff    	mov    edx,DWORD PTR [rbp-0xd0]
  5b9b8c:	8b 85 28 ff ff ff    	mov    eax,DWORD PTR [rbp-0xd8]
  5b9b92:	39 c2                	cmp    edx,eax
  5b9b94:	74 4a                	je     5b9be0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88312>
  5b9b96:	8b 8d 28 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xd8]
  5b9b9c:	8b 95 2c ff ff ff    	mov    edx,DWORD PTR [rbp-0xd4]
  5b9ba2:	8b 9d 30 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xd0]
  5b9ba8:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  5b9bae:	89 de                	mov    esi,ebx
  5b9bb0:	89 c7                	mov    edi,eax
  5b9bb2:	e8 ca d1 f5 ff       	call   516d81 <_ZN15KPlayerEventManD1Ev@@Base+0x6d2b>
  5b9bb7:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5b9bba:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5b9bbd:	be 40 00 00 00       	mov    esi,0x40
  5b9bc2:	89 c7                	mov    edi,eax
  5b9bc4:	e8 12 d3 f5 ff       	call   516edb <_ZN15KPlayerEventManD1Ev@@Base+0x6e85>
  5b9bc9:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5b9bcc:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9bd3:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5b9bd6:	89 d6                	mov    esi,edx
  5b9bd8:	48 89 c7             	mov    rdi,rax
  5b9bdb:	e8 ce 69 04 00       	call   6005ae <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x101a>
  5b9be0:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9be7:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5b9bee:	66 85 c0             	test   ax,ax
  5b9bf1:	0f 84 0e 01 00 00    	je     5b9d05 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88437>
  5b9bf7:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9bfe:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5b9c05:	98                   	cwde
  5b9c06:	48 8b 95 18 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe8]
  5b9c0d:	48 8d 9a d8 14 00 00 	lea    rbx,[rdx+0x14d8]
  5b9c14:	b9 00 00 00 00       	mov    ecx,0x0
  5b9c19:	ba 00 00 00 00       	mov    edx,0x0
  5b9c1e:	89 c6                	mov    esi,eax
  5b9c20:	48 89 df             	mov    rdi,rbx
  5b9c23:	e8 48 a2 0f 00       	call   6b3e70 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xa08e>
  5b9c28:	48 83 bd 68 ff ff ff 	cmp    QWORD PTR [rbp-0x98],0x0
  5b9c2f:	00 
  5b9c30:	75 11                	jne    5b9c43 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88375>
  5b9c32:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9c39:	48 89 c7             	mov    rdi,rax
  5b9c3c:	e8 bb 4a 01 00       	call   5ce6fc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9ce2e>
  5b9c41:	eb 07                	jmp    5b9c4a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8837c>
  5b9c43:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b9c4a:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5b9c4e:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5b9c53:	0f 84 ac 00 00 00    	je     5b9d05 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88437>
  5b9c59:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9c60:	0f b6 80 96 13 00 00 	movzx  eax,BYTE PTR [rax+0x1396]
  5b9c67:	0f b6 d0             	movzx  edx,al
  5b9c6a:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9c71:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5b9c78:	0f bf d8             	movsx  ebx,ax
  5b9c7b:	48 8b b5 58 ff ff ff 	mov    rsi,QWORD PTR [rbp-0xa8]
  5b9c82:	48 8b 8d 18 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe8]
  5b9c89:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5b9c8d:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5b9c94:	ff 
  5b9c95:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5b9c9c:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b9ca2:	49 89 f0             	mov    r8,rsi
  5b9ca5:	89 de                	mov    esi,ebx
  5b9ca7:	48 89 c7             	mov    rdi,rax
  5b9caa:	e8 03 67 f2 ff       	call   4e03b2 <_ZN12KNpcTemplateD1Ev@@Base+0x7c08>
  5b9caf:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9cb6:	0f b6 80 96 13 00 00 	movzx  eax,BYTE PTR [rax+0x1396]
  5b9cbd:	0f b6 d0             	movzx  edx,al
  5b9cc0:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9cc7:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5b9cce:	0f bf d8             	movsx  ebx,ax
  5b9cd1:	48 8b b5 58 ff ff ff 	mov    rsi,QWORD PTR [rbp-0xa8]
  5b9cd8:	48 8b 8d 18 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe8]
  5b9cdf:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5b9ce3:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5b9cea:	ff 
  5b9ceb:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5b9cf2:	41 b9 0b 00 00 00    	mov    r9d,0xb
  5b9cf8:	49 89 f0             	mov    r8,rsi
  5b9cfb:	89 de                	mov    esi,ebx
  5b9cfd:	48 89 c7             	mov    rdi,rax
  5b9d00:	e8 ad 66 f2 ff       	call   4e03b2 <_ZN12KNpcTemplateD1Ev@@Base+0x7c08>
  5b9d05:	48 83 bd 68 ff ff ff 	cmp    QWORD PTR [rbp-0x98],0x0
  5b9d0c:	00 
  5b9d0d:	75 11                	jne    5b9d20 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88452>
  5b9d0f:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9d16:	48 89 c7             	mov    rdi,rax
  5b9d19:	e8 de 49 01 00       	call   5ce6fc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9ce2e>
  5b9d1e:	eb 07                	jmp    5b9d27 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88459>
  5b9d20:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b9d27:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  5b9d2b:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  5b9d30:	0f 84 ac 00 00 00    	je     5b9de2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88514>
  5b9d36:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9d3d:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5b9d44:	0f be d0             	movsx  edx,al
  5b9d47:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9d4e:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b9d55:	0f bf d8             	movsx  ebx,ax
  5b9d58:	48 8b b5 58 ff ff ff 	mov    rsi,QWORD PTR [rbp-0xa8]
  5b9d5f:	48 8b 8d 18 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe8]
  5b9d66:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b9d6a:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5b9d71:	ff 
  5b9d72:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5b9d79:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b9d7f:	49 89 f0             	mov    r8,rsi
  5b9d82:	89 de                	mov    esi,ebx
  5b9d84:	48 89 c7             	mov    rdi,rax
  5b9d87:	e8 26 66 f2 ff       	call   4e03b2 <_ZN12KNpcTemplateD1Ev@@Base+0x7c08>
  5b9d8c:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9d93:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5b9d9a:	0f be d0             	movsx  edx,al
  5b9d9d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9da4:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b9dab:	0f bf d8             	movsx  ebx,ax
  5b9dae:	48 8b b5 58 ff ff ff 	mov    rsi,QWORD PTR [rbp-0xa8]
  5b9db5:	48 8b 8d 18 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe8]
  5b9dbc:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b9dc0:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5b9dc7:	ff 
  5b9dc8:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5b9dcf:	41 b9 0b 00 00 00    	mov    r9d,0xb
  5b9dd5:	49 89 f0             	mov    r8,rsi
  5b9dd8:	89 de                	mov    esi,ebx
  5b9dda:	48 89 c7             	mov    rdi,rax
  5b9ddd:	e8 d0 65 f2 ff       	call   4e03b2 <_ZN12KNpcTemplateD1Ev@@Base+0x7c08>
  5b9de2:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b9de9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9dec:	48 83 c0 10          	add    rax,0x10
  5b9df0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b9df3:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  5b9dfa:	be 06 00 00 00       	mov    esi,0x6
  5b9dff:	48 89 d7             	mov    rdi,rdx
  5b9e02:	ff d0                	call   rax
  5b9e04:	89 45 8c             	mov    DWORD PTR [rbp-0x74],eax
  5b9e07:	83 7d 8c 03          	cmp    DWORD PTR [rbp-0x74],0x3
  5b9e0b:	0f 84 98 00 00 00    	je     5b9ea9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x885db>
  5b9e11:	83 7d 8c 07          	cmp    DWORD PTR [rbp-0x74],0x7
  5b9e15:	0f 84 8e 00 00 00    	je     5b9ea9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x885db>
  5b9e1b:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9e22:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9e28:	be 08 01 00 00       	mov    esi,0x108
  5b9e2d:	48 89 c7             	mov    rdi,rax
  5b9e30:	e8 05 aa f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b9e35:	85 c0                	test   eax,eax
  5b9e37:	0f 9f c0             	setg   al
  5b9e3a:	84 c0                	test   al,al
  5b9e3c:	74 26                	je     5b9e64 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88596>
  5b9e3e:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9e45:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9e4b:	b9 01 00 00 00       	mov    ecx,0x1
  5b9e50:	ba ff ff ff ff       	mov    edx,0xffffffff
  5b9e55:	be 08 01 00 00       	mov    esi,0x108
  5b9e5a:	48 89 c7             	mov    rdi,rax
  5b9e5d:	e8 7e 0d 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b9e62:	eb 61                	jmp    5b9ec5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x885f7>
  5b9e64:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9e6b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9e71:	be 07 01 00 00       	mov    esi,0x107
  5b9e76:	48 89 c7             	mov    rdi,rax
  5b9e79:	e8 bc a9 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b9e7e:	89 c7                	mov    edi,eax
  5b9e80:	e8 7b ab f1 ff       	call   4d4a00 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15986>
  5b9e85:	85 c0                	test   eax,eax
  5b9e87:	0f 94 c0             	sete   al
  5b9e8a:	84 c0                	test   al,al
  5b9e8c:	74 36                	je     5b9ec4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x885f6>
  5b9e8e:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9e95:	ba 00 00 00 00       	mov    edx,0x0
  5b9e9a:	be 00 00 00 00       	mov    esi,0x0
  5b9e9f:	48 89 c7             	mov    rdi,rax
  5b9ea2:	e8 25 90 00 00       	call   5c2ecc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x915fe>
  5b9ea7:	eb 1c                	jmp    5b9ec5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x885f7>
  5b9ea9:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9eb0:	ba 00 00 00 00       	mov    edx,0x0
  5b9eb5:	be 00 00 00 00       	mov    esi,0x0
  5b9eba:	48 89 c7             	mov    rdi,rax
  5b9ebd:	e8 0a 90 00 00       	call   5c2ecc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x915fe>
  5b9ec2:	eb 01                	jmp    5b9ec5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x885f7>
  5b9ec4:	90                   	nop
  5b9ec5:	48 83 bd 68 ff ff ff 	cmp    QWORD PTR [rbp-0x98],0x0
  5b9ecc:	00 
  5b9ecd:	74 44                	je     5b9f13 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88645>
  5b9ecf:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9ed6:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9edc:	be c5 00 00 00       	mov    esi,0xc5
  5b9ee1:	48 89 c7             	mov    rdi,rax
  5b9ee4:	e8 51 a9 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b9ee9:	89 c7                	mov    edi,eax
  5b9eeb:	e8 10 ab f1 ff       	call   4d4a00 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15986>
  5b9ef0:	85 c0                	test   eax,eax
  5b9ef2:	0f 94 c0             	sete   al
  5b9ef5:	84 c0                	test   al,al
  5b9ef7:	74 1a                	je     5b9f13 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88645>
  5b9ef9:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b9f00:	48 05 a8 03 00 00    	add    rax,0x3a8
  5b9f06:	be 00 00 00 00       	mov    esi,0x0
  5b9f0b:	48 89 c7             	mov    rdi,rax
  5b9f0e:	e8 53 e7 1a 00       	call   768666 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x38a92>
  5b9f13:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9f1a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b9f20:	be 00 02 00 00       	mov    esi,0x200
  5b9f25:	48 89 c7             	mov    rdi,rax
  5b9f28:	e8 a7 5b 05 00       	call   60fad4 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x10540>
  5b9f2d:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9f34:	ba 01 00 00 00       	mov    edx,0x1
  5b9f39:	be 00 04 00 00       	mov    esi,0x400
  5b9f3e:	48 89 c7             	mov    rdi,rax
  5b9f41:	e8 52 f4 fe ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  5b9f46:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9f4d:	be 07 00 00 00       	mov    esi,0x7
  5b9f52:	48 89 c7             	mov    rdi,rax
  5b9f55:	e8 6c 0f ff ff       	call   5aaec6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795f8>
  5b9f5a:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9f61:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5b9f68:	0f be c8             	movsx  ecx,al
  5b9f6b:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9f72:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b9f79:	0f bf d0             	movsx  edx,ax
  5b9f7c:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5b9f83:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b9f89:	f3 0f 10 05 13 9a dd 	movss  xmm0,DWORD PTR [rip+0xdd9a13]        # 13939a4 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x304a4>
  5b9f90:	00 
  5b9f91:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5b9f97:	48 89 c6             	mov    rsi,rax
  5b9f9a:	48 8b 05 7f 39 8d 01 	mov    rax,QWORD PTR [rip+0x18d397f]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5b9fa1:	48 89 c7             	mov    rdi,rax
  5b9fa4:	e8 a1 72 10 00       	call   6c124a <_ZN13KSkillManagerD1Ev@@Base+0x2f4e>
  5b9fa9:	b8 01 00 00 00       	mov    eax,0x1
  5b9fae:	48 81 c4 08 01 00 00 	add    rsp,0x108
  5b9fb5:	5b                   	pop    rbx
  5b9fb6:	c9                   	leave
  5b9fb7:	c3                   	ret

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000e0b4d0 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x218da>:
  e0b4d0:	55                   	push   rbp
  e0b4d1:	48 89 e5             	mov    rbp,rsp
  e0b4d4:	53                   	push   rbx
  e0b4d5:	48 83 ec 78          	sub    rsp,0x78
  e0b4d9:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  e0b4dd:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  e0b4e1:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  e0b4e5:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  e0b4ec:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  e0b4f1:	0f 84 26 02 00 00    	je     e0b71d <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x21b27>
  e0b4f7:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  e0b4fc:	0f 84 1b 02 00 00    	je     e0b71d <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x21b27>
  e0b502:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b506:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  e0b50a:	48 8d 4d d4          	lea    rcx,[rbp-0x2c]
  e0b50e:	48 89 ce             	mov    rsi,rcx
  e0b511:	48 89 c7             	mov    rdi,rax
  e0b514:	e8 71 47 7f ff       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  e0b519:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e0b51d:	48 8d 55 d8          	lea    rdx,[rbp-0x28]
  e0b521:	48 8d 4d dc          	lea    rcx,[rbp-0x24]
  e0b525:	48 89 ce             	mov    rsi,rcx
  e0b528:	48 89 c7             	mov    rdi,rax
  e0b52b:	e8 5a 47 7f ff       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  e0b530:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  e0b533:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  e0b536:	29 c2                	sub    edx,eax
  e0b538:	89 d0                	mov    eax,edx
  e0b53a:	c1 f8 1f             	sar    eax,0x1f
  e0b53d:	31 c2                	xor    edx,eax
  e0b53f:	89 55 e8             	mov    DWORD PTR [rbp-0x18],edx
  e0b542:	29 45 e8             	sub    DWORD PTR [rbp-0x18],eax
  e0b545:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  e0b548:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  e0b54b:	29 c2                	sub    edx,eax
  e0b54d:	89 d0                	mov    eax,edx
  e0b54f:	c1 f8 1f             	sar    eax,0x1f
  e0b552:	31 c2                	xor    edx,eax
  e0b554:	89 55 ec             	mov    DWORD PTR [rbp-0x14],edx
  e0b557:	29 45 ec             	sub    DWORD PTR [rbp-0x14],eax
  e0b55a:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b55e:	be 00 40 00 00       	mov    esi,0x4000
  e0b563:	48 89 c7             	mov    rdi,rax
  e0b566:	e8 77 93 6c ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  e0b56b:	85 c0                	test   eax,eax
  e0b56d:	75 7c                	jne    e0b5eb <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x219f5>
  e0b56f:	48 8b 05 52 2f 08 01 	mov    rax,QWORD PTR [rip+0x1082f52]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e0b576:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e0b579:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b57d:	8b 80 60 0f 00 00    	mov    eax,DWORD PTR [rax+0xf60]
  e0b583:	89 d1                	mov    ecx,edx
  e0b585:	29 c1                	sub    ecx,eax
  e0b587:	48 8b 05 3a 2f 08 01 	mov    rax,QWORD PTR [rip+0x1082f3a]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e0b58e:	8b 90 90 6f 12 00    	mov    edx,DWORD PTR [rax+0x126f90]
  e0b594:	89 d0                	mov    eax,edx
  e0b596:	c1 e0 03             	shl    eax,0x3
  e0b599:	01 d0                	add    eax,edx
  e0b59b:	01 c0                	add    eax,eax
  e0b59d:	39 c1                	cmp    ecx,eax
  e0b59f:	7e 4a                	jle    e0b5eb <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x219f5>
  e0b5a1:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b5a5:	8b 90 68 0f 00 00    	mov    edx,DWORD PTR [rax+0xf68]
  e0b5ab:	48 8b 05 16 2f 08 01 	mov    rax,QWORD PTR [rip+0x1082f16]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e0b5b2:	8b 80 98 6f 12 00    	mov    eax,DWORD PTR [rax+0x126f98]
  e0b5b8:	39 c2                	cmp    edx,eax
  e0b5ba:	7c 2f                	jl     e0b5eb <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x219f5>
  e0b5bc:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0b5c0:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  e0b5c4:	48 83 f8 41          	cmp    rax,0x41
  e0b5c8:	75 1a                	jne    e0b5e4 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x219ee>
  e0b5ca:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0b5ce:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  e0b5d2:	48 85 c0             	test   rax,rax
  e0b5d5:	74 14                	je     e0b5eb <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x219f5>
  e0b5d7:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0b5db:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  e0b5df:	48 85 c0             	test   rax,rax
  e0b5e2:	74 07                	je     e0b5eb <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x219f5>
  e0b5e4:	b8 01 00 00 00       	mov    eax,0x1
  e0b5e9:	eb 05                	jmp    e0b5f0 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x219fa>
  e0b5eb:	b8 00 00 00 00       	mov    eax,0x0
  e0b5f0:	84 c0                	test   al,al
  e0b5f2:	74 61                	je     e0b655 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x21a5f>
  e0b5f4:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b5f8:	c7 80 68 0f 00 00 00 	mov    DWORD PTR [rax+0xf68],0x0
  e0b5ff:	00 00 00 
  e0b602:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b606:	c7 80 60 0f 00 00 00 	mov    DWORD PTR [rax+0xf60],0x0
  e0b60d:	00 00 00 
  e0b610:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b614:	c7 80 20 0f 00 00 00 	mov    DWORD PTR [rax+0xf20],0x0
  e0b61b:	00 00 00 
  e0b61e:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b622:	48 05 f8 0e 00 00    	add    rax,0xef8
  e0b628:	be 09 00 00 00       	mov    esi,0x9
  e0b62d:	48 89 c7             	mov    rdi,rax
  e0b630:	e8 13 fc 77 ff       	call   58b248 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5997a>
  e0b635:	48 8b 05 8c 2e 08 01 	mov    rax,QWORD PTR [rip+0x1082e8c]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e0b63c:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e0b63f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b643:	89 90 64 0f 00 00    	mov    DWORD PTR [rax+0xf64],edx
  e0b649:	c7 45 e0 01 00 00 00 	mov    DWORD PTR [rbp-0x20],0x1
  e0b650:	e9 c8 00 00 00       	jmp    e0b71d <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x21b27>
  e0b655:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b659:	48 89 c7             	mov    rdi,rax
  e0b65c:	e8 09 20 76 ff       	call   56d66a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x3bd9c>
  e0b661:	8d 0c 00             	lea    ecx,[rax+rax*1]
  e0b664:	ba 56 55 55 55       	mov    edx,0x55555556
  e0b669:	89 c8                	mov    eax,ecx
  e0b66b:	f7 ea                	imul   edx
  e0b66d:	89 c8                	mov    eax,ecx
  e0b66f:	c1 f8 1f             	sar    eax,0x1f
  e0b672:	89 d1                	mov    ecx,edx
  e0b674:	29 c1                	sub    ecx,eax
  e0b676:	89 c8                	mov    eax,ecx
  e0b678:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e0b67b:	83 7d e4 27          	cmp    DWORD PTR [rbp-0x1c],0x27
  e0b67f:	7f 07                	jg     e0b688 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x21a92>
  e0b681:	c7 45 e4 28 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x28
  e0b688:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e0b68b:	83 c0 10             	add    eax,0x10
  e0b68e:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  e0b691:	7c 0b                	jl     e0b69e <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x21aa8>
  e0b693:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e0b696:	83 c0 10             	add    eax,0x10
  e0b699:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  e0b69c:	7d 78                	jge    e0b716 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x21b20>
  e0b69e:	8b 75 d8             	mov    esi,DWORD PTR [rbp-0x28]
  e0b6a1:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  e0b6a4:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  e0b6a7:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e0b6aa:	48 8d 7d cc          	lea    rdi,[rbp-0x34]
  e0b6ae:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  e0b6b1:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  e0b6b5:	48 8d 5d c8          	lea    rbx,[rbp-0x38]
  e0b6b9:	48 89 1c 24          	mov    QWORD PTR [rsp],rbx
  e0b6bd:	49 89 f9             	mov    r9,rdi
  e0b6c0:	41 89 f0             	mov    r8d,esi
  e0b6c3:	89 c6                	mov    esi,eax
  e0b6c5:	48 8b 05 1c 13 08 01 	mov    rax,QWORD PTR [rip+0x108131c]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  e0b6cc:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  e0b6d3:	e8 d2 68 83 ff       	call   641faa <_ZN11KResListSvrD1Ev@@Base+0x17dfa>
  e0b6d8:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b6dc:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  e0b6df:	8b 4d c8             	mov    ecx,DWORD PTR [rbp-0x38]
  e0b6e2:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  e0b6e5:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b6e9:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0b6f0:	00 
  e0b6f1:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0b6f8:	00 
  e0b6f9:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0b700:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0b706:	41 89 d8             	mov    r8d,ebx
  e0b709:	be 02 00 00 00       	mov    esi,0x2
  e0b70e:	48 89 c7             	mov    rdi,rax
  e0b711:	e8 3c 13 7a ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e0b716:	c7 45 e0 01 00 00 00 	mov    DWORD PTR [rbp-0x20],0x1
  e0b71d:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  e0b720:	48 83 c4 78          	add    rsp,0x78
  e0b724:	5b                   	pop    rbx
  e0b725:	c9                   	leave
  e0b726:	c3                   	ret
  e0b727:	90                   	nop

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005b63e0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84b12>:
  5b63e0:	55                   	push   rbp
  5b63e1:	48 89 e5             	mov    rbp,rsp
  5b63e4:	53                   	push   rbx
  5b63e5:	48 81 ec 88 00 00 00 	sub    rsp,0x88
  5b63ec:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  5b63f0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b63f4:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5b63fa:	83 f8 12             	cmp    eax,0x12
  5b63fd:	74 2d                	je     5b642c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84b5e>
  5b63ff:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6403:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5b6409:	83 f8 18             	cmp    eax,0x18
  5b640c:	74 1e                	je     5b642c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84b5e>
  5b640e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6412:	48 05 4c 14 00 00    	add    rax,0x144c
  5b6418:	48 89 c7             	mov    rdi,rax
  5b641b:	e8 ba 0a 02 00       	call   5d6eda <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa560c>
  5b6420:	83 f8 01             	cmp    eax,0x1
  5b6423:	7e 07                	jle    5b642c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84b5e>
  5b6425:	b8 01 00 00 00       	mov    eax,0x1
  5b642a:	eb 05                	jmp    5b6431 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84b63>
  5b642c:	b8 00 00 00 00       	mov    eax,0x0
  5b6431:	84 c0                	test   al,al
  5b6433:	74 0a                	je     5b643f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84b71>
  5b6435:	b8 00 00 00 00       	mov    eax,0x0
  5b643a:	e9 97 05 00 00       	jmp    5b69d6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85108>
  5b643f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6443:	be 1b 00 00 00       	mov    esi,0x1b
  5b6448:	48 89 c7             	mov    rdi,rax
  5b644b:	e8 b6 e4 f1 ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  5b6450:	85 c0                	test   eax,eax
  5b6452:	74 1c                	je     5b6470 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84ba2>
  5b6454:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6458:	be 01 00 00 00       	mov    esi,0x1
  5b645d:	48 89 c7             	mov    rdi,rax
  5b6460:	e8 9f 8e 01 00       	call   5cf304 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9da36>
  5b6465:	85 c0                	test   eax,eax
  5b6467:	75 07                	jne    5b6470 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84ba2>
  5b6469:	b8 01 00 00 00       	mov    eax,0x1
  5b646e:	eb 05                	jmp    5b6475 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84ba7>
  5b6470:	b8 00 00 00 00       	mov    eax,0x0
  5b6475:	84 c0                	test   al,al
  5b6477:	74 0a                	je     5b6483 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84bb5>
  5b6479:	b8 00 00 00 00       	mov    eax,0x0
  5b647e:	e9 53 05 00 00       	jmp    5b69d6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85108>
  5b6483:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6487:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5b648d:	83 f8 07             	cmp    eax,0x7
  5b6490:	0f 85 44 01 00 00    	jne    5b65da <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84d0c>
  5b6496:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b649a:	48 89 c7             	mov    rdi,rax
  5b649d:	e8 56 10 02 00       	call   5d74f8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5c2a>
  5b64a2:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5b64a6:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5b64ab:	75 0a                	jne    5b64b7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84be9>
  5b64ad:	b8 00 00 00 00       	mov    eax,0x0
  5b64b2:	e9 1f 05 00 00       	jmp    5b69d6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85108>
  5b64b7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5b64bb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b64be:	48 83 c0 10          	add    rax,0x10
  5b64c2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b64c5:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5b64c9:	be 09 00 00 00       	mov    esi,0x9
  5b64ce:	48 89 d7             	mov    rdi,rdx
  5b64d1:	ff d0                	call   rax
  5b64d3:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  5b64d6:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5b64da:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b64dd:	48 83 c0 10          	add    rax,0x10
  5b64e1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b64e4:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5b64e8:	be 04 00 00 00       	mov    esi,0x4
  5b64ed:	48 89 d7             	mov    rdi,rdx
  5b64f0:	ff d0                	call   rax
  5b64f2:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5b64f5:	83 7d cc 14          	cmp    DWORD PTR [rbp-0x34],0x14
  5b64f9:	75 2e                	jne    5b6529 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84c5b>
  5b64fb:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5b64ff:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b6502:	48 83 c0 18          	add    rax,0x18
  5b6506:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b6509:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5b650d:	0f b6 92 8a 13 00 00 	movzx  edx,BYTE PTR [rdx+0x138a]
  5b6514:	0f be d2             	movsx  edx,dl
  5b6517:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  5b651b:	be 42 00 00 00       	mov    esi,0x42
  5b6520:	48 89 cf             	mov    rdi,rcx
  5b6523:	ff d0                	call   rax
  5b6525:	85 c0                	test   eax,eax
  5b6527:	78 10                	js     5b6539 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84c6b>
  5b6529:	83 7d cc 17          	cmp    DWORD PTR [rbp-0x34],0x17
  5b652d:	74 0a                	je     5b6539 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84c6b>
  5b652f:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  5b6532:	83 e0 04             	and    eax,0x4
  5b6535:	85 c0                	test   eax,eax
  5b6537:	74 07                	je     5b6540 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84c72>
  5b6539:	b8 01 00 00 00       	mov    eax,0x1
  5b653e:	eb 05                	jmp    5b6545 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84c77>
  5b6540:	b8 00 00 00 00       	mov    eax,0x0
  5b6545:	84 c0                	test   al,al
  5b6547:	0f 84 83 00 00 00    	je     5b65d0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84d02>
  5b654d:	c7 45 b0 00 00 00 00 	mov    DWORD PTR [rbp-0x50],0x0
  5b6554:	c7 45 ac 00 00 00 00 	mov    DWORD PTR [rbp-0x54],0x0
  5b655b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b655f:	48 8d 55 ac          	lea    rdx,[rbp-0x54]
  5b6563:	48 8d 4d b0          	lea    rcx,[rbp-0x50]
  5b6567:	48 89 ce             	mov    rsi,rcx
  5b656a:	48 89 c7             	mov    rdi,rax
  5b656d:	e8 18 97 04 00       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  5b6572:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6576:	8b 88 f8 12 00 00    	mov    ecx,DWORD PTR [rax+0x12f8]
  5b657c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6580:	8b 90 f4 12 00 00    	mov    edx,DWORD PTR [rax+0x12f4]
  5b6586:	8b 5d ac             	mov    ebx,DWORD PTR [rbp-0x54]
  5b6589:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  5b658c:	89 de                	mov    esi,ebx
  5b658e:	89 c7                	mov    edi,eax
  5b6590:	e8 ec 07 f6 ff       	call   516d81 <_ZN15KPlayerEventManD1Ev@@Base+0x6d2b>
  5b6595:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5b6598:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  5b659b:	be 40 00 00 00       	mov    esi,0x40
  5b65a0:	89 c7                	mov    edi,eax
  5b65a2:	e8 34 09 f6 ff       	call   516edb <_ZN15KPlayerEventManD1Ev@@Base+0x6e85>
  5b65a7:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  5b65aa:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b65ae:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5b65b1:	89 d6                	mov    esi,edx
  5b65b3:	48 89 c7             	mov    rdi,rax
  5b65b6:	e8 f3 9f 04 00       	call   6005ae <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x101a>
  5b65bb:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b65bf:	c6 80 58 01 00 00 01 	mov    BYTE PTR [rax+0x158],0x1
  5b65c6:	b8 01 00 00 00       	mov    eax,0x1
  5b65cb:	e9 06 04 00 00       	jmp    5b69d6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85108>
  5b65d0:	b8 00 00 00 00       	mov    eax,0x0
  5b65d5:	e9 fc 03 00 00       	jmp    5b69d6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85108>
  5b65da:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b65de:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b65e4:	be 77 01 00 00       	mov    esi,0x177
  5b65e9:	48 89 c7             	mov    rdi,rax
  5b65ec:	e8 49 e2 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b65f1:	85 c0                	test   eax,eax
  5b65f3:	7e 4f                	jle    5b6644 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84d76>
  5b65f5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b65f9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b65ff:	be 7a 01 00 00       	mov    esi,0x17a
  5b6604:	48 89 c7             	mov    rdi,rax
  5b6607:	e8 2e e2 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b660c:	85 c0                	test   eax,eax
  5b660e:	7e 34                	jle    5b6644 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84d76>
  5b6610:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6614:	8b 80 20 13 00 00    	mov    eax,DWORD PTR [rax+0x1320]
  5b661a:	83 f8 02             	cmp    eax,0x2
  5b661d:	75 25                	jne    5b6644 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84d76>
  5b661f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6623:	48 89 c7             	mov    rdi,rax
  5b6626:	e8 c3 38 f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b662b:	85 c0                	test   eax,eax
  5b662d:	74 1c                	je     5b664b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84d7d>
  5b662f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6633:	be 00 00 00 02       	mov    esi,0x2000000
  5b6638:	48 89 c7             	mov    rdi,rax
  5b663b:	e8 a2 e2 f1 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5b6640:	85 c0                	test   eax,eax
  5b6642:	75 07                	jne    5b664b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84d7d>
  5b6644:	b8 01 00 00 00       	mov    eax,0x1
  5b6649:	eb 05                	jmp    5b6650 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84d82>
  5b664b:	b8 00 00 00 00       	mov    eax,0x0
  5b6650:	84 c0                	test   al,al
  5b6652:	74 0e                	je     5b6662 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84d94>
  5b6654:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6658:	c7 80 cc 18 00 00 00 	mov    DWORD PTR [rax+0x18cc],0x0
  5b665f:	00 00 00 
  5b6662:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6666:	0f b7 80 cc 14 00 00 	movzx  eax,WORD PTR [rax+0x14cc]
  5b666d:	66 83 f8 64          	cmp    ax,0x64
  5b6671:	7e 18                	jle    5b668b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84dbd>
  5b6673:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6677:	ba 00 00 00 00       	mov    edx,0x0
  5b667c:	be 00 00 00 02       	mov    esi,0x2000000
  5b6681:	48 89 c7             	mov    rdi,rax
  5b6684:	e8 0f 2d ff ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  5b6689:	eb 24                	jmp    5b66af <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84de1>
  5b668b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b668f:	be 00 01 00 00       	mov    esi,0x100
  5b6694:	48 89 c7             	mov    rdi,rax
  5b6697:	e8 46 e2 f1 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5b669c:	89 c2                	mov    edx,eax
  5b669e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b66a2:	be 00 00 00 02       	mov    esi,0x2000000
  5b66a7:	48 89 c7             	mov    rdi,rax
  5b66aa:	e8 e9 2c ff ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  5b66af:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b66b3:	be 00 01 00 00       	mov    esi,0x100
  5b66b8:	48 89 c7             	mov    rdi,rax
  5b66bb:	e8 22 e2 f1 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5b66c0:	85 c0                	test   eax,eax
  5b66c2:	75 1b                	jne    5b66df <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84e11>
  5b66c4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b66c8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b66ce:	be 99 00 00 00       	mov    esi,0x99
  5b66d3:	48 89 c7             	mov    rdi,rax
  5b66d6:	e8 5f e1 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b66db:	85 c0                	test   eax,eax
  5b66dd:	7e 30                	jle    5b670f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84e41>
  5b66df:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b66e3:	be 00 01 00 00       	mov    esi,0x100
  5b66e8:	48 89 c7             	mov    rdi,rax
  5b66eb:	e8 f2 e1 f1 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5b66f0:	85 c0                	test   eax,eax
  5b66f2:	74 22                	je     5b6716 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84e48>
  5b66f4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b66f8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b66fe:	be 9a 00 00 00       	mov    esi,0x9a
  5b6703:	48 89 c7             	mov    rdi,rax
  5b6706:	e8 2f e1 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b670b:	85 c0                	test   eax,eax
  5b670d:	7f 07                	jg     5b6716 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84e48>
  5b670f:	b8 01 00 00 00       	mov    eax,0x1
  5b6714:	eb 05                	jmp    5b671b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84e4d>
  5b6716:	b8 00 00 00 00       	mov    eax,0x0
  5b671b:	84 c0                	test   al,al
  5b671d:	74 0a                	je     5b6729 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84e5b>
  5b671f:	b8 00 00 00 00       	mov    eax,0x0
  5b6724:	e9 ad 02 00 00       	jmp    5b69d6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85108>
  5b6729:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b672d:	48 89 c7             	mov    rdi,rax
  5b6730:	e8 b9 37 f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b6735:	85 c0                	test   eax,eax
  5b6737:	74 25                	je     5b675e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84e90>
  5b6739:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b673d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b6743:	be c1 00 00 00       	mov    esi,0xc1
  5b6748:	48 89 c7             	mov    rdi,rax
  5b674b:	e8 ea e0 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b6750:	83 e0 08             	and    eax,0x8
  5b6753:	85 c0                	test   eax,eax
  5b6755:	75 07                	jne    5b675e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84e90>
  5b6757:	b8 01 00 00 00       	mov    eax,0x1
  5b675c:	eb 05                	jmp    5b6763 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84e95>
  5b675e:	b8 00 00 00 00       	mov    eax,0x0
  5b6763:	84 c0                	test   al,al
  5b6765:	0f 84 72 01 00 00    	je     5b68dd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8500f>
  5b676b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b676f:	c7 80 fc 0e 00 00 00 	mov    DWORD PTR [rax+0xefc],0x0
  5b6776:	00 00 00 
  5b6779:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b677d:	48 89 c7             	mov    rdi,rax
  5b6780:	e8 0f 94 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5b6785:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5b6789:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b678d:	0f b6 80 2c 5b 00 00 	movzx  eax,BYTE PTR [rax+0x5b2c]
  5b6794:	3c ff                	cmp    al,0xff
  5b6796:	74 30                	je     5b67c8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84efa>
  5b6798:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b679c:	0f b6 80 2c 5b 00 00 	movzx  eax,BYTE PTR [rax+0x5b2c]
  5b67a3:	3c 03                	cmp    al,0x3
  5b67a5:	7f 21                	jg     5b67c8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84efa>
  5b67a7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b67ab:	8b 98 24 5b 00 00    	mov    ebx,DWORD PTR [rax+0x5b24]
  5b67b1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b67b5:	48 89 c7             	mov    rdi,rax
  5b67b8:	e8 0d 37 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b67bd:	39 c3                	cmp    ebx,eax
  5b67bf:	75 07                	jne    5b67c8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84efa>
  5b67c1:	b8 01 00 00 00       	mov    eax,0x1
  5b67c6:	eb 05                	jmp    5b67cd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84eff>
  5b67c8:	b8 00 00 00 00       	mov    eax,0x0
  5b67cd:	84 c0                	test   al,al
  5b67cf:	0f 84 08 01 00 00    	je     5b68dd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8500f>
  5b67d5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b67d9:	8b 88 20 5b 00 00    	mov    ecx,DWORD PTR [rax+0x5b20]
  5b67df:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b67e3:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5b67e6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b67ea:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5b67ed:	89 c6                	mov    esi,eax
  5b67ef:	48 8b 05 f2 61 8d 01 	mov    rax,QWORD PTR [rip+0x18d61f2]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b67f6:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5b67fd:	e8 08 ac 08 00       	call   64140a <_ZN11KResListSvrD1Ev@@Base+0x1725a>
  5b6802:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  5b6805:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  5b6809:	0f 8e ce 00 00 00    	jle    5b68dd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8500f>
  5b680f:	48 8b 05 b2 7c 8d 01 	mov    rax,QWORD PTR [rip+0x18d7cb2]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b6816:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b681d:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  5b6820:	89 d6                	mov    esi,edx
  5b6822:	48 89 c7             	mov    rdi,rax
  5b6825:	e8 04 4c f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b682a:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5b682e:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5b6833:	0f 84 92 00 00 00    	je     5b68cb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84ffd>
  5b6839:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b683d:	be 00 00 00 02       	mov    esi,0x2000000
  5b6842:	48 89 c7             	mov    rdi,rax
  5b6845:	e8 98 e0 f1 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5b684a:	85 c0                	test   eax,eax
  5b684c:	74 07                	je     5b6855 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84f87>
  5b684e:	b8 9a 00 00 00       	mov    eax,0x9a
  5b6853:	eb 05                	jmp    5b685a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84f8c>
  5b6855:	b8 99 00 00 00       	mov    eax,0x99
  5b685a:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5b685e:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5b6865:	89 c6                	mov    esi,eax
  5b6867:	48 89 d7             	mov    rdi,rdx
  5b686a:	e8 cb df f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b686f:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5b6872:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5b6875:	89 c2                	mov    edx,eax
  5b6877:	c1 e2 10             	shl    edx,0x10
  5b687a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b687e:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  5b6881:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  5b6884:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6888:	8b 88 f8 12 00 00    	mov    ecx,DWORD PTR [rax+0x12f8]
  5b688e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6892:	8b 90 f4 12 00 00    	mov    edx,DWORD PTR [rax+0x12f4]
  5b6898:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5b689c:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5b68a3:	00 
  5b68a4:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5b68ab:	00 
  5b68ac:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b68b3:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b68b9:	41 89 d8             	mov    r8d,ebx
  5b68bc:	be 02 00 00 00       	mov    esi,0x2
  5b68c1:	48 89 c7             	mov    rdi,rax
  5b68c4:	e8 89 61 ff ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5b68c9:	eb 12                	jmp    5b68dd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8500f>
  5b68cb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b68cf:	48 05 20 5b 00 00    	add    rax,0x5b20
  5b68d5:	48 89 c7             	mov    rdi,rax
  5b68d8:	e8 d7 a4 f5 ff       	call   510db4 <_ZN15KPlayerEventManD1Ev@@Base+0xd5e>
  5b68dd:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b68e1:	48 8d 4d b8          	lea    rcx,[rbp-0x48]
  5b68e5:	48 8d 55 bc          	lea    rdx,[rbp-0x44]
  5b68e9:	49 89 c8             	mov    r8,rcx
  5b68ec:	48 89 d1             	mov    rcx,rdx
  5b68ef:	ba 00 00 00 00       	mov    edx,0x0
  5b68f4:	be 00 00 00 00       	mov    esi,0x0
  5b68f9:	48 89 c7             	mov    rdi,rax
  5b68fc:	e8 11 94 04 00       	call   5ffd12 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x77e>
  5b6901:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  5b6904:	89 c2                	mov    edx,eax
  5b6906:	c1 e2 0a             	shl    edx,0xa
  5b6909:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b690d:	8b 80 8c 00 00 00    	mov    eax,DWORD PTR [rax+0x8c]
  5b6913:	8d 04 02             	lea    eax,[rdx+rax*1]
  5b6916:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  5b6919:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  5b691c:	89 c2                	mov    edx,eax
  5b691e:	c1 e2 0a             	shl    edx,0xa
  5b6921:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6925:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  5b692b:	8d 04 02             	lea    eax,[rdx+rax*1]
  5b692e:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  5b6931:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6935:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  5b693c:	0f be c0             	movsx  eax,al
  5b693f:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  5b6942:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6946:	44 8b 80 f8 12 00 00 	mov    r8d,DWORD PTR [rax+0x12f8]
  5b694d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6951:	8b b0 f4 12 00 00    	mov    esi,DWORD PTR [rax+0x12f4]
  5b6957:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b695b:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  5b6962:	0f be c8             	movsx  ecx,al
  5b6965:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  5b6968:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  5b696b:	48 8b 5d 98          	mov    rbx,QWORD PTR [rbp-0x68]
  5b696f:	48 8d bb 18 01 00 00 	lea    rdi,[rbx+0x118]
  5b6976:	48 8d 5d b4          	lea    rbx,[rbp-0x4c]
  5b697a:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  5b697f:	c7 04 24 0a 00 00 00 	mov    DWORD PTR [rsp],0xa
  5b6986:	45 89 c1             	mov    r9d,r8d
  5b6989:	41 89 f0             	mov    r8d,esi
  5b698c:	89 c6                	mov    esi,eax
  5b698e:	e8 11 35 03 00       	call   5e9ea4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb85d6>
  5b6993:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  5b6996:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b699a:	89 d6                	mov    esi,edx
  5b699c:	48 89 c7             	mov    rdi,rax
  5b699f:	e8 0a 9c 04 00       	call   6005ae <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x101a>
  5b69a4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b69a8:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5b69ae:	83 f8 01             	cmp    eax,0x1
  5b69b1:	75 0d                	jne    5b69c0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x850f2>
  5b69b3:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b69b7:	c6 80 58 01 00 00 01 	mov    BYTE PTR [rax+0x158],0x1
  5b69be:	eb 11                	jmp    5b69d1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x85103>
  5b69c0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b69c4:	be 01 00 00 00       	mov    esi,0x1
  5b69c9:	48 89 c7             	mov    rdi,rax
  5b69cc:	e8 f5 44 ff ff       	call   5aaec6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795f8>
  5b69d1:	b8 01 00 00 00       	mov    eax,0x1
  5b69d6:	48 81 c4 88 00 00 00 	add    rsp,0x88
  5b69dd:	5b                   	pop    rbx
  5b69de:	c9                   	leave
  5b69df:	c3                   	ret

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005e9ea4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb85d6>:
  5e9ea4:	55                   	push   rbp
  5e9ea5:	48 89 e5             	mov    rbp,rsp
  5e9ea8:	53                   	push   rbx
  5e9ea9:	48 83 ec 58          	sub    rsp,0x58
  5e9ead:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  5e9eb1:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  5e9eb4:	89 55 b0             	mov    DWORD PTR [rbp-0x50],edx
  5e9eb7:	89 4d ac             	mov    DWORD PTR [rbp-0x54],ecx
  5e9eba:	44 89 45 a8          	mov    DWORD PTR [rbp-0x58],r8d
  5e9ebe:	44 89 4d a4          	mov    DWORD PTR [rbp-0x5c],r9d
  5e9ec2:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  5e9ec5:	89 c6                	mov    esi,eax
  5e9ec7:	c1 fe 0a             	sar    esi,0xa
  5e9eca:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5e9ecd:	89 c3                	mov    ebx,eax
  5e9ecf:	c1 fb 0a             	sar    ebx,0xa
  5e9ed2:	8b 4d a4             	mov    ecx,DWORD PTR [rbp-0x5c]
  5e9ed5:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  5e9ed8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9edc:	41 b9 10 00 00 00    	mov    r9d,0x10
  5e9ee2:	41 89 c8             	mov    r8d,ecx
  5e9ee5:	89 d1                	mov    ecx,edx
  5e9ee7:	89 f2                	mov    edx,esi
  5e9ee9:	89 de                	mov    esi,ebx
  5e9eeb:	48 89 c7             	mov    rdi,rax
  5e9eee:	e8 fd 06 00 00       	call   5ea5f0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb8d22>
  5e9ef3:	85 c0                	test   eax,eax
  5e9ef5:	0f 94 c0             	sete   al
  5e9ef8:	84 c0                	test   al,al
  5e9efa:	74 2b                	je     5e9f27 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb8659>
  5e9efc:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9f00:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  5e9f07:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9f0b:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  5e9f12:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9f16:	c7 40 1c 00 00 00 00 	mov    DWORD PTR [rax+0x1c],0x0
  5e9f1d:	b8 00 00 00 00       	mov    eax,0x0
  5e9f22:	e9 94 06 00 00       	jmp    5ea5bb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb8ced>
  5e9f27:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  5e9f2a:	89 c6                	mov    esi,eax
  5e9f2c:	c1 fe 0a             	sar    esi,0xa
  5e9f2f:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5e9f32:	89 c3                	mov    ebx,eax
  5e9f34:	c1 fb 0a             	sar    ebx,0xa
  5e9f37:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  5e9f3a:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  5e9f3d:	89 d1                	mov    ecx,edx
  5e9f3f:	89 c2                	mov    edx,eax
  5e9f41:	89 df                	mov    edi,ebx
  5e9f43:	e8 39 ce f2 ff       	call   516d81 <_ZN15KPlayerEventManD1Ev@@Base+0x6d2b>
  5e9f48:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  5e9f4b:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5e9f4e:	be 40 00 00 00       	mov    esi,0x40
  5e9f53:	89 c7                	mov    edi,eax
  5e9f55:	e8 24 d9 fe ff       	call   5d787e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5fb0>
  5e9f5a:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5e9f5e:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5e9f61:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5e9f64:	be 40 00 00 00       	mov    esi,0x40
  5e9f69:	89 c7                	mov    edi,eax
  5e9f6b:	e8 e4 d8 fe ff       	call   5d7854 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5f86>
  5e9f70:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5e9f74:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5e9f77:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  5e9f7a:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  5e9f7d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9f81:	89 ce                	mov    esi,ecx
  5e9f83:	48 89 c7             	mov    rdi,rax
  5e9f86:	e8 c7 06 00 00       	call   5ea652 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb8d84>
  5e9f8b:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5e9f8e:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  5e9f92:	75 1e                	jne    5e9fb2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb86e4>
  5e9f94:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9f98:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  5e9f9f:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  5e9fa3:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5e9fa6:	89 10                	mov    DWORD PTR [rax],edx
  5e9fa8:	b8 01 00 00 00       	mov    eax,0x1
  5e9fad:	e9 09 06 00 00       	jmp    5ea5bb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb8ced>
  5e9fb2:	81 7d d8 ff 00 00 00 	cmp    DWORD PTR [rbp-0x28],0xff
  5e9fb9:	75 0a                	jne    5e9fc5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb86f7>
  5e9fbb:	b8 ff ff ff ff       	mov    eax,0xffffffff
  5e9fc0:	e9 f6 05 00 00       	jmp    5ea5bb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb8ced>

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005ea5f0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb8d22>:
  5ea5f0:	55                   	push   rbp
  5ea5f1:	48 89 e5             	mov    rbp,rsp
  5ea5f4:	53                   	push   rbx
  5ea5f5:	48 89 7d f0          	mov    QWORD PTR [rbp-0x10],rdi
  5ea5f9:	89 75 ec             	mov    DWORD PTR [rbp-0x14],esi
  5ea5fc:	89 55 e8             	mov    DWORD PTR [rbp-0x18],edx
  5ea5ff:	89 4d e4             	mov    DWORD PTR [rbp-0x1c],ecx
  5ea602:	44 89 45 e0          	mov    DWORD PTR [rbp-0x20],r8d
  5ea606:	44 89 4d dc          	mov    DWORD PTR [rbp-0x24],r9d
  5ea60a:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea60d:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5ea610:	89 d1                	mov    ecx,edx
  5ea612:	29 c1                	sub    ecx,eax
  5ea614:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea617:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5ea61a:	89 d3                	mov    ebx,edx
  5ea61c:	29 c3                	sub    ebx,eax
  5ea61e:	89 d8                	mov    eax,ebx
  5ea620:	89 ca                	mov    edx,ecx
  5ea622:	0f af d0             	imul   edx,eax
  5ea625:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5ea628:	8b 4d e8             	mov    ecx,DWORD PTR [rbp-0x18]
  5ea62b:	89 cb                	mov    ebx,ecx
  5ea62d:	29 c3                	sub    ebx,eax
  5ea62f:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5ea632:	8b 4d e8             	mov    ecx,DWORD PTR [rbp-0x18]
  5ea635:	89 ce                	mov    esi,ecx
  5ea637:	29 c6                	sub    esi,eax
  5ea639:	89 f0                	mov    eax,esi
  5ea63b:	0f af c3             	imul   eax,ebx
  5ea63e:	01 c2                	add    edx,eax
  5ea640:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5ea643:	0f af 45 dc          	imul   eax,DWORD PTR [rbp-0x24]
  5ea647:	39 c2                	cmp    edx,eax
  5ea649:	0f 9d c0             	setge  al
  5ea64c:	0f b6 c0             	movzx  eax,al
  5ea64f:	5b                   	pop    rbx
  5ea650:	c9                   	leave
  5ea651:	c3                   	ret

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005ae414 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cb46>:
  5ae414:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ae418:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  5ae41c:	48 81 c2 18 01 00 00 	add    rdx,0x118
  5ae423:	48 89 c6             	mov    rsi,rax
  5ae426:	48 89 d7             	mov    rdi,rdx
  5ae429:	e8 1a ba 03 00       	call   5e9e48 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb857a>

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005e9e48 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb857a>:
  5e9e48:	55                   	push   rbp
  5e9e49:	48 89 e5             	mov    rbp,rsp
  5e9e4c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5e9e50:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  5e9e54:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5e9e58:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  5e9e5c:	48 89 10             	mov    QWORD PTR [rax],rdx
  5e9e5f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5e9e63:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  5e9e6a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5e9e6e:	c7 40 0c 00 00 00 00 	mov    DWORD PTR [rax+0xc],0x0
  5e9e75:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5e9e79:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  5e9e80:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5e9e84:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  5e9e8b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5e9e8f:	c7 40 18 00 00 00 00 	mov    DWORD PTR [rax+0x18],0x0
  5e9e96:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5e9e9a:	c7 40 1c 00 00 00 00 	mov    DWORD PTR [rax+0x1c],0x0
  5e9ea1:	c9                   	leave
  5e9ea2:	c3                   	ret

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005ea652 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb8d84>:
  5ea652:	55                   	push   rbp
  5ea653:	48 89 e5             	mov    rbp,rsp
  5ea656:	53                   	push   rbx
  5ea657:	48 83 ec 38          	sub    rsp,0x38
  5ea65b:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5ea65f:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  5ea662:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  5ea665:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ea669:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ea66c:	48 83 c0 70          	add    rax,0x70
  5ea670:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5ea674:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ea678:	44 8b 40 20          	mov    r8d,DWORD PTR [rax+0x20]
  5ea67c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ea680:	8b 70 1c             	mov    esi,DWORD PTR [rax+0x1c]
  5ea683:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ea687:	8b 48 14             	mov    ecx,DWORD PTR [rax+0x14]
  5ea68a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ea68e:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
  5ea691:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ea695:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5ea698:	48 8b 1d c9 38 8a 01 	mov    rbx,QWORD PTR [rip+0x18a38c9]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5ea69f:	48 8b 3b             	mov    rdi,QWORD PTR [rbx]
  5ea6a2:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  5ea6a6:	8b 5b 04             	mov    ebx,DWORD PTR [rbx+0x4]
  5ea6a9:	48 63 db             	movsxd rbx,ebx
  5ea6ac:	48 69 db 70 0c 00 00 	imul   rbx,rbx,0xc70
  5ea6b3:	48 01 df             	add    rdi,rbx
  5ea6b6:	8b 5d d0             	mov    ebx,DWORD PTR [rbp-0x30]
  5ea6b9:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  5ea6bd:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  5ea6c0:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5ea6c3:	45 89 c1             	mov    r9d,r8d
  5ea6c6:	41 89 f0             	mov    r8d,esi
  5ea6c9:	89 c6                	mov    esi,eax
  5ea6cb:	e8 22 fb 0e 00       	call   6da1f2 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xfee8>
  5ea6d0:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5ea6d3:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea6d6:	48 83 c4 38          	add    rsp,0x38
  5ea6da:	5b                   	pop    rbx
  5ea6db:	c9                   	leave
  5ea6dc:	c3                   	ret
