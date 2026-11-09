  b2f7f6:	55                   	push   rbp
  b2f7f7:	48 89 e5             	mov    rbp,rsp
  b2f7fa:	48 83 ec 20          	sub    rsp,0x20
  b2f7fe:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  b2f802:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  b2f805:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  b2f80a:	75 0a                	jne    b2f816
  b2f80c:	b8 00 00 00 00       	mov    eax,0x0
  b2f811:	e9 c6 00 00 00       	jmp    b2f8dc
  b2f816:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  b2f819:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  b2f81d:	48 89 c6             	mov    rsi,rax
  b2f820:	48 8b 05 01 b5 35 01 	mov    rax,QWORD PTR [rip+0x135b501]        # 1e8ad28
  b2f827:	48 89 c7             	mov    rdi,rax
  b2f82a:	e8 81 e1 00 00       	call   b3d9b0
  b2f82f:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  b2f832:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  b2f836:	7f 27                	jg     b2f85f
  b2f838:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  b2f83b:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  b2f83e:	89 d1                	mov    ecx,edx
  b2f840:	89 c2                	mov    edx,eax
  b2f842:	48 8d 35 b7 b6 97 00 	lea    rsi,[rip+0x97b6b7]        # 14aaf00
  b2f849:	bf 03 00 00 00       	mov    edi,0x3
  b2f84e:	b8 00 00 00 00       	mov    eax,0x0
  b2f853:	e8 44 0a 43 00       	call   f6029c
  b2f858:	b8 00 00 00 00       	mov    eax,0x0
  b2f85d:	eb 7d                	jmp    b2f8dc
  b2f85f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  b2f863:	48 89 c7             	mov    rdi,rax
  b2f866:	e8 5f a6 98 ff       	call   4b9eca
  b2f86b:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  b2f86e:	89 c6                	mov    esi,eax
  b2f870:	48 8b 05 39 d8 35 01 	mov    rax,QWORD PTR [rip+0x135d839]        # 1e8d0b0
  b2f877:	48 89 c7             	mov    rdi,rax
  b2f87a:	e8 7d 6c 00 00       	call   b364fc
  b2f87f:	85 c0                	test   eax,eax
  b2f881:	0f 94 c0             	sete   al
  b2f884:	84 c0                	test   al,al
  b2f886:	74 3b                	je     b2f8c3
  b2f888:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  b2f88b:	89 c2                	mov    edx,eax
  b2f88d:	48 8d 35 89 b6 97 00 	lea    rsi,[rip+0x97b689]        # 14aaf1d
  b2f894:	bf 03 00 00 00       	mov    edi,0x3
  b2f899:	b8 00 00 00 00       	mov    eax,0x0
  b2f89e:	e8 f9 09 43 00       	call   f6029c
  b2f8a3:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  b2f8a6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  b2f8aa:	48 89 c6             	mov    rsi,rax
  b2f8ad:	48 8b 05 74 b4 35 01 	mov    rax,QWORD PTR [rip+0x135b474]        # 1e8ad28
  b2f8b4:	48 89 c7             	mov    rdi,rax
  b2f8b7:	e8 42 e6 00 00       	call   b3defe
  b2f8bc:	b8 00 00 00 00       	mov    eax,0x0
  b2f8c1:	eb 19                	jmp    b2f8dc
  b2f8c3:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  b2f8c6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  b2f8ca:	ba 00 00 00 00       	mov    edx,0x0
  b2f8cf:	89 ce                	mov    esi,ecx
  b2f8d1:	48 89 c7             	mov    rdi,rax
  b2f8d4:	e8 a3 02 00 00       	call   b2fb7c
  b2f8d9:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  b2f8dc:	c9                   	leave
  b2f8dd:	c3                   	ret
