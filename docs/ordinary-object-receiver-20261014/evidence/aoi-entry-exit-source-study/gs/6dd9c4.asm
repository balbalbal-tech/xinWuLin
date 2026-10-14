
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006dd9c4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x136ba>:
  6dd9c4:	55                                              	push   rbp
  6dd9c5:	48 89 e5                                        	mov    rbp,rsp
  6dd9c8:	48 83 ec 20                                     	sub    rsp,0x20
  6dd9cc:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  6dd9d0:	89 75 e4                                        	mov    DWORD PTR [rbp-0x1c],esi
  6dd9d3:	89 55 e0                                        	mov    DWORD PTR [rbp-0x20],edx
  6dd9d6:	83 7d e4 00                                     	cmp    DWORD PTR [rbp-0x1c],0x0
  6dd9da:	78 0c                                           	js     6dd9e8 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x136de>
  6dd9dc:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6dd9e0:	8b 40 28                                        	mov    eax,DWORD PTR [rax+0x28]
  6dd9e3:	3b 45 e4                                        	cmp    eax,DWORD PTR [rbp-0x1c]
  6dd9e6:	7f 1e                                           	jg     6dda06 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x136fc>
  6dd9e8:	8b 55 e0                                        	mov    edx,DWORD PTR [rbp-0x20]
  6dd9eb:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  6dd9ee:	89 c6                                           	mov    esi,eax
  6dd9f0:	48 8d 3d 9a 22 cf 00                            	lea    rdi,[rip+0xcf229a]        # 13cfc91 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xe031>
  6dd9f7:	b8 00 00 00 00                                  	mov    eax,0x0
  6dd9fc:	e8 67 d4 d6 ff                                  	call   44ae68 <printf@plt>
  6dda01:	e9 f8 00 00 00                                  	jmp    6ddafe <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x137f4>
  6dda06:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6dda0a:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  6dda0e:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  6dda11:	48 98                                           	cdqe
  6dda13:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  6dda1a:	48 01 c2                                        	add    rdx,rax
  6dda1d:	8b 45 e0                                        	mov    eax,DWORD PTR [rbp-0x20]
  6dda20:	89 c6                                           	mov    esi,eax
  6dda22:	48 89 d7                                        	mov    rdi,rdx
  6dda25:	e8 2e 34 ff ff                                  	call   6d0e58 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6b4e>
  6dda2a:	85 c0                                           	test   eax,eax
  6dda2c:	0f 95 c0                                        	setne  al
  6dda2f:	84 c0                                           	test   al,al
  6dda31:	0f 84 ae 00 00 00                               	je     6ddae5 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x137db>
  6dda37:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6dda3b:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  6dda3f:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  6dda42:	48 98                                           	cdqe
  6dda44:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  6dda4b:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6dda4f:	48 89 c7                                        	mov    rdi,rax
  6dda52:	e8 c9 93 ef ff                                  	call   5d6e20 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5552>
  6dda57:	c7 45 f8 00 00 00 00                            	mov    DWORD PTR [rbp-0x8],0x0
  6dda5e:	eb 56                                           	jmp    6ddab6 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x137ac>
  6dda60:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6dda64:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  6dda68:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  6dda6b:	48 98                                           	cdqe
  6dda6d:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  6dda74:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6dda78:	8b 55 f8                                        	mov    edx,DWORD PTR [rbp-0x8]
  6dda7b:	48 63 d2                                        	movsxd rdx,edx
  6dda7e:	48 83 c2 48                                     	add    rdx,0x48
  6dda82:	8b 44 90 08                                     	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6dda86:	89 45 fc                                        	mov    DWORD PTR [rbp-0x4],eax
  6dda89:	83 7d fc ff                                     	cmp    DWORD PTR [rbp-0x4],0xffffffff
  6dda8d:	74 22                                           	je     6ddab1 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x137a7>
  6dda8f:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6dda93:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  6dda97:	8b 45 fc                                        	mov    eax,DWORD PTR [rbp-0x4]
  6dda9a:	48 98                                           	cdqe
  6dda9c:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  6ddaa3:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6ddaa7:	48 89 c7                                        	mov    rdi,rax
  6ddaaa:	e8 71 93 ef ff                                  	call   5d6e20 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5552>
  6ddaaf:	eb 01                                           	jmp    6ddab2 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x137a8>
  6ddab1:	90                                              	nop
  6ddab2:	83 45 f8 01                                     	add    DWORD PTR [rbp-0x8],0x1
  6ddab6:	83 7d f8 07                                     	cmp    DWORD PTR [rbp-0x8],0x7
  6ddaba:	0f 9e c0                                        	setle  al
  6ddabd:	84 c0                                           	test   al,al
  6ddabf:	75 9f                                           	jne    6dda60 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x13756>
  6ddac1:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6ddac5:	8b 80 bc 0a 00 00                               	mov    eax,DWORD PTR [rax+0xabc]
  6ddacb:	85 c0                                           	test   eax,eax
  6ddacd:	7e 2f                                           	jle    6ddafe <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x137f4>
  6ddacf:	48 8b 05 f2 09 7b 01                            	mov    rax,QWORD PTR [rip+0x17b09f2]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ddad6:	8b 50 24                                        	mov    edx,DWORD PTR [rax+0x24]
  6ddad9:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6ddadd:	89 90 bc 0a 00 00                               	mov    DWORD PTR [rax+0xabc],edx
  6ddae3:	eb 19                                           	jmp    6ddafe <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x137f4>
  6ddae5:	8b 55 e0                                        	mov    edx,DWORD PTR [rbp-0x20]
  6ddae8:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  6ddaeb:	89 c6                                           	mov    esi,eax
  6ddaed:	48 8d 3d 9d 21 cf 00                            	lea    rdi,[rip+0xcf219d]        # 13cfc91 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xe031>
  6ddaf4:	b8 00 00 00 00                                  	mov    eax,0x0
  6ddaf9:	e8 6a d3 d6 ff                                  	call   44ae68 <printf@plt>
  6ddafe:	c9                                              	leave
  6ddaff:	c3                                              	ret
