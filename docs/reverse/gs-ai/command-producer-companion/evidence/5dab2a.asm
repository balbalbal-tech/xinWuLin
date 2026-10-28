
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005dab2a:
  5dab2a:	55                   	push   rbp
  5dab2b:	48 89 e5             	mov    rbp,rsp
  5dab2e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5dab32:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5dab36:	c6 40 78 00          	mov    BYTE PTR [rax+0x78],0x0
  5dab3a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5dab3e:	c6 40 79 00          	mov    BYTE PTR [rax+0x79],0x0
  5dab42:	c9                   	leave
  5dab43:	c3                   	ret
