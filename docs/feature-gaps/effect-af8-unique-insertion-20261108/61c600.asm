  61c600:	55                   	push   rbp
  61c601:	48 89 e5             	mov    rbp,rsp
  61c604:	48 83 ec 10          	sub    rsp,0x10
  61c608:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61c60c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61c610:	48 8b 00             	mov    rax,QWORD PTR [rax]
  61c613:	48 89 c7             	mov    rdi,rax
  61c616:	e8 3d f7 e2 ff       	call   44bd58
  61c61b:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  61c61f:	48 89 02             	mov    QWORD PTR [rdx],rax
  61c622:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61c626:	c9                   	leave
  61c627:	c3                   	ret
