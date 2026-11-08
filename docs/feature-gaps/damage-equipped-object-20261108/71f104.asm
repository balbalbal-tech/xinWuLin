  71f104:	55                   	push   rbp
  71f105:	48 89 e5             	mov    rbp,rsp
  71f108:	53                   	push   rbx
  71f109:	48 83 ec 28          	sub    rsp,0x28
  71f10d:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  71f111:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  71f114:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  71f118:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  71f11b:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  71f11f:	74 25                	je     71f146
  71f121:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71f124:	89 c2                	mov    edx,eax
  71f126:	f7 da                	neg    edx
  71f128:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71f12c:	48 05 c0 01 00 00    	add    rax,0x1c0
  71f132:	b9 01 00 00 00       	mov    ecx,0x1
  71f137:	be e2 00 00 00       	mov    esi,0xe2
  71f13c:	48 89 c7             	mov    rdi,rax
  71f13f:	e8 9c ba ee ff       	call   60abe0
  71f144:	eb 22                	jmp    71f168
  71f146:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71f14a:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  71f151:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71f154:	b9 01 00 00 00       	mov    ecx,0x1
  71f159:	89 c2                	mov    edx,eax
  71f15b:	be e2 00 00 00       	mov    esi,0xe2
  71f160:	48 89 df             	mov    rdi,rbx
  71f163:	e8 78 ba ee ff       	call   60abe0
  71f168:	48 83 c4 28          	add    rsp,0x28
  71f16c:	5b                   	pop    rbx
  71f16d:	c9                   	leave
  71f16e:	c3                   	ret
