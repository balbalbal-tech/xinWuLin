Static verified ELF disassembly; nearest-symbol annotations removed.

  60b6e8:	55                   	push   rbp
  60b6e9:	48 89 e5             	mov    rbp,rsp
  60b6ec:	53                   	push   rbx
  60b6ed:	48 83 ec 28          	sub    rsp,0x28
  60b6f1:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  60b6f5:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  60b6f9:	89 55 dc             	mov    DWORD PTR [rbp-0x24],edx
  60b6fc:	89 4d d8             	mov    DWORD PTR [rbp-0x28],ecx
  60b6ff:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60b703:	48 8d 98 c8 0a 00 00 	lea    rbx,[rax+0xac8]
  60b70a:	8b 75 d8             	mov    esi,DWORD PTR [rbp-0x28]
  60b70d:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  60b710:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  60b714:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60b718:	41 89 f0             	mov    r8d,esi
  60b71b:	48 89 de             	mov    rsi,rbx
  60b71e:	48 89 c7             	mov    rdi,rax
  60b721:	e8 aa 00 00 00       	call   60b7d0
  60b726:	48 83 c4 28          	add    rsp,0x28
  60b72a:	5b                   	pop    rbx
  60b72b:	c9                   	leave
  60b72c:	c3                   	ret
