
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000593bba:
  593bba:	55                   	push   rbp
  593bbb:	48 89 e5             	mov    rbp,rsp
  593bbe:	48 83 ec 20          	sub    rsp,0x20
  593bc2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  593bc6:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  593bca:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  593bce:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  593bd2:	48 89 c7             	mov    rdi,rax
  593bd5:	e8 e6 07 dc 00       	call   13543c0
  593bda:	c9                   	leave
  593bdb:	c3                   	ret
