
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005a1d0c:
  5a1d0c:	55                   	push   rbp
  5a1d0d:	48 89 e5             	mov    rbp,rsp
  5a1d10:	48 83 ec 10          	sub    rsp,0x10
  5a1d14:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5a1d18:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a1d1c:	48 89 c7             	mov    rdi,rax
  5a1d1f:	e8 54 6e 86 00       	call   e08b78
  5a1d24:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a1d28:	48 8b 15 f9 b6 8e 01 	mov    rdx,QWORD PTR [rip+0x18eb6f9]        # 1e8d428
  5a1d2f:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  5a1d33:	48 89 10             	mov    QWORD PTR [rax],rdx
  5a1d36:	c9                   	leave
  5a1d37:	c3                   	ret
