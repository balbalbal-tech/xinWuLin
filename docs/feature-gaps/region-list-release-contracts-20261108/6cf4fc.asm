  6cf4fc:	55                   	push   rbp
  6cf4fd:	48 89 e5             	mov    rbp,rsp
  6cf500:	41 54                	push   r12
  6cf502:	53                   	push   rbx
  6cf503:	48 83 ec 20          	sub    rsp,0x20
  6cf507:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6cf50b:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  6cf50e:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  6cf515:	00
  6cf516:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6cf51a:	48 83 c0 68          	add    rax,0x68
  6cf51e:	48 89 c7             	mov    rdi,rax
  6cf521:	e8 82 2e e2 ff       	call   4f23a8
  6cf526:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6cf52a:	eb 48                	jmp    6cf574
  6cf52c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6cf530:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6cf533:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  6cf536:	75 2c                	jne    6cf564
  6cf538:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6cf53c:	48 89 c7             	mov    rdi,rax
  6cf53f:	e8 00 2e e2 ff       	call   4f2344
  6cf544:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6cf549:	74 37                	je     6cf582
  6cf54b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6cf54f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6cf552:	48 83 c0 08          	add    rax,0x8
  6cf556:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6cf559:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6cf55d:	48 89 d7             	mov    rdi,rdx
  6cf560:	ff d0                	call   rax
  6cf562:	eb 1f                	jmp    6cf583
  6cf564:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6cf568:	48 89 c7             	mov    rdi,rax
  6cf56b:	e8 9c 2d e2 ff       	call   4f230c
  6cf570:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6cf574:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6cf579:	0f 95 c0             	setne  al
  6cf57c:	84 c0                	test   al,al
  6cf57e:	75 ac                	jne    6cf52c
  6cf580:	eb 01                	jmp    6cf583
  6cf582:	90                   	nop
  6cf583:	48 8b 05 96 cd 7b 01 	mov    rax,QWORD PTR [rip+0x17bcd96]        # 1e8c320
  6cf58a:	48 89 c7             	mov    rdi,rax
  6cf58d:	e8 80 2e e2 ff       	call   4f2412
  6cf592:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6cf595:	48 63 d2             	movsxd rdx,edx
  6cf598:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  6cf59f:	48 01 d0             	add    rax,rdx
  6cf5a2:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  6cf5a5:	85 c0                	test   eax,eax
  6cf5a7:	78 2d                	js     6cf5d6
  6cf5a9:	48 8b 05 70 cd 7b 01 	mov    rax,QWORD PTR [rip+0x17bcd70]        # 1e8c320
  6cf5b0:	48 89 c7             	mov    rdi,rax
  6cf5b3:	e8 5a 2e e2 ff       	call   4f2412
  6cf5b8:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6cf5bb:	48 63 d2             	movsxd rdx,edx
  6cf5be:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  6cf5c5:	48 01 d0             	add    rax,rdx
  6cf5c8:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6cf5cb:	85 c0                	test   eax,eax
  6cf5cd:	78 07                	js     6cf5d6
  6cf5cf:	b8 01 00 00 00       	mov    eax,0x1
  6cf5d4:	eb 05                	jmp    6cf5db
  6cf5d6:	b8 00 00 00 00       	mov    eax,0x0
  6cf5db:	84 c0                	test   al,al
  6cf5dd:	0f 84 dd 00 00 00    	je     6cf6c0
  6cf5e3:	48 8b 05 36 cd 7b 01 	mov    rax,QWORD PTR [rip+0x17bcd36]        # 1e8c320
  6cf5ea:	48 89 c7             	mov    rdi,rax
  6cf5ed:	e8 20 2e e2 ff       	call   4f2412
  6cf5f2:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6cf5f5:	48 63 d2             	movsxd rdx,edx
  6cf5f8:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  6cf5ff:	48 01 d0             	add    rax,rdx
  6cf602:	44 8b 60 20          	mov    r12d,DWORD PTR [rax+0x20]
  6cf606:	48 8b 05 13 cd 7b 01 	mov    rax,QWORD PTR [rip+0x17bcd13]        # 1e8c320
  6cf60d:	48 89 c7             	mov    rdi,rax
  6cf610:	e8 fd 2d e2 ff       	call   4f2412
  6cf615:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6cf618:	48 63 d2             	movsxd rdx,edx
  6cf61b:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  6cf622:	48 01 d0             	add    rax,rdx
  6cf625:	8b 58 1c             	mov    ebx,DWORD PTR [rax+0x1c]
  6cf628:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6cf62c:	b9 01 00 00 00       	mov    ecx,0x1
  6cf631:	44 89 e2             	mov    edx,r12d
  6cf634:	89 de                	mov    esi,ebx
  6cf636:	48 89 c7             	mov    rdi,rax
  6cf639:	e8 4e 0e 00 00       	call   6d048c
  6cf63e:	48 8b 05 db cc 7b 01 	mov    rax,QWORD PTR [rip+0x17bccdb]        # 1e8c320
  6cf645:	48 89 c7             	mov    rdi,rax
  6cf648:	e8 c5 2d e2 ff       	call   4f2412
  6cf64d:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6cf650:	48 63 d2             	movsxd rdx,edx
  6cf653:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  6cf65a:	48 01 d0             	add    rax,rdx
  6cf65d:	8b 80 88 00 00 00    	mov    eax,DWORD PTR [rax+0x88]
  6cf663:	85 c0                	test   eax,eax
  6cf665:	0f 9f c0             	setg   al
  6cf668:	84 c0                	test   al,al
  6cf66a:	74 54                	je     6cf6c0
  6cf66c:	48 8b 05 ad cc 7b 01 	mov    rax,QWORD PTR [rip+0x17bccad]        # 1e8c320
  6cf673:	48 89 c7             	mov    rdi,rax
  6cf676:	e8 97 2d e2 ff       	call   4f2412
  6cf67b:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6cf67e:	48 63 d2             	movsxd rdx,edx
  6cf681:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  6cf688:	48 01 d0             	add    rax,rdx
  6cf68b:	8b 58 20             	mov    ebx,DWORD PTR [rax+0x20]
  6cf68e:	48 8b 05 8b cc 7b 01 	mov    rax,QWORD PTR [rip+0x17bcc8b]        # 1e8c320
  6cf695:	48 89 c7             	mov    rdi,rax
  6cf698:	e8 75 2d e2 ff       	call   4f2412
  6cf69d:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6cf6a0:	48 63 d2             	movsxd rdx,edx
  6cf6a3:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  6cf6aa:	48 01 d0             	add    rax,rdx
  6cf6ad:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  6cf6b0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6cf6b4:	89 da                	mov    edx,ebx
  6cf6b6:	89 ce                	mov    esi,ecx
  6cf6b8:	48 89 c7             	mov    rdi,rax
  6cf6bb:	e8 ec 28 00 00       	call   6d1fac
  6cf6c0:	48 83 c4 20          	add    rsp,0x20
  6cf6c4:	5b                   	pop    rbx
  6cf6c5:	41 5c                	pop    r12
  6cf6c7:	c9                   	leave
  6cf6c8:	c3                   	ret
