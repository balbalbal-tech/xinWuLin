
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000591eca:
  591eca:	55                   	push   rbp
  591ecb:	48 89 e5             	mov    rbp,rsp
  591ece:	48 83 ec 10          	sub    rsp,0x10
  591ed2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  591ed6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  591eda:	48 89 c7             	mov    rdi,rax
  591edd:	e8 a4 07 00 00       	call   592686
  591ee2:	c9                   	leave
  591ee3:	c3                   	ret
