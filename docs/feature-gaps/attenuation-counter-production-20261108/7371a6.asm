  7371a6:	55                   	push   rbp
  7371a7:	48 89 e5             	mov    rbp,rsp
  7371aa:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7371ae:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  7371b2:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  7371b6:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  7371ba:	8b 10                	mov    edx,DWORD PTR [rax]
  7371bc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7371c0:	89 10                	mov    DWORD PTR [rax],edx
  7371c2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7371c6:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  7371ca:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  7371cd:	48 89 50 04          	mov    QWORD PTR [rax+0x4],rdx
  7371d1:	c9                   	leave
  7371d2:	c3                   	ret
