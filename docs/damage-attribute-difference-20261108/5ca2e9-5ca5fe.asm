  5ca2e9:	83 bd f4 fc ff ff 0a 	cmp    DWORD PTR [rbp-0x30c],0xa
  5ca2f0:	74 16                	je     5ca308
  5ca2f2:	83 bd f4 fc ff ff 0c 	cmp    DWORD PTR [rbp-0x30c],0xc
  5ca2f9:	74 0d                	je     5ca308
  5ca2fb:	83 bd f4 fc ff ff 0d 	cmp    DWORD PTR [rbp-0x30c],0xd
  5ca302:	0f 85 f6 02 00 00    	jne    5ca5fe
  5ca308:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca30f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca315:	be 91 01 00 00       	mov    esi,0x191
  5ca31a:	48 89 c7             	mov    rdi,rax
  5ca31d:	e8 18 a5 f0 ff       	call   4d483a
  5ca322:	89 c3                	mov    ebx,eax
  5ca324:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca32b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca331:	be 92 01 00 00       	mov    esi,0x192
  5ca336:	48 89 c7             	mov    rdi,rax
  5ca339:	e8 fc a4 f0 ff       	call   4d483a
  5ca33e:	89 da                	mov    edx,ebx
  5ca340:	29 c2                	sub    edx,eax
  5ca342:	89 d0                	mov    eax,edx
  5ca344:	89 85 18 fe ff ff    	mov    DWORD PTR [rbp-0x1e8],eax
  5ca34a:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca351:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca357:	be 93 01 00 00       	mov    esi,0x193
  5ca35c:	48 89 c7             	mov    rdi,rax
  5ca35f:	e8 d6 a4 f0 ff       	call   4d483a
  5ca364:	89 c3                	mov    ebx,eax
  5ca366:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca36d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca373:	be 94 01 00 00       	mov    esi,0x194
  5ca378:	48 89 c7             	mov    rdi,rax
  5ca37b:	e8 ba a4 f0 ff       	call   4d483a
  5ca380:	89 d9                	mov    ecx,ebx
  5ca382:	29 c1                	sub    ecx,eax
  5ca384:	89 c8                	mov    eax,ecx
  5ca386:	89 85 1c fe ff ff    	mov    DWORD PTR [rbp-0x1e4],eax
  5ca38c:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca393:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca399:	be 95 01 00 00       	mov    esi,0x195
  5ca39e:	48 89 c7             	mov    rdi,rax
  5ca3a1:	e8 94 a4 f0 ff       	call   4d483a
  5ca3a6:	89 c3                	mov    ebx,eax
  5ca3a8:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca3af:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca3b5:	be 96 01 00 00       	mov    esi,0x196
  5ca3ba:	48 89 c7             	mov    rdi,rax
  5ca3bd:	e8 78 a4 f0 ff       	call   4d483a
  5ca3c2:	89 da                	mov    edx,ebx
  5ca3c4:	29 c2                	sub    edx,eax
  5ca3c6:	89 d0                	mov    eax,edx
  5ca3c8:	89 85 20 fe ff ff    	mov    DWORD PTR [rbp-0x1e0],eax
  5ca3ce:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca3d5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca3db:	be 97 01 00 00       	mov    esi,0x197
  5ca3e0:	48 89 c7             	mov    rdi,rax
  5ca3e3:	e8 52 a4 f0 ff       	call   4d483a
  5ca3e8:	89 c3                	mov    ebx,eax
  5ca3ea:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca3f1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca3f7:	be 98 01 00 00       	mov    esi,0x198
  5ca3fc:	48 89 c7             	mov    rdi,rax
  5ca3ff:	e8 36 a4 f0 ff       	call   4d483a
  5ca404:	89 d9                	mov    ecx,ebx
  5ca406:	29 c1                	sub    ecx,eax
  5ca408:	89 c8                	mov    eax,ecx
  5ca40a:	89 85 24 fe ff ff    	mov    DWORD PTR [rbp-0x1dc],eax
  5ca410:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca417:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca41d:	be 99 01 00 00       	mov    esi,0x199
  5ca422:	48 89 c7             	mov    rdi,rax
  5ca425:	e8 10 a4 f0 ff       	call   4d483a
  5ca42a:	89 c3                	mov    ebx,eax
  5ca42c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca433:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca439:	be 9a 01 00 00       	mov    esi,0x19a
  5ca43e:	48 89 c7             	mov    rdi,rax
  5ca441:	e8 f4 a3 f0 ff       	call   4d483a
  5ca446:	89 da                	mov    edx,ebx
  5ca448:	29 c2                	sub    edx,eax
  5ca44a:	89 d0                	mov    eax,edx
  5ca44c:	89 85 28 fe ff ff    	mov    DWORD PTR [rbp-0x1d8],eax
  5ca452:	b8 00 00 00 00       	mov    eax,0x0
  5ca457:	83 bd 18 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1e8],0x0
  5ca45e:	0f 49 85 18 fe ff ff 	cmovns eax,DWORD PTR [rbp-0x1e8]
  5ca465:	89 85 18 fe ff ff    	mov    DWORD PTR [rbp-0x1e8],eax
  5ca46b:	b8 00 00 00 00       	mov    eax,0x0
  5ca470:	83 bd 1c fe ff ff 00 	cmp    DWORD PTR [rbp-0x1e4],0x0
  5ca477:	0f 49 85 1c fe ff ff 	cmovns eax,DWORD PTR [rbp-0x1e4]
  5ca47e:	89 85 1c fe ff ff    	mov    DWORD PTR [rbp-0x1e4],eax
  5ca484:	b8 00 00 00 00       	mov    eax,0x0
  5ca489:	83 bd 20 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1e0],0x0
  5ca490:	0f 49 85 20 fe ff ff 	cmovns eax,DWORD PTR [rbp-0x1e0]
  5ca497:	89 85 20 fe ff ff    	mov    DWORD PTR [rbp-0x1e0],eax
  5ca49d:	b8 00 00 00 00       	mov    eax,0x0
  5ca4a2:	83 bd 24 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1dc],0x0
  5ca4a9:	0f 49 85 24 fe ff ff 	cmovns eax,DWORD PTR [rbp-0x1dc]
  5ca4b0:	89 85 24 fe ff ff    	mov    DWORD PTR [rbp-0x1dc],eax
  5ca4b6:	b8 00 00 00 00       	mov    eax,0x0
  5ca4bb:	83 bd 28 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1d8],0x0
  5ca4c2:	0f 49 85 28 fe ff ff 	cmovns eax,DWORD PTR [rbp-0x1d8]
  5ca4c9:	89 85 28 fe ff ff    	mov    DWORD PTR [rbp-0x1d8],eax
  5ca4cf:	8b 85 1c fe ff ff    	mov    eax,DWORD PTR [rbp-0x1e4]
  5ca4d5:	8b 95 18 fe ff ff    	mov    edx,DWORD PTR [rbp-0x1e8]
  5ca4db:	8d 04 02             	lea    eax,[rdx+rax*1]
  5ca4de:	03 85 20 fe ff ff    	add    eax,DWORD PTR [rbp-0x1e0]
  5ca4e4:	03 85 24 fe ff ff    	add    eax,DWORD PTR [rbp-0x1dc]
  5ca4ea:	03 85 28 fe ff ff    	add    eax,DWORD PTR [rbp-0x1d8]
  5ca4f0:	89 85 2c fe ff ff    	mov    DWORD PTR [rbp-0x1d4],eax
  5ca4f6:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca4fd:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ca503:	83 f8 05             	cmp    eax,0x5
  5ca506:	0f 85 83 00 00 00    	jne    5ca58f
  5ca50c:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca513:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ca519:	83 f8 05             	cmp    eax,0x5
  5ca51c:	75 71                	jne    5ca58f
  5ca51e:	8b 85 2c fe ff ff    	mov    eax,DWORD PTR [rbp-0x1d4]
  5ca524:	69 c0 2c 01 00 00    	imul   eax,eax,0x12c
  5ca52a:	8b 95 2c fe ff ff    	mov    edx,DWORD PTR [rbp-0x1d4]
  5ca530:	83 c2 64             	add    edx,0x64
  5ca533:	89 95 b0 f8 ff ff    	mov    DWORD PTR [rbp-0x750],edx
  5ca539:	89 c2                	mov    edx,eax
  5ca53b:	c1 fa 1f             	sar    edx,0x1f
  5ca53e:	f7 bd b0 f8 ff ff    	idiv   DWORD PTR [rbp-0x750]
  5ca544:	89 85 2c fe ff ff    	mov    DWORD PTR [rbp-0x1d4],eax
  5ca54a:	8b 85 2c fe ff ff    	mov    eax,DWORD PTR [rbp-0x1d4]
  5ca550:	05 e8 03 00 00       	add    eax,0x3e8
  5ca555:	48 98                	cdqe
  5ca557:	48 89 c1             	mov    rcx,rax
  5ca55a:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5ca561:	ff
  5ca562:	48 ba cf f7 53 e3 a5 	movabs rdx,0x20c49ba5e353f7cf
  5ca569:	9b c4 20
  5ca56c:	48 89 c8             	mov    rax,rcx
  5ca56f:	48 f7 ea             	imul   rdx
  5ca572:	48 c1 fa 07          	sar    rdx,0x7
  5ca576:	48 89 c8             	mov    rax,rcx
  5ca579:	48 c1 f8 3f          	sar    rax,0x3f
  5ca57d:	48 89 d1             	mov    rcx,rdx
  5ca580:	48 29 c1             	sub    rcx,rax
  5ca583:	48 89 c8             	mov    rax,rcx
  5ca586:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5ca58d:	eb 6f                	jmp    5ca5fe
  5ca58f:	8b 85 2c fe ff ff    	mov    eax,DWORD PTR [rbp-0x1d4]
  5ca595:	69 c0 d0 07 00 00    	imul   eax,eax,0x7d0
  5ca59b:	8b 95 2c fe ff ff    	mov    edx,DWORD PTR [rbp-0x1d4]
  5ca5a1:	83 c2 64             	add    edx,0x64
  5ca5a4:	89 95 b0 f8 ff ff    	mov    DWORD PTR [rbp-0x750],edx
  5ca5aa:	89 c2                	mov    edx,eax
  5ca5ac:	c1 fa 1f             	sar    edx,0x1f
  5ca5af:	f7 bd b0 f8 ff ff    	idiv   DWORD PTR [rbp-0x750]
  5ca5b5:	89 85 2c fe ff ff    	mov    DWORD PTR [rbp-0x1d4],eax
  5ca5bb:	8b 85 2c fe ff ff    	mov    eax,DWORD PTR [rbp-0x1d4]
  5ca5c1:	05 e8 03 00 00       	add    eax,0x3e8
  5ca5c6:	48 98                	cdqe
  5ca5c8:	48 89 c1             	mov    rcx,rax
  5ca5cb:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5ca5d2:	ff
  5ca5d3:	48 ba cf f7 53 e3 a5 	movabs rdx,0x20c49ba5e353f7cf
  5ca5da:	9b c4 20
  5ca5dd:	48 89 c8             	mov    rax,rcx
  5ca5e0:	48 f7 ea             	imul   rdx
  5ca5e3:	48 c1 fa 07          	sar    rdx,0x7
  5ca5e7:	48 89 c8             	mov    rax,rcx
  5ca5ea:	48 c1 f8 3f          	sar    rax,0x3f
  5ca5ee:	48 89 d1             	mov    rcx,rdx
  5ca5f1:	48 29 c1             	sub    rcx,rax
  5ca5f4:	48 89 c8             	mov    rax,rcx
  5ca5f7:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
