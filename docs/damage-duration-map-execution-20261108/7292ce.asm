  7292ce:	55                   	push   rbp
  7292cf:	48 89 e5             	mov    rbp,rsp
  7292d2:	48 83 ec 30          	sub    rsp,0x30
  7292d6:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  7292da:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  7292dd:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  7292e1:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  7292e4:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  7292e7:	c1 e8 10             	shr    eax,0x10
  7292ea:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  7292ed:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  7292f0:	89 c6                	mov    esi,eax
  7292f2:	48 8b 05 27 46 76 01 	mov    rax,QWORD PTR [rip+0x1764627]        # 1e8d920
  7292f9:	48 89 c7             	mov    rdi,rax
  7292fc:	e8 0d e1 ea ff       	call   5d740e
  729301:	85 c0                	test   eax,eax
  729303:	0f 94 c0             	sete   al
  729306:	84 c0                	test   al,al
  729308:	75 57                	jne    729361
  72930a:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  72930d:	25 ff ff 00 00       	and    eax,0xffff
  729312:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  729315:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  729319:	74 23                	je     72933e
  72931b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72931f:	48 8d 90 90 09 00 00 	lea    rdx,[rax+0x990]
  729326:	48 8d 45 f8          	lea    rax,[rbp-0x8]
  72932a:	48 89 c6             	mov    rsi,rax
  72932d:	48 89 d7             	mov    rdi,rdx
  729330:	e8 3b a4 dc ff       	call   4f3770
  729335:	8b 10                	mov    edx,DWORD PTR [rax]
  729337:	2b 55 fc             	sub    edx,DWORD PTR [rbp-0x4]
  72933a:	89 10                	mov    DWORD PTR [rax],edx
  72933c:	eb 24                	jmp    729362
  72933e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  729342:	48 8d 90 90 09 00 00 	lea    rdx,[rax+0x990]
  729349:	48 8d 45 f8          	lea    rax,[rbp-0x8]
  72934d:	48 89 c6             	mov    rsi,rax
  729350:	48 89 d7             	mov    rdi,rdx
  729353:	e8 18 a4 dc ff       	call   4f3770
  729358:	8b 10                	mov    edx,DWORD PTR [rax]
  72935a:	03 55 fc             	add    edx,DWORD PTR [rbp-0x4]
  72935d:	89 10                	mov    DWORD PTR [rax],edx
  72935f:	eb 01                	jmp    729362
  729361:	90                   	nop
  729362:	c9                   	leave
  729363:	c3                   	ret
