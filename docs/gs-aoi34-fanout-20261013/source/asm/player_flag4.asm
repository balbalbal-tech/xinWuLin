
/workspace/scratch/82170c2f696a/gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004d49b8:
  4d49b8:	55                   	push   rbp
  4d49b9:	48 89 e5             	mov    rbp,rsp
  4d49bc:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d49c0:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  4d49c3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d49c7:	8b 90 0c 72 08 00    	mov    edx,DWORD PTR [rax+0x8720c]
  4d49cd:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4d49d0:	21 d0                	and    eax,edx
  4d49d2:	85 c0                	test   eax,eax
  4d49d4:	0f 95 c0             	setne  al
  4d49d7:	0f b6 c0             	movzx  eax,al
  4d49da:	c9                   	leave
  4d49db:	c3                   	ret
