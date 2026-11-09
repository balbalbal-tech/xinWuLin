  b20358:	55                   	push   rbp
  b20359:	48 89 e5             	mov    rbp,rsp
  b2035c:	41 54                	push   r12
  b2035e:	53                   	push   rbx
  b2035f:	48 83 ec 40          	sub    rsp,0x40
  b20363:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  b20367:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  b2036b:	c7 45 ec 02 00 00 00 	mov    DWORD PTR [rbp-0x14],0x2
  b20372:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b20376:	48 83 c0 30          	add    rax,0x30
  b2037a:	48 89 c7             	mov    rdi,rax
  b2037d:	e8 d4 a6 ba ff       	call   6caa56
  b20382:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  b20386:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  b2038b:	0f 84 df 00 00 00    	je     b20470
  b20391:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  b20395:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  b20398:	84 c0                	test   al,al
  b2039a:	0f 84 d0 00 00 00    	je     b20470
  b203a0:	48 8d 45 df          	lea    rax,[rbp-0x21]
  b203a4:	48 89 c7             	mov    rdi,rax
  b203a7:	e8 bc ba 92 ff       	call   44be68
  b203ac:	48 8d 55 df          	lea    rdx,[rbp-0x21]
  b203b0:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  b203b4:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  b203b8:	48 89 ce             	mov    rsi,rcx
  b203bb:	48 89 c7             	mov    rdi,rax
  b203be:	e8 05 be 92 ff       	call   44c1c8
  b203c3:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b203c7:	48 8d 50 30          	lea    rdx,[rax+0x30]
  b203cb:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  b203cf:	48 89 c6             	mov    rsi,rax
  b203d2:	48 89 d7             	mov    rdi,rdx
  b203d5:	e8 82 e5 bc ff       	call   6ee95c
  b203da:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  b203de:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  b203e2:	48 89 c7             	mov    rdi,rax
  b203e5:	e8 be bd 92 ff       	call   44c1a8
  b203ea:	eb 38                	jmp    b20424
  b203ec:	89 d3                	mov    ebx,edx
  b203ee:	49 89 c4             	mov    r12,rax
  b203f1:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  b203f5:	48 89 c7             	mov    rdi,rax
  b203f8:	e8 ab bd 92 ff       	call   44c1a8
  b203fd:	4c 89 e0             	mov    rax,r12
  b20400:	48 63 d3             	movsxd rdx,ebx
  b20403:	eb 00                	jmp    b20405
  b20405:	89 d3                	mov    ebx,edx
  b20407:	49 89 c4             	mov    r12,rax
  b2040a:	48 8d 45 df          	lea    rax,[rbp-0x21]
  b2040e:	48 89 c7             	mov    rdi,rax
  b20411:	e8 c2 be 92 ff       	call   44c2d8
  b20416:	4c 89 e0             	mov    rax,r12
  b20419:	48 63 d3             	movsxd rdx,ebx
  b2041c:	48 89 c7             	mov    rdi,rax
  b2041f:	e8 04 b4 92 ff       	call   44b828
  b20424:	48 8d 45 df          	lea    rax,[rbp-0x21]
  b20428:	48 89 c7             	mov    rdi,rax
  b2042b:	e8 a8 be 92 ff       	call   44c2d8
  b20430:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b20434:	48 83 c0 30          	add    rax,0x30
  b20438:	48 89 c7             	mov    rdi,rax
  b2043b:	e8 16 a6 ba ff       	call   6caa56
  b20440:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  b20444:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  b20448:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  b2044c:	48 89 d6             	mov    rsi,rdx
  b2044f:	48 89 c7             	mov    rdi,rax
  b20452:	e8 2b e5 bc ff       	call   6ee982
  b20457:	83 f0 01             	xor    eax,0x1
  b2045a:	84 c0                	test   al,al
  b2045c:	75 12                	jne    b20470
  b2045e:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  b20462:	48 89 c7             	mov    rdi,rax
  b20465:	e8 3a e5 bc ff       	call   6ee9a4
  b2046a:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  b2046d:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  b20470:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b20473:	48 83 c4 40          	add    rsp,0x40
  b20477:	5b                   	pop    rbx
  b20478:	41 5c                	pop    r12
  b2047a:	c9                   	leave
  b2047b:	c3                   	ret
