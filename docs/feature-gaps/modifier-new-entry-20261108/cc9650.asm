Static verified ELF disassembly; nearest-symbol annotations removed.

  cc9650:	55                   	push   rbp
  cc9651:	48 89 e5             	mov    rbp,rsp
  cc9654:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  cc9658:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  cc965c:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  cc9660:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  cc9664:	8b 10                	mov    edx,DWORD PTR [rax]
  cc9666:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  cc966a:	89 10                	mov    DWORD PTR [rax],edx
  cc966c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  cc9670:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  cc9674:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  cc9677:	48 89 48 04          	mov    QWORD PTR [rax+0x4],rcx
  cc967b:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
  cc967f:	48 89 50 0c          	mov    QWORD PTR [rax+0xc],rdx
  cc9683:	c9                   	leave
  cc9684:	c3                   	ret
