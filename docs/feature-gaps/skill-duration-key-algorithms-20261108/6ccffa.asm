  6ccffa:	55                   	push   rbp
  6ccffb:	48 89 e5             	mov    rbp,rsp
  6ccffe:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6cd002:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  6cd006:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  6cd00a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6cd00e:	8b 10                	mov    edx,DWORD PTR [rax]
  6cd010:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6cd014:	8b 00                	mov    eax,DWORD PTR [rax]
  6cd016:	39 c2                	cmp    edx,eax
  6cd018:	0f 9f c0             	setg   al
  6cd01b:	c9                   	leave
  6cd01c:	c3                   	ret
