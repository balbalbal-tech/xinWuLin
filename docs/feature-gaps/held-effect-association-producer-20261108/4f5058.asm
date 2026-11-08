  4f5058:	55                   	push   rbp
  4f5059:	48 89 e5             	mov    rbp,rsp
  4f505c:	48 83 ec 10          	sub    rsp,0x10
  4f5060:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f5064:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4f5068:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f506c:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  4f5070:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f5074:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4f5078:	48 39 c2             	cmp    rdx,rax
  4f507b:	74 31                	je     4f50ae
  4f507d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f5081:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  4f5085:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f5089:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4f508d:	48 89 ce             	mov    rsi,rcx
  4f5090:	48 89 c7             	mov    rdi,rax
  4f5093:	e8 82 2d 00 00       	call   4f7e1a
  4f5098:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f509c:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4f50a0:	48 8d 50 04          	lea    rdx,[rax+0x4]
  4f50a4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f50a8:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  4f50ac:	eb 22                	jmp    4f50d0
  4f50ae:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f50b2:	48 89 c7             	mov    rdi,rax
  4f50b5:	e8 28 02 00 00       	call   4f52e2
  4f50ba:	48 89 c1             	mov    rcx,rax
  4f50bd:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4f50c1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f50c5:	48 89 ce             	mov    rsi,rcx
  4f50c8:	48 89 c7             	mov    rdi,rax
  4f50cb:	e8 82 2d 00 00       	call   4f7e52
  4f50d0:	c9                   	leave
  4f50d1:	c3                   	ret
