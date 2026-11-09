  52cfbc:	55                   	push   rbp
  52cfbd:	48 89 e5             	mov    rbp,rsp
  52cfc0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  52cfc4:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  52cfc8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  52cfcc:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  52cfcf:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  52cfd3:	48 89 d0             	mov    rax,rdx
  52cfd6:	48 c1 e0 02          	shl    rax,0x2
  52cfda:	48 01 d0             	add    rax,rdx
  52cfdd:	48 c1 e0 02          	shl    rax,0x2
  52cfe1:	48 01 d0             	add    rax,rdx
  52cfe4:	48 c1 e0 02          	shl    rax,0x2
  52cfe8:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  52cfec:	c9                   	leave
  52cfed:	c3                   	ret
