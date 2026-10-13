
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005b55e4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83d16>:
  5b55e4:	55                   	push   rbp
  5b55e5:	48 89 e5             	mov    rbp,rsp
  5b55e8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5b55ec:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5b55f0:	8b 90 ac 18 00 00    	mov    edx,DWORD PTR [rax+0x18ac]
  5b55f6:	48 8b 05 cb 8e 8d 01 	mov    rax,QWORD PTR [rip+0x18d8ecb]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b55fd:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5b5600:	39 c2                	cmp    edx,eax
  5b5602:	7d 07                	jge    5b560b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83d3d>
  5b5604:	b8 01 00 00 00       	mov    eax,0x1
  5b5609:	eb 05                	jmp    5b5610 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83d42>
  5b560b:	b8 00 00 00 00       	mov    eax,0x0
  5b5610:	c9                   	leave
  5b5611:	c3                   	ret
