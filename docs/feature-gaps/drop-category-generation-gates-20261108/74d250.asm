  74d250:	55                   	push   rbp
  74d251:	48 89 e5             	mov    rbp,rsp
  74d254:	48 83 ec 20          	sub    rsp,0x20
  74d258:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  74d25c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  74d260:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  74d264:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  74d268:	48 89 c7             	mov    rdi,rax
  74d26b:	e8 e0 fc ff ff       	call   74cf50
  74d270:	85 c0                	test   eax,eax
  74d272:	0f 95 c0             	setne  al
  74d275:	84 c0                	test   al,al
  74d277:	74 07                	je     74d280
  74d279:	b8 00 00 00 00       	mov    eax,0x0
  74d27e:	eb 20                	jmp    74d2a0
  74d280:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  74d284:	48 89 c7             	mov    rdi,rax
  74d287:	e8 fa fc ff ff       	call   74cf86
  74d28c:	83 e8 77             	sub    eax,0x77
  74d28f:	83 f8 02             	cmp    eax,0x2
  74d292:	77 07                	ja     74d29b
  74d294:	b8 01 00 00 00       	mov    eax,0x1
  74d299:	eb 05                	jmp    74d2a0
  74d29b:	b8 00 00 00 00       	mov    eax,0x0
  74d2a0:	c9                   	leave
  74d2a1:	c3                   	ret
