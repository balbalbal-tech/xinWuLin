  4cab7a:	48 89 c7             	mov    rdi,rax
  4cab7d:	e8 a2 f7 ff ff       	call   4ca324 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb2aa>
  4cab82:	b8 00 00 00 00       	mov    eax,0x0
  4cab87:	e9 af 06 00 00       	jmp    4cb23b <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc1c1>
  4cab8c:	83 7d 20 10          	cmp    DWORD PTR [rbp+0x20],0x10
  4cab90:	74 0d                	je     4cab9f <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xbb25>
  4cab92:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cab96:	8b 55 20             	mov    edx,DWORD PTR [rbp+0x20]
  4cab99:	89 90 5c 01 00 00    	mov    DWORD PTR [rax+0x15c],edx
  4cab9f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4caba3:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4caba9:	83 f8 07             	cmp    eax,0x7
  4cabac:	74 36                	je     4cabe4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xbb6a>
  4cabae:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cabb2:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4cabb8:	83 f8 0d             	cmp    eax,0xd
  4cabbb:	74 27                	je     4cabe4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xbb6a>
  4cabbd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cabc1:	48 89 c7             	mov    rdi,rax
  4cabc4:	e8 05 9d 00 00       	call   4d48ce <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15854>
  4cb46c:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  4cb470:	48 89 90 80 01 00 00 	mov    QWORD PTR [rax+0x180],rdx
  4cb477:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4cb47b:	ba 01 00 00 00       	mov    edx,0x1
  4cb480:	be 00 02 00 00       	mov    esi,0x200
  4cb485:	48 89 c7             	mov    rdi,rax
  4cb488:	e8 b1 47 13 00       	call   5ffc3e <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6aa>
  4cb48d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4cb491:	c7 80 5c 01 00 00 05 	mov    DWORD PTR [rax+0x15c],0x5
  4cb498:	00 00 00 
  4cb49b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4cb49f:	66 c7 80 94 01 00 00 	mov    WORD PTR [rax+0x194],0x0
  4cb4a6:	00 00 
  4cb4a8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4cb4ac:	66 c7 80 96 01 00 00 	mov    WORD PTR [rax+0x196],0x0
  4cb4b3:	00 00 
  4cb4b5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4cb4b9:	66 c7 80 a0 01 00 00 	mov    WORD PTR [rax+0x1a0],0x0
  4cb4c0:	00 00 
  4cb4c2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51fed8:	89 50 70             	mov    DWORD PTR [rax+0x70],edx
  51fedb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  51fedf:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  51fee2:	89 50 74             	mov    DWORD PTR [rax+0x74],edx
  51fee5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  51fee9:	c7 80 88 00 00 00 00 	mov    DWORD PTR [rax+0x88],0x0
  51fef0:	00 00 00 
  51fef3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  51fef7:	c7 80 5c 01 00 00 05 	mov    DWORD PTR [rax+0x15c],0x5
  51fefe:	00 00 00 
  51ff01:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51ff05:	8b 80 ba 00 00 00    	mov    eax,DWORD PTR [rax+0xba]
  51ff0b:	0f b7 d0             	movzx  edx,ax
  51ff0e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  51ff12:	89 90 14 18 00 00    	mov    DWORD PTR [rax+0x1814],edx
  51ff18:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51ff1c:	8b 80 be 00 00 00    	mov    eax,DWORD PTR [rax+0xbe]
  51ff22:	89 c2                	mov    edx,eax
  51ff24:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  51ff28:	66 89 90 18 18 00 00 	mov    WORD PTR [rax+0x1818],dx
  52d359:	66 89 90 56 01 00 00 	mov    WORD PTR [rax+0x156],dx
  52d360:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  52d364:	0f b7 90 58 01 00 00 	movzx  edx,WORD PTR [rax+0x158]
  52d36b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  52d36f:	66 89 90 58 01 00 00 	mov    WORD PTR [rax+0x158],dx
  52d376:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  52d37a:	8b 90 5c 01 00 00    	mov    edx,DWORD PTR [rax+0x15c]
  52d380:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  52d384:	89 90 5c 01 00 00    	mov    DWORD PTR [rax+0x15c],edx
  52d38a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  52d38e:	8b 90 60 01 00 00    	mov    edx,DWORD PTR [rax+0x160]
  52d394:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  52d398:	89 90 60 01 00 00    	mov    DWORD PTR [rax+0x160],edx
  52d39e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  52d3a2:	0f b7 90 64 01 00 00 	movzx  edx,WORD PTR [rax+0x164]
  52d3a9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  52d3ad:	66 89 90 64 01 00 00 	mov    WORD PTR [rax+0x164],dx
  52d3b4:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  52d3b8:	0f b7 90 66 01 00 00 	movzx  edx,WORD PTR [rax+0x166]
  52d3bf:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a99d4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a99d8:	48 c7 80 50 01 00 00 	mov    QWORD PTR [rax+0x150],0x0
  5a99df:	00 00 00 00 
  5a99e3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a99e7:	48 05 4c 14 00 00    	add    rax,0x144c
  5a99ed:	48 89 c7             	mov    rdi,rax
  5a99f0:	e8 35 11 03 00       	call   5dab2a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa925c>
  5a99f5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a99f9:	c7 80 5c 01 00 00 00 	mov    DWORD PTR [rax+0x15c],0x0
  5a9a00:	00 00 00 
  5a9a03:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a9a07:	c7 80 60 01 00 00 00 	mov    DWORD PTR [rax+0x160],0x0
  5a9a0e:	00 00 00 
  5a9a11:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a9a15:	c7 80 48 14 00 00 00 	mov    DWORD PTR [rax+0x1448],0x0
  5a9a1c:	00 00 00 
  5a9a1f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a9a23:	c6 80 ac 00 00 00 00 	mov    BYTE PTR [rax+0xac],0x0
  5a9a2a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a9a2e:	c6 80 d0 00 00 00 00 	mov    BYTE PTR [rax+0xd0],0x0
  5ad56b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad56f:	8b 80 40 18 00 00    	mov    eax,DWORD PTR [rax+0x1840]
  5ad575:	85 c0                	test   eax,eax
  5ad577:	79 15                	jns    5ad58e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bcc0>
  5ad579:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad57d:	0f b6 40 44          	movzx  eax,BYTE PTR [rax+0x44]
  5ad581:	0f b6 d0             	movzx  edx,al
  5ad584:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad588:	89 90 5c 01 00 00    	mov    DWORD PTR [rax+0x15c],edx
  5ad58e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad592:	8b 90 f0 00 00 00    	mov    edx,DWORD PTR [rax+0xf0]
  5ad598:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad59c:	89 90 d0 14 00 00    	mov    DWORD PTR [rax+0x14d0],edx
  5ad5a2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad5a6:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ad5ac:	83 f8 05             	cmp    eax,0x5
  5ad5af:	0f 84 b0 00 00 00    	je     5ad665 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bd97>
  5ad5b5:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad5b9:	0f b6 40 5a          	movzx  eax,BYTE PTR [rax+0x5a]
  5ad5bd:	0f be d0             	movsx  edx,al
  6cdee3:	83 c0 01             	add    eax,0x1
  6cdee6:	0f b7 d0             	movzx  edx,ax
  6cdee9:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cdeec:	83 e8 01             	sub    eax,0x1
  6cdeef:	c1 e0 10             	shl    eax,0x10
  6cdef2:	09 d0                	or     eax,edx
  6cdef4:	89 c2                	mov    edx,eax
  6cdef6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdefa:	89 90 5c 01 00 00    	mov    DWORD PTR [rax+0x15c],edx
  6cdf00:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cdf03:	83 c0 01             	add    eax,0x1
  6cdf06:	0f b7 d0             	movzx  edx,ax
  6cdf09:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cdf0c:	c1 e0 10             	shl    eax,0x10
  6cdf0f:	09 d0                	or     eax,edx
  6cdf11:	89 c2                	mov    edx,eax
  6cdf13:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdf17:	89 90 60 01 00 00    	mov    DWORD PTR [rax+0x160],edx
  6cdf1d:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cdf20:	83 c0 01             	add    eax,0x1
  955ad9:	66 89 90 56 01 00 00 	mov    WORD PTR [rax+0x156],dx
  955ae0:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955ae4:	0f b7 90 58 01 00 00 	movzx  edx,WORD PTR [rax+0x158]
  955aeb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955aef:	66 89 90 58 01 00 00 	mov    WORD PTR [rax+0x158],dx
  955af6:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955afa:	8b 90 5c 01 00 00    	mov    edx,DWORD PTR [rax+0x15c]
  955b00:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955b04:	89 90 5c 01 00 00    	mov    DWORD PTR [rax+0x15c],edx
  955b0a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955b0e:	8b 90 60 01 00 00    	mov    edx,DWORD PTR [rax+0x160]
  955b14:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955b18:	89 90 60 01 00 00    	mov    DWORD PTR [rax+0x160],edx
  955b1e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955b22:	0f b7 90 64 01 00 00 	movzx  edx,WORD PTR [rax+0x164]
  955b29:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955b2d:	66 89 90 64 01 00 00 	mov    WORD PTR [rax+0x164],dx
  955b34:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955b38:	0f b7 90 66 01 00 00 	movzx  edx,WORD PTR [rax+0x166]
  955b3f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e38994:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  e38999:	0f 84 88 00 00 00    	je     e38a27 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2d1a3>
  e3899f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e389a3:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  e389a9:	83 f8 05             	cmp    eax,0x5
  e389ac:	74 79                	je     e38a27 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2d1a3>
  e389ae:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e389b2:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  e389b5:	89 90 5c 01 00 00    	mov    DWORD PTR [rax+0x15c],edx
  e389bb:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  e389be:	89 c6                	mov    esi,eax
  e389c0:	48 8b 05 01 5b 05 01 	mov    rax,QWORD PTR [rip+0x1055b01]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e389c7:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  e389ce:	e8 1b a5 6b ff       	call   4f2eee <_ZN19KPlayerRestrictions27_ProcessUseItemRestrictionsEi@@Base+0xe2>
  e389d3:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  e389d7:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  e389de:	ba 00 00 00 00       	mov    edx,0x0
  e389e3:	48 89 c6             	mov    rsi,rax
  e389e6:	48 89 cf             	mov    rdi,rcx
  e389e9:	e8 ce 27 75 ff       	call   58b1bc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x598ee>
  e39940:	48 89 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rax
  e39947:	48 83 bd 68 ff ff ff 	cmp    QWORD PTR [rbp-0x98],0x0
  e3994e:	00 
  e3994f:	0f 84 9c 00 00 00    	je     e399f1 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2e16d>
  e39955:	83 7d 8c 00          	cmp    DWORD PTR [rbp-0x74],0x0
  e39959:	78 10                	js     e3996b <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2e0e7>
  e3995b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e39962:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  e39965:	89 90 5c 01 00 00    	mov    DWORD PTR [rax+0x15c],edx
  e3996b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e39972:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  e39975:	89 90 98 00 00 00    	mov    DWORD PTR [rax+0x98],edx
  e3997b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e39982:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  e39985:	89 90 9c 00 00 00    	mov    DWORD PTR [rax+0x9c],edx
  e3998b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e39992:	48 8d 88 ac 00 00 00 	lea    rcx,[rax+0xac]
  e39999:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  e399a0:	ba 20 00 00 00       	mov    edx,0x20
  e399a5:	48 89 c6             	mov    rsi,rax
