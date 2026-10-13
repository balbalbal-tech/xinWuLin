
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005329b2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x10e4>:
  5329b2:	55                                              	push   rbp
  5329b3:	48 89 e5                                        	mov    rbp,rsp
  5329b6:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  5329ba:	89 75 f4                                        	mov    DWORD PTR [rbp-0xc],esi
  5329bd:	89 55 f0                                        	mov    DWORD PTR [rbp-0x10],edx
  5329c0:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5329c4:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  5329cb:	3c 04                                           	cmp    al,0x4
  5329cd:	7e 0a                                           	jle    5329d9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x110b>
  5329cf:	b8 00 00 00 00                                  	mov    eax,0x0
  5329d4:	e9 53 01 00 00                                  	jmp    532b2c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x125e>
  5329d9:	8b 45 f4                                        	mov    eax,DWORD PTR [rbp-0xc]
  5329dc:	83 e8 34                                        	sub    eax,0x34
  5329df:	83 f8 1b                                        	cmp    eax,0x1b
  5329e2:	0f 87 cc 00 00 00                               	ja     532ab4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x11e6>
  5329e8:	89 c0                                           	mov    eax,eax
  5329ea:	48 8d 14 85 00 00 00 00                         	lea    rdx,[rax*4+0x0]
  5329f2:	48 8d 05 2b b0 e3 00                            	lea    rax,[rip+0xe3b02b]        # 136da24 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0xa524>
  5329f9:	8b 04 02                                        	mov    eax,DWORD PTR [rdx+rax*1]
  5329fc:	48 63 d0                                        	movsxd rdx,eax
  5329ff:	48 8d 05 1e b0 e3 00                            	lea    rax,[rip+0xe3b01e]        # 136da24 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0xa524>
  532a06:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  532a0a:	ff e0                                           	jmp    rax
  532a0c:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532a0f:	89 c2                                           	mov    edx,eax
  532a11:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532a15:	66 89 90 f4 00 00 00                            	mov    WORD PTR [rax+0xf4],dx
  532a1c:	e9 9a 00 00 00                                  	jmp    532abb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x11ed>
  532a21:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532a24:	89 c2                                           	mov    edx,eax
  532a26:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532a2a:	66 89 90 f6 00 00 00                            	mov    WORD PTR [rax+0xf6],dx
  532a31:	e9 85 00 00 00                                  	jmp    532abb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x11ed>
  532a36:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532a39:	89 c2                                           	mov    edx,eax
  532a3b:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532a3f:	66 89 90 f8 00 00 00                            	mov    WORD PTR [rax+0xf8],dx
  532a46:	eb 73                                           	jmp    532abb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x11ed>
  532a48:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532a4b:	89 c2                                           	mov    edx,eax
  532a4d:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532a51:	66 89 90 fa 00 00 00                            	mov    WORD PTR [rax+0xfa],dx
  532a58:	eb 61                                           	jmp    532abb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x11ed>
  532a5a:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532a5d:	89 c2                                           	mov    edx,eax
  532a5f:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532a63:	66 89 90 fc 00 00 00                            	mov    WORD PTR [rax+0xfc],dx
  532a6a:	eb 4f                                           	jmp    532abb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x11ed>
  532a6c:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532a6f:	89 c2                                           	mov    edx,eax
  532a71:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532a75:	66 89 90 fe 00 00 00                            	mov    WORD PTR [rax+0xfe],dx
  532a7c:	eb 3d                                           	jmp    532abb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x11ed>
  532a7e:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532a81:	89 c2                                           	mov    edx,eax
  532a83:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532a87:	66 89 90 00 01 00 00                            	mov    WORD PTR [rax+0x100],dx
  532a8e:	eb 2b                                           	jmp    532abb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x11ed>
  532a90:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532a93:	89 c2                                           	mov    edx,eax
  532a95:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532a99:	66 89 90 02 01 00 00                            	mov    WORD PTR [rax+0x102],dx
  532aa0:	eb 19                                           	jmp    532abb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x11ed>
  532aa2:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532aa5:	89 c2                                           	mov    edx,eax
  532aa7:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532aab:	66 89 90 04 01 00 00                            	mov    WORD PTR [rax+0x104],dx
  532ab2:	eb 07                                           	jmp    532abb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x11ed>
  532ab4:	b8 00 00 00 00                                  	mov    eax,0x0
  532ab9:	eb 71                                           	jmp    532b2c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x125e>
  532abb:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532abf:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532ac6:	0f be c0                                        	movsx  eax,al
  532ac9:	8d 0c 00                                        	lea    ecx,[rax+rax*1]
  532acc:	8b 45 f4                                        	mov    eax,DWORD PTR [rbp-0xc]
  532acf:	89 c2                                           	mov    edx,eax
  532ad1:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532ad5:	48 63 c9                                        	movsxd rcx,ecx
  532ad8:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  532adf:	66 89 54 48 08                                  	mov    WORD PTR [rax+rcx*2+0x8],dx
  532ae4:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532ae8:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532aef:	0f be c0                                        	movsx  eax,al
  532af2:	01 c0                                           	add    eax,eax
  532af4:	8d 48 01                                        	lea    ecx,[rax+0x1]
  532af7:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532afa:	89 c2                                           	mov    edx,eax
  532afc:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532b00:	48 63 c9                                        	movsxd rcx,ecx
  532b03:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  532b0a:	66 89 54 48 08                                  	mov    WORD PTR [rax+rcx*2+0x8],dx
  532b0f:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532b13:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532b1a:	8d 50 01                                        	lea    edx,[rax+0x1]
  532b1d:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532b21:	88 90 bc 01 00 00                               	mov    BYTE PTR [rax+0x1bc],dl
  532b27:	b8 01 00 00 00                                  	mov    eax,0x1
  532b2c:	c9                                              	leave
  532b2d:	c3                                              	ret
