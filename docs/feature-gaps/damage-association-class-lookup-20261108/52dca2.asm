  52dca2:	55                   	push   rbp
  52dca3:	48 89 e5             	mov    rbp,rsp
  52dca6:	48 83 ec 30          	sub    rsp,0x30
  52dcaa:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  52dcae:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  52dcb2:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  52dcb6:	48 89 4d d0          	mov    QWORD PTR [rbp-0x30],rcx
  52dcba:	eb 53                	jmp    52dd0f
  52dcbc:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  52dcc0:	48 89 c7             	mov    rdi,rax
  52dcc3:	e8 9f 09 00 00       	call   52e667
  52dcc8:	48 89 c1             	mov    rcx,rax
  52dccb:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  52dccf:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  52dcd3:	48 89 ce             	mov    rsi,rcx
  52dcd6:	48 89 c7             	mov    rdi,rax
  52dcd9:	e8 ca f6 f2 ff       	call   45d3a8
  52dcde:	83 f0 01             	xor    eax,0x1
  52dce1:	84 c0                	test   al,al
  52dce3:	74 1a                	je     52dcff
  52dce5:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  52dce9:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  52dced:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  52dcf1:	48 89 c7             	mov    rdi,rax
  52dcf4:	e8 9a 09 00 00       	call   52e693
  52dcf9:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  52dcfd:	eb 10                	jmp    52dd0f
  52dcff:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  52dd03:	48 89 c7             	mov    rdi,rax
  52dd06:	e8 9a 09 00 00       	call   52e6a5
  52dd0b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  52dd0f:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  52dd14:	0f 95 c0             	setne  al
  52dd17:	84 c0                	test   al,al
  52dd19:	75 a1                	jne    52dcbc
  52dd1b:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  52dd1f:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  52dd23:	48 89 d6             	mov    rsi,rdx
  52dd26:	48 89 c7             	mov    rdi,rax
  52dd29:	e8 32 00 00 00       	call   52dd60
  52dd2e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  52dd32:	c9                   	leave
  52dd33:	c3                   	ret
