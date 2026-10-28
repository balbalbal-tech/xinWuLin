
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000566e06:
  566e06:	55                   	push   rbp
  566e07:	48 89 e5             	mov    rbp,rsp
  566e0a:	48 83 ec 10          	sub    rsp,0x10
  566e0e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  566e12:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566e16:	48 89 c7             	mov    rdi,rax
  566e19:	e8 20 fd ff ff       	call   566b3e
  566e1e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566e22:	48 8b 15 f7 5b 92 01 	mov    rdx,QWORD PTR [rip+0x1925bf7]        # 1e8ca20
  566e29:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  566e2d:	48 89 10             	mov    QWORD PTR [rax],rdx
  566e30:	c9                   	leave
  566e31:	c3                   	ret
