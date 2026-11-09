  61d10a:	55                   	push   rbp
  61d10b:	48 89 e5             	mov    rbp,rsp
  61d10e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61d112:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  61d116:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  61d11a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61d11e:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  61d122:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  61d125:	48 89 10             	mov    QWORD PTR [rax],rdx
  61d128:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61d12c:	0f b6 10             	movzx  edx,BYTE PTR [rax]
  61d12f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61d133:	88 50 08             	mov    BYTE PTR [rax+0x8],dl
  61d136:	c9                   	leave
  61d137:	c3                   	ret
