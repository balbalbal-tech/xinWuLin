  955fb2:	55                   	push   rbp
  955fb3:	48 89 e5             	mov    rbp,rsp
  955fb6:	48 83 ec 20          	sub    rsp,0x20
  955fba:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  955fbe:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  955fc2:	48 8d 50 08          	lea    rdx,[rax+0x8]
  955fc6:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  955fca:	48 89 d6             	mov    rsi,rdx
  955fcd:	48 89 c7             	mov    rdi,rax
  955fd0:	e8 0b 08 00 00       	call   9567e0
  955fd5:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955fd9:	c9                   	leave
  955fda:	c3                   	ret
