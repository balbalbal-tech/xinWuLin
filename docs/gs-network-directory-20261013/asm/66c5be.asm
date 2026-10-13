
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066c5be:
  66c5be:	55                   	push   rbp
  66c5bf:	48 89 e5             	mov    rbp,rsp
  66c5c2:	53                   	push   rbx
  66c5c3:	48 83 ec 58          	sub    rsp,0x58
  66c5c7:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  66c5cb:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  66c5ce:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  66c5d2:	89 4d a4             	mov    DWORD PTR [rbp-0x5c],ecx
  66c5d5:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  66c5dc:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  66c5e0:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  66c5e4:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  66c5eb:	00 
  66c5ec:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  66c5f3:	00 
  66c5f4:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  66c5f9:	0f 84 b6 00 00 00    	je     66c6b5
  66c5ff:	48 8b 05 c2 1e 82 01 	mov    rax,QWORD PTR [rip+0x1821ec2]        # 1e8e4c8
  66c606:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66c60d:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  66c610:	89 d6                	mov    esi,edx
  66c612:	48 89 c7             	mov    rdi,rax
  66c615:	e8 22 89 e6 ff       	call   4d4f3c
  66c61a:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66c61e:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  66c623:	0f 84 8f 00 00 00    	je     66c6b8
  66c629:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66c62d:	48 89 c7             	mov    rdi,rax
  66c630:	e8 1d 6e e7 ff       	call   4e3452
  66c635:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66c639:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  66c63e:	74 7b                	je     66c6bb
  66c640:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66c644:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  66c647:	89 c3                	mov    ebx,eax
  66c649:	48 8d 3d 18 ea d3 00 	lea    rdi,[rip+0xd3ea18]        # 13ab068
  66c650:	e8 b6 a1 8e 00       	call   f5680b
  66c655:	89 c2                	mov    edx,eax
  66c657:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66c65b:	41 b9 01 00 00 00    	mov    r9d,0x1
  66c661:	41 89 d8             	mov    r8d,ebx
  66c664:	48 8d 0d b1 ef d3 00 	lea    rcx,[rip+0xd3efb1]        # 13ab61c
  66c66b:	48 89 c6             	mov    rsi,rax
  66c66e:	48 8b 05 73 03 82 01 	mov    rax,QWORD PTR [rip+0x1820373]        # 1e8c9e8
  66c675:	48 89 c7             	mov    rdi,rax
  66c678:	e8 31 57 e4 ff       	call   4b1dae
  66c67d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66c681:	8b 80 10 11 00 00    	mov    eax,DWORD PTR [rax+0x1110]
  66c687:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  66c68a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66c68e:	8b 50 01             	mov    edx,DWORD PTR [rax+0x1]
  66c691:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66c695:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  66c69b:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  66c69e:	89 c6                	mov    esi,eax
  66c6a0:	48 8b 05 41 03 82 01 	mov    rax,QWORD PTR [rip+0x1820341]        # 1e8c9e8
  66c6a7:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  66c6ae:	e8 69 65 fe ff       	call   652c1c
  66c6b3:	eb 07                	jmp    66c6bc
  66c6b5:	90                   	nop
  66c6b6:	eb 04                	jmp    66c6bc
  66c6b8:	90                   	nop
  66c6b9:	eb 01                	jmp    66c6bc
  66c6bb:	90                   	nop
  66c6bc:	48 83 c4 58          	add    rsp,0x58
  66c6c0:	5b                   	pop    rbx
  66c6c1:	c9                   	leave
  66c6c2:	c3                   	ret
