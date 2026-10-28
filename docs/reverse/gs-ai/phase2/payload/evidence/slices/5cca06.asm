# Bounded decoded slice; enclosing FDE 5c5d52..5cdbf8; not a full function
  5cc95d:	74 07                	je     5cc966
  5cc95f:	b8 08 00 00 00       	mov    eax,0x8
  5cc964:	eb 05                	jmp    5cc96b
  5cc966:	b8 09 00 00 00       	mov    eax,0x9
  5cc96b:	89 85 60 ff ff ff    	mov    DWORD PTR [rbp-0xa0],eax
  5cc971:	8b 85 60 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa0]
  5cc977:	48 89 c2             	mov    rdx,rax
  5cc97a:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc981:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cc988:	41 b9 01 00 00 00    	mov    r9d,0x1
  5cc98e:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cc994:	b9 00 00 00 00       	mov    ecx,0x0
  5cc999:	be 0c 00 00 00       	mov    esi,0xc
  5cc99e:	48 89 c7             	mov    rdi,rax
  5cc9a1:	e8 0a e8 fd ff       	call   5ab1b0
  5cc9a6:	c7 85 64 ff ff ff 00 	mov    DWORD PTR [rbp-0x9c],0x0
  5cc9ad:	00 00 00 
  5cc9b0:	e9 d0 02 00 00       	jmp    5ccc85
  5cc9b5:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  5cc9bb:	48 98                	cdqe
  5cc9bd:	8b 84 85 f0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x410]
  5cc9c4:	85 c0                	test   eax,eax
  5cc9c6:	0f 8e b2 02 00 00    	jle    5ccc7e
  5cc9cc:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  5cc9d2:	48 98                	cdqe
  5cc9d4:	8b 84 85 f0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x410]
  5cc9db:	89 c2                	mov    edx,eax
  5cc9dd:	f7 da                	neg    edx
  5cc9df:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  5cc9e5:	48 98                	cdqe
  5cc9e7:	8b 84 85 d0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5cc9ee:	48 8b 8d f8 f8 ff ff 	mov    rcx,QWORD PTR [rbp-0x708]
  5cc9f5:	48 8d 99 c0 01 00 00 	lea    rbx,[rcx+0x1c0]
  5cc9fc:	b9 01 00 00 00       	mov    ecx,0x1
  5cca01:	89 c6                	mov    esi,eax
  5cca03:	48 89 df             	mov    rdi,rbx
  5cca06:	e8 d5 e1 03 00       	call   60abe0
  5cca0b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cca12:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cca18:	be f3 00 00 00       	mov    esi,0xf3
  5cca1d:	48 89 c7             	mov    rdi,rax
  5cca20:	e8 15 7e f0 ff       	call   4d483a
  5cca25:	89 85 68 ff ff ff    	mov    DWORD PTR [rbp-0x98],eax
  5cca2b:	8b 85 68 ff ff ff    	mov    eax,DWORD PTR [rbp-0x98]
  5cca31:	25 ff ff 00 00       	and    eax,0xffff
  5cca36:	89 85 6c ff ff ff    	mov    DWORD PTR [rbp-0x94],eax
  5cca3c:	8b 85 68 ff ff ff    	mov    eax,DWORD PTR [rbp-0x98]
  5cca42:	c1 f8 10             	sar    eax,0x10
  5cca45:	25 ff 00 00 00       	and    eax,0xff
  5cca4a:	89 85 70 ff ff ff    	mov    DWORD PTR [rbp-0x90],eax
  5cca50:	83 bd 70 ff ff ff 00 	cmp    DWORD PTR [rbp-0x90],0x0
  5cca57:	79 0a                	jns    5cca63
