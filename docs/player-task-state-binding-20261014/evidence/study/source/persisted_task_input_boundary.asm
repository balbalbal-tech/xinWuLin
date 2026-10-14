
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000522654 <_ZN15KPlayerEventManD1Ev@@Base+0x125fe>:
  522654:	55                   	push   rbp
  522655:	48 89 e5             	mov    rbp,rsp
  522658:	53                   	push   rbx
  522659:	48 83 ec 68          	sub    rsp,0x68
  52265d:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  522661:	48 89 75 a0          	mov    QWORD PTR [rbp-0x60],rsi
  522665:	48 89 55 98          	mov    QWORD PTR [rbp-0x68],rdx
  522669:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  52266d:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  522671:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  522675:	8b 00                	mov    eax,DWORD PTR [rax]
  522677:	85 c0                	test   eax,eax
  522679:	75 19                	jne    522694 <_ZN15KPlayerEventManD1Ev@@Base+0x1263e>
  52267b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  52267f:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  522686:	48 05 f8 68 00 00    	add    rax,0x68f8
  52268c:	48 89 c7             	mov    rdi,rax
  52268f:	e8 c0 3a 2c 00       	call   7e6154 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6ec6>
  522694:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  522698:	8b 40 16             	mov    eax,DWORD PTR [rax+0x16]
  52269b:	85 c0                	test   eax,eax
  52269d:	75 0a                	jne    5226a9 <_ZN15KPlayerEventManD1Ev@@Base+0x12653>
  52269f:	b8 01 00 00 00       	mov    eax,0x1
  5226a4:	e9 52 03 00 00       	jmp    5229fb <_ZN15KPlayerEventManD1Ev@@Base+0x129a5>
  5226a9:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  5226ad:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5226b1:	8b 40 16             	mov    eax,DWORD PTR [rax+0x16]
  5226b4:	48 98                	cdqe
  5226b6:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5226ba:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  5226be:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5226c2:	8b 00                	mov    eax,DWORD PTR [rax]
  5226c4:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  5226c7:	c7 45 c8 00 00 00 00 	mov    DWORD PTR [rbp-0x38],0x0
  5226ce:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  5226d5:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  5226d9:	75 0a                	jne    5226e5 <_ZN15KPlayerEventManD1Ev@@Base+0x1268f>
  5226db:	b8 01 00 00 00       	mov    eax,0x1
  5226e0:	e9 16 03 00 00       	jmp    5229fb <_ZN15KPlayerEventManD1Ev@@Base+0x129a5>
  5226e5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5226e9:	8b 00                	mov    eax,DWORD PTR [rax]
  5226eb:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  5226ee:	72 0a                	jb     5226fa <_ZN15KPlayerEventManD1Ev@@Base+0x126a4>
  5226f0:	b8 ff ff ff ff       	mov    eax,0xffffffff
  5226f5:	e9 01 03 00 00       	jmp    5229fb <_ZN15KPlayerEventManD1Ev@@Base+0x129a5>
  5226fa:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5226fe:	8b 00                	mov    eax,DWORD PTR [rax]
  522700:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  522703:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  522706:	83 c0 0a             	add    eax,0xa
  522709:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  52270c:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  52270f:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  522712:	76 06                	jbe    52271a <_ZN15KPlayerEventManD1Ev@@Base+0x126c4>
  522714:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  522717:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  52271a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  52271e:	48 83 c0 04          	add    rax,0x4
  522722:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  522726:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  522729:	48 98                	cdqe
  52272b:	48 c1 e0 03          	shl    rax,0x3
  52272f:	48 03 45 d8          	add    rax,QWORD PTR [rbp-0x28]
  522733:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  522737:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  52273a:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  52273d:	eb 65                	jmp    5227a4 <_ZN15KPlayerEventManD1Ev@@Base+0x1274e>
  52273f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  522743:	8b 00                	mov    eax,DWORD PTR [rax]
  522745:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  522748:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  52274c:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  52274f:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  522752:	81 7d c8 ff ff 00 00 	cmp    DWORD PTR [rbp-0x38],0xffff
  522759:	7f 3f                	jg     52279a <_ZN15KPlayerEventManD1Ev@@Base+0x12744>
  52275b:	81 7d c8 b3 06 00 00 	cmp    DWORD PTR [rbp-0x38],0x6b3
  522762:	75 0d                	jne    522771 <_ZN15KPlayerEventManD1Ev@@Base+0x1271b>
  522764:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  522768:	74 07                	je     522771 <_ZN15KPlayerEventManD1Ev@@Base+0x1271b>
  52276a:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  522771:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  522775:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  52277c:	48 8d 98 f8 68 00 00 	lea    rbx,[rax+0x68f8]
  522783:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  522786:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  522789:	b9 00 00 00 00       	mov    ecx,0x0
  52278e:	89 c6                	mov    esi,eax
  522790:	48 89 df             	mov    rdi,rbx
  522793:	e8 ac 44 2c 00       	call   7e6c44 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x79b6>
  522798:	eb 01                	jmp    52279b <_ZN15KPlayerEventManD1Ev@@Base+0x12745>
  52279a:	90                   	nop
  52279b:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  52279f:	48 83 45 e0 08       	add    QWORD PTR [rbp-0x20],0x8
  5227a4:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5227a7:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  5227aa:	0f 92 c0             	setb   al
  5227ad:	84 c0                	test   al,al
  5227af:	75 8e                	jne    52273f <_ZN15KPlayerEventManD1Ev@@Base+0x126e9>
  5227b1:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5227b5:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  5227bc:	48 05 f8 68 00 00    	add    rax,0x68f8
  5227c2:	be 39 03 00 00       	mov    esi,0x339
  5227c7:	48 89 c7             	mov    rdi,rax
  5227ca:	e8 13 3a 2c 00       	call   7e61e2 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f54>
  5227cf:	3d 00 a3 02 00       	cmp    eax,0x2a300
  5227d4:	0f 9f c0             	setg   al
  5227d7:	84 c0                	test   al,al
  5227d9:	74 2e                	je     522809 <_ZN15KPlayerEventManD1Ev@@Base+0x127b3>
  5227db:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5227df:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  5227e6:	48 05 f8 68 00 00    	add    rax,0x68f8
  5227ec:	41 b8 00 00 00 00    	mov    r8d,0x0
  5227f2:	b9 01 00 00 00       	mov    ecx,0x1
  5227f7:	ba 00 a3 02 00       	mov    edx,0x2a300
  5227fc:	be 39 03 00 00       	mov    esi,0x339
  522801:	48 89 c7             	mov    rdi,rax
  522804:	e8 09 3a 2c 00       	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  522809:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  52280d:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  522814:	48 05 f8 68 00 00    	add    rax,0x68f8
  52281a:	be 39 03 00 00       	mov    esi,0x339
  52281f:	48 89 c7             	mov    rdi,rax
  522822:	e8 bb 39 2c 00       	call   7e61e2 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f54>
  522827:	c1 e8 1f             	shr    eax,0x1f
  52282a:	84 c0                	test   al,al
  52282c:	74 2e                	je     52285c <_ZN15KPlayerEventManD1Ev@@Base+0x12806>
  52282e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  522832:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  522839:	48 05 f8 68 00 00    	add    rax,0x68f8
  52283f:	41 b8 00 00 00 00    	mov    r8d,0x0
  522845:	b9 01 00 00 00       	mov    ecx,0x1
  52284a:	ba 00 00 00 00       	mov    edx,0x0
  52284f:	be 39 03 00 00       	mov    esi,0x339
  522854:	48 89 c7             	mov    rdi,rax
  522857:	e8 b6 39 2c 00       	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  52285c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  522860:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  522867:	48 05 f8 68 00 00    	add    rax,0x68f8
  52286d:	be 02 06 00 00       	mov    esi,0x602
  522872:	48 89 c7             	mov    rdi,rax
  522875:	e8 68 39 2c 00       	call   7e61e2 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f54>
  52287a:	85 c0                	test   eax,eax
  52287c:	0f 9f c0             	setg   al
  52287f:	84 c0                	test   al,al
  522881:	74 4a                	je     5228cd <_ZN15KPlayerEventManD1Ev@@Base+0x12877>
  522883:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  522887:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  52288e:	48 05 f8 68 00 00    	add    rax,0x68f8
  522894:	be 02 06 00 00       	mov    esi,0x602
  522899:	48 89 c7             	mov    rdi,rax
  52289c:	e8 41 39 2c 00       	call   7e61e2 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f54>
  5228a1:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5228a5:	48 8b 92 10 00 04 00 	mov    rdx,QWORD PTR [rdx+0x40010]
  5228ac:	48 8d 9a f8 68 00 00 	lea    rbx,[rdx+0x68f8]
  5228b3:	41 b8 00 00 00 00    	mov    r8d,0x0
  5228b9:	b9 01 00 00 00       	mov    ecx,0x1
  5228be:	89 c2                	mov    edx,eax
  5228c0:	be 02 06 00 00       	mov    esi,0x602
  5228c5:	48 89 df             	mov    rdi,rbx
  5228c8:	e8 45 39 2c 00       	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  5228cd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5228d1:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  5228d8:	8b 80 08 71 04 00    	mov    eax,DWORD PTR [rax+0x47108]
  5228de:	85 c0                	test   eax,eax
  5228e0:	0f 84 d0 00 00 00    	je     5229b6 <_ZN15KPlayerEventManD1Ev@@Base+0x12960>
  5228e6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5228ea:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  5228f1:	8b 80 0c 71 04 00    	mov    eax,DWORD PTR [rax+0x4710c]
  5228f7:	85 c0                	test   eax,eax
  5228f9:	0f 84 b7 00 00 00    	je     5229b6 <_ZN15KPlayerEventManD1Ev@@Base+0x12960>
  5228ff:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  522903:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  52290a:	8b 80 08 71 04 00    	mov    eax,DWORD PTR [rax+0x47108]
  522910:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  522914:	48 8b 92 10 00 04 00 	mov    rdx,QWORD PTR [rdx+0x40010]
  52291b:	48 8d 9a f8 68 00 00 	lea    rbx,[rdx+0x68f8]
  522922:	41 b8 00 00 00 00    	mov    r8d,0x0
  522928:	b9 01 00 00 00       	mov    ecx,0x1
  52292d:	89 c2                	mov    edx,eax
  52292f:	be 60 00 00 00       	mov    esi,0x60
  522934:	48 89 df             	mov    rdi,rbx
  522937:	e8 d6 38 2c 00       	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  52293c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  522940:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  522947:	8b 80 0c 71 04 00    	mov    eax,DWORD PTR [rax+0x4710c]
  52294d:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  522951:	48 8b 92 10 00 04 00 	mov    rdx,QWORD PTR [rdx+0x40010]
  522958:	48 8d 9a f8 68 00 00 	lea    rbx,[rdx+0x68f8]
  52295f:	41 b8 00 00 00 00    	mov    r8d,0x0
  522965:	b9 01 00 00 00       	mov    ecx,0x1
  52296a:	89 c2                	mov    edx,eax
  52296c:	be 61 00 00 00       	mov    esi,0x61
  522971:	48 89 df             	mov    rdi,rbx
  522974:	e8 99 38 2c 00       	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  522979:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  52297d:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  522984:	8b 80 10 71 04 00    	mov    eax,DWORD PTR [rax+0x47110]
  52298a:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  52298e:	48 8b 92 10 00 04 00 	mov    rdx,QWORD PTR [rdx+0x40010]
  522995:	48 8d 9a f8 68 00 00 	lea    rbx,[rdx+0x68f8]
  52299c:	41 b8 00 00 00 00    	mov    r8d,0x0
  5229a2:	b9 01 00 00 00       	mov    ecx,0x1
  5229a7:	89 c2                	mov    edx,eax
  5229a9:	be 62 00 00 00       	mov    esi,0x62
  5229ae:	48 89 df             	mov    rdi,rbx
  5229b1:	e8 5c 38 2c 00       	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  5229b6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5229ba:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  5229c1:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5229c5:	48 8b 92 10 00 04 00 	mov    rdx,QWORD PTR [rdx+0x40010]
  5229cc:	48 81 c2 d8 5c 00 00 	add    rdx,0x5cd8
  5229d3:	48 89 c6             	mov    rsi,rax
  5229d6:	48 89 d7             	mov    rdi,rdx
  5229d9:	e8 fa 0f 54 00       	call   a639d8 <_ZN16KPlayerTitleData9CreateInsEv@@Base+0xc322>
  5229de:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5229e2:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5229e5:	89 10                	mov    DWORD PTR [rax],edx
  5229e7:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5229ea:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  5229ed:	72 07                	jb     5229f6 <_ZN15KPlayerEventManD1Ev@@Base+0x129a0>
  5229ef:	b8 01 00 00 00       	mov    eax,0x1
  5229f4:	eb 05                	jmp    5229fb <_ZN15KPlayerEventManD1Ev@@Base+0x129a5>
  5229f6:	b8 00 00 00 00       	mov    eax,0x0
  5229fb:	48 83 c4 68          	add    rsp,0x68
  5229ff:	5b                   	pop    rbx
  522a00:	c9                   	leave
  522a01:	c3                   	ret
