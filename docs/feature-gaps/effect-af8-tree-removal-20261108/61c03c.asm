  61c03c:	55                   	push   rbp
  61c03d:	48 89 e5             	mov    rbp,rsp
  61c040:	48 83 ec 20          	sub    rsp,0x20
  61c044:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  61c048:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  61c04b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61c04f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  61c052:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  61c056:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61c05a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  61c05d:	48 89 c7             	mov    rdi,rax
  61c060:	e8 33 fe e2 ff       	call   44be98
  61c065:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  61c069:	48 89 02             	mov    QWORD PTR [rdx],rax
  61c06c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  61c070:	c9                   	leave
  61c071:	c3                   	ret
