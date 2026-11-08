  5a94c2:	55                   	push   rbp
  5a94c3:	48 89 e5             	mov    rbp,rsp
  5a94c6:	53                   	push   rbx
  5a94c7:	48 83 ec 18          	sub    rsp,0x18
  5a94cb:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5a94cf:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a94d3:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5a94da:	98                   	cwde
  5a94db:	83 c0 01             	add    eax,0x1
  5a94de:	83 f8 63             	cmp    eax,0x63
  5a94e1:	7e 0a                	jle    5a94ed
  5a94e3:	b8 00 00 00 00       	mov    eax,0x0
  5a94e8:	e9 e3 00 00 00       	jmp    5a95d0
  5a94ed:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a94f1:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5a94f8:	8d 50 01             	lea    edx,[rax+0x1]
  5a94fb:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a94ff:	66 89 90 d6 00 00 00 	mov    WORD PTR [rax+0xd6],dx
  5a9506:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a950a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5a9510:	48 89 c7             	mov    rdi,rax
  5a9513:	e8 5e 44 06 00       	call   60d976
  5a9518:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a951c:	48 89 c7             	mov    rdi,rax
  5a951f:	e8 5a a5 01 00       	call   5c3a7e
  5a9524:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a9528:	48 05 c0 01 00 00    	add    rax,0x1c0
  5a952e:	48 89 c7             	mov    rdi,rax
  5a9531:	e8 e6 dd 05 00       	call   60731c
  5a9536:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a953a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5a9540:	48 89 c7             	mov    rdi,rax
  5a9543:	e8 66 46 06 00       	call   60dbae
  5a9548:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a954c:	48 89 c6             	mov    rsi,rax
  5a954f:	48 8b 05 92 34 8e 01 	mov    rax,QWORD PTR [rip+0x18e3492]        # 1e8c9e8
  5a9556:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5a955a:	e8 71 9d 16 00       	call   7132d0
  5a955f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a9563:	48 05 c0 01 00 00    	add    rax,0x1c0
  5a9569:	be 01 00 00 00       	mov    esi,0x1
  5a956e:	48 89 c7             	mov    rdi,rax
  5a9571:	e8 c4 b2 f2 ff       	call   4d483a
  5a9576:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  5a957a:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5a9581:	b9 00 00 00 00       	mov    ecx,0x0
  5a9586:	89 c2                	mov    edx,eax
  5a9588:	be 02 00 00 00       	mov    esi,0x2
  5a958d:	48 89 df             	mov    rdi,rbx
  5a9590:	e8 4b 16 06 00       	call   60abe0
  5a9595:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a9599:	48 05 c0 01 00 00    	add    rax,0x1c0
  5a959f:	be 0e 00 00 00       	mov    esi,0xe
  5a95a4:	48 89 c7             	mov    rdi,rax
  5a95a7:	e8 8e b2 f2 ff       	call   4d483a
  5a95ac:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  5a95b0:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5a95b7:	b9 00 00 00 00       	mov    ecx,0x0
  5a95bc:	89 c2                	mov    edx,eax
  5a95be:	be 0f 00 00 00       	mov    esi,0xf
  5a95c3:	48 89 df             	mov    rdi,rbx
  5a95c6:	e8 15 16 06 00       	call   60abe0
  5a95cb:	b8 01 00 00 00       	mov    eax,0x1
  5a95d0:	48 83 c4 18          	add    rsp,0x18
  5a95d4:	5b                   	pop    rbx
  5a95d5:	c9                   	leave
  5a95d6:	c3                   	ret
