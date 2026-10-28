
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f84cf7:
  f84cf7:	55                   	push   rbp
  f84cf8:	48 89 e5             	mov    rbp,rsp
  f84cfb:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f84cff:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f84d03:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f84d06:	48 89 c2             	mov    rdx,rax
  f84d09:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f84d0d:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f84d11:	48 89 d1             	mov    rcx,rdx
  f84d14:	48 29 c1             	sub    rcx,rax
  f84d17:	48 89 c8             	mov    rax,rcx
  f84d1a:	48 c1 f8 04          	sar    rax,0x4
  f84d1e:	c9                   	leave
  f84d1f:	c3                   	ret
