  61727c:	55                   	push   rbp
  61727d:	48 89 e5             	mov    rbp,rsp
  617280:	48 83 ec 10          	sub    rsp,0x10
  617284:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  617288:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61728c:	48 89 c7             	mov    rdi,rax
  61728f:	e8 32 2a ea ff       	call   4b9cc6
  617294:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  617298:	48 8b 15 e1 5a 87 01 	mov    rdx,QWORD PTR [rip+0x1875ae1]        # 1e8cd80
  61729f:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  6172a3:	48 89 10             	mov    QWORD PTR [rax],rdx
  6172a6:	c9                   	leave
  6172a7:	c3                   	ret
