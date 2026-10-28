
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000641c32:
  641c32:	55                   	push   rbp
  641c33:	48 89 e5             	mov    rbp,rsp
  641c36:	53                   	push   rbx
  641c37:	48 83 ec 28          	sub    rsp,0x28
  641c3b:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  641c3f:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  641c43:	89 55 dc             	mov    DWORD PTR [rbp-0x24],edx
  641c46:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  641c49:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  641c4d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  641c51:	41 b9 00 00 00 00    	mov    r9d,0x0
  641c57:	41 b8 00 00 00 00    	mov    r8d,0x0
  641c5d:	b9 08 00 00 00       	mov    ecx,0x8
  641c62:	48 89 de             	mov    rsi,rbx
  641c65:	48 89 c7             	mov    rdi,rax
  641c68:	e8 47 fe ff ff       	call   641ab4
  641c6d:	48 83 c4 28          	add    rsp,0x28
  641c71:	5b                   	pop    rbx
  641c72:	c9                   	leave
  641c73:	c3                   	ret
