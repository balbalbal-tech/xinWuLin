
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004d4810:
  4d4810:	55                   	push   rbp
  4d4811:	48 89 e5             	mov    rbp,rsp
  4d4814:	48 83 ec 10          	sub    rsp,0x10
  4d4818:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d481c:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4d4820:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d4824:	48 8d 50 18          	lea    rdx,[rax+0x18]
  4d4828:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4d482c:	48 89 c6             	mov    rsi,rax
  4d482f:	48 89 d7             	mov    rdi,rdx
  4d4832:	e8 39 ff ff ff       	call   4d4770
  4d4837:	c9                   	leave
  4d4838:	c3                   	ret
