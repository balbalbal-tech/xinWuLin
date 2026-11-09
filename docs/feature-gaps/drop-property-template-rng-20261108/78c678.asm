  78c678:	55                   	push   rbp
  78c679:	48 89 e5             	mov    rbp,rsp
  78c67c:	48 83 ec 50          	sub    rsp,0x50
  78c680:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  78c684:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  78c687:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  78c68a:	89 4d bc             	mov    DWORD PTR [rbp-0x44],ecx
  78c68d:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  78c691:	48 89 c7             	mov    rdi,rax
  78c694:	e8 97 65 00 00       	call   792c30
  78c699:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  78c69c:	88 45 e0             	mov    BYTE PTR [rbp-0x20],al
  78c69f:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  78c6a2:	88 45 e1             	mov    BYTE PTR [rbp-0x1f],al
  78c6a5:	0f b6 45 e0          	movzx  eax,BYTE PTR [rbp-0x20]
  78c6a9:	3c 02                	cmp    al,0x2
  78c6ab:	75 08                	jne    78c6b5
  78c6ad:	0f b6 45 e1          	movzx  eax,BYTE PTR [rbp-0x1f]
  78c6b1:	3c 0e                	cmp    al,0xe
  78c6b3:	74 10                	je     78c6c5
  78c6b5:	0f b6 45 e0          	movzx  eax,BYTE PTR [rbp-0x20]
  78c6b9:	3c 01                	cmp    al,0x1
  78c6bb:	75 10                	jne    78c6cd
  78c6bd:	0f b6 45 e1          	movzx  eax,BYTE PTR [rbp-0x1f]
  78c6c1:	3c 06                	cmp    al,0x6
  78c6c3:	75 08                	jne    78c6cd
  78c6c5:	66 c7 45 e2 01 00    	mov    WORD PTR [rbp-0x1e],0x1
  78c6cb:	eb 07                	jmp    78c6d4
  78c6cd:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  78c6d0:	66 89 45 e2          	mov    WORD PTR [rbp-0x1e],ax
  78c6d4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  78c6d8:	48 8d 50 30          	lea    rdx,[rax+0x30]
  78c6dc:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  78c6e0:	48 89 c6             	mov    rsi,rax
  78c6e3:	48 89 d7             	mov    rdi,rdx
  78c6e6:	e8 33 64 00 00       	call   792b1e
  78c6eb:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  78c6ef:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  78c6f3:	48 83 c0 30          	add    rax,0x30
  78c6f7:	48 89 c7             	mov    rdi,rax
  78c6fa:	e8 45 64 00 00       	call   792b44
  78c6ff:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  78c703:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  78c707:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  78c70b:	48 89 d6             	mov    rsi,rdx
  78c70e:	48 89 c7             	mov    rdi,rax
  78c711:	e8 48 64 00 00       	call   792b5e
  78c716:	84 c0                	test   al,al
  78c718:	74 12                	je     78c72c
  78c71a:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  78c71e:	48 89 c7             	mov    rdi,rax
  78c721:	e8 20 65 00 00       	call   792c46
  78c726:	48 83 c0 04          	add    rax,0x4
  78c72a:	eb 05                	jmp    78c731
  78c72c:	b8 00 00 00 00       	mov    eax,0x0
  78c731:	c9                   	leave
  78c732:	c3                   	ret
