  729364:	55                   	push   rbp
  729365:	48 89 e5             	mov    rbp,rsp
  729368:	48 83 ec 50          	sub    rsp,0x50
  72936c:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  729370:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  729373:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  729377:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  72937a:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  72937d:	c1 e8 10             	shr    eax,0x10
  729380:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  729383:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  729386:	89 c6                	mov    esi,eax
  729388:	48 8b 05 91 45 76 01 	mov    rax,QWORD PTR [rip+0x1764591]        # 1e8d920
  72938f:	48 89 c7             	mov    rdi,rax
  729392:	e8 b9 de ea ff       	call   5d7250
  729397:	c1 e8 1f             	shr    eax,0x1f
  72939a:	84 c0                	test   al,al
  72939c:	0f 85 a2 00 00 00    	jne    729444
  7293a2:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  7293a5:	25 ff ff 00 00       	and    eax,0xffff
  7293aa:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  7293ad:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  7293b1:	74 6e                	je     729421
  7293b3:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7293b7:	48 05 c0 09 00 00    	add    rax,0x9c0
  7293bd:	48 89 c7             	mov    rdi,rax
  7293c0:	e8 b9 a4 dc ff       	call   4f387e
  7293c5:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  7293c9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7293cd:	48 8d 90 c0 09 00 00 	lea    rdx,[rax+0x9c0]
  7293d4:	48 8d 45 dc          	lea    rax,[rbp-0x24]
  7293d8:	48 89 c6             	mov    rsi,rax
  7293db:	48 89 d7             	mov    rdi,rdx
  7293de:	e8 75 a4 dc ff       	call   4f3858
  7293e3:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  7293e7:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  7293eb:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  7293ef:	48 89 d6             	mov    rsi,rdx
  7293f2:	48 89 c7             	mov    rdi,rax
  7293f5:	e8 c4 1b e2 ff       	call   54afbe
  7293fa:	84 c0                	test   al,al
  7293fc:	74 47                	je     729445
  7293fe:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  729402:	48 8d 90 c0 09 00 00 	lea    rdx,[rax+0x9c0]
  729409:	48 8d 45 dc          	lea    rax,[rbp-0x24]
  72940d:	48 89 c6             	mov    rsi,rax
  729410:	48 89 d7             	mov    rdi,rdx
  729413:	e8 58 a3 dc ff       	call   4f3770
  729418:	8b 10                	mov    edx,DWORD PTR [rax]
  72941a:	2b 55 fc             	sub    edx,DWORD PTR [rbp-0x4]
  72941d:	89 10                	mov    DWORD PTR [rax],edx
  72941f:	eb 24                	jmp    729445
  729421:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  729425:	48 8d 90 c0 09 00 00 	lea    rdx,[rax+0x9c0]
  72942c:	48 8d 45 dc          	lea    rax,[rbp-0x24]
  729430:	48 89 c6             	mov    rsi,rax
  729433:	48 89 d7             	mov    rdi,rdx
  729436:	e8 35 a3 dc ff       	call   4f3770
  72943b:	8b 10                	mov    edx,DWORD PTR [rax]
  72943d:	03 55 fc             	add    edx,DWORD PTR [rbp-0x4]
  729440:	89 10                	mov    DWORD PTR [rax],edx
  729442:	eb 01                	jmp    729445
  729444:	90                   	nop
  729445:	c9                   	leave
  729446:	c3                   	ret
