  785520:	55                   	push   rbp
  785521:	48 89 e5             	mov    rbp,rsp
  785524:	48 83 ec 30          	sub    rsp,0x30
  785528:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  78552c:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  78552f:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  785533:	0f 8e c9 00 00 00    	jle    785602
  785539:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  78553d:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  785540:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  785543:	0f 8e b9 00 00 00    	jle    785602
  785549:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  78554d:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  785550:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  785553:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  785556:	89 c2                	mov    edx,eax
  785558:	c1 fa 1f             	sar    edx,0x1f
  78555b:	f7 7d dc             	idiv   DWORD PTR [rbp-0x24]
  78555e:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  785561:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  785565:	8b 48 0c             	mov    ecx,DWORD PTR [rax+0xc]
  785568:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  78556b:	89 c2                	mov    edx,eax
  78556d:	c1 fa 1f             	sar    edx,0x1f
  785570:	f7 f9                	idiv   ecx
  785572:	89 55 fc             	mov    DWORD PTR [rbp-0x4],edx
  785575:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  785579:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  78557d:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  785580:	48 63 d2             	movsxd rdx,edx
  785583:	48 c1 e2 04          	shl    rdx,0x4
  785587:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  78558b:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  78558e:	89 c6                	mov    esi,eax
  785590:	48 89 d7             	mov    rdi,rdx
  785593:	e8 96 bd 7d 00       	call   f6132e
  785598:	85 c0                	test   eax,eax
  78559a:	0f 95 c0             	setne  al
  78559d:	84 c0                	test   al,al
  78559f:	74 61                	je     785602
  7855a1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  7855a5:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  7855a9:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  7855ac:	48 63 d2             	movsxd rdx,edx
  7855af:	48 c1 e2 04          	shl    rdx,0x4
  7855b3:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  7855b7:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  7855ba:	89 c6                	mov    esi,eax
  7855bc:	48 89 d7             	mov    rdi,rdx
  7855bf:	e8 ca ba 7d 00       	call   f6108e
  7855c4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  7855c8:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  7855cc:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  7855cf:	48 63 d2             	movsxd rdx,edx
  7855d2:	48 c1 e2 04          	shl    rdx,0x4
  7855d6:	48 01 d0             	add    rax,rdx
  7855d9:	48 89 c7             	mov    rdi,rax
  7855dc:	e8 53 d1 d1 ff       	call   4a2734
  7855e1:	85 c0                	test   eax,eax
  7855e3:	0f 94 c0             	sete   al
  7855e6:	84 c0                	test   al,al
  7855e8:	74 11                	je     7855fb
  7855ea:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  7855ee:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  7855f1:	8d 50 01             	lea    edx,[rax+0x1]
  7855f4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  7855f8:	89 50 14             	mov    DWORD PTR [rax+0x14],edx
  7855fb:	b8 01 00 00 00       	mov    eax,0x1
  785600:	eb 05                	jmp    785607
  785602:	b8 00 00 00 00       	mov    eax,0x0
  785607:	c9                   	leave
  785608:	c3                   	ret
