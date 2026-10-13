
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066a5f4:
  66a5f4:	55                   	push   rbp
  66a5f5:	48 89 e5             	mov    rbp,rsp
  66a5f8:	41 54                	push   r12
  66a5fa:	53                   	push   rbx
  66a5fb:	48 83 ec 40          	sub    rsp,0x40
  66a5ff:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  66a603:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  66a606:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  66a60a:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  66a60d:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  66a611:	0f 8e c0 00 00 00    	jle    66a6d7
  66a617:	81 7d c4 07 07 00 00 	cmp    DWORD PTR [rbp-0x3c],0x707
  66a61e:	0f 8f b6 00 00 00    	jg     66a6da
  66a624:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  66a628:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  66a62c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66a630:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  66a633:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  66a636:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66a63a:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  66a63d:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  66a640:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  66a643:	89 c6                	mov    esi,eax
  66a645:	48 8b 05 7c 3e 82 01 	mov    rax,QWORD PTR [rip+0x1823e7c]        # 1e8e4c8
  66a64c:	48 8d b8 48 2d 17 00 	lea    rdi,[rax+0x172d48]
  66a653:	e8 88 01 3b 00       	call   a1a7e0
  66a658:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66a65c:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  66a661:	74 7a                	je     66a6dd
  66a663:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66a667:	48 89 c7             	mov    rdi,rax
  66a66a:	e8 23 7f 00 00       	call   672592
  66a66f:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  66a672:	0f 95 c0             	setne  al
  66a675:	84 c0                	test   al,al
  66a677:	75 67                	jne    66a6e0
  66a679:	48 8b 05 48 3e 82 01 	mov    rax,QWORD PTR [rip+0x1823e48]        # 1e8e4c8
  66a680:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a687:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  66a68a:	89 d6                	mov    esi,edx
  66a68c:	48 89 c7             	mov    rdi,rax
  66a68f:	e8 a8 a8 e6 ff       	call   4d4f3c
  66a694:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66a698:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  66a69d:	74 44                	je     66a6e3
  66a69f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66a6a3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  66a6a6:	48 83 c0 10          	add    rax,0x10
  66a6aa:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  66a6ad:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66a6b1:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  66a6b5:	44 0f b6 e0          	movzx  r12d,al
  66a6b9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66a6bd:	48 89 c7             	mov    rdi,rax
  66a6c0:	e8 05 f8 e4 ff       	call   4b9eca
  66a6c5:	89 c1                	mov    ecx,eax
  66a6c7:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66a6cb:	44 89 e2             	mov    edx,r12d
  66a6ce:	89 ce                	mov    esi,ecx
  66a6d0:	48 89 c7             	mov    rdi,rax
  66a6d3:	ff d3                	call   rbx
  66a6d5:	eb 0d                	jmp    66a6e4
  66a6d7:	90                   	nop
  66a6d8:	eb 0a                	jmp    66a6e4
  66a6da:	90                   	nop
  66a6db:	eb 07                	jmp    66a6e4
  66a6dd:	90                   	nop
  66a6de:	eb 04                	jmp    66a6e4
  66a6e0:	90                   	nop
  66a6e1:	eb 01                	jmp    66a6e4
  66a6e3:	90                   	nop
  66a6e4:	48 83 c4 40          	add    rsp,0x40
  66a6e8:	5b                   	pop    rbx
  66a6e9:	41 5c                	pop    r12
  66a6eb:	c9                   	leave
  66a6ec:	c3                   	ret
