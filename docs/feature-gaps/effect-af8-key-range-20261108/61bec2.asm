  61bec2:	55                   	push   rbp
  61bec3:	48 89 e5             	mov    rbp,rsp
  61bec6:	48 83 ec 30          	sub    rsp,0x30
  61beca:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  61bece:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  61bed2:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  61bed6:	48 89 4d d0          	mov    QWORD PTR [rbp-0x30],rcx
  61beda:	eb 50                	jmp    61bf2c
  61bedc:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  61bee0:	48 89 c7             	mov    rdi,rax
  61bee3:	e8 ae ff ff ff       	call   61be96
  61bee8:	48 89 c2             	mov    rdx,rax
  61beeb:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61beef:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  61bef3:	48 89 ce             	mov    rsi,rcx
  61bef6:	48 89 c7             	mov    rdi,rax
  61bef9:	e8 aa 14 e4 ff       	call   45d3a8
  61befe:	84 c0                	test   al,al
  61bf00:	74 1a                	je     61bf1c
  61bf02:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  61bf06:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  61bf0a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  61bf0e:	48 89 c7             	mov    rdi,rax
  61bf11:	e8 72 da ff ff       	call   619988
  61bf16:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  61bf1a:	eb 10                	jmp    61bf2c
  61bf1c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  61bf20:	48 89 c7             	mov    rdi,rax
  61bf23:	e8 4e da ff ff       	call   619976
  61bf28:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  61bf2c:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  61bf31:	0f 95 c0             	setne  al
  61bf34:	84 c0                	test   al,al
  61bf36:	75 a4                	jne    61bedc
  61bf38:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  61bf3c:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  61bf40:	48 89 d6             	mov    rsi,rdx
  61bf43:	48 89 c7             	mov    rdi,rax
  61bf46:	e8 c7 e6 ff ff       	call   61a612
  61bf4b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  61bf4f:	c9                   	leave
  61bf50:	c3                   	ret
