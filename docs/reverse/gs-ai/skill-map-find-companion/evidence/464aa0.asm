
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000464aa0:
  464aa0:	55                   	push   rbp
  464aa1:	48 89 e5             	mov    rbp,rsp
  464aa4:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  464aa8:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  464aac:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  464ab0:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  464ab4:	8b 10                	mov    edx,DWORD PTR [rax]
  464ab6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  464aba:	8b 00                	mov    eax,DWORD PTR [rax]
  464abc:	39 c2                	cmp    edx,eax
  464abe:	0f 9c c0             	setl   al
  464ac1:	c9                   	leave
  464ac2:	c3                   	ret
