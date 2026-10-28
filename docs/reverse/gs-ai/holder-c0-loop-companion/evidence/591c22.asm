
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000591c22:
  591c22:	55                   	push   rbp
  591c23:	48 89 e5             	mov    rbp,rsp
  591c26:	48 83 ec 10          	sub    rsp,0x10
  591c2a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  591c2e:	eb 12                	jmp    591c42
  591c30:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  591c34:	48 05 c0 00 00 00    	add    rax,0xc0
  591c3a:	48 89 c7             	mov    rdi,rax
  591c3d:	e8 52 00 00 00       	call   591c94
  591c42:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  591c46:	48 05 c0 00 00 00    	add    rax,0xc0
  591c4c:	48 89 c7             	mov    rdi,rax
  591c4f:	e8 26 00 00 00       	call   591c7a
  591c54:	48 85 c0             	test   rax,rax
  591c57:	0f 95 c0             	setne  al
  591c5a:	84 c0                	test   al,al
  591c5c:	75 d2                	jne    591c30
  591c5e:	c9                   	leave
  591c5f:	c3                   	ret
