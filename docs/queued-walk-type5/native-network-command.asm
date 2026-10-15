
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000663bd4 <_ZN16KProtocolProcess18C2S_NpcCommandSyncEiPhi@@Base>:
  663bd4:	55                   	push   rbp
  663bd5:	48 89 e5             	mov    rbp,rsp
  663bd8:	53                   	push   rbx
  663bd9:	48 83 ec 78          	sub    rsp,0x78
  663bdd:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  663be1:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  663be4:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  663be8:	89 4d a4             	mov    DWORD PTR [rbp-0x5c],ecx
  663beb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  663bef:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  663bf3:	48 8b 05 ce a8 82 01 	mov    rax,QWORD PTR [rip+0x182a8ce]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  663bfa:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  663c01:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  663c04:	89 d6                	mov    esi,edx
  663c06:	48 89 c7             	mov    rdi,rax
  663c09:	e8 2e 13 e7 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  663c0e:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  663c12:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  663c17:	0f 84 e3 00 00 00    	je     663d00 <_ZN16KProtocolProcess18C2S_NpcCommandSyncEiPhi@@Base+0x12c>
  663c1d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  663c21:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  663c27:	48 8b 05 9a a8 82 01 	mov    rax,QWORD PTR [rip+0x182a89a]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  663c2e:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  663c35:	89 d6                	mov    esi,edx
  663c37:	48 89 c7             	mov    rdi,rax
  663c3a:	e8 ef 77 e5 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  663c3f:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  663c43:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  663c48:	0f 84 b2 00 00 00    	je     663d00 <_ZN16KProtocolProcess18C2S_NpcCommandSyncEiPhi@@Base+0x12c>
  663c4e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663c52:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  663c56:	3c 1a                	cmp    al,0x1a
  663c58:	0f 84 a1 00 00 00    	je     663cff <_ZN16KProtocolProcess18C2S_NpcCommandSyncEiPhi@@Base+0x12b>
  663c5e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663c62:	8b 40 0e             	mov    eax,DWORD PTR [rax+0xe]
  663c65:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  663c68:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  663c6f:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  663c76:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663c7a:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  663c7e:	3c 03                	cmp    al,0x3
  663c80:	75 16                	jne    663c98 <_ZN16KProtocolProcess18C2S_NpcCommandSyncEiPhi@@Base+0xc4>
  663c82:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663c86:	8b 40 12             	mov    eax,DWORD PTR [rax+0x12]
  663c89:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  663c8c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663c90:	8b 40 16             	mov    eax,DWORD PTR [rax+0x16]
  663c93:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  663c96:	eb 1b                	jmp    663cb3 <_ZN16KProtocolProcess18C2S_NpcCommandSyncEiPhi@@Base+0xdf>
  663c98:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663c9c:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  663ca0:	3c 02                	cmp    al,0x2
  663ca2:	75 0f                	jne    663cb3 <_ZN16KProtocolProcess18C2S_NpcCommandSyncEiPhi@@Base+0xdf>
  663ca4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663ca8:	8b 40 0e             	mov    eax,DWORD PTR [rax+0xe]
  663cab:	25 ff ff 00 00       	and    eax,0xffff
  663cb0:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  663cb3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663cb7:	8b 48 0a             	mov    ecx,DWORD PTR [rax+0xa]
  663cba:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663cbe:	8b 50 06             	mov    edx,DWORD PTR [rax+0x6]
  663cc1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663cc5:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  663cc9:	0f b6 d8             	movzx  ebx,al
  663ccc:	44 8b 45 e8          	mov    r8d,DWORD PTR [rbp-0x18]
  663cd0:	8b 7d e4             	mov    edi,DWORD PTR [rbp-0x1c]
  663cd3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  663cd7:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  663cde:	00 
  663cdf:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  663ce6:	00 
  663ce7:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  663cea:	89 34 24             	mov    DWORD PTR [rsp],esi
  663ced:	45 89 c1             	mov    r9d,r8d
  663cf0:	41 89 f8             	mov    r8d,edi
  663cf3:	89 de                	mov    esi,ebx
  663cf5:	48 89 c7             	mov    rdi,rax
  663cf8:	e8 55 8d f4 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  663cfd:	eb 01                	jmp    663d00 <_ZN16KProtocolProcess18C2S_NpcCommandSyncEiPhi@@Base+0x12c>
  663cff:	90                   	nop
  663d00:	48 83 c4 78          	add    rsp,0x78
  663d04:	5b                   	pop    rbx
  663d05:	c9                   	leave
  663d06:	c3                   	ret
  663d07:	90                   	nop

0000000000663d08 <_ZN16KProtocolProcess23C2S_NpcImmedCommandSyncEiPhi@@Base>:
  663d08:	55                   	push   rbp
  663d09:	48 89 e5             	mov    rbp,rsp
  663d0c:	53                   	push   rbx
  663d0d:	48                   	rex.W
  663d0e:	83                   	.byte 0x83
  663d0f:	ec                   	in     al,dx
