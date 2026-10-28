
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000726aa0:
  726aa0:	55                   	push   rbp
  726aa1:	48 89 e5             	mov    rbp,rsp
  726aa4:	53                   	push   rbx
  726aa5:	48 83 ec 28          	sub    rsp,0x28
  726aa9:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  726aad:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  726ab0:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  726ab4:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  726ab7:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  726aba:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  726abe:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  726ac1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  726ac5:	41 b8 45 01 00 00    	mov    r8d,0x145
  726acb:	89 de                	mov    esi,ebx
  726acd:	48 89 c7             	mov    rdi,rax
  726ad0:	e8 ab 01 00 00       	call   726c80
  726ad5:	48 83 c4 28          	add    rsp,0x28
  726ad9:	5b                   	pop    rbx
  726ada:	c9                   	leave
  726adb:	c3                   	ret
