
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000055ae0e:
  55ae0e:	55                   	push   rbp
  55ae0f:	48 89 e5             	mov    rbp,rsp
  55ae12:	48 83 ec 10          	sub    rsp,0x10
  55ae16:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  55ae1a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  55ae1e:	48 89 c7             	mov    rdi,rax
  55ae21:	e8 a0 ff ff ff       	call   55adc6
  55ae26:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  55ae2a:	48 8b 15 c7 ec 92 01 	mov    rdx,QWORD PTR [rip+0x192ecc7]        # 1e89af8
  55ae31:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  55ae35:	48 89 10             	mov    QWORD PTR [rax],rdx
  55ae38:	c9                   	leave
  55ae39:	c3                   	ret
