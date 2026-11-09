  6b15c8:	55                   	push   rbp
  6b15c9:	48 89 e5             	mov    rbp,rsp
  6b15cc:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6b15d0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6b15d4:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  6b15db:	98                   	cwde
  6b15dc:	c9                   	leave
  6b15dd:	c3                   	ret
