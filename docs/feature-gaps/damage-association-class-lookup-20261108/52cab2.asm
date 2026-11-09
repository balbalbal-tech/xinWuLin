  52cab2:	55                   	push   rbp
  52cab3:	48 89 e5             	mov    rbp,rsp
  52cab6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  52caba:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  52cabe:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  52cac2:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  52cac5:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  52cac9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  52cacc:	48 39 c2             	cmp    rdx,rax
  52cacf:	0f 95 c0             	setne  al
  52cad2:	c9                   	leave
  52cad3:	c3                   	ret
