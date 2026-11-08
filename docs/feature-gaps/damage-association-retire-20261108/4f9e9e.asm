  4f9e9e:	55                   	push   rbp
  4f9e9f:	48 89 e5             	mov    rbp,rsp
  4f9ea2:	48 83 ec 10          	sub    rsp,0x10
  4f9ea6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f9eaa:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4f9eae:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4f9eb2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f9eb6:	48 89 d6             	mov    rsi,rdx
  4f9eb9:	48 89 c7             	mov    rdi,rax
  4f9ebc:	e8 ed 30 00 00       	call   4fcfae
  4f9ec1:	c9                   	leave
  4f9ec2:	c3                   	ret
