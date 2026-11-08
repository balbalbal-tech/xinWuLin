
missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

00000000005fedbc <.data+0x1fedbc>:
  5fedbc:	55                   	push   rbp
  5fedbd:	48 89 e5             	mov    rbp,rsp
  5fedc0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5fedc4:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  5fedc8:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  5fedcc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5fedd0:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  5fedd4:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  5fedd7:	48 89 10             	mov    QWORD PTR [rax],rdx
  5fedda:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5fedde:	0f b6 10             	movzx  edx,BYTE PTR [rax]
  5fede1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5fede5:	88 50 08             	mov    BYTE PTR [rax+0x8],dl
  5fede8:	c9                   	leave
  5fede9:	c3                   	ret
