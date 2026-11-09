  72687c:	55                   	push   rbp
  72687d:	48 89 e5             	mov    rbp,rsp
  726880:	53                   	push   rbx
  726881:	48 83 ec 28          	sub    rsp,0x28
  726885:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  726889:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  72688c:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  726890:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  726893:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  726897:	0f 8e 8e 00 00 00    	jle    72692b
  72689d:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  7268a1:	74 64                	je     726907
  7268a3:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  7268a6:	89 c2                	mov    edx,eax
  7268a8:	f7 da                	neg    edx
  7268aa:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7268ae:	48 05 c0 01 00 00    	add    rax,0x1c0
  7268b4:	b9 01 00 00 00       	mov    ecx,0x1
  7268b9:	be 43 01 00 00       	mov    esi,0x143
  7268be:	48 89 c7             	mov    rdi,rax
  7268c1:	e8 1a 43 ee ff       	call   60abe0
  7268c6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7268ca:	48 05 c0 01 00 00    	add    rax,0x1c0
  7268d0:	be 43 01 00 00       	mov    esi,0x143
  7268d5:	48 89 c7             	mov    rdi,rax
  7268d8:	e8 5d df da ff       	call   4d483a
  7268dd:	c1 e8 1f             	shr    eax,0x1f
  7268e0:	84 c0                	test   al,al
  7268e2:	74 48                	je     72692c
  7268e4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7268e8:	48 05 c0 01 00 00    	add    rax,0x1c0
  7268ee:	b9 00 00 00 00       	mov    ecx,0x0
  7268f3:	ba 00 00 00 00       	mov    edx,0x0
  7268f8:	be 43 01 00 00       	mov    esi,0x143
  7268fd:	48 89 c7             	mov    rdi,rax
  726900:	e8 db 42 ee ff       	call   60abe0
  726905:	eb 25                	jmp    72692c
  726907:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72690b:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  726912:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  726915:	b9 01 00 00 00       	mov    ecx,0x1
  72691a:	89 c2                	mov    edx,eax
  72691c:	be 43 01 00 00       	mov    esi,0x143
  726921:	48 89 df             	mov    rdi,rbx
  726924:	e8 b7 42 ee ff       	call   60abe0
  726929:	eb 01                	jmp    72692c
  72692b:	90                   	nop
  72692c:	48 83 c4 28          	add    rsp,0x28
  726930:	5b                   	pop    rbx
  726931:	c9                   	leave
  726932:	c3                   	ret
