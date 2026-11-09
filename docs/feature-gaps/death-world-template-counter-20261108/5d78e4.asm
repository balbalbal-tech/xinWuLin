  5d78e4:	55                   	push   rbp
  5d78e5:	48 89 e5             	mov    rbp,rsp
  5d78e8:	48 83 c4 80          	add    rsp,0xffffffffffffff80
  5d78ec:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  5d78f0:	89 75 94             	mov    DWORD PTR [rbp-0x6c],esi
  5d78f3:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  5d78f7:	48 89 c7             	mov    rdi,rax
  5d78fa:	e8 0f 04 00 00       	call   5d7d0e
  5d78ff:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5d7903:	48 8d 90 08 0b 00 00 	lea    rdx,[rax+0xb08]
  5d790a:	48 8d 45 94          	lea    rax,[rbp-0x6c]
  5d790e:	48 89 c6             	mov    rsi,rax
  5d7911:	48 89 d7             	mov    rdi,rdx
  5d7914:	e8 0b 04 00 00       	call   5d7d24
  5d7919:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  5d791d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5d7921:	48 05 08 0b 00 00    	add    rax,0xb08
  5d7927:	48 89 c7             	mov    rdi,rax
  5d792a:	e8 1b 04 00 00       	call   5d7d4a
  5d792f:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5d7933:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  5d7937:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  5d793b:	48 89 d6             	mov    rsi,rdx
  5d793e:	48 89 c7             	mov    rdi,rax
  5d7941:	e8 1e 04 00 00       	call   5d7d64
  5d7946:	84 c0                	test   al,al
  5d7948:	74 11                	je     5d795b
  5d794a:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  5d794e:	48 89 c7             	mov    rdi,rax
  5d7951:	e8 30 04 00 00       	call   5d7d86
  5d7956:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  5d7959:	eb 72                	jmp    5d79cd
  5d795b:	c7 45 a4 00 00 00 00 	mov    DWORD PTR [rbp-0x5c],0x0
  5d7962:	c7 45 a0 00 00 00 00 	mov    DWORD PTR [rbp-0x60],0x0
  5d7969:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  5d796d:	48 8d 4d 94          	lea    rcx,[rbp-0x6c]
  5d7971:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  5d7975:	48 89 ce             	mov    rsi,rcx
  5d7978:	48 89 c7             	mov    rdi,rax
  5d797b:	e8 1c 04 00 00       	call   5d7d9c
  5d7980:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  5d7984:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5d7988:	48 89 d6             	mov    rsi,rdx
  5d798b:	48 89 c7             	mov    rdi,rax
  5d798e:	e8 37 04 00 00       	call   5d7dca
  5d7993:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5d7997:	48 8d 90 08 0b 00 00 	lea    rdx,[rax+0xb08]
  5d799e:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5d79a2:	48 89 c6             	mov    rsi,rax
  5d79a5:	48 89 d7             	mov    rdi,rdx
  5d79a8:	e8 47 04 00 00       	call   5d7df4
  5d79ad:	48 89 c1             	mov    rcx,rax
  5d79b0:	89 d0                	mov    eax,edx
  5d79b2:	48 89 4d 80          	mov    QWORD PTR [rbp-0x80],rcx
  5d79b6:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
  5d79b9:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5d79bd:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5d79c1:	0f b6 45 88          	movzx  eax,BYTE PTR [rbp-0x78]
  5d79c5:	88 45 d8             	mov    BYTE PTR [rbp-0x28],al
  5d79c8:	b8 00 00 00 00       	mov    eax,0x0
  5d79cd:	c9                   	leave
  5d79ce:	c3                   	ret
