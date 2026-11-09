  b36616:	55                   	push   rbp
  b36617:	48 89 e5             	mov    rbp,rsp
  b3661a:	48 83 ec 40          	sub    rsp,0x40
  b3661e:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  b36622:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  b36625:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  b36628:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  b3662c:	48 89 c7             	mov    rdi,rax
  b3662f:	e8 66 61 00 00       	call   b3c79a
  b36634:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  b36638:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  b3663c:	48 8d 55 c4          	lea    rdx,[rbp-0x3c]
  b36640:	48 89 d6             	mov    rsi,rdx
  b36643:	48 89 c7             	mov    rdi,rax
  b36646:	e8 29 61 00 00       	call   b3c774
  b3664b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  b3664f:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  b36653:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  b36657:	48 89 d6             	mov    rsi,rdx
  b3665a:	48 89 c7             	mov    rdi,rax
  b3665d:	e8 52 fa ff ff       	call   b360b4
  b36662:	84 c0                	test   al,al
  b36664:	0f 85 a2 00 00 00    	jne    b3670c
  b3666a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  b3666e:	48 8d 55 c4          	lea    rdx,[rbp-0x3c]
  b36672:	48 89 d6             	mov    rsi,rdx
  b36675:	48 89 c7             	mov    rdi,rax
  b36678:	e8 d7 5f 00 00       	call   b3c654
  b3667d:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  b36681:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  b36685:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  b36688:	85 c0                	test   eax,eax
  b3668a:	7e 60                	jle    b366ec
  b3668c:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  b36693:	eb 4c                	jmp    b366e1
  b36695:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  b36698:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  b3669c:	48 63 d2             	movsxd rdx,edx
  b3669f:	8b 04 d0             	mov    eax,DWORD PTR [rax+rdx*8]
  b366a2:	3b 45 c0             	cmp    eax,DWORD PTR [rbp-0x40]
  b366a5:	75 36                	jne    b366dd
  b366a7:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  b366aa:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  b366ae:	48 63 d2             	movsxd rdx,edx
  b366b1:	c7 44 d0 04 00 00 00 	mov    DWORD PTR [rax+rdx*8+0x4],0x0
  b366b8:	00
  b366b9:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  b366bc:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  b366c0:	48 63 d2             	movsxd rdx,edx
  b366c3:	c7 04 d0 00 00 00 00 	mov    DWORD PTR [rax+rdx*8],0x0
  b366ca:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  b366ce:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  b366d1:	8d 50 ff             	lea    edx,[rax-0x1]
  b366d4:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  b366d8:	89 50 20             	mov    DWORD PTR [rax+0x20],edx
  b366db:	eb 0f                	jmp    b366ec
  b366dd:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  b366e1:	83 7d fc 03          	cmp    DWORD PTR [rbp-0x4],0x3
  b366e5:	0f 9e c0             	setle  al
  b366e8:	84 c0                	test   al,al
  b366ea:	75 a9                	jne    b36695
  b366ec:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  b366f0:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  b366f3:	85 c0                	test   eax,eax
  b366f5:	75 16                	jne    b3670d
  b366f7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  b366fb:	48 8d 55 c4          	lea    rdx,[rbp-0x3c]
  b366ff:	48 89 d6             	mov    rsi,rdx
  b36702:	48 89 c7             	mov    rdi,rax
  b36705:	e8 22 f4 ff ff       	call   b35b2c
  b3670a:	eb 01                	jmp    b3670d
  b3670c:	90                   	nop
  b3670d:	c9                   	leave
  b3670e:	c3                   	ret
