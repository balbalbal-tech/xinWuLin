  729546:	55                   	push   rbp
  729547:	48 89 e5             	mov    rbp,rsp
  72954a:	48 83 ec 50          	sub    rsp,0x50
  72954e:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  729552:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  729555:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  729559:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  72955c:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  72955f:	c1 e8 10             	shr    eax,0x10
  729562:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  729565:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  729568:	85 c0                	test   eax,eax
  72956a:	78 1f                	js     72958b
  72956c:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  72956f:	85 c0                	test   eax,eax
  729571:	7e 1f                	jle    729592
  729573:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  729576:	89 c6                	mov    esi,eax
  729578:	48 8b 05 a1 43 76 01 	mov    rax,QWORD PTR [rip+0x17643a1]        # 1e8d920
  72957f:	48 89 c7             	mov    rdi,rax
  729582:	e8 c9 dc ea ff       	call   5d7250
  729587:	85 c0                	test   eax,eax
  729589:	79 07                	jns    729592
  72958b:	b8 01 00 00 00       	mov    eax,0x1
  729590:	eb 05                	jmp    729597
  729592:	b8 00 00 00 00       	mov    eax,0x0
  729597:	84 c0                	test   al,al
  729599:	0f 85 a2 00 00 00    	jne    729641
  72959f:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  7295a2:	25 ff ff 00 00       	and    eax,0xffff
  7295a7:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  7295aa:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  7295ae:	74 6e                	je     72961e
  7295b0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7295b4:	48 05 20 0a 00 00    	add    rax,0xa20
  7295ba:	48 89 c7             	mov    rdi,rax
  7295bd:	e8 bc a2 dc ff       	call   4f387e
  7295c2:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  7295c6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7295ca:	48 8d 90 20 0a 00 00 	lea    rdx,[rax+0xa20]
  7295d1:	48 8d 45 dc          	lea    rax,[rbp-0x24]
  7295d5:	48 89 c6             	mov    rsi,rax
  7295d8:	48 89 d7             	mov    rdi,rdx
  7295db:	e8 78 a2 dc ff       	call   4f3858
  7295e0:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  7295e4:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  7295e8:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  7295ec:	48 89 d6             	mov    rsi,rdx
  7295ef:	48 89 c7             	mov    rdi,rax
  7295f2:	e8 c7 19 e2 ff       	call   54afbe
  7295f7:	84 c0                	test   al,al
  7295f9:	74 47                	je     729642
  7295fb:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7295ff:	48 8d 90 20 0a 00 00 	lea    rdx,[rax+0xa20]
  729606:	48 8d 45 dc          	lea    rax,[rbp-0x24]
  72960a:	48 89 c6             	mov    rsi,rax
  72960d:	48 89 d7             	mov    rdi,rdx
  729610:	e8 5b a1 dc ff       	call   4f3770
  729615:	8b 10                	mov    edx,DWORD PTR [rax]
  729617:	2b 55 fc             	sub    edx,DWORD PTR [rbp-0x4]
  72961a:	89 10                	mov    DWORD PTR [rax],edx
  72961c:	eb 24                	jmp    729642
  72961e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  729622:	48 8d 90 20 0a 00 00 	lea    rdx,[rax+0xa20]
  729629:	48 8d 45 dc          	lea    rax,[rbp-0x24]
  72962d:	48 89 c6             	mov    rsi,rax
  729630:	48 89 d7             	mov    rdi,rdx
  729633:	e8 38 a1 dc ff       	call   4f3770
  729638:	8b 10                	mov    edx,DWORD PTR [rax]
  72963a:	03 55 fc             	add    edx,DWORD PTR [rbp-0x4]
  72963d:	89 10                	mov    DWORD PTR [rax],edx
  72963f:	eb 01                	jmp    729642
  729641:	90                   	nop
  729642:	c9                   	leave
  729643:	c3                   	ret
