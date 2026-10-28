
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000726b18:
  726b18:	55                   	push   rbp
  726b19:	48 89 e5             	mov    rbp,rsp
  726b1c:	53                   	push   rbx
  726b1d:	48 83 ec 28          	sub    rsp,0x28
  726b21:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  726b25:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  726b28:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  726b2c:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  726b2f:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  726b32:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  726b36:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  726b39:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  726b3d:	41 b8 46 01 00 00    	mov    r8d,0x146
  726b43:	89 de                	mov    esi,ebx
  726b45:	48 89 c7             	mov    rdi,rax
  726b48:	e8 33 01 00 00       	call   726c80
  726b4d:	48 83 c4 28          	add    rsp,0x28
  726b51:	5b                   	pop    rbx
  726b52:	c9                   	leave
  726b53:	c3                   	ret
