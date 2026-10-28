
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000055ae3a:
  55ae3a:	55                   	push   rbp
  55ae3b:	48 89 e5             	mov    rbp,rsp
  55ae3e:	48 83 ec 10          	sub    rsp,0x10
  55ae42:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  55ae46:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  55ae4a:	48 89 c7             	mov    rdi,rax
  55ae4d:	e8 74 ff ff ff       	call   55adc6
  55ae52:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  55ae56:	48 8b 15 7b 10 93 01 	mov    rdx,QWORD PTR [rip+0x193107b]        # 1e8bed8
  55ae5d:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  55ae61:	48 89 10             	mov    QWORD PTR [rax],rdx
  55ae64:	c9                   	leave
  55ae65:	c3                   	ret
