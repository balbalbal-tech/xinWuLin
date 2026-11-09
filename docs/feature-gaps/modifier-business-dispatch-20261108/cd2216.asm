  cd2216:	55                   	push   rbp
  cd2217:	48 89 e5             	mov    rbp,rsp
  cd221a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  cd221e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  cd2222:	48 8b 00             	mov    rax,QWORD PTR [rax]
  cd2225:	48 83 c0 20          	add    rax,0x20
  cd2229:	c9                   	leave
  cd222a:	c3                   	ret
