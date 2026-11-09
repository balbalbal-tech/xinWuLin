  95680a:	55                   	push   rbp
  95680b:	48 89 e5             	mov    rbp,rsp
  95680e:	48 83 ec 20          	sub    rsp,0x20
  956812:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  956816:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  95681a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  95681e:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  956821:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  956825:	48 8b 00             	mov    rax,QWORD PTR [rax]
  956828:	48 89 c2             	mov    rdx,rax
  95682b:	48 89 d0             	mov    rax,rdx
  95682e:	48 c1 e0 02          	shl    rax,0x2
  956832:	48 01 d0             	add    rax,rdx
  956835:	48 c1 e0 02          	shl    rax,0x2
  956839:	48 01 d0             	add    rax,rdx
  95683c:	48 c1 e0 02          	shl    rax,0x2
  956840:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  956844:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  956848:	48 8d 55 f8          	lea    rdx,[rbp-0x8]
  95684c:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  956850:	48 89 d6             	mov    rsi,rdx
  956853:	48 89 c7             	mov    rdi,rax
  956856:	e8 85 ff ff ff       	call   9567e0
  95685b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  95685f:	c9                   	leave
  956860:	c3                   	ret
