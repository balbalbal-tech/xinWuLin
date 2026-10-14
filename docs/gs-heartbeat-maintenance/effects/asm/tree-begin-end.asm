
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006186a8:
  6186a8:	55                   	push   rbp
  6186a9:	48 89 e5             	mov    rbp,rsp
  6186ac:	48 83 ec 20          	sub    rsp,0x20
  6186b0:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6186b4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6186b8:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  6186bc:	48 89 c2             	mov    rdx,rax
  6186bf:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  6186c3:	48 89 d6             	mov    rsi,rdx
  6186c6:	48 89 c7             	mov    rdi,rax
  6186c9:	e8 00 1e 00 00       	call   61a4ce
  6186ce:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6186d2:	c9                   	leave
  6186d3:	c3                   	ret
  6186d4:	55                   	push   rbp
  6186d5:	48 89 e5             	mov    rbp,rsp
  6186d8:	48 83 ec 20          	sub    rsp,0x20
  6186dc:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6186e0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6186e4:	48 83 c0 08          	add    rax,0x8
  6186e8:	48 89 c2             	mov    rdx,rax
  6186eb:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  6186ef:	48 89 d6             	mov    rsi,rdx
  6186f2:	48 89 c7             	mov    rdi,rax
  6186f5:	e8 d4 1d 00 00       	call   61a4ce
  6186fa:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6186fe:	c9                   	leave
  6186ff:	c3                   	ret
