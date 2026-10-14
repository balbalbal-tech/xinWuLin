
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000e6c6ab:
  e6c6ab:	55                   	push   rbp
  e6c6ac:	48 89 e5             	mov    rbp,rsp
  e6c6af:	48 83 ec 20          	sub    rsp,0x20
  e6c6b3:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  e6c6b7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e6c6bb:	48 89 c7             	mov    rdi,rax
  e6c6be:	e8 34 86 11 00       	call   f84cf7
  e6c6c3:	83 f8 01             	cmp    eax,0x1
  e6c6c6:	0f 94 c0             	sete   al
  e6c6c9:	84 c0                	test   al,al
  e6c6cb:	74 2f                	je     e6c6fc
  e6c6cd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e6c6d1:	be 01 00 00 00       	mov    esi,0x1
  e6c6d6:	48 89 c7             	mov    rdi,rax
  e6c6d9:	e8 bc 8f 11 00       	call   f8569a
  e6c6de:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e6c6e2:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  e6c6e5:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  e6c6e8:	89 c6                	mov    esi,eax
  e6c6ea:	48 8b 05 f7 02 02 01 	mov    rax,QWORD PTR [rip+0x10202f7]        # 1e8c9e8
  e6c6f1:	48 89 c7             	mov    rdi,rax
  e6c6f4:	e8 81 4c 64 ff       	call   4b137a
  e6c6f9:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  e6c6fc:	b8 00 00 00 00       	mov    eax,0x0
  e6c701:	c9                   	leave
  e6c702:	c3                   	ret
