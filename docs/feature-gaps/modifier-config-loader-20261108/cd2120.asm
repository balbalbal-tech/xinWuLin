  cd2120:	55                   	push   rbp
  cd2121:	48 89 e5             	mov    rbp,rsp
  cd2124:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  cd2128:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  cd212c:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  cd2130:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  cd2134:	8b 10                	mov    edx,DWORD PTR [rax]
  cd2136:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  cd213a:	89 10                	mov    DWORD PTR [rax],edx
  cd213c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  cd2140:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  cd2144:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  cd2147:	48 89 48 04          	mov    QWORD PTR [rax+0x4],rcx
  cd214b:	48 8b 4a 08          	mov    rcx,QWORD PTR [rdx+0x8]
  cd214f:	48 89 48 0c          	mov    QWORD PTR [rax+0xc],rcx
  cd2153:	48 8b 4a 10          	mov    rcx,QWORD PTR [rdx+0x10]
  cd2157:	48 89 48 14          	mov    QWORD PTR [rax+0x14],rcx
  cd215b:	48 8b 4a 18          	mov    rcx,QWORD PTR [rdx+0x18]
  cd215f:	48 89 48 1c          	mov    QWORD PTR [rax+0x1c],rcx
  cd2163:	0f b6 52 20          	movzx  edx,BYTE PTR [rdx+0x20]
  cd2167:	88 50 24             	mov    BYTE PTR [rax+0x24],dl
  cd216a:	c9                   	leave
  cd216b:	c3                   	ret
