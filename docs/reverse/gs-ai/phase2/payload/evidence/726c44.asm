
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000726c44:
  726c44:	55                   	push   rbp
  726c45:	48 89 e5             	mov    rbp,rsp
  726c48:	53                   	push   rbx
  726c49:	48 83 ec 28          	sub    rsp,0x28
  726c4d:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  726c51:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  726c54:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  726c58:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  726c5b:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  726c5e:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  726c62:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  726c65:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  726c69:	41 b8 4c 01 00 00    	mov    r8d,0x14c
  726c6f:	89 de                	mov    esi,ebx
  726c71:	48 89 c7             	mov    rdi,rax
  726c74:	e8 97 01 00 00       	call   726e10
  726c79:	48 83 c4 28          	add    rsp,0x28
  726c7d:	5b                   	pop    rbx
  726c7e:	c9                   	leave
  726c7f:	c3                   	ret
