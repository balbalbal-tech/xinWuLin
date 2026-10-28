
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000054afbe:
  54afbe:	55                   	push   rbp
  54afbf:	48 89 e5             	mov    rbp,rsp
  54afc2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  54afc6:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  54afca:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  54afce:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  54afd1:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  54afd5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  54afd8:	48 39 c2             	cmp    rdx,rax
  54afdb:	0f 95 c0             	setne  al
  54afde:	c9                   	leave
  54afdf:	c3                   	ret
