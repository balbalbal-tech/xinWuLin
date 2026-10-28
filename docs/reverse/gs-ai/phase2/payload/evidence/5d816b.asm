
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d816b:
  5d816b:	55                   	push   rbp
  5d816c:	48 89 e5             	mov    rbp,rsp
  5d816f:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d8173:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  5d8177:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5d817b:	8b 10                	mov    edx,DWORD PTR [rax]
  5d817d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d8181:	8b 00                	mov    eax,DWORD PTR [rax]
  5d8183:	39 c2                	cmp    edx,eax
  5d8185:	7d 06                	jge    5d818d
  5d8187:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5d818b:	eb 04                	jmp    5d8191
  5d818d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d8191:	c9                   	leave
  5d8192:	c3                   	ret
