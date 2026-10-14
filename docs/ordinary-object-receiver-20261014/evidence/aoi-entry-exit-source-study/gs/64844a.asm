
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000064844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>:
  64844a:	55                                              	push   rbp
  64844b:	48 89 e5                                        	mov    rbp,rsp
  64844e:	53                                              	push   rbx
  64844f:	48 83 ec 58                                     	sub    rsp,0x58
  648453:	48 89 7d b8                                     	mov    QWORD PTR [rbp-0x48],rdi
  648457:	48 89 75 b0                                     	mov    QWORD PTR [rbp-0x50],rsi
  64845b:	48 89 55 a8                                     	mov    QWORD PTR [rbp-0x58],rdx
  64845f:	89 4d a4                                        	mov    DWORD PTR [rbp-0x5c],ecx
  648462:	44 89 45 a0                                     	mov    DWORD PTR [rbp-0x60],r8d
  648466:	48 83 7d b0 00                                  	cmp    QWORD PTR [rbp-0x50],0x0
  64846b:	0f 84 b8 01 00 00                               	je     648629 <_ZN11KResListSvrD1Ev@@Base+0x1e479>
  648471:	48 83 7d a8 00                                  	cmp    QWORD PTR [rbp-0x58],0x0
  648476:	0f 84 b0 01 00 00                               	je     64862c <_ZN11KResListSvrD1Ev@@Base+0x1e47c>
  64847c:	48 c7 45 d0 00 00 00 00                         	mov    QWORD PTR [rbp-0x30],0x0
  648484:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  648488:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  64848b:	48 83 c0 10                                     	add    rax,0x10
  64848f:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  648492:	48 8b 55 b0                                     	mov    rdx,QWORD PTR [rbp-0x50]
  648496:	48 89 d7                                        	mov    rdi,rdx
  648499:	ff d0                                           	call   rax
  64849b:	85 c0                                           	test   eax,eax
  64849d:	0f 95 c0                                        	setne  al
  6484a0:	84 c0                                           	test   al,al
  6484a2:	74 1e                                           	je     6484c2 <_ZN11KResListSvrD1Ev@@Base+0x1e312>
  6484a4:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  6484a8:	48 89 45 d0                                     	mov    QWORD PTR [rbp-0x30],rax
  6484ac:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  6484b0:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  6484b3:	89 45 d8                                        	mov    DWORD PTR [rbp-0x28],eax
  6484b6:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  6484ba:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  6484bd:	89 45 dc                                        	mov    DWORD PTR [rbp-0x24],eax
  6484c0:	eb 5e                                           	jmp    648520 <_ZN11KResListSvrD1Ev@@Base+0x1e370>
  6484c2:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  6484c6:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  6484c9:	48 83 c0 08                                     	add    rax,0x8
  6484cd:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  6484d0:	48 8b 55 b0                                     	mov    rdx,QWORD PTR [rbp-0x50]
  6484d4:	48 89 d7                                        	mov    rdi,rdx
  6484d7:	ff d0                                           	call   rax
  6484d9:	85 c0                                           	test   eax,eax
  6484db:	0f 95 c0                                        	setne  al
  6484de:	84 c0                                           	test   al,al
  6484e0:	0f 84 49 01 00 00                               	je     64862f <_ZN11KResListSvrD1Ev@@Base+0x1e47f>
  6484e6:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  6484ea:	8b 90 78 01 00 00                               	mov    edx,DWORD PTR [rax+0x178]
  6484f0:	48 8b 05 d1 5f 84 01                            	mov    rax,QWORD PTR [rip+0x1845fd1]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6484f7:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  6484fe:	89 d6                                           	mov    esi,edx
  648500:	48 89 c7                                        	mov    rdi,rax
  648503:	e8 26 2f e7 ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  648508:	48 89 45 d0                                     	mov    QWORD PTR [rbp-0x30],rax
  64850c:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  648510:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  648513:	89 45 d8                                        	mov    DWORD PTR [rbp-0x28],eax
  648516:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  64851a:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  64851d:	89 45 dc                                        	mov    DWORD PTR [rbp-0x24],eax
  648520:	83 7d dc 00                                     	cmp    DWORD PTR [rbp-0x24],0x0
  648524:	0f 88 08 01 00 00                               	js     648632 <_ZN11KResListSvrD1Ev@@Base+0x1e482>
  64852a:	48 8b 05 37 5a 84 01                            	mov    rax,QWORD PTR [rip+0x1845a37]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  648531:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  648534:	8b 45 d8                                        	mov    eax,DWORD PTR [rbp-0x28]
  648537:	48 98                                           	cdqe
  648539:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  648540:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  648544:	48 89 45 e0                                     	mov    QWORD PTR [rbp-0x20],rax
  648548:	8b 45 a0                                        	mov    eax,DWORD PTR [rbp-0x60]
  64854b:	89 45 cc                                        	mov    DWORD PTR [rbp-0x34],eax
  64854e:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  648552:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  648556:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  648559:	48 98                                           	cdqe
  64855b:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  648562:	48 8d 1c 02                                     	lea    rbx,[rdx+rax*1]
  648566:	48 8b 75 d0                                     	mov    rsi,QWORD PTR [rbp-0x30]
  64856a:	48 8d 4d cc                                     	lea    rcx,[rbp-0x34]
  64856e:	8b 55 a4                                        	mov    edx,DWORD PTR [rbp-0x5c]
  648571:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  648575:	49 89 f0                                        	mov    r8,rsi
  648578:	48 89 c6                                        	mov    rsi,rax
  64857b:	48 89 df                                        	mov    rdi,rbx
  64857e:	e8 f5 8e 08 00                                  	call   6d1478 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x716e>
  648583:	c7 45 ec 00 00 00 00                            	mov    DWORD PTR [rbp-0x14],0x0
  64858a:	e9 89 00 00 00                                  	jmp    648618 <_ZN11KResListSvrD1Ev@@Base+0x1e468>
  64858f:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  648593:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  648597:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  64859a:	48 98                                           	cdqe
  64859c:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  6485a3:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6485a7:	8b 55 ec                                        	mov    edx,DWORD PTR [rbp-0x14]
  6485aa:	48 63 d2                                        	movsxd rdx,edx
  6485ad:	48 83 c2 48                                     	add    rdx,0x48
  6485b1:	8b 44 90 08                                     	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6485b5:	85 c0                                           	test   eax,eax
  6485b7:	78 5a                                           	js     648613 <_ZN11KResListSvrD1Ev@@Base+0x1e463>
  6485b9:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  6485bd:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  6485c1:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  6485c5:	48 8b 48 18                                     	mov    rcx,QWORD PTR [rax+0x18]
  6485c9:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  6485cc:	48 98                                           	cdqe
  6485ce:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  6485d5:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  6485d9:	8b 4d ec                                        	mov    ecx,DWORD PTR [rbp-0x14]
  6485dc:	48 63 c9                                        	movsxd rcx,ecx
  6485df:	48 83 c1 48                                     	add    rcx,0x48
  6485e3:	8b 44 88 08                                     	mov    eax,DWORD PTR [rax+rcx*4+0x8]
  6485e7:	48 98                                           	cdqe
  6485e9:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  6485f0:	48 8d 1c 02                                     	lea    rbx,[rdx+rax*1]
  6485f4:	48 8b 75 d0                                     	mov    rsi,QWORD PTR [rbp-0x30]
  6485f8:	48 8d 4d cc                                     	lea    rcx,[rbp-0x34]
  6485fc:	8b 55 a4                                        	mov    edx,DWORD PTR [rbp-0x5c]
  6485ff:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  648603:	49 89 f0                                        	mov    r8,rsi
  648606:	48 89 c6                                        	mov    rsi,rax
  648609:	48 89 df                                        	mov    rdi,rbx
  64860c:	e8 67 8e 08 00                                  	call   6d1478 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x716e>
  648611:	eb 01                                           	jmp    648614 <_ZN11KResListSvrD1Ev@@Base+0x1e464>
  648613:	90                                              	nop
  648614:	83 45 ec 01                                     	add    DWORD PTR [rbp-0x14],0x1
  648618:	83 7d ec 07                                     	cmp    DWORD PTR [rbp-0x14],0x7
  64861c:	0f 9e c0                                        	setle  al
  64861f:	84 c0                                           	test   al,al
  648621:	0f 85 68 ff ff ff                               	jne    64858f <_ZN11KResListSvrD1Ev@@Base+0x1e3df>
  648627:	eb 0a                                           	jmp    648633 <_ZN11KResListSvrD1Ev@@Base+0x1e483>
  648629:	90                                              	nop
  64862a:	eb 07                                           	jmp    648633 <_ZN11KResListSvrD1Ev@@Base+0x1e483>
  64862c:	90                                              	nop
  64862d:	eb 04                                           	jmp    648633 <_ZN11KResListSvrD1Ev@@Base+0x1e483>
  64862f:	90                                              	nop
  648630:	eb 01                                           	jmp    648633 <_ZN11KResListSvrD1Ev@@Base+0x1e483>
  648632:	90                                              	nop
  648633:	48 83 c4 58                                     	add    rsp,0x58
  648637:	5b                                              	pop    rbx
  648638:	c9                                              	leave
  648639:	c3                                              	ret
