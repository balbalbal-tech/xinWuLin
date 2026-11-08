
missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

00000000005fe658 <.data+0x1fe658>:
  5fe658:	55                   	push   rbp
  5fe659:	48 89 e5             	mov    rbp,rsp
  5fe65c:	53                   	push   rbx
  5fe65d:	48 81 ec e8 00 00 00 	sub    rsp,0xe8
  5fe664:	48 89 bd 28 ff ff ff 	mov    QWORD PTR [rbp-0xd8],rdi
  5fe66b:	48 89 b5 20 ff ff ff 	mov    QWORD PTR [rbp-0xe0],rsi
  5fe672:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5fe679:	48 89 c7             	mov    rdi,rax
  5fe67c:	e8 7f 85 ed ff       	call   0x4d6c00
  5fe681:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5fe685:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5fe68c:	48 89 c7             	mov    rdi,rax
  5fe68f:	e8 ee ac fd ff       	call   0x5d9382
  5fe694:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5fe698:	c6 45 ef 01          	mov    BYTE PTR [rbp-0x11],0x1
  5fe69c:	eb 6f                	jmp    0x5fe70d
  5fe69e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5fe6a2:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5fe6a6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5fe6aa:	48 89 c7             	mov    rdi,rax
  5fe6ad:	e8 01 ba fd ff       	call   0x5da0b3
  5fe6b2:	48 89 c3             	mov    rbx,rax
  5fe6b5:	48 8b 95 20 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe0]
  5fe6bc:	48 8d 85 3f ff ff ff 	lea    rax,[rbp-0xc1]
  5fe6c3:	48 89 d6             	mov    rsi,rdx
  5fe6c6:	48 89 c7             	mov    rdi,rax
  5fe6c9:	e8 24 ba fd ff       	call   0x5da0f2
  5fe6ce:	48 89 c1             	mov    rcx,rax
  5fe6d1:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5fe6d8:	48 89 da             	mov    rdx,rbx
  5fe6db:	48 89 ce             	mov    rsi,rcx
  5fe6de:	48 89 c7             	mov    rdi,rax
  5fe6e1:	e8 c2 ec e5 ff       	call   0x45d3a8
  5fe6e6:	88 45 ef             	mov    BYTE PTR [rbp-0x11],al
  5fe6e9:	80 7d ef 00          	cmp    BYTE PTR [rbp-0x11],0x0
  5fe6ed:	74 0e                	je     0x5fe6fd
  5fe6ef:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5fe6f3:	48 89 c7             	mov    rdi,rax
  5fe6f6:	e8 eb 95 ed ff       	call   0x4d7ce6
  5fe6fb:	eb 0c                	jmp    0x5fe709
  5fe6fd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5fe701:	48 89 c7             	mov    rdi,rax
  5fe704:	e8 ef 95 ed ff       	call   0x4d7cf8
  5fe709:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5fe70d:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  5fe712:	0f 95 c0             	setne  al
  5fe715:	84 c0                	test   al,al
  5fe717:	75 85                	jne    0x5fe69e
  5fe719:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  5fe71d:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  5fe724:	48 89 d6             	mov    rsi,rdx
  5fe727:	48 89 c7             	mov    rdi,rax
  5fe72a:	e8 45 ad fd ff       	call   0x5d9474
  5fe72f:	80 7d ef 00          	cmp    BYTE PTR [rbp-0x11],0x0
  5fe733:	0f 84 ab 00 00 00    	je     0x5fe7e4
  5fe739:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5fe740:	48 89 c7             	mov    rdi,rax
  5fe743:	e8 64 05 00 00       	call   0x5fecac
  5fe748:	48 89 85 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rax
  5fe74f:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  5fe756:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  5fe75d:	48 89 d6             	mov    rsi,rdx
  5fe760:	48 89 c7             	mov    rdi,rax
  5fe763:	e8 ea ac fd ff       	call   0x5d9452
  5fe768:	84 c0                	test   al,al
  5fe76a:	74 69                	je     0x5fe7d5
  5fe76c:	c6 85 7f ff ff ff 01 	mov    BYTE PTR [rbp-0x81],0x1
  5fe773:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  5fe777:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  5fe77b:	48 8b 8d 20 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe0]
  5fe782:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5fe789:	48 89 de             	mov    rsi,rbx
  5fe78c:	48 89 c7             	mov    rdi,rax
  5fe78f:	e8 44 05 00 00       	call   0x5fecd8
  5fe794:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  5fe798:	48 8d 95 7f ff ff ff 	lea    rdx,[rbp-0x81]
  5fe79f:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
  5fe7a3:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  5fe7aa:	48 89 ce             	mov    rsi,rcx
  5fe7ad:	48 89 c7             	mov    rdi,rax
  5fe7b0:	e8 07 06 00 00       	call   0x5fedbc
  5fe7b5:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  5fe7bc:	48 89 85 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rax
  5fe7c3:	0f b6 85 68 ff ff ff 	movzx  eax,BYTE PTR [rbp-0x98]
  5fe7ca:	88 85 58 ff ff ff    	mov    BYTE PTR [rbp-0xa8],al
  5fe7d0:	e9 dd 00 00 00       	jmp    0x5fe8b2
  5fe7d5:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  5fe7dc:	48 89 c7             	mov    rdi,rax
  5fe7df:	e8 06 06 00 00       	call   0x5fedea
  5fe7e4:	48 8b 95 20 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe0]
  5fe7eb:	48 8d 45 8f          	lea    rax,[rbp-0x71]
  5fe7ef:	48 89 d6             	mov    rsi,rdx
  5fe7f2:	48 89 c7             	mov    rdi,rax
  5fe7f5:	e8 f8 b8 fd ff       	call   0x5da0f2
  5fe7fa:	48 89 c3             	mov    rbx,rax
  5fe7fd:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  5fe804:	48 89 c7             	mov    rdi,rax
  5fe807:	e8 1a ac fd ff       	call   0x5d9426
  5fe80c:	48 89 c1             	mov    rcx,rax
  5fe80f:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5fe816:	48 89 da             	mov    rdx,rbx
  5fe819:	48 89 ce             	mov    rsi,rcx
  5fe81c:	48 89 c7             	mov    rdi,rax
  5fe81f:	e8 84 eb e5 ff       	call   0x45d3a8
  5fe824:	84 c0                	test   al,al
  5fe826:	74 57                	je     0x5fe87f
  5fe828:	c6 45 af 01          	mov    BYTE PTR [rbp-0x51],0x1
  5fe82c:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  5fe830:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  5fe834:	48 8b 8d 20 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe0]
  5fe83b:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5fe842:	48 89 de             	mov    rsi,rbx
  5fe845:	48 89 c7             	mov    rdi,rax
  5fe848:	e8 8b 04 00 00       	call   0x5fecd8
  5fe84d:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  5fe851:	48 8d 55 af          	lea    rdx,[rbp-0x51]
  5fe855:	48 8d 4d b0          	lea    rcx,[rbp-0x50]
  5fe859:	48 8d 45 90          	lea    rax,[rbp-0x70]
  5fe85d:	48 89 ce             	mov    rsi,rcx
  5fe860:	48 89 c7             	mov    rdi,rax
  5fe863:	e8 54 05 00 00       	call   0x5fedbc
  5fe868:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5fe86c:	48 89 85 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rax
  5fe873:	0f b6 45 98          	movzx  eax,BYTE PTR [rbp-0x68]
  5fe877:	88 85 58 ff ff ff    	mov    BYTE PTR [rbp-0xa8],al
  5fe87d:	eb 33                	jmp    0x5fe8b2
  5fe87f:	c6 45 d7 00          	mov    BYTE PTR [rbp-0x29],0x0
  5fe883:	48 8d 55 d7          	lea    rdx,[rbp-0x29]
  5fe887:	48 8d 8d 30 ff ff ff 	lea    rcx,[rbp-0xd0]
  5fe88e:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  5fe892:	48 89 ce             	mov    rsi,rcx
  5fe895:	48 89 c7             	mov    rdi,rax
  5fe898:	e8 1f 05 00 00       	call   0x5fedbc
  5fe89d:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5fe8a1:	48 89 85 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rax
  5fe8a8:	0f b6 45 c8          	movzx  eax,BYTE PTR [rbp-0x38]
  5fe8ac:	88 85 58 ff ff ff    	mov    BYTE PTR [rbp-0xa8],al
  5fe8b2:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  5fe8b9:	8b 95 58 ff ff ff    	mov    edx,DWORD PTR [rbp-0xa8]
  5fe8bf:	48 81 c4 e8 00 00 00 	add    rsp,0xe8
  5fe8c6:	5b                   	pop    rbx
  5fe8c7:	c9                   	leave
  5fe8c8:	c3                   	ret
