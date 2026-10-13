
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066b57a:
  66b57a:	55                   	push   rbp
  66b57b:	48 89 e5             	mov    rbp,rsp
  66b57e:	48 83 ec 40          	sub    rsp,0x40
  66b582:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  66b586:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  66b589:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  66b58d:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  66b590:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  66b594:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66b598:	48 8b 05 29 2f 82 01 	mov    rax,QWORD PTR [rip+0x1822f29]        # 1e8e4c8
  66b59f:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66b5a6:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66b5a9:	89 d6                	mov    esi,edx
  66b5ab:	48 89 c7             	mov    rdi,rax
  66b5ae:	e8 89 99 e6 ff       	call   4d4f3c
  66b5b3:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66b5b7:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  66b5bc:	0f 84 4d 01 00 00    	je     66b70f
  66b5c2:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66b5c6:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  66b5ca:	0f b6 c0             	movzx  eax,al
  66b5cd:	83 f8 01             	cmp    eax,0x1
  66b5d0:	74 65                	je     66b637
  66b5d2:	83 f8 02             	cmp    eax,0x2
  66b5d5:	0f 84 0d 01 00 00    	je     66b6e8
  66b5db:	85 c0                	test   eax,eax
  66b5dd:	0f 85 2c 01 00 00    	jne    66b70f
  66b5e3:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66b5e7:	8b 50 02             	mov    edx,DWORD PTR [rax+0x2]
  66b5ea:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66b5ee:	48 89 c6             	mov    rsi,rax
  66b5f1:	48 8b 05 d0 2e 82 01 	mov    rax,QWORD PTR [rip+0x1822ed0]        # 1e8e4c8
  66b5f8:	48 8d b8 68 e8 12 00 	lea    rdi,[rax+0x12e868]
  66b5ff:	e8 44 9e 42 00       	call   a95448
  66b604:	85 c0                	test   eax,eax
  66b606:	0f 95 c0             	setne  al
  66b609:	84 c0                	test   al,al
  66b60b:	0f 84 f7 00 00 00    	je     66b708
  66b611:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66b615:	8b 50 02             	mov    edx,DWORD PTR [rax+0x2]
  66b618:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66b61c:	48 89 c6             	mov    rsi,rax
  66b61f:	48 8b 05 a2 2e 82 01 	mov    rax,QWORD PTR [rip+0x1822ea2]        # 1e8e4c8
  66b626:	48 8d b8 68 e8 12 00 	lea    rdi,[rax+0x12e868]
  66b62d:	e8 5e a1 42 00       	call   a95790
  66b632:	e9 d8 00 00 00       	jmp    66b70f
  66b637:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66b63b:	48 05 60 05 00 00    	add    rax,0x560
  66b641:	ba 00 00 00 00       	mov    edx,0x0
  66b646:	be 00 00 00 00       	mov    esi,0x0
  66b64b:	48 89 c7             	mov    rdi,rax
  66b64e:	e8 c7 89 0d 00       	call   74401a
  66b653:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  66b656:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  66b65a:	0f 8e ab 00 00 00    	jle    66b70b
  66b660:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  66b663:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  66b667:	48 63 d0             	movsxd rdx,eax
  66b66a:	48 89 d0             	mov    rax,rdx
  66b66d:	48 c1 e0 02          	shl    rax,0x2
  66b671:	48 01 d0             	add    rax,rdx
  66b674:	48 c1 e0 02          	shl    rax,0x2
  66b678:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  66b67c:	48 05 40 06 00 00    	add    rax,0x640
  66b682:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
  66b685:	48 8b 05 3c 2e 82 01 	mov    rax,QWORD PTR [rip+0x1822e3c]        # 1e8e4c8
  66b68c:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  66b693:	89 d6                	mov    esi,edx
  66b695:	48 89 c7             	mov    rdi,rax
  66b698:	e8 e3 87 e8 ff       	call   4f3e80
  66b69d:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  66b6a1:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  66b6a5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66b6a9:	48 89 c6             	mov    rsi,rax
  66b6ac:	48 8b 05 15 2e 82 01 	mov    rax,QWORD PTR [rip+0x1822e15]        # 1e8e4c8
  66b6b3:	48 8d b8 68 e8 12 00 	lea    rdi,[rax+0x12e868]
  66b6ba:	e8 b5 a8 42 00       	call   a95f74
  66b6bf:	85 c0                	test   eax,eax
  66b6c1:	0f 95 c0             	setne  al
  66b6c4:	84 c0                	test   al,al
  66b6c6:	74 46                	je     66b70e
  66b6c8:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  66b6cc:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66b6d0:	48 89 c6             	mov    rsi,rax
  66b6d3:	48 8b 05 ee 2d 82 01 	mov    rax,QWORD PTR [rip+0x1822dee]        # 1e8e4c8
  66b6da:	48 8d b8 68 e8 12 00 	lea    rdi,[rax+0x12e868]
  66b6e1:	e8 1e a9 42 00       	call   a96004
  66b6e6:	eb 27                	jmp    66b70f
  66b6e8:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  66b6ec:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66b6f0:	48 89 c6             	mov    rsi,rax
  66b6f3:	48 8b 05 ce 2d 82 01 	mov    rax,QWORD PTR [rip+0x1822dce]        # 1e8e4c8
  66b6fa:	48 8d b8 68 e8 12 00 	lea    rdi,[rax+0x12e868]
  66b701:	e8 fe bc 42 00       	call   a97404
  66b706:	eb 07                	jmp    66b70f
  66b708:	90                   	nop
  66b709:	eb 04                	jmp    66b70f
  66b70b:	90                   	nop
  66b70c:	eb 01                	jmp    66b70f
  66b70e:	90                   	nop
  66b70f:	c9                   	leave
  66b710:	c3                   	ret
