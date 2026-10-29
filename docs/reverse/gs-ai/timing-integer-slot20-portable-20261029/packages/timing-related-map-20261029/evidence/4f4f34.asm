
verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004f4f34 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1b8e>:
  4f4f34:	55                   	push   rbp
  4f4f35:	48 89 e5             	mov    rbp,rsp
  4f4f38:	48 83 ec 10          	sub    rsp,0x10
  4f4f3c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f4f40:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4f4f44:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f4f48:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4f4f4c:	48 89 d6             	mov    rsi,rdx
  4f4f4f:	48 89 c7             	mov    rdi,rax
  4f4f52:	e8 69 2d 00 00       	call   4f7cc0 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x491a>
  4f4f57:	c9                   	leave
  4f4f58:	c3                   	ret
