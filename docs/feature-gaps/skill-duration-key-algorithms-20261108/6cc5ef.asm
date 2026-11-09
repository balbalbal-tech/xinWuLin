  6cc5ef:	55                   	push   rbp
  6cc5f0:	48 89 e5             	mov    rbp,rsp
  6cc5f3:	53                   	push   rbx
  6cc5f4:	48 83 ec 48          	sub    rsp,0x48
  6cc5f8:	48 89 7d d0          	mov    QWORD PTR [rbp-0x30],rdi
  6cc5fc:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  6cc600:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6cc604:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6cc608:	eb 2b                	jmp    6cc635
  6cc60a:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6cc60e:	48 89 c7             	mov    rdi,rax
  6cc611:	e8 20 f2 e2 ff       	call   4fb836
  6cc616:	8b 10                	mov    edx,DWORD PTR [rax]
  6cc618:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6cc61c:	88 1c 24             	mov    BYTE PTR [rsp],bl
  6cc61f:	89 d6                	mov    esi,edx
  6cc621:	48 89 c7             	mov    rdi,rax
  6cc624:	e8 bc 0a 00 00       	call   6cd0e5
  6cc629:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6cc62d:	48 89 c7             	mov    rdi,rax
  6cc630:	e8 bb f9 e2 ff       	call   4fbff0
  6cc635:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  6cc639:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6cc63d:	48 89 d6             	mov    rsi,rdx
  6cc640:	48 89 c7             	mov    rdi,rax
  6cc643:	e8 05 8d e2 ff       	call   4f534d
  6cc648:	84 c0                	test   al,al
  6cc64a:	75 be                	jne    6cc60a
  6cc64c:	48 83 c4 48          	add    rsp,0x48
  6cc650:	5b                   	pop    rbx
  6cc651:	c9                   	leave
  6cc652:	c3                   	ret
