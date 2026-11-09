  60eb36:	55                   	push   rbp
  60eb37:	48 89 e5             	mov    rbp,rsp
  60eb3a:	53                   	push   rbx
  60eb3b:	48 83 ec 38          	sub    rsp,0x38
  60eb3f:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  60eb43:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  60eb46:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60eb4a:	48 8d 90 e8 0b 00 00 	lea    rdx,[rax+0xbe8]
  60eb51:	48 8d 45 c4          	lea    rax,[rbp-0x3c]
  60eb55:	48 89 c6             	mov    rsi,rax
  60eb58:	48 89 d7             	mov    rdi,rdx
  60eb5b:	e8 e4 66 ee ff       	call   4f5244
  60eb60:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60eb64:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60eb68:	48 05 e8 0b 00 00    	add    rax,0xbe8
  60eb6e:	48 89 c7             	mov    rdi,rax
  60eb71:	e8 f4 66 ee ff       	call   4f526a
  60eb76:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  60eb7a:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  60eb7e:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  60eb82:	48 89 d6             	mov    rsi,rdx
  60eb85:	48 89 c7             	mov    rdi,rax
  60eb88:	e8 19 86 00 00       	call   6171a6
  60eb8d:	84 c0                	test   al,al
  60eb8f:	0f 84 ac 00 00 00    	je     60ec41
  60eb95:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  60eb9c:	eb 60                	jmp    60ebfe
  60eb9e:	8b 5d ec             	mov    ebx,DWORD PTR [rbp-0x14]
  60eba1:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  60eba5:	48 89 c7             	mov    rdi,rax
  60eba8:	e8 f9 66 ee ff       	call   4f52a6
  60ebad:	48 83 c0 08          	add    rax,0x8
  60ebb1:	48 89 de             	mov    rsi,rbx
  60ebb4:	48 89 c7             	mov    rdi,rax
  60ebb7:	e8 26 62 ec ff       	call   4d4de2
  60ebbc:	8b 10                	mov    edx,DWORD PTR [rax]
  60ebbe:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  60ebc1:	39 c2                	cmp    edx,eax
  60ebc3:	0f 95 c0             	setne  al
  60ebc6:	84 c0                	test   al,al
  60ebc8:	74 30                	je     60ebfa
  60ebca:	8b 5d ec             	mov    ebx,DWORD PTR [rbp-0x14]
  60ebcd:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  60ebd1:	48 89 c7             	mov    rdi,rax
  60ebd4:	e8 cd 66 ee ff       	call   4f52a6
  60ebd9:	48 83 c0 08          	add    rax,0x8
  60ebdd:	48 89 de             	mov    rsi,rbx
  60ebe0:	48 89 c7             	mov    rdi,rax
  60ebe3:	e8 fa 61 ec ff       	call   4d4de2
  60ebe8:	8b 00                	mov    eax,DWORD PTR [rax]
  60ebea:	89 c2                	mov    edx,eax
  60ebec:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60ebf0:	89 d6                	mov    esi,edx
  60ebf2:	48 89 c7             	mov    rdi,rax
  60ebf5:	e8 d2 c9 ff ff       	call   60b5cc
  60ebfa:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  60ebfe:	8b 5d ec             	mov    ebx,DWORD PTR [rbp-0x14]
  60ec01:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  60ec05:	48 89 c7             	mov    rdi,rax
  60ec08:	e8 99 66 ee ff       	call   4f52a6
  60ec0d:	48 83 c0 08          	add    rax,0x8
  60ec11:	48 89 c7             	mov    rdi,rax
  60ec14:	e8 9f 61 ec ff       	call   4d4db8
  60ec19:	48 39 c3             	cmp    rbx,rax
  60ec1c:	0f 92 c0             	setb   al
  60ec1f:	84 c0                	test   al,al
  60ec21:	0f 85 77 ff ff ff    	jne    60eb9e
  60ec27:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60ec2b:	48 8d 90 e8 0b 00 00 	lea    rdx,[rax+0xbe8]
  60ec32:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60ec36:	48 89 c6             	mov    rsi,rax
  60ec39:	48 89 d7             	mov    rdi,rdx
  60ec3c:	e8 87 85 00 00       	call   6171c8
  60ec41:	48 83 c4 38          	add    rsp,0x38
  60ec45:	5b                   	pop    rbx
  60ec46:	c9                   	leave
  60ec47:	c3                   	ret
