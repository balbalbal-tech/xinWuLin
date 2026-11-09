
../missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

000000000070f7a0 <.data+0x30f7a0>:
  70f7a0:	55                   	push   rbp
  70f7a1:	48 89 e5             	mov    rbp,rsp
  70f7a4:	53                   	push   rbx
  70f7a5:	48 83 ec 38          	sub    rsp,0x38
  70f7a9:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  70f7ad:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  70f7b0:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  70f7b4:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  70f7b7:	44 89 45 c0          	mov    DWORD PTR [rbp-0x40],r8d
  70f7bb:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  70f7c2:	e9 ce 00 00 00       	jmp    0x70f895
  70f7c7:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  70f7ce:	e9 af 00 00 00       	jmp    0x70f882
  70f7d3:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  70f7d6:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  70f7d9:	48 8b 0d 50 e9 77 01 	mov    rcx,QWORD PTR [rip+0x177e950]        # 0x1e8e130
  70f7e0:	48 63 da             	movsxd rbx,edx
  70f7e3:	48 63 d0             	movsxd rdx,eax
  70f7e6:	48 89 d0             	mov    rax,rdx
  70f7e9:	48 01 c0             	add    rax,rax
  70f7ec:	48 01 d0             	add    rax,rdx
  70f7ef:	48 01 c0             	add    rax,rax
  70f7f2:	48 01 d8             	add    rax,rbx
  70f7f5:	0f b7 04 41          	movzx  eax,WORD PTR [rcx+rax*2]
  70f7f9:	0f b7 c0             	movzx  eax,ax
  70f7fc:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  70f7ff:	75 7d                	jne    0x70f87e
  70f801:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  70f804:	89 c6                	mov    esi,eax
  70f806:	48 8b 05 13 e1 77 01 	mov    rax,QWORD PTR [rip+0x177e113]        # 0x1e8d920
  70f80d:	48 89 c7             	mov    rdi,rax
  70f810:	e8 3b 7a ec ff       	call   0x5d7250
  70f815:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  70f818:	83 7d ec 0f          	cmp    DWORD PTR [rbp-0x14],0xf
  70f81c:	74 0f                	je     0x70f82d
  70f81e:	83 7d ec 10          	cmp    DWORD PTR [rbp-0x14],0x10
  70f822:	74 09                	je     0x70f82d
  70f824:	81 7d c0 00 ea c7 02 	cmp    DWORD PTR [rbp-0x40],0x2c7ea00
  70f82b:	7e 29                	jle    0x70f856
  70f82d:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  70f830:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  70f833:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  70f837:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  70f83d:	48 89 c6             	mov    rsi,rax
  70f840:	48 8b 05 a1 d1 77 01 	mov    rax,QWORD PTR [rip+0x177d1a1]        # 0x1e8c9e8
  70f847:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  70f84e:	e8 9f cc f3 ff       	call   0x64c4f2
  70f853:	90                   	nop
  70f854:	eb 3b                	jmp    0x70f891
  70f856:	8b 5d c0             	mov    ebx,DWORD PTR [rbp-0x40]
  70f859:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  70f85c:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  70f85f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  70f863:	41 89 d8             	mov    r8d,ebx
  70f866:	48 89 c6             	mov    rsi,rax
  70f869:	48 8b 05 78 d1 77 01 	mov    rax,QWORD PTR [rip+0x177d178]        # 0x1e8c9e8
  70f870:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  70f877:	e8 76 cc f3 ff       	call   0x64c4f2
  70f87c:	eb 13                	jmp    0x70f891
  70f87e:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  70f882:	83 7d e8 05          	cmp    DWORD PTR [rbp-0x18],0x5
  70f886:	0f 9e c0             	setle  al
  70f889:	84 c0                	test   al,al
  70f88b:	0f 85 42 ff ff ff    	jne    0x70f7d3
  70f891:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  70f895:	81 7d e4 a3 00 00 00 	cmp    DWORD PTR [rbp-0x1c],0xa3
  70f89c:	0f 9e c0             	setle  al
  70f89f:	84 c0                	test   al,al
  70f8a1:	0f 85 20 ff ff ff    	jne    0x70f7c7
  70f8a7:	48 83 c4 38          	add    rsp,0x38
  70f8ab:	5b                   	pop    rbx
  70f8ac:	c9                   	leave
  70f8ad:	c3                   	ret
