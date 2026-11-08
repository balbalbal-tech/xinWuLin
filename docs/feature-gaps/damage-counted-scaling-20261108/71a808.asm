  71a808:	55                   	push   rbp
  71a809:	48 89 e5             	mov    rbp,rsp
  71a80c:	53                   	push   rbx
  71a80d:	48 83 ec 28          	sub    rsp,0x28
  71a811:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  71a815:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  71a818:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  71a81c:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  71a81f:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  71a823:	74 23                	je     71a848
  71a825:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71a829:	48 05 c0 01 00 00    	add    rax,0x1c0
  71a82f:	b9 00 00 00 00       	mov    ecx,0x0
  71a834:	ba 00 00 00 00       	mov    edx,0x0
  71a839:	be aa 00 00 00       	mov    esi,0xaa
  71a83e:	48 89 c7             	mov    rdi,rax
  71a841:	e8 9a 03 ef ff       	call   60abe0
  71a846:	eb 22                	jmp    71a86a
  71a848:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71a84c:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  71a853:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71a856:	b9 00 00 00 00       	mov    ecx,0x0
  71a85b:	89 c2                	mov    edx,eax
  71a85d:	be aa 00 00 00       	mov    esi,0xaa
  71a862:	48 89 df             	mov    rdi,rbx
  71a865:	e8 76 03 ef ff       	call   60abe0
  71a86a:	48 83 c4 28          	add    rsp,0x28
  71a86e:	5b                   	pop    rbx
  71a86f:	c9                   	leave
  71a870:	c3                   	ret
