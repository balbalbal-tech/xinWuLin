  61d138:	55                   	push   rbp
  61d139:	48 89 e5             	mov    rbp,rsp
  61d13c:	48 83 ec 10          	sub    rsp,0x10
  61d140:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61d144:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61d148:	48 8b 00             	mov    rax,QWORD PTR [rax]
  61d14b:	48 89 c7             	mov    rdi,rax
  61d14e:	e8 b5 e3 e2 ff       	call   44b508
  61d153:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  61d157:	48 89 02             	mov    QWORD PTR [rdx],rax
  61d15a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61d15e:	c9                   	leave
  61d15f:	c3                   	ret
