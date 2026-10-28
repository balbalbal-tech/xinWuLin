
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000097054a:
  97054a:	55                   	push   rbp
  97054b:	48 89 e5             	mov    rbp,rsp
  97054e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  970552:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  970556:	48 8b 00             	mov    rax,QWORD PTR [rax]
  970559:	48 83 c0 20          	add    rax,0x20
  97055d:	c9                   	leave
  97055e:	c3                   	ret
