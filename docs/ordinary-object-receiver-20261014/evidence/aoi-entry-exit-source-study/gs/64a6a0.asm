
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000064a6a0 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base>:
  64a6a0:	55                                              	push   rbp
  64a6a1:	48 89 e5                                        	mov    rbp,rsp
  64a6a4:	48 83 ec 30                                     	sub    rsp,0x30
  64a6a8:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  64a6ac:	48 89 75 e0                                     	mov    QWORD PTR [rbp-0x20],rsi
  64a6b0:	48 89 55 d8                                     	mov    QWORD PTR [rbp-0x28],rdx
  64a6b4:	48 89 4d d0                                     	mov    QWORD PTR [rbp-0x30],rcx
  64a6b8:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  64a6bc:	48 89 45 f0                                     	mov    QWORD PTR [rbp-0x10],rax
  64a6c0:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  64a6c4:	48 3b 45 d0                                     	cmp    rax,QWORD PTR [rbp-0x30]
  64a6c8:	0f 84 aa 00 00 00                               	je     64a778 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0xd8>
  64a6ce:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  64a6d2:	48 8b 90 d8 00 00 00                            	mov    rdx,QWORD PTR [rax+0xd8]
  64a6d9:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  64a6dd:	48 8b 80 d8 00 00 00                            	mov    rax,QWORD PTR [rax+0xd8]
  64a6e4:	48 89 c6                                        	mov    rsi,rax
  64a6e7:	48 8b 05 da 3d 84 01                            	mov    rax,QWORD PTR [rip+0x1843dda]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64a6ee:	48 8d b8 b0 2f 1a 00                            	lea    rdi,[rax+0x1a2fb0]
  64a6f5:	e8 5e fc 31 00                                  	call   96a358 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c06d>
  64a6fa:	89 45 fc                                        	mov    DWORD PTR [rbp-0x4],eax
  64a6fd:	83 7d fc 08                                     	cmp    DWORD PTR [rbp-0x4],0x8
  64a701:	75 2c                                           	jne    64a72f <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x8f>
  64a703:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  64a707:	0f b7 40 0d                                     	movzx  eax,WORD PTR [rax+0xd]
  64a70b:	89 c2                                           	mov    edx,eax
  64a70d:	83 ca 20                                        	or     edx,0x20
  64a710:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  64a714:	66 89 50 0d                                     	mov    WORD PTR [rax+0xd],dx
  64a718:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  64a71c:	0f b7 40 0d                                     	movzx  eax,WORD PTR [rax+0xd]
  64a720:	89 c2                                           	mov    edx,eax
  64a722:	80 e2 7f                                        	and    dl,0x7f
  64a725:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  64a729:	66 89 50 0d                                     	mov    WORD PTR [rax+0xd],dx
  64a72d:	eb 5e                                           	jmp    64a78d <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0xed>
  64a72f:	83 7d fc 04                                     	cmp    DWORD PTR [rbp-0x4],0x4
  64a733:	75 2c                                           	jne    64a761 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0xc1>
  64a735:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  64a739:	0f b7 40 0d                                     	movzx  eax,WORD PTR [rax+0xd]
  64a73d:	89 c2                                           	mov    edx,eax
  64a73f:	80 ca 80                                        	or     dl,0x80
  64a742:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  64a746:	66 89 50 0d                                     	mov    WORD PTR [rax+0xd],dx
  64a74a:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  64a74e:	0f b7 40 0d                                     	movzx  eax,WORD PTR [rax+0xd]
  64a752:	89 c2                                           	mov    edx,eax
  64a754:	83 e2 df                                        	and    edx,0xffffffdf
  64a757:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  64a75b:	66 89 50 0d                                     	mov    WORD PTR [rax+0xd],dx
  64a75f:	eb 2c                                           	jmp    64a78d <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0xed>
  64a761:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  64a765:	0f b7 40 0d                                     	movzx  eax,WORD PTR [rax+0xd]
  64a769:	89 c2                                           	mov    edx,eax
  64a76b:	80 e2 5f                                        	and    dl,0x5f
  64a76e:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  64a772:	66 89 50 0d                                     	mov    WORD PTR [rax+0xd],dx
  64a776:	eb 15                                           	jmp    64a78d <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0xed>
  64a778:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  64a77c:	0f b7 40 0d                                     	movzx  eax,WORD PTR [rax+0xd]
  64a780:	89 c2                                           	mov    edx,eax
  64a782:	80 e2 5f                                        	and    dl,0x5f
  64a785:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  64a789:	66 89 50 0d                                     	mov    WORD PTR [rax+0xd],dx
  64a78d:	c9                                              	leave
  64a78e:	c3                                              	ret
