  72f674:	55                   	push   rbp
  72f675:	48 89 e5             	mov    rbp,rsp
  72f678:	48 83 ec 20          	sub    rsp,0x20
  72f67c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  72f680:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  72f683:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  72f687:	89 4d e4             	mov    DWORD PTR [rbp-0x1c],ecx
  72f68a:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  72f68f:	74 1d                	je     72f6ae
  72f691:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  72f695:	48 8d 88 28 19 00 00 	lea    rcx,[rax+0x1928]
  72f69c:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  72f69f:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  72f6a2:	89 c6                	mov    esi,eax
  72f6a4:	48 89 cf             	mov    rdi,rcx
  72f6a7:	e8 6c 33 59 00       	call   cc2a18
  72f6ac:	eb 01                	jmp    72f6af
  72f6ae:	90                   	nop
  72f6af:	c9                   	leave
  72f6b0:	c3                   	ret
