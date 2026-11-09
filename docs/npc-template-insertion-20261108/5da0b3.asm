
missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

00000000005da0b3 <.data+0x1da0b3>:
  5da0b3:	55                   	push   rbp
  5da0b4:	48 89 e5             	mov    rbp,rsp
  5da0b7:	48 83 ec 20          	sub    rsp,0x20
  5da0bb:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5da0bf:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5da0c3:	48 89 c7             	mov    rdi,rax
  5da0c6:	e8 a3 04 00 00       	call   0x5da56e
  5da0cb:	48 89 c2             	mov    rdx,rax
  5da0ce:	48 8d 45 ff          	lea    rax,[rbp-0x1]
  5da0d2:	48 89 d6             	mov    rsi,rdx
  5da0d5:	48 89 c7             	mov    rdi,rax
  5da0d8:	e8 15 00 00 00       	call   0x5da0f2
  5da0dd:	c9                   	leave
  5da0de:	c3                   	ret
