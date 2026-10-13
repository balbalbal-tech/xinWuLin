Disassembly of section .text:

00000000004ac070:
  4ac070:	55                   	push   rbp
  4ac071:	48 89 e5             	mov    rbp,rsp
  4ac074:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4ac078:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4ac07c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4ac080:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4ac084:	48 89 90 90 00 00 00 	mov    QWORD PTR [rax+0x90],rdx
  4ac08b:	c9                   	leave
  4ac08c:	c3                   	ret
