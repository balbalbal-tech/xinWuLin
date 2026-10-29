
verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004f4f74 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1bce>:
  4f4f74:	55                   	push   rbp
  4f4f75:	48 89 e5             	mov    rbp,rsp
  4f4f78:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f4f7c:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4f4f80:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f4f84:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4f4f87:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4f4f8b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4f4f8e:	48 39 c2             	cmp    rdx,rax
  4f4f91:	0f 95 c0             	setne  al
  4f4f94:	c9                   	leave
  4f4f95:	c3                   	ret
