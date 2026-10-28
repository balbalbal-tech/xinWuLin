
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000726b54:
  726b54:	55                   	push   rbp
  726b55:	48 89 e5             	mov    rbp,rsp
  726b58:	53                   	push   rbx
  726b59:	48 83 ec 28          	sub    rsp,0x28
  726b5d:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  726b61:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  726b64:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  726b68:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  726b6b:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  726b6e:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  726b72:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  726b75:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  726b79:	41 b8 4a 01 00 00    	mov    r8d,0x14a
  726b7f:	89 de                	mov    esi,ebx
  726b81:	48 89 c7             	mov    rdi,rax
  726b84:	e8 87 02 00 00       	call   726e10
  726b89:	48 83 c4 28          	add    rsp,0x28
  726b8d:	5b                   	pop    rbx
  726b8e:	c9                   	leave
  726b8f:	c3                   	ret
