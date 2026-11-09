  71f098:	55                   	push   rbp
  71f099:	48 89 e5             	mov    rbp,rsp
  71f09c:	53                   	push   rbx
  71f09d:	48 83 ec 28          	sub    rsp,0x28
  71f0a1:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  71f0a5:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  71f0a8:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  71f0ac:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  71f0af:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  71f0b3:	74 25                	je     71f0da
  71f0b5:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71f0b8:	89 c2                	mov    edx,eax
  71f0ba:	f7 da                	neg    edx
  71f0bc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71f0c0:	48 05 c0 01 00 00    	add    rax,0x1c0
  71f0c6:	b9 01 00 00 00       	mov    ecx,0x1
  71f0cb:	be e1 00 00 00       	mov    esi,0xe1
  71f0d0:	48 89 c7             	mov    rdi,rax
  71f0d3:	e8 08 bb ee ff       	call   60abe0
  71f0d8:	eb 22                	jmp    71f0fc
  71f0da:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71f0de:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  71f0e5:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71f0e8:	b9 01 00 00 00       	mov    ecx,0x1
  71f0ed:	89 c2                	mov    edx,eax
  71f0ef:	be e1 00 00 00       	mov    esi,0xe1
  71f0f4:	48 89 df             	mov    rdi,rbx
  71f0f7:	e8 e4 ba ee ff       	call   60abe0
  71f0fc:	48 83 c4 28          	add    rsp,0x28
  71f100:	5b                   	pop    rbx
  71f101:	c9                   	leave
  71f102:	c3                   	ret
