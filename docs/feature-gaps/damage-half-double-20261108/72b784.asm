  72b784:	55                   	push   rbp
  72b785:	48 89 e5             	mov    rbp,rsp
  72b788:	53                   	push   rbx
  72b789:	48 83 ec 28          	sub    rsp,0x28
  72b78d:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  72b791:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  72b794:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  72b798:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  72b79b:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  72b79f:	74 25                	je     72b7c6
  72b7a1:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  72b7a4:	89 c2                	mov    edx,eax
  72b7a6:	f7 da                	neg    edx
  72b7a8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b7ac:	48 05 c0 01 00 00    	add    rax,0x1c0
  72b7b2:	b9 01 00 00 00       	mov    ecx,0x1
  72b7b7:	be 8b 01 00 00       	mov    esi,0x18b
  72b7bc:	48 89 c7             	mov    rdi,rax
  72b7bf:	e8 1c f4 ed ff       	call   60abe0
  72b7c4:	eb 22                	jmp    72b7e8
  72b7c6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b7ca:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  72b7d1:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  72b7d4:	b9 01 00 00 00       	mov    ecx,0x1
  72b7d9:	89 c2                	mov    edx,eax
  72b7db:	be 8b 01 00 00       	mov    esi,0x18b
  72b7e0:	48 89 df             	mov    rdi,rbx
  72b7e3:	e8 f8 f3 ed ff       	call   60abe0
  72b7e8:	48 83 c4 28          	add    rsp,0x28
  72b7ec:	5b                   	pop    rbx
  72b7ed:	c9                   	leave
  72b7ee:	c3                   	ret
