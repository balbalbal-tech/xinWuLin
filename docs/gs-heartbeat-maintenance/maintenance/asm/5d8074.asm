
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
  5d809e:	55                   	push   rbp
  5d809f:	48 89 e5             	mov    rbp,rsp
  5d80a2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d80a6:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  5d80aa:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d80ae:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5d80b1:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  5d80b5:	48 c1 e2 03          	shl    rdx,0x3
  5d80b9:	48 01 d0             	add    rax,rdx
  5d80bc:	c9                   	leave
  5d80bd:	c3                   	ret
