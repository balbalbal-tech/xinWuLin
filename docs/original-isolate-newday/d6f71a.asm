
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000d6f71a <_ZN12KEventCenterD1Ev@@Base+0x21b2>:
  d6f71a:	55                   	push   rbp
  d6f71b:	48 89 e5             	mov    rbp,rsp
  d6f71e:	53                   	push   rbx
  d6f71f:	48 83 ec 78          	sub    rsp,0x78
  d6f723:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  d6f727:	89 75 a4             	mov    DWORD PTR [rbp-0x5c],esi
  d6f72a:	48 89 55 98          	mov    QWORD PTR [rbp-0x68],rdx
  d6f72e:	89 4d 94             	mov    DWORD PTR [rbp-0x6c],ecx
  d6f731:	4c 89 45 88          	mov    QWORD PTR [rbp-0x78],r8
  d6f735:	4c 89 4d 80          	mov    QWORD PTR [rbp-0x80],r9
  d6f739:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  d6f73e:	74 12                	je     d6f752 <_ZN12KEventCenterD1Ev@@Base+0x21ea>
  d6f740:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  d6f744:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  d6f747:	84 c0                	test   al,al
  d6f749:	74 07                	je     d6f752 <_ZN12KEventCenterD1Ev@@Base+0x21ea>
  d6f74b:	48 83 7d 88 00       	cmp    QWORD PTR [rbp-0x78],0x0
  d6f750:	75 3a                	jne    d6f78c <_ZN12KEventCenterD1Ev@@Base+0x2224>
  d6f752:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  d6f757:	74 06                	je     d6f75f <_ZN12KEventCenterD1Ev@@Base+0x21f7>
  d6f759:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  d6f75d:	eb 07                	jmp    d6f766 <_ZN12KEventCenterD1Ev@@Base+0x21fe>
  d6f75f:	48 8d 05 c5 9b 7a 00 	lea    rax,[rip+0x7a9bc5]        # 151932b <g_nFightTeamScriptFunsCount@@Base+0x1d75f>
  d6f766:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  d6f769:	48 89 c1             	mov    rcx,rax
  d6f76c:	48 8d 35 6d a0 7a 00 	lea    rsi,[rip+0x7aa06d]        # 15197e0 <g_nFightTeamScriptFunsCount@@Base+0x1dc14>
  d6f773:	bf 03 00 00 01       	mov    edi,0x1000003
  d6f778:	b8 00 00 00 00       	mov    eax,0x0
  d6f77d:	e8 1a 0b 1f 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  d6f782:	b8 00 00 00 00       	mov    eax,0x0
  d6f787:	e9 ac 03 00 00       	jmp    d6fb38 <_ZN12KEventCenterD1Ev@@Base+0x25d0>
  d6f78c:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  d6f78f:	89 c6                	mov    esi,eax
  d6f791:	48 8b 05 08 db 11 01 	mov    rax,QWORD PTR [rip+0x111db08]        # 1e8d2a0 <g_LuaScript@@Base-0x283de0>
  d6f798:	48 89 c7             	mov    rdi,rax
  d6f79b:	e8 7c 6c 98 ff       	call   6f641c <_ZN11KSortScriptD1Ev@@Base+0xb30>
  d6f7a0:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  d6f7a4:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  d6f7a9:	75 3a                	jne    d6f7e5 <_ZN12KEventCenterD1Ev@@Base+0x227d>
  d6f7ab:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  d6f7b0:	74 06                	je     d6f7b8 <_ZN12KEventCenterD1Ev@@Base+0x2250>
  d6f7b2:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  d6f7b6:	eb 07                	jmp    d6f7bf <_ZN12KEventCenterD1Ev@@Base+0x2257>
  d6f7b8:	48 8d 05 6c 9b 7a 00 	lea    rax,[rip+0x7a9b6c]        # 151932b <g_nFightTeamScriptFunsCount@@Base+0x1d75f>
  d6f7bf:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  d6f7c2:	48 89 c1             	mov    rcx,rax
  d6f7c5:	48 8d 35 44 a0 7a 00 	lea    rsi,[rip+0x7aa044]        # 1519810 <g_nFightTeamScriptFunsCount@@Base+0x1dc44>
  d6f7cc:	bf 03 00 00 01       	mov    edi,0x1000003
  d6f7d1:	b8 00 00 00 00       	mov    eax,0x0
  d6f7d6:	e8 c1 0a 1f 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  d6f7db:	b8 00 00 00 00       	mov    eax,0x0
  d6f7e0:	e9 53 03 00 00       	jmp    d6fb38 <_ZN12KEventCenterD1Ev@@Base+0x25d0>
  d6f7e5:	48 c7 45 c8 00 00 00 	mov    QWORD PTR [rbp-0x38],0x0
  d6f7ec:	00 
  d6f7ed:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  d6f7f4:	00 
  d6f7f5:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  d6f7fc:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  d6f803:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
  d6f80a:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  d6f811:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  d6f816:	0f 84 8b 01 00 00    	je     d6f9a7 <_ZN12KEventCenterD1Ev@@Base+0x243f>
  d6f81c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  d6f820:	48 8b 00             	mov    rax,QWORD PTR [rax]
  d6f823:	48 83 c0 08          	add    rax,0x8
  d6f827:	48 8b 00             	mov    rax,QWORD PTR [rax]
  d6f82a:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  d6f82e:	48 89 d7             	mov    rdi,rdx
  d6f831:	ff d0                	call   rax
  d6f833:	85 c0                	test   eax,eax
  d6f835:	0f 95 c0             	setne  al
  d6f838:	84 c0                	test   al,al
  d6f83a:	74 1a                	je     d6f856 <_ZN12KEventCenterD1Ev@@Base+0x22ee>
  d6f83c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  d6f840:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  d6f844:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  d6f848:	48 89 c7             	mov    rdi,rax
  d6f84b:	e8 02 3c 77 ff       	call   4e3452 <_ZN12KNpcTemplateD1Ev@@Base+0xaca8>
  d6f850:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  d6f854:	eb 4d                	jmp    d6f8a3 <_ZN12KEventCenterD1Ev@@Base+0x233b>
  d6f856:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  d6f85a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  d6f85d:	48 83 c0 10          	add    rax,0x10
  d6f861:	48 8b 00             	mov    rax,QWORD PTR [rax]
  d6f864:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  d6f868:	48 89 d7             	mov    rdi,rdx
  d6f86b:	ff d0                	call   rax
  d6f86d:	85 c0                	test   eax,eax
  d6f86f:	0f 95 c0             	setne  al
  d6f872:	84 c0                	test   al,al
  d6f874:	74 2d                	je     d6f8a3 <_ZN12KEventCenterD1Ev@@Base+0x233b>
  d6f876:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  d6f87a:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  d6f87e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  d6f882:	48 89 c7             	mov    rdi,rax
  d6f885:	e8 64 a6 74 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  d6f88a:	85 c0                	test   eax,eax
  d6f88c:	0f 95 c0             	setne  al
  d6f88f:	84 c0                	test   al,al
  d6f891:	74 10                	je     d6f8a3 <_ZN12KEventCenterD1Ev@@Base+0x233b>
  d6f893:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  d6f897:	48 89 c7             	mov    rdi,rax
  d6f89a:	e8 f5 02 89 ff       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  d6f89f:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  d6f8a3:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  d6f8a8:	0f 84 b2 00 00 00    	je     d6f960 <_ZN12KEventCenterD1Ev@@Base+0x23f8>
  d6f8ae:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  d6f8b2:	48 05 38 68 00 00    	add    rax,0x6838
  d6f8b8:	48 89 c7             	mov    rdi,rax
  d6f8bb:	e8 28 a8 d3 ff       	call   aaa0e8 <_ZNSt6vectorIN15KPlayerMomentum18MomentumChangeRuleESaIS1_EED1Ev@@Base+0x1527a>
  d6f8c0:	85 c0                	test   eax,eax
  d6f8c2:	74 23                	je     d6f8e7 <_ZN12KEventCenterD1Ev@@Base+0x237f>
  d6f8c4:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  d6f8c7:	89 c6                	mov    esi,eax
  d6f8c9:	48 8b 05 f8 eb 11 01 	mov    rax,QWORD PTR [rip+0x111ebf8]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  d6f8d0:	48 8d b8 60 0c 17 00 	lea    rdi,[rax+0x170c60]
  d6f8d7:	e8 6a ab d3 ff       	call   aaa446 <_ZNSt6vectorIN15KPlayerMomentum18MomentumChangeRuleESaIS1_EED1Ev@@Base+0x155d8>
  d6f8dc:	85 c0                	test   eax,eax
  d6f8de:	74 07                	je     d6f8e7 <_ZN12KEventCenterD1Ev@@Base+0x237f>
  d6f8e0:	b8 01 00 00 00       	mov    eax,0x1
  d6f8e5:	eb 05                	jmp    d6f8ec <_ZN12KEventCenterD1Ev@@Base+0x2384>
  d6f8e7:	b8 00 00 00 00       	mov    eax,0x0
  d6f8ec:	84 c0                	test   al,al
  d6f8ee:	74 0a                	je     d6f8fa <_ZN12KEventCenterD1Ev@@Base+0x2392>
  d6f8f0:	b8 00 00 00 00       	mov    eax,0x0
  d6f8f5:	e9 3e 02 00 00       	jmp    d6fb38 <_ZN12KEventCenterD1Ev@@Base+0x25d0>
  d6f8fa:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  d6f8fe:	48 05 38 68 00 00    	add    rax,0x6838
  d6f904:	48 89 c7             	mov    rdi,rax
  d6f907:	e8 10 a8 d3 ff       	call   aaa11c <_ZNSt6vectorIN15KPlayerMomentum18MomentumChangeRuleESaIS1_EED1Ev@@Base+0x152ae>
  d6f90c:	85 c0                	test   eax,eax
  d6f90e:	74 23                	je     d6f933 <_ZN12KEventCenterD1Ev@@Base+0x23cb>
  d6f910:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  d6f913:	89 c6                	mov    esi,eax
  d6f915:	48 8b 05 ac eb 11 01 	mov    rax,QWORD PTR [rip+0x111ebac]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  d6f91c:	48 8d b8 60 0c 17 00 	lea    rdi,[rax+0x170c60]
  d6f923:	e8 72 ab d3 ff       	call   aaa49a <_ZNSt6vectorIN15KPlayerMomentum18MomentumChangeRuleESaIS1_EED1Ev@@Base+0x1562c>
  d6f928:	85 c0                	test   eax,eax
  d6f92a:	74 07                	je     d6f933 <_ZN12KEventCenterD1Ev@@Base+0x23cb>
  d6f92c:	b8 01 00 00 00       	mov    eax,0x1
  d6f931:	eb 05                	jmp    d6f938 <_ZN12KEventCenterD1Ev@@Base+0x23d0>
  d6f933:	b8 00 00 00 00       	mov    eax,0x0
  d6f938:	84 c0                	test   al,al
  d6f93a:	74 0a                	je     d6f946 <_ZN12KEventCenterD1Ev@@Base+0x23de>
  d6f93c:	b8 00 00 00 00       	mov    eax,0x0
  d6f941:	e9 f2 01 00 00       	jmp    d6fb38 <_ZN12KEventCenterD1Ev@@Base+0x25d0>
  d6f946:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  d6f94a:	8b 80 a8 75 08 00    	mov    eax,DWORD PTR [rax+0x875a8]
  d6f950:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  d6f953:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  d6f957:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  d6f95a:	89 90 a8 75 08 00    	mov    DWORD PTR [rax+0x875a8],edx
  d6f960:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  d6f965:	74 40                	je     d6f9a7 <_ZN12KEventCenterD1Ev@@Base+0x243f>
  d6f967:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  d6f96b:	48 89 c7             	mov    rdi,rax
  d6f96e:	e8 95 a5 74 ff       	call   4b9f08 <Decrypt@@Base+0xc739>
  d6f973:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  d6f976:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  d6f97a:	48 89 c7             	mov    rdi,rax
  d6f97d:	e8 48 a5 74 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  d6f982:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  d6f985:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  d6f989:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  d6f98c:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  d6f98f:	83 7d 94 00          	cmp    DWORD PTR [rbp-0x6c],0x0
  d6f993:	74 12                	je     d6f9a7 <_ZN12KEventCenterD1Ev@@Base+0x243f>
  d6f995:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  d6f999:	48 05 58 10 00 00    	add    rax,0x1058
  d6f99f:	48 89 c7             	mov    rdi,rax
  d6f9a2:	e8 f3 10 88 ff       	call   5f0a9a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xbf1cc>
  d6f9a7:	f2 0f 2a 45 dc       	cvtsi2sd xmm0,DWORD PTR [rbp-0x24]
  d6f9ac:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6f9b0:	48 89 c7             	mov    rdi,rax
  d6f9b3:	e8 ee 81 1f 00       	call   f67ba6 <_ZN8KMemListD1Ev@@Base+0x6f64>
  d6f9b8:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6f9bc:	48 8d 35 53 99 7a 00 	lea    rsi,[rip+0x7a9953]        # 1519316 <g_nFightTeamScriptFunsCount@@Base+0x1d74a>
  d6f9c3:	48 89 c7             	mov    rdi,rax
  d6f9c6:	e8 df 80 1f 00       	call   f67aaa <_ZN8KMemListD1Ev@@Base+0x6e68>
  d6f9cb:	f2 0f 2a 45 e0       	cvtsi2sd xmm0,DWORD PTR [rbp-0x20]
  d6f9d0:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6f9d4:	48 89 c7             	mov    rdi,rax
  d6f9d7:	e8 ca 81 1f 00       	call   f67ba6 <_ZN8KMemListD1Ev@@Base+0x6f64>
  d6f9dc:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6f9e0:	48 8d 35 61 9e 7a 00 	lea    rsi,[rip+0x7a9e61]        # 1519848 <g_nFightTeamScriptFunsCount@@Base+0x1dc7c>
  d6f9e7:	48 89 c7             	mov    rdi,rax
  d6f9ea:	e8 bb 80 1f 00       	call   f67aaa <_ZN8KMemListD1Ev@@Base+0x6e68>
  d6f9ef:	f2 0f 2a 45 e4       	cvtsi2sd xmm0,DWORD PTR [rbp-0x1c]
  d6f9f4:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6f9f8:	48 89 c7             	mov    rdi,rax
  d6f9fb:	e8 a6 81 1f 00       	call   f67ba6 <_ZN8KMemListD1Ev@@Base+0x6f64>
  d6fa00:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6fa04:	48 8d 35 17 99 7a 00 	lea    rsi,[rip+0x7a9917]        # 1519322 <g_nFightTeamScriptFunsCount@@Base+0x1d756>
  d6fa0b:	48 89 c7             	mov    rdi,rax
  d6fa0e:	e8 97 80 1f 00       	call   f67aaa <_ZN8KMemListD1Ev@@Base+0x6e68>
  d6fa13:	c6 45 ef 01          	mov    BYTE PTR [rbp-0x11],0x1
  d6fa17:	c7 45 bc 00 00 00 00 	mov    DWORD PTR [rbp-0x44],0x0
  d6fa1e:	48 8d 55 bc          	lea    rdx,[rbp-0x44]
  d6fa22:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6fa26:	48 89 d6             	mov    rsi,rdx
  d6fa29:	48 89 c7             	mov    rdi,rax
  d6fa2c:	e8 1d 7f 1f 00       	call   f6794e <_ZN8KMemListD1Ev@@Base+0x6d0c>
  d6fa31:	48 8b 75 80          	mov    rsi,QWORD PTR [rbp-0x80]
  d6fa35:	48 8b 4d 88          	mov    rcx,QWORD PTR [rbp-0x78]
  d6fa39:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  d6fa3c:	48 8b 5d 98          	mov    rbx,QWORD PTR [rbp-0x68]
  d6fa40:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6fa44:	49 89 f0             	mov    r8,rsi
  d6fa47:	48 89 de             	mov    rsi,rbx
  d6fa4a:	48 89 c7             	mov    rdi,rax
  d6fa4d:	e8 56 6e 1f 00       	call   f668a8 <_ZN8KMemListD1Ev@@Base+0x5c66>
  d6fa52:	85 c0                	test   eax,eax
  d6fa54:	0f 95 c0             	setne  al
  d6fa57:	84 c0                	test   al,al
  d6fa59:	0f 84 aa 00 00 00    	je     d6fb09 <_ZN12KEventCenterD1Ev@@Base+0x25a1>
  d6fa5f:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  d6fa64:	0f 84 9b 00 00 00    	je     d6fb05 <_ZN12KEventCenterD1Ev@@Base+0x259d>
  d6fa6a:	83 7d 94 00          	cmp    DWORD PTR [rbp-0x6c],0x0
  d6fa6e:	0f 84 91 00 00 00    	je     d6fb05 <_ZN12KEventCenterD1Ev@@Base+0x259d>
  d6fa74:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6fa78:	48 89 c7             	mov    rdi,rax
  d6fa7b:	e8 e6 18 94 ff       	call   6b1366 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x7584>
  d6fa80:	89 c2                	mov    edx,eax
  d6fa82:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6fa86:	89 d6                	mov    esi,edx
  d6fa88:	48 89 c7             	mov    rdi,rax
  d6fa8b:	e8 b0 a2 74 ff       	call   4b9d40 <Decrypt@@Base+0xc571>
  d6fa90:	83 f8 01             	cmp    eax,0x1
  d6fa93:	74 07                	je     d6fa9c <_ZN12KEventCenterD1Ev@@Base+0x2534>
  d6fa95:	83 f8 02             	cmp    eax,0x2
  d6fa98:	74 39                	je     d6fad3 <_ZN12KEventCenterD1Ev@@Base+0x256b>
  d6fa9a:	eb 69                	jmp    d6fb05 <_ZN12KEventCenterD1Ev@@Base+0x259d>
  d6fa9c:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6faa0:	48 89 c7             	mov    rdi,rax
  d6faa3:	e8 be 18 94 ff       	call   6b1366 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x7584>
  d6faa8:	89 c2                	mov    edx,eax
  d6faaa:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6faae:	89 d6                	mov    esi,edx
  d6fab0:	48 89 c7             	mov    rdi,rax
  d6fab3:	e8 6c a3 74 ff       	call   4b9e24 <Decrypt@@Base+0xc655>
  d6fab8:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  d6fabc:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  d6fac0:	48 81 c2 58 10 00 00 	add    rdx,0x1058
  d6fac7:	89 c6                	mov    esi,eax
  d6fac9:	48 89 d7             	mov    rdi,rdx
  d6facc:	e8 4f 0f 88 ff       	call   5f0a20 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xbf152>
  d6fad1:	eb 32                	jmp    d6fb05 <_ZN12KEventCenterD1Ev@@Base+0x259d>
  d6fad3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6fad7:	48 89 c7             	mov    rdi,rax
  d6fada:	e8 87 18 94 ff       	call   6b1366 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x7584>
  d6fadf:	89 c2                	mov    edx,eax
  d6fae1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6fae5:	89 d6                	mov    esi,edx
  d6fae7:	48 89 c7             	mov    rdi,rax
  d6faea:	e8 71 a3 74 ff       	call   4b9e60 <Decrypt@@Base+0xc691>
  d6faef:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  d6faf3:	48 81 c2 58 10 00 00 	add    rdx,0x1058
  d6fafa:	48 89 c6             	mov    rsi,rax
  d6fafd:	48 89 d7             	mov    rdi,rdx
  d6fb00:	e8 41 0f 88 ff       	call   5f0a46 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xbf178>
  d6fb05:	c6 45 ef 00          	mov    BYTE PTR [rbp-0x11],0x0
  d6fb09:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  d6fb0c:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6fb10:	89 d6                	mov    esi,edx
  d6fb12:	48 89 c7             	mov    rdi,rax
  d6fb15:	e8 74 7e 1f 00       	call   f6798e <_ZN8KMemListD1Ev@@Base+0x6d4c>
  d6fb1a:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  d6fb1f:	74 0d                	je     d6fb2e <_ZN12KEventCenterD1Ev@@Base+0x25c6>
  d6fb21:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  d6fb25:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  d6fb28:	89 90 a8 75 08 00    	mov    DWORD PTR [rax+0x875a8],edx
  d6fb2e:	0f b6 45 ef          	movzx  eax,BYTE PTR [rbp-0x11]
  d6fb32:	83 f0 01             	xor    eax,0x1
  d6fb35:	0f b6 c0             	movzx  eax,al
  d6fb38:	48 83 c4 78          	add    rsp,0x78
  d6fb3c:	5b                   	pop    rbx
  d6fb3d:	c9                   	leave
  d6fb3e:	c3                   	ret
