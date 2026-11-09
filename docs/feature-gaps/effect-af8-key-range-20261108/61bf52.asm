  61bf52:	55                   	push   rbp
  61bf53:	48 89 e5             	mov    rbp,rsp
  61bf56:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61bf5a:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  61bf5e:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  61bf62:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61bf66:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  61bf6a:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  61bf6d:	48 89 10             	mov    QWORD PTR [rax],rdx
  61bf70:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61bf74:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  61bf78:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  61bf7b:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  61bf7f:	c9                   	leave
  61bf80:	c3                   	ret
