  4dc0c2:	55	push   rbp
  4dc0c3:	48 89 e5	mov    rbp,rsp
  4dc0c6:	53	push   rbx
  4dc0c7:	48 83 ec 78	sub    rsp,0x78
  4dc0cb:	48 89 7d 88	mov    QWORD PTR [rbp-0x78],rdi
  4dc0cf:	48 89 75 80	mov    QWORD PTR [rbp-0x80],rsi
  4dc0d3:	48 8b 45 80	mov    rax,QWORD PTR [rbp-0x80]
  4dc0d7:	48 8d 88 30 49 ff ff	lea    rcx,[rax-0xb6d0]
  4dc0de:	48 ba 57 29 51 ce a0 c8 45 18	movabs rdx,0x1845c8a0ce512957
  4dc0e8:	48 89 c8	mov    rax,rcx
  4dc0eb:	48 f7 ea	imul   rdx
  4dc0ee:	48 c1 fa 0d	sar    rdx,0xd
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
  4dc329:	85 c0	test   eax,eax
  4dc32b:	74 13	je     4dc340
  4dc32d:	48 8b 55 80	mov    rdx,QWORD PTR [rbp-0x80]
  4dc331:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc335:	48 89 d6	mov    rsi,rdx
  4dc338:	48 89 c7	mov    rdi,rax
  4dc33b:	e8 d8 aa 00 00	call   4e6e18
  4dc340:	48 8b 55 80	mov    rdx,QWORD PTR [rbp-0x80]
  4dc344:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc348:	48 89 d6	mov    rsi,rdx
  4dc34b:	48 89 c7	mov    rdi,rax
  4dc34e:	e8 55 ab 00 00	call   4e6ea8
  4dc368:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc36c:	8b 80 30 68 00 00	mov    eax,DWORD PTR [rax+0x6830]
  4dc372:	83 f8 01	cmp    eax,0x1
  4dc375:	75 1d	jne    4dc394
  4dc377:	48 8b 45 a8	mov    rax,QWORD PTR [rbp-0x58]
  4dc37b:	0f b7 80 d6 00 00 00	movzx  eax,WORD PTR [rax+0xd6]
  4dc382:	66 83 f8 36	cmp    ax,0x36
  4dc386:	7e 0c	jle    4dc394
  4dc388:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc38c:	48 89 c7	mov    rdi,rax
  4dc38f:	e8 ee a8 00 00	call   4e6c82
