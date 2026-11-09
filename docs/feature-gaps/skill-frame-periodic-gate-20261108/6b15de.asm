  6b15de:	55                   	push   rbp
  6b15df:	48 89 e5             	mov    rbp,rsp
  6b15e2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6b15e6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6b15ea:	0f b6 80 96 13 00 00 	movzx  eax,BYTE PTR [rax+0x1396]
  6b15f1:	0f b6 c0             	movzx  eax,al
  6b15f4:	c9                   	leave
  6b15f5:	c3                   	ret
