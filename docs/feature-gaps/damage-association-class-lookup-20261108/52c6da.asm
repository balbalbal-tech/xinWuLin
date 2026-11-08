  52c6da:	55                   	push   rbp
  52c6db:	48 89 e5             	mov    rbp,rsp
  52c6de:	48 83 ec 30          	sub    rsp,0x30
  52c6e2:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  52c6e6:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  52c6e9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  52c6ed:	48 89 c7             	mov    rdi,rax
  52c6f0:	e8 a3 03 00 00       	call   52ca98
  52c6f5:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  52c6f9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  52c6fd:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  52c701:	48 89 d6             	mov    rsi,rdx
  52c704:	48 89 c7             	mov    rdi,rax
  52c707:	e8 66 03 00 00       	call   52ca72
  52c70c:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  52c710:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  52c714:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  52c718:	48 89 d6             	mov    rsi,rdx
  52c71b:	48 89 c7             	mov    rdi,rax
  52c71e:	e8 8f 03 00 00       	call   52cab2
  52c723:	0f b6 c0             	movzx  eax,al
  52c726:	c9                   	leave
  52c727:	c3                   	ret
