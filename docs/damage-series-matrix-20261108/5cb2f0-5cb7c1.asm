  5cb2f0:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb2f7:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb2fd:	be 9b 00 00 00       	mov    esi,0x9b
  5cb302:	48 89 c7             	mov    rdi,rax
  5cb305:	e8 30 95 f0 ff       	call   4d483a
  5cb30a:	83 f8 06             	cmp    eax,0x6
  5cb30d:	75 25                	jne    5cb334
  5cb30f:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cb316:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb31c:	be 43 01 00 00       	mov    esi,0x143
  5cb321:	48 89 c7             	mov    rdi,rax
  5cb324:	e8 11 95 f0 ff       	call   4d483a
  5cb329:	85 c0                	test   eax,eax
  5cb32b:	7e 07                	jle    5cb334
  5cb32d:	b8 01 00 00 00       	mov    eax,0x1
  5cb332:	eb 05                	jmp    5cb339
  5cb334:	b8 00 00 00 00       	mov    eax,0x0
  5cb339:	84 c0                	test   al,al
  5cb33b:	74 5e                	je     5cb39b
  5cb33d:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cb344:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb34a:	be 43 01 00 00       	mov    esi,0x143
  5cb34f:	48 89 c7             	mov    rdi,rax
  5cb352:	e8 e3 94 f0 ff       	call   4d483a
  5cb357:	48 98                	cdqe
  5cb359:	48 89 c1             	mov    rcx,rax
  5cb35c:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5cb363:	ff
  5cb364:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5cb36b:	0a d7 a3
  5cb36e:	48 89 c8             	mov    rax,rcx
  5cb371:	48 f7 ea             	imul   rdx
  5cb374:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5cb378:	48 89 c2             	mov    rdx,rax
  5cb37b:	48 c1 fa 06          	sar    rdx,0x6
  5cb37f:	48 89 c8             	mov    rax,rcx
  5cb382:	48 c1 f8 3f          	sar    rax,0x3f
  5cb386:	48 89 d1             	mov    rcx,rdx
  5cb389:	48 29 c1             	sub    rcx,rax
  5cb38c:	48 89 c8             	mov    rax,rcx
  5cb38f:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5cb396:	e9 0b 04 00 00       	jmp    5cb7a6
  5cb39b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb3a2:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb3a8:	be 9b 00 00 00       	mov    esi,0x9b
  5cb3ad:	48 89 c7             	mov    rdi,rax
  5cb3b0:	e8 85 94 f0 ff       	call   4d483a
  5cb3b5:	83 f8 06             	cmp    eax,0x6
  5cb3b8:	75 27                	jne    5cb3e1
  5cb3ba:	83 bd f4 fc ff ff 09 	cmp    DWORD PTR [rbp-0x30c],0x9
  5cb3c1:	74 25                	je     5cb3e8
  5cb3c3:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cb3ca:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb3d0:	be 02 01 00 00       	mov    esi,0x102
  5cb3d5:	48 89 c7             	mov    rdi,rax
  5cb3d8:	e8 5d 94 f0 ff       	call   4d483a
  5cb3dd:	85 c0                	test   eax,eax
  5cb3df:	75 07                	jne    5cb3e8
  5cb3e1:	b8 01 00 00 00       	mov    eax,0x1
  5cb3e6:	eb 05                	jmp    5cb3ed
  5cb3e8:	b8 00 00 00 00       	mov    eax,0x0
  5cb3ed:	84 c0                	test   al,al
  5cb3ef:	0f 84 b1 03 00 00    	je     5cb7a6
  5cb3f5:	83 bd e8 fc ff ff 00 	cmp    DWORD PTR [rbp-0x318],0x0
  5cb3fc:	0f 84 84 00 00 00    	je     5cb486
  5cb402:	44 8b a5 e4 fc ff ff 	mov    r12d,DWORD PTR [rbp-0x31c]
  5cb409:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb410:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb416:	be 9b 00 00 00       	mov    esi,0x9b
  5cb41b:	48 89 c7             	mov    rdi,rax
  5cb41e:	e8 17 94 f0 ff       	call   4d483a
  5cb423:	48 8b 0d de 22 8c 01 	mov    rcx,QWORD PTR [rip+0x18c22de]        # 1e8d708
  5cb42a:	48 63 d8             	movsxd rbx,eax
  5cb42d:	49 63 d4             	movsxd rdx,r12d
  5cb430:	48 89 d0             	mov    rax,rdx
  5cb433:	48 c1 e0 03          	shl    rax,0x3
  5cb437:	48 29 d0             	sub    rax,rdx
  5cb43a:	48 01 d8             	add    rax,rbx
  5cb43d:	0f b6 04 08          	movzx  eax,BYTE PTR [rax+rcx*1]
  5cb441:	0f b6 c0             	movzx  eax,al
  5cb444:	48 89 c1             	mov    rcx,rax
  5cb447:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5cb44e:	ff
  5cb44f:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5cb456:	0a d7 a3
  5cb459:	48 89 c8             	mov    rax,rcx
  5cb45c:	48 f7 ea             	imul   rdx
  5cb45f:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5cb463:	48 89 c2             	mov    rdx,rax
  5cb466:	48 c1 fa 06          	sar    rdx,0x6
  5cb46a:	48 89 c8             	mov    rax,rcx
  5cb46d:	48 c1 f8 3f          	sar    rax,0x3f
  5cb471:	48 89 d1             	mov    rcx,rdx
  5cb474:	48 29 c1             	sub    rcx,rax
  5cb477:	48 89 c8             	mov    rax,rcx
  5cb47a:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5cb481:	e9 20 03 00 00       	jmp    5cb7a6
  5cb486:	83 bd e4 fc ff ff 00 	cmp    DWORD PTR [rbp-0x31c],0x0
  5cb48d:	0f 84 19 02 00 00    	je     5cb6ac
  5cb493:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb49a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb4a0:	be 9b 00 00 00       	mov    esi,0x9b
  5cb4a5:	48 89 c7             	mov    rdi,rax
  5cb4a8:	e8 8d 93 f0 ff       	call   4d483a
  5cb4ad:	3b 85 e4 fc ff ff    	cmp    eax,DWORD PTR [rbp-0x31c]
  5cb4b3:	0f 94 c0             	sete   al
  5cb4b6:	84 c0                	test   al,al
  5cb4b8:	0f 84 84 00 00 00    	je     5cb542
  5cb4be:	44 8b a5 e4 fc ff ff 	mov    r12d,DWORD PTR [rbp-0x31c]
  5cb4c5:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb4cc:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb4d2:	be 9b 00 00 00       	mov    esi,0x9b
  5cb4d7:	48 89 c7             	mov    rdi,rax
  5cb4da:	e8 5b 93 f0 ff       	call   4d483a
  5cb4df:	48 8b 0d 22 22 8c 01 	mov    rcx,QWORD PTR [rip+0x18c2222]        # 1e8d708
  5cb4e6:	48 63 d8             	movsxd rbx,eax
  5cb4e9:	49 63 d4             	movsxd rdx,r12d
  5cb4ec:	48 89 d0             	mov    rax,rdx
  5cb4ef:	48 c1 e0 03          	shl    rax,0x3
  5cb4f3:	48 29 d0             	sub    rax,rdx
  5cb4f6:	48 01 d8             	add    rax,rbx
  5cb4f9:	0f b6 04 08          	movzx  eax,BYTE PTR [rax+rcx*1]
  5cb4fd:	0f b6 c0             	movzx  eax,al
  5cb500:	48 89 c1             	mov    rcx,rax
  5cb503:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5cb50a:	ff
  5cb50b:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5cb512:	0a d7 a3
  5cb515:	48 89 c8             	mov    rax,rcx
  5cb518:	48 f7 ea             	imul   rdx
  5cb51b:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5cb51f:	48 89 c2             	mov    rdx,rax
  5cb522:	48 c1 fa 06          	sar    rdx,0x6
  5cb526:	48 89 c8             	mov    rax,rcx
  5cb529:	48 c1 f8 3f          	sar    rax,0x3f
  5cb52d:	48 89 d1             	mov    rcx,rdx
  5cb530:	48 29 c1             	sub    rcx,rax
  5cb533:	48 89 c8             	mov    rax,rcx
  5cb536:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5cb53d:	e9 64 02 00 00       	jmp    5cb7a6
  5cb542:	44 8b a5 e4 fc ff ff 	mov    r12d,DWORD PTR [rbp-0x31c]
  5cb549:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb550:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb556:	be 9b 00 00 00       	mov    esi,0x9b
  5cb55b:	48 89 c7             	mov    rdi,rax
  5cb55e:	e8 d7 92 f0 ff       	call   4d483a
  5cb563:	48 8b 0d 9e 21 8c 01 	mov    rcx,QWORD PTR [rip+0x18c219e]        # 1e8d708
  5cb56a:	48 63 d8             	movsxd rbx,eax
  5cb56d:	49 63 d4             	movsxd rdx,r12d
  5cb570:	48 89 d0             	mov    rax,rdx
  5cb573:	48 c1 e0 03          	shl    rax,0x3
  5cb577:	48 29 d0             	sub    rax,rdx
  5cb57a:	48 01 d8             	add    rax,rbx
  5cb57d:	0f b6 04 08          	movzx  eax,BYTE PTR [rax+rcx*1]
  5cb581:	3c 64                	cmp    al,0x64
  5cb583:	0f 97 c0             	seta   al
  5cb586:	84 c0                	test   al,al
  5cb588:	0f 84 98 00 00 00    	je     5cb626
  5cb58e:	f2 48 0f 2a 85 90 fd 	cvtsi2sd xmm0,QWORD PTR [rbp-0x270]
  5cb595:	ff ff
  5cb597:	f2 0f 11 85 c8 f8 ff 	movsd  QWORD PTR [rbp-0x738],xmm0
  5cb59e:	ff
  5cb59f:	44 8b a5 e4 fc ff ff 	mov    r12d,DWORD PTR [rbp-0x31c]
  5cb5a6:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb5ad:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb5b3:	be 9b 00 00 00       	mov    esi,0x9b
  5cb5b8:	48 89 c7             	mov    rdi,rax
  5cb5bb:	e8 7a 92 f0 ff       	call   4d483a
  5cb5c0:	48 8b 0d 41 21 8c 01 	mov    rcx,QWORD PTR [rip+0x18c2141]        # 1e8d708
  5cb5c7:	48 63 d8             	movsxd rbx,eax
  5cb5ca:	49 63 d4             	movsxd rdx,r12d
  5cb5cd:	48 89 d0             	mov    rax,rdx
  5cb5d0:	48 c1 e0 03          	shl    rax,0x3
  5cb5d4:	48 29 d0             	sub    rax,rdx
  5cb5d7:	48 01 d8             	add    rax,rbx
  5cb5da:	0f b6 04 08          	movzx  eax,BYTE PTR [rax+rcx*1]
  5cb5de:	0f b6 c0             	movzx  eax,al
  5cb5e1:	83 e8 64             	sub    eax,0x64
  5cb5e4:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  5cb5e8:	f2 0f 10 0d e0 83 dc 	movsd  xmm1,QWORD PTR [rip+0xdc83e0]        # 13939d0
  5cb5ef:	00
  5cb5f0:	f2 0f 59 c1          	mulsd  xmm0,xmm1
  5cb5f4:	f2 0f 10 0d c4 83 dc 	movsd  xmm1,QWORD PTR [rip+0xdc83c4]        # 13939c0
  5cb5fb:	00
  5cb5fc:	f2 0f 58 c1          	addsd  xmm0,xmm1
  5cb600:	f2 0f 59 85 c8 f8 ff 	mulsd  xmm0,QWORD PTR [rbp-0x738]
  5cb607:	ff
  5cb608:	f2 0f 10 0d b0 83 dc 	movsd  xmm1,QWORD PTR [rip+0xdc83b0]        # 13939c0
  5cb60f:	00
  5cb610:	f2 0f 5e c1          	divsd  xmm0,xmm1
  5cb614:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  5cb618:	48 98                	cdqe
  5cb61a:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5cb621:	e9 80 01 00 00       	jmp    5cb7a6
  5cb626:	44 8b a5 e4 fc ff ff 	mov    r12d,DWORD PTR [rbp-0x31c]
  5cb62d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb634:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb63a:	be 9b 00 00 00       	mov    esi,0x9b
  5cb63f:	48 89 c7             	mov    rdi,rax
  5cb642:	e8 f3 91 f0 ff       	call   4d483a
  5cb647:	48 8b 0d ba 20 8c 01 	mov    rcx,QWORD PTR [rip+0x18c20ba]        # 1e8d708
  5cb64e:	48 63 d8             	movsxd rbx,eax
  5cb651:	49 63 d4             	movsxd rdx,r12d
  5cb654:	48 89 d0             	mov    rax,rdx
  5cb657:	48 c1 e0 03          	shl    rax,0x3
  5cb65b:	48 29 d0             	sub    rax,rdx
  5cb65e:	48 01 d8             	add    rax,rbx
  5cb661:	0f b6 04 08          	movzx  eax,BYTE PTR [rax+rcx*1]
  5cb665:	0f b6 c0             	movzx  eax,al
  5cb668:	48 89 c1             	mov    rcx,rax
  5cb66b:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5cb672:	ff
  5cb673:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5cb67a:	0a d7 a3
  5cb67d:	48 89 c8             	mov    rax,rcx
  5cb680:	48 f7 ea             	imul   rdx
  5cb683:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5cb687:	48 89 c2             	mov    rdx,rax
  5cb68a:	48 c1 fa 06          	sar    rdx,0x6
  5cb68e:	48 89 c8             	mov    rax,rcx
  5cb691:	48 c1 f8 3f          	sar    rax,0x3f
  5cb695:	48 89 d1             	mov    rcx,rdx
  5cb698:	48 29 c1             	sub    rcx,rax
  5cb69b:	48 89 c8             	mov    rax,rcx
  5cb69e:	48 98                	cdqe
  5cb6a0:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5cb6a7:	e9 fa 00 00 00       	jmp    5cb7a6
  5cb6ac:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cb6b3:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb6b9:	be 9c 00 00 00       	mov    esi,0x9c
  5cb6be:	48 89 c7             	mov    rdi,rax
  5cb6c1:	e8 74 91 f0 ff       	call   4d483a
  5cb6c6:	89 c3                	mov    ebx,eax
  5cb6c8:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb6cf:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb6d5:	be 9b 00 00 00       	mov    esi,0x9b
  5cb6da:	48 89 c7             	mov    rdi,rax
  5cb6dd:	e8 58 91 f0 ff       	call   4d483a
  5cb6e2:	48 8b 0d 1f 20 8c 01 	mov    rcx,QWORD PTR [rip+0x18c201f]        # 1e8d708
  5cb6e9:	48 63 f0             	movsxd rsi,eax
  5cb6ec:	48 63 d3             	movsxd rdx,ebx
  5cb6ef:	48 89 d0             	mov    rax,rdx
  5cb6f2:	48 c1 e0 03          	shl    rax,0x3
  5cb6f6:	48 29 d0             	sub    rax,rdx
  5cb6f9:	48 01 f0             	add    rax,rsi
  5cb6fc:	0f b6 04 08          	movzx  eax,BYTE PTR [rax+rcx*1]
  5cb700:	0f b6 c0             	movzx  eax,al
  5cb703:	89 85 c8 fe ff ff    	mov    DWORD PTR [rbp-0x138],eax
  5cb709:	83 bd c8 fe ff ff 64 	cmp    DWORD PTR [rbp-0x138],0x64
  5cb710:	7e 4d                	jle    5cb75f
  5cb712:	f2 48 0f 2a 8d 90 fd 	cvtsi2sd xmm1,QWORD PTR [rbp-0x270]
  5cb719:	ff ff
  5cb71b:	8b 85 c8 fe ff ff    	mov    eax,DWORD PTR [rbp-0x138]
  5cb721:	83 e8 64             	sub    eax,0x64
  5cb724:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  5cb728:	f2 0f 10 15 a8 82 dc 	movsd  xmm2,QWORD PTR [rip+0xdc82a8]        # 13939d8
  5cb72f:	00
  5cb730:	f2 0f 59 c2          	mulsd  xmm0,xmm2
  5cb734:	f2 0f 10 15 84 82 dc 	movsd  xmm2,QWORD PTR [rip+0xdc8284]        # 13939c0
  5cb73b:	00
  5cb73c:	f2 0f 58 c2          	addsd  xmm0,xmm2
  5cb740:	f2 0f 59 c1          	mulsd  xmm0,xmm1
  5cb744:	f2 0f 10 0d 74 82 dc 	movsd  xmm1,QWORD PTR [rip+0xdc8274]        # 13939c0
  5cb74b:	00
  5cb74c:	f2 0f 5e c1          	divsd  xmm0,xmm1
  5cb750:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  5cb754:	48 98                	cdqe
  5cb756:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5cb75d:	eb 47                	jmp    5cb7a6
  5cb75f:	8b 85 c8 fe ff ff    	mov    eax,DWORD PTR [rbp-0x138]
  5cb765:	48 98                	cdqe
  5cb767:	48 89 c1             	mov    rcx,rax
  5cb76a:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5cb771:	ff
  5cb772:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5cb779:	0a d7 a3
  5cb77c:	48 89 c8             	mov    rax,rcx
  5cb77f:	48 f7 ea             	imul   rdx
  5cb782:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5cb786:	48 89 c2             	mov    rdx,rax
  5cb789:	48 c1 fa 06          	sar    rdx,0x6
  5cb78d:	48 89 c8             	mov    rax,rcx
  5cb790:	48 c1 f8 3f          	sar    rax,0x3f
  5cb794:	48 89 d1             	mov    rcx,rdx
  5cb797:	48 29 c1             	sub    rcx,rax
  5cb79a:	48 89 c8             	mov    rax,rcx
  5cb79d:	48 98                	cdqe
  5cb79f:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5cb7a6:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5cb7ad:	48 8b 8d e0 f8 ff ff 	mov    rcx,QWORD PTR [rbp-0x720]
  5cb7b4:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb7bb:	48 89 ce             	mov    rsi,rcx
  5cb7be:	48 89 c7             	mov    rdi,rax
