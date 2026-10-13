
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000532e00 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1532>:
  532e00:	55                                              	push   rbp
  532e01:	48 89 e5                                        	mov    rbp,rsp
  532e04:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  532e08:	89 75 f4                                        	mov    DWORD PTR [rbp-0xc],esi
  532e0b:	89 55 f0                                        	mov    DWORD PTR [rbp-0x10],edx
  532e0e:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532e12:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532e19:	3c 04                                           	cmp    al,0x4
  532e1b:	7e 0a                                           	jle    532e27 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1559>
  532e1d:	b8 00 00 00 00                                  	mov    eax,0x0
  532e22:	e9 88 02 00 00                                  	jmp    5330af <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x17e1>
  532e27:	8b 45 f4                                        	mov    eax,DWORD PTR [rbp-0xc]
  532e2a:	83 e8 1c                                        	sub    eax,0x1c
  532e2d:	83 f8 54                                        	cmp    eax,0x54
  532e30:	0f 87 01 02 00 00                               	ja     533037 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1769>
  532e36:	89 c0                                           	mov    eax,eax
  532e38:	48 8d 14 85 00 00 00 00                         	lea    rdx,[rax*4+0x0]
  532e40:	48 8d 05 71 ad e3 00                            	lea    rax,[rip+0xe3ad71]        # 136dbb8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0xa6b8>
  532e47:	8b 04 02                                        	mov    eax,DWORD PTR [rdx+rax*1]
  532e4a:	48 63 d0                                        	movsxd rdx,eax
  532e4d:	48 8d 05 64 ad e3 00                            	lea    rax,[rip+0xe3ad64]        # 136dbb8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0xa6b8>
  532e54:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  532e58:	ff e0                                           	jmp    rax
  532e5a:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532e5e:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532e65:	0f be c0                                        	movsx  eax,al
  532e68:	ba 05 00 00 00                                  	mov    edx,0x5
  532e6d:	89 d1                                           	mov    ecx,edx
  532e6f:	29 c1                                           	sub    ecx,eax
  532e71:	89 c8                                           	mov    eax,ecx
  532e73:	83 f8 02                                        	cmp    eax,0x2
  532e76:	0f 8e 85 00 00 00                               	jle    532f01 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1633>
  532e7c:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532e80:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532e87:	0f be c0                                        	movsx  eax,al
  532e8a:	8d 14 00                                        	lea    edx,[rax+rax*1]
  532e8d:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532e91:	48 63 d2                                        	movsxd rdx,edx
  532e94:	48 81 c2 d0 00 00 00                            	add    rdx,0xd0
  532e9b:	66 c7 44 50 08 1d 00                            	mov    WORD PTR [rax+rdx*2+0x8],0x1d
  532ea2:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532ea6:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532ead:	0f be c0                                        	movsx  eax,al
  532eb0:	01 c0                                           	add    eax,eax
  532eb2:	8d 48 01                                        	lea    ecx,[rax+0x1]
  532eb5:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532eb8:	c1 e8 10                                        	shr    eax,0x10
  532ebb:	89 c2                                           	mov    edx,eax
  532ebd:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532ec1:	48 63 c9                                        	movsxd rcx,ecx
  532ec4:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  532ecb:	66 89 54 48 08                                  	mov    WORD PTR [rax+rcx*2+0x8],dx
  532ed0:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532ed4:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532edb:	8d 50 01                                        	lea    edx,[rax+0x1]
  532ede:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532ee2:	88 90 bc 01 00 00                               	mov    BYTE PTR [rax+0x1bc],dl
  532ee8:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532eec:	8b 55 f0                                        	mov    edx,DWORD PTR [rbp-0x10]
  532eef:	89 90 34 01 00 00                               	mov    DWORD PTR [rax+0x134],edx
  532ef5:	81 65 f0 ff ff 00 00                            	and    DWORD PTR [rbp-0x10],0xffff
  532efc:	e9 3d 01 00 00                                  	jmp    53303e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1770>
  532f01:	b8 00 00 00 00                                  	mov    eax,0x0
  532f06:	e9 a4 01 00 00                                  	jmp    5330af <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x17e1>
  532f0b:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532f0f:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532f16:	0f be c0                                        	movsx  eax,al
  532f19:	ba 05 00 00 00                                  	mov    edx,0x5
  532f1e:	89 d1                                           	mov    ecx,edx
  532f20:	29 c1                                           	sub    ecx,eax
  532f22:	89 c8                                           	mov    eax,ecx
  532f24:	83 f8 02                                        	cmp    eax,0x2
  532f27:	0f 8e 85 00 00 00                               	jle    532fb2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x16e4>
  532f2d:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532f31:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532f38:	0f be c0                                        	movsx  eax,al
  532f3b:	8d 14 00                                        	lea    edx,[rax+rax*1]
  532f3e:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532f42:	48 63 d2                                        	movsxd rdx,edx
  532f45:	48 81 c2 d0 00 00 00                            	add    rdx,0xd0
  532f4c:	66 c7 44 50 08 5f 00                            	mov    WORD PTR [rax+rdx*2+0x8],0x5f
  532f53:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532f57:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532f5e:	0f be c0                                        	movsx  eax,al
  532f61:	01 c0                                           	add    eax,eax
  532f63:	8d 48 01                                        	lea    ecx,[rax+0x1]
  532f66:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532f69:	c1 e8 10                                        	shr    eax,0x10
  532f6c:	89 c2                                           	mov    edx,eax
  532f6e:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532f72:	48 63 c9                                        	movsxd rcx,ecx
  532f75:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  532f7c:	66 89 54 48 08                                  	mov    WORD PTR [rax+rcx*2+0x8],dx
  532f81:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532f85:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  532f8c:	8d 50 01                                        	lea    edx,[rax+0x1]
  532f8f:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532f93:	88 90 bc 01 00 00                               	mov    BYTE PTR [rax+0x1bc],dl
  532f99:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532f9d:	8b 55 f0                                        	mov    edx,DWORD PTR [rbp-0x10]
  532fa0:	89 90 40 01 00 00                               	mov    DWORD PTR [rax+0x140],edx
  532fa6:	81 65 f0 ff ff 00 00                            	and    DWORD PTR [rbp-0x10],0xffff
  532fad:	e9 8c 00 00 00                                  	jmp    53303e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1770>
  532fb2:	b8 00 00 00 00                                  	mov    eax,0x0
  532fb7:	e9 f3 00 00 00                                  	jmp    5330af <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x17e1>
  532fbc:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532fbf:	89 c2                                           	mov    edx,eax
  532fc1:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532fc5:	66 89 90 38 01 00 00                            	mov    WORD PTR [rax+0x138],dx
  532fcc:	eb 70                                           	jmp    53303e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1770>
  532fce:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532fd1:	89 c2                                           	mov    edx,eax
  532fd3:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532fd7:	66 89 90 3a 01 00 00                            	mov    WORD PTR [rax+0x13a],dx
  532fde:	eb 5e                                           	jmp    53303e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1770>
  532fe0:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532fe3:	89 c2                                           	mov    edx,eax
  532fe5:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532fe9:	66 89 90 3c 01 00 00                            	mov    WORD PTR [rax+0x13c],dx
  532ff0:	eb 4c                                           	jmp    53303e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1770>
  532ff2:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  532ff5:	89 c2                                           	mov    edx,eax
  532ff7:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  532ffb:	66 89 90 3e 01 00 00                            	mov    WORD PTR [rax+0x13e],dx
  533002:	eb 3a                                           	jmp    53303e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1770>
  533004:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  533007:	89 c2                                           	mov    edx,eax
  533009:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53300d:	66 89 90 44 01 00 00                            	mov    WORD PTR [rax+0x144],dx
  533014:	eb 28                                           	jmp    53303e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1770>
  533016:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  533019:	89 c2                                           	mov    edx,eax
  53301b:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53301f:	66 89 90 46 01 00 00                            	mov    WORD PTR [rax+0x146],dx
  533026:	eb 16                                           	jmp    53303e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1770>
  533028:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53302c:	8b 55 f0                                        	mov    edx,DWORD PTR [rbp-0x10]
  53302f:	89 90 48 01 00 00                               	mov    DWORD PTR [rax+0x148],edx
  533035:	eb 07                                           	jmp    53303e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1770>
  533037:	b8 00 00 00 00                                  	mov    eax,0x0
  53303c:	eb 71                                           	jmp    5330af <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x17e1>
  53303e:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  533042:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  533049:	0f be c0                                        	movsx  eax,al
  53304c:	8d 0c 00                                        	lea    ecx,[rax+rax*1]
  53304f:	8b 45 f4                                        	mov    eax,DWORD PTR [rbp-0xc]
  533052:	89 c2                                           	mov    edx,eax
  533054:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  533058:	48 63 c9                                        	movsxd rcx,ecx
  53305b:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  533062:	66 89 54 48 08                                  	mov    WORD PTR [rax+rcx*2+0x8],dx
  533067:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  53306b:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  533072:	0f be c0                                        	movsx  eax,al
  533075:	01 c0                                           	add    eax,eax
  533077:	8d 48 01                                        	lea    ecx,[rax+0x1]
  53307a:	8b 45 f0                                        	mov    eax,DWORD PTR [rbp-0x10]
  53307d:	89 c2                                           	mov    edx,eax
  53307f:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  533083:	48 63 c9                                        	movsxd rcx,ecx
  533086:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  53308d:	66 89 54 48 08                                  	mov    WORD PTR [rax+rcx*2+0x8],dx
  533092:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  533096:	0f b6 80 bc 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1bc]
  53309d:	8d 50 01                                        	lea    edx,[rax+0x1]
  5330a0:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5330a4:	88 90 bc 01 00 00                               	mov    BYTE PTR [rax+0x1bc],dl
  5330aa:	b8 01 00 00 00                                  	mov    eax,0x1
  5330af:	c9                                              	leave
  5330b0:	c3                                              	ret
  5330b1:	90                                              	nop
