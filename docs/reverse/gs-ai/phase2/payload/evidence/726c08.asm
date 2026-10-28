
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000726c08:
  726c08:	55                   	push   rbp
  726c09:	48 89 e5             	mov    rbp,rsp
  726c0c:	53                   	push   rbx
  726c0d:	48 83 ec 28          	sub    rsp,0x28
  726c11:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  726c15:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  726c18:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  726c1c:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  726c1f:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  726c22:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  726c26:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  726c29:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  726c2d:	41 b8 48 01 00 00    	mov    r8d,0x148
  726c33:	89 de                	mov    esi,ebx
  726c35:	48 89 c7             	mov    rdi,rax
  726c38:	e8 43 00 00 00       	call   726c80
  726c3d:	48 83 c4 28          	add    rsp,0x28
  726c41:	5b                   	pop    rbx
  726c42:	c9                   	leave
  726c43:	c3                   	ret
