
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000053284a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xf7c>:
  53284a:	55                                              	push   rbp
  53284b:	48 89 e5                                        	mov    rbp,rsp
  53284e:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  532852:	89 75 f4                                        	mov    DWORD PTR [rbp-0xc],esi
  532855:	89 55 f0                                        	mov    DWORD PTR [rbp-0x10],edx
  532858:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53285c:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532863:	3c 04                                           	cmp    al,0x4
  532865:	7e 0a                                           	jle    532871 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xfa3>
  532867:	b8 00 00 00 00                                  	mov    eax,0x0
  53286c:	e9 3e 01 00 00                                  	jmp    5329af <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x10e1>
  532871:	8b 45 f4                                        	mov    eax,DWORD PTR [rbp-0xc]
  532874:	83 e8 2f                                        	sub    eax,0x2f
  532877:	83 f8 0c                                        	cmp    eax,0xc
  53287a:	0f 87 b7 00 00 00                               	ja     532937 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1069>
  532880:	89 c0                                           	mov    eax,eax
  532882:	48 8d 14 85 00 00 00 00                         	lea    rdx,[rax*4+0x0]
  53288a:	48 8d 05 5f b1 e3 00                            	lea    rax,[rip+0xe3b15f]        # 136d9f0 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0xa4f0>
  532891:	8b 04 02                                        	mov    eax,DWORD PTR [rdx+rax*1]
  532894:	48 63 d0                                        	movsxd rdx,eax
  532897:	48 8d 05 52 b1 e3 00                            	lea    rax,[rip+0xe3b152]        # 136d9f0 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0xa4f0>
  53289e:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  5328a2:	ff e0                                           	jmp    rax
  5328a4:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  5328a7:	89 c2                                           	mov    edx,eax
  5328a9:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5328ad:	66 89 90 e4 00 00 00                            	mov    WORD PTR [rax+0xe4],dx
  5328b4:	e9 85 00 00 00                                  	jmp    53293e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1070>
  5328b9:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  5328bc:	89 c2                                           	mov    edx,eax
  5328be:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5328c2:	66 89 90 e6 00 00 00                            	mov    WORD PTR [rax+0xe6],dx
  5328c9:	eb 73                                           	jmp    53293e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1070>
  5328cb:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  5328ce:	89 c2                                           	mov    edx,eax
  5328d0:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5328d4:	66 89 90 e8 00 00 00                            	mov    WORD PTR [rax+0xe8],dx
  5328db:	eb 61                                           	jmp    53293e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1070>
  5328dd:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  5328e0:	89 c2                                           	mov    edx,eax
  5328e2:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5328e6:	66 89 90 ea 00 00 00                            	mov    WORD PTR [rax+0xea],dx
  5328ed:	eb 4f                                           	jmp    53293e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1070>
  5328ef:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  5328f2:	89 c2                                           	mov    edx,eax
  5328f4:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5328f8:	66 89 90 ec 00 00 00                            	mov    WORD PTR [rax+0xec],dx
  5328ff:	eb 3d                                           	jmp    53293e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1070>
  532901:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532904:	89 c2                                           	mov    edx,eax
  532906:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53290a:	66 89 90 ee 00 00 00                            	mov    WORD PTR [rax+0xee],dx
  532911:	eb 2b                                           	jmp    53293e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1070>
  532913:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532916:	89 c2                                           	mov    edx,eax
  532918:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53291c:	66 89 90 f0 00 00 00                            	mov    WORD PTR [rax+0xf0],dx
  532923:	eb 19                                           	jmp    53293e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1070>
  532925:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532928:	89 c2                                           	mov    edx,eax
  53292a:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53292e:	66 89 90 f2 00 00 00                            	mov    WORD PTR [rax+0xf2],dx
  532935:	eb 07                                           	jmp    53293e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1070>
  532937:	b8 00 00 00 00                                  	mov    eax,0x0
  53293c:	eb 71                                           	jmp    5329af <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x10e1>
  53293e:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532942:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532949:	0f be c0                                        	movsx  eax,al
  53294c:	8d 0c 00                                        	lea    ecx,[rax+rax*1]
  53294f:	8b 45 f4                                        	mov    eax,DWORD PTR [rbp-0xc]
  532952:	89 c2                                           	mov    edx,eax
  532954:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532958:	48 63 c9                                        	movsxd rcx,ecx
  53295b:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  532962:	66 89 54 48 08                                  	mov    WORD PTR [rax+rcx*2+0x8],dx
  532967:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53296b:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532972:	0f be c0                                        	movsx  eax,al
  532975:	01 c0                                           	add    eax,eax
  532977:	8d 48 01                                        	lea    ecx,[rax+0x1]
  53297a:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  53297d:	89 c2                                           	mov    edx,eax
  53297f:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532983:	48 63 c9                                        	movsxd rcx,ecx
  532986:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  53298d:	66 89 54 48 08                                  	mov    WORD PTR [rax+rcx*2+0x8],dx
  532992:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532996:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  53299d:	8d 50 01                                        	lea    edx,[rax+0x1]
  5329a0:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5329a4:	88 90 bc 01 00 00                               	mov    BYTE PTR [rax+0x1bc],dl
  5329aa:	b8 01 00 00 00                                  	mov    eax,0x1
  5329af:	c9                                              	leave
  5329b0:	c3                                              	ret
  5329b1:	90                                              	nop
