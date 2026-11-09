  52cf82:	55                   	push   rbp
  52cf83:	48 89 e5             	mov    rbp,rsp
  52cf86:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  52cf8a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  52cf8e:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  52cf92:	48 89 c2             	mov    rdx,rax
  52cf95:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  52cf99:	48 8b 00             	mov    rax,QWORD PTR [rax]
  52cf9c:	48 89 d1             	mov    rcx,rdx
  52cf9f:	48 29 c1             	sub    rcx,rax
  52cfa2:	48 89 c8             	mov    rax,rcx
  52cfa5:	48 89 c2             	mov    rdx,rax
  52cfa8:	48 c1 fa 02          	sar    rdx,0x2
  52cfac:	48 b8 3d cf f3 3c cf 	movabs rax,0xcf3cf3cf3cf3cf3d
  52cfb3:	f3 3c cf
  52cfb6:	48 0f af c2          	imul   rax,rdx
  52cfba:	c9                   	leave
  52cfbb:	c3                   	ret
