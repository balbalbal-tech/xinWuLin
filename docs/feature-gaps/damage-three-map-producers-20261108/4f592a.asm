  4f592a:	55                   	push   rbp
  4f592b:	48 89 e5             	mov    rbp,rsp
  4f592e:	48 83 ec 30          	sub    rsp,0x30
  4f5932:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4f5936:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  4f593a:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  4f593e:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  4f5942:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  4f5946:	48 89 d6             	mov    rsi,rdx
  4f5949:	48 89 c7             	mov    rdi,rax
  4f594c:	e8 5b f6 ff ff       	call   4f4fac
  4f5951:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f5955:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  4f5959:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  4f595d:	48 89 ce             	mov    rsi,rcx
  4f5960:	48 89 c7             	mov    rdi,rax
  4f5963:	e8 16 35 00 00       	call   4f8e7e
  4f5968:	c9                   	leave
  4f5969:	c3                   	ret
