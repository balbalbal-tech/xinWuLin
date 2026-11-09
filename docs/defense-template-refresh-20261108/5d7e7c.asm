
missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

00000000005d7e7c <.data+0x1d7e7c>:
  5d7e7c:	55                   	push   rbp
  5d7e7d:	48 89 e5             	mov    rbp,rsp
  5d7e80:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d7e84:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  5d7e88:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d7e8c:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5d7e8f:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5d7e93:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5d7e96:	48 39 c2             	cmp    rdx,rax
  5d7e99:	0f 95 c0             	setne  al
  5d7e9c:	c9                   	leave
  5d7e9d:	c3                   	ret
