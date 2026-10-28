
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000591e96:
  591e96:	55                   	push   rbp
  591e97:	48 89 e5             	mov    rbp,rsp
  591e9a:	48 83 ec 10          	sub    rsp,0x10
  591e9e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  591ea2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  591ea6:	48 89 c7             	mov    rdi,rax
  591ea9:	e8 4e 07 00 00       	call   5925fc
  591eae:	c9                   	leave
  591eaf:	c3                   	ret
