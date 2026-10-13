Disassembly of section .text:

00000000004a74fb:
  4a74fb:	55                   	push   rbp
  4a74fc:	48 89 e5             	mov    rbp,rsp
  4a74ff:	89 7d dc             	mov    DWORD PTR [rbp-0x24],edi
  4a7502:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  4a7506:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  4a750a:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  4a7511:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  4a7518:	00 
  4a7519:	48 c7 45 f8 00 00 00 	mov    QWORD PTR [rbp-0x8],0x0
  4a7520:	00 
  4a7521:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  4a7526:	0f 84 9a 00 00 00    	je     4a75c6
  4a752c:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  4a7531:	0f 84 8f 00 00 00    	je     4a75c6
  4a7537:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  4a753a:	83 f8 01             	cmp    eax,0x1
  4a753d:	74 29                	je     4a7568
  4a753f:	83 f8 01             	cmp    eax,0x1
  4a7542:	7f 06                	jg     4a754a
  4a7544:	85 c0                	test   eax,eax
  4a7546:	74 0e                	je     4a7556
  4a7548:	eb 7c                	jmp    4a75c6
  4a754a:	83 f8 02             	cmp    eax,0x2
  4a754d:	74 2e                	je     4a757d
  4a754f:	83 f8 03             	cmp    eax,0x3
  4a7552:	74 3e                	je     4a7592
  4a7554:	eb 70                	jmp    4a75c6
  4a7556:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  4a755d:	00 
  4a755e:	48 c7 45 f8 00 00 00 	mov    QWORD PTR [rbp-0x8],0x0
  4a7565:	00 
  4a7566:	eb 41                	jmp    4a75a9
  4a7568:	48 8b 05 19 2b 9e 01 	mov    rax,QWORD PTR [rip+0x19e2b19]        # 1e8a088
  4a756f:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  4a7573:	48 c7 45 f8 00 00 00 	mov    QWORD PTR [rbp-0x8],0x0
  4a757a:	00 
  4a757b:	eb 2c                	jmp    4a75a9
  4a757d:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  4a7584:	00 
  4a7585:	48 8b 05 4c 53 9e 01 	mov    rax,QWORD PTR [rip+0x19e534c]        # 1e8c8d8
  4a758c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4a7590:	eb 17                	jmp    4a75a9
  4a7592:	48 8b 05 ef 2a 9e 01 	mov    rax,QWORD PTR [rip+0x19e2aef]        # 1e8a088
  4a7599:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  4a759d:	48 8b 05 34 53 9e 01 	mov    rax,QWORD PTR [rip+0x19e5334]        # 1e8c8d8
  4a75a4:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4a75a8:	90                   	nop
  4a75a9:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4a75ad:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4a75b1:	48 89 10             	mov    QWORD PTR [rax],rdx
  4a75b4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4a75b8:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  4a75bc:	48 89 10             	mov    QWORD PTR [rax],rdx
  4a75bf:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  4a75c6:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  4a75c9:	c9                   	leave
  4a75ca:	c3                   	ret
