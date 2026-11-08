  71ef54:	55                   	push   rbp
  71ef55:	48 89 e5             	mov    rbp,rsp
  71ef58:	53                   	push   rbx
  71ef59:	48 83 ec 28          	sub    rsp,0x28
  71ef5d:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  71ef61:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  71ef64:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  71ef68:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  71ef6b:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  71ef6f:	74 25                	je     71ef96
  71ef71:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71ef74:	89 c2                	mov    edx,eax
  71ef76:	f7 da                	neg    edx
  71ef78:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71ef7c:	48 05 c0 01 00 00    	add    rax,0x1c0
  71ef82:	b9 01 00 00 00       	mov    ecx,0x1
  71ef87:	be df 00 00 00       	mov    esi,0xdf
  71ef8c:	48 89 c7             	mov    rdi,rax
  71ef8f:	e8 4c bc ee ff       	call   60abe0
  71ef94:	eb 22                	jmp    71efb8
  71ef96:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71ef9a:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  71efa1:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71efa4:	b9 01 00 00 00       	mov    ecx,0x1
  71efa9:	89 c2                	mov    edx,eax
  71efab:	be df 00 00 00       	mov    esi,0xdf
  71efb0:	48 89 df             	mov    rdi,rbx
  71efb3:	e8 28 bc ee ff       	call   60abe0
  71efb8:	48 83 c4 28          	add    rsp,0x28
  71efbc:	5b                   	pop    rbx
  71efbd:	c9                   	leave
  71efbe:	c3                   	ret
