
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005d0566 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9ec98>:
  5d0566:	55                   	push   rbp
  5d0567:	48 89 e5             	mov    rbp,rsp
  5d056a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d056e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d0572:	0f b6 80 60 13 00 00 	movzx  eax,BYTE PTR [rax+0x1360]
  5d0579:	84 c0                	test   al,al
  5d057b:	0f 95 c0             	setne  al
  5d057e:	0f b6 c0             	movzx  eax,al
  5d0581:	c9                   	leave
  5d0582:	c3                   	ret
