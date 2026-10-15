
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000663d08 <_ZN16KProtocolProcess23C2S_NpcImmedCommandSyncEiPhi@@Base>:
  663d08:	55                   	push   rbp
  663d09:	48 89 e5             	mov    rbp,rsp
  663d0c:	53                   	push   rbx
  663d0d:	48 83 ec 58          	sub    rsp,0x58
  663d11:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  663d15:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  663d18:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  663d1c:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  663d1f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  663d23:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  663d27:	48 8b 05 9a a7 82 01 	mov    rax,QWORD PTR [rip+0x182a79a]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  663d2e:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  663d35:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  663d38:	89 d6                	mov    esi,edx
  663d3a:	48 89 c7             	mov    rdi,rax
  663d3d:	e8 fa 11 e7 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  663d42:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  663d46:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  663d4b:	74 7a                	je     663dc7 <_ZN16KProtocolProcess23C2S_NpcImmedCommandSyncEiPhi@@Base+0xbf>
  663d4d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  663d51:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  663d57:	48 8b 05 6a a7 82 01 	mov    rax,QWORD PTR [rip+0x182a76a]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  663d5e:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  663d65:	89 d6                	mov    esi,edx
  663d67:	48 89 c7             	mov    rdi,rax
  663d6a:	e8 bf 76 e5 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  663d6f:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  663d73:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  663d78:	74 4d                	je     663dc7 <_ZN16KProtocolProcess23C2S_NpcImmedCommandSyncEiPhi@@Base+0xbf>
  663d7a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  663d7e:	8b 40 0e             	mov    eax,DWORD PTR [rax+0xe]
  663d81:	48 98                	cdqe
  663d83:	48 89 c6             	mov    rsi,rax
  663d86:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  663d8a:	8b 40 0a             	mov    eax,DWORD PTR [rax+0xa]
  663d8d:	48 98                	cdqe
  663d8f:	48 89 c1             	mov    rcx,rax
  663d92:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  663d96:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  663d99:	48 98                	cdqe
  663d9b:	48 89 c2             	mov    rdx,rax
  663d9e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  663da2:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  663da6:	0f b6 d8             	movzx  ebx,al
  663da9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  663dad:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  663db4:	41 b9 00 00 00 00    	mov    r9d,0x0
  663dba:	49 89 f0             	mov    r8,rsi
  663dbd:	89 de                	mov    esi,ebx
  663dbf:	48 89 c7             	mov    rdi,rax
  663dc2:	e8 e9 73 f4 ff       	call   5ab1b0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x798e2>
