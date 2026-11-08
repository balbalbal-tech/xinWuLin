  6cf32a:	55                   	push   rbp
  6cf32b:	48 89 e5             	mov    rbp,rsp
  6cf32e:	41 55                	push   r13
  6cf330:	41 54                	push   r12
  6cf332:	53                   	push   rbx
  6cf333:	48 83 ec 28          	sub    rsp,0x28
  6cf337:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  6cf33b:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  6cf33e:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  6cf345:	00
  6cf346:	bf 28 00 00 00       	mov    edi,0x28
  6cf34b:	e8 b0 5c c8 00       	call   1355000
  6cf350:	48 89 c3             	mov    rbx,rax
  6cf353:	48 89 d8             	mov    rax,rbx
  6cf356:	48 89 c7             	mov    rdi,rax
  6cf359:	e8 46 31 e2 ff       	call   4f24a4
  6cf35e:	48 89 5d d8          	mov    QWORD PTR [rbp-0x28],rbx
  6cf362:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6cf366:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6cf369:	89 50 18             	mov    DWORD PTR [rax+0x18],edx
  6cf36c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6cf370:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  6cf374:	48 83 c2 68          	add    rdx,0x68
  6cf378:	48 89 c6             	mov    rsi,rax
  6cf37b:	48 89 d7             	mov    rdi,rdx
  6cf37e:	e8 8d 54 e0 ff       	call   4d4810
  6cf383:	48 8b 05 96 cf 7b 01 	mov    rax,QWORD PTR [rip+0x17bcf96]        # 1e8c320
  6cf38a:	48 89 c7             	mov    rdi,rax
  6cf38d:	e8 80 30 e2 ff       	call   4f2412
  6cf392:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6cf395:	48 63 d2             	movsxd rdx,edx
  6cf398:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  6cf39f:	48 01 d0             	add    rax,rdx
  6cf3a2:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  6cf3a5:	85 c0                	test   eax,eax
  6cf3a7:	78 2d                	js     6cf3d6
  6cf3a9:	48 8b 05 70 cf 7b 01 	mov    rax,QWORD PTR [rip+0x17bcf70]        # 1e8c320
  6cf3b0:	48 89 c7             	mov    rdi,rax
  6cf3b3:	e8 5a 30 e2 ff       	call   4f2412
  6cf3b8:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6cf3bb:	48 63 d2             	movsxd rdx,edx
  6cf3be:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  6cf3c5:	48 01 d0             	add    rax,rdx
  6cf3c8:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6cf3cb:	85 c0                	test   eax,eax
  6cf3cd:	78 07                	js     6cf3d6
  6cf3cf:	b8 01 00 00 00       	mov    eax,0x1
  6cf3d4:	eb 05                	jmp    6cf3db
  6cf3d6:	b8 00 00 00 00       	mov    eax,0x0
  6cf3db:	84 c0                	test   al,al
  6cf3dd:	0f 84 0e 01 00 00    	je     6cf4f1
  6cf3e3:	48 8b 05 36 cf 7b 01 	mov    rax,QWORD PTR [rip+0x17bcf36]        # 1e8c320
  6cf3ea:	48 89 c7             	mov    rdi,rax
  6cf3ed:	e8 20 30 e2 ff       	call   4f2412
  6cf3f2:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6cf3f5:	48 63 d2             	movsxd rdx,edx
  6cf3f8:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  6cf3ff:	48 01 d0             	add    rax,rdx
  6cf402:	44 8b 60 20          	mov    r12d,DWORD PTR [rax+0x20]
  6cf406:	48 8b 05 13 cf 7b 01 	mov    rax,QWORD PTR [rip+0x17bcf13]        # 1e8c320
  6cf40d:	48 89 c7             	mov    rdi,rax
  6cf410:	e8 fd 2f e2 ff       	call   4f2412
  6cf415:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6cf418:	48 63 d2             	movsxd rdx,edx
  6cf41b:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  6cf422:	48 01 d0             	add    rax,rdx
  6cf425:	8b 58 1c             	mov    ebx,DWORD PTR [rax+0x1c]
  6cf428:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6cf42c:	41 b8 00 00 00 00    	mov    r8d,0x0
  6cf432:	b9 01 00 00 00       	mov    ecx,0x1
  6cf437:	44 89 e2             	mov    edx,r12d
  6cf43a:	89 de                	mov    esi,ebx
  6cf43c:	48 89 c7             	mov    rdi,rax
  6cf43f:	e8 72 06 00 00       	call   6cfab6
  6cf444:	48 8b 05 d5 ce 7b 01 	mov    rax,QWORD PTR [rip+0x17bced5]        # 1e8c320
  6cf44b:	48 89 c7             	mov    rdi,rax
  6cf44e:	e8 bf 2f e2 ff       	call   4f2412
  6cf453:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6cf456:	48 63 d2             	movsxd rdx,edx
  6cf459:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  6cf460:	48 01 d0             	add    rax,rdx
  6cf463:	8b 80 88 00 00 00    	mov    eax,DWORD PTR [rax+0x88]
  6cf469:	85 c0                	test   eax,eax
  6cf46b:	0f 9f c0             	setg   al
  6cf46e:	84 c0                	test   al,al
  6cf470:	74 7f                	je     6cf4f1
  6cf472:	48 8b 05 a7 ce 7b 01 	mov    rax,QWORD PTR [rip+0x17bcea7]        # 1e8c320
  6cf479:	48 89 c7             	mov    rdi,rax
  6cf47c:	e8 91 2f e2 ff       	call   4f2412
  6cf481:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6cf484:	48 63 d2             	movsxd rdx,edx
  6cf487:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  6cf48e:	48 01 d0             	add    rax,rdx
  6cf491:	44 8b a8 88 00 00 00 	mov    r13d,DWORD PTR [rax+0x88]
  6cf498:	48 8b 05 81 ce 7b 01 	mov    rax,QWORD PTR [rip+0x17bce81]        # 1e8c320
  6cf49f:	48 89 c7             	mov    rdi,rax
  6cf4a2:	e8 6b 2f e2 ff       	call   4f2412
  6cf4a7:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6cf4aa:	48 63 d2             	movsxd rdx,edx
  6cf4ad:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  6cf4b4:	48 01 d0             	add    rax,rdx
  6cf4b7:	44 8b 60 20          	mov    r12d,DWORD PTR [rax+0x20]
  6cf4bb:	48 8b 05 5e ce 7b 01 	mov    rax,QWORD PTR [rip+0x17bce5e]        # 1e8c320
  6cf4c2:	48 89 c7             	mov    rdi,rax
  6cf4c5:	e8 48 2f e2 ff       	call   4f2412
  6cf4ca:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6cf4cd:	48 63 d2             	movsxd rdx,edx
  6cf4d0:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  6cf4d7:	48 01 d0             	add    rax,rdx
  6cf4da:	8b 58 1c             	mov    ebx,DWORD PTR [rax+0x1c]
  6cf4dd:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6cf4e1:	44 89 e9             	mov    ecx,r13d
  6cf4e4:	44 89 e2             	mov    edx,r12d
  6cf4e7:	89 de                	mov    esi,ebx
  6cf4e9:	48 89 c7             	mov    rdi,rax
  6cf4ec:	e8 51 2a 00 00       	call   6d1f42
  6cf4f1:	48 83 c4 28          	add    rsp,0x28
  6cf4f5:	5b                   	pop    rbx
  6cf4f6:	41 5c                	pop    r12
  6cf4f8:	41 5d                	pop    r13
  6cf4fa:	c9                   	leave
  6cf4fb:	c3                   	ret
