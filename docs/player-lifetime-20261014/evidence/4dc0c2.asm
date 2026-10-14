  4dc257:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc25b:	8b 90 78 01 00 00	mov    edx,DWORD PTR [rax+0x178]
  4dc261:	48 8b 05 60 22 9b 01	mov    rax,QWORD PTR [rip+0x19b2260]        # 1e8e4c8
  4dc268:	48 8b 80 e8 a9 12 00	mov    rax,QWORD PTR [rax+0x12a9e8]
  4dc26f:	89 d6	mov    esi,edx
  4dc271:	48 89 c7	mov    rdi,rax
  4dc274:	e8 b5 f1 fd ff	call   4bb42e
  4dc279:	48 89 45 a8	mov    QWORD PTR [rbp-0x58],rax
  4dc27d:	48 83 7d a8 00	cmp    QWORD PTR [rbp-0x58],0x0
  4dc282:	0f 84 0b 0c 00 00	je     4dce93
  4dc353:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc357:	8b 80 0c 72 08 00	mov    eax,DWORD PTR [rax+0x8720c]
  4dc35d:	83 e0 10	and    eax,0x10
  4dc360:	85 c0	test   eax,eax
  4dc362:	0f 85 2e 0b 00 00	jne    4dce96
  4dc640:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc644:	be 00 00 04 00	mov    esi,0x40000
  4dc649:	48 89 c7	mov    rdi,rax
  4dc64c:	e8 67 83 ff ff	call   4d49b8
  4dc651:	85 c0	test   eax,eax
  4dc653:	0f 95 c0	setne  al
  4dc656:	84 c0	test   al,al
  4dc658:	0f 84 a3 00 00 00	je     4dc701
  4dc65e:	48 8b 05 63 1e 9b 01	mov    rax,QWORD PTR [rip+0x19b1e63]        # 1e8e4c8
  4dc665:	8b 50 1c	mov    edx,DWORD PTR [rax+0x1c]
  4dc668:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc66c:	8b 80 08 72 08 00	mov    eax,DWORD PTR [rax+0x87208]
  4dc672:	39 c2	cmp    edx,eax
  4dc674:	7e 1c	jle    4dc692
  4dc676:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc67a:	be 00 00 08 00	mov    esi,0x80000
  4dc67f:	48 89 c7	mov    rdi,rax
  4dc682:	e8 31 83 ff ff	call   4d49b8
  4dc687:	85 c0	test   eax,eax
  4dc689:	75 07	jne    4dc692
  4dc68b:	b8 01 00 00 00	mov    eax,0x1
  4dc690:	eb 05	jmp    4dc697
  4dc692:	b8 00 00 00 00	mov    eax,0x0
  4dc697:	84 c0	test   al,al
  4dc699:	0f 84 01 01 00 00	je     4dc7a0
  4dc69f:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc6a3:	ba 01 00 00 00	mov    edx,0x1
  4dc6a8:	be 00 00 08 00	mov    esi,0x80000
  4dc6ad:	48 89 c7	mov    rdi,rax
  4dc6b0:	e8 f3 07 00 00	call   4dcea8
  4dc6b5:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc6b9:	48 89 c7	mov    rdi,rax
  4dc6bc:	e8 63 a9 00 00	call   4e7024
  4dc6c1:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc6c5:	8b 80 fc 02 00 00	mov    eax,DWORD PTR [rax+0x2fc]
  4dc6cb:	85 c0	test   eax,eax
  4dc6cd:	0f 88 c6 07 00 00	js     4dce99
  4dc6d3:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc6d7:	8b 80 fc 02 00 00	mov    eax,DWORD PTR [rax+0x2fc]
  4dc6dd:	b9 00 00 00 00	mov    ecx,0x0
  4dc6e2:	ba 20 00 00 00	mov    edx,0x20
  4dc6e7:	89 c6	mov    esi,eax
  4dc6e9:	48 8b 05 f8 02 9b 01	mov    rax,QWORD PTR [rip+0x19b02f8]        # 1e8c9e8
  4dc6f0:	48 8d b8 50 29 00 00	lea    rdi,[rax+0x2950]
  4dc6f7:	e8 7e 30 17 00	call   64f77a
  4dc6fc:	e9 9f 07 00 00	jmp    4dcea0
  4dc701:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc705:	8b 80 fc 02 00 00	mov    eax,DWORD PTR [rax+0x2fc]
  4dc70b:	83 f8 ff	cmp    eax,0xffffffff
  4dc70e:	75 7e	jne    4dc78e
  4dc710:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc714:	be 00 80 00 00	mov    esi,0x8000
  4dc719:	48 89 c7	mov    rdi,rax
  4dc71c:	e8 97 82 ff ff	call   4d49b8
  4dc721:	85 c0	test   eax,eax
  4dc723:	0f 95 c0	setne  al
  4dc726:	84 c0	test   al,al
  4dc728:	0f 84 6e 07 00 00	je     4dce9c
  4dc72e:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc732:	48 05 20 71 04 00	add    rax,0x47120
  4dc738:	48 89 c7	mov    rdi,rax
  4dc73b:	e8 d0 24 04 00	call   51ec10
  4dc740:	48 8b 45 80	mov    rax,QWORD PTR [rbp-0x80]
  4dc744:	48 8b 55 88	mov    rdx,QWORD PTR [rbp-0x78]
  4dc748:	48 81 c2 08 10 09 00	add    rdx,0x91008
  4dc74f:	48 89 c6	mov    rsi,rax
  4dc752:	48 89 d7	mov    rdi,rdx
  4dc755:	e8 62 fc 45 00	call   93c3bc
  4dc75a:	85 c0	test   eax,eax
  4dc75c:	0f 94 c0	sete   al
  4dc75f:	84 c0	test   al,al
  4dc761:	0f 84 38 07 00 00	je     4dce9f
  4dc767:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc76b:	ba 01 00 00 00	mov    edx,0x1
  4dc770:	be 00 00 01 00	mov    esi,0x10000
  4dc775:	48 89 c7	mov    rdi,rax
  4dc778:	e8 2b 07 00 00	call   4dcea8
  4dc77d:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc781:	48 89 c7	mov    rdi,rax
  4dc784:	e8 9b a8 00 00	call   4e7024
  4dc789:	e9 12 07 00 00	jmp    4dcea0
  4dc78e:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc792:	48 05 20 71 04 00	add    rax,0x47120
  4dc798:	48 89 c7	mov    rdi,rax
  4dc79b:	e8 70 24 04 00	call   51ec10
  4dc7a0:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc7a4:	8b 80 1c 73 08 00	mov    eax,DWORD PTR [rax+0x8731c]
  4dc7aa:	85 c0	test   eax,eax
  4dc7ac:	7e 38	jle    4dc7e6
  4dc7ae:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc7b2:	8b 80 1c 73 08 00	mov    eax,DWORD PTR [rax+0x8731c]
  4dc7b8:	8d 50 ff	lea    edx,[rax-0x1]
  4dc7bb:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc7bf:	89 90 1c 73 08 00	mov    DWORD PTR [rax+0x8731c],edx
  4dc7c5:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc7c9:	8b 80 1c 73 08 00	mov    eax,DWORD PTR [rax+0x8731c]
  4dc7cf:	85 c0	test   eax,eax
  4dc7d1:	75 13	jne    4dc7e6
  4dc7d3:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc7d7:	c7 80 fc 02 00 00 ff ff ff ff	mov    DWORD PTR [rax+0x2fc],0xffffffff
  4dc7e1:	e9 ba 06 00 00	jmp    4dcea0
  4dc7e6:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc7ea:	48 05 f0 5c 00 00	add    rax,0x5cf0
  4dc7f0:	48 89 c7	mov    rdi,rax
  4dc7f3:	e8 56 2f 05 00	call   52f74e
