
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000052f964 <_ZN15KPlayerEventManD1Ev@@Base+0x1f90e>:
  52f964:	55                                              	push   rbp
  52f965:	48 89 e5                                        	mov    rbp,rsp
  52f968:	53                                              	push   rbx
  52f969:	48 81 ec 98 00 00 00                            	sub    rsp,0x98
  52f970:	48 89 bd 68 ff ff ff                            	mov    QWORD PTR [rbp-0x98],rdi
  52f977:	48 89 b5 60 ff ff ff                            	mov    QWORD PTR [rbp-0xa0],rsi
  52f97e:	48 83 bd 60 ff ff ff 00                         	cmp    QWORD PTR [rbp-0xa0],0x0
  52f986:	0f 84 17 01 00 00                               	je     52faa3 <_ZN15KPlayerEventManD1Ev@@Base+0x1fa4d>
  52f98c:	48 8b 85 60 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xa0]
  52f993:	8b 80 fc 02 00 00                               	mov    eax,DWORD PTR [rax+0x2fc]
  52f999:	85 c0                                           	test   eax,eax
  52f99b:	0f 88 05 01 00 00                               	js     52faa6 <_ZN15KPlayerEventManD1Ev@@Base+0x1fa50>
  52f9a1:	48 8b 85 68 ff ff ff                            	mov    rax,QWORD PTR [rbp-0x98]
  52f9a8:	48 8b 80 a0 01 00 00                            	mov    rax,QWORD PTR [rax+0x1a0]
  52f9af:	8b 90 78 01 00 00                               	mov    edx,DWORD PTR [rax+0x178]
  52f9b5:	48 8b 05 0c eb 95 01                            	mov    rax,QWORD PTR [rip+0x195eb0c]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  52f9bc:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  52f9c3:	89 d6                                           	mov    esi,edx
  52f9c5:	48 89 c7                                        	mov    rdi,rax
  52f9c8:	e8 61 ba f8 ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  52f9cd:	48 89 45 d0                                     	mov    QWORD PTR [rbp-0x30],rax
  52f9d1:	48 83 7d d0 00                                  	cmp    QWORD PTR [rbp-0x30],0x0
  52f9d6:	0f 84 cb 00 00 00                               	je     52faa7 <_ZN15KPlayerEventManD1Ev@@Base+0x1fa51>
  52f9dc:	48 8d 85 70 ff ff ff                            	lea    rax,[rbp-0x90]
  52f9e3:	48 89 45 d8                                     	mov    QWORD PTR [rbp-0x28],rax
  52f9e7:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f9eb:	c6 00 34                                        	mov    BYTE PTR [rax],0x34
  52f9ee:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52f9f2:	c7 40 01 50 00 00 00                            	mov    DWORD PTR [rax+0x1],0x50
  52f9f9:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  52f9fd:	48 89 c7                                        	mov    rdi,rax
  52fa00:	e8 c5 a4 f8 ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  52fa05:	48 8b 55 d8                                     	mov    rdx,QWORD PTR [rbp-0x28]
  52fa09:	89 42 05                                        	mov    DWORD PTR [rdx+0x5],eax
  52fa0c:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52fa10:	48 83 c0 09                                     	add    rax,0x9
  52fa14:	48 89 45 e0                                     	mov    QWORD PTR [rbp-0x20],rax
  52fa18:	c7 45 ec 00 00 00 00                            	mov    DWORD PTR [rbp-0x14],0x0
  52fa1f:	eb 47                                           	jmp    52fa68 <_ZN15KPlayerEventManD1Ev@@Base+0x1fa12>
  52fa21:	8b 55 ec                                        	mov    edx,DWORD PTR [rbp-0x14]
  52fa24:	48 8b 05 5d df 95 01                            	mov    rax,QWORD PTR [rip+0x195df5d]        # 1e8d988 <_ZN16KPlayerSyncCheck13ms_eSyncTypesE@@Base-0x7bd8>
  52fa2b:	48 63 d2                                        	movsxd rdx,edx
  52fa2e:	8b 04 90                                        	mov    eax,DWORD PTR [rax+rdx*4]
  52fa31:	89 c2                                           	mov    edx,eax
  52fa33:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  52fa37:	66 89 10                                        	mov    WORD PTR [rax],dx
  52fa3a:	48 83 45 e0 02                                  	add    QWORD PTR [rbp-0x20],0x2
  52fa3f:	8b 55 ec                                        	mov    edx,DWORD PTR [rbp-0x14]
  52fa42:	48 8b 85 68 ff ff ff                            	mov    rax,QWORD PTR [rbp-0x98]
  52fa49:	48 63 d2                                        	movsxd rdx,edx
  52fa4c:	48 81 c2 b8 00 00 00                            	add    rdx,0xb8
  52fa53:	0f b7 54 50 0c                                  	movzx  edx,WORD PTR [rax+rdx*2+0xc]
  52fa58:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  52fa5c:	66 89 10                                        	mov    WORD PTR [rax],dx
  52fa5f:	48 83 45 e0 02                                  	add    QWORD PTR [rbp-0x20],0x2
  52fa64:	83 45 ec 01                                     	add    DWORD PTR [rbp-0x14],0x1
  52fa68:	83 7d ec 11                                     	cmp    DWORD PTR [rbp-0x14],0x11
  52fa6c:	0f 9e c0                                        	setle  al
  52fa6f:	84 c0                                           	test   al,al
  52fa71:	75 ae                                           	jne    52fa21 <_ZN15KPlayerEventManD1Ev@@Base+0x1f9cb>
  52fa73:	48 8b 05 4e ea 95 01                            	mov    rax,QWORD PTR [rip+0x195ea4e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  52fa7a:	48 8b 80 20 0b 13 00                            	mov    rax,QWORD PTR [rax+0x130b20]
  52fa81:	48 8b 95 60 ff ff ff                            	mov    rdx,QWORD PTR [rbp-0xa0]
  52fa88:	8b 8a fc 02 00 00                               	mov    ecx,DWORD PTR [rdx+0x2fc]
  52fa8e:	48 8d 9d 70 ff ff ff                            	lea    rbx,[rbp-0x90]
  52fa95:	ba 51 00 00 00                                  	mov    edx,0x51
  52fa9a:	48 89 de                                        	mov    rsi,rbx
  52fa9d:	89 cf                                           	mov    edi,ecx
  52fa9f:	ff d0                                           	call   rax
  52faa1:	eb 04                                           	jmp    52faa7 <_ZN15KPlayerEventManD1Ev@@Base+0x1fa51>
  52faa3:	90                                              	nop
  52faa4:	eb 01                                           	jmp    52faa7 <_ZN15KPlayerEventManD1Ev@@Base+0x1fa51>
  52faa6:	90                                              	nop
  52faa7:	48 81 c4 98 00 00 00                            	add    rsp,0x98
  52faae:	5b                                              	pop    rbx
  52faaf:	c9                                              	leave
  52fab0:	c3                                              	ret
