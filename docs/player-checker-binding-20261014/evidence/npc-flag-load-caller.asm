
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004e7732 <_ZN12KNpcTemplateD1Ev@@Base+0xef88>:
  4e7732:	55                   	push   rbp
  4e7733:	48 89 e5             	mov    rbp,rsp
  4e7736:	48 83 ec 10          	sub    rsp,0x10
  4e773a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4e773e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e7742:	48 05 68 11 09 00    	add    rax,0x91168
  4e7748:	48 89 c7             	mov    rdi,rax
  4e774b:	e8 7c 02 6b 00       	call   b979cc <_ZN7KPetCfgD1Ev@@Base+0x1587c>
  4e7750:	e8 d7 44 6c 00       	call   babc2c <_ZN12KMeridianCfgD1Ev@@Base+0xca46>
  4e7755:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  4e7759:	48 89 d6             	mov    rsi,rdx
  4e775c:	48 89 c7             	mov    rdi,rax
  4e775f:	e8 92 48 6c 00       	call   babff6 <_ZN13KSystemSwitchD1Ev@@Base+0x2c2>
  4e7764:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e7768:	be 19 0c 00 00       	mov    esi,0xc19
  4e776d:	48 89 c7             	mov    rdi,rax
  4e7770:	e8 41 ff ff ff       	call   4e76b6 <_ZN12KNpcTemplateD1Ev@@Base+0xef0c>
  4e7775:	85 c0                	test   eax,eax
  4e7777:	7e 07                	jle    4e7780 <_ZN12KNpcTemplateD1Ev@@Base+0xefd6>
  4e7779:	b8 01 00 00 00       	mov    eax,0x1
  4e777e:	eb 05                	jmp    4e7785 <_ZN12KNpcTemplateD1Ev@@Base+0xefdb>
  4e7780:	b8 00 00 00 00       	mov    eax,0x0
  4e7785:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  4e7789:	89 c6                	mov    esi,eax
  4e778b:	48 89 d7             	mov    rdi,rdx
  4e778e:	e8 09 05 00 00       	call   4e7c9c <_ZN12KNpcTemplateD1Ev@@Base+0xf4f2>
  4e7793:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e7797:	48 8d 90 80 29 09 00 	lea    rdx,[rax+0x92980]
  4e779e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e77a2:	48 89 c6             	mov    rsi,rax
  4e77a5:	48 89 d7             	mov    rdi,rdx
  4e77a8:	e8 1f 9c 78 00       	call   c713cc <_ZN10KEquipFeedD1Ev@@Base+0x1fb06>
  4e77ad:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e77b1:	c7 80 48 2a 09 00 01 	mov    DWORD PTR [rax+0x92a48],0x1
  4e77b8:	00 00 00 
  4e77bb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e77bf:	48 05 a0 2a 09 00    	add    rax,0x92aa0
  4e77c5:	be 00 00 00 00       	mov    esi,0x0
  4e77ca:	48 89 c7             	mov    rdi,rax
  4e77cd:	e8 58 c7 82 00       	call   d13f2a <_ZN14KVipCardConfigD1Ev@@Base+0x8b4>
  4e77d2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e77d6:	48 05 58 11 09 00    	add    rax,0x91158
  4e77dc:	48 89 c7             	mov    rdi,rax
  4e77df:	e8 12 81 6a 00       	call   b8f8f6 <_ZN7KPetCfgD1Ev@@Base+0xd7a6>
  4e77e4:	e8 eb 2b fd ff       	call   4ba3d4 <Decrypt@@Base+0xcc05>
  4e77e9:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  4e77ed:	48 89 d6             	mov    rsi,rdx
  4e77f0:	48 89 c7             	mov    rdi,rax
  4e77f3:	e8 24 d2 7b 00       	call   ca4a1c <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x4b2e>
  4e77f8:	c9                   	leave
  4e77f9:	c3                   	ret
