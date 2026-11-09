  b101da:	55                   	push   rbp
  b101db:	48 89 e5             	mov    rbp,rsp
  b101de:	53                   	push   rbx
  b101df:	48 83 ec 38          	sub    rsp,0x38
  b101e3:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  b101e7:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  b101ea:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  b101ed:	89 4d cc             	mov    DWORD PTR [rbp-0x34],ecx
  b101f0:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  b101f7:	eb 43                	jmp    b1023c
  b101f9:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b101fc:	48 63 c8             	movsxd rcx,eax
  b101ff:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  b10202:	48 63 d0             	movsxd rdx,eax
  b10205:	48 89 d0             	mov    rax,rdx
  b10208:	48 01 c0             	add    rax,rax
  b1020b:	48 01 d0             	add    rax,rdx
  b1020e:	48 c1 e0 03          	shl    rax,0x3
  b10212:	48 03 45 d8          	add    rax,QWORD PTR [rbp-0x28]
  b10216:	48 89 ce             	mov    rsi,rcx
  b10219:	48 89 c7             	mov    rdi,rax
  b1021c:	e8 71 61 00 00       	call   b16392
  b10221:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b10224:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  b10227:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  b1022a:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  b1022d:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  b10230:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  b10233:	48 89 c7             	mov    rdi,rax
  b10236:	ff d3                	call   rbx
  b10238:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  b1023c:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  b1023f:	48 63 d0             	movsxd rdx,eax
  b10242:	48 89 d0             	mov    rax,rdx
  b10245:	48 01 c0             	add    rax,rax
  b10248:	48 01 d0             	add    rax,rdx
  b1024b:	48 c1 e0 03          	shl    rax,0x3
  b1024f:	48 03 45 d8          	add    rax,QWORD PTR [rbp-0x28]
  b10253:	48 89 c7             	mov    rdi,rax
  b10256:	e8 0d 61 00 00       	call   b16368
  b1025b:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  b1025e:	0f 9f c0             	setg   al
  b10261:	84 c0                	test   al,al
  b10263:	75 94                	jne    b101f9
  b10265:	48 83 c4 38          	add    rsp,0x38
  b10269:	5b                   	pop    rbx
  b1026a:	c9                   	leave
  b1026b:	c3                   	ret
