  f55e84:	55                   	push   rbp
  f55e85:	48 89 e5             	mov    rbp,rsp
  f55e88:	48 83 ec 10          	sub    rsp,0x10
  f55e8c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f55e90:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  f55e93:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  f55e96:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f55e9a:	89 d6                	mov    esi,edx
  f55e9c:	48 89 c7             	mov    rdi,rax
  f55e9f:	e8 30 fe ff ff       	call   f55cd4
  f55ea4:	89 c2                	mov    edx,eax
  f55ea6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f55eaa:	89 d6                	mov    esi,edx
  f55eac:	48 89 c7             	mov    rdi,rax
  f55eaf:	e8 13 ff ff ff       	call   f55dc7
  f55eb4:	c9                   	leave
  f55eb5:	c3                   	ret
