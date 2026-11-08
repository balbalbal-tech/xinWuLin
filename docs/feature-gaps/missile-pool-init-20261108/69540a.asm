Static verified ELF disassembly; nearest-symbol annotations removed.

  69540a:	55                   	push   rbp
  69540b:	48 89 e5             	mov    rbp,rsp
  69540e:	48 83 ec 20          	sub    rsp,0x20
  695412:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  695416:	48 8b 05 33 5e 7f 01 	mov    rax,QWORD PTR [rip+0x17f5e33]        # 1e8b250
  69541d:	8b 50 14             	mov    edx,DWORD PTR [rax+0x14]
  695420:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  695424:	89 d6                	mov    esi,edx
  695426:	48 89 c7             	mov    rdi,rax
  695429:	e8 94 bb 8c 00       	call   f60fc2
  69542e:	48 8b 05 1b 5e 7f 01 	mov    rax,QWORD PTR [rip+0x17f5e1b]        # 1e8b250
  695435:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  695438:	83 e8 01             	sub    eax,0x1
  69543b:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  69543e:	eb 2d                	jmp    69546d
  695440:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  695444:	48 8b 48 78          	mov    rcx,QWORD PTR [rax+0x78]
  695448:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  69544b:	48 63 d0             	movsxd rdx,eax
  69544e:	48 89 d0             	mov    rax,rdx
  695451:	48 c1 e0 03          	shl    rax,0x3
  695455:	48 01 d0             	add    rax,rdx
  695458:	48 c1 e0 05          	shl    rax,0x5
  69545c:	48 8d 14 01          	lea    rdx,[rcx+rax*1]
  695460:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  695463:	89 82 10 01 00 00    	mov    DWORD PTR [rdx+0x110],eax
  695469:	83 6d fc 01          	sub    DWORD PTR [rbp-0x4],0x1
  69546d:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  695471:	0f 9f c0             	setg   al
  695474:	84 c0                	test   al,al
  695476:	75 c8                	jne    695440
  695478:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69547c:	48 83 c0 10          	add    rax,0x10
  695480:	48 89 c7             	mov    rdi,rax
  695483:	e8 9a fa e3 ff       	call   4d4f22
  695488:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69548c:	48 83 c0 40          	add    rax,0x40
  695490:	48 89 c7             	mov    rdi,rax
  695493:	e8 7c 66 00 00       	call   69bb14
  695498:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69549c:	c7 40 70 01 00 00 00 	mov    DWORD PTR [rax+0x70],0x1
  6954a3:	c9                   	leave
  6954a4:	c3                   	ret
