
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005d7ccc:
  5d7ccc:	55                   	push   rbp
  5d7ccd:	48 89 e5             	mov    rbp,rsp
  5d7cd0:	48 83 ec 30          	sub    rsp,0x30
  5d7cd4:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5d7cd8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5d7cdc:	48 89 c7             	mov    rdi,rax
  5d7cdf:	e8 30 e0 f1 ff       	call   4f5d14
  5d7ce4:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5d7ce8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5d7cec:	48 89 c7             	mov    rdi,rax
  5d7cef:	e8 52 e0 f1 ff       	call   4f5d46
  5d7cf4:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  5d7cf8:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  5d7cfc:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  5d7d00:	48 89 d6             	mov    rsi,rdx
  5d7d03:	48 89 c7             	mov    rdi,rax
  5d7d06:	e8 94 07 00 00       	call   5d849f
  5d7d0b:	c9                   	leave
  5d7d0c:	c3                   	ret
  5d7d0d:	90                   	nop
