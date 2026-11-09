  785470:	55                   	push   rbp
  785471:	48 89 e5             	mov    rbp,rsp
  785474:	48 83 ec 20          	sub    rsp,0x20
  785478:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  78547c:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  785480:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  785484:	48 89 c7             	mov    rdi,rax
  785487:	e8 b2 0d 00 00       	call   78623e
  78548c:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  78548f:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  785494:	74 31                	je     7854c7
  785496:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  78549a:	74 20                	je     7854bc
  78549c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  7854a0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  7854a3:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  7854a6:	48 63 d2             	movsxd rdx,edx
  7854a9:	48 c1 e2 03          	shl    rdx,0x3
  7854ad:	48 01 d0             	add    rax,rdx
  7854b0:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  7854b3:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  7854b7:	48 89 10             	mov    QWORD PTR [rax],rdx
  7854ba:	eb 0b                	jmp    7854c7
  7854bc:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  7854c0:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  7854c7:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  7854ca:	c9                   	leave
  7854cb:	c3                   	ret
