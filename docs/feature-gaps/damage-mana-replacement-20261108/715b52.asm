  715b52:	55                   	push   rbp
  715b53:	48 89 e5             	mov    rbp,rsp
  715b56:	53                   	push   rbx
  715b57:	48 83 ec 28          	sub    rsp,0x28
  715b5b:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  715b5f:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  715b62:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  715b66:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  715b69:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  715b6d:	74 25                	je     715b94
  715b6f:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  715b72:	89 c2                	mov    edx,eax
  715b74:	f7 da                	neg    edx
  715b76:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  715b7a:	48 05 c0 01 00 00    	add    rax,0x1c0
  715b80:	b9 01 00 00 00       	mov    ecx,0x1
  715b85:	be b4 00 00 00       	mov    esi,0xb4
  715b8a:	48 89 c7             	mov    rdi,rax
  715b8d:	e8 4e 50 ef ff       	call   60abe0
  715b92:	eb 22                	jmp    715bb6
  715b94:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  715b98:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  715b9f:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  715ba2:	b9 01 00 00 00       	mov    ecx,0x1
  715ba7:	89 c2                	mov    edx,eax
  715ba9:	be b4 00 00 00       	mov    esi,0xb4
  715bae:	48 89 df             	mov    rdi,rbx
  715bb1:	e8 2a 50 ef ff       	call   60abe0
  715bb6:	48 83 c4 28          	add    rsp,0x28
  715bba:	5b                   	pop    rbx
  715bbb:	c9                   	leave
  715bbc:	c3                   	ret
