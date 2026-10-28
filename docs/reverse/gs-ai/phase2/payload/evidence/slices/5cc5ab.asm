# Bounded decoded slice; enclosing FDE 5c5d52..5cdbf8; not a full function
  5cc50c:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5cc511:	ba 02 00 00 00       	mov    edx,0x2
  5cc516:	89 c6                	mov    esi,eax
  5cc518:	48 89 df             	mov    rdi,rbx
  5cc51b:	e8 3e 68 19 00       	call   762d5e
  5cc520:	85 c0                	test   eax,eax
  5cc522:	7f 07                	jg     5cc52b
  5cc524:	b8 01 00 00 00       	mov    eax,0x1
  5cc529:	eb 05                	jmp    5cc530
  5cc52b:	b8 00 00 00 00       	mov    eax,0x0
  5cc530:	84 c0                	test   al,al
  5cc532:	74 22                	je     5cc556
  5cc534:	8b 85 54 ff ff ff    	mov    eax,DWORD PTR [rbp-0xac]
  5cc53a:	ba 00 00 00 00       	mov    edx,0x0
  5cc53f:	89 c6                	mov    esi,eax
  5cc541:	48 8b 05 80 1f 8c 01 	mov    rax,QWORD PTR [rip+0x18c1f80]        # 1e8e4c8
  5cc548:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  5cc54f:	e8 c4 d8 1a 00       	call   779e18
  5cc554:	eb 3c                	jmp    5cc592
  5cc556:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5cc55d:	48 89 c7             	mov    rdi,rax
  5cc560:	e8 51 0b 18 00       	call   74d0b6
  5cc565:	48 89 c2             	mov    rdx,rax
  5cc568:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5cc56f:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5cc575:	48 89 d1             	mov    rcx,rdx
  5cc578:	ba 04 00 00 00       	mov    edx,0x4
  5cc57d:	89 c6                	mov    esi,eax
  5cc57f:	48 8b 05 62 04 8c 01 	mov    rax,QWORD PTR [rip+0x18c0462]        # 1e8c9e8
  5cc586:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5cc58d:	e8 c8 1c 08 00       	call   64e25a
  5cc592:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc599:	c6 80 84 13 00 00 01 	mov    BYTE PTR [rax+0x1384],0x1
  5cc5a0:	e9 80 03 00 00       	jmp    5cc925
  5cc5a5:	8b 85 f8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x308]
  5cc5ab:	89 85 14 fd ff ff    	mov    DWORD PTR [rbp-0x2ec],eax
  5cc5b1:	e9 6f 03 00 00       	jmp    5cc925
  5cc5b6:	c7 85 e8 f9 ff ff 00 	mov    DWORD PTR [rbp-0x618],0x0
  5cc5bd:	00 00 00 
  5cc5c0:	c7 85 e4 f9 ff ff 00 	mov    DWORD PTR [rbp-0x61c],0x0
  5cc5c7:	00 00 00 
  5cc5ca:	48 8d 8d e4 f9 ff ff 	lea    rcx,[rbp-0x61c]
  5cc5d1:	48 8d 95 e8 f9 ff ff 	lea    rdx,[rbp-0x618]
  5cc5d8:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc5df:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cc5e6:	00 
  5cc5e7:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5cc5ee:	00 
  5cc5ef:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cc5f5:	49 89 c8             	mov    r8,rcx
  5cc5f8:	48 89 d1             	mov    rcx,rdx
  5cc5fb:	48 89 c2             	mov    rdx,rax
  5cc5fe:	be 3f 02 00 00       	mov    esi,0x23f
  5cc603:	48 8b 05 de 03 8c 01 	mov    rax,QWORD PTR [rip+0x18c03de]        # 1e8c9e8
  5cc60a:	48 8d 78 38          	lea    rdi,[rax+0x38]
