  52d0c4:	55                   	push   rbp
  52d0c5:	48 89 e5             	mov    rbp,rsp
  52d0c8:	41 54                	push   r12
  52d0ca:	53                   	push   rbx
  52d0cb:	48 83 ec 30          	sub    rsp,0x30
  52d0cf:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  52d0d3:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  52d0d7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  52d0db:	48 89 c7             	mov    rdi,rax
  52d0de:	e8 ad 0b 00 00       	call   52dc90
  52d0e3:	49 89 c4             	mov    r12,rax
  52d0e6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  52d0ea:	48 89 c7             	mov    rdi,rax
  52d0ed:	e8 8c 0b 00 00       	call   52dc7e
  52d0f2:	48 89 c3             	mov    rbx,rax
  52d0f5:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  52d0f9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  52d0fd:	48 89 d1             	mov    rcx,rdx
  52d100:	4c 89 e2             	mov    rdx,r12
  52d103:	48 89 de             	mov    rsi,rbx
  52d106:	48 89 c7             	mov    rdi,rax
  52d109:	e8 94 0b 00 00       	call   52dca2
  52d10e:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  52d112:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  52d116:	48 89 c7             	mov    rdi,rax
  52d119:	e8 5c 00 00 00       	call   52d17a
  52d11e:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  52d122:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  52d126:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  52d12a:	48 89 d6             	mov    rsi,rdx
  52d12d:	48 89 c7             	mov    rdi,rax
  52d130:	e8 c7 00 00 00       	call   52d1fc
  52d135:	84 c0                	test   al,al
  52d137:	75 26                	jne    52d15f
  52d139:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  52d13d:	48 89 c7             	mov    rdi,rax
  52d140:	e8 ef 0b 00 00       	call   52dd34
  52d145:	48 89 c2             	mov    rdx,rax
  52d148:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  52d14c:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  52d150:	48 89 ce             	mov    rsi,rcx
  52d153:	48 89 c7             	mov    rdi,rax
  52d156:	e8 4d 02 f3 ff       	call   45d3a8
  52d15b:	84 c0                	test   al,al
  52d15d:	74 0e                	je     52d16d
  52d15f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  52d163:	48 89 c7             	mov    rdi,rax
  52d166:	e8 0f 00 00 00       	call   52d17a
  52d16b:	eb 04                	jmp    52d171
  52d16d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  52d171:	48 83 c4 30          	add    rsp,0x30
  52d175:	5b                   	pop    rbx
  52d176:	41 5c                	pop    r12
  52d178:	c9                   	leave
  52d179:	c3                   	ret
