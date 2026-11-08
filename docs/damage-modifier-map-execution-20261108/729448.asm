  729448:	55                   	push   rbp
  729449:	48 89 e5             	mov    rbp,rsp
  72944c:	48 83 ec 50          	sub    rsp,0x50
  729450:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  729454:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  729457:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  72945b:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  72945e:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  729461:	c1 e8 10             	shr    eax,0x10
  729464:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  729467:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  72946a:	85 c0                	test   eax,eax
  72946c:	78 1f                	js     72948d
  72946e:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  729471:	85 c0                	test   eax,eax
  729473:	7e 1f                	jle    729494
  729475:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  729478:	89 c6                	mov    esi,eax
  72947a:	48 8b 05 9f 44 76 01 	mov    rax,QWORD PTR [rip+0x176449f]        # 1e8d920
  729481:	48 89 c7             	mov    rdi,rax
  729484:	e8 c7 dd ea ff       	call   5d7250
  729489:	85 c0                	test   eax,eax
  72948b:	79 07                	jns    729494
  72948d:	b8 01 00 00 00       	mov    eax,0x1
  729492:	eb 05                	jmp    729499
  729494:	b8 00 00 00 00       	mov    eax,0x0
  729499:	84 c0                	test   al,al
  72949b:	0f 85 a2 00 00 00    	jne    729543
  7294a1:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  7294a4:	25 ff ff 00 00       	and    eax,0xffff
  7294a9:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  7294ac:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  7294b0:	74 6e                	je     729520
  7294b2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7294b6:	48 05 f0 09 00 00    	add    rax,0x9f0
  7294bc:	48 89 c7             	mov    rdi,rax
  7294bf:	e8 ba a3 dc ff       	call   4f387e
  7294c4:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  7294c8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7294cc:	48 8d 90 f0 09 00 00 	lea    rdx,[rax+0x9f0]
  7294d3:	48 8d 45 dc          	lea    rax,[rbp-0x24]
  7294d7:	48 89 c6             	mov    rsi,rax
  7294da:	48 89 d7             	mov    rdi,rdx
  7294dd:	e8 76 a3 dc ff       	call   4f3858
  7294e2:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  7294e6:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  7294ea:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  7294ee:	48 89 d6             	mov    rsi,rdx
  7294f1:	48 89 c7             	mov    rdi,rax
  7294f4:	e8 c5 1a e2 ff       	call   54afbe
  7294f9:	84 c0                	test   al,al
  7294fb:	74 47                	je     729544
  7294fd:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  729501:	48 8d 90 f0 09 00 00 	lea    rdx,[rax+0x9f0]
  729508:	48 8d 45 dc          	lea    rax,[rbp-0x24]
  72950c:	48 89 c6             	mov    rsi,rax
  72950f:	48 89 d7             	mov    rdi,rdx
  729512:	e8 59 a2 dc ff       	call   4f3770
  729517:	8b 10                	mov    edx,DWORD PTR [rax]
  729519:	2b 55 fc             	sub    edx,DWORD PTR [rbp-0x4]
  72951c:	89 10                	mov    DWORD PTR [rax],edx
  72951e:	eb 24                	jmp    729544
  729520:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  729524:	48 8d 90 f0 09 00 00 	lea    rdx,[rax+0x9f0]
  72952b:	48 8d 45 dc          	lea    rax,[rbp-0x24]
  72952f:	48 89 c6             	mov    rsi,rax
  729532:	48 89 d7             	mov    rdi,rdx
  729535:	e8 36 a2 dc ff       	call   4f3770
  72953a:	8b 10                	mov    edx,DWORD PTR [rax]
  72953c:	03 55 fc             	add    edx,DWORD PTR [rbp-0x4]
  72953f:	89 10                	mov    DWORD PTR [rax],edx
  729541:	eb 01                	jmp    729544
  729543:	90                   	nop
  729544:	c9                   	leave
  729545:	c3                   	ret
