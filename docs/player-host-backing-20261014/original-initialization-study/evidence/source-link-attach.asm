
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006487b8 <_ZN11KResListSvrD1Ev@@Base+0x1e608>:
  6487b8:	55                                              	push   rbp
  6487b9:	48 89 e5                                        	mov    rbp,rsp
  6487bc:	48 83 ec 50                                     	sub    rsp,0x50
  6487c0:	48 89 7d d8                                     	mov    QWORD PTR [rbp-0x28],rdi
  6487c4:	89 75 d4                                        	mov    DWORD PTR [rbp-0x2c],esi
  6487c7:	48 89 c8                                        	mov    rax,rcx
  6487ca:	44 89 45 bc                                     	mov    DWORD PTR [rbp-0x44],r8d
  6487ce:	48 89 55 c0                                     	mov    QWORD PTR [rbp-0x40],rdx
  6487d2:	48 89 45 c8                                     	mov    QWORD PTR [rbp-0x38],rax
  6487d6:	81 7d d4 07 07 00 00                            	cmp    DWORD PTR [rbp-0x2c],0x707
  6487dd:	76 0a                                           	jbe    6487e9 <_ZN11KResListSvrD1Ev@@Base+0x1e639>
  6487df:	b8 00 00 00 00                                  	mov    eax,0x0
  6487e4:	e9 e5 00 00 00                                  	jmp    6488ce <_ZN11KResListSvrD1Ev@@Base+0x1e71e>
  6487e9:	48 8b 05 d8 5c 84 01                            	mov    rax,QWORD PTR [rip+0x1845cd8]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6487f0:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  6487f7:	48 8d 55 f0                                     	lea    rdx,[rbp-0x10]
  6487fb:	48 89 d6                                        	mov    rsi,rdx
  6487fe:	48 89 c7                                        	mov    rdi,rax
  648801:	e8 7c 09 01 00                                  	call   659182 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0xe662>
  648806:	89 45 fc                                        	mov    DWORD PTR [rbp-0x4],eax
  648809:	e9 ac 00 00 00                                  	jmp    6488ba <_ZN11KResListSvrD1Ev@@Base+0x1e70a>
  64880e:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  648812:	8b 80 fc 02 00 00                               	mov    eax,DWORD PTR [rax+0x2fc]
  648818:	83 f8 ff                                        	cmp    eax,0xffffffff
  64881b:	75 7b                                           	jne    648898 <_ZN11KResListSvrD1Ev@@Base+0x1e6e8>
  64881d:	48 8d 45 e0                                     	lea    rax,[rbp-0x20]
  648821:	ba 10 00 00 00                                  	mov    edx,0x10
  648826:	be 00 00 00 00                                  	mov    esi,0x0
  64882b:	48 89 c7                                        	mov    rdi,rax
  64882e:	e8 35 2a e0 ff                                  	call   44b268 <memset@plt>
  648833:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  648837:	48 8d 88 88 01 00 00                            	lea    rcx,[rax+0x188]
  64883e:	48 8d 45 e0                                     	lea    rax,[rbp-0x20]
  648842:	ba 10 00 00 00                                  	mov    edx,0x10
  648847:	48 89 c6                                        	mov    rsi,rax
  64884a:	48 89 cf                                        	mov    rdi,rcx
  64884d:	e8 46 38 e0 ff                                  	call   44c098 <memcmp@plt>
  648852:	85 c0                                           	test   eax,eax
  648854:	74 42                                           	je     648898 <_ZN11KResListSvrD1Ev@@Base+0x1e6e8>
  648856:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  64885a:	48 8d 88 88 01 00 00                            	lea    rcx,[rax+0x188]
  648861:	48 8d 45 c0                                     	lea    rax,[rbp-0x40]
  648865:	ba 10 00 00 00                                  	mov    edx,0x10
  64886a:	48 89 c6                                        	mov    rsi,rax
  64886d:	48 89 cf                                        	mov    rdi,rcx
  648870:	e8 23 38 e0 ff                                  	call   44c098 <memcmp@plt>
  648875:	85 c0                                           	test   eax,eax
  648877:	75 1f                                           	jne    648898 <_ZN11KResListSvrD1Ev@@Base+0x1e6e8>
  648879:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  64887d:	8b 55 d4                                        	mov    edx,DWORD PTR [rbp-0x2c]
  648880:	89 90 fc 02 00 00                               	mov    DWORD PTR [rax+0x2fc],edx
  648886:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  64888a:	8b 55 bc                                        	mov    edx,DWORD PTR [rbp-0x44]
  64888d:	89 90 04 03 00 00                               	mov    DWORD PTR [rax+0x304],edx
  648893:	8b 45 fc                                        	mov    eax,DWORD PTR [rbp-0x4]
  648896:	eb 36                                           	jmp    6488ce <_ZN11KResListSvrD1Ev@@Base+0x1e71e>
  648898:	48 8b 05 29 5c 84 01                            	mov    rax,QWORD PTR [rip+0x1845c29]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64889f:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  6488a6:	48 8d 55 f0                                     	lea    rdx,[rbp-0x10]
  6488aa:	8b 4d fc                                        	mov    ecx,DWORD PTR [rbp-0x4]
  6488ad:	89 ce                                           	mov    esi,ecx
  6488af:	48 89 c7                                        	mov    rdi,rax
  6488b2:	e8 2d 09 01 00                                  	call   6591e4 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0xe6c4>
  6488b7:	89 45 fc                                        	mov    DWORD PTR [rbp-0x4],eax
  6488ba:	83 7d fc 00                                     	cmp    DWORD PTR [rbp-0x4],0x0
  6488be:	0f 95 c0                                        	setne  al
  6488c1:	84 c0                                           	test   al,al
  6488c3:	0f 85 45 ff ff ff                               	jne    64880e <_ZN11KResListSvrD1Ev@@Base+0x1e65e>
  6488c9:	b8 00 00 00 00                                  	mov    eax,0x0
  6488ce:	c9                                              	leave
  6488cf:	c3                                              	ret
