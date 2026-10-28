
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000591c94:
  591c94:	55                   	push   rbp
  591c95:	48 89 e5             	mov    rbp,rsp
  591c98:	48 83 ec 10          	sub    rsp,0x10
  591c9c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  591ca0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  591ca4:	48 89 c7             	mov    rdi,rax
  591ca7:	e8 62 02 00 00       	call   591f0e
  591cac:	c9                   	leave
  591cad:	c3                   	ret
