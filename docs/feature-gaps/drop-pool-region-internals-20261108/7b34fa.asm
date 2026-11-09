  7b34fa:	55                   	push   rbp
  7b34fb:	48 89 e5             	mov    rbp,rsp
  7b34fe:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7b3502:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7b3506:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  7b3509:	8d 50 01             	lea    edx,[rax+0x1]
  7b350c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7b3510:	89 50 10             	mov    DWORD PTR [rax+0x10],edx
  7b3513:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7b3517:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  7b351a:	83 e8 01             	sub    eax,0x1
  7b351d:	c9                   	leave
  7b351e:	c3                   	ret
