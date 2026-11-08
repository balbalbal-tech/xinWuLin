  5d8328:	55                   	push   rbp
  5d8329:	48 89 e5             	mov    rbp,rsp
  5d832c:	53                   	push   rbx
  5d832d:	48 83 ec 18          	sub    rsp,0x18
  5d8331:	48 89 fb             	mov    rbx,rdi
  5d8334:	48 89 75 e8          	mov    QWORD PTR [rbp-0x18],rsi
  5d8338:	48 89 d8             	mov    rax,rbx
  5d833b:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  5d833f:	48 83 c2 30          	add    rdx,0x30
  5d8343:	48 89 d6             	mov    rsi,rdx
  5d8346:	48 89 c7             	mov    rdi,rax
  5d8349:	e8 62 09 fd ff       	call   5a8cb0
  5d834e:	48 89 d8             	mov    rax,rbx
  5d8351:	48 89 d8             	mov    rax,rbx
  5d8354:	48 83 c4 18          	add    rsp,0x18
  5d8358:	5b                   	pop    rbx
  5d8359:	c9                   	leave
  5d835a:	c3                   	ret
