  71efc0:	55                   	push   rbp
  71efc1:	48 89 e5             	mov    rbp,rsp
  71efc4:	53                   	push   rbx
  71efc5:	48 83 ec 28          	sub    rsp,0x28
  71efc9:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  71efcd:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  71efd0:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  71efd4:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  71efd7:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  71efdb:	74 25                	je     71f002
  71efdd:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71efe0:	89 c2                	mov    edx,eax
  71efe2:	f7 da                	neg    edx
  71efe4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71efe8:	48 05 c0 01 00 00    	add    rax,0x1c0
  71efee:	b9 01 00 00 00       	mov    ecx,0x1
  71eff3:	be e0 00 00 00       	mov    esi,0xe0
  71eff8:	48 89 c7             	mov    rdi,rax
  71effb:	e8 e0 bb ee ff       	call   60abe0
  71f000:	eb 22                	jmp    71f024
  71f002:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71f006:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  71f00d:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71f010:	b9 01 00 00 00       	mov    ecx,0x1
  71f015:	89 c2                	mov    edx,eax
  71f017:	be e0 00 00 00       	mov    esi,0xe0
  71f01c:	48 89 df             	mov    rdi,rbx
  71f01f:	e8 bc bb ee ff       	call   60abe0
  71f024:	48 83 c4 28          	add    rsp,0x28
  71f028:	5b                   	pop    rbx
  71f029:	c9                   	leave
  71f02a:	c3                   	ret
