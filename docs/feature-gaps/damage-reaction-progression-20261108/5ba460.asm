  5ba460:	55                   	push   rbp
  5ba461:	48 89 e5             	mov    rbp,rsp
  5ba464:	48 83 ec 10          	sub    rsp,0x10
  5ba468:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5ba46c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ba470:	c7 80 ac 18 00 00 1b 	mov    DWORD PTR [rax+0x18ac],0x1b
  5ba477:	00 00 00 
  5ba47a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ba47e:	c7 80 b0 18 00 00 00 	mov    DWORD PTR [rax+0x18b0],0x0
  5ba485:	00 00 00 
  5ba488:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ba48c:	be 0b 00 00 00       	mov    esi,0xb
  5ba491:	48 89 c7             	mov    rdi,rax
  5ba494:	e8 2d 0a ff ff       	call   5aaec6
  5ba499:	b8 00 00 00 00       	mov    eax,0x0
  5ba49e:	c9                   	leave
  5ba49f:	c3                   	ret
