Disassembly of section .text:

00000000004ab2f8:
  4ab2f8:	55                   	push   rbp
  4ab2f9:	48 89 e5             	mov    rbp,rsp
  4ab2fc:	48 83 ec 30          	sub    rsp,0x30
  4ab300:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4ab304:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  4ab308:	89 55 dc             	mov    DWORD PTR [rbp-0x24],edx
  4ab30b:	89 4d d8             	mov    DWORD PTR [rbp-0x28],ecx
  4ab30e:	44 89 45 d4          	mov    DWORD PTR [rbp-0x2c],r8d
  4ab312:	44 89 4d d0          	mov    DWORD PTR [rbp-0x30],r9d
  4ab316:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  4ab31d:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  4ab324:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  4ab328:	0f 8e ee 00 00 00    	jle    4ab41c
  4ab32e:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  4ab332:	0f 8e e4 00 00 00    	jle    4ab41c
  4ab338:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  4ab33c:	0f 8e da 00 00 00    	jle    4ab41c
  4ab342:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ab346:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  4ab349:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  4ab34c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ab350:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  4ab353:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  4ab356:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ab35a:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  4ab35d:	89 50 10             	mov    DWORD PTR [rax+0x10],edx
  4ab360:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ab364:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  4ab36b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ab36f:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  4ab372:	89 50 18             	mov    DWORD PTR [rax+0x18],edx
  4ab375:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ab379:	8b 55 18             	mov    edx,DWORD PTR [rbp+0x18]
  4ab37c:	89 50 1c             	mov    DWORD PTR [rax+0x1c],edx
  4ab37f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ab383:	48 8d 50 14          	lea    rdx,[rax+0x14]
  4ab387:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  4ab38a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ab38e:	89 ce                	mov    esi,ecx
  4ab390:	48 89 c7             	mov    rdi,rax
  4ab393:	e8 c5 cb ff ff       	call   4a7f5d
  4ab398:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4ab39b:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  4ab39f:	74 7b                	je     4ab41c
  4ab3a1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ab3a5:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  4ab3a8:	89 c7                	mov    edi,eax
  4ab3aa:	e8 27 bc ff ff       	call   4a6fd6
  4ab3af:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4ab3b2:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  4ab3b6:	74 64                	je     4ab41c
  4ab3b8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ab3bc:	c7 40 20 ff ff ff ff 	mov    DWORD PTR [rax+0x20],0xffffffff
  4ab3c3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ab3c7:	48 83 c0 28          	add    rax,0x28
  4ab3cb:	48 89 c7             	mov    rdi,rax
  4ab3ce:	e8 eb 0c 00 00       	call   4ac0be
  4ab3d3:	be 01 00 00 00       	mov    esi,0x1
  4ab3d8:	bf 0d 00 00 00       	mov    edi,0xd
  4ab3dd:	e8 56 ff f9 ff       	call   44b338
  4ab3e2:	48 83 f8 ff          	cmp    rax,0xffffffffffffffff
  4ab3e6:	0f 94 c0             	sete   al
  4ab3e9:	84 c0                	test   al,al
  4ab3eb:	75 2f                	jne    4ab41c
  4ab3ed:	bf 00 01 00 00       	mov    edi,0x100
  4ab3f2:	e8 d1 00 fa ff       	call   44b4c8
  4ab3f7:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4ab3fb:	89 42 20             	mov    DWORD PTR [rdx+0x20],eax
  4ab3fe:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ab402:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  4ab405:	83 f8 ff             	cmp    eax,0xffffffff
  4ab408:	74 12                	je     4ab41c
  4ab40a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ab40e:	c7 40 40 00 00 00 00 	mov    DWORD PTR [rax+0x40],0x0
  4ab415:	c7 45 f8 01 00 00 00 	mov    DWORD PTR [rbp-0x8],0x1
  4ab41c:	83 7d f8 00          	cmp    DWORD PTR [rbp-0x8],0x0
  4ab420:	75 4a                	jne    4ab46c
  4ab422:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ab426:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  4ab429:	83 f8 ff             	cmp    eax,0xffffffff
  4ab42c:	74 19                	je     4ab447
  4ab42e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ab432:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  4ab435:	89 c7                	mov    edi,eax
  4ab437:	e8 dc fc f9 ff       	call   44b118
  4ab43c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ab440:	c7 40 20 ff ff ff ff 	mov    DWORD PTR [rax+0x20],0xffffffff
  4ab447:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ab44b:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  4ab44e:	83 f8 ff             	cmp    eax,0xffffffff
  4ab451:	74 19                	je     4ab46c
  4ab453:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ab457:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  4ab45a:	89 c7                	mov    edi,eax
  4ab45c:	e8 25 bc ff ff       	call   4a7086
  4ab461:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ab465:	c7 40 14 ff ff ff ff 	mov    DWORD PTR [rax+0x14],0xffffffff
  4ab46c:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  4ab46f:	c9                   	leave
  4ab470:	c3                   	ret
