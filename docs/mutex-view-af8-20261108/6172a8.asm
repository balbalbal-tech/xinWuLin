  6172a8:	55                   	push   rbp
  6172a9:	48 89 e5             	mov    rbp,rsp
  6172ac:	48 83 ec 10          	sub    rsp,0x10
  6172b0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6172b4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6172b8:	48 8b 15 c1 5a 87 01 	mov    rdx,QWORD PTR [rip+0x1875ac1]        # 1e8cd80
  6172bf:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  6172c3:	48 89 10             	mov    QWORD PTR [rax],rdx
  6172c6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6172ca:	48 89 c7             	mov    rdi,rax
  6172cd:	e8 98 29 ea ff       	call   4b9c6a
  6172d2:	b8 00 00 00 00       	mov    eax,0x0
  6172d7:	84 c0                	test   al,al
  6172d9:	74 0c                	je     6172e7
  6172db:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6172df:	48 89 c7             	mov    rdi,rax
  6172e2:	e8 d9 d0 d3 00       	call   13543c0
  6172e7:	c9                   	leave
  6172e8:	c3                   	ret
