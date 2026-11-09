  7ab9fa:	55                   	push   rbp
  7ab9fb:	48 89 e5             	mov    rbp,rsp
  7ab9fe:	53                   	push   rbx
  7ab9ff:	48 83 ec 18          	sub    rsp,0x18
  7aba03:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  7aba07:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  7aba0a:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  7aba0d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  7aba11:	89 d6                	mov    esi,edx
  7aba13:	48 89 c7             	mov    rdi,rax
  7aba16:	e8 7f fd ff ff       	call   7ab79a
  7aba1b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  7aba1f:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  7aba22:	48 8b 15 3f 25 6e 01 	mov    rdx,QWORD PTR [rip+0x16e253f]        # 1e8df68
  7aba29:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  7aba2c:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  7aba30:	8b 52 14             	mov    edx,DWORD PTR [rdx+0x14]
  7aba33:	48 63 d2             	movsxd rdx,edx
  7aba36:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  7aba3d:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  7aba41:	48 8d 5a 38          	lea    rbx,[rdx+0x38]
  7aba45:	41 b8 00 00 00 00    	mov    r8d,0x0
  7aba4b:	b9 00 00 00 00       	mov    ecx,0x0
  7aba50:	89 c2                	mov    edx,eax
  7aba52:	be d1 07 00 00       	mov    esi,0x7d1
  7aba57:	48 89 df             	mov    rdi,rbx
  7aba5a:	e8 95 cb f2 ff       	call   6d85f4
  7aba5f:	48 83 c4 18          	add    rsp,0x18
  7aba63:	5b                   	pop    rbx
  7aba64:	c9                   	leave
  7aba65:	c3                   	ret
