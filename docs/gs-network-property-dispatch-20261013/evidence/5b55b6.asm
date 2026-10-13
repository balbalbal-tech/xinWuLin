
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005b55b6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83ce8>:
  5b55b6:	55                   	push   rbp
  5b55b7:	48 89 e5             	mov    rbp,rsp
  5b55ba:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5b55be:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5b55c2:	8b 90 b0 18 00 00    	mov    edx,DWORD PTR [rax+0x18b0]
  5b55c8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5b55cc:	8b 80 ac 18 00 00    	mov    eax,DWORD PTR [rax+0x18ac]
  5b55d2:	39 c2                	cmp    edx,eax
  5b55d4:	7c 07                	jl     5b55dd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83d0f>
  5b55d6:	b8 01 00 00 00       	mov    eax,0x1
  5b55db:	eb 05                	jmp    5b55e2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83d14>
  5b55dd:	b8 00 00 00 00       	mov    eax,0x0
  5b55e2:	c9                   	leave
  5b55e3:	c3                   	ret
