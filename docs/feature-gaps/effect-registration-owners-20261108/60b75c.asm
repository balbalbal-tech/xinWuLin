Static verified ELF disassembly; nearest-symbol annotations removed.

  60b75c:	55                   	push   rbp
  60b75d:	48 89 e5             	mov    rbp,rsp
  60b760:	53                   	push   rbx
  60b761:	48 83 ec 28          	sub    rsp,0x28
  60b765:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  60b769:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  60b76d:	89 55 dc             	mov    DWORD PTR [rbp-0x24],edx
  60b770:	89 4d d8             	mov    DWORD PTR [rbp-0x28],ecx
  60b773:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60b777:	48 8d 98 58 0b 00 00 	lea    rbx,[rax+0xb58]
  60b77e:	8b 75 d8             	mov    esi,DWORD PTR [rbp-0x28]
  60b781:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  60b784:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  60b788:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60b78c:	41 89 f0             	mov    r8d,esi
  60b78f:	48 89 de             	mov    rsi,rbx
  60b792:	48 89 c7             	mov    rdi,rax
  60b795:	e8 36 00 00 00       	call   60b7d0
  60b79a:	48 83 c4 28          	add    rsp,0x28
  60b79e:	5b                   	pop    rbx
  60b79f:	c9                   	leave
  60b7a0:	c3                   	ret
