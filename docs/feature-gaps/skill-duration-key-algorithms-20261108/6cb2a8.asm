  6cb2a8:	55                   	push   rbp
  6cb2a9:	48 89 e5             	mov    rbp,rsp
  6cb2ac:	41 57                	push   r15
  6cb2ae:	41 56                	push   r14
  6cb2b0:	41 55                	push   r13
  6cb2b2:	41 54                	push   r12
  6cb2b4:	53                   	push   rbx
  6cb2b5:	48 83 ec 78          	sub    rsp,0x78
  6cb2b9:	48 89 7d 90          	mov    QWORD PTR [rbp-0x70],rdi
  6cb2bd:	48 89 75 80          	mov    QWORD PTR [rbp-0x80],rsi
  6cb2c1:	48 89 95 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rdx
  6cb2c8:	e9 12 01 00 00       	jmp    6cb3df
  6cb2cd:	48 83 bd 78 ff ff ff 	cmp    QWORD PTR [rbp-0x88],0x0
  6cb2d4:	00
  6cb2d5:	75 26                	jne    6cb2fd
  6cb2d7:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  6cb2db:	48 8b 4d 80          	mov    rcx,QWORD PTR [rbp-0x80]
  6cb2df:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6cb2e3:	0f b6 9d 77 ff ff ff 	movzx  ebx,BYTE PTR [rbp-0x89]
  6cb2ea:	88 1c 24             	mov    BYTE PTR [rsp],bl
  6cb2ed:	48 89 ce             	mov    rsi,rcx
  6cb2f0:	48 89 c7             	mov    rdi,rax
  6cb2f3:	e8 2a 10 00 00       	call   6cc322
  6cb2f8:	e9 04 01 00 00       	jmp    6cb401
  6cb2fd:	48 83 ad 78 ff ff ff 	sub    QWORD PTR [rbp-0x88],0x1
  6cb304:	01
  6cb305:	48 c7 45 b8 01 00 00 	mov    QWORD PTR [rbp-0x48],0x1
  6cb30c:	00
  6cb30d:	48 8d 55 b8          	lea    rdx,[rbp-0x48]
  6cb311:	48 8d 45 80          	lea    rax,[rbp-0x80]
  6cb315:	48 89 d6             	mov    rsi,rdx
  6cb318:	48 89 c7             	mov    rdi,rax
  6cb31b:	e8 42 ff ff ff       	call   6cb262
  6cb320:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  6cb324:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6cb328:	48 89 c7             	mov    rdi,rax
  6cb32b:	e8 06 05 e3 ff       	call   4fb836
  6cb330:	49 89 c4             	mov    r12,rax
  6cb333:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  6cb337:	48 8d 45 80          	lea    rax,[rbp-0x80]
  6cb33b:	48 89 d6             	mov    rsi,rdx
  6cb33e:	48 89 c7             	mov    rdi,rax
  6cb341:	e8 cc 05 e3 ff       	call   4fb912
  6cb346:	48 89 c2             	mov    rdx,rax
  6cb349:	48 c1 ea 3f          	shr    rdx,0x3f
  6cb34d:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6cb351:	48 d1 f8             	sar    rax,1
  6cb354:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  6cb358:	48 8d 55 c8          	lea    rdx,[rbp-0x38]
  6cb35c:	48 8d 45 90          	lea    rax,[rbp-0x70]
  6cb360:	48 89 d6             	mov    rsi,rdx
  6cb363:	48 89 c7             	mov    rdi,rax
  6cb366:	e8 7d 0f ff ff       	call   6bc2e8
  6cb36b:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  6cb36f:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6cb373:	48 89 c7             	mov    rdi,rax
  6cb376:	e8 bb 04 e3 ff       	call   4fb836
  6cb37b:	48 89 c3             	mov    rbx,rax
  6cb37e:	48 8d 45 90          	lea    rax,[rbp-0x70]
  6cb382:	48 89 c7             	mov    rdi,rax
  6cb385:	e8 ac 04 e3 ff       	call   4fb836
  6cb38a:	44 88 34 24          	mov    BYTE PTR [rsp],r14b
  6cb38e:	4c 89 e2             	mov    rdx,r12
  6cb391:	48 89 de             	mov    rsi,rbx
  6cb394:	48 89 c7             	mov    rdi,rax
  6cb397:	e8 d3 0f 00 00       	call   6cc36f
  6cb39c:	8b 10                	mov    edx,DWORD PTR [rax]
  6cb39e:	48 8b 4d 80          	mov    rcx,QWORD PTR [rbp-0x80]
  6cb3a2:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6cb3a6:	44 88 3c 24          	mov    BYTE PTR [rsp],r15b
  6cb3aa:	48 89 ce             	mov    rsi,rcx
  6cb3ad:	48 89 c7             	mov    rdi,rax
  6cb3b0:	e8 6a 10 00 00       	call   6cc41f
  6cb3b5:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  6cb3b9:	48 8b 95 78 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x88]
  6cb3c0:	48 8b 4d 80          	mov    rcx,QWORD PTR [rbp-0x80]
  6cb3c4:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6cb3c8:	44 88 2c 24          	mov    BYTE PTR [rsp],r13b
  6cb3cc:	48 89 ce             	mov    rsi,rcx
  6cb3cf:	48 89 c7             	mov    rdi,rax
  6cb3d2:	e8 d1 fe ff ff       	call   6cb2a8
  6cb3d7:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6cb3db:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  6cb3df:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  6cb3e3:	48 8d 45 80          	lea    rax,[rbp-0x80]
  6cb3e7:	48 89 d6             	mov    rsi,rdx
  6cb3ea:	48 89 c7             	mov    rdi,rax
  6cb3ed:	e8 20 05 e3 ff       	call   4fb912
  6cb3f2:	48 83 f8 10          	cmp    rax,0x10
  6cb3f6:	0f 9f c0             	setg   al
  6cb3f9:	84 c0                	test   al,al
  6cb3fb:	0f 85 cc fe ff ff    	jne    6cb2cd
  6cb401:	48 83 c4 78          	add    rsp,0x78
  6cb405:	5b                   	pop    rbx
  6cb406:	41 5c                	pop    r12
  6cb408:	41 5d                	pop    r13
  6cb40a:	41 5e                	pop    r14
  6cb40c:	41 5f                	pop    r15
  6cb40e:	c9                   	leave
  6cb40f:	c3                   	ret
