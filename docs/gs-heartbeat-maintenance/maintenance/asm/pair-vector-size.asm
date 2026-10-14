
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005d8074:
  5d8074:	55                   	push   rbp
  5d8075:	48 89 e5             	mov    rbp,rsp
  5d8078:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d807c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d8080:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  5d8084:	48 89 c2             	mov    rdx,rax
  5d8087:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d808b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5d808e:	48 89 d1             	mov    rcx,rdx
  5d8091:	48 29 c1             	sub    rcx,rax
  5d8094:	48 89 c8             	mov    rax,rcx
  5d8097:	48 c1 f8 03          	sar    rax,0x3
  5d809b:	c9                   	leave
  5d809c:	c3                   	ret
  5d809d:	90                   	nop
