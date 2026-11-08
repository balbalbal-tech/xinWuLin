  72050c:	55                   	push   rbp
  72050d:	48 89 e5             	mov    rbp,rsp
  720510:	53                   	push   rbx
  720511:	48 83 ec 28          	sub    rsp,0x28
  720515:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  720519:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  72051c:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  720520:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  720523:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  720527:	0f 8e d4 00 00 00    	jle    720601
  72052d:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  720531:	74 68                	je     72059b
  720533:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  720536:	89 c2                	mov    edx,eax
  720538:	f7 da                	neg    edx
  72053a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72053e:	48 05 c0 01 00 00    	add    rax,0x1c0
  720544:	b9 01 00 00 00       	mov    ecx,0x1
  720549:	be d1 00 00 00       	mov    esi,0xd1
  72054e:	48 89 c7             	mov    rdi,rax
  720551:	e8 8a a6 ee ff       	call   60abe0
  720556:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72055a:	48 05 c0 01 00 00    	add    rax,0x1c0
  720560:	be d1 00 00 00       	mov    esi,0xd1
  720565:	48 89 c7             	mov    rdi,rax
  720568:	e8 cd 42 db ff       	call   4d483a
  72056d:	c1 e8 1f             	shr    eax,0x1f
  720570:	84 c0                	test   al,al
  720572:	0f 84 8a 00 00 00    	je     720602
  720578:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72057c:	48 05 c0 01 00 00    	add    rax,0x1c0
  720582:	b9 00 00 00 00       	mov    ecx,0x0
  720587:	ba 00 00 00 00       	mov    edx,0x0
  72058c:	be d1 00 00 00       	mov    esi,0xd1
  720591:	48 89 c7             	mov    rdi,rax
  720594:	e8 47 a6 ee ff       	call   60abe0
  720599:	eb 67                	jmp    720602
  72059b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72059f:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  7205a6:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  7205a9:	b9 01 00 00 00       	mov    ecx,0x1
  7205ae:	89 c2                	mov    edx,eax
  7205b0:	be d1 00 00 00       	mov    esi,0xd1
  7205b5:	48 89 df             	mov    rdi,rbx
  7205b8:	e8 23 a6 ee ff       	call   60abe0
  7205bd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7205c1:	48 05 c0 01 00 00    	add    rax,0x1c0
  7205c7:	be d1 00 00 00       	mov    esi,0xd1
  7205cc:	48 89 c7             	mov    rdi,rax
  7205cf:	e8 66 42 db ff       	call   4d483a
  7205d4:	83 f8 64             	cmp    eax,0x64
  7205d7:	0f 9f c0             	setg   al
  7205da:	84 c0                	test   al,al
  7205dc:	74 24                	je     720602
  7205de:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7205e2:	48 05 c0 01 00 00    	add    rax,0x1c0
  7205e8:	b9 00 00 00 00       	mov    ecx,0x0
  7205ed:	ba 64 00 00 00       	mov    edx,0x64
  7205f2:	be d1 00 00 00       	mov    esi,0xd1
  7205f7:	48 89 c7             	mov    rdi,rax
  7205fa:	e8 e1 a5 ee ff       	call   60abe0
  7205ff:	eb 01                	jmp    720602
  720601:	90                   	nop
  720602:	48 83 c4 28          	add    rsp,0x28
  720606:	5b                   	pop    rbx
  720607:	c9                   	leave
  720608:	c3                   	ret
