
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000532b2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1260>:
  532b2e:	55                                              	push   rbp
  532b2f:	48 89 e5                                        	mov    rbp,rsp
  532b32:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  532b36:	89 75 f4                                        	mov    DWORD PTR [rbp-0xc],esi
  532b39:	89 55 f0                                        	mov    DWORD PTR [rbp-0x10],edx
  532b3c:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532b40:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532b47:	3c 04                                           	cmp    al,0x4
  532b49:	7e 0a                                           	jle    532b55 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1287>
  532b4b:	b8 00 00 00 00                                  	mov    eax,0x0
  532b50:	e9 a9 02 00 00                                  	jmp    532dfe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1530>
  532b55:	8b 45 f4                                        	mov    eax,DWORD PTR [rbp-0xc]
  532b58:	83 e8 42                                        	sub    eax,0x42
  532b5b:	83 f8 48                                        	cmp    eax,0x48
  532b5e:	0f 87 22 02 00 00                               	ja     532d86 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x14b8>
  532b64:	89 c0                                           	mov    eax,eax
  532b66:	48 8d 14 85 00 00 00 00                         	lea    rdx,[rax*4+0x0]
  532b6e:	48 8d 05 1f af e3 00                            	lea    rax,[rip+0xe3af1f]        # 136da94 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0xa594>
  532b75:	8b 04 02                                        	mov    eax,DWORD PTR [rdx+rax*1]
  532b78:	48 63 d0                                        	movsxd rdx,eax
  532b7b:	48 8d 05 12 af e3 00                            	lea    rax,[rip+0xe3af12]        # 136da94 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0xa594>
  532b82:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  532b86:	ff e0                                           	jmp    rax
  532b88:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532b8b:	89 c2                                           	mov    edx,eax
  532b8d:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532b91:	66 89 90 06 01 00 00                            	mov    WORD PTR [rax+0x106],dx
  532b98:	e9 f0 01 00 00                                  	jmp    532d8d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x14bf>
  532b9d:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532ba0:	89 c2                                           	mov    edx,eax
  532ba2:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532ba6:	66 89 90 08 01 00 00                            	mov    WORD PTR [rax+0x108],dx
  532bad:	e9 db 01 00 00                                  	jmp    532d8d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x14bf>
  532bb2:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532bb6:	8b 55 f0                                        	mov    edx,DWORD PTR [rbp-0x10]
  532bb9:	89 90 0c 01 00 00                               	mov    DWORD PTR [rax+0x10c],edx
  532bbf:	e9 c9 01 00 00                                  	jmp    532d8d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x14bf>
  532bc4:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532bc8:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532bcf:	0f be c0                                        	movsx  eax,al
  532bd2:	ba 05 00 00 00                                  	mov    edx,0x5
  532bd7:	89 d1                                           	mov    ecx,edx
  532bd9:	29 c1                                           	sub    ecx,eax
  532bdb:	89 c8                                           	mov    eax,ecx
  532bdd:	83 f8 02                                        	cmp    eax,0x2
  532be0:	0f 8e 85 00 00 00                               	jle    532c6b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x139d>
  532be6:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532bea:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532bf1:	0f be c0                                        	movsx  eax,al
  532bf4:	8d 14 00                                        	lea    edx,[rax+rax*1]
  532bf7:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532bfb:	48 63 d2                                        	movsxd rdx,edx
  532bfe:	48 81 c2 d0 00 00 00                            	add    rdx,0xd0
  532c05:	66 c7 44 50 08 46 00                            	mov    WORD PTR [rax+rdx*2+0x8],0x46
  532c0c:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532c10:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532c17:	0f be c0                                        	movsx  eax,al
  532c1a:	01 c0                                           	add    eax,eax
  532c1c:	8d 48 01                                        	lea    ecx,[rax+0x1]
  532c1f:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532c22:	c1 e8 10                                        	shr    eax,0x10
  532c25:	89 c2                                           	mov    edx,eax
  532c27:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532c2b:	48 63 c9                                        	movsxd rcx,ecx
  532c2e:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  532c35:	66 89 54 48 08                                  	mov    WORD PTR [rax+rcx*2+0x8],dx
  532c3a:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532c3e:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532c45:	8d 50 01                                        	lea    edx,[rax+0x1]
  532c48:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532c4c:	88 90 bc 01 00 00                               	mov    BYTE PTR [rax+0x1bc],dl
  532c52:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532c56:	8b 55 f0                                        	mov    edx,DWORD PTR [rbp-0x10]
  532c59:	89 90 14 01 00 00                               	mov    DWORD PTR [rax+0x114],edx
  532c5f:	81 65 f0 ff ff 00 00                            	and    DWORD PTR [rbp-0x10],0xffff
  532c66:	e9 22 01 00 00                                  	jmp    532d8d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x14bf>
  532c6b:	b8 00 00 00 00                                  	mov    eax,0x0
  532c70:	e9 89 01 00 00                                  	jmp    532dfe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1530>
  532c75:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532c78:	89 c2                                           	mov    edx,eax
  532c7a:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532c7e:	66 89 90 10 01 00 00                            	mov    WORD PTR [rax+0x110],dx
  532c85:	e9 03 01 00 00                                  	jmp    532d8d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x14bf>
  532c8a:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532c8d:	89 c2                                           	mov    edx,eax
  532c8f:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532c93:	66 89 90 18 01 00 00                            	mov    WORD PTR [rax+0x118],dx
  532c9a:	e9 ee 00 00 00                                  	jmp    532d8d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x14bf>
  532c9f:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532ca2:	89 c2                                           	mov    edx,eax
  532ca4:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532ca8:	66 89 90 1a 01 00 00                            	mov    WORD PTR [rax+0x11a],dx
  532caf:	e9 d9 00 00 00                                  	jmp    532d8d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x14bf>
  532cb4:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532cb7:	89 c2                                           	mov    edx,eax
  532cb9:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532cbd:	66 89 90 1c 01 00 00                            	mov    WORD PTR [rax+0x11c],dx
  532cc4:	e9 c4 00 00 00                                  	jmp    532d8d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x14bf>
  532cc9:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532ccc:	89 c2                                           	mov    edx,eax
  532cce:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532cd2:	66 89 90 1e 01 00 00                            	mov    WORD PTR [rax+0x11e],dx
  532cd9:	e9 af 00 00 00                                  	jmp    532d8d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x14bf>
  532cde:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532ce1:	89 c2                                           	mov    edx,eax
  532ce3:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532ce7:	66 89 90 20 01 00 00                            	mov    WORD PTR [rax+0x120],dx
  532cee:	e9 9a 00 00 00                                  	jmp    532d8d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x14bf>
  532cf3:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532cf6:	89 c2                                           	mov    edx,eax
  532cf8:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532cfc:	66 89 90 22 01 00 00                            	mov    WORD PTR [rax+0x122],dx
  532d03:	e9 85 00 00 00                                  	jmp    532d8d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x14bf>
  532d08:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532d0b:	89 c2                                           	mov    edx,eax
  532d0d:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532d11:	66 89 90 24 01 00 00                            	mov    WORD PTR [rax+0x124],dx
  532d18:	eb 73                                           	jmp    532d8d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x14bf>
  532d1a:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532d1d:	89 c2                                           	mov    edx,eax
  532d1f:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532d23:	66 89 90 26 01 00 00                            	mov    WORD PTR [rax+0x126],dx
  532d2a:	eb 61                                           	jmp    532d8d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x14bf>
  532d2c:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532d2f:	89 c2                                           	mov    edx,eax
  532d31:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532d35:	66 89 90 2c 01 00 00                            	mov    WORD PTR [rax+0x12c],dx
  532d3c:	eb 4f                                           	jmp    532d8d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x14bf>
  532d3e:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532d41:	89 c2                                           	mov    edx,eax
  532d43:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532d47:	66 89 90 2e 01 00 00                            	mov    WORD PTR [rax+0x12e],dx
  532d4e:	eb 3d                                           	jmp    532d8d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x14bf>
  532d50:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532d53:	89 c2                                           	mov    edx,eax
  532d55:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532d59:	66 89 90 30 01 00 00                            	mov    WORD PTR [rax+0x130],dx
  532d60:	eb 2b                                           	jmp    532d8d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x14bf>
  532d62:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532d65:	89 c2                                           	mov    edx,eax
  532d67:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532d6b:	66 89 90 28 01 00 00                            	mov    WORD PTR [rax+0x128],dx
  532d72:	eb 19                                           	jmp    532d8d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x14bf>
  532d74:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532d77:	89 c2                                           	mov    edx,eax
  532d79:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532d7d:	66 89 90 2a 01 00 00                            	mov    WORD PTR [rax+0x12a],dx
  532d84:	eb 07                                           	jmp    532d8d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x14bf>
  532d86:	b8 00 00 00 00                                  	mov    eax,0x0
  532d8b:	eb 71                                           	jmp    532dfe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1530>
  532d8d:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532d91:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532d98:	0f be c0                                        	movsx  eax,al
  532d9b:	8d 0c 00                                        	lea    ecx,[rax+rax*1]
  532d9e:	8b 45 f4                                        	mov    eax,DWORD PTR [rbp-0xc]
  532da1:	89 c2                                           	mov    edx,eax
  532da3:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532da7:	48 63 c9                                        	movsxd rcx,ecx
  532daa:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  532db1:	66 89 54 48 08                                  	mov    WORD PTR [rax+rcx*2+0x8],dx
  532db6:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532dba:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532dc1:	0f be c0                                        	movsx  eax,al
  532dc4:	01 c0                                           	add    eax,eax
  532dc6:	8d 48 01                                        	lea    ecx,[rax+0x1]
  532dc9:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532dcc:	89 c2                                           	mov    edx,eax
  532dce:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532dd2:	48 63 c9                                        	movsxd rcx,ecx
  532dd5:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  532ddc:	66 89 54 48 08                                  	mov    WORD PTR [rax+rcx*2+0x8],dx
  532de1:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532de5:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532dec:	8d 50 01                                        	lea    edx,[rax+0x1]
  532def:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532df3:	88 90 bc 01 00 00                               	mov    BYTE PTR [rax+0x1bc],dl
  532df9:	b8 01 00 00 00                                  	mov    eax,0x1
  532dfe:	c9                                              	leave
  532dff:	c3                                              	ret
