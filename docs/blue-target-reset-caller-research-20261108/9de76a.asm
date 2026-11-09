
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000009de76a:
  9de76a:	55                   	push   rbp
  9de76b:	48 89 e5             	mov    rbp,rsp
  9de76e:	48 83 ec 30          	sub    rsp,0x30
  9de772:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  9de776:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  9de77a:	48 89 c7             	mov    rdi,rax
  9de77d:	e8 75 65 5a 00       	call   f84cf7
  9de782:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  9de785:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  9de789:	7f 0a                	jg     9de795
  9de78b:	b8 00 00 00 00       	mov    eax,0x0
  9de790:	e9 5b 01 00 00       	jmp    9de8f0
  9de795:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  9de799:	be 01 00 00 00       	mov    esi,0x1
  9de79e:	48 89 c7             	mov    rdi,rax
  9de7a1:	e8 f4 6e 5a 00       	call   f8569a
  9de7a6:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  9de7aa:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  9de7ad:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  9de7b1:	7f 19                	jg     9de7cc
  9de7b3:	48 8b 05 96 ca 4a 01 	mov    rax,QWORD PTR [rip+0x14aca96]        # 1e8b250
  9de7ba:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  9de7bd:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  9de7c0:	7f 0a                	jg     9de7cc
  9de7c2:	b8 00 00 00 00       	mov    eax,0x0
  9de7c7:	e9 24 01 00 00       	jmp    9de8f0
  9de7cc:	48 8b 05 f5 fc 4a 01 	mov    rax,QWORD PTR [rip+0x14afcf5]        # 1e8e4c8
  9de7d3:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  9de7da:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  9de7dd:	89 d6                	mov    esi,edx
  9de7df:	48 89 c7             	mov    rdi,rax
  9de7e2:	e8 47 cc ad ff       	call   4bb42e
  9de7e7:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  9de7eb:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  9de7f0:	75 0a                	jne    9de7fc
  9de7f2:	b8 00 00 00 00       	mov    eax,0x0
  9de7f7:	e9 f4 00 00 00       	jmp    9de8f0
  9de7fc:	83 7d e0 01          	cmp    DWORD PTR [rbp-0x20],0x1
  9de800:	75 30                	jne    9de832
  9de802:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  9de806:	48 05 40 12 00 00    	add    rax,0x1240
  9de80c:	48 89 c7             	mov    rdi,rax
  9de80f:	e8 be 38 c0 ff       	call   5e20d2
  9de814:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  9de818:	f2 0f 10 05 58 a6 a8 	movsd  xmm0,QWORD PTR [rip+0xa8a658]        # 1468e78
  9de81f:	00
  9de820:	48 89 c7             	mov    rdi,rax
  9de823:	e8 dc 71 5a 00       	call   f85a04
  9de828:	b8 01 00 00 00       	mov    eax,0x1
  9de82d:	e9 be 00 00 00       	jmp    9de8f0
  9de832:	83 7d e0 03          	cmp    DWORD PTR [rbp-0x20],0x3
  9de836:	0f 85 af 00 00 00    	jne    9de8eb
  9de83c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  9de840:	be 02 00 00 00       	mov    esi,0x2
  9de845:	48 89 c7             	mov    rdi,rax
  9de848:	e8 4d 6e 5a 00       	call   f8569a
  9de84d:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  9de851:	89 45 f0             	mov    DWORD PTR [rbp-0x10],eax
  9de854:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  9de858:	be 03 00 00 00       	mov    esi,0x3
  9de85d:	48 89 c7             	mov    rdi,rax
  9de860:	e8 35 6e 5a 00       	call   f8569a
  9de865:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  9de869:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  9de86c:	83 7d f0 00          	cmp    DWORD PTR [rbp-0x10],0x0
  9de870:	7f 16                	jg     9de888
  9de872:	48 8b 05 d7 c9 4a 01 	mov    rax,QWORD PTR [rip+0x14ac9d7]        # 1e8b250
  9de879:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  9de87c:	3b 45 f0             	cmp    eax,DWORD PTR [rbp-0x10]
  9de87f:	7f 07                	jg     9de888
  9de881:	b8 00 00 00 00       	mov    eax,0x0
  9de886:	eb 68                	jmp    9de8f0
  9de888:	48 8b 05 39 fc 4a 01 	mov    rax,QWORD PTR [rip+0x14afc39]        # 1e8e4c8
  9de88f:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  9de896:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  9de899:	89 d6                	mov    esi,edx
  9de89b:	48 89 c7             	mov    rdi,rax
  9de89e:	e8 8b cb ad ff       	call   4bb42e
  9de8a3:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  9de8a7:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  9de8ac:	75 07                	jne    9de8b5
  9de8ae:	b8 00 00 00 00       	mov    eax,0x0
  9de8b3:	eb 3b                	jmp    9de8f0
  9de8b5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  9de8b9:	48 8d 88 40 12 00 00 	lea    rcx,[rax+0x1240]
  9de8c0:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  9de8c3:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  9de8c6:	89 c6                	mov    esi,eax
  9de8c8:	48 89 cf             	mov    rdi,rcx
  9de8cb:	e8 66 38 c0 ff       	call   5e2136
  9de8d0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  9de8d4:	f2 0f 10 05 9c a5 a8 	movsd  xmm0,QWORD PTR [rip+0xa8a59c]        # 1468e78
  9de8db:	00
  9de8dc:	48 89 c7             	mov    rdi,rax
  9de8df:	e8 20 71 5a 00       	call   f85a04
  9de8e4:	b8 01 00 00 00       	mov    eax,0x1
  9de8e9:	eb 05                	jmp    9de8f0
  9de8eb:	b8 00 00 00 00       	mov    eax,0x0
  9de8f0:	c9                   	leave
  9de8f1:	c3                   	ret
