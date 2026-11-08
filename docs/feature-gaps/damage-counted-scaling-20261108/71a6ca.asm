  71a6ca:	55                   	push   rbp
  71a6cb:	48 89 e5             	mov    rbp,rsp
  71a6ce:	53                   	push   rbx
  71a6cf:	48 83 ec 28          	sub    rsp,0x28
  71a6d3:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  71a6d7:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  71a6da:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  71a6de:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  71a6e1:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  71a6e5:	74 23                	je     71a70a
  71a6e7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71a6eb:	48 05 c0 01 00 00    	add    rax,0x1c0
  71a6f1:	b9 00 00 00 00       	mov    ecx,0x0
  71a6f6:	ba 00 00 00 00       	mov    edx,0x0
  71a6fb:	be a9 00 00 00       	mov    esi,0xa9
  71a700:	48 89 c7             	mov    rdi,rax
  71a703:	e8 d8 04 ef ff       	call   60abe0
  71a708:	eb 22                	jmp    71a72c
  71a70a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71a70e:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  71a715:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71a718:	b9 00 00 00 00       	mov    ecx,0x0
  71a71d:	89 c2                	mov    edx,eax
  71a71f:	be a9 00 00 00       	mov    esi,0xa9
  71a724:	48 89 df             	mov    rdi,rbx
  71a727:	e8 b4 04 ef ff       	call   60abe0
  71a72c:	48 83 c4 28          	add    rsp,0x28
  71a730:	5b                   	pop    rbx
  71a731:	c9                   	leave
  71a732:	c3                   	ret
