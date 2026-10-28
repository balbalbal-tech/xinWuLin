
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d9452:
  5d9452:	55                   	push   rbp
  5d9453:	48 89 e5             	mov    rbp,rsp
  5d9456:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d945a:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  5d945e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d9462:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5d9465:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5d9469:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5d946c:	48 39 c2             	cmp    rdx,rax
  5d946f:	0f 94 c0             	sete   al
  5d9472:	c9                   	leave
  5d9473:	c3                   	ret
