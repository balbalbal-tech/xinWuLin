  5ba3ae:	55                   	push   rbp
  5ba3af:	48 89 e5             	mov    rbp,rsp
  5ba3b2:	48 83 ec 20          	sub    rsp,0x20
  5ba3b6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5ba3ba:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ba3be:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ba3c4:	be 40 00 00 00       	mov    esi,0x40
  5ba3c9:	48 89 c7             	mov    rdi,rax
  5ba3cc:	e8 03 57 05 00       	call   60fad4
  5ba3d1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ba3d5:	48 05 4c 14 00 00    	add    rax,0x144c
  5ba3db:	48 89 c7             	mov    rdi,rax
  5ba3de:	e8 47 07 02 00       	call   5dab2a
  5ba3e3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ba3e7:	c7 80 ac 18 00 00 36 	mov    DWORD PTR [rax+0x18ac],0x36
  5ba3ee:	00 00 00 
  5ba3f1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ba3f5:	c7 80 b0 18 00 00 00 	mov    DWORD PTR [rax+0x18b0],0x0
  5ba3fc:	00 00 00 
  5ba3ff:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ba403:	be 02 00 00 00       	mov    esi,0x2
  5ba408:	48 89 c7             	mov    rdi,rax
  5ba40b:	e8 d2 a4 f1 ff       	call   4d48e2
  5ba410:	85 c0                	test   eax,eax
  5ba412:	0f 95 c0             	setne  al
  5ba415:	84 c0                	test   al,al
  5ba417:	74 2e                	je     5ba447
  5ba419:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ba41d:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5ba424:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ba42a:	41 b8 00 00 00 00    	mov    r8d,0x0
  5ba430:	b9 00 00 00 00       	mov    ecx,0x0
  5ba435:	ba 00 00 00 00       	mov    edx,0x0
  5ba43a:	be 10 00 00 00       	mov    esi,0x10
  5ba43f:	48 89 c7             	mov    rdi,rax
  5ba442:	e8 69 0d ff ff       	call   5ab1b0
  5ba447:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ba44b:	be 0a 00 00 00       	mov    esi,0xa
  5ba450:	48 89 c7             	mov    rdi,rax
  5ba453:	e8 6e 0a ff ff       	call   5aaec6
  5ba458:	b8 00 00 00 00       	mov    eax,0x0
  5ba45d:	c9                   	leave
  5ba45e:	c3                   	ret
