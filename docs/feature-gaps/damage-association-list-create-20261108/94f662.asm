  94f662:	55                   	push   rbp
  94f663:	48 89 e5             	mov    rbp,rsp
  94f666:	53                   	push   rbx
  94f667:	48 83 ec 28          	sub    rsp,0x28
  94f66b:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  94f66f:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  94f673:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  94f678:	75 0a                	jne    94f684
  94f67a:	b8 00 00 00 00       	mov    eax,0x0
  94f67f:	e9 0b 01 00 00       	jmp    94f78f
  94f684:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  94f68b:	e9 a1 00 00 00       	jmp    94f731
  94f690:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  94f693:	48 98                	cdqe
  94f695:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  94f699:	48 81 c2 c8 68 00 00 	add    rdx,0x68c8
  94f6a0:	48 89 c6             	mov    rsi,rax
  94f6a3:	48 89 d7             	mov    rdi,rdx
  94f6a6:	e8 11 d9 bd ff       	call   52cfbc
  94f6ab:	8b 10                	mov    edx,DWORD PTR [rax]
  94f6ad:	48 8b 05 14 ee 53 01 	mov    rax,QWORD PTR [rip+0x153ee14]        # 1e8e4c8
  94f6b4:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  94f6bb:	89 d6                	mov    esi,edx
  94f6bd:	48 89 c7             	mov    rdi,rax
  94f6c0:	e8 69 bd b6 ff       	call   4bb42e
  94f6c5:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  94f6c9:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  94f6ce:	74 46                	je     94f716
  94f6d0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  94f6d4:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  94f6da:	83 f8 0d             	cmp    eax,0xd
  94f6dd:	75 37                	jne    94f716
  94f6df:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  94f6e3:	48 89 c7             	mov    rdi,rax
  94f6e6:	e8 df a7 b6 ff       	call   4b9eca
  94f6eb:	89 c3                	mov    ebx,eax
  94f6ed:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  94f6f0:	48 98                	cdqe
  94f6f2:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  94f6f6:	48 81 c2 c8 68 00 00 	add    rdx,0x68c8
  94f6fd:	48 89 c6             	mov    rsi,rax
  94f700:	48 89 d7             	mov    rdi,rdx
  94f703:	e8 b4 d8 bd ff       	call   52cfbc
  94f708:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  94f70b:	39 c3                	cmp    ebx,eax
  94f70d:	75 07                	jne    94f716
  94f70f:	b8 01 00 00 00       	mov    eax,0x1
  94f714:	eb 05                	jmp    94f71b
  94f716:	b8 00 00 00 00       	mov    eax,0x0
  94f71b:	84 c0                	test   al,al
  94f71d:	74 0e                	je     94f72d
  94f71f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  94f723:	c7 80 40 18 00 00 00 	mov    DWORD PTR [rax+0x1840],0x0
  94f72a:	00 00 00
  94f72d:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  94f731:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  94f735:	48 05 c8 68 00 00    	add    rax,0x68c8
  94f73b:	48 89 c7             	mov    rdi,rax
  94f73e:	e8 3f d8 bd ff       	call   52cf82
  94f743:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  94f746:	0f 9f c0             	setg   al
  94f749:	84 c0                	test   al,al
  94f74b:	0f 85 3f ff ff ff    	jne    94f690
  94f751:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  94f755:	48 05 c8 68 00 00    	add    rax,0x68c8
  94f75b:	48 89 c7             	mov    rdi,rax
  94f75e:	e8 d3 4f ba ff       	call   4f4736
  94f763:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  94f767:	8b 90 e4 68 00 00    	mov    edx,DWORD PTR [rax+0x68e4]
  94f76d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  94f771:	89 90 e0 68 00 00    	mov    DWORD PTR [rax+0x68e0],edx
  94f777:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  94f77b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  94f77f:	48 89 d6             	mov    rsi,rdx
  94f782:	48 89 c7             	mov    rdi,rax
  94f785:	e8 90 02 00 00       	call   94fa1a
  94f78a:	b8 01 00 00 00       	mov    eax,0x1
  94f78f:	48 83 c4 28          	add    rsp,0x28
  94f793:	5b                   	pop    rbx
  94f794:	c9                   	leave
  94f795:	c3                   	ret
