  f760e6:	55                   	push   rbp
  f760e7:	48 89 e5             	mov    rbp,rsp
  f760ea:	48 8b 05 af 68 f1 00 	mov    rax,QWORD PTR [rip+0xf168af]        # 1e8c9a0
  f760f1:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f760f4:	84 c0                	test   al,al
  f760f6:	74 09                	je     f76101
  f760f8:	48 8b 05 89 5d f1 00 	mov    rax,QWORD PTR [rip+0xf15d89]        # 1e8be88
  f760ff:	eb 21                	jmp    f76122
  f76101:	e8 44 fd ff ff       	call   f75e4a
  f76106:	48 8b 05 93 68 f1 00 	mov    rax,QWORD PTR [rip+0xf16893]        # 1e8c9a0
  f7610d:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f76110:	84 c0                	test   al,al
  f76112:	74 09                	je     f7611d
  f76114:	48 8b 05 6d 5d f1 00 	mov    rax,QWORD PTR [rip+0xf15d6d]        # 1e8be88
  f7611b:	eb 05                	jmp    f76122
  f7611d:	b8 00 00 00 00       	mov    eax,0x0
  f76122:	c9                   	leave
  f76123:	c3                   	ret
