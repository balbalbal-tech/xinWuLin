
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004cde1e:
  4cde1e:	55                   	push   rbp
  4cde1f:	48 89 e5             	mov    rbp,rsp
  4cde22:	48 83 ec 30          	sub    rsp,0x30
  4cde26:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  4cde2a:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  4cde2d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cde31:	48 8d 90 80 a8 12 00 	lea    rdx,[rax+0x12a880]
  4cde38:	48 8d 45 d4          	lea    rax,[rbp-0x2c]
  4cde3c:	48 89 c6             	mov    rsi,rax
  4cde3f:	48 89 d7             	mov    rdi,rdx
  4cde42:	e8 f9 6e 00 00       	call   4d4d40
  4cde47:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  4cde4b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cde4f:	48 05 80 a8 12 00    	add    rax,0x12a880
  4cde55:	48 89 c7             	mov    rdi,rax
  4cde58:	e8 09 6f 00 00       	call   4d4d66
  4cde5d:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  4cde61:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  4cde65:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4cde69:	48 89 d6             	mov    rsi,rdx
  4cde6c:	48 89 c7             	mov    rdi,rax
  4cde6f:	e8 fa 78 00 00       	call   4d576e
  4cde74:	84 c0                	test   al,al
  4cde76:	74 11                	je     4cde89
  4cde78:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4cde7c:	48 89 c7             	mov    rdi,rax
  4cde7f:	e8 1e 6f 00 00       	call   4d4da2
  4cde84:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  4cde87:	eb 05                	jmp    4cde8e
  4cde89:	b8 00 00 00 00       	mov    eax,0x0
  4cde8e:	c9                   	leave
  4cde8f:	c3                   	ret
