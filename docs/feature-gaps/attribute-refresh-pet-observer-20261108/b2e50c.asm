  b2e50c:	55                   	push   rbp
  b2e50d:	48 89 e5             	mov    rbp,rsp
  b2e510:	48 83 ec 10          	sub    rsp,0x10
  b2e514:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  b2e518:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  b2e51c:	48 89 c7             	mov    rdi,rax
  b2e51f:	e8 ec 75 00 00       	call   b35b10
  b2e524:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  b2e528:	48 8b 15 d9 b3 35 01 	mov    rdx,QWORD PTR [rip+0x135b3d9]        # 1e89908
  b2e52f:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  b2e533:	48 89 10             	mov    QWORD PTR [rax],rdx
  b2e536:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  b2e53a:	48 c7 40 08 00 00 00 	mov    QWORD PTR [rax+0x8],0x0
  b2e541:	00
  b2e542:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  b2e546:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  b2e54d:	c9                   	leave
  b2e54e:	c3                   	ret
