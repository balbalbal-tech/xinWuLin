  5d7c12:	55                   	push   rbp
  5d7c13:	48 89 e5             	mov    rbp,rsp
  5d7c16:	41 54                	push   r12
  5d7c18:	53                   	push   rbx
  5d7c19:	48 83 ec 50          	sub    rsp,0x50
  5d7c1d:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  5d7c21:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5d7c25:	48 89 c7             	mov    rdi,rax
  5d7c28:	e8 2f 07 00 00       	call   5d835c
  5d7c2d:	49 89 c4             	mov    r12,rax
  5d7c30:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  5d7c34:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5d7c38:	48 89 d6             	mov    rsi,rdx
  5d7c3b:	48 89 c7             	mov    rdi,rax
  5d7c3e:	e8 e5 06 00 00       	call   5d8328
  5d7c43:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5d7c47:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5d7c4b:	48 89 d6             	mov    rsi,rdx
  5d7c4e:	48 89 c7             	mov    rdi,rax
  5d7c51:	e8 26 10 fd ff       	call   5a8c7c
  5d7c56:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  5d7c5a:	48 8d 5d d0          	lea    rbx,[rbp-0x30]
  5d7c5e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5d7c62:	4c 89 e1             	mov    rcx,r12
  5d7c65:	48 89 de             	mov    rsi,rbx
  5d7c68:	48 89 c7             	mov    rdi,rax
  5d7c6b:	e8 fa 06 00 00       	call   5d836a
  5d7c70:	eb 1f                	jmp    5d7c91
  5d7c72:	89 d3                	mov    ebx,edx
  5d7c74:	49 89 c4             	mov    r12,rax
  5d7c77:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5d7c7b:	48 89 c7             	mov    rdi,rax
  5d7c7e:	e8 13 06 00 00       	call   5d8296
  5d7c83:	4c 89 e0             	mov    rax,r12
  5d7c86:	48 63 d3             	movsxd rdx,ebx
  5d7c89:	48 89 c7             	mov    rdi,rax
  5d7c8c:	e8 97 3b e7 ff       	call   44b828
  5d7c91:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5d7c95:	48 89 c7             	mov    rdi,rax
  5d7c98:	e8 f9 05 00 00       	call   5d8296
  5d7c9d:	48 83 c4 50          	add    rsp,0x50
  5d7ca1:	5b                   	pop    rbx
  5d7ca2:	41 5c                	pop    r12
  5d7ca4:	c9                   	leave
  5d7ca5:	c3                   	ret
