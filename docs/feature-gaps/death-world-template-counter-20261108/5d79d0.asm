  5d79d0:	55                   	push   rbp
  5d79d1:	48 89 e5             	mov    rbp,rsp
  5d79d4:	48 83 ec 30          	sub    rsp,0x30
  5d79d8:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5d79dc:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  5d79df:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  5d79e2:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5d79e6:	48 89 c7             	mov    rdi,rax
  5d79e9:	e8 20 03 00 00       	call   5d7d0e
  5d79ee:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5d79f2:	48 8d 90 08 0b 00 00 	lea    rdx,[rax+0xb08]
  5d79f9:	48 8d 45 d4          	lea    rax,[rbp-0x2c]
  5d79fd:	48 89 c6             	mov    rsi,rax
  5d7a00:	48 89 d7             	mov    rdi,rdx
  5d7a03:	e8 1c 03 00 00       	call   5d7d24
  5d7a08:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5d7a0c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5d7a10:	48 05 08 0b 00 00    	add    rax,0xb08
  5d7a16:	48 89 c7             	mov    rdi,rax
  5d7a19:	e8 2c 03 00 00       	call   5d7d4a
  5d7a1e:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  5d7a22:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  5d7a26:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5d7a2a:	48 89 d6             	mov    rsi,rdx
  5d7a2d:	48 89 c7             	mov    rdi,rax
  5d7a30:	e8 2f 03 00 00       	call   5d7d64
  5d7a35:	84 c0                	test   al,al
  5d7a37:	74 2b                	je     5d7a64
  5d7a39:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5d7a3d:	48 89 c7             	mov    rdi,rax
  5d7a40:	e8 41 03 00 00       	call   5d7d86
  5d7a45:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  5d7a48:	89 50 04             	mov    DWORD PTR [rax+0x4],edx
  5d7a4b:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5d7a4f:	48 89 c7             	mov    rdi,rax
  5d7a52:	e8 2f 03 00 00       	call   5d7d86
  5d7a57:	48 8b 15 6a 6a 8b 01 	mov    rdx,QWORD PTR [rip+0x18b6a6a]        # 1e8e4c8
  5d7a5e:	8b 52 1c             	mov    edx,DWORD PTR [rdx+0x1c]
  5d7a61:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  5d7a64:	c9                   	leave
  5d7a65:	c3                   	ret
