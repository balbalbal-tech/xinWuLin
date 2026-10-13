
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005317d4 <_ZN16KPlayerSyncCheck14CheckSyncElem9EP4KNpc@@Base>:
  5317d4:	55                   	push   rbp
  5317d5:	48 89 e5             	mov    rbp,rsp
  5317d8:	53                   	push   rbx
  5317d9:	48 83 ec 28          	sub    rsp,0x28
  5317dd:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5317e1:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  5317e5:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  5317ea:	0f 84 d6 00 00 00    	je     5318c6 <_ZN16KPlayerSyncCheck14CheckSyncElem9EP4KNpc@@Base+0xf2>
  5317f0:	48 c7 45 e0 00 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  5317f8:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5317fc:	48 89 c7             	mov    rdi,rax
  5317ff:	e8 ea 86 f8 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  531804:	85 c0                	test   eax,eax
  531806:	0f 95 c0             	setne  al
  531809:	84 c0                	test   al,al
  53180b:	74 10                	je     53181d <_ZN16KPlayerSyncCheck14CheckSyncElem9EP4KNpc@@Base+0x49>
  53180d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  531811:	48 89 c7             	mov    rdi,rax
  531814:	e8 7b e3 0c 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  531819:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  53181d:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  531824:	e9 86 00 00 00       	jmp    5318af <_ZN16KPlayerSyncCheck14CheckSyncElem9EP4KNpc@@Base+0xdb>
  531829:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  53182c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  531830:	48 63 d2             	movsxd rdx,edx
  531833:	48 81 c2 b0 00 00 00 	add    rdx,0xb0
  53183a:	0f b7 44 50 08       	movzx  eax,WORD PTR [rax+rdx*2+0x8]
  53183f:	0f bf d8             	movsx  ebx,ax
  531842:	8b 05 6c 3d 96 01    	mov    eax,DWORD PTR [rip+0x1963d6c]        # 1e955b4 <_ZN16KPlayerSyncCheck13ms_eSyncTypesE@@Base+0x54>
  531848:	03 45 ec             	add    eax,DWORD PTR [rbp-0x14]
  53184b:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  53184f:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  531856:	89 c6                	mov    esi,eax
  531858:	48 89 d7             	mov    rdi,rdx
  53185b:	e8 da 2f fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531860:	39 c3                	cmp    ebx,eax
  531862:	0f 95 c0             	setne  al
  531865:	84 c0                	test   al,al
  531867:	74 42                	je     5318ab <_ZN16KPlayerSyncCheck14CheckSyncElem9EP4KNpc@@Base+0xd7>
  531869:	8b 05 45 3d 96 01    	mov    eax,DWORD PTR [rip+0x1963d45]        # 1e955b4 <_ZN16KPlayerSyncCheck13ms_eSyncTypesE@@Base+0x54>
  53186f:	03 45 ec             	add    eax,DWORD PTR [rbp-0x14]
  531872:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  531876:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  53187d:	89 c6                	mov    esi,eax
  53187f:	48 89 d7             	mov    rdi,rdx
  531882:	e8 b3 2f fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531887:	89 c2                	mov    edx,eax
  531889:	8b 05 29 3d 96 01    	mov    eax,DWORD PTR [rip+0x1963d29]        # 1e955b8 <_ZN16KPlayerSyncCheck13ms_eSyncTypesE@@Base+0x58>
  53188f:	03 45 ec             	add    eax,DWORD PTR [rbp-0x14]
  531892:	89 c1                	mov    ecx,eax
  531894:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  531898:	89 ce                	mov    esi,ecx
  53189a:	48 89 c7             	mov    rdi,rax
  53189d:	e8 26 18 00 00       	call   5330c8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x17fa>
  5318a2:	85 c0                	test   eax,eax
  5318a4:	0f 94 c0             	sete   al
  5318a7:	84 c0                	test   al,al
  5318a9:	75 1a                	jne    5318c5 <_ZN16KPlayerSyncCheck14CheckSyncElem9EP4KNpc@@Base+0xf1>
  5318ab:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  5318af:	8b 05 07 3d 96 01    	mov    eax,DWORD PTR [rip+0x1963d07]        # 1e955bc <_ZN16KPlayerSyncCheck13ms_eSyncTypesE@@Base+0x5c>
  5318b5:	39 45 ec             	cmp    DWORD PTR [rbp-0x14],eax
  5318b8:	0f 9c c0             	setl   al
  5318bb:	84 c0                	test   al,al
  5318bd:	0f 85 66 ff ff ff    	jne    531829 <_ZN16KPlayerSyncCheck14CheckSyncElem9EP4KNpc@@Base+0x55>
  5318c3:	eb 01                	jmp    5318c6 <_ZN16KPlayerSyncCheck14CheckSyncElem9EP4KNpc@@Base+0xf2>
  5318c5:	90                   	nop
  5318c6:	48 83 c4 28          	add    rsp,0x28
  5318ca:	5b                   	pop    rbx
  5318cb:	c9                   	leave
  5318cc:	c3                   	ret
