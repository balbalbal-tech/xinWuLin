  5d8e78:	55                   	push   rbp
  5d8e79:	48 89 e5             	mov    rbp,rsp
  5d8e7c:	48 83 ec 30          	sub    rsp,0x30
  5d8e80:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5d8e84:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  5d8e88:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  5d8e8c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5d8e90:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  5d8e94:	eb 1b                	jmp    5d8eb1
  5d8e96:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d8e9a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5d8e9d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d8ea1:	48 89 d6             	mov    rsi,rdx
  5d8ea4:	48 89 c7             	mov    rdi,rax
  5d8ea7:	e8 8c 00 fd ff       	call   5a8f38
  5d8eac:	48 83 45 f8 08       	add    QWORD PTR [rbp-0x8],0x8
  5d8eb1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d8eb5:	48 3b 45 d8          	cmp    rax,QWORD PTR [rbp-0x28]
  5d8eb9:	0f 92 c0             	setb   al
  5d8ebc:	84 c0                	test   al,al
  5d8ebe:	75 d6                	jne    5d8e96
  5d8ec0:	c9                   	leave
  5d8ec1:	c3                   	ret
