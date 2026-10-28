
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000054afe0:
  54afe0:	55                   	push   rbp
  54afe1:	48 89 e5             	mov    rbp,rsp
  54afe4:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  54afe8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  54afec:	48 8b 00             	mov    rax,QWORD PTR [rax]
  54afef:	48 83 c0 20          	add    rax,0x20
  54aff3:	c9                   	leave
  54aff4:	c3                   	ret
