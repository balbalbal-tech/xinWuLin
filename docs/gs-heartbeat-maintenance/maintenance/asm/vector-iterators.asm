
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004f5d14:
  4f5d14:	55                   	push   rbp
  4f5d15:	48 89 e5             	mov    rbp,rsp
  4f5d18:	48 83 ec 20          	sub    rsp,0x20
  4f5d1c:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4f5d20:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f5d24:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4f5d28:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4f5d2c:	48 8d 55 f8          	lea    rdx,[rbp-0x8]
  4f5d30:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  4f5d34:	48 89 d6             	mov    rsi,rdx
  4f5d37:	48 89 c7             	mov    rdi,rax
  4f5d3a:	e8 11 39 00 00       	call   4f9650
  4f5d3f:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4f5d43:	c9                   	leave
  4f5d44:	c3                   	ret
  4f5d45:	90                   	nop
  4f5d46:	55                   	push   rbp
  4f5d47:	48 89 e5             	mov    rbp,rsp
  4f5d4a:	48 83 ec 20          	sub    rsp,0x20
  4f5d4e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4f5d52:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f5d56:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4f5d59:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4f5d5d:	48 8d 55 f8          	lea    rdx,[rbp-0x8]
  4f5d61:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  4f5d65:	48 89 d6             	mov    rsi,rdx
  4f5d68:	48 89 c7             	mov    rdi,rax
  4f5d6b:	e8 e0 38 00 00       	call   4f9650
  4f5d70:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4f5d74:	c9                   	leave
  4f5d75:	c3                   	ret
