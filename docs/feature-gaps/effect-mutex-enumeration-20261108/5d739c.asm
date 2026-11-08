  5d739c:	55                   	push   rbp
  5d739d:	48 89 e5             	mov    rbp,rsp
  5d73a0:	48 83 ec 30          	sub    rsp,0x30
  5d73a4:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5d73a8:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  5d73ab:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5d73af:	48 8d 90 98 01 00 00 	lea    rdx,[rax+0x198]
  5d73b6:	48 8d 45 d4          	lea    rax,[rbp-0x2c]
  5d73ba:	48 89 c6             	mov    rsi,rax
  5d73bd:	48 89 d7             	mov    rdi,rdx
  5d73c0:	e8 93 c4 f1 ff       	call   4f3858
  5d73c5:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5d73c9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5d73cd:	48 05 98 01 00 00    	add    rax,0x198
  5d73d3:	48 89 c7             	mov    rdi,rax
  5d73d6:	e8 a3 c4 f1 ff       	call   4f387e
  5d73db:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  5d73df:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  5d73e3:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5d73e7:	48 89 d6             	mov    rsi,rdx
  5d73ea:	48 89 c7             	mov    rdi,rax
  5d73ed:	e8 cc 3b f7 ff       	call   54afbe
  5d73f2:	84 c0                	test   al,al
  5d73f4:	74 11                	je     5d7407
  5d73f6:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5d73fa:	48 89 c7             	mov    rdi,rax
  5d73fd:	e8 de 3b f7 ff       	call   54afe0
  5d7402:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  5d7405:	eb 05                	jmp    5d740c
  5d7407:	b8 00 00 00 00       	mov    eax,0x0
  5d740c:	c9                   	leave
  5d740d:	c3                   	ret
