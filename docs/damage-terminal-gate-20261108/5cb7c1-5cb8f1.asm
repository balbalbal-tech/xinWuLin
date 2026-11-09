  5cb7c1:	e8 d6 3f 00 00       	call   5cf79c
  5cb7c6:	89 85 cc fe ff ff    	mov    DWORD PTR [rbp-0x134],eax
  5cb7cc:	8b 85 cc fe ff ff    	mov    eax,DWORD PTR [rbp-0x134]
  5cb7d2:	89 c7                	mov    edi,eax
  5cb7d4:	e8 27 92 f0 ff       	call   4d4a00
  5cb7d9:	85 c0                	test   eax,eax
  5cb7db:	0f 95 c0             	setne  al
  5cb7de:	84 c0                	test   al,al
  5cb7e0:	0f 84 85 00 00 00    	je     5cb86b
  5cb7e6:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5cb7ed:	48 8b 8d e0 f8 ff ff 	mov    rcx,QWORD PTR [rbp-0x720]
  5cb7f4:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb7fb:	48 89 ce             	mov    rsi,rcx
  5cb7fe:	48 89 c7             	mov    rdi,rax
  5cb801:	e8 b8 41 00 00       	call   5cf9be
  5cb806:	89 85 d0 fe ff ff    	mov    DWORD PTR [rbp-0x130],eax
  5cb80c:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  5cb813:	89 85 d4 fe ff ff    	mov    DWORD PTR [rbp-0x12c],eax
  5cb819:	8b 85 d0 fe ff ff    	mov    eax,DWORD PTR [rbp-0x130]
  5cb81f:	83 c0 64             	add    eax,0x64
  5cb822:	48 98                	cdqe
  5cb824:	48 89 c1             	mov    rcx,rax
  5cb827:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5cb82e:	ff
  5cb82f:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5cb836:	0a d7 a3
  5cb839:	48 89 c8             	mov    rax,rcx
  5cb83c:	48 f7 ea             	imul   rdx
  5cb83f:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5cb843:	48 89 c2             	mov    rdx,rax
  5cb846:	48 c1 fa 06          	sar    rdx,0x6
  5cb84a:	48 89 c8             	mov    rax,rcx
  5cb84d:	48 c1 f8 3f          	sar    rax,0x3f
  5cb851:	48 89 d1             	mov    rcx,rdx
  5cb854:	48 29 c1             	sub    rcx,rax
  5cb857:	48 89 c8             	mov    rax,rcx
  5cb85a:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5cb861:	c7 85 b4 fc ff ff 01 	mov    DWORD PTR [rbp-0x34c],0x1
  5cb868:	00 00 00
  5cb86b:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5cb872:	48 8b 8d e0 f8 ff ff 	mov    rcx,QWORD PTR [rbp-0x720]
  5cb879:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb880:	48 89 ce             	mov    rsi,rcx
  5cb883:	48 89 c7             	mov    rdi,rax
  5cb886:	e8 e9 43 00 00       	call   5cfc74
  5cb88b:	89 85 d8 fe ff ff    	mov    DWORD PTR [rbp-0x128],eax
  5cb891:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  5cb898:	89 85 dc fe ff ff    	mov    DWORD PTR [rbp-0x124],eax
  5cb89e:	8b 85 d8 fe ff ff    	mov    eax,DWORD PTR [rbp-0x128]
  5cb8a4:	48 98                	cdqe
  5cb8a6:	48 89 c1             	mov    rcx,rax
  5cb8a9:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5cb8b0:	ff
  5cb8b1:	48 ba cf f7 53 e3 a5 	movabs rdx,0x20c49ba5e353f7cf
  5cb8b8:	9b c4 20
  5cb8bb:	48 89 c8             	mov    rax,rcx
  5cb8be:	48 f7 ea             	imul   rdx
  5cb8c1:	48 c1 fa 07          	sar    rdx,0x7
  5cb8c5:	48 89 c8             	mov    rax,rcx
  5cb8c8:	48 c1 f8 3f          	sar    rax,0x3f
  5cb8cc:	48 89 d1             	mov    rcx,rdx
  5cb8cf:	48 29 c1             	sub    rcx,rax
  5cb8d2:	48 89 c8             	mov    rax,rcx
  5cb8d5:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5cb8dc:	48 83 bd 90 fd ff ff 	cmp    QWORD PTR [rbp-0x270],0x0
  5cb8e3:	00
  5cb8e4:	7f 0b                	jg     5cb8f1
  5cb8e6:	48 c7 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],0x1
  5cb8ed:	01 00 00 00
