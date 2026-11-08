Static verified ELF disassembly; nearest-symbol annotations removed.

  e2d462:	55                   	push   rbp
  e2d463:	48 89 e5             	mov    rbp,rsp
  e2d466:	48 83 ec 20          	sub    rsp,0x20
  e2d46a:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  e2d46e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e2d472:	48 83 c0 08          	add    rax,0x8
  e2d476:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  e2d47a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e2d47e:	ba f0 00 00 00       	mov    edx,0xf0
  e2d483:	be 00 00 00 00       	mov    esi,0x0
  e2d488:	48 89 c7             	mov    rdi,rax
  e2d48b:	e8 d8 dd 61 ff       	call   44b268
  e2d490:	c9                   	leave
  e2d491:	c3                   	ret
