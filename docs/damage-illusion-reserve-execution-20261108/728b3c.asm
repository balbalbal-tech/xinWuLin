  728b3c:	55                   	push   rbp
  728b3d:	48 89 e5             	mov    rbp,rsp
  728b40:	53                   	push   rbx
  728b41:	48 83 ec 28          	sub    rsp,0x28
  728b45:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  728b49:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  728b4c:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  728b50:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  728b53:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  728b57:	74 23                	je     728b7c
  728b59:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  728b5d:	48 05 c0 01 00 00    	add    rax,0x1c0
  728b63:	b9 00 00 00 00       	mov    ecx,0x0
  728b68:	ba 00 00 00 00       	mov    edx,0x0
  728b6d:	be 6a 01 00 00       	mov    esi,0x16a
  728b72:	48 89 c7             	mov    rdi,rax
  728b75:	e8 66 20 ee ff       	call   60abe0
  728b7a:	eb 22                	jmp    728b9e
  728b7c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  728b80:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  728b87:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  728b8a:	b9 00 00 00 00       	mov    ecx,0x0
  728b8f:	89 c2                	mov    edx,eax
  728b91:	be 6a 01 00 00       	mov    esi,0x16a
  728b96:	48 89 df             	mov    rdi,rbx
  728b99:	e8 42 20 ee ff       	call   60abe0
  728b9e:	48 83 c4 28          	add    rsp,0x28
  728ba2:	5b                   	pop    rbx
  728ba3:	c9                   	leave
  728ba4:	c3                   	ret
