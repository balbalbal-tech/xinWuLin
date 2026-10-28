
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000593351:
  593351:	55                   	push   rbp
  593352:	48 89 e5             	mov    rbp,rsp
  593355:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  593359:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  59335d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  593361:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  593364:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  593368:	48 8b 00             	mov    rax,QWORD PTR [rax]
  59336b:	48 39 c2             	cmp    rdx,rax
  59336e:	0f 94 c0             	sete   al
  593371:	c9                   	leave
  593372:	c3                   	ret
