  715ae6:	55                   	push   rbp
  715ae7:	48 89 e5             	mov    rbp,rsp
  715aea:	53                   	push   rbx
  715aeb:	48 83 ec 28          	sub    rsp,0x28
  715aef:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  715af3:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  715af6:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  715afa:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  715afd:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  715b01:	74 25                	je     715b28
  715b03:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  715b06:	89 c2                	mov    edx,eax
  715b08:	f7 da                	neg    edx
  715b0a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  715b0e:	48 05 c0 01 00 00    	add    rax,0x1c0
  715b14:	b9 01 00 00 00       	mov    ecx,0x1
  715b19:	be b3 00 00 00       	mov    esi,0xb3
  715b1e:	48 89 c7             	mov    rdi,rax
  715b21:	e8 ba 50 ef ff       	call   60abe0
  715b26:	eb 22                	jmp    715b4a
  715b28:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  715b2c:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  715b33:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  715b36:	b9 01 00 00 00       	mov    ecx,0x1
  715b3b:	89 c2                	mov    edx,eax
  715b3d:	be b3 00 00 00       	mov    esi,0xb3
  715b42:	48 89 df             	mov    rdi,rbx
  715b45:	e8 96 50 ef ff       	call   60abe0
  715b4a:	48 83 c4 28          	add    rsp,0x28
  715b4e:	5b                   	pop    rbx
  715b4f:	c9                   	leave
  715b50:	c3                   	ret
