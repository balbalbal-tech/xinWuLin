  7bfe10:	55                   	push   rbp
  7bfe11:	48 89 e5             	mov    rbp,rsp
  7bfe14:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7bfe18:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7bfe1c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  7bfe1f:	48 83 c0 20          	add    rax,0x20
  7bfe23:	c9                   	leave
  7bfe24:	c3                   	ret
