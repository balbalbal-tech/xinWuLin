Static verified ELF disassembly; nearest-symbol annotations removed.

  6ef994:	55                   	push   rbp
  6ef995:	48 89 e5             	mov    rbp,rsp
  6ef998:	48 83 ec 20          	sub    rsp,0x20
  6ef99c:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6ef9a0:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  6ef9a4:	48 c7 45 f8 00 00 00 	mov    QWORD PTR [rbp-0x8],0x0
  6ef9ab:	00 
  6ef9ac:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6ef9b0:	48 89 c7             	mov    rdi,rax
  6ef9b3:	e8 f0 29 e0 ff       	call   4f23a8
  6ef9b8:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  6ef9bc:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  6ef9c1:	74 67                	je     6efa2a
  6ef9c3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6ef9c7:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  6ef9ca:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6ef9ce:	89 50 18             	mov    DWORD PTR [rax+0x18],edx
  6ef9d1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6ef9d5:	48 8d 48 1c          	lea    rcx,[rax+0x1c]
  6ef9d9:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6ef9dd:	48 83 c0 1c          	add    rax,0x1c
  6ef9e1:	ba 0c 00 00 00       	mov    edx,0xc
  6ef9e6:	48 89 ce             	mov    rsi,rcx
  6ef9e9:	48 89 c7             	mov    rdi,rax
  6ef9ec:	e8 d7 c5 d5 ff       	call   44bfc8
  6ef9f1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6ef9f5:	48 89 c7             	mov    rdi,rax
  6ef9f8:	e8 47 29 e0 ff       	call   4f2344
  6ef9fd:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  6efa02:	74 17                	je     6efa1b
  6efa04:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6efa08:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6efa0b:	48 83 c0 08          	add    rax,0x8
  6efa0f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6efa12:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  6efa16:	48 89 d7             	mov    rdi,rdx
  6efa19:	ff d0                	call   rax
  6efa1b:	48 c7 45 f8 00 00 00 	mov    QWORD PTR [rbp-0x8],0x0
  6efa22:	00 
  6efa23:	b8 01 00 00 00       	mov    eax,0x1
  6efa28:	eb 05                	jmp    6efa2f
  6efa2a:	b8 00 00 00 00       	mov    eax,0x0
  6efa2f:	c9                   	leave
  6efa30:	c3                   	ret
