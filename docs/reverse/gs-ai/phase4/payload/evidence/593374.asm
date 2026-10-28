
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000593374:
  593374:	55                   	push   rbp
  593375:	48 89 e5             	mov    rbp,rsp
  593378:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  59337c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  593380:	48 8b 00             	mov    rax,QWORD PTR [rax]
  593383:	c9                   	leave
  593384:	c3                   	ret
