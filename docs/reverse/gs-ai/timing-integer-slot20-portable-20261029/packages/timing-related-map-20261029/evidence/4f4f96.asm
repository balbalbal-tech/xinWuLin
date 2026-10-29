
verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004f4f96 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1bf0>:
  4f4f96:	55                   	push   rbp
  4f4f97:	48 89 e5             	mov    rbp,rsp
  4f4f9a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f4f9e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f4fa2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4f4fa5:	48 83 c0 20          	add    rax,0x20
  4f4fa9:	c9                   	leave
  4f4faa:	c3                   	ret
