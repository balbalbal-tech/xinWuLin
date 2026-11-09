  71ae6c:	55                   	push   rbp
  71ae6d:	48 89 e5             	mov    rbp,rsp
  71ae70:	53                   	push   rbx
  71ae71:	48 83 ec 28          	sub    rsp,0x28
  71ae75:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  71ae79:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  71ae7c:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  71ae80:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  71ae83:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  71ae87:	74 25                	je     71aeae
  71ae89:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71ae8c:	89 c2                	mov    edx,eax
  71ae8e:	f7 da                	neg    edx
  71ae90:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71ae94:	48 05 c0 01 00 00    	add    rax,0x1c0
  71ae9a:	b9 01 00 00 00       	mov    ecx,0x1
  71ae9f:	be b5 00 00 00       	mov    esi,0xb5
  71aea4:	48 89 c7             	mov    rdi,rax
  71aea7:	e8 34 fd ee ff       	call   60abe0
  71aeac:	eb 22                	jmp    71aed0
  71aeae:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71aeb2:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  71aeb9:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71aebc:	b9 01 00 00 00       	mov    ecx,0x1
  71aec1:	89 c2                	mov    edx,eax
  71aec3:	be b5 00 00 00       	mov    esi,0xb5
  71aec8:	48 89 df             	mov    rdi,rbx
  71aecb:	e8 10 fd ee ff       	call   60abe0
  71aed0:	48 83 c4 28          	add    rsp,0x28
  71aed4:	5b                   	pop    rbx
  71aed5:	c9                   	leave
  71aed6:	c3                   	ret
