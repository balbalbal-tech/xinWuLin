
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000055ae66:
  55ae66:	55                   	push   rbp
  55ae67:	48 89 e5             	mov    rbp,rsp
  55ae6a:	48 83 ec 10          	sub    rsp,0x10
  55ae6e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  55ae72:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  55ae76:	48 89 c7             	mov    rdi,rax
  55ae79:	e8 fa dc 8a 00       	call   e08b78
  55ae7e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  55ae82:	48 8b 15 07 e9 92 01 	mov    rdx,QWORD PTR [rip+0x192e907]        # 1e89790
  55ae89:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  55ae8d:	48 89 10             	mov    QWORD PTR [rax],rdx
  55ae90:	c9                   	leave
  55ae91:	c3                   	ret
