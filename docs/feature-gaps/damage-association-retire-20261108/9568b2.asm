  9568b2:	55                   	push   rbp
  9568b3:	48 89 e5             	mov    rbp,rsp
  9568b6:	48 83 ec 10          	sub    rsp,0x10
  9568ba:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  9568be:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  9568c2:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  9568c6:	48 89 c7             	mov    rdi,rax
  9568c9:	e8 da ff ff ff       	call   9568a8
  9568ce:	c9                   	leave
  9568cf:	c3                   	ret
