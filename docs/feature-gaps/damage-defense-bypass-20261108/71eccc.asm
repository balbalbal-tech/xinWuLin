  71eccc:	55                   	push   rbp
  71eccd:	48 89 e5             	mov    rbp,rsp
  71ecd0:	53                   	push   rbx
  71ecd1:	48 83 ec 28          	sub    rsp,0x28
  71ecd5:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  71ecd9:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  71ecdc:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  71ece0:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  71ece3:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  71ece7:	74 25                	je     71ed0e
  71ece9:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71ecec:	89 c2                	mov    edx,eax
  71ecee:	f7 da                	neg    edx
  71ecf0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71ecf4:	48 05 c0 01 00 00    	add    rax,0x1c0
  71ecfa:	b9 01 00 00 00       	mov    ecx,0x1
  71ecff:	be da 00 00 00       	mov    esi,0xda
  71ed04:	48 89 c7             	mov    rdi,rax
  71ed07:	e8 d4 be ee ff       	call   60abe0
  71ed0c:	eb 22                	jmp    71ed30
  71ed0e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71ed12:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  71ed19:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71ed1c:	b9 01 00 00 00       	mov    ecx,0x1
  71ed21:	89 c2                	mov    edx,eax
  71ed23:	be da 00 00 00       	mov    esi,0xda
  71ed28:	48 89 df             	mov    rdi,rbx
  71ed2b:	e8 b0 be ee ff       	call   60abe0
  71ed30:	48 83 c4 28          	add    rsp,0x28
  71ed34:	5b                   	pop    rbx
  71ed35:	c9                   	leave
  71ed36:	c3                   	ret
