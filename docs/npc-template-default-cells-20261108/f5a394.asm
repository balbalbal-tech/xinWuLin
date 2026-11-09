
verified-original-gs-derived.data:     file format binary


Disassembly of section .data:

0000000000f5a394 <.data+0xb5a394>:
  f5a394:	55                   	push   rbp
  f5a395:	48 89 e5             	mov    rbp,rsp
  f5a398:	41 54                	push   r12
  f5a39a:	53                   	push   rbx
  f5a39b:	48 81 ec d0 00 00 00 	sub    rsp,0xd0
  f5a3a2:	48 89 bd 38 ff ff ff 	mov    QWORD PTR [rbp-0xc8],rdi
  f5a3a9:	48 89 b5 30 ff ff ff 	mov    QWORD PTR [rbp-0xd0],rsi
  f5a3b0:	89 95 2c ff ff ff    	mov    DWORD PTR [rbp-0xd4],edx
  f5a3b6:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  f5a3bd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5a3c0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5a3c3:	48 8b 95 38 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xc8]
  f5a3ca:	48 89 d7             	mov    rdi,rdx
  f5a3cd:	ff d0                	call   rax
  f5a3cf:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  f5a3d6:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  f5a3dd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5a3e0:	48 83 c0 28          	add    rax,0x28
  f5a3e4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5a3e7:	48 8b 95 30 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd0]
  f5a3ee:	48 89 d7             	mov    rdi,rdx
  f5a3f1:	ff d0                	call   rax
  f5a3f3:	89 45 a8             	mov    DWORD PTR [rbp-0x58],eax
  f5a3f6:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  f5a3f9:	85 c0                	test   eax,eax
  f5a3fb:	75 0a                	jne    0xf5a407
  f5a3fd:	b8 01 00 00 00       	mov    eax,0x1
  f5a402:	e9 74 04 00 00       	jmp    0xf5a87b
  f5a407:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  f5a40a:	83 c0 01             	add    eax,0x1
  f5a40d:	89 c0                	mov    eax,eax
  f5a40f:	48 89 c7             	mov    rdi,rax
  f5a412:	e8 e9 a6 3f 00       	call   0x1354b00
  f5a417:	48 89 c2             	mov    rdx,rax
  f5a41a:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  f5a421:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f5a425:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  f5a42c:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f5a430:	48 85 c0             	test   rax,rax
  f5a433:	0f 84 20 04 00 00    	je     0xf5a859
  f5a439:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  f5a43c:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  f5a443:	89 50 18             	mov    DWORD PTR [rax+0x18],edx
  f5a446:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  f5a44d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5a450:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5a453:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  f5a456:	48 8b 8d 38 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xc8]
  f5a45d:	48 8b 59 10          	mov    rbx,QWORD PTR [rcx+0x10]
  f5a461:	48 8b 8d 30 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xd0]
  f5a468:	48 89 de             	mov    rsi,rbx
  f5a46b:	48 89 cf             	mov    rdi,rcx
  f5a46e:	ff d0                	call   rax
  f5a470:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  f5a473:	39 d0                	cmp    eax,edx
  f5a475:	0f 94 c0             	sete   al
  f5a478:	84 c0                	test   al,al
  f5a47a:	0f 84 d9 03 00 00    	je     0xf5a859
  f5a480:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  f5a487:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  f5a48b:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  f5a48e:	89 c0                	mov    eax,eax
  f5a490:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f5a494:	c6 00 00             	mov    BYTE PTR [rax],0x0
  f5a497:	c6 45 90 70          	mov    BYTE PTR [rbp-0x70],0x70
  f5a49b:	c6 45 91 7a          	mov    BYTE PTR [rbp-0x6f],0x7a
  f5a49f:	c6 45 92 24          	mov    BYTE PTR [rbp-0x6e],0x24
  f5a4a3:	c6 45 93 66          	mov    BYTE PTR [rbp-0x6d],0x66
  f5a4a7:	c6 45 94 26          	mov    BYTE PTR [rbp-0x6c],0x26
  f5a4ab:	c6 45 95 71          	mov    BYTE PTR [rbp-0x6b],0x71
  f5a4af:	c6 45 96 6c          	mov    BYTE PTR [rbp-0x6a],0x6c
  f5a4b3:	c6 45 97 69          	mov    BYTE PTR [rbp-0x69],0x69
  f5a4b7:	c6 45 98 6f          	mov    BYTE PTR [rbp-0x68],0x6f
  f5a4bb:	c6 45 99 76          	mov    BYTE PTR [rbp-0x67],0x76
  f5a4bf:	c6 45 9a 6d          	mov    BYTE PTR [rbp-0x66],0x6d
  f5a4c3:	c6 45 9b 5b          	mov    BYTE PTR [rbp-0x65],0x5b
  f5a4c7:	c6 45 9c 71          	mov    BYTE PTR [rbp-0x64],0x71
  f5a4cb:	c6 45 9d 6b          	mov    BYTE PTR [rbp-0x63],0x6b
  f5a4cf:	c6 45 9e 66          	mov    BYTE PTR [rbp-0x62],0x66
  f5a4d3:	c6 45 9f 68          	mov    BYTE PTR [rbp-0x61],0x68
  f5a4d7:	c6 45 a0 00          	mov    BYTE PTR [rbp-0x60],0x0
  f5a4db:	c6 85 70 ff ff ff 69 	mov    BYTE PTR [rbp-0x90],0x69
  f5a4e2:	c6 85 71 ff ff ff 67 	mov    BYTE PTR [rbp-0x8f],0x67
  f5a4e9:	c6 85 72 ff ff ff 6a 	mov    BYTE PTR [rbp-0x8e],0x6a
  f5a4f0:	c6 85 73 ff ff ff 46 	mov    BYTE PTR [rbp-0x8d],0x46
  f5a4f7:	c6 85 74 ff ff ff 6f 	mov    BYTE PTR [rbp-0x8c],0x6f
  f5a4fe:	c6 85 75 ff ff ff 61 	mov    BYTE PTR [rbp-0x8b],0x61
  f5a505:	c6 85 76 ff ff ff 4f 	mov    BYTE PTR [rbp-0x8a],0x4f
  f5a50c:	c6 85 77 ff ff ff 40 	mov    BYTE PTR [rbp-0x89],0x40
  f5a513:	c6 85 78 ff ff ff 78 	mov    BYTE PTR [rbp-0x88],0x78
  f5a51a:	c6 85 79 ff ff ff 73 	mov    BYTE PTR [rbp-0x87],0x73
  f5a521:	c6 85 7a ff ff ff 37 	mov    BYTE PTR [rbp-0x86],0x37
  f5a528:	c6 85 7b ff ff ff 54 	mov    BYTE PTR [rbp-0x85],0x54
  f5a52f:	c6 85 7c ff ff ff 6c 	mov    BYTE PTR [rbp-0x84],0x6c
  f5a536:	c6 85 7d ff ff ff 71 	mov    BYTE PTR [rbp-0x83],0x71
  f5a53d:	c6 85 7e ff ff ff 33 	mov    BYTE PTR [rbp-0x82],0x33
  f5a544:	c6 85 7f ff ff ff 6a 	mov    BYTE PTR [rbp-0x81],0x6a
  f5a54b:	c6 45 80 00          	mov    BYTE PTR [rbp-0x80],0x0
  f5a54f:	48 8d 45 ae          	lea    rax,[rbp-0x52]
  f5a553:	48 89 c7             	mov    rdi,rax
  f5a556:	e8 0d 19 4f ff       	call   0x44be68
  f5a55b:	48 8d 4d 90          	lea    rcx,[rbp-0x70]
  f5a55f:	48 8d 55 ae          	lea    rdx,[rbp-0x52]
  f5a563:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  f5a56a:	48 89 ce             	mov    rsi,rcx
  f5a56d:	48 89 c7             	mov    rdi,rax
  f5a570:	e8 53 1c 4f ff       	call   0x44c1c8
  f5a575:	eb 1f                	jmp    0xf5a596
  f5a577:	89 d3                	mov    ebx,edx
  f5a579:	49 89 c4             	mov    r12,rax
  f5a57c:	48 8d 45 ae          	lea    rax,[rbp-0x52]
  f5a580:	48 89 c7             	mov    rdi,rax
  f5a583:	e8 50 1d 4f ff       	call   0x44c2d8
  f5a588:	4c 89 e0             	mov    rax,r12
  f5a58b:	48 63 d3             	movsxd rdx,ebx
  f5a58e:	48 89 c7             	mov    rdi,rax
  f5a591:	e8 92 12 4f ff       	call   0x44b828
  f5a596:	48 8d 45 ae          	lea    rax,[rbp-0x52]
  f5a59a:	48 89 c7             	mov    rdi,rax
  f5a59d:	e8 36 1d 4f ff       	call   0x44c2d8
  f5a5a2:	48 8d 45 af          	lea    rax,[rbp-0x51]
  f5a5a6:	48 89 c7             	mov    rdi,rax
  f5a5a9:	e8 ba 18 4f ff       	call   0x44be68
  f5a5ae:	48 8d 8d 70 ff ff ff 	lea    rcx,[rbp-0x90]
  f5a5b5:	48 8d 55 af          	lea    rdx,[rbp-0x51]
  f5a5b9:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  f5a5c0:	48 89 ce             	mov    rsi,rcx
  f5a5c3:	48 89 c7             	mov    rdi,rax
  f5a5c6:	e8 fd 1b 4f ff       	call   0x44c1c8
  f5a5cb:	eb 1c                	jmp    0xf5a5e9
  f5a5cd:	89 d3                	mov    ebx,edx
  f5a5cf:	49 89 c4             	mov    r12,rax
  f5a5d2:	48 8d 45 af          	lea    rax,[rbp-0x51]
  f5a5d6:	48 89 c7             	mov    rdi,rax
  f5a5d9:	e8 fa 1c 4f ff       	call   0x44c2d8
  f5a5de:	4c 89 e0             	mov    rax,r12
  f5a5e1:	48 63 d3             	movsxd rdx,ebx
  f5a5e4:	e9 3f 02 00 00       	jmp    0xf5a828
  f5a5e9:	48 8d 45 af          	lea    rax,[rbp-0x51]
  f5a5ed:	48 89 c7             	mov    rdi,rax
  f5a5f0:	e8 e3 1c 4f ff       	call   0x44c2d8
  f5a5f5:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  f5a5fc:	48 89 c7             	mov    rdi,rax
  f5a5ff:	e8 64 09 4f ff       	call   0x44af68
  f5a604:	e8 dd ba 01 00       	call   0xf760e6
  f5a609:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f5a60d:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f5a612:	0f 84 95 01 00 00    	je     0xf5a7ad
  f5a618:	83 bd 2c ff ff ff 00 	cmp    DWORD PTR [rbp-0xd4],0x0
  f5a61f:	0f 84 88 01 00 00    	je     0xf5a7ad
  f5a625:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  f5a62c:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f5a630:	49 89 c4             	mov    r12,rax
  f5a633:	48 8d 95 50 ff ff ff 	lea    rdx,[rbp-0xb0]
  f5a63a:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  f5a63e:	48 89 d6             	mov    rsi,rdx
  f5a641:	48 89 c7             	mov    rdi,rax
  f5a644:	e8 7f 08 4f ff       	call   0x44aec8
  f5a649:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  f5a650:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  f5a654:	48 89 d6             	mov    rsi,rdx
  f5a657:	48 89 c7             	mov    rdi,rax
  f5a65a:	e8 69 08 4f ff       	call   0x44aec8
  f5a65f:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  f5a663:	48 8d 4d c0          	lea    rcx,[rbp-0x40]
  f5a667:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  f5a66b:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  f5a66f:	4d 89 e0             	mov    r8,r12
  f5a672:	48 89 de             	mov    rsi,rbx
  f5a675:	48 89 c7             	mov    rdi,rax
  f5a678:	e8 f3 93 01 00       	call   0xf73a70
  f5a67d:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  f5a681:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  f5a688:	48 89 d6             	mov    rsi,rdx
  f5a68b:	48 89 c7             	mov    rdi,rax
  f5a68e:	e8 75 13 4f ff       	call   0x44ba08
  f5a693:	eb 19                	jmp    0xf5a6ae
  f5a695:	89 d3                	mov    ebx,edx
  f5a697:	49 89 c4             	mov    r12,rax
  f5a69a:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  f5a69e:	48 89 c7             	mov    rdi,rax
  f5a6a1:	e8 02 1b 4f ff       	call   0x44c1a8
  f5a6a6:	4c 89 e0             	mov    rax,r12
  f5a6a9:	48 63 d3             	movsxd rdx,ebx
  f5a6ac:	eb 0e                	jmp    0xf5a6bc
  f5a6ae:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  f5a6b2:	48 89 c7             	mov    rdi,rax
  f5a6b5:	e8 ee 1a 4f ff       	call   0x44c1a8
  f5a6ba:	eb 19                	jmp    0xf5a6d5
  f5a6bc:	89 d3                	mov    ebx,edx
  f5a6be:	49 89 c4             	mov    r12,rax
  f5a6c1:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  f5a6c5:	48 89 c7             	mov    rdi,rax
  f5a6c8:	e8 db 1a 4f ff       	call   0x44c1a8
  f5a6cd:	4c 89 e0             	mov    rax,r12
  f5a6d0:	48 63 d3             	movsxd rdx,ebx
  f5a6d3:	eb 0e                	jmp    0xf5a6e3
  f5a6d5:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  f5a6d9:	48 89 c7             	mov    rdi,rax
  f5a6dc:	e8 c7 1a 4f ff       	call   0x44c1a8
  f5a6e1:	eb 1c                	jmp    0xf5a6ff
  f5a6e3:	89 d3                	mov    ebx,edx
  f5a6e5:	49 89 c4             	mov    r12,rax
  f5a6e8:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  f5a6ec:	48 89 c7             	mov    rdi,rax
  f5a6ef:	e8 b4 1a 4f ff       	call   0x44c1a8
  f5a6f4:	4c 89 e0             	mov    rax,r12
  f5a6f7:	48 63 d3             	movsxd rdx,ebx
  f5a6fa:	e9 cf 00 00 00       	jmp    0xf5a7ce
  f5a6ff:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  f5a703:	48 89 c7             	mov    rdi,rax
  f5a706:	e8 9d 1a 4f ff       	call   0x44c1a8
  f5a70b:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  f5a70e:	89 c2                	mov    edx,eax
  f5a710:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  f5a717:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f5a71b:	be 00 00 00 00       	mov    esi,0x0
  f5a720:	48 89 c7             	mov    rdi,rax
  f5a723:	e8 40 0b 4f ff       	call   0x44b268
  f5a728:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  f5a72f:	48 89 c7             	mov    rdi,rax
  f5a732:	e8 71 06 4f ff       	call   0x44ada8
  f5a737:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  f5a73a:	48 8d 55 a8          	lea    rdx,[rbp-0x58]
  f5a73e:	48 8d 45 dc          	lea    rax,[rbp-0x24]
  f5a742:	48 89 d6             	mov    rsi,rdx
  f5a745:	48 89 c7             	mov    rdi,rax
  f5a748:	e8 fe c7 54 ff       	call   0x4a6f4b
  f5a74d:	8b 00                	mov    eax,DWORD PTR [rax]
  f5a74f:	89 c3                	mov    ebx,eax
  f5a751:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  f5a758:	48 89 c7             	mov    rdi,rax
  f5a75b:	e8 98 19 4f ff       	call   0x44c0f8
  f5a760:	48 89 c1             	mov    rcx,rax
  f5a763:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  f5a76a:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f5a76e:	48 89 da             	mov    rdx,rbx
  f5a771:	48 89 ce             	mov    rsi,rcx
  f5a774:	48 89 c7             	mov    rdi,rax
  f5a777:	e8 8c 08 4f ff       	call   0x44b008
  f5a77c:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  f5a783:	48 89 c7             	mov    rdi,rax
  f5a786:	e8 1d 06 4f ff       	call   0x44ada8
  f5a78b:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  f5a78e:	48 8d 55 a8          	lea    rdx,[rbp-0x58]
  f5a792:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  f5a796:	48 89 d6             	mov    rsi,rdx
  f5a799:	48 89 c7             	mov    rdi,rax
  f5a79c:	e8 aa c7 54 ff       	call   0x4a6f4b
  f5a7a1:	8b 10                	mov    edx,DWORD PTR [rax]
  f5a7a3:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  f5a7aa:	89 50 18             	mov    DWORD PTR [rax+0x18],edx
  f5a7ad:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  f5a7b4:	48 89 c7             	mov    rdi,rax
  f5a7b7:	e8 f0 00 00 00       	call   0xf5a8ac
  f5a7bc:	85 c0                	test   eax,eax
  f5a7be:	0f 95 c0             	setne  al
  f5a7c1:	84 c0                	test   al,al
  f5a7c3:	74 25                	je     0xf5a7ea
  f5a7c5:	c7 45 e4 01 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x1
  f5a7cc:	eb 1c                	jmp    0xf5a7ea
  f5a7ce:	89 d3                	mov    ebx,edx
  f5a7d0:	49 89 c4             	mov    r12,rax
  f5a7d3:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  f5a7da:	48 89 c7             	mov    rdi,rax
  f5a7dd:	e8 c6 19 4f ff       	call   0x44c1a8
  f5a7e2:	4c 89 e0             	mov    rax,r12
  f5a7e5:	48 63 d3             	movsxd rdx,ebx
  f5a7e8:	eb 11                	jmp    0xf5a7fb
  f5a7ea:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  f5a7f1:	48 89 c7             	mov    rdi,rax
  f5a7f4:	e8 af 19 4f ff       	call   0x44c1a8
  f5a7f9:	eb 1c                	jmp    0xf5a817
  f5a7fb:	89 d3                	mov    ebx,edx
  f5a7fd:	49 89 c4             	mov    r12,rax
  f5a800:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  f5a807:	48 89 c7             	mov    rdi,rax
  f5a80a:	e8 99 19 4f ff       	call   0x44c1a8
  f5a80f:	4c 89 e0             	mov    rax,r12
  f5a812:	48 63 d3             	movsxd rdx,ebx
  f5a815:	eb 11                	jmp    0xf5a828
  f5a817:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  f5a81e:	48 89 c7             	mov    rdi,rax
  f5a821:	e8 82 19 4f ff       	call   0x44c1a8
  f5a826:	eb 22                	jmp    0xf5a84a
  f5a828:	89 d3                	mov    ebx,edx
  f5a82a:	49 89 c4             	mov    r12,rax
  f5a82d:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  f5a834:	48 89 c7             	mov    rdi,rax
  f5a837:	e8 6c 19 4f ff       	call   0x44c1a8
  f5a83c:	4c 89 e0             	mov    rax,r12
  f5a83f:	48 63 d3             	movsxd rdx,ebx
  f5a842:	48 89 c7             	mov    rdi,rax
  f5a845:	e8 de 0f 4f ff       	call   0x44b828
  f5a84a:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  f5a851:	48 89 c7             	mov    rdi,rax
  f5a854:	e8 4f 19 4f ff       	call   0x44c1a8
  f5a859:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  f5a85d:	75 19                	jne    0xf5a878
  f5a85f:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  f5a866:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5a869:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5a86c:	48 8b 95 38 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xc8]
  f5a873:	48 89 d7             	mov    rdi,rdx
  f5a876:	ff d0                	call   rax
  f5a878:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f5a87b:	48 81 c4 d0 00 00 00 	add    rsp,0xd0
  f5a882:	5b                   	pop    rbx
  f5a883:	41 5c                	pop    r12
  f5a885:	c9                   	leave
  f5a886:	c3                   	ret
