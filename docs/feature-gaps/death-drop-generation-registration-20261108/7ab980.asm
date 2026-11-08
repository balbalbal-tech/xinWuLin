  7ab980:	55                   	push   rbp
  7ab981:	48 89 e5             	mov    rbp,rsp
  7ab984:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7ab988:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  7ab98b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7ab98f:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  7ab992:	89 50 70             	mov    DWORD PTR [rax+0x70],edx
  7ab995:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7ab999:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  7ab99c:	85 c0                	test   eax,eax
  7ab99e:	78 0d                	js     7ab9ad
  7ab9a0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7ab9a4:	c7 40 74 0e 01 00 00 	mov    DWORD PTR [rax+0x74],0x10e
  7ab9ab:	eb 0b                	jmp    7ab9b8
  7ab9ad:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7ab9b1:	c7 40 74 00 00 00 00 	mov    DWORD PTR [rax+0x74],0x0
  7ab9b8:	c9                   	leave
  7ab9b9:	c3                   	ret
