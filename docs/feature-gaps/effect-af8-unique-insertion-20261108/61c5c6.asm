  61c5c6:	55                   	push   rbp
  61c5c7:	48 89 e5             	mov    rbp,rsp
  61c5ca:	48 83 ec 10          	sub    rsp,0x10
  61c5ce:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61c5d2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61c5d6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  61c5d9:	48 89 c7             	mov    rdi,rax
  61c5dc:	e8 17 fa e2 ff       	call   44bff8
  61c5e1:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  61c5e5:	48 89 02             	mov    QWORD PTR [rdx],rax
  61c5e8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61c5ec:	c9                   	leave
  61c5ed:	c3                   	ret
