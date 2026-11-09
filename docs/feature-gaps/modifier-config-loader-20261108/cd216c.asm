  cd216c:	55                   	push   rbp
  cd216d:	48 89 e5             	mov    rbp,rsp
  cd2170:	48 83 ec 30          	sub    rsp,0x30
  cd2174:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  cd2178:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  cd217c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  cd2180:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  cd2184:	48 89 d6             	mov    rsi,rdx
  cd2187:	48 89 c7             	mov    rdi,rax
  cd218a:	e8 f1 01 00 00       	call   cd2380
  cd218f:	48 89 c1             	mov    rcx,rax
  cd2192:	89 d0                	mov    eax,edx
  cd2194:	48 89 4d d0          	mov    QWORD PTR [rbp-0x30],rcx
  cd2198:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  cd219b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  cd219f:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  cd21a3:	0f b6 45 d8          	movzx  eax,BYTE PTR [rbp-0x28]
  cd21a7:	88 45 f8             	mov    BYTE PTR [rbp-0x8],al
  cd21aa:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  cd21ae:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  cd21b1:	c9                   	leave
  cd21b2:	c3                   	ret
