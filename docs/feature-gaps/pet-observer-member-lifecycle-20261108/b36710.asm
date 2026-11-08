  b36710:	55                   	push   rbp
  b36711:	48 89 e5             	mov    rbp,rsp
  b36714:	48 83 ec 40          	sub    rsp,0x40
  b36718:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  b3671c:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  b3671f:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  b36723:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b36727:	48 89 c7             	mov    rdi,rax
  b3672a:	e8 6b 60 00 00       	call   b3c79a
  b3672f:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  b36733:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b36737:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  b3673b:	48 89 d6             	mov    rsi,rdx
  b3673e:	48 89 c7             	mov    rdi,rax
  b36741:	e8 2e 60 00 00       	call   b3c774
  b36746:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  b3674a:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  b3674e:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  b36752:	48 89 d6             	mov    rsi,rdx
  b36755:	48 89 c7             	mov    rdi,rax
  b36758:	e8 57 f9 ff ff       	call   b360b4
  b3675d:	84 c0                	test   al,al
  b3675f:	74 0a                	je     b3676b
  b36761:	b8 00 00 00 00       	mov    eax,0x0
  b36766:	e9 88 00 00 00       	jmp    b367f3
  b3676b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  b3676f:	8b 00                	mov    eax,DWORD PTR [rax]
  b36771:	85 c0                	test   eax,eax
  b36773:	78 0b                	js     b36780
  b36775:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  b36779:	8b 00                	mov    eax,DWORD PTR [rax]
  b3677b:	83 f8 03             	cmp    eax,0x3
  b3677e:	7e 07                	jle    b36787
  b36780:	b8 00 00 00 00       	mov    eax,0x0
  b36785:	eb 6c                	jmp    b367f3
  b36787:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b3678b:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  b3678f:	48 89 d6             	mov    rsi,rdx
  b36792:	48 89 c7             	mov    rdi,rax
  b36795:	e8 ba 5e 00 00       	call   b3c654
  b3679a:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  b3679e:	eb 3e                	jmp    b367de
  b367a0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  b367a4:	8b 10                	mov    edx,DWORD PTR [rax]
  b367a6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  b367aa:	48 63 d2             	movsxd rdx,edx
  b367ad:	8b 04 d0             	mov    eax,DWORD PTR [rax+rdx*8]
  b367b0:	85 c0                	test   eax,eax
  b367b2:	7e 1b                	jle    b367cf
  b367b4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  b367b8:	8b 10                	mov    edx,DWORD PTR [rax]
  b367ba:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  b367be:	48 63 ca             	movsxd rcx,edx
  b367c1:	8b 04 c8             	mov    eax,DWORD PTR [rax+rcx*8]
  b367c4:	8d 4a 01             	lea    ecx,[rdx+0x1]
  b367c7:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  b367cb:	89 0a                	mov    DWORD PTR [rdx],ecx
  b367cd:	eb 24                	jmp    b367f3
  b367cf:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  b367d3:	8b 00                	mov    eax,DWORD PTR [rax]
  b367d5:	8d 50 01             	lea    edx,[rax+0x1]
  b367d8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  b367dc:	89 10                	mov    DWORD PTR [rax],edx
  b367de:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  b367e2:	8b 00                	mov    eax,DWORD PTR [rax]
  b367e4:	83 f8 03             	cmp    eax,0x3
  b367e7:	0f 9e c0             	setle  al
  b367ea:	84 c0                	test   al,al
  b367ec:	75 b2                	jne    b367a0
  b367ee:	b8 00 00 00 00       	mov    eax,0x0
  b367f3:	c9                   	leave
  b367f4:	c3                   	ret
