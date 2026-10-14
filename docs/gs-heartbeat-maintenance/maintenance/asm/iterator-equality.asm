
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005d849f:
  5d849f:	55                   	push   rbp
  5d84a0:	48 89 e5             	mov    rbp,rsp
  5d84a3:	53                   	push   rbx
  5d84a4:	48 83 ec 18          	sub    rsp,0x18
  5d84a8:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5d84ac:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  5d84b0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d84b4:	48 89 c7             	mov    rdi,rax
  5d84b7:	e8 b0 11 f2 ff       	call   4f966c
  5d84bc:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  5d84bf:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5d84c3:	48 89 c7             	mov    rdi,rax
  5d84c6:	e8 a1 11 f2 ff       	call   4f966c
  5d84cb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5d84ce:	48 39 c3             	cmp    rbx,rax
  5d84d1:	0f 94 c0             	sete   al
  5d84d4:	48 83 c4 18          	add    rsp,0x18
  5d84d8:	5b                   	pop    rbx
  5d84d9:	c9                   	leave
  5d84da:	c3                   	ret
