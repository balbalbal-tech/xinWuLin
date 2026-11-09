  5ba33e:	55                   	push   rbp
  5ba33f:	48 89 e5             	mov    rbp,rsp
  5ba342:	48 83 ec 10          	sub    rsp,0x10
  5ba346:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5ba34a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ba34e:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ba354:	be 20 00 00 00       	mov    esi,0x20
  5ba359:	48 89 c7             	mov    rdi,rax
  5ba35c:	e8 73 57 05 00       	call   60fad4
  5ba361:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ba365:	48 05 4c 14 00 00    	add    rax,0x144c
  5ba36b:	48 89 c7             	mov    rdi,rax
  5ba36e:	e8 b7 07 02 00       	call   5dab2a
  5ba373:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ba377:	8b 90 f8 12 00 00    	mov    edx,DWORD PTR [rax+0x12f8]
  5ba37d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ba381:	89 90 ac 18 00 00    	mov    DWORD PTR [rax+0x18ac],edx
  5ba387:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ba38b:	c7 80 b0 18 00 00 00 	mov    DWORD PTR [rax+0x18b0],0x0
  5ba392:	00 00 00 
  5ba395:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ba399:	be 09 00 00 00       	mov    esi,0x9
  5ba39e:	48 89 c7             	mov    rdi,rax
  5ba3a1:	e8 20 0b ff ff       	call   5aaec6
  5ba3a6:	b8 00 00 00 00       	mov    eax,0x0
  5ba3ab:	c9                   	leave
  5ba3ac:	c3                   	ret
