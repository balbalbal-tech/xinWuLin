
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d7a66:
  5d7a66:	55                   	push   rbp
  5d7a67:	48 89 e5             	mov    rbp,rsp
  5d7a6a:	48 83 ec 30          	sub    rsp,0x30
  5d7a6e:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5d7a72:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  5d7a75:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5d7a79:	48 89 c7             	mov    rdi,rax
  5d7a7c:	e8 e1 03 00 00       	call   5d7e62
  5d7a81:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5d7a85:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5d7a89:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  5d7a8d:	48 89 d6             	mov    rsi,rdx
  5d7a90:	48 89 c7             	mov    rdi,rax
  5d7a93:	e8 a4 03 00 00       	call   5d7e3c
  5d7a98:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  5d7a9c:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  5d7aa0:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  5d7aa4:	48 89 d6             	mov    rsi,rdx
  5d7aa7:	48 89 c7             	mov    rdi,rax
  5d7aaa:	e8 cd 03 00 00       	call   5d7e7c
  5d7aaf:	0f b6 c0             	movzx  eax,al
  5d7ab2:	c9                   	leave
  5d7ab3:	c3                   	ret
