  90c752:	55                   	push   rbp
  90c753:	48 89 e5             	mov    rbp,rsp
  90c756:	48 83 ec 20          	sub    rsp,0x20
  90c75a:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  90c75e:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  90c762:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  90c769:	eb 71                	jmp    90c7dc
  90c76b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  90c76f:	48 8b 88 e0 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae0]
  90c776:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  90c779:	48 63 d0             	movsxd rdx,eax
  90c77c:	48 89 d0             	mov    rax,rdx
  90c77f:	48 c1 e0 02          	shl    rax,0x2
  90c783:	48 01 d0             	add    rax,rdx
  90c786:	48 01 c0             	add    rax,rax
  90c789:	48 01 d0             	add    rax,rdx
  90c78c:	48 c1 e0 02          	shl    rax,0x2
  90c790:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  90c794:	48 89 c2             	mov    rdx,rax
  90c797:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  90c79b:	48 89 d6             	mov    rsi,rdx
  90c79e:	48 89 c7             	mov    rdi,rax
  90c7a1:	e8 72 f4 b3 ff       	call   44bc18
  90c7a6:	85 c0                	test   eax,eax
  90c7a8:	75 2e                	jne    90c7d8
  90c7aa:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  90c7ae:	48 8b 88 e0 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae0]
  90c7b5:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  90c7b8:	48 63 d0             	movsxd rdx,eax
  90c7bb:	48 89 d0             	mov    rax,rdx
  90c7be:	48 c1 e0 02          	shl    rax,0x2
  90c7c2:	48 01 d0             	add    rax,rdx
  90c7c5:	48 01 c0             	add    rax,rax
  90c7c8:	48 01 d0             	add    rax,rdx
  90c7cb:	48 c1 e0 02          	shl    rax,0x2
  90c7cf:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  90c7d3:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  90c7d6:	eb 21                	jmp    90c7f9
  90c7d8:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  90c7dc:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  90c7e0:	8b 80 d8 0a 00 00    	mov    eax,DWORD PTR [rax+0xad8]
  90c7e6:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  90c7e9:	0f 9f c0             	setg   al
  90c7ec:	84 c0                	test   al,al
  90c7ee:	0f 85 77 ff ff ff    	jne    90c76b
  90c7f4:	b8 00 00 00 00       	mov    eax,0x0
  90c7f9:	c9                   	leave
  90c7fa:	c3                   	ret
