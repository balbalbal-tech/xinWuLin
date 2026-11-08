  61878e:	55                   	push   rbp
  61878f:	48 89 e5             	mov    rbp,rsp
  618792:	53                   	push   rbx
  618793:	48 83 ec 18          	sub    rsp,0x18
  618797:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  61879b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61879f:	48 89 c7             	mov    rdi,rax
  6187a2:	e8 9d f5 ff ff       	call   617d44
  6187a7:	48 89 c2             	mov    rdx,rax
  6187aa:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6187ae:	48 89 d6             	mov    rsi,rdx
  6187b1:	48 89 c7             	mov    rdi,rax
  6187b4:	e8 21 f5 ff ff       	call   617cda
  6187b9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6187bd:	48 89 c7             	mov    rdi,rax
  6187c0:	e8 47 1d 00 00       	call   61a50c
  6187c5:	48 89 c3             	mov    rbx,rax
  6187c8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6187cc:	48 89 c7             	mov    rdi,rax
  6187cf:	e8 26 1d 00 00       	call   61a4fa
  6187d4:	48 89 03             	mov    QWORD PTR [rbx],rax
  6187d7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6187db:	48 89 c7             	mov    rdi,rax
  6187de:	e8 3b 1d 00 00       	call   61a51e
  6187e3:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  6187ea:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6187ee:	48 89 c7             	mov    rdi,rax
  6187f1:	e8 3a 1d 00 00       	call   61a530
  6187f6:	48 89 c3             	mov    rbx,rax
  6187f9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6187fd:	48 89 c7             	mov    rdi,rax
  618800:	e8 f5 1c 00 00       	call   61a4fa
  618805:	48 89 03             	mov    QWORD PTR [rbx],rax
  618808:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61880c:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  618813:	00
  618814:	48 83 c4 18          	add    rsp,0x18
  618818:	5b                   	pop    rbx
  618819:	c9                   	leave
  61881a:	c3                   	ret
