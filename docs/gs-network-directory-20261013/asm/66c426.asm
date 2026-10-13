
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066c426:
  66c426:	55                   	push   rbp
  66c427:	48 89 e5             	mov    rbp,rsp
  66c42a:	48 83 ec 50          	sub    rsp,0x50
  66c42e:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  66c432:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  66c435:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  66c439:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  66c43c:	c7 45 d0 00 00 00 00 	mov    DWORD PTR [rbp-0x30],0x0
  66c443:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  66c44a:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  66c451:	00 
  66c452:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  66c459:	00 
  66c45a:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  66c461:	00 
  66c462:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  66c466:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  66c46a:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  66c46f:	0f 84 3d 01 00 00    	je     66c5b2
  66c475:	48 8b 05 4c 20 82 01 	mov    rax,QWORD PTR [rip+0x182204c]        # 1e8e4c8
  66c47c:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66c483:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  66c486:	89 d6                	mov    esi,edx
  66c488:	48 89 c7             	mov    rdi,rax
  66c48b:	e8 ac 8a e6 ff       	call   4d4f3c
  66c490:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66c494:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  66c499:	0f 84 16 01 00 00    	je     66c5b5
  66c49f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66c4a3:	48 89 c7             	mov    rdi,rax
  66c4a6:	e8 a7 6f e7 ff       	call   4e3452
  66c4ab:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  66c4af:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  66c4b4:	0f 84 fe 00 00 00    	je     66c5b8
  66c4ba:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  66c4c1:	e9 ab 00 00 00       	jmp    66c571
  66c4c6:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  66c4c9:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66c4cd:	48 63 d2             	movsxd rdx,edx
  66c4d0:	8b 44 90 09          	mov    eax,DWORD PTR [rax+rdx*4+0x9]
  66c4d4:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  66c4d8:	48 81 c2 a8 03 00 00 	add    rdx,0x3a8
  66c4df:	89 c6                	mov    esi,eax
  66c4e1:	48 89 d7             	mov    rdi,rdx
  66c4e4:	e8 2d 99 0f 00       	call   765e16
  66c4e9:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  66c4ec:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  66c4f0:	0f 8e c5 00 00 00    	jle    66c5bb
  66c4f6:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  66c4f9:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  66c4fd:	48 63 d0             	movsxd rdx,eax
  66c500:	48 89 d0             	mov    rax,rdx
  66c503:	48 c1 e0 02          	shl    rax,0x2
  66c507:	48 01 d0             	add    rax,rdx
  66c50a:	48 c1 e0 02          	shl    rax,0x2
  66c50e:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  66c512:	48 05 40 06 00 00    	add    rax,0x640
  66c518:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  66c51b:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  66c51e:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  66c522:	7e 66                	jle    66c58a
  66c524:	48 8d 3d a5 f0 d3 00 	lea    rdi,[rip+0xd3f0a5]        # 13ab5d0
  66c52b:	e8 db a2 8e 00       	call   f5680b
  66c530:	89 c2                	mov    edx,eax
  66c532:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66c536:	8b 4d d0             	mov    ecx,DWORD PTR [rbp-0x30]
  66c539:	41 b9 01 00 00 00    	mov    r9d,0x1
  66c53f:	41 89 c8             	mov    r8d,ecx
  66c542:	48 8d 0d be f0 d3 00 	lea    rcx,[rip+0xd3f0be]        # 13ab607
  66c549:	48 89 c6             	mov    rsi,rax
  66c54c:	48 8b 05 95 04 82 01 	mov    rax,QWORD PTR [rip+0x1820495]        # 1e8c9e8
  66c553:	48 89 c7             	mov    rdi,rax
  66c556:	e8 53 58 e4 ff       	call   4b1dae
  66c55b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66c55f:	8b 80 10 11 00 00    	mov    eax,DWORD PTR [rax+0x1110]
  66c565:	85 c0                	test   eax,eax
  66c567:	74 24                	je     66c58d
  66c569:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  66c56d:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  66c571:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  66c574:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66c578:	8b 40 05             	mov    eax,DWORD PTR [rax+0x5]
  66c57b:	39 c2                	cmp    edx,eax
  66c57d:	0f 92 c0             	setb   al
  66c580:	84 c0                	test   al,al
  66c582:	0f 85 3e ff ff ff    	jne    66c4c6
  66c588:	eb 04                	jmp    66c58e
  66c58a:	90                   	nop
  66c58b:	eb 01                	jmp    66c58e
  66c58d:	90                   	nop
  66c58e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66c592:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  66c598:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66c59b:	89 c6                	mov    esi,eax
  66c59d:	48 8b 05 44 04 82 01 	mov    rax,QWORD PTR [rip+0x1820444]        # 1e8c9e8
  66c5a4:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  66c5ab:	e8 68 68 fe ff       	call   652e18
  66c5b0:	eb 0a                	jmp    66c5bc
  66c5b2:	90                   	nop
  66c5b3:	eb 07                	jmp    66c5bc
  66c5b5:	90                   	nop
  66c5b6:	eb 04                	jmp    66c5bc
  66c5b8:	90                   	nop
  66c5b9:	eb 01                	jmp    66c5bc
  66c5bb:	90                   	nop
  66c5bc:	c9                   	leave
  66c5bd:	c3                   	ret
