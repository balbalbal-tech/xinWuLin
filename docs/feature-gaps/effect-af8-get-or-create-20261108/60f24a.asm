  60f24a:	55                   	push   rbp
  60f24b:	48 89 e5             	mov    rbp,rsp
  60f24e:	53                   	push   rbx
  60f24f:	48 83 ec 68          	sub    rsp,0x68
  60f253:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  60f257:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  60f25a:	89 55 b0             	mov    DWORD PTR [rbp-0x50],edx
  60f25d:	89 c8                	mov    eax,ecx
  60f25f:	44 89 c2             	mov    edx,r8d
  60f262:	66 89 45 ac          	mov    WORD PTR [rbp-0x54],ax
  60f266:	66 89 55 a8          	mov    WORD PTR [rbp-0x58],dx
  60f26a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60f26e:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60f275:	48 89 c7             	mov    rdi,rax
  60f278:	e8 17 09 ff ff       	call   5ffb94
  60f27d:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60f281:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  60f286:	75 0a                	jne    60f292
  60f288:	b8 00 00 00 00       	mov    eax,0x0
  60f28d:	e9 b2 02 00 00       	jmp    60f544
  60f292:	8b 4d b0             	mov    ecx,DWORD PTR [rbp-0x50]
  60f295:	48 8d 55 cc          	lea    rdx,[rbp-0x34]
  60f299:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60f29d:	89 ce                	mov    esi,ecx
  60f29f:	48 89 c7             	mov    rdi,rax
  60f2a2:	e8 89 fc ff ff       	call   60ef30
  60f2a7:	85 c0                	test   eax,eax
  60f2a9:	75 20                	jne    60f2cb
  60f2ab:	8b 4d b0             	mov    ecx,DWORD PTR [rbp-0x50]
  60f2ae:	48 8d 55 cc          	lea    rdx,[rbp-0x34]
  60f2b2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60f2b6:	89 ce                	mov    esi,ecx
  60f2b8:	48 89 c7             	mov    rdi,rax
  60f2bb:	e8 fc fc ff ff       	call   60efbc
  60f2c0:	85 c0                	test   eax,eax
  60f2c2:	75 07                	jne    60f2cb
  60f2c4:	b8 01 00 00 00       	mov    eax,0x1
  60f2c9:	eb 05                	jmp    60f2d0
  60f2cb:	b8 00 00 00 00       	mov    eax,0x0
  60f2d0:	84 c0                	test   al,al
  60f2d2:	74 0a                	je     60f2de
  60f2d4:	b8 00 00 00 00       	mov    eax,0x0
  60f2d9:	e9 66 02 00 00       	jmp    60f544
  60f2de:	c7 45 dc 0a 00 00 00 	mov    DWORD PTR [rbp-0x24],0xa
  60f2e5:	c7 45 e0 ff ff ff ff 	mov    DWORD PTR [rbp-0x20],0xffffffff
  60f2ec:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  60f2f0:	0f 84 c8 01 00 00    	je     60f4be
  60f2f6:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  60f2fd:	eb 59                	jmp    60f358
  60f2ff:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  60f302:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60f306:	48 63 d2             	movsxd rdx,edx
  60f309:	48 81 c2 c8 02 00 00 	add    rdx,0x2c8
  60f310:	8b 54 90 08          	mov    edx,DWORD PTR [rax+rdx*4+0x8]
  60f314:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  60f317:	39 c2                	cmp    edx,eax
  60f319:	74 19                	je     60f334
  60f31b:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  60f31e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60f322:	48 63 d2             	movsxd rdx,edx
  60f325:	48 81 c2 c8 02 00 00 	add    rdx,0x2c8
  60f32c:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  60f330:	85 c0                	test   eax,eax
  60f332:	75 20                	jne    60f354
  60f334:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  60f337:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  60f33a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60f33e:	48 63 c9             	movsxd rcx,ecx
  60f341:	48 81 c1 c8 02 00 00 	add    rcx,0x2c8
  60f348:	89 54 88 08          	mov    DWORD PTR [rax+rcx*4+0x8],edx
  60f34c:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  60f34f:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  60f352:	eb 11                	jmp    60f365
  60f354:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  60f358:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  60f35b:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  60f35e:	0f 9c c0             	setl   al
  60f361:	84 c0                	test   al,al
  60f363:	75 9a                	jne    60f2ff
  60f365:	83 7d e0 ff          	cmp    DWORD PTR [rbp-0x20],0xffffffff
  60f369:	0f 85 8b 00 00 00    	jne    60f3fa
  60f36f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60f373:	8b 88 50 0b 00 00    	mov    ecx,DWORD PTR [rax+0xb50]
  60f379:	89 ca                	mov    edx,ecx
  60f37b:	89 d0                	mov    eax,edx
  60f37d:	c1 fa 1f             	sar    edx,0x1f
  60f380:	f7 7d dc             	idiv   DWORD PTR [rbp-0x24]
  60f383:	89 55 e8             	mov    DWORD PTR [rbp-0x18],edx
  60f386:	8d 51 01             	lea    edx,[rcx+0x1]
  60f389:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60f38d:	89 90 50 0b 00 00    	mov    DWORD PTR [rax+0xb50],edx
  60f393:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  60f396:	48 98                	cdqe
  60f398:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  60f39f:	00
  60f3a0:	48 8d 05 19 ee d8 00 	lea    rax,[rip+0xd8ee19]        # 139e1c0
  60f3a7:	8b 14 02             	mov    edx,DWORD PTR [rdx+rax*1]
  60f3aa:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60f3ae:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  60f3b5:	41 b9 00 00 00 00    	mov    r9d,0x0
  60f3bb:	41 b8 00 00 00 00    	mov    r8d,0x0
  60f3c1:	b9 00 00 00 00       	mov    ecx,0x0
  60f3c6:	48 89 c6             	mov    rsi,rax
  60f3c9:	48 8b 05 18 d6 87 01 	mov    rax,QWORD PTR [rip+0x187d618]        # 1e8c9e8
  60f3d0:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60f3d7:	e8 84 d1 03 00       	call   64c560
  60f3dc:	8b 4d e8             	mov    ecx,DWORD PTR [rbp-0x18]
  60f3df:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  60f3e2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60f3e6:	48 63 c9             	movsxd rcx,ecx
  60f3e9:	48 81 c1 c8 02 00 00 	add    rcx,0x2c8
  60f3f0:	89 54 88 08          	mov    DWORD PTR [rax+rcx*4+0x8],edx
  60f3f4:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  60f3f7:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  60f3fa:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60f3fe:	48 8d 90 f8 0a 00 00 	lea    rdx,[rax+0xaf8]
  60f405:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  60f409:	48 89 c6             	mov    rsi,rax
  60f40c:	48 89 d7             	mov    rdi,rdx
  60f40f:	e8 1a 7f 00 00       	call   61732e
  60f414:	0f b7 55 ac          	movzx  edx,WORD PTR [rbp-0x54]
  60f418:	66 89 50 18          	mov    WORD PTR [rax+0x18],dx
  60f41c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60f420:	48 8d 90 f8 0a 00 00 	lea    rdx,[rax+0xaf8]
  60f427:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  60f42b:	48 89 c6             	mov    rsi,rax
  60f42e:	48 89 d7             	mov    rdi,rdx
  60f431:	e8 f8 7e 00 00       	call   61732e
  60f436:	c6 40 1a 64          	mov    BYTE PTR [rax+0x1a],0x64
  60f43a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60f43e:	48 8d 90 f8 0a 00 00 	lea    rdx,[rax+0xaf8]
  60f445:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  60f449:	48 89 c6             	mov    rsi,rax
  60f44c:	48 89 d7             	mov    rdi,rdx
  60f44f:	e8 da 7e 00 00       	call   61732e
  60f454:	48 8d 48 1b          	lea    rcx,[rax+0x1b]
  60f458:	48 8d 45 a8          	lea    rax,[rbp-0x58]
  60f45c:	ba 02 00 00 00       	mov    edx,0x2
  60f461:	48 89 c6             	mov    rsi,rax
  60f464:	48 89 cf             	mov    rdi,rcx
  60f467:	e8 5c cb e3 ff       	call   44bfc8
  60f46c:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  60f46f:	0f b7 45 a8          	movzx  eax,WORD PTR [rbp-0x58]
  60f473:	0f b7 f0             	movzx  esi,ax
  60f476:	0f b7 5d ac          	movzx  ebx,WORD PTR [rbp-0x54]
  60f47a:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  60f47d:	48 98                	cdqe
  60f47f:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  60f486:	00
  60f487:	48 8d 05 32 ed d8 00 	lea    rax,[rip+0xd8ed32]        # 139e1c0
  60f48e:	8b 14 02             	mov    edx,DWORD PTR [rdx+rax*1]
  60f491:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60f495:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  60f498:	41 89 f1             	mov    r9d,esi
  60f49b:	41 89 d8             	mov    r8d,ebx
  60f49e:	b9 01 00 00 00       	mov    ecx,0x1
  60f4a3:	48 89 c6             	mov    rsi,rax
  60f4a6:	48 8b 05 3b d5 87 01 	mov    rax,QWORD PTR [rip+0x187d53b]        # 1e8c9e8
  60f4ad:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60f4b4:	e8 a7 d0 03 00       	call   64c560
  60f4b9:	e9 81 00 00 00       	jmp    60f53f
  60f4be:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  60f4c5:	eb 6b                	jmp    60f532
  60f4c7:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  60f4ca:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60f4ce:	48 63 d2             	movsxd rdx,edx
  60f4d1:	48 81 c2 c8 02 00 00 	add    rdx,0x2c8
  60f4d8:	8b 54 90 08          	mov    edx,DWORD PTR [rax+rdx*4+0x8]
  60f4dc:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  60f4df:	39 c2                	cmp    edx,eax
  60f4e1:	75 4b                	jne    60f52e
  60f4e3:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  60f4e6:	48 98                	cdqe
  60f4e8:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  60f4ef:	00
  60f4f0:	48 8d 05 c9 ec d8 00 	lea    rax,[rip+0xd8ecc9]        # 139e1c0
  60f4f7:	8b 14 02             	mov    edx,DWORD PTR [rdx+rax*1]
  60f4fa:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60f4fe:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  60f505:	41 b9 00 00 00 00    	mov    r9d,0x0
  60f50b:	41 b8 00 00 00 00    	mov    r8d,0x0
  60f511:	b9 00 00 00 00       	mov    ecx,0x0
  60f516:	48 89 c6             	mov    rsi,rax
  60f519:	48 8b 05 c8 d4 87 01 	mov    rax,QWORD PTR [rip+0x187d4c8]        # 1e8c9e8
  60f520:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60f527:	e8 34 d0 03 00       	call   64c560
  60f52c:	eb 11                	jmp    60f53f
  60f52e:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  60f532:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  60f535:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  60f538:	0f 9c c0             	setl   al
  60f53b:	84 c0                	test   al,al
  60f53d:	75 88                	jne    60f4c7
  60f53f:	b8 01 00 00 00       	mov    eax,0x1
  60f544:	48 83 c4 68          	add    rsp,0x68
  60f548:	5b                   	pop    rbx
  60f549:	c9                   	leave
  60f54a:	c3                   	ret
