
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000061a1b8:
  61a1b8:	55                   	push   rbp
  61a1b9:	48 89 e5             	mov    rbp,rsp
  61a1bc:	48 83 ec 10          	sub    rsp,0x10
  61a1c0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61a1c4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61a1c8:	48 89 c7             	mov    rdi,rax
  61a1cb:	e8 f6 1e 00 00       	call   61c0c6
  61a1d0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61a1d4:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  61a1db:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61a1df:	48 c7 40 08 00 00 00 	mov    QWORD PTR [rax+0x8],0x0
  61a1e6:	00 
  61a1e7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61a1eb:	48 c7 40 10 00 00 00 	mov    QWORD PTR [rax+0x10],0x0
  61a1f2:	00 
  61a1f3:	c9                   	leave
  61a1f4:	c3                   	ret
  61a1f5:	90                   	nop
  61a1f6:	55                   	push   rbp
  61a1f7:	48 89 e5             	mov    rbp,rsp
  61a1fa:	48 83 ec 10          	sub    rsp,0x10
  61a1fe:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61a202:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61a206:	48 89 c7             	mov    rdi,rax
  61a209:	e8 d2 1e 00 00       	call   61c0e0
  61a20e:	c9                   	leave
  61a20f:	c3                   	ret
  61a210:	55                   	push   rbp
  61a211:	48 89 e5             	mov    rbp,rsp
  61a214:	48 83 ec 20          	sub    rsp,0x20
  61a218:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61a21c:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  61a220:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  61a224:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  61a229:	74 17                	je     61a242
  61a22b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61a22f:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  61a233:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  61a237:	48 89 ce             	mov    rsi,rcx
  61a23a:	48 89 c7             	mov    rdi,rax
  61a23d:	e8 a8 1e 00 00       	call   61c0ea
  61a242:	c9                   	leave
  61a243:	c3                   	ret
  61a244:	55                   	push   rbp
  61a245:	48 89 e5             	mov    rbp,rsp
  61a248:	48 83 ec 10          	sub    rsp,0x10
  61a24c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61a250:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  61a254:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  61a258:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61a25c:	48 89 d6             	mov    rsi,rdx
  61a25f:	48 89 c7             	mov    rdi,rax
  61a262:	e8 a5 1e 00 00       	call   61c10c
  61a267:	c9                   	leave
  61a268:	c3                   	ret
