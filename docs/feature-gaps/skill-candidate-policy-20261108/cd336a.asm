Static verified ELF disassembly; nearest-symbol annotations removed.

  cd336a:	55                   	push   rbp
  cd336b:	48 89 e5             	mov    rbp,rsp
  cd336e:	48 83 ec 60          	sub    rsp,0x60
  cd3372:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  cd3376:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  cd337a:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  cd337e:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  cd3382:	48 8b 00             	mov    rax,QWORD PTR [rax]
  cd3385:	48 83 c0 10          	add    rax,0x10
  cd3389:	48 8b 00             	mov    rax,QWORD PTR [rax]
  cd338c:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  cd3390:	be 00 00 00 00       	mov    esi,0x0
  cd3395:	48 89 d7             	mov    rdi,rdx
  cd3398:	ff d0                	call   rax
  cd339a:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  cd339d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  cd33a1:	48 05 c0 01 00 00    	add    rax,0x1c0
  cd33a7:	be e6 01 00 00       	mov    esi,0x1e6
  cd33ac:	48 89 c7             	mov    rdi,rax
  cd33af:	e8 86 14 80 ff       	call   4d483a
  cd33b4:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  cd33b7:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  cd33ba:	85 c0                	test   eax,eax
  cd33bc:	0f 8e 84 00 00 00    	jle    cd3446
  cd33c2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  cd33c6:	48 8d 50 38          	lea    rdx,[rax+0x38]
  cd33ca:	48 8d 45 e8          	lea    rax,[rbp-0x18]
  cd33ce:	48 89 c6             	mov    rsi,rax
  cd33d1:	48 89 d7             	mov    rdi,rdx
  cd33d4:	e8 7d 5f 00 00       	call   cd9356
  cd33d9:	89 45 f0             	mov    DWORD PTR [rbp-0x10],eax
  cd33dc:	83 7d f0 00          	cmp    DWORD PTR [rbp-0x10],0x0
  cd33e0:	7e 64                	jle    cd3446
  cd33e2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  cd33e6:	48 8d 50 38          	lea    rdx,[rax+0x38]
  cd33ea:	48 8d 45 e8          	lea    rax,[rbp-0x18]
  cd33ee:	48 89 c6             	mov    rsi,rax
  cd33f1:	48 89 d7             	mov    rdi,rdx
  cd33f4:	e8 83 5f 00 00       	call   cd937c
  cd33f9:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  cd33fd:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  cd3404:	eb 33                	jmp    cd3439
  cd3406:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  cd340a:	48 89 c7             	mov    rdi,rax
  cd340d:	e8 ce 7b 87 ff       	call   54afe0
  cd3412:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  cd3415:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  cd3418:	0f 94 c0             	sete   al
  cd341b:	84 c0                	test   al,al
  cd341d:	74 0a                	je     cd3429
  cd341f:	b8 00 00 00 00       	mov    eax,0x0
  cd3424:	e9 cf 00 00 00       	jmp    cd34f8
  cd3429:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  cd342d:	48 89 c7             	mov    rdi,rax
  cd3430:	e8 65 3d e0 ff       	call   ad719a
  cd3435:	83 45 f4 01          	add    DWORD PTR [rbp-0xc],0x1
  cd3439:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  cd343c:	3b 45 f0             	cmp    eax,DWORD PTR [rbp-0x10]
  cd343f:	0f 9c c0             	setl   al
  cd3442:	84 c0                	test   al,al
  cd3444:	75 c0                	jne    cd3406
  cd3446:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  cd344a:	48 05 c0 01 00 00    	add    rax,0x1c0
  cd3450:	be e7 01 00 00       	mov    esi,0x1e7
  cd3455:	48 89 c7             	mov    rdi,rax
  cd3458:	e8 dd 13 80 ff       	call   4d483a
  cd345d:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  cd3460:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  cd3463:	85 c0                	test   eax,eax
  cd3465:	0f 8e 88 00 00 00    	jle    cd34f3
  cd346b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  cd346f:	48 8d 50 08          	lea    rdx,[rax+0x8]
  cd3473:	48 8d 45 e4          	lea    rax,[rbp-0x1c]
  cd3477:	48 89 c6             	mov    rsi,rax
  cd347a:	48 89 d7             	mov    rdi,rdx
  cd347d:	e8 d4 5e 00 00       	call   cd9356
  cd3482:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  cd3485:	83 7d f8 00          	cmp    DWORD PTR [rbp-0x8],0x0
  cd3489:	7e 61                	jle    cd34ec
  cd348b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  cd348f:	48 8d 50 08          	lea    rdx,[rax+0x8]
  cd3493:	48 8d 45 e4          	lea    rax,[rbp-0x1c]
  cd3497:	48 89 c6             	mov    rsi,rax
  cd349a:	48 89 d7             	mov    rdi,rdx
  cd349d:	e8 da 5e 00 00       	call   cd937c
  cd34a2:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  cd34a6:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  cd34ad:	eb 30                	jmp    cd34df
  cd34af:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  cd34b3:	48 89 c7             	mov    rdi,rax
  cd34b6:	e8 25 7b 87 ff       	call   54afe0
  cd34bb:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  cd34be:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  cd34c1:	0f 94 c0             	sete   al
  cd34c4:	84 c0                	test   al,al
  cd34c6:	74 07                	je     cd34cf
  cd34c8:	b8 01 00 00 00       	mov    eax,0x1
  cd34cd:	eb 29                	jmp    cd34f8
  cd34cf:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  cd34d3:	48 89 c7             	mov    rdi,rax
  cd34d6:	e8 bf 3c e0 ff       	call   ad719a
  cd34db:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  cd34df:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  cd34e2:	3b 45 f8             	cmp    eax,DWORD PTR [rbp-0x8]
  cd34e5:	0f 9c c0             	setl   al
  cd34e8:	84 c0                	test   al,al
  cd34ea:	75 c3                	jne    cd34af
  cd34ec:	b8 00 00 00 00       	mov    eax,0x0
  cd34f1:	eb 05                	jmp    cd34f8
  cd34f3:	b8 01 00 00 00       	mov    eax,0x1
  cd34f8:	c9                   	leave
  cd34f9:	c3                   	ret
