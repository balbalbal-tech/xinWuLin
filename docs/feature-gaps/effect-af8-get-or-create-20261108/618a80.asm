  618a80:	55                   	push   rbp
  618a81:	48 89 e5             	mov    rbp,rsp
  618a84:	48 83 ec 20          	sub    rsp,0x20
  618a88:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  618a8c:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  618a90:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  618a94:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  618a98:	8b 10                	mov    edx,DWORD PTR [rax]
  618a9a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  618a9e:	89 10                	mov    DWORD PTR [rax],edx
  618aa0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  618aa4:	48 8d 50 08          	lea    rdx,[rax+0x8]
  618aa8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  618aac:	48 89 c6             	mov    rsi,rax
  618aaf:	48 89 d7             	mov    rdi,rdx
  618ab2:	e8 53 ff ff ff       	call   618a0a
  618ab7:	c9                   	leave
  618ab8:	c3                   	ret
