  52ca72:	55                   	push   rbp
  52ca73:	48 89 e5             	mov    rbp,rsp
  52ca76:	48 83 ec 10          	sub    rsp,0x10
  52ca7a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  52ca7e:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  52ca82:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  52ca86:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  52ca8a:	48 89 d6             	mov    rsi,rdx
  52ca8d:	48 89 c7             	mov    rdi,rax
  52ca90:	e8 2f 06 00 00       	call   52d0c4
  52ca95:	c9                   	leave
  52ca96:	c3                   	ret
