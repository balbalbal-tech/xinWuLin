Static verified ELF disassembly; nearest-symbol annotations removed.

  cc9686:	55                   	push   rbp
  cc9687:	48 89 e5             	mov    rbp,rsp
  cc968a:	48 83 ec 30          	sub    rsp,0x30
  cc968e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  cc9692:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  cc9696:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  cc969a:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  cc969e:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  cc96a2:	48 89 d6             	mov    rsi,rdx
  cc96a5:	48 89 c7             	mov    rdi,rax
  cc96a8:	e8 f7 0b 00 00       	call   cca2a4
  cc96ad:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  cc96b1:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  cc96b5:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  cc96b9:	48 89 ce             	mov    rsi,rcx
  cc96bc:	48 89 c7             	mov    rdi,rax
  cc96bf:	e8 fc 0b 00 00       	call   cca2c0
  cc96c4:	c9                   	leave
  cc96c5:	c3                   	ret
