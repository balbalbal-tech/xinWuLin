
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000052f74e <_ZN15KPlayerEventManD1Ev@@Base+0x1f6f8>:
  52f74e:	55                                              	push   rbp
  52f74f:	48 89 e5                                        	mov    rbp,rsp
  52f752:	53                                              	push   rbx
  52f753:	48 83 ec 28                                     	sub    rsp,0x28
  52f757:	48 89 7d d8                                     	mov    QWORD PTR [rbp-0x28],rdi
  52f75b:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f75f:	48 8b 80 a0 01 00 00                            	mov    rax,QWORD PTR [rax+0x1a0]
  52f766:	8b 80 fc 02 00 00                               	mov    eax,DWORD PTR [rax+0x2fc]
  52f76c:	85 c0                                           	test   eax,eax
  52f76e:	0f 88 e7 01 00 00                               	js     52f95b <_ZN15KPlayerEventManD1Ev@@Base+0x1f905>
  52f774:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f778:	48 8b 80 a0 01 00 00                            	mov    rax,QWORD PTR [rax+0x1a0]
  52f77f:	8b 90 78 01 00 00                               	mov    edx,DWORD PTR [rax+0x178]
  52f785:	48 8b 05 3c ed 95 01                            	mov    rax,QWORD PTR [rip+0x195ed3c]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  52f78c:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  52f793:	89 d6                                           	mov    esi,edx
  52f795:	48 89 c7                                        	mov    rdi,rax
  52f798:	e8 91 bc f8 ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  52f79d:	48 89 45 e8                                     	mov    QWORD PTR [rbp-0x18],rax
  52f7a1:	48 83 7d e8 00                                  	cmp    QWORD PTR [rbp-0x18],0x0
  52f7a6:	0f 84 b0 01 00 00                               	je     52f95c <_ZN15KPlayerEventManD1Ev@@Base+0x1f906>
  52f7ac:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f7b0:	8b 90 a0 00 00 00                               	mov    edx,DWORD PTR [rax+0xa0]
  52f7b6:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f7ba:	48 63 d2                                        	movsxd rdx,edx
  52f7bd:	48 c1 e2 04                                     	shl    rdx,0x4
  52f7c1:	48 8b 04 02                                     	mov    rax,QWORD PTR [rdx+rax*1]
  52f7c5:	48 85 c0                                        	test   rax,rax
  52f7c8:	0f 84 b4 00 00 00                               	je     52f882 <_ZN15KPlayerEventManD1Ev@@Base+0x1f82c>
  52f7ce:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f7d2:	8b 90 a0 00 00 00                               	mov    edx,DWORD PTR [rax+0xa0]
  52f7d8:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f7dc:	48 63 d2                                        	movsxd rdx,edx
  52f7df:	48 c1 e2 04                                     	shl    rdx,0x4
  52f7e3:	48 8b 04 02                                     	mov    rax,QWORD PTR [rdx+rax*1]
  52f7e7:	83 e0 01                                        	and    eax,0x1
  52f7ea:	84 c0                                           	test   al,al
  52f7ec:	74 4c                                           	je     52f83a <_ZN15KPlayerEventManD1Ev@@Base+0x1f7e4>
  52f7ee:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f7f2:	8b 90 a0 00 00 00                               	mov    edx,DWORD PTR [rax+0xa0]
  52f7f8:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f7fc:	48 63 d2                                        	movsxd rdx,edx
  52f7ff:	48 c1 e2 04                                     	shl    rdx,0x4
  52f803:	48 01 d0                                        	add    rax,rdx
  52f806:	48 83 c0 08                                     	add    rax,0x8
  52f80a:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  52f80d:	48 03 45 d8                                     	add    rax,QWORD PTR [rbp-0x28]
  52f811:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  52f814:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f818:	8b 88 a0 00 00 00                               	mov    ecx,DWORD PTR [rax+0xa0]
  52f81e:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f822:	48 63 c9                                        	movsxd rcx,ecx
  52f825:	48 c1 e1 04                                     	shl    rcx,0x4
  52f829:	48 8b 04 01                                     	mov    rax,QWORD PTR [rcx+rax*1]
  52f82d:	48 83 e8 01                                     	sub    rax,0x1
  52f831:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  52f835:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  52f838:	eb 19                                           	jmp    52f853 <_ZN15KPlayerEventManD1Ev@@Base+0x1f7fd>
  52f83a:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f83e:	8b 90 a0 00 00 00                               	mov    edx,DWORD PTR [rax+0xa0]
  52f844:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f848:	48 63 d2                                        	movsxd rdx,edx
  52f84b:	48 c1 e2 04                                     	shl    rdx,0x4
  52f84f:	48 8b 04 02                                     	mov    rax,QWORD PTR [rdx+rax*1]
  52f853:	48 8b 55 d8                                     	mov    rdx,QWORD PTR [rbp-0x28]
  52f857:	8b 8a a0 00 00 00                               	mov    ecx,DWORD PTR [rdx+0xa0]
  52f85d:	48 8b 55 d8                                     	mov    rdx,QWORD PTR [rbp-0x28]
  52f861:	48 63 c9                                        	movsxd rcx,ecx
  52f864:	48 c1 e1 04                                     	shl    rcx,0x4
  52f868:	48 01 ca                                        	add    rdx,rcx
  52f86b:	48 83 c2 08                                     	add    rdx,0x8
  52f86f:	48 8b 12                                        	mov    rdx,QWORD PTR [rdx]
  52f872:	48 03 55 d8                                     	add    rdx,QWORD PTR [rbp-0x28]
  52f876:	48 8b 4d e8                                     	mov    rcx,QWORD PTR [rbp-0x18]
  52f87a:	48 89 ce                                        	mov    rsi,rcx
  52f87d:	48 89 d7                                        	mov    rdi,rdx
  52f880:	ff d0                                           	call   rax
  52f882:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f886:	8b 80 a0 00 00 00                               	mov    eax,DWORD PTR [rax+0xa0]
  52f88c:	8d 50 01                                        	lea    edx,[rax+0x1]
  52f88f:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f893:	89 90 a0 00 00 00                               	mov    DWORD PTR [rax+0xa0],edx
  52f899:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f89d:	8b 80 a0 00 00 00                               	mov    eax,DWORD PTR [rax+0xa0]
  52f8a3:	83 f8 09                                        	cmp    eax,0x9
  52f8a6:	7e 0e                                           	jle    52f8b6 <_ZN15KPlayerEventManD1Ev@@Base+0x1f860>
  52f8a8:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f8ac:	c7 80 a0 00 00 00 00 00 00 00                   	mov    DWORD PTR [rax+0xa0],0x0
  52f8b6:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f8ba:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  52f8c1:	84 c0                                           	test   al,al
  52f8c3:	7e 5d                                           	jle    52f922 <_ZN15KPlayerEventManD1Ev@@Base+0x1f8cc>
  52f8c5:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f8c9:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  52f8d0:	3c 05                                           	cmp    al,0x5
  52f8d2:	7f 4e                                           	jg     52f922 <_ZN15KPlayerEventManD1Ev@@Base+0x1f8cc>
  52f8d4:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f8d8:	8b 80 a0 00 00 00                               	mov    eax,DWORD PTR [rax+0xa0]
  52f8de:	83 f8 01                                        	cmp    eax,0x1
  52f8e1:	0f 94 c0                                        	sete   al
  52f8e4:	0f b6 c8                                        	movzx  ecx,al
  52f8e7:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f8eb:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  52f8f2:	0f be c0                                        	movsx  eax,al
  52f8f5:	48 8b 55 d8                                     	mov    rdx,QWORD PTR [rbp-0x28]
  52f8f9:	48 8d 9a a8 01 00 00                            	lea    rbx,[rdx+0x1a8]
  52f900:	48 8b 55 e8                                     	mov    rdx,QWORD PTR [rbp-0x18]
  52f904:	41 89 c8                                        	mov    r8d,ecx
  52f907:	48 89 d1                                        	mov    rcx,rdx
  52f90a:	89 c2                                           	mov    edx,eax
  52f90c:	48 89 de                                        	mov    rsi,rbx
  52f90f:	48 8b 05 d2 d0 95 01                            	mov    rax,QWORD PTR [rip+0x195d0d2]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  52f916:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  52f91d:	e8 40 c9 11 00                                  	call   64c262 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x1742>
  52f922:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f926:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  52f92d:	3c 05                                           	cmp    al,0x5
  52f92f:	7e 1d                                           	jle    52f94e <_ZN15KPlayerEventManD1Ev@@Base+0x1f8f8>
  52f931:	48 8d 15 48 df e3 00                            	lea    rdx,[rip+0xe3df48]        # 136d880 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0xa380>
  52f938:	48 8d 35 61 df e3 00                            	lea    rsi,[rip+0xe3df61]        # 136d8a0 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0xa3a0>
  52f93f:	bf 04 00 00 00                                  	mov    edi,0x4
  52f944:	b8 00 00 00 00                                  	mov    eax,0x0
  52f949:	e8 4e 09 a3 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  52f94e:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f952:	c6 80 bc 01 00 00 00                            	mov    BYTE PTR [rax+0x1bc],0x0
  52f959:	eb 01                                           	jmp    52f95c <_ZN15KPlayerEventManD1Ev@@Base+0x1f906>
  52f95b:	90                                              	nop
  52f95c:	48 83 c4 28                                     	add    rsp,0x28
  52f960:	5b                                              	pop    rbx
  52f961:	c9                                              	leave
  52f962:	c3                                              	ret
