  6c3cc8:	55                   	push   rbp
  6c3cc9:	48 89 e5             	mov    rbp,rsp
  6c3ccc:	48 83 ec 30          	sub    rsp,0x30
  6c3cd0:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6c3cd4:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  6c3cd7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6c3cdb:	48 05 48 13 00 00    	add    rax,0x1348
  6c3ce1:	48 89 c7             	mov    rdi,rax
  6c3ce4:	e8 09 32 f5 ff       	call   616ef2
  6c3ce9:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6c3ced:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6c3cf1:	48 8d 90 48 13 00 00 	lea    rdx,[rax+0x1348]
  6c3cf8:	48 8d 45 d4          	lea    rax,[rbp-0x2c]
  6c3cfc:	48 89 c6             	mov    rsi,rax
  6c3cff:	48 89 d7             	mov    rdi,rdx
  6c3d02:	e8 ab 31 f5 ff       	call   616eb2
  6c3d07:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  6c3d0b:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  6c3d0f:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  6c3d13:	48 89 d6             	mov    rsi,rdx
  6c3d16:	48 89 c7             	mov    rdi,rax
  6c3d19:	e8 92 70 00 00       	call   6cadb0
  6c3d1e:	84 c0                	test   al,al
  6c3d20:	74 07                	je     6c3d29
  6c3d22:	b8 00 00 00 00       	mov    eax,0x0
  6c3d27:	eb 05                	jmp    6c3d2e
  6c3d29:	b8 01 00 00 00       	mov    eax,0x1
  6c3d2e:	c9                   	leave
  6c3d2f:	c3                   	ret
