  4dc288:	48 8b 05 39 22 9b 01	mov    rax,QWORD PTR [rip+0x19b2239]        # 1e8e4c8
  4dc28f:	8b 48 1c	mov    ecx,DWORD PTR [rax+0x1c]
  4dc292:	ba 49 d6 b9 f2	mov    edx,0xf2b9d649
  4dc297:	89 c8	mov    eax,ecx
  4dc299:	f7 ea	imul   edx
  4dc29b:	8d 04 0a	lea    eax,[rdx+rcx*1]
  4dc29e:	89 c2	mov    edx,eax
  4dc2a0:	c1 fa 0a	sar    edx,0xa
  4dc2a3:	89 c8	mov    eax,ecx
  4dc2a5:	c1 f8 1f	sar    eax,0x1f
  4dc2a8:	89 d3	mov    ebx,edx
  4dc2aa:	29 c3	sub    ebx,eax
  4dc2ac:	89 d8	mov    eax,ebx
  4dc2ae:	69 c0 38 04 00 00	imul   eax,eax,0x438
  4dc2b4:	89 ca	mov    edx,ecx
  4dc2b6:	29 c2	sub    edx,eax
  4dc2b8:	89 d0	mov    eax,edx
  4dc2ba:	85 c0	test   eax,eax
  4dc2bc:	75 32	jne    4dc2f0
  4dc2be:	48 8b 05 03 22 9b 01	mov    rax,QWORD PTR [rip+0x19b2203]        # 1e8e4c8
  4dc2c5:	8b 40 24	mov    eax,DWORD PTR [rax+0x24]
  4dc2c8:	89 c2	mov    edx,eax
  4dc2ca:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc2ce:	8b 80 fc 02 00 00	mov    eax,DWORD PTR [rax+0x2fc]
  4dc2d4:	89 d1	mov    ecx,edx
  4dc2d6:	ba 46 00 00 00	mov    edx,0x46
  4dc2db:	89 c6	mov    esi,eax
  4dc2dd:	48 8b 05 04 07 9b 01	mov    rax,QWORD PTR [rip+0x19b0704]        # 1e8c9e8
  4dc2e4:	48 8d b8 50 29 00 00	lea    rdi,[rax+0x2950]
  4dc2eb:	e8 8a 34 17 00	call   64f77a
  4dc2f0:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc2f4:	48 89 c7	mov    rdi,rax
  4dc2f7:	e8 c4 af 00 00	call   4e72c0
  4dc2fc:	e8 c6 e0 fd ff	call   4ba3c7
  4dc301:	48 8b 55 88	mov    rdx,QWORD PTR [rbp-0x78]
  4dc305:	48 89 d6	mov    rsi,rdx
  4dc308:	48 89 c7	mov    rdi,rax
  4dc30b:	e8 5a a7 50 00	call   9e6a6a
  4dc310:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc314:	0f b6 80 44 01 00 00	movzx  eax,BYTE PTR [rax+0x144]
  4dc31b:	84 c0	test   al,al
  4dc31d:	74 34	je     4dc353
  4dc31f:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc323:	8b 80 b0 00 00 00	mov    eax,DWORD PTR [rax+0xb0]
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
