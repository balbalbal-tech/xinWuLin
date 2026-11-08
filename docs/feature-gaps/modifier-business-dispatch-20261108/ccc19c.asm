  ccc19c:	55                   	push   rbp
  ccc19d:	48 89 e5             	mov    rbp,rsp
  ccc1a0:	48 83 ec 30          	sub    rsp,0x30
  ccc1a4:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  ccc1a8:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  ccc1ab:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  ccc1af:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  ccc1b3:	48 89 d6             	mov    rsi,rdx
  ccc1b6:	48 89 c7             	mov    rdi,rax
  ccc1b9:	e8 f6 5f 00 00       	call   cd21b4
  ccc1be:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  ccc1c2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  ccc1c6:	48 89 c7             	mov    rdi,rax
  ccc1c9:	e8 0c 60 00 00       	call   cd21da
  ccc1ce:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  ccc1d2:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  ccc1d6:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  ccc1da:	48 89 d6             	mov    rsi,rdx
  ccc1dd:	48 89 c7             	mov    rdi,rax
  ccc1e0:	e8 0f 60 00 00       	call   cd21f4
  ccc1e5:	84 c0                	test   al,al
  ccc1e7:	74 07                	je     ccc1f0
  ccc1e9:	b8 00 00 00 00       	mov    eax,0x0
  ccc1ee:	eb 10                	jmp    ccc200
  ccc1f0:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  ccc1f4:	48 89 c7             	mov    rdi,rax
  ccc1f7:	e8 1a 60 00 00       	call   cd2216
  ccc1fc:	48 83 c0 04          	add    rax,0x4
  ccc200:	c9                   	leave
  ccc201:	c3                   	ret
