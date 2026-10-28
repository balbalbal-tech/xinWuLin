
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000009704e8:
  9704e8:	55                   	push   rbp
  9704e9:	48 89 e5             	mov    rbp,rsp
  9704ec:	48 83 ec 10          	sub    rsp,0x10
  9704f0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  9704f4:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  9704f8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  9704fc:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  970500:	48 89 d6             	mov    rsi,rdx
  970503:	48 89 c7             	mov    rdi,rax
  970506:	e8 4d 01 00 00       	call   970658
  97050b:	c9                   	leave
  97050c:	c3                   	ret
