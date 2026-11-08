  60b3c6:	55                   	push   rbp
  60b3c7:	48 89 e5             	mov    rbp,rsp
  60b3ca:	48 83 ec 20          	sub    rsp,0x20
  60b3ce:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  60b3d2:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  60b3d5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60b3d9:	48 05 98 0a 00 00    	add    rax,0xa98
  60b3df:	48 89 c7             	mov    rdi,rax
  60b3e2:	e8 c1 6f ee ff       	call   4f23a8
  60b3e7:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  60b3eb:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  60b3f2:	eb 49                	jmp    60b43d
  60b3f4:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b3f8:	0f b6 80 dc 00 00 00 	movzx  eax,BYTE PTR [rax+0xdc]
  60b3ff:	84 c0                	test   al,al
  60b401:	74 2a                	je     60b42d
  60b403:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b407:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b40a:	89 c6                	mov    esi,eax
  60b40c:	48 8b 05 0d 25 88 01 	mov    rax,QWORD PTR [rip+0x188250d]        # 1e8d920
  60b413:	48 89 c7             	mov    rdi,rax
  60b416:	e8 bf b2 00 00       	call   6166da
  60b41b:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  60b41e:	0f 94 c0             	sete   al
  60b421:	84 c0                	test   al,al
  60b423:	0f 85 82 00 00 00    	jne    60b4ab
  60b429:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  60b42d:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b431:	48 89 c7             	mov    rdi,rax
  60b434:	e8 d3 6e ee ff       	call   4f230c
  60b439:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  60b43d:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  60b442:	0f 95 c0             	setne  al
  60b445:	84 c0                	test   al,al
  60b447:	75 ab                	jne    60b3f4
  60b449:	83 7d fc 03          	cmp    DWORD PTR [rbp-0x4],0x3
  60b44d:	7e 5d                	jle    60b4ac
  60b44f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60b453:	48 05 98 0a 00 00    	add    rax,0xa98
  60b459:	48 89 c7             	mov    rdi,rax
  60b45c:	e8 47 6f ee ff       	call   4f23a8
  60b461:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  60b465:	eb 36                	jmp    60b49d
  60b467:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b46b:	0f b6 80 dc 00 00 00 	movzx  eax,BYTE PTR [rax+0xdc]
  60b472:	84 c0                	test   al,al
  60b474:	74 17                	je     60b48d
  60b476:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b47a:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60b47d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60b481:	89 d6                	mov    esi,edx
  60b483:	48 89 c7             	mov    rdi,rax
  60b486:	e8 41 01 00 00       	call   60b5cc
  60b48b:	eb 1f                	jmp    60b4ac
  60b48d:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b491:	48 89 c7             	mov    rdi,rax
  60b494:	e8 73 6e ee ff       	call   4f230c
  60b499:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  60b49d:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  60b4a2:	0f 95 c0             	setne  al
  60b4a5:	84 c0                	test   al,al
  60b4a7:	75 be                	jne    60b467
  60b4a9:	eb 01                	jmp    60b4ac
  60b4ab:	90                   	nop
  60b4ac:	c9                   	leave
  60b4ad:	c3                   	ret
