  71a4b2:	55                   	push   rbp
  71a4b3:	48 89 e5             	mov    rbp,rsp
  71a4b6:	53                   	push   rbx
  71a4b7:	48 83 ec 28          	sub    rsp,0x28
  71a4bb:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  71a4bf:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  71a4c2:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  71a4c6:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  71a4c9:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  71a4cd:	7e 4d                	jle    71a51c
  71a4cf:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  71a4d3:	74 23                	je     71a4f8
  71a4d5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71a4d9:	48 05 c0 01 00 00    	add    rax,0x1c0
  71a4df:	b9 00 00 00 00       	mov    ecx,0x0
  71a4e4:	ba 00 00 00 00       	mov    edx,0x0
  71a4e9:	be 6d 01 00 00       	mov    esi,0x16d
  71a4ee:	48 89 c7             	mov    rdi,rax
  71a4f1:	e8 ea 06 ef ff       	call   60abe0
  71a4f6:	eb 25                	jmp    71a51d
  71a4f8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71a4fc:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  71a503:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71a506:	b9 00 00 00 00       	mov    ecx,0x0
  71a50b:	89 c2                	mov    edx,eax
  71a50d:	be 6d 01 00 00       	mov    esi,0x16d
  71a512:	48 89 df             	mov    rdi,rbx
  71a515:	e8 c6 06 ef ff       	call   60abe0
  71a51a:	eb 01                	jmp    71a51d
  71a51c:	90                   	nop
  71a51d:	48 83 c4 28          	add    rsp,0x28
  71a521:	5b                   	pop    rbx
  71a522:	c9                   	leave
  71a523:	c3                   	ret
