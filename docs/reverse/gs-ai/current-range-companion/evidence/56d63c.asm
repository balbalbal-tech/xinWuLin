
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000056d63c:
  56d63c:	55                   	push   rbp
  56d63d:	48 89 e5             	mov    rbp,rsp
  56d640:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  56d644:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  56d648:	0f b7 80 90 13 00 00 	movzx  eax,WORD PTR [rax+0x1390]
  56d64f:	98                   	cwde
  56d650:	c9                   	leave
  56d651:	c3                   	ret
