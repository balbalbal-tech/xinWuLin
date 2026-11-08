  60ca00:	55                   	push   rbp
  60ca01:	48 89 e5             	mov    rbp,rsp
  60ca04:	48 83 ec 30          	sub    rsp,0x30
  60ca08:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  60ca0c:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  60ca0f:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  60ca13:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60ca17:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60ca1e:	48 89 c7             	mov    rdi,rax
  60ca21:	e8 6e 31 ff ff       	call   5ffb94
  60ca26:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  60ca2a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60ca2e:	48 89 c7             	mov    rdi,rax
  60ca31:	e8 72 59 ee ff       	call   4f23a8
  60ca36:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  60ca3a:	eb 4b                	jmp    60ca87
  60ca3c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60ca40:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60ca43:	85 c0                	test   eax,eax
  60ca45:	74 0c                	je     60ca53
  60ca47:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60ca4b:	0f b6 40 37          	movzx  eax,BYTE PTR [rax+0x37]
  60ca4f:	84 c0                	test   al,al
  60ca51:	74 12                	je     60ca65
  60ca53:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60ca57:	48 89 c7             	mov    rdi,rax
  60ca5a:	e8 ad 58 ee ff       	call   4f230c
  60ca5f:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  60ca63:	eb 22                	jmp    60ca87
  60ca65:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60ca69:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60ca6c:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  60ca6f:	75 06                	jne    60ca77
  60ca71:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60ca75:	eb 21                	jmp    60ca98
  60ca77:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60ca7b:	48 89 c7             	mov    rdi,rax
  60ca7e:	e8 89 58 ee ff       	call   4f230c
  60ca83:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  60ca87:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  60ca8c:	0f 95 c0             	setne  al
  60ca8f:	84 c0                	test   al,al
  60ca91:	75 a9                	jne    60ca3c
  60ca93:	b8 00 00 00 00       	mov    eax,0x0
  60ca98:	c9                   	leave
  60ca99:	c3                   	ret
