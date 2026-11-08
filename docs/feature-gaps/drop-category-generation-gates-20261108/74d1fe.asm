  74d1fe:	55                   	push   rbp
  74d1ff:	48 89 e5             	mov    rbp,rsp
  74d202:	48 83 ec 20          	sub    rsp,0x20
  74d206:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  74d20a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  74d20e:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  74d212:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  74d216:	48 89 c7             	mov    rdi,rax
  74d219:	e8 32 fd ff ff       	call   74cf50
  74d21e:	85 c0                	test   eax,eax
  74d220:	0f 95 c0             	setne  al
  74d223:	84 c0                	test   al,al
  74d225:	74 07                	je     74d22e
  74d227:	b8 00 00 00 00       	mov    eax,0x0
  74d22c:	eb 20                	jmp    74d24e
  74d22e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  74d232:	48 89 c7             	mov    rdi,rax
  74d235:	e8 4c fd ff ff       	call   74cf86
  74d23a:	83 e8 71             	sub    eax,0x71
  74d23d:	83 f8 04             	cmp    eax,0x4
  74d240:	77 07                	ja     74d249
  74d242:	b8 01 00 00 00       	mov    eax,0x1
  74d247:	eb 05                	jmp    74d24e
  74d249:	b8 00 00 00 00       	mov    eax,0x0
  74d24e:	c9                   	leave
  74d24f:	c3                   	ret
