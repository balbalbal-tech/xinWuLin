
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005ae4b8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cbea>:
  5ae4b8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae4bc:	48 89 c7             	mov    rdi,rax
  5ae4bf:	e8 b2 7d 00 00       	call   5b6276 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x849a8>
  5ae4c4:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax

/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005bcb1e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8b250>:
  5bcb1e:	55                   	push   rbp
  5bcb1f:	48 89 e5             	mov    rbp,rsp
  5bcb22:	53                   	push   rbx
  5bcb23:	48 83 ec 38          	sub    rsp,0x38
  5bcb27:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  5bcb2b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcb2f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bcb35:	be a8 00 00 00       	mov    esi,0xa8
  5bcb3a:	48 89 c7             	mov    rdi,rax
  5bcb3d:	e8 f8 7c f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5bcb42:	83 e0 02             	and    eax,0x2
  5bcb45:	85 c0                	test   eax,eax
  5bcb47:	0f 95 c0             	setne  al
  5bcb4a:	84 c0                	test   al,al
  5bcb4c:	74 11                	je     5bcb5f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8b291>
  5bcb4e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcb52:	48 89 c7             	mov    rdi,rax
  5bcb55:	e8 1c 97 ff ff       	call   5b6276 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x849a8>
  5bcb5a:	e9 9d 02 00 00       	jmp    5bcdfc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8b52e>

/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005bbed4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a606>:
  5bbed4:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  5bbed8:	0f 85 42 01 00 00    	jne    5bc020 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a752>
  5bbede:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbee2:	48 89 c7             	mov    rdi,rax
  5bbee5:	e8 8c a3 ff ff       	call   5b6276 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x849a8>
  5bbeea:	e9 35 01 00 00       	jmp    5bc024 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a756>

/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005bbfd8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a70a>:
  5bbfd8:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  5bbfdc:	75 45                	jne    5bc023 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a755>
  5bbfde:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbfe2:	48 89 c7             	mov    rdi,rax
  5bbfe5:	e8 8c a2 ff ff       	call   5b6276 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x849a8>
  5bbfea:	eb 38                	jmp    5bc024 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a756>
