  71a79e:	55                   	push   rbp
  71a79f:	48 89 e5             	mov    rbp,rsp
  71a7a2:	53                   	push   rbx
  71a7a3:	48 83 ec 28          	sub    rsp,0x28
  71a7a7:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  71a7ab:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  71a7ae:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  71a7b2:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  71a7b5:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  71a7b9:	74 23                	je     71a7de
  71a7bb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71a7bf:	48 05 c0 01 00 00    	add    rax,0x1c0
  71a7c5:	b9 00 00 00 00       	mov    ecx,0x0
  71a7ca:	ba 00 00 00 00       	mov    edx,0x0
  71a7cf:	be dd 01 00 00       	mov    esi,0x1dd
  71a7d4:	48 89 c7             	mov    rdi,rax
  71a7d7:	e8 04 04 ef ff       	call   60abe0
  71a7dc:	eb 22                	jmp    71a800
  71a7de:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71a7e2:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  71a7e9:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71a7ec:	b9 00 00 00 00       	mov    ecx,0x0
  71a7f1:	89 c2                	mov    edx,eax
  71a7f3:	be dd 01 00 00       	mov    esi,0x1dd
  71a7f8:	48 89 df             	mov    rdi,rbx
  71a7fb:	e8 e0 03 ef ff       	call   60abe0
  71a800:	48 83 c4 28          	add    rsp,0x28
  71a804:	5b                   	pop    rbx
  71a805:	c9                   	leave
  71a806:	c3                   	ret
