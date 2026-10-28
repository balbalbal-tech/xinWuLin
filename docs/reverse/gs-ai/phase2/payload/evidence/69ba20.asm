
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000069ba20:
  69ba20:	55                   	push   rbp
  69ba21:	48 89 e5             	mov    rbp,rsp
  69ba24:	53                   	push   rbx
  69ba25:	48 83 ec 18          	sub    rsp,0x18
  69ba29:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  69ba2d:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  69ba30:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69ba34:	48 8b 58 08          	mov    rbx,QWORD PTR [rax+0x8]
  69ba38:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69ba3c:	48 8d 50 10          	lea    rdx,[rax+0x10]
  69ba40:	48 8d 45 e4          	lea    rax,[rbp-0x1c]
  69ba44:	48 89 c6             	mov    rsi,rax
  69ba47:	48 89 d7             	mov    rdi,rdx
  69ba4a:	e8 21 7d e5 ff       	call   4f3770
  69ba4f:	8b 00                	mov    eax,DWORD PTR [rax]
  69ba51:	48 98                	cdqe
  69ba53:	48 6b c0 5c          	imul   rax,rax,0x5c
  69ba57:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  69ba5b:	48 83 c4 18          	add    rsp,0x18
  69ba5f:	5b                   	pop    rbx
  69ba60:	c9                   	leave
  69ba61:	c3                   	ret
