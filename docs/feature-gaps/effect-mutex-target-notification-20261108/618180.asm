  618180:	55                   	push   rbp
  618181:	48 89 e5             	mov    rbp,rsp
  618184:	48 83 ec 40          	sub    rsp,0x40
  618188:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  61818c:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  618190:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  618194:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  618198:	48 89 d6             	mov    rsi,rdx
  61819b:	48 89 c7             	mov    rdi,rax
  61819e:	e8 43 1d 00 00       	call   619ee6
  6181a3:	48 89 c1             	mov    rcx,rax
  6181a6:	48 89 d0             	mov    rax,rdx
  6181a9:	48 89 4d c0          	mov    QWORD PTR [rbp-0x40],rcx
  6181ad:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  6181b1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6181b5:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6181b9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6181bd:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6181c1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6181c5:	48 89 c7             	mov    rdi,rax
  6181c8:	e8 1d 1f 00 00       	call   61a0ea
  6181cd:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  6181d1:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6181d5:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  6181d9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6181dd:	48 89 ce             	mov    rsi,rcx
  6181e0:	48 89 c7             	mov    rdi,rax
  6181e3:	e8 14 1f 00 00       	call   61a0fc
  6181e8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6181ec:	48 89 c7             	mov    rdi,rax
  6181ef:	e8 f6 1e 00 00       	call   61a0ea
  6181f4:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  6181f8:	48 89 d1             	mov    rcx,rdx
  6181fb:	48 29 c1             	sub    rcx,rax
  6181fe:	48 89 c8             	mov    rax,rcx
  618201:	c9                   	leave
  618202:	c3                   	ret
