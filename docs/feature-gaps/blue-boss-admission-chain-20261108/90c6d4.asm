  90c6d4:	55                   	push   rbp
  90c6d5:	48 89 e5             	mov    rbp,rsp
  90c6d8:	48 83 ec 30          	sub    rsp,0x30
  90c6dc:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  90c6e0:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  90c6e3:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  90c6e7:	48 89 c7             	mov    rdi,rax
  90c6ea:	e8 1f b6 cc ff       	call   5d7d0e
  90c6ef:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  90c6f3:	48 8d 90 08 0b 00 00 	lea    rdx,[rax+0xb08]
  90c6fa:	48 8d 45 d4          	lea    rax,[rbp-0x2c]
  90c6fe:	48 89 c6             	mov    rsi,rax
  90c701:	48 89 d7             	mov    rdi,rdx
  90c704:	e8 1b b6 cc ff       	call   5d7d24
  90c709:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  90c70d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  90c711:	48 05 08 0b 00 00    	add    rax,0xb08
  90c717:	48 89 c7             	mov    rdi,rax
  90c71a:	e8 2b b6 cc ff       	call   5d7d4a
  90c71f:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  90c723:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  90c727:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  90c72b:	48 89 d6             	mov    rsi,rdx
  90c72e:	48 89 c7             	mov    rdi,rax
  90c731:	e8 2e b6 cc ff       	call   5d7d64
  90c736:	84 c0                	test   al,al
  90c738:	74 11                	je     90c74b
  90c73a:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  90c73e:	48 89 c7             	mov    rdi,rax
  90c741:	e8 40 b6 cc ff       	call   5d7d86
  90c746:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  90c749:	eb 05                	jmp    90c750
  90c74b:	b8 00 00 00 00       	mov    eax,0x0
  90c750:	c9                   	leave
  90c751:	c3                   	ret
