  5d8296:	55                   	push   rbp
  5d8297:	48 89 e5             	mov    rbp,rsp
  5d829a:	41 54                	push   r12
  5d829c:	53                   	push   rbx
  5d829d:	48 83 ec 10          	sub    rsp,0x10
  5d82a1:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5d82a5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d82a9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5d82ac:	48 85 c0             	test   rax,rax
  5d82af:	74 62                	je     5d8313
  5d82b1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d82b5:	48 8b 40 48          	mov    rax,QWORD PTR [rax+0x48]
  5d82b9:	48 8d 50 08          	lea    rdx,[rax+0x8]
  5d82bd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d82c1:	48 8b 48 28          	mov    rcx,QWORD PTR [rax+0x28]
  5d82c5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d82c9:	48 89 ce             	mov    rsi,rcx
  5d82cc:	48 89 c7             	mov    rdi,rax
  5d82cf:	e8 a4 0b 00 00       	call   5d8e78
  5d82d4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d82d8:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  5d82dc:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d82e0:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  5d82e3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d82e7:	48 89 ce             	mov    rsi,rcx
  5d82ea:	48 89 c7             	mov    rdi,rax
  5d82ed:	e8 d0 0b 00 00       	call   5d8ec2
  5d82f2:	eb 1f                	jmp    5d8313
  5d82f4:	89 d3                	mov    ebx,edx
  5d82f6:	49 89 c4             	mov    r12,rax
  5d82f9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d82fd:	48 89 c7             	mov    rdi,rax
  5d8300:	e8 21 ff ff ff       	call   5d8226
  5d8305:	4c 89 e0             	mov    rax,r12
  5d8308:	48 63 d3             	movsxd rdx,ebx
  5d830b:	48 89 c7             	mov    rdi,rax
  5d830e:	e8 15 35 e7 ff       	call   44b828
  5d8313:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d8317:	48 89 c7             	mov    rdi,rax
  5d831a:	e8 07 ff ff ff       	call   5d8226
  5d831f:	48 83 c4 10          	add    rsp,0x10
  5d8323:	5b                   	pop    rbx
  5d8324:	41 5c                	pop    r12
  5d8326:	c9                   	leave
  5d8327:	c3                   	ret
