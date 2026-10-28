
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d9474:
  5d9474:	55                   	push   rbp
  5d9475:	48 89 e5             	mov    rbp,rsp
  5d9478:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d947c:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  5d9480:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  5d9484:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d9488:	48 89 10             	mov    QWORD PTR [rax],rdx
  5d948b:	c9                   	leave
  5d948c:	c3                   	ret
