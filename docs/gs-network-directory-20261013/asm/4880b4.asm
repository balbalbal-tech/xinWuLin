
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004880b4:
  4880b4:	55                   	push   rbp
  4880b5:	48 89 e5             	mov    rbp,rsp
  4880b8:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4880bc:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  4880bf:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  4880c3:	48 89 4d d0          	mov    QWORD PTR [rbp-0x30],rcx
  4880c7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4880cb:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4880cf:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4880d3:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  4880d6:	3c 22                	cmp    al,0x22
  4880d8:	0f 94 c0             	sete   al
  4880db:	0f b6 c0             	movzx  eax,al
  4880de:	c9                   	leave
  4880df:	c3                   	ret
