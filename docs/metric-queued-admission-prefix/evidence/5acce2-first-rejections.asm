
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005acce2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b414>:
  5acce2:	55                   	push   rbp
  5acce3:	48 89 e5             	mov    rbp,rsp
  5acce6:	53                   	push   rbx
  5acce7:	48 81 ec 88 00 00 00 	sub    rsp,0x88
  5accee:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  5accf2:	89 75 94             	mov    DWORD PTR [rbp-0x6c],esi
  5accf5:	89 55 90             	mov    DWORD PTR [rbp-0x70],edx
  5accf8:	89 4d 8c             	mov    DWORD PTR [rbp-0x74],ecx
  5accfb:	44 89 45 88          	mov    DWORD PTR [rbp-0x78],r8d
  5accff:	44 89 4d 84          	mov    DWORD PTR [rbp-0x7c],r9d
  5acd03:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acd07:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5acd0d:	83 f8 05             	cmp    eax,0x5
  5acd10:	75 06                	jne    5acd18 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b44a>
  5acd12:	83 7d 94 09          	cmp    DWORD PTR [rbp-0x6c],0x9
  5acd16:	75 0f                	jne    5acd27 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b459>
  5acd18:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acd1c:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5acd22:	83 f8 06             	cmp    eax,0x6
  5acd25:	75 0a                	jne    5acd31 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b463>
  5acd27:	b8 00 00 00 00       	mov    eax,0x0
  5acd2c:	e9 bb 06 00 00       	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
