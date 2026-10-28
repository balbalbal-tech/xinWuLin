
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004f2eee:
  4f2eee:	55                   	push   rbp
  4f2eef:	48 89 e5             	mov    rbp,rsp
  4f2ef2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f2ef6:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  4f2ef9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f2efd:	48 85 c0             	test   rax,rax
  4f2f00:	74 10                	je     4f2f12
  4f2f02:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  4f2f05:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f2f09:	48 63 d2             	movsxd rdx,edx
  4f2f0c:	48 8b 04 d0          	mov    rax,QWORD PTR [rax+rdx*8]
  4f2f10:	eb 05                	jmp    4f2f17
  4f2f12:	b8 00 00 00 00       	mov    eax,0x0
  4f2f17:	c9                   	leave
  4f2f18:	c3                   	ret
