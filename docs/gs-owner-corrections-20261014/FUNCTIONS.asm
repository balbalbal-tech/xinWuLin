# FUNCTION 0x6483e4 0x64844a
  6483e4:	55                   	push   rbp
  6483e5:	48 89 e5             	mov    rbp,rsp
  6483e8:	48 83 ec 10          	sub    rsp,0x10
  6483ec:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6483f0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6483f4:	ba d0 0a 00 00       	mov    edx,0xad0
  6483f9:	be 00 00 00 00       	mov    esi,0x0
  6483fe:	48 89 c7             	mov    rdi,rax
  648401:	e8 62 2e e0 ff       	call   44b268
  648406:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  64840a:	48 8b 15 97 48 84 01 	mov    rdx,QWORD PTR [rip+0x1844897]        # 1e8cca8
  648411:	48 89 90 50 02 00 00 	mov    QWORD PTR [rax+0x250],rdx
  648418:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  64841c:	48 c7 80 58 02 00 00 	mov    QWORD PTR [rax+0x258],0x0
  648423:	00 00 00 00 
  648427:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  64842b:	48 8b 15 06 1f 84 01 	mov    rdx,QWORD PTR [rip+0x1841f06]        # 1e8a338
  648432:	48 89 90 d0 06 00 00 	mov    QWORD PTR [rax+0x6d0],rdx
  648439:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  64843d:	48 c7 80 d8 06 00 00 	mov    QWORD PTR [rax+0x6d8],0x0
  648444:	00 00 00 00 
  648448:	c9                   	leave
  648449:	c3                   	ret
# FUNCTION 0x64844a 0x64863a
  64844a:	55                   	push   rbp
  64844b:	48 89 e5             	mov    rbp,rsp
  64844e:	53                   	push   rbx
  64844f:	48 83 ec 58          	sub    rsp,0x58
  648453:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  648457:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  64845b:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  64845f:	89 4d a4             	mov    DWORD PTR [rbp-0x5c],ecx
  648462:	44 89 45 a0          	mov    DWORD PTR [rbp-0x60],r8d
  648466:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  64846b:	0f 84 b8 01 00 00    	je     648629
  648471:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  648476:	0f 84 b0 01 00 00    	je     64862c
  64847c:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  648483:	00 
  648484:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  648488:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64848b:	48 83 c0 10          	add    rax,0x10
  64848f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  648492:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  648496:	48 89 d7             	mov    rdi,rdx
  648499:	ff d0                	call   rax
  64849b:	85 c0                	test   eax,eax
  64849d:	0f 95 c0             	setne  al
  6484a0:	84 c0                	test   al,al
  6484a2:	74 1e                	je     6484c2
  6484a4:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6484a8:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6484ac:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6484b0:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  6484b3:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  6484b6:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6484ba:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  6484bd:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  6484c0:	eb 5e                	jmp    648520
  6484c2:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6484c6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6484c9:	48 83 c0 08          	add    rax,0x8
  6484cd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6484d0:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6484d4:	48 89 d7             	mov    rdi,rdx
  6484d7:	ff d0                	call   rax
  6484d9:	85 c0                	test   eax,eax
  6484db:	0f 95 c0             	setne  al
  6484de:	84 c0                	test   al,al
  6484e0:	0f 84 49 01 00 00    	je     64862f
  6484e6:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6484ea:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  6484f0:	48 8b 05 d1 5f 84 01 	mov    rax,QWORD PTR [rip+0x1845fd1]        # 1e8e4c8
  6484f7:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6484fe:	89 d6                	mov    esi,edx
  648500:	48 89 c7             	mov    rdi,rax
  648503:	e8 26 2f e7 ff       	call   4bb42e
  648508:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  64850c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  648510:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  648513:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  648516:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  64851a:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  64851d:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  648520:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  648524:	0f 88 08 01 00 00    	js     648632
  64852a:	48 8b 05 37 5a 84 01 	mov    rax,QWORD PTR [rip+0x1845a37]        # 1e8df68
  648531:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  648534:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  648537:	48 98                	cdqe
  648539:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  648540:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  648544:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  648548:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  64854b:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  64854e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  648552:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  648556:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  648559:	48 98                	cdqe
  64855b:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  648562:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  648566:	48 8b 75 d0          	mov    rsi,QWORD PTR [rbp-0x30]
  64856a:	48 8d 4d cc          	lea    rcx,[rbp-0x34]
  64856e:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  648571:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  648575:	49 89 f0             	mov    r8,rsi
  648578:	48 89 c6             	mov    rsi,rax
  64857b:	48 89 df             	mov    rdi,rbx
  64857e:	e8 f5 8e 08 00       	call   6d1478
  648583:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  64858a:	e9 89 00 00 00       	jmp    648618
  64858f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  648593:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  648597:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  64859a:	48 98                	cdqe
  64859c:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6485a3:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6485a7:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6485aa:	48 63 d2             	movsxd rdx,edx
  6485ad:	48 83 c2 48          	add    rdx,0x48
  6485b1:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6485b5:	85 c0                	test   eax,eax
  6485b7:	78 5a                	js     648613
  6485b9:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6485bd:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6485c1:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6485c5:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  6485c9:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6485cc:	48 98                	cdqe
  6485ce:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6485d5:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6485d9:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  6485dc:	48 63 c9             	movsxd rcx,ecx
  6485df:	48 83 c1 48          	add    rcx,0x48
  6485e3:	8b 44 88 08          	mov    eax,DWORD PTR [rax+rcx*4+0x8]
  6485e7:	48 98                	cdqe
  6485e9:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6485f0:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  6485f4:	48 8b 75 d0          	mov    rsi,QWORD PTR [rbp-0x30]
  6485f8:	48 8d 4d cc          	lea    rcx,[rbp-0x34]
  6485fc:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  6485ff:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  648603:	49 89 f0             	mov    r8,rsi
  648606:	48 89 c6             	mov    rsi,rax
  648609:	48 89 df             	mov    rdi,rbx
  64860c:	e8 67 8e 08 00       	call   6d1478
  648611:	eb 01                	jmp    648614
  648613:	90                   	nop
  648614:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  648618:	83 7d ec 07          	cmp    DWORD PTR [rbp-0x14],0x7
  64861c:	0f 9e c0             	setle  al
  64861f:	84 c0                	test   al,al
  648621:	0f 85 68 ff ff ff    	jne    64858f
  648627:	eb 0a                	jmp    648633
  648629:	90                   	nop
  64862a:	eb 07                	jmp    648633
  64862c:	90                   	nop
  64862d:	eb 04                	jmp    648633
  64862f:	90                   	nop
  648630:	eb 01                	jmp    648633
  648632:	90                   	nop
  648633:	48 83 c4 58          	add    rsp,0x58
  648637:	5b                   	pop    rbx
  648638:	c9                   	leave
  648639:	c3                   	ret
# FUNCTION 0x64935a 0x6494af
  64935a:	55                   	push   rbp
  64935b:	48 89 e5             	mov    rbp,rsp
  64935e:	53                   	push   rbx
  64935f:	48 83 ec 58          	sub    rsp,0x58
  649363:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  649367:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  64936b:	89 d0                	mov    eax,edx
  64936d:	89 4d a8             	mov    DWORD PTR [rbp-0x58],ecx
  649370:	44 89 45 a4          	mov    DWORD PTR [rbp-0x5c],r8d
  649374:	44 89 4d a0          	mov    DWORD PTR [rbp-0x60],r9d
  649378:	88 45 ac             	mov    BYTE PTR [rbp-0x54],al
  64937b:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64937f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  649382:	48 83 c0 10          	add    rax,0x10
  649386:	48 8b 00             	mov    rax,QWORD PTR [rax]
  649389:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  64938d:	48 89 d7             	mov    rdi,rdx
  649390:	ff d0                	call   rax
  649392:	85 c0                	test   eax,eax
  649394:	0f 95 c0             	setne  al
  649397:	84 c0                	test   al,al
  649399:	74 0a                	je     6493a5
  64939b:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64939f:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6493a3:	eb 4a                	jmp    6493ef
  6493a5:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6493a9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6493ac:	48 83 c0 08          	add    rax,0x8
  6493b0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6493b3:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6493b7:	48 89 d7             	mov    rdi,rdx
  6493ba:	ff d0                	call   rax
  6493bc:	85 c0                	test   eax,eax
  6493be:	0f 95 c0             	setne  al
  6493c1:	84 c0                	test   al,al
  6493c3:	0f 84 de 00 00 00    	je     6494a7
  6493c9:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6493cd:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  6493d3:	48 8b 05 ee 50 84 01 	mov    rax,QWORD PTR [rip+0x18450ee]        # 1e8e4c8
  6493da:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6493e1:	89 d6                	mov    esi,edx
  6493e3:	48 89 c7             	mov    rdi,rax
  6493e6:	e8 43 20 e7 ff       	call   4bb42e
  6493eb:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6493ef:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6493f3:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6493f7:	80 7d ac 03          	cmp    BYTE PTR [rbp-0x54],0x3
  6493fb:	74 06                	je     649403
  6493fd:	80 7d ac 19          	cmp    BYTE PTR [rbp-0x54],0x19
  649401:	75 0d                	jne    649410
  649403:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649407:	c7 40 01 1e 00 00 00 	mov    DWORD PTR [rax+0x1],0x1e
  64940e:	eb 0b                	jmp    64941b
  649410:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649414:	c7 40 01 16 00 00 00 	mov    DWORD PTR [rax+0x1],0x16
  64941b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64941f:	c6 00 26             	mov    BYTE PTR [rax],0x26
  649422:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  649426:	48 89 c7             	mov    rdi,rax
  649429:	e8 9c 0a e7 ff       	call   4b9eca
  64942e:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  649432:	89 42 05             	mov    DWORD PTR [rdx+0x5],eax
  649435:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649439:	0f b6 55 ac          	movzx  edx,BYTE PTR [rbp-0x54]
  64943d:	88 50 09             	mov    BYTE PTR [rax+0x9],dl
  649440:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649444:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  649447:	89 50 0a             	mov    DWORD PTR [rax+0xa],edx
  64944a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64944e:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  649451:	89 50 0e             	mov    DWORD PTR [rax+0xe],edx
  649454:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649458:	8b 55 a0             	mov    edx,DWORD PTR [rbp-0x60]
  64945b:	89 50 12             	mov    DWORD PTR [rax+0x12],edx
  64945e:	80 7d ac 03          	cmp    BYTE PTR [rbp-0x54],0x3
  649462:	74 06                	je     64946a
  649464:	80 7d ac 19          	cmp    BYTE PTR [rbp-0x54],0x19
  649468:	75 14                	jne    64947e
  64946a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64946e:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  649471:	89 50 17             	mov    DWORD PTR [rax+0x17],edx
  649474:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649478:	8b 55 18             	mov    edx,DWORD PTR [rbp+0x18]
  64947b:	89 50 1b             	mov    DWORD PTR [rax+0x1b],edx
  64947e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649482:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  649485:	8d 48 01             	lea    ecx,[rax+0x1]
  649488:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  64948c:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  649490:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  649494:	41 b8 64 00 00 00    	mov    r8d,0x64
  64949a:	48 89 de             	mov    rsi,rbx
  64949d:	48 89 c7             	mov    rdi,rax
  6494a0:	e8 a5 ef ff ff       	call   64844a
  6494a5:	eb 01                	jmp    6494a8
  6494a7:	90                   	nop
  6494a8:	48 83 c4 58          	add    rsp,0x58
  6494ac:	5b                   	pop    rbx
  6494ad:	c9                   	leave
  6494ae:	c3                   	ret
# FUNCTION 0x6494b0 0x64959f
  6494b0:	55                   	push   rbp
  6494b1:	48 89 e5             	mov    rbp,rsp
  6494b4:	53                   	push   rbx
  6494b5:	48 83 ec 48          	sub    rsp,0x48
  6494b9:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  6494bd:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  6494c1:	89 d0                	mov    eax,edx
  6494c3:	89 4d b8             	mov    DWORD PTR [rbp-0x48],ecx
  6494c6:	44 89 45 b4          	mov    DWORD PTR [rbp-0x4c],r8d
  6494ca:	44 89 4d b0          	mov    DWORD PTR [rbp-0x50],r9d
  6494ce:	88 45 bc             	mov    BYTE PTR [rbp-0x44],al
  6494d1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6494d5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6494d8:	48 83 c0 10          	add    rax,0x10
  6494dc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6494df:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  6494e3:	48 89 d7             	mov    rdi,rdx
  6494e6:	ff d0                	call   rax
  6494e8:	85 c0                	test   eax,eax
  6494ea:	0f 95 c0             	setne  al
  6494ed:	84 c0                	test   al,al
  6494ef:	74 0a                	je     6494fb
  6494f1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6494f5:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6494f9:	eb 46                	jmp    649541
  6494fb:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6494ff:	48 8b 00             	mov    rax,QWORD PTR [rax]
  649502:	48 83 c0 08          	add    rax,0x8
  649506:	48 8b 00             	mov    rax,QWORD PTR [rax]
  649509:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  64950d:	48 89 d7             	mov    rdi,rdx
  649510:	ff d0                	call   rax
  649512:	85 c0                	test   eax,eax
  649514:	0f 95 c0             	setne  al
  649517:	84 c0                	test   al,al
  649519:	74 7c                	je     649597
  64951b:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64951f:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  649525:	48 8b 05 9c 4f 84 01 	mov    rax,QWORD PTR [rip+0x1844f9c]        # 1e8e4c8
  64952c:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  649533:	89 d6                	mov    esi,edx
  649535:	48 89 c7             	mov    rdi,rax
  649538:	e8 f1 1e e7 ff       	call   4bb42e
  64953d:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  649541:	c6 45 d0 27          	mov    BYTE PTR [rbp-0x30],0x27
  649545:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649549:	48 89 c7             	mov    rdi,rax
  64954c:	e8 79 09 e7 ff       	call   4b9eca
  649551:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  649554:	8b 45 10             	mov    eax,DWORD PTR [rbp+0x10]
  649557:	88 45 e6             	mov    BYTE PTR [rbp-0x1a],al
  64955a:	0f b6 45 bc          	movzx  eax,BYTE PTR [rbp-0x44]
  64955e:	88 45 d9             	mov    BYTE PTR [rbp-0x27],al
  649561:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  649564:	89 45 da             	mov    DWORD PTR [rbp-0x26],eax
  649567:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  64956a:	89 45 de             	mov    DWORD PTR [rbp-0x22],eax
  64956d:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  649570:	89 45 e2             	mov    DWORD PTR [rbp-0x1e],eax
  649573:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  649577:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  64957b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  64957f:	41 b8 64 00 00 00    	mov    r8d,0x64
  649585:	b9 17 00 00 00       	mov    ecx,0x17
  64958a:	48 89 de             	mov    rsi,rbx
  64958d:	48 89 c7             	mov    rdi,rax
  649590:	e8 b5 ee ff ff       	call   64844a
  649595:	eb 01                	jmp    649598
  649597:	90                   	nop
  649598:	48 83 c4 48          	add    rsp,0x48
  64959c:	5b                   	pop    rbx
  64959d:	c9                   	leave
  64959e:	c3                   	ret
# FUNCTION 0x650380 0x650457
  650380:	55                   	push   rbp
  650381:	48 89 e5             	mov    rbp,rsp
  650384:	53                   	push   rbx
  650385:	48 83 ec 38          	sub    rsp,0x38
  650389:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  65038d:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  650390:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  650394:	48 89 4d d0          	mov    QWORD PTR [rbp-0x30],rcx
  650398:	4c 89 45 c8          	mov    QWORD PTR [rbp-0x38],r8
  65039c:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  65039f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6503a3:	48 63 d2             	movsxd rdx,edx
  6503a6:	48 c1 e2 04          	shl    rdx,0x4
  6503aa:	48 8b 04 02          	mov    rax,QWORD PTR [rdx+rax*1]
  6503ae:	48 85 c0             	test   rax,rax
  6503b1:	0f 84 99 00 00 00    	je     650450
  6503b7:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6503ba:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6503be:	48 63 d2             	movsxd rdx,edx
  6503c1:	48 c1 e2 04          	shl    rdx,0x4
  6503c5:	48 8b 04 02          	mov    rax,QWORD PTR [rdx+rax*1]
  6503c9:	83 e0 01             	and    eax,0x1
  6503cc:	84 c0                	test   al,al
  6503ce:	74 3e                	je     65040e
  6503d0:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6503d3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6503d7:	48 63 d2             	movsxd rdx,edx
  6503da:	48 c1 e2 04          	shl    rdx,0x4
  6503de:	48 01 d0             	add    rax,rdx
  6503e1:	48 83 c0 08          	add    rax,0x8
  6503e5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6503e8:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  6503ec:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6503ef:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  6503f2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6503f6:	48 63 c9             	movsxd rcx,ecx
  6503f9:	48 c1 e1 04          	shl    rcx,0x4
  6503fd:	48 8b 04 01          	mov    rax,QWORD PTR [rcx+rax*1]
  650401:	48 83 e8 01          	sub    rax,0x1
  650405:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  650409:	48 8b 00             	mov    rax,QWORD PTR [rax]
  65040c:	eb 12                	jmp    650420
  65040e:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  650411:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  650415:	48 63 d2             	movsxd rdx,edx
  650418:	48 c1 e2 04          	shl    rdx,0x4
  65041c:	48 8b 04 02          	mov    rax,QWORD PTR [rdx+rax*1]
  650420:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  650423:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  650427:	48 63 c9             	movsxd rcx,ecx
  65042a:	48 c1 e1 04          	shl    rcx,0x4
  65042e:	48 01 ca             	add    rdx,rcx
  650431:	48 83 c2 08          	add    rdx,0x8
  650435:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  650438:	48 89 d3             	mov    rbx,rdx
  65043b:	48 03 5d e8          	add    rbx,QWORD PTR [rbp-0x18]
  65043f:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  650443:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  650447:	48 8b 75 d8          	mov    rsi,QWORD PTR [rbp-0x28]
  65044b:	48 89 df             	mov    rdi,rbx
  65044e:	ff d0                	call   rax
  650450:	48 83 c4 38          	add    rsp,0x38
  650454:	5b                   	pop    rbx
  650455:	c9                   	leave
  650456:	c3                   	ret
# FUNCTION 0x6d1478 0x6d16a4
  6d1478:	55                   	push   rbp
  6d1479:	48 89 e5             	mov    rbp,rsp
  6d147c:	53                   	push   rbx
  6d147d:	48 83 ec 68          	sub    rsp,0x68
  6d1481:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  6d1485:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  6d1489:	89 55 ac             	mov    DWORD PTR [rbp-0x54],edx
  6d148c:	48 89 4d a0          	mov    QWORD PTR [rbp-0x60],rcx
  6d1490:	4c 89 45 98          	mov    QWORD PTR [rbp-0x68],r8
  6d1494:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6d1498:	48 05 c8 00 00 00    	add    rax,0xc8
  6d149e:	48 89 c7             	mov    rdi,rax
  6d14a1:	e8 02 0f e2 ff       	call   4f23a8
  6d14a6:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6d14aa:	e9 ff 00 00 00       	jmp    6d15ae
  6d14af:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d14b3:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6d14b6:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  6d14b9:	48 8b 05 08 d0 7b 01 	mov    rax,QWORD PTR [rip+0x17bd008]        # 1e8e4c8
  6d14c0:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  6d14c7:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6d14ca:	89 d6                	mov    esi,edx
  6d14cc:	48 89 c7             	mov    rdi,rax
  6d14cf:	e8 68 3a e0 ff       	call   4d4f3c
  6d14d4:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6d14d8:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6d14dc:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  6d14e2:	48 8b 05 df cf 7b 01 	mov    rax,QWORD PTR [rip+0x17bcfdf]        # 1e8e4c8
  6d14e9:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6d14f0:	89 d6                	mov    esi,edx
  6d14f2:	48 89 c7             	mov    rdi,rax
  6d14f5:	e8 34 9f de ff       	call   4bb42e
  6d14fa:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  6d14fe:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6d1502:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  6d1508:	85 c0                	test   eax,eax
  6d150a:	78 15                	js     6d1521
  6d150c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6d1510:	be 04 00 00 00       	mov    esi,0x4
  6d1515:	48 89 c7             	mov    rdi,rax
  6d1518:	e8 9b 34 e0 ff       	call   4d49b8
  6d151d:	85 c0                	test   eax,eax
  6d151f:	74 0a                	je     6d152b
  6d1521:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6d1525:	48 3b 45 98          	cmp    rax,QWORD PTR [rbp-0x68]
  6d1529:	75 07                	jne    6d1532
  6d152b:	b8 01 00 00 00       	mov    eax,0x1
  6d1530:	eb 05                	jmp    6d1537
  6d1532:	b8 00 00 00 00       	mov    eax,0x0
  6d1537:	84 c0                	test   al,al
  6d1539:	74 54                	je     6d158f
  6d153b:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6d153f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6d1543:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6d1546:	0f b6 c0             	movzx  eax,al
  6d1549:	48 8b 5d c8          	mov    rbx,QWORD PTR [rbp-0x38]
  6d154d:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  6d1551:	49 89 d8             	mov    r8,rbx
  6d1554:	89 c6                	mov    esi,eax
  6d1556:	48 8b 05 8b b4 7b 01 	mov    rax,QWORD PTR [rip+0x17bb48b]        # 1e8c9e8
  6d155d:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  6d1564:	e8 17 ee f7 ff       	call   650380
  6d1569:	48 8b 05 58 cf 7b 01 	mov    rax,QWORD PTR [rip+0x17bcf58]        # 1e8e4c8
  6d1570:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  6d1577:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  6d157a:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  6d157e:	8b 89 fc 02 00 00    	mov    ecx,DWORD PTR [rcx+0x2fc]
  6d1584:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  6d1588:	48 89 de             	mov    rsi,rbx
  6d158b:	89 cf                	mov    edi,ecx
  6d158d:	ff d0                	call   rax
  6d158f:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6d1593:	8b 00                	mov    eax,DWORD PTR [rax]
  6d1595:	8d 50 ff             	lea    edx,[rax-0x1]
  6d1598:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6d159c:	89 10                	mov    DWORD PTR [rax],edx
  6d159e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d15a2:	48 89 c7             	mov    rdi,rax
  6d15a5:	e8 62 0d e2 ff       	call   4f230c
  6d15aa:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6d15ae:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  6d15b3:	74 11                	je     6d15c6
  6d15b5:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6d15b9:	8b 00                	mov    eax,DWORD PTR [rax]
  6d15bb:	85 c0                	test   eax,eax
  6d15bd:	7e 07                	jle    6d15c6
  6d15bf:	b8 01 00 00 00       	mov    eax,0x1
  6d15c4:	eb 05                	jmp    6d15cb
  6d15c6:	b8 00 00 00 00       	mov    eax,0x0
  6d15cb:	84 c0                	test   al,al
  6d15cd:	0f 85 dc fe ff ff    	jne    6d14af
  6d15d3:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6d15d7:	48 05 f8 00 00 00    	add    rax,0xf8
  6d15dd:	48 89 c7             	mov    rdi,rax
  6d15e0:	e8 c3 0d e2 ff       	call   4f23a8
  6d15e5:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6d15e9:	e9 8a 00 00 00       	jmp    6d1678
  6d15ee:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d15f2:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6d15f5:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6d15f8:	48 8b 05 c9 ce 7b 01 	mov    rax,QWORD PTR [rip+0x17bcec9]        # 1e8e4c8
  6d15ff:	48 8b 80 a8 07 13 00 	mov    rax,QWORD PTR [rax+0x1307a8]
  6d1606:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6d1609:	89 d6                	mov    esi,edx
  6d160b:	48 89 c7             	mov    rdi,rax
  6d160e:	e8 cd 3d e0 ff       	call   4d53e0
  6d1613:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  6d1617:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d161b:	8b 80 50 01 00 00    	mov    eax,DWORD PTR [rax+0x150]
  6d1621:	85 c0                	test   eax,eax
  6d1623:	78 34                	js     6d1659
  6d1625:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1629:	8b 80 98 01 00 00    	mov    eax,DWORD PTR [rax+0x198]
  6d162f:	85 c0                	test   eax,eax
  6d1631:	74 26                	je     6d1659
  6d1633:	48 8b 05 8e ce 7b 01 	mov    rax,QWORD PTR [rip+0x17bce8e]        # 1e8e4c8
  6d163a:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  6d1641:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  6d1644:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  6d1648:	8b 89 50 01 00 00    	mov    ecx,DWORD PTR [rcx+0x150]
  6d164e:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  6d1652:	48 89 de             	mov    rsi,rbx
  6d1655:	89 cf                	mov    edi,ecx
  6d1657:	ff d0                	call   rax
  6d1659:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6d165d:	8b 00                	mov    eax,DWORD PTR [rax]
  6d165f:	8d 50 ff             	lea    edx,[rax-0x1]
  6d1662:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6d1666:	89 10                	mov    DWORD PTR [rax],edx
  6d1668:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d166c:	48 89 c7             	mov    rdi,rax
  6d166f:	e8 98 0c e2 ff       	call   4f230c
  6d1674:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6d1678:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  6d167d:	74 11                	je     6d1690
  6d167f:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6d1683:	8b 00                	mov    eax,DWORD PTR [rax]
  6d1685:	85 c0                	test   eax,eax
  6d1687:	7e 07                	jle    6d1690
  6d1689:	b8 01 00 00 00       	mov    eax,0x1
  6d168e:	eb 05                	jmp    6d1695
  6d1690:	b8 00 00 00 00       	mov    eax,0x0
  6d1695:	84 c0                	test   al,al
  6d1697:	0f 85 51 ff ff ff    	jne    6d15ee
  6d169d:	48 83 c4 68          	add    rsp,0x68
  6d16a1:	5b                   	pop    rbx
  6d16a2:	c9                   	leave
  6d16a3:	c3                   	ret
# FUNCTION 0x663124 0x663a6f
  663124:	55                   	push   rbp
  663125:	48 89 e5             	mov    rbp,rsp
  663128:	48 83 ec 10          	sub    rsp,0x10
  66312c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  663130:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663134:	ba 40 07 00 00       	mov    edx,0x740
  663139:	be 00 00 00 00       	mov    esi,0x0
  66313e:	48 89 c7             	mov    rdi,rax
  663141:	e8 22 81 de ff       	call   44b268
  663146:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66314a:	48 8b 15 8f 66 82 01 	mov    rdx,QWORD PTR [rip+0x182668f]        # 1e897e0
  663151:	48 89 90 30 02 00 00 	mov    QWORD PTR [rax+0x230],rdx
  663158:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66315c:	48 c7 80 38 02 00 00 	mov    QWORD PTR [rax+0x238],0x0
  663163:	00 00 00 00 
  663167:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66316b:	48 8b 15 ee 78 82 01 	mov    rdx,QWORD PTR [rip+0x18278ee]        # 1e8aa60
  663172:	48 89 90 40 02 00 00 	mov    QWORD PTR [rax+0x240],rdx
  663179:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66317d:	48 c7 80 48 02 00 00 	mov    QWORD PTR [rax+0x248],0x0
  663184:	00 00 00 00 
  663188:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66318c:	48 8b 15 75 84 82 01 	mov    rdx,QWORD PTR [rip+0x1828475]        # 1e8b608
  663193:	48 89 90 50 02 00 00 	mov    QWORD PTR [rax+0x250],rdx
  66319a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66319e:	48 c7 80 58 02 00 00 	mov    QWORD PTR [rax+0x258],0x0
  6631a5:	00 00 00 00 
  6631a9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6631ad:	48 8b 15 bc 9a 82 01 	mov    rdx,QWORD PTR [rip+0x1829abc]        # 1e8cc70
  6631b4:	48 89 90 60 02 00 00 	mov    QWORD PTR [rax+0x260],rdx
  6631bb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6631bf:	48 c7 80 68 02 00 00 	mov    QWORD PTR [rax+0x268],0x0
  6631c6:	00 00 00 00 
  6631ca:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6631ce:	48 8b 15 13 94 82 01 	mov    rdx,QWORD PTR [rip+0x1829413]        # 1e8c5e8
  6631d5:	48 89 90 70 02 00 00 	mov    QWORD PTR [rax+0x270],rdx
  6631dc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6631e0:	48 c7 80 78 02 00 00 	mov    QWORD PTR [rax+0x278],0x0
  6631e7:	00 00 00 00 
  6631eb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6631ef:	48 8b 15 0a 90 82 01 	mov    rdx,QWORD PTR [rip+0x182900a]        # 1e8c200
  6631f6:	48 89 90 80 02 00 00 	mov    QWORD PTR [rax+0x280],rdx
  6631fd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663201:	48 c7 80 88 02 00 00 	mov    QWORD PTR [rax+0x288],0x0
  663208:	00 00 00 00 
  66320c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663210:	48 8b 15 79 72 82 01 	mov    rdx,QWORD PTR [rip+0x1827279]        # 1e8a490
  663217:	48 89 90 90 02 00 00 	mov    QWORD PTR [rax+0x290],rdx
  66321e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663222:	48 c7 80 98 02 00 00 	mov    QWORD PTR [rax+0x298],0x0
  663229:	00 00 00 00 
  66322d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663231:	48 8b 15 f0 98 82 01 	mov    rdx,QWORD PTR [rip+0x18298f0]        # 1e8cb28
  663238:	48 89 90 b0 02 00 00 	mov    QWORD PTR [rax+0x2b0],rdx
  66323f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663243:	48 c7 80 b8 02 00 00 	mov    QWORD PTR [rax+0x2b8],0x0
  66324a:	00 00 00 00 
  66324e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663252:	48 8b 15 5f 63 82 01 	mov    rdx,QWORD PTR [rip+0x182635f]        # 1e895b8
  663259:	48 89 90 a0 02 00 00 	mov    QWORD PTR [rax+0x2a0],rdx
  663260:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663264:	48 c7 80 a8 02 00 00 	mov    QWORD PTR [rax+0x2a8],0x0
  66326b:	00 00 00 00 
  66326f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663273:	48 8b 15 46 8d 82 01 	mov    rdx,QWORD PTR [rip+0x1828d46]        # 1e8bfc0
  66327a:	48 89 90 c0 02 00 00 	mov    QWORD PTR [rax+0x2c0],rdx
  663281:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663285:	48 c7 80 c8 02 00 00 	mov    QWORD PTR [rax+0x2c8],0x0
  66328c:	00 00 00 00 
  663290:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663294:	48 8b 15 ad 98 82 01 	mov    rdx,QWORD PTR [rip+0x18298ad]        # 1e8cb48
  66329b:	48 89 90 20 03 00 00 	mov    QWORD PTR [rax+0x320],rdx
  6632a2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6632a6:	48 c7 80 28 03 00 00 	mov    QWORD PTR [rax+0x328],0x0
  6632ad:	00 00 00 00 
  6632b1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6632b5:	48 8b 15 0c 75 82 01 	mov    rdx,QWORD PTR [rip+0x182750c]        # 1e8a7c8
  6632bc:	48 89 90 30 03 00 00 	mov    QWORD PTR [rax+0x330],rdx
  6632c3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6632c7:	48 c7 80 38 03 00 00 	mov    QWORD PTR [rax+0x338],0x0
  6632ce:	00 00 00 00 
  6632d2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6632d6:	48 8b 15 e3 a3 82 01 	mov    rdx,QWORD PTR [rip+0x182a3e3]        # 1e8d6c0
  6632dd:	48 89 90 d0 02 00 00 	mov    QWORD PTR [rax+0x2d0],rdx
  6632e4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6632e8:	48 c7 80 d8 02 00 00 	mov    QWORD PTR [rax+0x2d8],0x0
  6632ef:	00 00 00 00 
  6632f3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6632f7:	48 8b 15 72 ac 82 01 	mov    rdx,QWORD PTR [rip+0x182ac72]        # 1e8df70
  6632fe:	48 89 90 10 05 00 00 	mov    QWORD PTR [rax+0x510],rdx
  663305:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663309:	48 c7 80 18 05 00 00 	mov    QWORD PTR [rax+0x518],0x0
  663310:	00 00 00 00 
  663314:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663318:	48 8b 15 61 93 82 01 	mov    rdx,QWORD PTR [rip+0x1829361]        # 1e8c680
  66331f:	48 89 90 e0 02 00 00 	mov    QWORD PTR [rax+0x2e0],rdx
  663326:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66332a:	48 c7 80 e8 02 00 00 	mov    QWORD PTR [rax+0x2e8],0x0
  663331:	00 00 00 00 
  663335:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663339:	48 8b 15 08 91 82 01 	mov    rdx,QWORD PTR [rip+0x1829108]        # 1e8c448
  663340:	48 89 90 a0 03 00 00 	mov    QWORD PTR [rax+0x3a0],rdx
  663347:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66334b:	48 c7 80 a8 03 00 00 	mov    QWORD PTR [rax+0x3a8],0x0
  663352:	00 00 00 00 
  663356:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66335a:	48 8b 15 3f 71 82 01 	mov    rdx,QWORD PTR [rip+0x182713f]        # 1e8a4a0
  663361:	48 89 90 40 03 00 00 	mov    QWORD PTR [rax+0x340],rdx
  663368:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66336c:	48 c7 80 48 03 00 00 	mov    QWORD PTR [rax+0x348],0x0
  663373:	00 00 00 00 
  663377:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66337b:	48 8b 15 ee 66 82 01 	mov    rdx,QWORD PTR [rip+0x18266ee]        # 1e89a70
  663382:	48 89 90 50 03 00 00 	mov    QWORD PTR [rax+0x350],rdx
  663389:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66338d:	48 c7 80 58 03 00 00 	mov    QWORD PTR [rax+0x358],0x0
  663394:	00 00 00 00 
  663398:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66339c:	48 8b 15 45 69 82 01 	mov    rdx,QWORD PTR [rip+0x1826945]        # 1e89ce8
  6633a3:	48 89 90 60 03 00 00 	mov    QWORD PTR [rax+0x360],rdx
  6633aa:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6633ae:	48 c7 80 68 03 00 00 	mov    QWORD PTR [rax+0x368],0x0
  6633b5:	00 00 00 00 
  6633b9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6633bd:	48 8b 15 44 8e 82 01 	mov    rdx,QWORD PTR [rip+0x1828e44]        # 1e8c208
  6633c4:	48 89 90 70 03 00 00 	mov    QWORD PTR [rax+0x370],rdx
  6633cb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6633cf:	48 c7 80 78 03 00 00 	mov    QWORD PTR [rax+0x378],0x0
  6633d6:	00 00 00 00 
  6633da:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6633de:	48 8b 15 13 8f 82 01 	mov    rdx,QWORD PTR [rip+0x1828f13]        # 1e8c2f8
  6633e5:	48 89 90 80 03 00 00 	mov    QWORD PTR [rax+0x380],rdx
  6633ec:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6633f0:	48 c7 80 88 03 00 00 	mov    QWORD PTR [rax+0x388],0x0
  6633f7:	00 00 00 00 
  6633fb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6633ff:	48 8b 15 3a 6b 82 01 	mov    rdx,QWORD PTR [rip+0x1826b3a]        # 1e89f40
  663406:	48 89 90 90 03 00 00 	mov    QWORD PTR [rax+0x390],rdx
  66340d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663411:	48 c7 80 98 03 00 00 	mov    QWORD PTR [rax+0x398],0x0
  663418:	00 00 00 00 
  66341c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663420:	48 8b 15 d9 9f 82 01 	mov    rdx,QWORD PTR [rip+0x1829fd9]        # 1e8d400
  663427:	48 89 90 b0 03 00 00 	mov    QWORD PTR [rax+0x3b0],rdx
  66342e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663432:	48 c7 80 b8 03 00 00 	mov    QWORD PTR [rax+0x3b8],0x0
  663439:	00 00 00 00 
  66343d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663441:	48 8b 15 a0 af 82 01 	mov    rdx,QWORD PTR [rip+0x182afa0]        # 1e8e3e8
  663448:	48 89 90 c0 03 00 00 	mov    QWORD PTR [rax+0x3c0],rdx
  66344f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663453:	48 c7 80 c8 03 00 00 	mov    QWORD PTR [rax+0x3c8],0x0
  66345a:	00 00 00 00 
  66345e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663462:	48 8b 15 3f 83 82 01 	mov    rdx,QWORD PTR [rip+0x182833f]        # 1e8b7a8
  663469:	48 89 90 d0 03 00 00 	mov    QWORD PTR [rax+0x3d0],rdx
  663470:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663474:	48 c7 80 d8 03 00 00 	mov    QWORD PTR [rax+0x3d8],0x0
  66347b:	00 00 00 00 
  66347f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663483:	48 8b 15 1e 81 82 01 	mov    rdx,QWORD PTR [rip+0x182811e]        # 1e8b5a8
  66348a:	48 89 90 e0 03 00 00 	mov    QWORD PTR [rax+0x3e0],rdx
  663491:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663495:	48 c7 80 e8 03 00 00 	mov    QWORD PTR [rax+0x3e8],0x0
  66349c:	00 00 00 00 
  6634a0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6634a4:	48 8b 15 9d 87 82 01 	mov    rdx,QWORD PTR [rip+0x182879d]        # 1e8bc48
  6634ab:	48 89 90 f0 03 00 00 	mov    QWORD PTR [rax+0x3f0],rdx
  6634b2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6634b6:	48 c7 80 f8 03 00 00 	mov    QWORD PTR [rax+0x3f8],0x0
  6634bd:	00 00 00 00 
  6634c1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6634c5:	48 8b 15 ac 83 82 01 	mov    rdx,QWORD PTR [rip+0x18283ac]        # 1e8b878
  6634cc:	48 89 90 00 04 00 00 	mov    QWORD PTR [rax+0x400],rdx
  6634d3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6634d7:	48 c7 80 08 04 00 00 	mov    QWORD PTR [rax+0x408],0x0
  6634de:	00 00 00 00 
  6634e2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6634e6:	48 8b 15 63 9b 82 01 	mov    rdx,QWORD PTR [rip+0x1829b63]        # 1e8d050
  6634ed:	48 89 90 10 04 00 00 	mov    QWORD PTR [rax+0x410],rdx
  6634f4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6634f8:	48 c7 80 18 04 00 00 	mov    QWORD PTR [rax+0x418],0x0
  6634ff:	00 00 00 00 
  663503:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663507:	48 8b 15 d2 72 82 01 	mov    rdx,QWORD PTR [rip+0x18272d2]        # 1e8a7e0
  66350e:	48 89 90 20 04 00 00 	mov    QWORD PTR [rax+0x420],rdx
  663515:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663519:	48 c7 80 28 04 00 00 	mov    QWORD PTR [rax+0x428],0x0
  663520:	00 00 00 00 
  663524:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663528:	48 8b 15 19 6f 82 01 	mov    rdx,QWORD PTR [rip+0x1826f19]        # 1e8a448
  66352f:	48 89 90 30 04 00 00 	mov    QWORD PTR [rax+0x430],rdx
  663536:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66353a:	48 c7 80 38 04 00 00 	mov    QWORD PTR [rax+0x438],0x0
  663541:	00 00 00 00 
  663545:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663549:	48 8b 15 40 6c 82 01 	mov    rdx,QWORD PTR [rip+0x1826c40]        # 1e8a190
  663550:	48 89 90 40 04 00 00 	mov    QWORD PTR [rax+0x440],rdx
  663557:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66355b:	48 c7 80 48 04 00 00 	mov    QWORD PTR [rax+0x448],0x0
  663562:	00 00 00 00 
  663566:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66356a:	48 8b 15 2f 8e 82 01 	mov    rdx,QWORD PTR [rip+0x1828e2f]        # 1e8c3a0
  663571:	48 89 90 50 04 00 00 	mov    QWORD PTR [rax+0x450],rdx
  663578:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66357c:	48 c7 80 58 04 00 00 	mov    QWORD PTR [rax+0x458],0x0
  663583:	00 00 00 00 
  663587:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66358b:	48 8b 15 8e 92 82 01 	mov    rdx,QWORD PTR [rip+0x182928e]        # 1e8c820
  663592:	48 89 90 60 04 00 00 	mov    QWORD PTR [rax+0x460],rdx
  663599:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66359d:	48 c7 80 68 04 00 00 	mov    QWORD PTR [rax+0x468],0x0
  6635a4:	00 00 00 00 
  6635a8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6635ac:	48 8b 15 0d 8c 82 01 	mov    rdx,QWORD PTR [rip+0x1828c0d]        # 1e8c1c0
  6635b3:	48 89 90 70 04 00 00 	mov    QWORD PTR [rax+0x470],rdx
  6635ba:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6635be:	48 c7 80 78 04 00 00 	mov    QWORD PTR [rax+0x478],0x0
  6635c5:	00 00 00 00 
  6635c9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6635cd:	48 8b 15 4c 8e 82 01 	mov    rdx,QWORD PTR [rip+0x1828e4c]        # 1e8c420
  6635d4:	48 89 90 80 04 00 00 	mov    QWORD PTR [rax+0x480],rdx
  6635db:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6635df:	48 c7 80 88 04 00 00 	mov    QWORD PTR [rax+0x488],0x0
  6635e6:	00 00 00 00 
  6635ea:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6635ee:	48 8b 15 83 9d 82 01 	mov    rdx,QWORD PTR [rip+0x1829d83]        # 1e8d378
  6635f5:	48 89 90 a0 06 00 00 	mov    QWORD PTR [rax+0x6a0],rdx
  6635fc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663600:	48 c7 80 a8 06 00 00 	mov    QWORD PTR [rax+0x6a8],0x0
  663607:	00 00 00 00 
  66360b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66360f:	48 8b 15 f2 63 82 01 	mov    rdx,QWORD PTR [rip+0x18263f2]        # 1e89a08
  663616:	48 89 90 90 04 00 00 	mov    QWORD PTR [rax+0x490],rdx
  66361d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663621:	48 c7 80 98 04 00 00 	mov    QWORD PTR [rax+0x498],0x0
  663628:	00 00 00 00 
  66362c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663630:	48 8b 15 49 73 82 01 	mov    rdx,QWORD PTR [rip+0x1827349]        # 1e8a980
  663637:	48 89 90 a0 04 00 00 	mov    QWORD PTR [rax+0x4a0],rdx
  66363e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663642:	48 c7 80 a8 04 00 00 	mov    QWORD PTR [rax+0x4a8],0x0
  663649:	00 00 00 00 
  66364d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663651:	48 8b 15 78 60 82 01 	mov    rdx,QWORD PTR [rip+0x1826078]        # 1e896d0
  663658:	48 89 90 b0 04 00 00 	mov    QWORD PTR [rax+0x4b0],rdx
  66365f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663663:	48 c7 80 b8 04 00 00 	mov    QWORD PTR [rax+0x4b8],0x0
  66366a:	00 00 00 00 
  66366e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663672:	48 8b 15 7f 7a 82 01 	mov    rdx,QWORD PTR [rip+0x1827a7f]        # 1e8b0f8
  663679:	48 89 90 c0 04 00 00 	mov    QWORD PTR [rax+0x4c0],rdx
  663680:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663684:	48 c7 80 c8 04 00 00 	mov    QWORD PTR [rax+0x4c8],0x0
  66368b:	00 00 00 00 
  66368f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663693:	48 8b 15 96 86 82 01 	mov    rdx,QWORD PTR [rip+0x1828696]        # 1e8bd30
  66369a:	48 89 90 d0 04 00 00 	mov    QWORD PTR [rax+0x4d0],rdx
  6636a1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6636a5:	48 c7 80 d8 04 00 00 	mov    QWORD PTR [rax+0x4d8],0x0
  6636ac:	00 00 00 00 
  6636b0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6636b4:	48 8b 15 a5 92 82 01 	mov    rdx,QWORD PTR [rip+0x18292a5]        # 1e8c960
  6636bb:	48 89 90 00 05 00 00 	mov    QWORD PTR [rax+0x500],rdx
  6636c2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6636c6:	48 c7 80 08 05 00 00 	mov    QWORD PTR [rax+0x508],0x0
  6636cd:	00 00 00 00 
  6636d1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6636d5:	48 8b 15 cc 73 82 01 	mov    rdx,QWORD PTR [rip+0x18273cc]        # 1e8aaa8
  6636dc:	48 89 90 20 05 00 00 	mov    QWORD PTR [rax+0x520],rdx
  6636e3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6636e7:	48 c7 80 28 05 00 00 	mov    QWORD PTR [rax+0x528],0x0
  6636ee:	00 00 00 00 
  6636f2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6636f6:	48 8b 15 f3 9a 82 01 	mov    rdx,QWORD PTR [rip+0x1829af3]        # 1e8d1f0
  6636fd:	48 89 90 30 05 00 00 	mov    QWORD PTR [rax+0x530],rdx
  663704:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663708:	48 c7 80 38 05 00 00 	mov    QWORD PTR [rax+0x538],0x0
  66370f:	00 00 00 00 
  663713:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663717:	48 8b 15 5a 62 82 01 	mov    rdx,QWORD PTR [rip+0x182625a]        # 1e89978
  66371e:	48 89 90 40 05 00 00 	mov    QWORD PTR [rax+0x540],rdx
  663725:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663729:	48 c7 80 48 05 00 00 	mov    QWORD PTR [rax+0x548],0x0
  663730:	00 00 00 00 
  663734:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663738:	48 8b 15 59 6e 82 01 	mov    rdx,QWORD PTR [rip+0x1826e59]        # 1e8a598
  66373f:	48 89 90 50 05 00 00 	mov    QWORD PTR [rax+0x550],rdx
  663746:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66374a:	48 c7 80 58 05 00 00 	mov    QWORD PTR [rax+0x558],0x0
  663751:	00 00 00 00 
  663755:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663759:	48 8b 15 a8 68 82 01 	mov    rdx,QWORD PTR [rip+0x18268a8]        # 1e8a008
  663760:	48 89 90 70 05 00 00 	mov    QWORD PTR [rax+0x570],rdx
  663767:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66376b:	48 c7 80 78 05 00 00 	mov    QWORD PTR [rax+0x578],0x0
  663772:	00 00 00 00 
  663776:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66377a:	48 8b 15 1f 61 82 01 	mov    rdx,QWORD PTR [rip+0x182611f]        # 1e898a0
  663781:	48 89 90 80 05 00 00 	mov    QWORD PTR [rax+0x580],rdx
  663788:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66378c:	48 c7 80 88 05 00 00 	mov    QWORD PTR [rax+0x588],0x0
  663793:	00 00 00 00 
  663797:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66379b:	48 8b 15 7e 7e 82 01 	mov    rdx,QWORD PTR [rip+0x1827e7e]        # 1e8b620
  6637a2:	48 89 90 90 05 00 00 	mov    QWORD PTR [rax+0x590],rdx
  6637a9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6637ad:	48 c7 80 98 05 00 00 	mov    QWORD PTR [rax+0x598],0x0
  6637b4:	00 00 00 00 
  6637b8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6637bc:	48 8b 15 85 73 82 01 	mov    rdx,QWORD PTR [rip+0x1827385]        # 1e8ab48
  6637c3:	48 89 90 a0 05 00 00 	mov    QWORD PTR [rax+0x5a0],rdx
  6637ca:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6637ce:	48 c7 80 a8 05 00 00 	mov    QWORD PTR [rax+0x5a8],0x0
  6637d5:	00 00 00 00 
  6637d9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6637dd:	48 8b 15 24 8c 82 01 	mov    rdx,QWORD PTR [rip+0x1828c24]        # 1e8c408
  6637e4:	48 89 90 00 06 00 00 	mov    QWORD PTR [rax+0x600],rdx
  6637eb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6637ef:	48 c7 80 08 06 00 00 	mov    QWORD PTR [rax+0x608],0x0
  6637f6:	00 00 00 00 
  6637fa:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6637fe:	48 8b 15 0b aa 82 01 	mov    rdx,QWORD PTR [rip+0x182aa0b]        # 1e8e210
  663805:	48 89 90 b0 05 00 00 	mov    QWORD PTR [rax+0x5b0],rdx
  66380c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663810:	48 c7 80 b8 05 00 00 	mov    QWORD PTR [rax+0x5b8],0x0
  663817:	00 00 00 00 
  66381b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66381f:	48 8b 15 52 91 82 01 	mov    rdx,QWORD PTR [rip+0x1829152]        # 1e8c978
  663826:	48 89 90 c0 05 00 00 	mov    QWORD PTR [rax+0x5c0],rdx
  66382d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663831:	48 c7 80 c8 05 00 00 	mov    QWORD PTR [rax+0x5c8],0x0
  663838:	00 00 00 00 
  66383c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663840:	48 8b 15 21 88 82 01 	mov    rdx,QWORD PTR [rip+0x1828821]        # 1e8c068
  663847:	48 89 90 f0 05 00 00 	mov    QWORD PTR [rax+0x5f0],rdx
  66384e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663852:	48 c7 80 f8 05 00 00 	mov    QWORD PTR [rax+0x5f8],0x0
  663859:	00 00 00 00 
  66385d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663861:	48 8b 15 08 68 82 01 	mov    rdx,QWORD PTR [rip+0x1826808]        # 1e8a070
  663868:	48 89 90 10 06 00 00 	mov    QWORD PTR [rax+0x610],rdx
  66386f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663873:	48 c7 80 18 06 00 00 	mov    QWORD PTR [rax+0x618],0x0
  66387a:	00 00 00 00 
  66387e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663882:	48 8b 15 77 8c 82 01 	mov    rdx,QWORD PTR [rip+0x1828c77]        # 1e8c500
  663889:	48 89 90 00 03 00 00 	mov    QWORD PTR [rax+0x300],rdx
  663890:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663894:	48 c7 80 08 03 00 00 	mov    QWORD PTR [rax+0x308],0x0
  66389b:	00 00 00 00 
  66389f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6638a3:	48 8b 15 a6 7c 82 01 	mov    rdx,QWORD PTR [rip+0x1827ca6]        # 1e8b550
  6638aa:	48 89 90 10 03 00 00 	mov    QWORD PTR [rax+0x310],rdx
  6638b1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6638b5:	48 c7 80 18 03 00 00 	mov    QWORD PTR [rax+0x318],0x0
  6638bc:	00 00 00 00 
  6638c0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6638c4:	48 8b 15 e5 82 82 01 	mov    rdx,QWORD PTR [rip+0x18282e5]        # 1e8bbb0
  6638cb:	48 89 90 40 06 00 00 	mov    QWORD PTR [rax+0x640],rdx
  6638d2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6638d6:	48 c7 80 48 06 00 00 	mov    QWORD PTR [rax+0x648],0x0
  6638dd:	00 00 00 00 
  6638e1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6638e5:	48 8b 15 cc 80 82 01 	mov    rdx,QWORD PTR [rip+0x18280cc]        # 1e8b9b8
  6638ec:	48 89 90 20 06 00 00 	mov    QWORD PTR [rax+0x620],rdx
  6638f3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6638f7:	48 c7 80 28 06 00 00 	mov    QWORD PTR [rax+0x628],0x0
  6638fe:	00 00 00 00 
  663902:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663906:	48 8b 15 bb 7a 82 01 	mov    rdx,QWORD PTR [rip+0x1827abb]        # 1e8b3c8
  66390d:	48 89 90 90 06 00 00 	mov    QWORD PTR [rax+0x690],rdx
  663914:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663918:	48 c7 80 98 06 00 00 	mov    QWORD PTR [rax+0x698],0x0
  66391f:	00 00 00 00 
  663923:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663927:	48 8b 15 b2 65 82 01 	mov    rdx,QWORD PTR [rip+0x18265b2]        # 1e89ee0
  66392e:	48 89 90 30 06 00 00 	mov    QWORD PTR [rax+0x630],rdx
  663935:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663939:	48 c7 80 38 06 00 00 	mov    QWORD PTR [rax+0x638],0x0
  663940:	00 00 00 00 
  663944:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663948:	48 8b 15 e9 9e 82 01 	mov    rdx,QWORD PTR [rip+0x1829ee9]        # 1e8d838
  66394f:	48 89 90 50 06 00 00 	mov    QWORD PTR [rax+0x650],rdx
  663956:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66395a:	48 c7 80 58 06 00 00 	mov    QWORD PTR [rax+0x658],0x0
  663961:	00 00 00 00 
  663965:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663969:	48 8b 15 f8 6b 82 01 	mov    rdx,QWORD PTR [rip+0x1826bf8]        # 1e8a568
  663970:	48 89 90 60 06 00 00 	mov    QWORD PTR [rax+0x660],rdx
  663977:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66397b:	48 c7 80 68 06 00 00 	mov    QWORD PTR [rax+0x668],0x0
  663982:	00 00 00 00 
  663986:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66398a:	48 8b 15 6f 93 82 01 	mov    rdx,QWORD PTR [rip+0x182936f]        # 1e8cd00
  663991:	48 89 90 70 06 00 00 	mov    QWORD PTR [rax+0x670],rdx
  663998:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66399c:	48 c7 80 78 06 00 00 	mov    QWORD PTR [rax+0x678],0x0
  6639a3:	00 00 00 00 
  6639a7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6639ab:	48 8b 15 26 ab 82 01 	mov    rdx,QWORD PTR [rip+0x182ab26]        # 1e8e4d8
  6639b2:	48 89 90 80 06 00 00 	mov    QWORD PTR [rax+0x680],rdx
  6639b9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6639bd:	48 c7 80 88 06 00 00 	mov    QWORD PTR [rax+0x688],0x0
  6639c4:	00 00 00 00 
  6639c8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6639cc:	48 8b 15 45 64 82 01 	mov    rdx,QWORD PTR [rip+0x1826445]        # 1e89e18
  6639d3:	48 89 90 b0 06 00 00 	mov    QWORD PTR [rax+0x6b0],rdx
  6639da:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6639de:	48 c7 80 b8 06 00 00 	mov    QWORD PTR [rax+0x6b8],0x0
  6639e5:	00 00 00 00 
  6639e9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6639ed:	48 8b 15 8c 85 82 01 	mov    rdx,QWORD PTR [rip+0x182858c]        # 1e8bf80
  6639f4:	48 89 90 c0 06 00 00 	mov    QWORD PTR [rax+0x6c0],rdx
  6639fb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6639ff:	48 c7 80 c8 06 00 00 	mov    QWORD PTR [rax+0x6c8],0x0
  663a06:	00 00 00 00 
  663a0a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663a0e:	48 8b 15 db a6 82 01 	mov    rdx,QWORD PTR [rip+0x182a6db]        # 1e8e0f0
  663a15:	48 89 90 d0 06 00 00 	mov    QWORD PTR [rax+0x6d0],rdx
  663a1c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663a20:	48 c7 80 d8 06 00 00 	mov    QWORD PTR [rax+0x6d8],0x0
  663a27:	00 00 00 00 
  663a2b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663a2f:	48 8b 15 6a 82 82 01 	mov    rdx,QWORD PTR [rip+0x182826a]        # 1e8bca0
  663a36:	48 89 90 e0 06 00 00 	mov    QWORD PTR [rax+0x6e0],rdx
  663a3d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663a41:	48 c7 80 e8 06 00 00 	mov    QWORD PTR [rax+0x6e8],0x0
  663a48:	00 00 00 00 
  663a4c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663a50:	48 8b 15 79 64 82 01 	mov    rdx,QWORD PTR [rip+0x1826479]        # 1e89ed0
  663a57:	48 89 90 f0 06 00 00 	mov    QWORD PTR [rax+0x6f0],rdx
  663a5e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663a62:	48 c7 80 f8 06 00 00 	mov    QWORD PTR [rax+0x6f8],0x0
  663a69:	00 00 00 00 
  663a6d:	c9                   	leave
  663a6e:	c3                   	ret
# FUNCTION 0x663bd4 0x663d07
  663bd4:	55                   	push   rbp
  663bd5:	48 89 e5             	mov    rbp,rsp
  663bd8:	53                   	push   rbx
  663bd9:	48 83 ec 78          	sub    rsp,0x78
  663bdd:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  663be1:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  663be4:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  663be8:	89 4d a4             	mov    DWORD PTR [rbp-0x5c],ecx
  663beb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  663bef:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  663bf3:	48 8b 05 ce a8 82 01 	mov    rax,QWORD PTR [rip+0x182a8ce]        # 1e8e4c8
  663bfa:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  663c01:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  663c04:	89 d6                	mov    esi,edx
  663c06:	48 89 c7             	mov    rdi,rax
  663c09:	e8 2e 13 e7 ff       	call   4d4f3c
  663c0e:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  663c12:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  663c17:	0f 84 e3 00 00 00    	je     663d00
  663c1d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  663c21:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  663c27:	48 8b 05 9a a8 82 01 	mov    rax,QWORD PTR [rip+0x182a89a]        # 1e8e4c8
  663c2e:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  663c35:	89 d6                	mov    esi,edx
  663c37:	48 89 c7             	mov    rdi,rax
  663c3a:	e8 ef 77 e5 ff       	call   4bb42e
  663c3f:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  663c43:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  663c48:	0f 84 b2 00 00 00    	je     663d00
  663c4e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663c52:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  663c56:	3c 1a                	cmp    al,0x1a
  663c58:	0f 84 a1 00 00 00    	je     663cff
  663c5e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663c62:	8b 40 0e             	mov    eax,DWORD PTR [rax+0xe]
  663c65:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  663c68:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  663c6f:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  663c76:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663c7a:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  663c7e:	3c 03                	cmp    al,0x3
  663c80:	75 16                	jne    663c98
  663c82:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663c86:	8b 40 12             	mov    eax,DWORD PTR [rax+0x12]
  663c89:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  663c8c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663c90:	8b 40 16             	mov    eax,DWORD PTR [rax+0x16]
  663c93:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  663c96:	eb 1b                	jmp    663cb3
  663c98:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663c9c:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  663ca0:	3c 02                	cmp    al,0x2
  663ca2:	75 0f                	jne    663cb3
  663ca4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663ca8:	8b 40 0e             	mov    eax,DWORD PTR [rax+0xe]
  663cab:	25 ff ff 00 00       	and    eax,0xffff
  663cb0:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  663cb3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663cb7:	8b 48 0a             	mov    ecx,DWORD PTR [rax+0xa]
  663cba:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663cbe:	8b 50 06             	mov    edx,DWORD PTR [rax+0x6]
  663cc1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663cc5:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  663cc9:	0f b6 d8             	movzx  ebx,al
  663ccc:	44 8b 45 e8          	mov    r8d,DWORD PTR [rbp-0x18]
  663cd0:	8b 7d e4             	mov    edi,DWORD PTR [rbp-0x1c]
  663cd3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  663cd7:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  663cde:	00 
  663cdf:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  663ce6:	00 
  663ce7:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  663cea:	89 34 24             	mov    DWORD PTR [rsp],esi
  663ced:	45 89 c1             	mov    r9d,r8d
  663cf0:	41 89 f8             	mov    r8d,edi
  663cf3:	89 de                	mov    esi,ebx
  663cf5:	48 89 c7             	mov    rdi,rax
  663cf8:	e8 55 8d f4 ff       	call   5aca52
  663cfd:	eb 01                	jmp    663d00
  663cff:	90                   	nop
  663d00:	48 83 c4 78          	add    rsp,0x78
  663d04:	5b                   	pop    rbx
  663d05:	c9                   	leave
  663d06:	c3                   	ret
# FUNCTION 0x663d08 0x663dce
  663d08:	55                   	push   rbp
  663d09:	48 89 e5             	mov    rbp,rsp
  663d0c:	53                   	push   rbx
  663d0d:	48 83 ec 58          	sub    rsp,0x58
  663d11:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  663d15:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  663d18:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  663d1c:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  663d1f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  663d23:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  663d27:	48 8b 05 9a a7 82 01 	mov    rax,QWORD PTR [rip+0x182a79a]        # 1e8e4c8
  663d2e:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  663d35:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  663d38:	89 d6                	mov    esi,edx
  663d3a:	48 89 c7             	mov    rdi,rax
  663d3d:	e8 fa 11 e7 ff       	call   4d4f3c
  663d42:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  663d46:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  663d4b:	74 7a                	je     663dc7
  663d4d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  663d51:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  663d57:	48 8b 05 6a a7 82 01 	mov    rax,QWORD PTR [rip+0x182a76a]        # 1e8e4c8
  663d5e:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  663d65:	89 d6                	mov    esi,edx
  663d67:	48 89 c7             	mov    rdi,rax
  663d6a:	e8 bf 76 e5 ff       	call   4bb42e
  663d6f:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  663d73:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  663d78:	74 4d                	je     663dc7
  663d7a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  663d7e:	8b 40 0e             	mov    eax,DWORD PTR [rax+0xe]
  663d81:	48 98                	cdqe
  663d83:	48 89 c6             	mov    rsi,rax
  663d86:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  663d8a:	8b 40 0a             	mov    eax,DWORD PTR [rax+0xa]
  663d8d:	48 98                	cdqe
  663d8f:	48 89 c1             	mov    rcx,rax
  663d92:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  663d96:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  663d99:	48 98                	cdqe
  663d9b:	48 89 c2             	mov    rdx,rax
  663d9e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  663da2:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  663da6:	0f b6 d8             	movzx  ebx,al
  663da9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  663dad:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  663db4:	41 b9 00 00 00 00    	mov    r9d,0x0
  663dba:	49 89 f0             	mov    r8,rsi
  663dbd:	89 de                	mov    esi,ebx
  663dbf:	48 89 c7             	mov    rdi,rax
  663dc2:	e8 e9 73 f4 ff       	call   5ab1b0
  663dc7:	48 83 c4 58          	add    rsp,0x58
  663dcb:	5b                   	pop    rbx
  663dcc:	c9                   	leave
  663dcd:	c3                   	ret
# FUNCTION 0x66be72 0x66bf75
  66be72:	55                   	push   rbp
  66be73:	48 89 e5             	mov    rbp,rsp
  66be76:	53                   	push   rbx
  66be77:	48 83 ec 58          	sub    rsp,0x58
  66be7b:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  66be7f:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  66be82:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  66be86:	89 4d a4             	mov    DWORD PTR [rbp-0x5c],ecx
  66be89:	48 8b 05 38 26 82 01 	mov    rax,QWORD PTR [rip+0x1822638]        # 1e8e4c8
  66be90:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66be97:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  66be9a:	89 d6                	mov    esi,edx
  66be9c:	48 89 c7             	mov    rdi,rax
  66be9f:	e8 98 90 e6 ff       	call   4d4f3c
  66bea4:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  66bea8:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  66bead:	0f 84 b4 00 00 00    	je     66bf67
  66beb3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  66beb7:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  66bebb:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66bebf:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  66bec2:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  66bec5:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  66bec8:	89 c7                	mov    edi,eax
  66beca:	e8 4d eb 5c 00       	call   c3aa1c
  66becf:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66bed3:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  66bed8:	0f 84 8c 00 00 00    	je     66bf6a
  66bede:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  66bee2:	48 89 c7             	mov    rdi,rax
  66bee5:	e8 e0 df e4 ff       	call   4b9eca
  66beea:	89 c2                	mov    edx,eax
  66beec:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66bef0:	89 d6                	mov    esi,edx
  66bef2:	48 89 c7             	mov    rdi,rax
  66bef5:	e8 12 ea 5c 00       	call   c3a90c
  66befa:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66befe:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  66bf03:	74 68                	je     66bf6d
  66bf05:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66bf09:	48 8b 00             	mov    rax,QWORD PTR [rax]
  66bf0c:	48 83 c0 18          	add    rax,0x18
  66bf10:	48 8b 00             	mov    rax,QWORD PTR [rax]
  66bf13:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  66bf16:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  66bf1a:	48 8d 79 0e          	lea    rdi,[rcx+0xe]
  66bf1e:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  66bf22:	8b 49 0a             	mov    ecx,DWORD PTR [rcx+0xa]
  66bf25:	89 ce                	mov    esi,ecx
  66bf27:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  66bf2b:	89 d1                	mov    ecx,edx
  66bf2d:	48 89 fa             	mov    rdx,rdi
  66bf30:	48 89 df             	mov    rdi,rbx
  66bf33:	ff d0                	call   rax
  66bf35:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66bf39:	48 8b 00             	mov    rax,QWORD PTR [rax]
  66bf3c:	48 83 c0 28          	add    rax,0x28
  66bf40:	48 8b 00             	mov    rax,QWORD PTR [rax]
  66bf43:	8b 7d a4             	mov    edi,DWORD PTR [rbp-0x5c]
  66bf46:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  66bf4a:	48 8d 4a 0e          	lea    rcx,[rdx+0xe]
  66bf4e:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  66bf52:	8b 52 0a             	mov    edx,DWORD PTR [rdx+0xa]
  66bf55:	48 8b 75 c8          	mov    rsi,QWORD PTR [rbp-0x38]
  66bf59:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  66bf5d:	41 89 f8             	mov    r8d,edi
  66bf60:	48 89 df             	mov    rdi,rbx
  66bf63:	ff d0                	call   rax
  66bf65:	eb 07                	jmp    66bf6e
  66bf67:	90                   	nop
  66bf68:	eb 04                	jmp    66bf6e
  66bf6a:	90                   	nop
  66bf6b:	eb 01                	jmp    66bf6e
  66bf6d:	90                   	nop
  66bf6e:	48 83 c4 58          	add    rsp,0x58
  66bf72:	5b                   	pop    rbx
  66bf73:	c9                   	leave
  66bf74:	c3                   	ret
# FUNCTION 0x5aca52 0x5acce2
  5aca52:	55                   	push   rbp
  5aca53:	48 89 e5             	mov    rbp,rsp
  5aca56:	53                   	push   rbx
  5aca57:	48 83 ec 58          	sub    rsp,0x58
  5aca5b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  5aca5f:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  5aca62:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  5aca65:	89 4d bc             	mov    DWORD PTR [rbp-0x44],ecx
  5aca68:	44 89 45 b8          	mov    DWORD PTR [rbp-0x48],r8d
  5aca6c:	44 89 4d b4          	mov    DWORD PTR [rbp-0x4c],r9d
  5aca70:	8b 55 18             	mov    edx,DWORD PTR [rbp+0x18]
  5aca73:	8b 45 20             	mov    eax,DWORD PTR [rbp+0x20]
  5aca76:	88 55 b0             	mov    BYTE PTR [rbp-0x50],dl
  5aca79:	88 45 ac             	mov    BYTE PTR [rbp-0x54],al
  5aca7c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5aca80:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5aca86:	25 00 00 10 00       	and    eax,0x100000
  5aca8b:	85 c0                	test   eax,eax
  5aca8d:	0f 85 41 02 00 00    	jne    5accd4
  5aca93:	8b 7d b4             	mov    edi,DWORD PTR [rbp-0x4c]
  5aca96:	8b 75 b8             	mov    esi,DWORD PTR [rbp-0x48]
  5aca99:	8b 4d bc             	mov    ecx,DWORD PTR [rbp-0x44]
  5aca9c:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  5aca9f:	8b 5d c4             	mov    ebx,DWORD PTR [rbp-0x3c]
  5acaa2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acaa6:	41 89 f9             	mov    r9d,edi
  5acaa9:	41 89 f0             	mov    r8d,esi
  5acaac:	89 de                	mov    esi,ebx
  5acaae:	48 89 c7             	mov    rdi,rax
  5acab1:	e8 2c 02 00 00       	call   5acce2
  5acab6:	85 c0                	test   eax,eax
  5acab8:	0f 94 c0             	sete   al
  5acabb:	84 c0                	test   al,al
  5acabd:	0f 85 14 02 00 00    	jne    5accd7
  5acac3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acac7:	48 89 c7             	mov    rdi,rax
  5acaca:	e8 39 d4 f0 ff       	call   4b9f08
  5acacf:	89 c2                	mov    edx,eax
  5acad1:	48 8b 05 f0 19 8e 01 	mov    rax,QWORD PTR [rip+0x18e19f0]        # 1e8e4c8
  5acad8:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5acadf:	89 d6                	mov    esi,edx
  5acae1:	48 89 c7             	mov    rdi,rax
  5acae4:	e8 53 84 f2 ff       	call   4d4f3c
  5acae9:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5acaed:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  5acaf2:	74 28                	je     5acb1c
  5acaf4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5acaf8:	be 00 00 04 00       	mov    esi,0x40000
  5acafd:	48 89 c7             	mov    rdi,rax
  5acb00:	e8 b3 7e f2 ff       	call   4d49b8
  5acb05:	85 c0                	test   eax,eax
  5acb07:	74 13                	je     5acb1c
  5acb09:	83 7d c4 08          	cmp    DWORD PTR [rbp-0x3c],0x8
  5acb0d:	74 0d                	je     5acb1c
  5acb0f:	83 7d c4 09          	cmp    DWORD PTR [rbp-0x3c],0x9
  5acb13:	74 07                	je     5acb1c
  5acb15:	b8 01 00 00 00       	mov    eax,0x1
  5acb1a:	eb 05                	jmp    5acb21
  5acb1c:	b8 00 00 00 00       	mov    eax,0x0
  5acb21:	84 c0                	test   al,al
  5acb23:	0f 85 b1 01 00 00    	jne    5accda
  5acb29:	83 7d c4 02          	cmp    DWORD PTR [rbp-0x3c],0x2
  5acb2d:	0f 85 96 00 00 00    	jne    5acbc9
  5acb33:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acb37:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5acb3d:	83 f8 07             	cmp    eax,0x7
  5acb40:	0f 85 83 00 00 00    	jne    5acbc9
  5acb46:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acb4a:	48 89 c7             	mov    rdi,rax
  5acb4d:	e8 a6 a9 02 00       	call   5d74f8
  5acb52:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5acb56:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5acb5b:	74 56                	je     5acbb3
  5acb5d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5acb61:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5acb64:	48 83 c0 10          	add    rax,0x10
  5acb68:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5acb6b:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  5acb6f:	be 04 00 00 00       	mov    esi,0x4
  5acb74:	48 89 d7             	mov    rdi,rdx
  5acb77:	ff d0                	call   rax
  5acb79:	83 f8 14             	cmp    eax,0x14
  5acb7c:	75 35                	jne    5acbb3
  5acb7e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5acb82:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5acb85:	48 83 c0 18          	add    rax,0x18
  5acb89:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5acb8c:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  5acb90:	0f b6 92 8a 13 00 00 	movzx  edx,BYTE PTR [rdx+0x138a]
  5acb97:	0f be d2             	movsx  edx,dl
  5acb9a:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  5acb9e:	be 42 00 00 00       	mov    esi,0x42
  5acba3:	48 89 cf             	mov    rdi,rcx
  5acba6:	ff d0                	call   rax
  5acba8:	85 c0                	test   eax,eax
  5acbaa:	79 07                	jns    5acbb3
  5acbac:	b8 01 00 00 00       	mov    eax,0x1
  5acbb1:	eb 05                	jmp    5acbb8
  5acbb3:	b8 00 00 00 00       	mov    eax,0x0
  5acbb8:	84 c0                	test   al,al
  5acbba:	74 0d                	je     5acbc9
  5acbbc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acbc0:	8b 80 00 13 00 00    	mov    eax,DWORD PTR [rax+0x1300]
  5acbc6:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  5acbc9:	83 7d c4 08          	cmp    DWORD PTR [rbp-0x3c],0x8
  5acbcd:	74 06                	je     5acbd5
  5acbcf:	83 7d c4 09          	cmp    DWORD PTR [rbp-0x3c],0x9
  5acbd3:	75 12                	jne    5acbe7
  5acbd5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acbd9:	48 05 4c 14 00 00    	add    rax,0x144c
  5acbdf:	48 89 c7             	mov    rdi,rax
  5acbe2:	e8 43 df 02 00       	call   5dab2a
  5acbe7:	83 7d c4 02          	cmp    DWORD PTR [rbp-0x3c],0x2
  5acbeb:	75 1c                	jne    5acc09
  5acbed:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acbf1:	be 17 00 00 00       	mov    esi,0x17
  5acbf6:	48 89 c7             	mov    rdi,rax
  5acbf9:	e8 08 7d f2 ff       	call   4d4906
  5acbfe:	85 c0                	test   eax,eax
  5acc00:	74 07                	je     5acc09
  5acc02:	b8 01 00 00 00       	mov    eax,0x1
  5acc07:	eb 05                	jmp    5acc0e
  5acc09:	b8 00 00 00 00       	mov    eax,0x0
  5acc0e:	84 c0                	test   al,al
  5acc10:	74 0c                	je     5acc1e
  5acc12:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acc16:	48 89 c7             	mov    rdi,rax
  5acc19:	e8 22 ed 00 00       	call   5bb940
  5acc1e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acc22:	48 05 4c 14 00 00    	add    rax,0x144c
  5acc28:	48 89 c7             	mov    rdi,rax
  5acc2b:	e8 dc dd 02 00       	call   5daa0c
  5acc30:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5acc34:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5acc39:	0f 84 9c 00 00 00    	je     5accdb
  5acc3f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5acc43:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  5acc46:	89 10                	mov    DWORD PTR [rax],edx
  5acc48:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5acc4c:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  5acc4f:	89 50 04             	mov    DWORD PTR [rax+0x4],edx
  5acc52:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5acc56:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  5acc59:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  5acc5c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5acc60:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  5acc63:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  5acc66:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5acc6a:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  5acc6d:	89 50 10             	mov    DWORD PTR [rax+0x10],edx
  5acc70:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5acc74:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  5acc77:	89 50 14             	mov    DWORD PTR [rax+0x14],edx
  5acc7a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acc7e:	48 89 c7             	mov    rdi,rax
  5acc81:	e8 68 d2 f0 ff       	call   4b9eee
  5acc86:	85 c0                	test   eax,eax
  5acc88:	0f 95 c0             	setne  al
  5acc8b:	84 c0                	test   al,al
  5acc8d:	74 1c                	je     5accab
  5acc8f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acc93:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5acc99:	89 c2                	mov    edx,eax
  5acc9b:	81 e2 ff ff f7 ff    	and    edx,0xfff7ffff
  5acca1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acca5:	89 90 48 14 00 00    	mov    DWORD PTR [rax+0x1448],edx
  5accab:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5accaf:	48 89 c7             	mov    rdi,rax
  5accb2:	e8 ab 12 02 00       	call   5cdf62
  5accb7:	48 8b 05 aa 12 8e 01 	mov    rax,QWORD PTR [rip+0x18e12aa]        # 1e8df68
  5accbe:	48 89 c7             	mov    rdi,rax
  5accc1:	e8 c4 7d f2 ff       	call   4d4a8a
  5accc6:	89 c2                	mov    edx,eax
  5accc8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acccc:	89 90 e4 18 00 00    	mov    DWORD PTR [rax+0x18e4],edx
  5accd2:	eb 07                	jmp    5accdb
  5accd4:	90                   	nop
  5accd5:	eb 04                	jmp    5accdb
  5accd7:	90                   	nop
  5accd8:	eb 01                	jmp    5accdb
  5accda:	90                   	nop
  5accdb:	48 83 c4 58          	add    rsp,0x58
  5accdf:	5b                   	pop    rbx
  5acce0:	c9                   	leave
  5acce1:	c3                   	ret
# FUNCTION 0x5acce2 0x5ad3f6
  5acce2:	55                   	push   rbp
  5acce3:	48 89 e5             	mov    rbp,rsp
  5acce6:	53                   	push   rbx
  5acce7:	48 81 ec 88 00 00 00 	sub    rsp,0x88
  5accee:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  5accf2:	89 75 94             	mov    DWORD PTR [rbp-0x6c],esi
  5accf5:	89 55 90             	mov    DWORD PTR [rbp-0x70],edx
  5accf8:	89 4d 8c             	mov    DWORD PTR [rbp-0x74],ecx
  5accfb:	44 89 45 88          	mov    DWORD PTR [rbp-0x78],r8d
  5accff:	44 89 4d 84          	mov    DWORD PTR [rbp-0x7c],r9d
  5acd03:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acd07:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5acd0d:	83 f8 05             	cmp    eax,0x5
  5acd10:	75 06                	jne    5acd18
  5acd12:	83 7d 94 09          	cmp    DWORD PTR [rbp-0x6c],0x9
  5acd16:	75 0f                	jne    5acd27
  5acd18:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acd1c:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5acd22:	83 f8 06             	cmp    eax,0x6
  5acd25:	75 0a                	jne    5acd31
  5acd27:	b8 00 00 00 00       	mov    eax,0x0
  5acd2c:	e9 bb 06 00 00       	jmp    5ad3ec
  5acd31:	83 7d 94 08          	cmp    DWORD PTR [rbp-0x6c],0x8
  5acd35:	74 06                	je     5acd3d
  5acd37:	83 7d 94 09          	cmp    DWORD PTR [rbp-0x6c],0x9
  5acd3b:	75 0a                	jne    5acd47
  5acd3d:	b8 01 00 00 00       	mov    eax,0x1
  5acd42:	e9 a5 06 00 00       	jmp    5ad3ec
  5acd47:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acd4b:	48 89 c7             	mov    rdi,rax
  5acd4e:	e8 13 38 02 00       	call   5d0566
  5acd53:	85 c0                	test   eax,eax
  5acd55:	0f 95 c0             	setne  al
  5acd58:	84 c0                	test   al,al
  5acd5a:	74 7e                	je     5acdda
  5acd5c:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  5acd5f:	83 f8 1c             	cmp    eax,0x1c
  5acd62:	77 76                	ja     5acdda
  5acd64:	48 98                	cdqe
  5acd66:	ba 01 00 00 00       	mov    edx,0x1
  5acd6b:	48 89 d3             	mov    rbx,rdx
  5acd6e:	89 c1                	mov    ecx,eax
  5acd70:	48 d3 e3             	shl    rbx,cl
  5acd73:	48 89 d8             	mov    rax,rbx
  5acd76:	25 00 c0 02 14       	and    eax,0x1402c000
  5acd7b:	48 85 c0             	test   rax,rax
  5acd7e:	74 5a                	je     5acdda
  5acd80:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acd84:	48 89 c7             	mov    rdi,rax
  5acd87:	e8 62 d1 f0 ff       	call   4b9eee
  5acd8c:	85 c0                	test   eax,eax
  5acd8e:	0f 95 c0             	setne  al
  5acd91:	84 c0                	test   al,al
  5acd93:	74 3b                	je     5acdd0
  5acd95:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acd99:	48 89 c7             	mov    rdi,rax
  5acd9c:	e8 f3 2d 05 00       	call   5ffb94
  5acda1:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  5acda5:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  5acdaa:	74 24                	je     5acdd0
  5acdac:	48 8b 05 0d 04 8e 01 	mov    rax,QWORD PTR [rip+0x18e040d]        # 1e8d1c0
  5acdb3:	48 8d 88 00 e1 0a 00 	lea    rcx,[rax+0xae100]
  5acdba:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5acdbe:	ba 03 00 00 00       	mov    edx,0x3
  5acdc3:	48 89 ce             	mov    rsi,rcx
  5acdc6:	48 89 c7             	mov    rdi,rax
  5acdc9:	e8 52 ac f3 ff       	call   4e7a20
  5acdce:	85 c0                	test   eax,eax
  5acdd0:	b8 00 00 00 00       	mov    eax,0x0
  5acdd5:	e9 12 06 00 00       	jmp    5ad3ec
  5acdda:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acdde:	48 89 c7             	mov    rdi,rax
  5acde1:	e8 08 d1 f0 ff       	call   4b9eee
  5acde6:	85 c0                	test   eax,eax
  5acde8:	0f 95 c0             	setne  al
  5acdeb:	84 c0                	test   al,al
  5acded:	74 3b                	je     5ace2a
  5acdef:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acdf3:	48 89 c7             	mov    rdi,rax
  5acdf6:	e8 99 2d 05 00       	call   5ffb94
  5acdfb:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  5acdff:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  5ace04:	74 24                	je     5ace2a
  5ace06:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5ace0a:	be 00 10 00 00       	mov    esi,0x1000
  5ace0f:	48 89 c7             	mov    rdi,rax
  5ace12:	e8 a1 7b f2 ff       	call   4d49b8
  5ace17:	85 c0                	test   eax,eax
  5ace19:	0f 95 c0             	setne  al
  5ace1c:	84 c0                	test   al,al
  5ace1e:	74 0a                	je     5ace2a
  5ace20:	b8 00 00 00 00       	mov    eax,0x0
  5ace25:	e9 c2 05 00 00       	jmp    5ad3ec
  5ace2a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ace2e:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ace34:	be a8 00 00 00       	mov    esi,0xa8
  5ace39:	48 89 c7             	mov    rdi,rax
  5ace3c:	e8 f9 79 f2 ff       	call   4d483a
  5ace41:	c1 f8 06             	sar    eax,0x6
  5ace44:	83 f8 02             	cmp    eax,0x2
  5ace47:	0f 94 c0             	sete   al
  5ace4a:	84 c0                	test   al,al
  5ace4c:	74 22                	je     5ace70
  5ace4e:	83 7d 94 12          	cmp    DWORD PTR [rbp-0x6c],0x12
  5ace52:	74 1c                	je     5ace70
  5ace54:	83 7d 94 05          	cmp    DWORD PTR [rbp-0x6c],0x5
  5ace58:	74 16                	je     5ace70
  5ace5a:	83 7d 94 0b          	cmp    DWORD PTR [rbp-0x6c],0xb
  5ace5e:	74 10                	je     5ace70
  5ace60:	83 7d 94 0a          	cmp    DWORD PTR [rbp-0x6c],0xa
  5ace64:	74 0a                	je     5ace70
  5ace66:	b8 00 00 00 00       	mov    eax,0x0
  5ace6b:	e9 7c 05 00 00       	jmp    5ad3ec
  5ace70:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ace74:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ace7a:	be c1 00 00 00       	mov    esi,0xc1
  5ace7f:	48 89 c7             	mov    rdi,rax
  5ace82:	e8 b3 79 f2 ff       	call   4d483a
  5ace87:	83 e0 08             	and    eax,0x8
  5ace8a:	85 c0                	test   eax,eax
  5ace8c:	0f 95 c0             	setne  al
  5ace8f:	84 c0                	test   al,al
  5ace91:	74 2e                	je     5acec1
  5ace93:	83 7d 94 12          	cmp    DWORD PTR [rbp-0x6c],0x12
  5ace97:	74 28                	je     5acec1
  5ace99:	83 7d 94 18          	cmp    DWORD PTR [rbp-0x6c],0x18
  5ace9d:	74 22                	je     5acec1
  5ace9f:	83 7d 94 19          	cmp    DWORD PTR [rbp-0x6c],0x19
  5acea3:	74 1c                	je     5acec1
  5acea5:	83 7d 94 05          	cmp    DWORD PTR [rbp-0x6c],0x5
  5acea9:	74 16                	je     5acec1
  5aceab:	83 7d 94 0b          	cmp    DWORD PTR [rbp-0x6c],0xb
  5aceaf:	74 10                	je     5acec1
  5aceb1:	83 7d 94 0a          	cmp    DWORD PTR [rbp-0x6c],0xa
  5aceb5:	74 0a                	je     5acec1
  5aceb7:	b8 00 00 00 00       	mov    eax,0x0
  5acebc:	e9 2b 05 00 00       	jmp    5ad3ec
  5acec1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acec5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5acecb:	be a8 00 00 00       	mov    esi,0xa8
  5aced0:	48 89 c7             	mov    rdi,rax
  5aced3:	e8 62 79 f2 ff       	call   4d483a
  5aced8:	c1 f8 06             	sar    eax,0x6
  5acedb:	83 f8 01             	cmp    eax,0x1
  5acede:	74 1f                	je     5aceff
  5acee0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acee4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aceea:	be a8 00 00 00       	mov    esi,0xa8
  5aceef:	48 89 c7             	mov    rdi,rax
  5acef2:	e8 43 79 f2 ff       	call   4d483a
  5acef7:	c1 f8 06             	sar    eax,0x6
  5acefa:	83 f8 03             	cmp    eax,0x3
  5acefd:	75 07                	jne    5acf06
  5aceff:	b8 01 00 00 00       	mov    eax,0x1
  5acf04:	eb 05                	jmp    5acf0b
  5acf06:	b8 00 00 00 00       	mov    eax,0x0
  5acf0b:	84 c0                	test   al,al
  5acf0d:	74 0a                	je     5acf19
  5acf0f:	b8 00 00 00 00       	mov    eax,0x0
  5acf14:	e9 d3 04 00 00       	jmp    5ad3ec
  5acf19:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acf1d:	be 14 00 00 00       	mov    esi,0x14
  5acf22:	48 89 c7             	mov    rdi,rax
  5acf25:	e8 dc 79 f2 ff       	call   4d4906
  5acf2a:	85 c0                	test   eax,eax
  5acf2c:	74 0d                	je     5acf3b
  5acf2e:	83 7d 94 15          	cmp    DWORD PTR [rbp-0x6c],0x15
  5acf32:	74 07                	je     5acf3b
  5acf34:	b8 01 00 00 00       	mov    eax,0x1
  5acf39:	eb 05                	jmp    5acf40
  5acf3b:	b8 00 00 00 00       	mov    eax,0x0
  5acf40:	84 c0                	test   al,al
  5acf42:	74 0a                	je     5acf4e
  5acf44:	b8 00 00 00 00       	mov    eax,0x0
  5acf49:	e9 9e 04 00 00       	jmp    5ad3ec
  5acf4e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acf52:	be 17 00 00 00       	mov    esi,0x17
  5acf57:	48 89 c7             	mov    rdi,rax
  5acf5a:	e8 a7 79 f2 ff       	call   4d4906
  5acf5f:	85 c0                	test   eax,eax
  5acf61:	0f 95 c0             	setne  al
  5acf64:	84 c0                	test   al,al
  5acf66:	74 20                	je     5acf88
  5acf68:	83 7d 94 02          	cmp    DWORD PTR [rbp-0x6c],0x2
  5acf6c:	74 06                	je     5acf74
  5acf6e:	83 7d 94 17          	cmp    DWORD PTR [rbp-0x6c],0x17
  5acf72:	75 0a                	jne    5acf7e
  5acf74:	b8 01 00 00 00       	mov    eax,0x1
  5acf79:	e9 6e 04 00 00       	jmp    5ad3ec
  5acf7e:	b8 00 00 00 00       	mov    eax,0x0
  5acf83:	e9 64 04 00 00       	jmp    5ad3ec
  5acf88:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  5acf8b:	83 f8 03             	cmp    eax,0x3
  5acf8e:	74 61                	je     5acff1
  5acf90:	83 f8 03             	cmp    eax,0x3
  5acf93:	7f 0e                	jg     5acfa3
  5acf95:	83 f8 02             	cmp    eax,0x2
  5acf98:	0f 84 2d 03 00 00    	je     5ad2cb
  5acf9e:	e9 44 04 00 00       	jmp    5ad3e7
  5acfa3:	83 e8 06             	sub    eax,0x6
  5acfa6:	83 f8 01             	cmp    eax,0x1
  5acfa9:	0f 87 38 04 00 00    	ja     5ad3e7
  5acfaf:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acfb3:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5acfb9:	85 c0                	test   eax,eax
  5acfbb:	75 16                	jne    5acfd3
  5acfbd:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acfc1:	48 05 4c 14 00 00    	add    rax,0x144c
  5acfc7:	48 89 c7             	mov    rdi,rax
  5acfca:	e8 0b 9f 02 00       	call   5d6eda
  5acfcf:	85 c0                	test   eax,eax
  5acfd1:	7e 07                	jle    5acfda
  5acfd3:	b8 01 00 00 00       	mov    eax,0x1
  5acfd8:	eb 05                	jmp    5acfdf
  5acfda:	b8 00 00 00 00       	mov    eax,0x0
  5acfdf:	84 c0                	test   al,al
  5acfe1:	0f 84 fc 03 00 00    	je     5ad3e3
  5acfe7:	b8 00 00 00 00       	mov    eax,0x0
  5acfec:	e9 fb 03 00 00       	jmp    5ad3ec
  5acff1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acff5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5acffb:	be a8 00 00 00       	mov    esi,0xa8
  5ad000:	48 89 c7             	mov    rdi,rax
  5ad003:	e8 32 78 f2 ff       	call   4d483a
  5ad008:	83 e0 02             	and    eax,0x2
  5ad00b:	85 c0                	test   eax,eax
  5ad00d:	75 37                	jne    5ad046
  5ad00f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad013:	be 00 00 40 00       	mov    esi,0x400000
  5ad018:	48 89 c7             	mov    rdi,rax
  5ad01b:	e8 c2 78 f2 ff       	call   4d48e2
  5ad020:	85 c0                	test   eax,eax
  5ad022:	75 22                	jne    5ad046
  5ad024:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad028:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5ad02f:	98                   	cwde
  5ad030:	89 c6                	mov    esi,eax
  5ad032:	48 8b 05 e7 08 8e 01 	mov    rax,QWORD PTR [rip+0x18e08e7]        # 1e8d920
  5ad039:	48 89 c7             	mov    rdi,rax
  5ad03c:	e8 0f a2 02 00       	call   5d7250
  5ad041:	83 f8 0e             	cmp    eax,0xe
  5ad044:	75 07                	jne    5ad04d
  5ad046:	b8 01 00 00 00       	mov    eax,0x1
  5ad04b:	eb 05                	jmp    5ad052
  5ad04d:	b8 00 00 00 00       	mov    eax,0x0
  5ad052:	84 c0                	test   al,al
  5ad054:	74 32                	je     5ad088
  5ad056:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  5ad059:	25 ff ff 00 00       	and    eax,0xffff
  5ad05e:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  5ad061:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5ad064:	89 c6                	mov    esi,eax
  5ad066:	48 8b 05 b3 08 8e 01 	mov    rax,QWORD PTR [rip+0x18e08b3]        # 1e8d920
  5ad06d:	48 89 c7             	mov    rdi,rax
  5ad070:	e8 db a1 02 00       	call   5d7250
  5ad075:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  5ad078:	83 7d c4 14          	cmp    DWORD PTR [rbp-0x3c],0x14
  5ad07c:	75 0a                	jne    5ad088
  5ad07e:	b8 00 00 00 00       	mov    eax,0x0
  5ad083:	e9 64 03 00 00       	jmp    5ad3ec
  5ad088:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  5ad08b:	25 ff ff 00 00       	and    eax,0xffff
  5ad090:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  5ad093:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  5ad096:	89 c6                	mov    esi,eax
  5ad098:	48 8b 05 81 08 8e 01 	mov    rax,QWORD PTR [rip+0x18e0881]        # 1e8d920
  5ad09f:	48 89 c7             	mov    rdi,rax
  5ad0a2:	e8 a9 a1 02 00       	call   5d7250
  5ad0a7:	83 f8 0e             	cmp    eax,0xe
  5ad0aa:	0f 94 c0             	sete   al
  5ad0ad:	84 c0                	test   al,al
  5ad0af:	0f 84 60 01 00 00    	je     5ad215
  5ad0b5:	48 c7 45 c8 00 00 00 	mov    QWORD PTR [rbp-0x38],0x0
  5ad0bc:	00 
  5ad0bd:	8b 4d 8c             	mov    ecx,DWORD PTR [rbp-0x74]
  5ad0c0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad0c4:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5ad0c7:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad0cb:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5ad0ce:	89 c6                	mov    esi,eax
  5ad0d0:	48 8b 05 11 f9 8d 01 	mov    rax,QWORD PTR [rip+0x18df911]        # 1e8c9e8
  5ad0d7:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5ad0de:	e8 27 43 09 00       	call   64140a
  5ad0e3:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  5ad0e6:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  5ad0ea:	7e 26                	jle    5ad112
  5ad0ec:	48 8b 05 d5 13 8e 01 	mov    rax,QWORD PTR [rip+0x18e13d5]        # 1e8e4c8
  5ad0f3:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5ad0fa:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5ad0fd:	89 d6                	mov    esi,edx
  5ad0ff:	48 89 c7             	mov    rdi,rax
  5ad102:	e8 27 e3 f0 ff       	call   4bb42e
  5ad107:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  5ad10b:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  5ad110:	75 07                	jne    5ad119
  5ad112:	b8 01 00 00 00       	mov    eax,0x1
  5ad117:	eb 05                	jmp    5ad11e
  5ad119:	b8 00 00 00 00       	mov    eax,0x0
  5ad11e:	84 c0                	test   al,al
  5ad120:	74 0a                	je     5ad12c
  5ad122:	b8 00 00 00 00       	mov    eax,0x0
  5ad127:	e9 c0 02 00 00       	jmp    5ad3ec
  5ad12c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5ad130:	48 89 c7             	mov    rdi,rax
  5ad133:	e8 96 77 f2 ff       	call   4d48ce
  5ad138:	89 c6                	mov    esi,eax
  5ad13a:	48 8b 05 6f fe 8d 01 	mov    rax,QWORD PTR [rip+0x18dfe6f]        # 1e8cfb0
  5ad141:	48 89 c7             	mov    rdi,rax
  5ad144:	e8 21 b0 04 00       	call   5f816a
  5ad149:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5ad14d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ad151:	0f b6 40 44          	movzx  eax,BYTE PTR [rax+0x44]
  5ad155:	3c 0e                	cmp    al,0xe
  5ad157:	75 0a                	jne    5ad163
  5ad159:	b8 00 00 00 00       	mov    eax,0x0
  5ad15e:	e9 89 02 00 00       	jmp    5ad3ec
  5ad163:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5ad167:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  5ad16b:	48 8d 4d a4          	lea    rcx,[rbp-0x5c]
  5ad16f:	48 89 ce             	mov    rsi,rcx
  5ad172:	48 89 c7             	mov    rdi,rax
  5ad175:	e8 10 2b 05 00       	call   5ffc8a
  5ad17a:	8b 5d a4             	mov    ebx,DWORD PTR [rbp-0x5c]
  5ad17d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5ad181:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  5ad188:	0f be c0             	movsx  eax,al
  5ad18b:	be 40 00 00 00       	mov    esi,0x40
  5ad190:	89 c7                	mov    edi,eax
  5ad192:	e8 e7 a6 02 00       	call   5d787e
  5ad197:	89 c2                	mov    edx,eax
  5ad199:	89 d0                	mov    eax,edx
  5ad19b:	01 c0                	add    eax,eax
  5ad19d:	01 d0                	add    eax,edx
  5ad19f:	c1 e0 05             	shl    eax,0x5
  5ad1a2:	c1 f8 0a             	sar    eax,0xa
  5ad1a5:	89 da                	mov    edx,ebx
  5ad1a7:	29 c2                	sub    edx,eax
  5ad1a9:	89 d0                	mov    eax,edx
  5ad1ab:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5ad1ae:	8b 5d a0             	mov    ebx,DWORD PTR [rbp-0x60]
  5ad1b1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5ad1b5:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  5ad1bc:	0f be c0             	movsx  eax,al
  5ad1bf:	be 40 00 00 00       	mov    esi,0x40
  5ad1c4:	89 c7                	mov    edi,eax
  5ad1c6:	e8 89 a6 02 00       	call   5d7854
  5ad1cb:	89 c2                	mov    edx,eax
  5ad1cd:	89 d0                	mov    eax,edx
  5ad1cf:	01 c0                	add    eax,eax
  5ad1d1:	01 d0                	add    eax,edx
  5ad1d3:	c1 e0 05             	shl    eax,0x5
  5ad1d6:	c1 f8 0a             	sar    eax,0xa
  5ad1d9:	89 d9                	mov    ecx,ebx
  5ad1db:	29 c1                	sub    ecx,eax
  5ad1dd:	89 c8                	mov    eax,ecx
  5ad1df:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5ad1e2:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad1e6:	48 8d 98 18 01 00 00 	lea    rbx,[rax+0x118]
  5ad1ed:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5ad1f0:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5ad1f3:	b9 01 00 00 00       	mov    ecx,0x1
  5ad1f8:	89 c6                	mov    esi,eax
  5ad1fa:	48 89 df             	mov    rdi,rbx
  5ad1fd:	e8 66 d7 03 00       	call   5ea968
  5ad202:	85 c0                	test   eax,eax
  5ad204:	0f 94 c0             	sete   al
  5ad207:	84 c0                	test   al,al
  5ad209:	74 0a                	je     5ad215
  5ad20b:	b8 00 00 00 00       	mov    eax,0x0
  5ad210:	e9 d7 01 00 00       	jmp    5ad3ec
  5ad215:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  5ad218:	89 c6                	mov    esi,eax
  5ad21a:	48 8b 05 ff 06 8e 01 	mov    rax,QWORD PTR [rip+0x18e06ff]        # 1e8d920
  5ad221:	48 89 c7             	mov    rdi,rax
  5ad224:	e8 27 a0 02 00       	call   5d7250
  5ad229:	83 f8 32             	cmp    eax,0x32
  5ad22c:	0f 94 c0             	sete   al
  5ad22f:	84 c0                	test   al,al
  5ad231:	0f 84 af 01 00 00    	je     5ad3e6
  5ad237:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad23b:	48 89 c7             	mov    rdi,rax
  5ad23e:	e8 51 29 05 00       	call   5ffb94
  5ad243:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5ad247:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5ad24c:	74 73                	je     5ad2c1
  5ad24e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ad252:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5ad258:	85 c0                	test   eax,eax
  5ad25a:	78 65                	js     5ad2c1
  5ad25c:	e8 e7 06 6e 00       	call   c8d948
  5ad261:	8b 4d bc             	mov    ecx,DWORD PTR [rbp-0x44]
  5ad264:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  5ad268:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5ad26f:	00 
  5ad270:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5ad277:	00 
  5ad278:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ad27e:	41 89 c8             	mov    r8d,ecx
  5ad281:	48 89 d1             	mov    rcx,rdx
  5ad284:	48 8d 15 d5 a3 dd 00 	lea    rdx,[rip+0xdda3d5]        # 1387660
  5ad28b:	be 0e 00 00 00       	mov    esi,0xe
  5ad290:	48 89 c7             	mov    rdi,rax
  5ad293:	e8 92 07 6e 00       	call   c8da2a
  5ad298:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ad29c:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5ad2a2:	b9 00 00 00 00       	mov    ecx,0x0
  5ad2a7:	ba 20 00 00 00       	mov    edx,0x20
  5ad2ac:	89 c6                	mov    esi,eax
  5ad2ae:	48 8b 05 33 f7 8d 01 	mov    rax,QWORD PTR [rip+0x18df733]        # 1e8c9e8
  5ad2b5:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5ad2bc:	e8 b9 24 0a 00       	call   64f77a
  5ad2c1:	b8 00 00 00 00       	mov    eax,0x0
  5ad2c6:	e9 21 01 00 00       	jmp    5ad3ec
  5ad2cb:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad2cf:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ad2d5:	83 f8 03             	cmp    eax,0x3
  5ad2d8:	75 0a                	jne    5ad2e4
  5ad2da:	b8 00 00 00 00       	mov    eax,0x0
  5ad2df:	e9 08 01 00 00       	jmp    5ad3ec
  5ad2e4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad2e8:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5ad2ef:	98                   	cwde
  5ad2f0:	89 c6                	mov    esi,eax
  5ad2f2:	48 8b 05 27 06 8e 01 	mov    rax,QWORD PTR [rip+0x18e0627]        # 1e8d920
  5ad2f9:	48 89 c7             	mov    rdi,rax
  5ad2fc:	e8 4f 9f 02 00       	call   5d7250
  5ad301:	83 f8 0e             	cmp    eax,0xe
  5ad304:	75 34                	jne    5ad33a
  5ad306:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad30a:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ad310:	83 f8 0f             	cmp    eax,0xf
  5ad313:	74 1e                	je     5ad333
  5ad315:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad319:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ad31f:	83 f8 0e             	cmp    eax,0xe
  5ad322:	74 0f                	je     5ad333
  5ad324:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad328:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ad32e:	83 f8 10             	cmp    eax,0x10
  5ad331:	75 07                	jne    5ad33a
  5ad333:	b8 01 00 00 00       	mov    eax,0x1
  5ad338:	eb 05                	jmp    5ad33f
  5ad33a:	b8 00 00 00 00       	mov    eax,0x0
  5ad33f:	84 c0                	test   al,al
  5ad341:	74 0a                	je     5ad34d
  5ad343:	b8 00 00 00 00       	mov    eax,0x0
  5ad348:	e9 9f 00 00 00       	jmp    5ad3ec
  5ad34d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad351:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ad357:	be a8 00 00 00       	mov    esi,0xa8
  5ad35c:	48 89 c7             	mov    rdi,rax
  5ad35f:	e8 d6 74 f2 ff       	call   4d483a
  5ad364:	83 e0 02             	and    eax,0x2
  5ad367:	85 c0                	test   eax,eax
  5ad369:	75 15                	jne    5ad380
  5ad36b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad36f:	be 00 00 40 00       	mov    esi,0x400000
  5ad374:	48 89 c7             	mov    rdi,rax
  5ad377:	e8 66 75 f2 ff       	call   4d48e2
  5ad37c:	85 c0                	test   eax,eax
  5ad37e:	74 07                	je     5ad387
  5ad380:	b8 01 00 00 00       	mov    eax,0x1
  5ad385:	eb 05                	jmp    5ad38c
  5ad387:	b8 00 00 00 00       	mov    eax,0x0
  5ad38c:	84 c0                	test   al,al
  5ad38e:	74 07                	je     5ad397
  5ad390:	b8 00 00 00 00       	mov    eax,0x0
  5ad395:	eb 55                	jmp    5ad3ec
  5ad397:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad39b:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ad3a1:	83 f8 05             	cmp    eax,0x5
  5ad3a4:	75 41                	jne    5ad3e7
  5ad3a6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad3aa:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5ad3ad:	85 c0                	test   eax,eax
  5ad3af:	78 2b                	js     5ad3dc
  5ad3b1:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  5ad3b4:	0f b7 c8             	movzx  ecx,ax
  5ad3b7:	48 8b 05 aa 0b 8e 01 	mov    rax,QWORD PTR [rip+0x18e0baa]        # 1e8df68
  5ad3be:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5ad3c1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad3c5:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5ad3c8:	48 98                	cdqe
  5ad3ca:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5ad3d1:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5ad3d5:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  5ad3d8:	39 c1                	cmp    ecx,eax
  5ad3da:	74 0b                	je     5ad3e7
  5ad3dc:	b8 00 00 00 00       	mov    eax,0x0
  5ad3e1:	eb 09                	jmp    5ad3ec
  5ad3e3:	90                   	nop
  5ad3e4:	eb 01                	jmp    5ad3e7
  5ad3e6:	90                   	nop
  5ad3e7:	b8 01 00 00 00       	mov    eax,0x1
  5ad3ec:	48 81 c4 88 00 00 00 	add    rsp,0x88
  5ad3f3:	5b                   	pop    rbx
  5ad3f4:	c9                   	leave
  5ad3f5:	c3                   	ret
# FUNCTION 0x5af3cc 0x5afb19
  5af3cc:	55                   	push   rbp
  5af3cd:	48 89 e5             	mov    rbp,rsp
  5af3d0:	53                   	push   rbx
  5af3d1:	48 83 ec 68          	sub    rsp,0x68
  5af3d5:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  5af3d9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af3dd:	48 05 4c 14 00 00    	add    rax,0x144c
  5af3e3:	48 89 c7             	mov    rdi,rax
  5af3e6:	e8 a3 b6 02 00       	call   5daa8e
  5af3eb:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  5af3ef:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  5af3f4:	74 1e                	je     5af414
  5af3f6:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5af3fa:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af3fe:	48 89 d6             	mov    rsi,rdx
  5af401:	48 89 c7             	mov    rdi,rax
  5af404:	e8 e5 f5 ff ff       	call   5ae9ee
  5af409:	85 c0                	test   eax,eax
  5af40b:	74 07                	je     5af414
  5af40d:	b8 01 00 00 00       	mov    eax,0x1
  5af412:	eb 05                	jmp    5af419
  5af414:	b8 00 00 00 00       	mov    eax,0x0
  5af419:	84 c0                	test   al,al
  5af41b:	0f 84 e7 06 00 00    	je     5afb08
  5af421:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af425:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5af429:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  5af42c:	48 89 88 f0 12 00 00 	mov    QWORD PTR [rax+0x12f0],rcx
  5af433:	48 8b 4a 08          	mov    rcx,QWORD PTR [rdx+0x8]
  5af437:	48 89 88 f8 12 00 00 	mov    QWORD PTR [rax+0x12f8],rcx
  5af43e:	48 8b 52 10          	mov    rdx,QWORD PTR [rdx+0x10]
  5af442:	48 89 90 00 13 00 00 	mov    QWORD PTR [rax+0x1300],rdx
  5af449:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af44d:	48 05 4c 14 00 00    	add    rax,0x144c
  5af453:	48 89 c7             	mov    rdi,rax
  5af456:	e8 71 b6 02 00       	call   5daacc
  5af45b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af45f:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5af463:	48 8b 8a f0 12 00 00 	mov    rcx,QWORD PTR [rdx+0x12f0]
  5af46a:	48 89 88 08 13 00 00 	mov    QWORD PTR [rax+0x1308],rcx
  5af471:	48 8b 8a f8 12 00 00 	mov    rcx,QWORD PTR [rdx+0x12f8]
  5af478:	48 89 88 10 13 00 00 	mov    QWORD PTR [rax+0x1310],rcx
  5af47f:	48 8b 92 00 13 00 00 	mov    rdx,QWORD PTR [rdx+0x1300]
  5af486:	48 89 90 18 13 00 00 	mov    QWORD PTR [rax+0x1318],rdx
  5af48d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af491:	48 89 c7             	mov    rdi,rax
  5af494:	e8 a5 ef ff ff       	call   5ae43e
  5af499:	85 c0                	test   eax,eax
  5af49b:	0f 95 c0             	setne  al
  5af49e:	84 c0                	test   al,al
  5af4a0:	0f 84 65 06 00 00    	je     5afb0b
  5af4a6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af4aa:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5af4ae:	48 8b 8a f0 12 00 00 	mov    rcx,QWORD PTR [rdx+0x12f0]
  5af4b5:	48 89 88 20 13 00 00 	mov    QWORD PTR [rax+0x1320],rcx
  5af4bc:	48 8b 8a f8 12 00 00 	mov    rcx,QWORD PTR [rdx+0x12f8]
  5af4c3:	48 89 88 28 13 00 00 	mov    QWORD PTR [rax+0x1328],rcx
  5af4ca:	48 8b 92 00 13 00 00 	mov    rdx,QWORD PTR [rdx+0x1300]
  5af4d1:	48 89 90 30 13 00 00 	mov    QWORD PTR [rax+0x1330],rdx
  5af4d8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af4dc:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5af4e2:	83 f8 03             	cmp    eax,0x3
  5af4e5:	74 13                	je     5af4fa
  5af4e7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af4eb:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5af4f1:	83 f8 19             	cmp    eax,0x19
  5af4f4:	0f 85 72 04 00 00    	jne    5af96c
  5af4fa:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af4fe:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5af505:	98                   	cwde
  5af506:	0f b7 d0             	movzx  edx,ax
  5af509:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af50d:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5af514:	0f be c0             	movsx  eax,al
  5af517:	25 ff 00 00 00       	and    eax,0xff
  5af51c:	c1 e0 10             	shl    eax,0x10
  5af51f:	01 c2                	add    edx,eax
  5af521:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af525:	0f b6 80 c0 13 00 00 	movzx  eax,BYTE PTR [rax+0x13c0]
  5af52c:	0f b6 c0             	movzx  eax,al
  5af52f:	c1 e0 18             	shl    eax,0x18
  5af532:	01 c2                	add    edx,eax
  5af534:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af538:	89 90 fc 12 00 00    	mov    DWORD PTR [rax+0x12fc],edx
  5af53e:	48 c7 45 c0 00 00 00 	mov    QWORD PTR [rbp-0x40],0x0
  5af545:	00 
  5af546:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af54a:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5af551:	66 85 c0             	test   ax,ax
  5af554:	7e 3c                	jle    5af592
  5af556:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af55a:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5af561:	0f be d0             	movsx  edx,al
  5af564:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af568:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5af56f:	98                   	cwde
  5af570:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5af576:	b9 00 00 00 00       	mov    ecx,0x0
  5af57b:	89 c6                	mov    esi,eax
  5af57d:	48 8b 05 9c e3 8d 01 	mov    rax,QWORD PTR [rip+0x18de39c]        # 1e8d920
  5af584:	48 89 c7             	mov    rdi,rax
  5af587:	e8 b4 0b 11 00       	call   6c0140
  5af58c:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5af590:	eb 3a                	jmp    5af5cc
  5af592:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af596:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5af59d:	0f be d0             	movsx  edx,al
  5af5a0:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af5a4:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5af5ab:	98                   	cwde
  5af5ac:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5af5b2:	b9 00 00 00 00       	mov    ecx,0x0
  5af5b7:	89 c6                	mov    esi,eax
  5af5b9:	48 8b 05 60 e3 8d 01 	mov    rax,QWORD PTR [rip+0x18de360]        # 1e8d920
  5af5c0:	48 89 c7             	mov    rdi,rax
  5af5c3:	e8 78 0b 11 00       	call   6c0140
  5af5c8:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5af5cc:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5af5d1:	74 48                	je     5af61b
  5af5d3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5af5d7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af5da:	48 83 c0 10          	add    rax,0x10
  5af5de:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af5e1:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5af5e5:	be 04 00 00 00       	mov    esi,0x4
  5af5ea:	48 89 d7             	mov    rdi,rdx
  5af5ed:	ff d0                	call   rax
  5af5ef:	83 f8 14             	cmp    eax,0x14
  5af5f2:	75 27                	jne    5af61b
  5af5f4:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5af5f8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af5fb:	48 83 c0 10          	add    rax,0x10
  5af5ff:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af602:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5af606:	be 12 00 00 00       	mov    esi,0x12
  5af60b:	48 89 d7             	mov    rdi,rdx
  5af60e:	ff d0                	call   rax
  5af610:	85 c0                	test   eax,eax
  5af612:	7e 07                	jle    5af61b
  5af614:	b8 01 00 00 00       	mov    eax,0x1
  5af619:	eb 05                	jmp    5af620
  5af61b:	b8 00 00 00 00       	mov    eax,0x0
  5af620:	84 c0                	test   al,al
  5af622:	0f 84 25 02 00 00    	je     5af84d
  5af628:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af62c:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5af633:	0f be d8             	movsx  ebx,al
  5af636:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5af63a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af63d:	48 83 c0 10          	add    rax,0x10
  5af641:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af644:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5af648:	be 12 00 00 00       	mov    esi,0x12
  5af64d:	48 89 d7             	mov    rdi,rdx
  5af650:	ff d0                	call   rax
  5af652:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5af658:	b9 00 00 00 00       	mov    ecx,0x0
  5af65d:	89 da                	mov    edx,ebx
  5af65f:	89 c6                	mov    esi,eax
  5af661:	48 8b 05 b8 e2 8d 01 	mov    rax,QWORD PTR [rip+0x18de2b8]        # 1e8d920
  5af668:	48 89 c7             	mov    rdi,rax
  5af66b:	e8 d0 0a 11 00       	call   6c0140
  5af670:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  5af674:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  5af679:	0f 84 94 01 00 00    	je     5af813
  5af67f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5af683:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af686:	48 83 c0 20          	add    rax,0x20
  5af68a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af68d:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5af691:	0f b6 92 8a 13 00 00 	movzx  edx,BYTE PTR [rdx+0x138a]
  5af698:	0f be d2             	movsx  edx,dl
  5af69b:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  5af69f:	48 8b 5d c8          	mov    rbx,QWORD PTR [rbp-0x38]
  5af6a3:	be 10 00 00 00       	mov    esi,0x10
  5af6a8:	48 89 df             	mov    rdi,rbx
  5af6ab:	ff d0                	call   rax
  5af6ad:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5af6b0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5af6b4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af6b7:	48 83 c0 18          	add    rax,0x18
  5af6bb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af6be:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5af6c2:	0f b6 92 8a 13 00 00 	movzx  edx,BYTE PTR [rdx+0x138a]
  5af6c9:	0f be d2             	movsx  edx,dl
  5af6cc:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  5af6d0:	be 11 00 00 00       	mov    esi,0x11
  5af6d5:	48 89 cf             	mov    rdi,rcx
  5af6d8:	ff d0                	call   rax
  5af6da:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  5af6dd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af6e1:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5af6e8:	0f be d0             	movsx  edx,al
  5af6eb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af6ef:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5af6f2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5af6f6:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5af6fc:	b9 00 00 00 00       	mov    ecx,0x0
  5af701:	89 de                	mov    esi,ebx
  5af703:	48 89 c7             	mov    rdi,rax
  5af706:	e8 31 b1 0f 00       	call   6aa83c
  5af70b:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5af70e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af712:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5af719:	0f be d0             	movsx  edx,al
  5af71c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af720:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5af723:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5af727:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5af72d:	b9 01 00 00 00       	mov    ecx,0x1
  5af732:	89 de                	mov    esi,ebx
  5af734:	48 89 c7             	mov    rdi,rax
  5af737:	e8 00 b1 0f 00       	call   6aa83c
  5af73c:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5af73f:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  5af743:	7e 20                	jle    5af765
  5af745:	f3 0f 2a 45 d0       	cvtsi2ss xmm0,DWORD PTR [rbp-0x30]
  5af74a:	f3 0f 2a 4d d8       	cvtsi2ss xmm1,DWORD PTR [rbp-0x28]
  5af74f:	f3 0f 5e c1          	divss  xmm0,xmm1
  5af753:	f3 0f 10 0d 4d 42 de 	movss  xmm1,DWORD PTR [rip+0xde424d]        # 13939a8
  5af75a:	00 
  5af75b:	f3 0f 59 c1          	mulss  xmm0,xmm1
  5af75f:	f3 0f 2c c0          	cvttss2si eax,xmm0
  5af763:	eb 05                	jmp    5af76a
  5af765:	b8 00 00 00 00       	mov    eax,0x0
  5af76a:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5af76d:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  5af771:	7e 20                	jle    5af793
  5af773:	f3 0f 2a 45 d4       	cvtsi2ss xmm0,DWORD PTR [rbp-0x2c]
  5af778:	f3 0f 2a 4d dc       	cvtsi2ss xmm1,DWORD PTR [rbp-0x24]
  5af77d:	f3 0f 5e c1          	divss  xmm0,xmm1
  5af781:	f3 0f 10 0d 1f 42 de 	movss  xmm1,DWORD PTR [rip+0xde421f]        # 13939a8
  5af788:	00 
  5af789:	f3 0f 59 c1          	mulss  xmm0,xmm1
  5af78d:	f3 0f 2c c0          	cvttss2si eax,xmm0
  5af791:	eb 05                	jmp    5af798
  5af793:	b8 00 00 00 00       	mov    eax,0x0
  5af798:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5af79b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af79f:	0f b6 80 40 14 00 00 	movzx  eax,BYTE PTR [rax+0x1440]
  5af7a6:	0f be c0             	movsx  eax,al
  5af7a9:	0f b6 d0             	movzx  edx,al
  5af7ac:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af7b0:	0f b6 80 41 14 00 00 	movzx  eax,BYTE PTR [rax+0x1441]
  5af7b7:	0f b6 c0             	movzx  eax,al
  5af7ba:	c1 e0 08             	shl    eax,0x8
  5af7bd:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  5af7c0:	8b 4d e0             	mov    ecx,DWORD PTR [rbp-0x20]
  5af7c3:	ba 67 66 66 66       	mov    edx,0x66666667
  5af7c8:	89 c8                	mov    eax,ecx
  5af7ca:	f7 ea                	imul   edx
  5af7cc:	c1 fa 02             	sar    edx,0x2
  5af7cf:	89 c8                	mov    eax,ecx
  5af7d1:	c1 f8 1f             	sar    eax,0x1f
  5af7d4:	89 d1                	mov    ecx,edx
  5af7d6:	29 c1                	sub    ecx,eax
  5af7d8:	89 c8                	mov    eax,ecx
  5af7da:	25 ff 00 00 00       	and    eax,0xff
  5af7df:	c1 e0 10             	shl    eax,0x10
  5af7e2:	01 c3                	add    ebx,eax
  5af7e4:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  5af7e7:	ba 67 66 66 66       	mov    edx,0x66666667
  5af7ec:	89 c8                	mov    eax,ecx
  5af7ee:	f7 ea                	imul   edx
  5af7f0:	c1 fa 02             	sar    edx,0x2
  5af7f3:	89 c8                	mov    eax,ecx
  5af7f5:	c1 f8 1f             	sar    eax,0x1f
  5af7f8:	89 d1                	mov    ecx,edx
  5af7fa:	29 c1                	sub    ecx,eax
  5af7fc:	89 c8                	mov    eax,ecx
  5af7fe:	c1 e0 18             	shl    eax,0x18
  5af801:	8d 14 03             	lea    edx,[rbx+rax*1]
  5af804:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af808:	89 90 00 13 00 00    	mov    DWORD PTR [rax+0x1300],edx
  5af80e:	e9 bb 00 00 00       	jmp    5af8ce
  5af813:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af817:	0f b6 80 40 14 00 00 	movzx  eax,BYTE PTR [rax+0x1440]
  5af81e:	0f be c0             	movsx  eax,al
  5af821:	0f b6 d0             	movzx  edx,al
  5af824:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af828:	0f b6 80 41 14 00 00 	movzx  eax,BYTE PTR [rax+0x1441]
  5af82f:	0f b6 c0             	movzx  eax,al
  5af832:	c1 e0 08             	shl    eax,0x8
  5af835:	8d 04 02             	lea    eax,[rdx+rax*1]
  5af838:	8d 90 00 00 0a 0a    	lea    edx,[rax+0xa0a0000]
  5af83e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af842:	89 90 00 13 00 00    	mov    DWORD PTR [rax+0x1300],edx
  5af848:	e9 81 00 00 00       	jmp    5af8ce
  5af84d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af851:	0f b6 80 40 14 00 00 	movzx  eax,BYTE PTR [rax+0x1440]
  5af858:	0f be c0             	movsx  eax,al
  5af85b:	0f b6 d0             	movzx  edx,al
  5af85e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af862:	0f b6 80 41 14 00 00 	movzx  eax,BYTE PTR [rax+0x1441]
  5af869:	0f b6 c0             	movzx  eax,al
  5af86c:	c1 e0 08             	shl    eax,0x8
  5af86f:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  5af872:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af876:	8b 88 98 13 00 00    	mov    ecx,DWORD PTR [rax+0x1398]
  5af87c:	ba 67 66 66 66       	mov    edx,0x66666667
  5af881:	89 c8                	mov    eax,ecx
  5af883:	f7 ea                	imul   edx
  5af885:	c1 fa 02             	sar    edx,0x2
  5af888:	89 c8                	mov    eax,ecx
  5af88a:	c1 f8 1f             	sar    eax,0x1f
  5af88d:	89 d1                	mov    ecx,edx
  5af88f:	29 c1                	sub    ecx,eax
  5af891:	89 c8                	mov    eax,ecx
  5af893:	25 ff 00 00 00       	and    eax,0xff
  5af898:	c1 e0 10             	shl    eax,0x10
  5af89b:	01 c3                	add    ebx,eax
  5af89d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af8a1:	8b 88 9c 13 00 00    	mov    ecx,DWORD PTR [rax+0x139c]
  5af8a7:	ba 67 66 66 66       	mov    edx,0x66666667
  5af8ac:	89 c8                	mov    eax,ecx
  5af8ae:	f7 ea                	imul   edx
  5af8b0:	c1 fa 02             	sar    edx,0x2
  5af8b3:	89 c8                	mov    eax,ecx
  5af8b5:	c1 f8 1f             	sar    eax,0x1f
  5af8b8:	89 d1                	mov    ecx,edx
  5af8ba:	29 c1                	sub    ecx,eax
  5af8bc:	89 c8                	mov    eax,ecx
  5af8be:	c1 e0 18             	shl    eax,0x18
  5af8c1:	8d 14 03             	lea    edx,[rbx+rax*1]
  5af8c4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af8c8:	89 90 00 13 00 00    	mov    DWORD PTR [rax+0x1300],edx
  5af8ce:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af8d2:	c7 80 04 13 00 00 00 	mov    DWORD PTR [rax+0x1304],0x0
  5af8d9:	00 00 00 
  5af8dc:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af8e0:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5af8e7:	66 85 c0             	test   ax,ax
  5af8ea:	7e 34                	jle    5af920
  5af8ec:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af8f0:	0f b7 80 94 13 00 00 	movzx  eax,WORD PTR [rax+0x1394]
  5af8f7:	98                   	cwde
  5af8f8:	25 ff ff 00 00       	and    eax,0xffff
  5af8fd:	8d 90 00 00 00 40    	lea    edx,[rax+0x40000000]
  5af903:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af907:	0f b6 80 96 13 00 00 	movzx  eax,BYTE PTR [rax+0x1396]
  5af90e:	0f b6 c0             	movzx  eax,al
  5af911:	c1 e0 10             	shl    eax,0x10
  5af914:	01 c2                	add    edx,eax
  5af916:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af91a:	89 90 04 13 00 00    	mov    DWORD PTR [rax+0x1304],edx
  5af920:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af924:	48 89 c7             	mov    rdi,rax
  5af927:	e8 a4 7c 02 00       	call   5d75d0
  5af92c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af930:	48 89 c7             	mov    rdi,rax
  5af933:	e8 b6 a5 f0 ff       	call   4b9eee
  5af938:	85 c0                	test   eax,eax
  5af93a:	74 16                	je     5af952
  5af93c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af940:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5af946:	83 f8 19             	cmp    eax,0x19
  5af949:	75 07                	jne    5af952
  5af94b:	b8 01 00 00 00       	mov    eax,0x1
  5af950:	eb 05                	jmp    5af957
  5af952:	b8 00 00 00 00       	mov    eax,0x0
  5af957:	84 c0                	test   al,al
  5af959:	74 11                	je     5af96c
  5af95b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af95f:	be 00 00 00 00       	mov    esi,0x0
  5af964:	48 89 c7             	mov    rdi,rax
  5af967:	e8 ee e7 01 00       	call   5ce15a
  5af96c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af970:	48 89 c7             	mov    rdi,rax
  5af973:	e8 76 a5 f0 ff       	call   4b9eee
  5af978:	85 c0                	test   eax,eax
  5af97a:	75 34                	jne    5af9b0
  5af97c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af980:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5af986:	83 f8 02             	cmp    eax,0x2
  5af989:	74 1e                	je     5af9a9
  5af98b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af98f:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5af995:	83 f8 12             	cmp    eax,0x12
  5af998:	74 0f                	je     5af9a9
  5af99a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af99e:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5af9a4:	83 f8 18             	cmp    eax,0x18
  5af9a7:	75 07                	jne    5af9b0
  5af9a9:	b8 01 00 00 00       	mov    eax,0x1
  5af9ae:	eb 05                	jmp    5af9b5
  5af9b0:	b8 00 00 00 00       	mov    eax,0x0
  5af9b5:	84 c0                	test   al,al
  5af9b7:	74 26                	je     5af9df
  5af9b9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af9bd:	48 05 c0 01 00 00    	add    rax,0x1c0
  5af9c3:	be 99 00 00 00       	mov    esi,0x99
  5af9c8:	48 89 c7             	mov    rdi,rax
  5af9cb:	e8 6a 4e f2 ff       	call   4d483a
  5af9d0:	89 c2                	mov    edx,eax
  5af9d2:	c1 e2 10             	shl    edx,0x10
  5af9d5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af9d9:	89 90 fc 12 00 00    	mov    DWORD PTR [rax+0x12fc],edx
  5af9df:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af9e3:	48 89 c7             	mov    rdi,rax
  5af9e6:	e8 03 a5 f0 ff       	call   4b9eee
  5af9eb:	85 c0                	test   eax,eax
  5af9ed:	0f 95 c0             	setne  al
  5af9f0:	84 c0                	test   al,al
  5af9f2:	0f 84 a7 00 00 00    	je     5afa9f
  5af9f8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af9fc:	48 89 c7             	mov    rdi,rax
  5af9ff:	e8 90 01 05 00       	call   5ffb94
  5afa04:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5afa08:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5afa0d:	0f 84 fb 00 00 00    	je     5afb0e
  5afa13:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5afa17:	8b 98 20 5b 00 00    	mov    ebx,DWORD PTR [rax+0x5b20]
  5afa1d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa21:	48 89 c7             	mov    rdi,rax
  5afa24:	e8 a1 a4 f0 ff       	call   4b9eca
  5afa29:	39 c3                	cmp    ebx,eax
  5afa2b:	0f 95 c0             	setne  al
  5afa2e:	84 c0                	test   al,al
  5afa30:	0f 84 db 00 00 00    	je     5afb11
  5afa36:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa3a:	8b b0 04 13 00 00    	mov    esi,DWORD PTR [rax+0x1304]
  5afa40:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa44:	8b 98 00 13 00 00    	mov    ebx,DWORD PTR [rax+0x1300]
  5afa4a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa4e:	44 8b 80 fc 12 00 00 	mov    r8d,DWORD PTR [rax+0x12fc]
  5afa55:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa59:	8b b8 f8 12 00 00    	mov    edi,DWORD PTR [rax+0x12f8]
  5afa5f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa63:	8b 88 f4 12 00 00    	mov    ecx,DWORD PTR [rax+0x12f4]
  5afa69:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa6d:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5afa73:	0f b6 d0             	movzx  edx,al
  5afa76:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa7a:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  5afa7e:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5afa81:	45 89 c1             	mov    r9d,r8d
  5afa84:	41 89 f8             	mov    r8d,edi
  5afa87:	48 89 c6             	mov    rsi,rax
  5afa8a:	48 8b 05 57 cf 8d 01 	mov    rax,QWORD PTR [rip+0x18dcf57]        # 1e8c9e8
  5afa91:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5afa98:	e8 bd 98 09 00       	call   64935a
  5afa9d:	eb 73                	jmp    5afb12
  5afa9f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afaa3:	8b b0 04 13 00 00    	mov    esi,DWORD PTR [rax+0x1304]
  5afaa9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afaad:	8b 98 00 13 00 00    	mov    ebx,DWORD PTR [rax+0x1300]
  5afab3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afab7:	44 8b 80 fc 12 00 00 	mov    r8d,DWORD PTR [rax+0x12fc]
  5afabe:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afac2:	8b b8 f8 12 00 00    	mov    edi,DWORD PTR [rax+0x12f8]
  5afac8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afacc:	8b 88 f4 12 00 00    	mov    ecx,DWORD PTR [rax+0x12f4]
  5afad2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afad6:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5afadc:	0f b6 d0             	movzx  edx,al
  5afadf:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afae3:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  5afae7:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5afaea:	45 89 c1             	mov    r9d,r8d
  5afaed:	41 89 f8             	mov    r8d,edi
  5afaf0:	48 89 c6             	mov    rsi,rax
  5afaf3:	48 8b 05 ee ce 8d 01 	mov    rax,QWORD PTR [rip+0x18dceee]        # 1e8c9e8
  5afafa:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5afb01:	e8 54 98 09 00       	call   64935a
  5afb06:	eb 0a                	jmp    5afb12
  5afb08:	90                   	nop
  5afb09:	eb 07                	jmp    5afb12
  5afb0b:	90                   	nop
  5afb0c:	eb 04                	jmp    5afb12
  5afb0e:	90                   	nop
  5afb0f:	eb 01                	jmp    5afb12
  5afb11:	90                   	nop
  5afb12:	48 83 c4 68          	add    rsp,0x68
  5afb16:	5b                   	pop    rbx
  5afb17:	c9                   	leave
  5afb18:	c3                   	ret
# FUNCTION 0x5b6276 0x5b63df
  5b6276:	55                   	push   rbp
  5b6277:	48 89 e5             	mov    rbp,rsp
  5b627a:	53                   	push   rbx
  5b627b:	48 83 ec 58          	sub    rsp,0x58
  5b627f:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  5b6283:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b6287:	48 89 c7             	mov    rdi,rax
  5b628a:	e8 5f 3c f0 ff       	call   4b9eee
  5b628f:	85 c0                	test   eax,eax
  5b6291:	0f 95 c0             	setne  al
  5b6294:	84 c0                	test   al,al
  5b6296:	0f 84 0a 01 00 00    	je     5b63a6
  5b629c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b62a0:	48 89 c7             	mov    rdi,rax
  5b62a3:	e8 ec 98 04 00       	call   5ffb94
  5b62a8:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5b62ac:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b62b0:	0f b6 80 2c 5b 00 00 	movzx  eax,BYTE PTR [rax+0x5b2c]
  5b62b7:	3c ff                	cmp    al,0xff
  5b62b9:	74 30                	je     5b62eb
  5b62bb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b62bf:	0f b6 80 2c 5b 00 00 	movzx  eax,BYTE PTR [rax+0x5b2c]
  5b62c6:	3c 03                	cmp    al,0x3
  5b62c8:	7f 21                	jg     5b62eb
  5b62ca:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b62ce:	8b 98 24 5b 00 00    	mov    ebx,DWORD PTR [rax+0x5b24]
  5b62d4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b62d8:	48 89 c7             	mov    rdi,rax
  5b62db:	e8 ea 3b f0 ff       	call   4b9eca
  5b62e0:	39 c3                	cmp    ebx,eax
  5b62e2:	75 07                	jne    5b62eb
  5b62e4:	b8 01 00 00 00       	mov    eax,0x1
  5b62e9:	eb 05                	jmp    5b62f0
  5b62eb:	b8 00 00 00 00       	mov    eax,0x0
  5b62f0:	84 c0                	test   al,al
  5b62f2:	0f 84 ae 00 00 00    	je     5b63a6
  5b62f8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b62fc:	8b 88 20 5b 00 00    	mov    ecx,DWORD PTR [rax+0x5b20]
  5b6302:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b6306:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5b6309:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b630d:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5b6310:	89 c6                	mov    esi,eax
  5b6312:	48 8b 05 cf 66 8d 01 	mov    rax,QWORD PTR [rip+0x18d66cf]        # 1e8c9e8
  5b6319:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5b6320:	e8 e5 b0 08 00       	call   64140a
  5b6325:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5b6328:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  5b632c:	7e 78                	jle    5b63a6
  5b632e:	48 8b 05 93 81 8d 01 	mov    rax,QWORD PTR [rip+0x18d8193]        # 1e8e4c8
  5b6335:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b633c:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5b633f:	89 d6                	mov    esi,edx
  5b6341:	48 89 c7             	mov    rdi,rax
  5b6344:	e8 e5 50 f0 ff       	call   4bb42e
  5b6349:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5b634d:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5b6352:	74 40                	je     5b6394
  5b6354:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5b6358:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5b635f:	00 
  5b6360:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5b6367:	00 
  5b6368:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b636f:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b6375:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b637b:	b9 00 00 00 00       	mov    ecx,0x0
  5b6380:	ba 00 00 00 00       	mov    edx,0x0
  5b6385:	be 01 00 00 00       	mov    esi,0x1
  5b638a:	48 89 c7             	mov    rdi,rax
  5b638d:	e8 c0 66 ff ff       	call   5aca52
  5b6392:	eb 12                	jmp    5b63a6
  5b6394:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b6398:	48 05 20 5b 00 00    	add    rax,0x5b20
  5b639e:	48 89 c7             	mov    rdi,rax
  5b63a1:	e8 0e aa f5 ff       	call   510db4
  5b63a6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b63aa:	c7 80 b0 18 00 00 00 	mov    DWORD PTR [rax+0x18b0],0x0
  5b63b1:	00 00 00 
  5b63b4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b63b8:	c7 80 c4 18 00 00 00 	mov    DWORD PTR [rax+0x18c4],0x0
  5b63bf:	00 00 00 
  5b63c2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b63c6:	be 00 00 00 00       	mov    esi,0x0
  5b63cb:	48 89 c7             	mov    rdi,rax
  5b63ce:	e8 f3 4a ff ff       	call   5aaec6
  5b63d3:	b8 01 00 00 00       	mov    eax,0x1
  5b63d8:	48 83 c4 58          	add    rsp,0x58
  5b63dc:	5b                   	pop    rbx
  5b63dd:	c9                   	leave
  5b63de:	c3                   	ret
# FUNCTION 0x5ab1b0 0x5aca52
  5ab1b0:	55                   	push   rbp
  5ab1b1:	48 89 e5             	mov    rbp,rsp
  5ab1b4:	41 55                	push   r13
  5ab1b6:	41 54                	push   r12
  5ab1b8:	53                   	push   rbx
  5ab1b9:	48 81 ec a8 01 00 00 	sub    rsp,0x1a8
  5ab1c0:	48 89 bd 78 fe ff ff 	mov    QWORD PTR [rbp-0x188],rdi
  5ab1c7:	89 b5 74 fe ff ff    	mov    DWORD PTR [rbp-0x18c],esi
  5ab1cd:	48 89 95 68 fe ff ff 	mov    QWORD PTR [rbp-0x198],rdx
  5ab1d4:	48 89 8d 60 fe ff ff 	mov    QWORD PTR [rbp-0x1a0],rcx
  5ab1db:	4c 89 85 58 fe ff ff 	mov    QWORD PTR [rbp-0x1a8],r8
  5ab1e2:	44 89 8d 54 fe ff ff 	mov    DWORD PTR [rbp-0x1ac],r9d
  5ab1e9:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab1f0:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5ab1f6:	25 00 00 00 04       	and    eax,0x4000000
  5ab1fb:	85 c0                	test   eax,eax
  5ab1fd:	74 0a                	je     5ab209
  5ab1ff:	b8 00 00 00 00       	mov    eax,0x0
  5ab204:	e9 3b 18 00 00       	jmp    5aca44
  5ab209:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab210:	be 14 00 00 00       	mov    esi,0x14
  5ab215:	48 89 c7             	mov    rdi,rax
  5ab218:	e8 e9 96 f2 ff       	call   4d4906
  5ab21d:	85 c0                	test   eax,eax
  5ab21f:	0f 95 c0             	setne  al
  5ab222:	84 c0                	test   al,al
  5ab224:	74 0a                	je     5ab230
  5ab226:	b8 00 00 00 00       	mov    eax,0x0
  5ab22b:	e9 14 18 00 00       	jmp    5aca44
  5ab230:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab237:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ab23d:	83 f8 05             	cmp    eax,0x5
  5ab240:	74 12                	je     5ab254
  5ab242:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab249:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ab24f:	83 f8 06             	cmp    eax,0x6
  5ab252:	75 1c                	jne    5ab270
  5ab254:	83 bd 74 fe ff ff 0d 	cmp    DWORD PTR [rbp-0x18c],0xd
  5ab25b:	75 09                	jne    5ab266
  5ab25d:	83 bd 54 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1ac],0x0
  5ab264:	75 0a                	jne    5ab270
  5ab266:	b8 00 00 00 00       	mov    eax,0x0
  5ab26b:	e9 d4 17 00 00       	jmp    5aca44
  5ab270:	48 8b 05 f1 2c 8e 01 	mov    rax,QWORD PTR [rip+0x18e2cf1]        # 1e8df68
  5ab277:	48 89 c7             	mov    rdi,rax
  5ab27a:	e8 0b 98 f2 ff       	call   4d4a8a
  5ab27f:	89 c2                	mov    edx,eax
  5ab281:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab288:	89 90 e4 18 00 00    	mov    DWORD PTR [rax+0x18e4],edx
  5ab28e:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab295:	48 89 c7             	mov    rdi,rax
  5ab298:	e8 c5 2c 02 00       	call   5cdf62
  5ab29d:	48 c7 85 10 ff ff ff 	mov    QWORD PTR [rbp-0xf0],0x0
  5ab2a4:	00 00 00 00 
  5ab2a8:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab2af:	48 89 c7             	mov    rdi,rax
  5ab2b2:	e8 51 ec f0 ff       	call   4b9f08
  5ab2b7:	85 c0                	test   eax,eax
  5ab2b9:	0f 9f c0             	setg   al
  5ab2bc:	84 c0                	test   al,al
  5ab2be:	74 30                	je     5ab2f0
  5ab2c0:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab2c7:	48 89 c7             	mov    rdi,rax
  5ab2ca:	e8 39 ec f0 ff       	call   4b9f08
  5ab2cf:	89 c2                	mov    edx,eax
  5ab2d1:	48 8b 05 f0 31 8e 01 	mov    rax,QWORD PTR [rip+0x18e31f0]        # 1e8e4c8
  5ab2d8:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5ab2df:	89 d6                	mov    esi,edx
  5ab2e1:	48 89 c7             	mov    rdi,rax
  5ab2e4:	e8 53 9c f2 ff       	call   4d4f3c
  5ab2e9:	48 89 85 10 ff ff ff 	mov    QWORD PTR [rbp-0xf0],rax
  5ab2f0:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5ab2f7:	00 00 00 
  5ab2fa:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  5ab301:	89 85 1c ff ff ff    	mov    DWORD PTR [rbp-0xe4],eax
  5ab307:	48 8b 85 60 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a0]
  5ab30e:	89 85 20 ff ff ff    	mov    DWORD PTR [rbp-0xe0],eax
  5ab314:	48 8b 85 58 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a8]
  5ab31b:	89 85 24 ff ff ff    	mov    DWORD PTR [rbp-0xdc],eax
  5ab321:	8b 85 74 fe ff ff    	mov    eax,DWORD PTR [rbp-0x18c]
  5ab327:	83 f8 14             	cmp    eax,0x14
  5ab32a:	0f 87 be 16 00 00    	ja     5ac9ee
  5ab330:	89 c0                	mov    eax,eax
  5ab332:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  5ab339:	00 
  5ab33a:	48 8d 05 cb c2 dd 00 	lea    rax,[rip+0xddc2cb]        # 138760c
  5ab341:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  5ab344:	48 63 d0             	movsxd rdx,eax
  5ab347:	48 8d 05 be c2 dd 00 	lea    rax,[rip+0xddc2be]        # 138760c
  5ab34e:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5ab352:	ff e0                	jmp    rax
  5ab354:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab35b:	be 0d 00 00 00       	mov    esi,0xd
  5ab360:	48 89 c7             	mov    rdi,rax
  5ab363:	e8 9e 95 f2 ff       	call   4d4906
  5ab368:	85 c0                	test   eax,eax
  5ab36a:	0f 85 90 00 00 00    	jne    5ab400
  5ab370:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab377:	be 11 00 00 00       	mov    esi,0x11
  5ab37c:	48 89 c7             	mov    rdi,rax
  5ab37f:	e8 82 95 f2 ff       	call   4d4906
  5ab384:	85 c0                	test   eax,eax
  5ab386:	75 78                	jne    5ab400
  5ab388:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab38f:	be 01 00 00 00       	mov    esi,0x1
  5ab394:	48 89 c7             	mov    rdi,rax
  5ab397:	e8 6a 95 f2 ff       	call   4d4906
  5ab39c:	85 c0                	test   eax,eax
  5ab39e:	75 60                	jne    5ab400
  5ab3a0:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab3a7:	be 14 00 00 00       	mov    esi,0x14
  5ab3ac:	48 89 c7             	mov    rdi,rax
  5ab3af:	e8 52 95 f2 ff       	call   4d4906
  5ab3b4:	85 c0                	test   eax,eax
  5ab3b6:	75 48                	jne    5ab400
  5ab3b8:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab3bf:	be 1b 00 00 00       	mov    esi,0x1b
  5ab3c4:	48 89 c7             	mov    rdi,rax
  5ab3c7:	e8 3a 95 f2 ff       	call   4d4906
  5ab3cc:	85 c0                	test   eax,eax
  5ab3ce:	74 18                	je     5ab3e8
  5ab3d0:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab3d7:	be 01 00 00 00       	mov    esi,0x1
  5ab3dc:	48 89 c7             	mov    rdi,rax
  5ab3df:	e8 20 3f 02 00       	call   5cf304
  5ab3e4:	85 c0                	test   eax,eax
  5ab3e6:	75 18                	jne    5ab400
  5ab3e8:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab3ef:	be 1c 00 00 00       	mov    esi,0x1c
  5ab3f4:	48 89 c7             	mov    rdi,rax
  5ab3f7:	e8 0a 95 f2 ff       	call   4d4906
  5ab3fc:	85 c0                	test   eax,eax
  5ab3fe:	74 07                	je     5ab407
  5ab400:	b8 01 00 00 00       	mov    eax,0x1
  5ab405:	eb 05                	jmp    5ab40c
  5ab407:	b8 00 00 00 00       	mov    eax,0x0
  5ab40c:	84 c0                	test   al,al
  5ab40e:	0f 84 94 15 00 00    	je     5ac9a8
  5ab414:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab41b:	48 89 c7             	mov    rdi,rax
  5ab41e:	e8 53 ae 00 00       	call   5b6276
  5ab423:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5ab42a:	00 00 00 
  5ab42d:	e9 bc 15 00 00       	jmp    5ac9ee
  5ab432:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab439:	be 07 00 00 00       	mov    esi,0x7
  5ab43e:	48 89 c7             	mov    rdi,rax
  5ab441:	e8 c0 94 f2 ff       	call   4d4906
  5ab446:	85 c0                	test   eax,eax
  5ab448:	0f 85 a3 01 00 00    	jne    5ab5f1
  5ab44e:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab455:	be 08 00 00 00       	mov    esi,0x8
  5ab45a:	48 89 c7             	mov    rdi,rax
  5ab45d:	e8 a4 94 f2 ff       	call   4d4906
  5ab462:	85 c0                	test   eax,eax
  5ab464:	0f 85 87 01 00 00    	jne    5ab5f1
  5ab46a:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab471:	be 0d 00 00 00       	mov    esi,0xd
  5ab476:	48 89 c7             	mov    rdi,rax
  5ab479:	e8 88 94 f2 ff       	call   4d4906
  5ab47e:	85 c0                	test   eax,eax
  5ab480:	0f 85 6b 01 00 00    	jne    5ab5f1
  5ab486:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab48d:	be 11 00 00 00       	mov    esi,0x11
  5ab492:	48 89 c7             	mov    rdi,rax
  5ab495:	e8 6c 94 f2 ff       	call   4d4906
  5ab49a:	85 c0                	test   eax,eax
  5ab49c:	0f 85 4f 01 00 00    	jne    5ab5f1
  5ab4a2:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab4a9:	be 0f 00 00 00       	mov    esi,0xf
  5ab4ae:	48 89 c7             	mov    rdi,rax
  5ab4b1:	e8 50 94 f2 ff       	call   4d4906
  5ab4b6:	85 c0                	test   eax,eax
  5ab4b8:	0f 85 33 01 00 00    	jne    5ab5f1
  5ab4be:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab4c5:	be 0e 00 00 00       	mov    esi,0xe
  5ab4ca:	48 89 c7             	mov    rdi,rax
  5ab4cd:	e8 34 94 f2 ff       	call   4d4906
  5ab4d2:	85 c0                	test   eax,eax
  5ab4d4:	0f 85 17 01 00 00    	jne    5ab5f1
  5ab4da:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab4e1:	be 10 00 00 00       	mov    esi,0x10
  5ab4e6:	48 89 c7             	mov    rdi,rax
  5ab4e9:	e8 18 94 f2 ff       	call   4d4906
  5ab4ee:	85 c0                	test   eax,eax
  5ab4f0:	0f 85 fb 00 00 00    	jne    5ab5f1
  5ab4f6:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab4fd:	be 02 00 00 00       	mov    esi,0x2
  5ab502:	48 89 c7             	mov    rdi,rax
  5ab505:	e8 fc 93 f2 ff       	call   4d4906
  5ab50a:	85 c0                	test   eax,eax
  5ab50c:	0f 85 df 00 00 00    	jne    5ab5f1
  5ab512:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab519:	be 09 00 00 00       	mov    esi,0x9
  5ab51e:	48 89 c7             	mov    rdi,rax
  5ab521:	e8 e0 93 f2 ff       	call   4d4906
  5ab526:	85 c0                	test   eax,eax
  5ab528:	0f 85 c3 00 00 00    	jne    5ab5f1
  5ab52e:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab535:	be 0a 00 00 00       	mov    esi,0xa
  5ab53a:	48 89 c7             	mov    rdi,rax
  5ab53d:	e8 c4 93 f2 ff       	call   4d4906
  5ab542:	85 c0                	test   eax,eax
  5ab544:	0f 85 a7 00 00 00    	jne    5ab5f1
  5ab54a:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab551:	be 0b 00 00 00       	mov    esi,0xb
  5ab556:	48 89 c7             	mov    rdi,rax
  5ab559:	e8 a8 93 f2 ff       	call   4d4906
  5ab55e:	85 c0                	test   eax,eax
  5ab560:	0f 85 8b 00 00 00    	jne    5ab5f1
  5ab566:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab56d:	be 05 00 00 00       	mov    esi,0x5
  5ab572:	48 89 c7             	mov    rdi,rax
  5ab575:	e8 8c 93 f2 ff       	call   4d4906
  5ab57a:	85 c0                	test   eax,eax
  5ab57c:	75 73                	jne    5ab5f1
  5ab57e:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab585:	be 15 00 00 00       	mov    esi,0x15
  5ab58a:	48 89 c7             	mov    rdi,rax
  5ab58d:	e8 74 93 f2 ff       	call   4d4906
  5ab592:	85 c0                	test   eax,eax
  5ab594:	75 5b                	jne    5ab5f1
  5ab596:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab59d:	be 1b 00 00 00       	mov    esi,0x1b
  5ab5a2:	48 89 c7             	mov    rdi,rax
  5ab5a5:	e8 5c 93 f2 ff       	call   4d4906
  5ab5aa:	85 c0                	test   eax,eax
  5ab5ac:	75 43                	jne    5ab5f1
  5ab5ae:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab5b5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ab5bb:	be c2 00 00 00       	mov    esi,0xc2
  5ab5c0:	48 89 c7             	mov    rdi,rax
  5ab5c3:	e8 72 92 f2 ff       	call   4d483a
  5ab5c8:	83 e0 01             	and    eax,0x1
  5ab5cb:	84 c0                	test   al,al
  5ab5cd:	75 22                	jne    5ab5f1
  5ab5cf:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab5d6:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ab5dc:	be a8 00 00 00       	mov    esi,0xa8
  5ab5e1:	48 89 c7             	mov    rdi,rax
  5ab5e4:	e8 51 92 f2 ff       	call   4d483a
  5ab5e9:	c1 f8 06             	sar    eax,0x6
  5ab5ec:	83 f8 02             	cmp    eax,0x2
  5ab5ef:	75 07                	jne    5ab5f8
  5ab5f1:	b8 01 00 00 00       	mov    eax,0x1
  5ab5f6:	eb 05                	jmp    5ab5fd
  5ab5f8:	b8 00 00 00 00       	mov    eax,0x0
  5ab5fd:	84 c0                	test   al,al
  5ab5ff:	74 0b                	je     5ab60c
  5ab601:	8b 85 18 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe8]
  5ab607:	e9 38 14 00 00       	jmp    5aca44
  5ab60c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab613:	48 05 90 0b 00 00    	add    rax,0xb90
  5ab619:	48 89 c7             	mov    rdi,rax
  5ab61c:	e8 a3 c8 02 00       	call   5d7ec4
  5ab621:	48 89 85 d0 fe ff ff 	mov    QWORD PTR [rbp-0x130],rax
  5ab628:	c7 85 ec fe ff ff 13 	mov    DWORD PTR [rbp-0x114],0x13
  5ab62f:	00 00 00 
  5ab632:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab639:	48 8d 90 90 0b 00 00 	lea    rdx,[rax+0xb90]
  5ab640:	48 8d 85 ec fe ff ff 	lea    rax,[rbp-0x114]
  5ab647:	48 89 c6             	mov    rsi,rax
  5ab64a:	48 89 d7             	mov    rdi,rdx
  5ab64d:	e8 4c c8 02 00       	call   5d7e9e
  5ab652:	48 89 85 e0 fe ff ff 	mov    QWORD PTR [rbp-0x120],rax
  5ab659:	48 8d 95 d0 fe ff ff 	lea    rdx,[rbp-0x130]
  5ab660:	48 8d 85 e0 fe ff ff 	lea    rax,[rbp-0x120]
  5ab667:	48 89 d6             	mov    rsi,rdx
  5ab66a:	48 89 c7             	mov    rdi,rax
  5ab66d:	e8 6c c8 02 00       	call   5d7ede
  5ab672:	84 c0                	test   al,al
  5ab674:	0f 85 86 00 00 00    	jne    5ab700
  5ab67a:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab681:	48 05 c0 0b 00 00    	add    rax,0xbc0
  5ab687:	48 89 c7             	mov    rdi,rax
  5ab68a:	e8 71 c8 02 00       	call   5d7f00
  5ab68f:	83 f0 01             	xor    eax,0x1
  5ab692:	84 c0                	test   al,al
  5ab694:	74 71                	je     5ab707
  5ab696:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab69d:	48 05 c0 0b 00 00    	add    rax,0xbc0
  5ab6a3:	48 89 c7             	mov    rdi,rax
  5ab6a6:	e8 19 c8 02 00       	call   5d7ec4
  5ab6ab:	48 89 85 f0 fe ff ff 	mov    QWORD PTR [rbp-0x110],rax
  5ab6b2:	c7 85 0c ff ff ff 13 	mov    DWORD PTR [rbp-0xf4],0x13
  5ab6b9:	00 00 00 
  5ab6bc:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab6c3:	48 8d 90 c0 0b 00 00 	lea    rdx,[rax+0xbc0]
  5ab6ca:	48 8d 85 0c ff ff ff 	lea    rax,[rbp-0xf4]
  5ab6d1:	48 89 c6             	mov    rsi,rax
  5ab6d4:	48 89 d7             	mov    rdi,rdx
  5ab6d7:	e8 c2 c7 02 00       	call   5d7e9e
  5ab6dc:	48 89 85 00 ff ff ff 	mov    QWORD PTR [rbp-0x100],rax
  5ab6e3:	48 8d 95 f0 fe ff ff 	lea    rdx,[rbp-0x110]
  5ab6ea:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  5ab6f1:	48 89 d6             	mov    rsi,rdx
  5ab6f4:	48 89 c7             	mov    rdi,rax
  5ab6f7:	e8 1e c8 02 00       	call   5d7f1a
  5ab6fc:	84 c0                	test   al,al
  5ab6fe:	74 07                	je     5ab707
  5ab700:	b8 01 00 00 00       	mov    eax,0x1
  5ab705:	eb 05                	jmp    5ab70c
  5ab707:	b8 00 00 00 00       	mov    eax,0x0
  5ab70c:	84 c0                	test   al,al
  5ab70e:	74 0a                	je     5ab71a
  5ab710:	b8 00 00 00 00       	mov    eax,0x0
  5ab715:	e9 2a 13 00 00       	jmp    5aca44
  5ab71a:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab721:	be 02 00 00 00       	mov    esi,0x2
  5ab726:	48 89 c7             	mov    rdi,rax
  5ab729:	e8 b4 91 f2 ff       	call   4d48e2
  5ab72e:	85 c0                	test   eax,eax
  5ab730:	0f 95 c0             	setne  al
  5ab733:	84 c0                	test   al,al
  5ab735:	74 0b                	je     5ab742
  5ab737:	8b 85 18 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe8]
  5ab73d:	e9 02 13 00 00       	jmp    5aca44
  5ab742:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab749:	ba 01 00 00 00       	mov    edx,0x1
  5ab74e:	be 13 00 00 00       	mov    esi,0x13
  5ab753:	48 89 c7             	mov    rdi,rax
  5ab756:	e8 5b 45 01 00       	call   5bfcb6
  5ab75b:	85 c0                	test   eax,eax
  5ab75d:	0f 94 c0             	sete   al
  5ab760:	84 c0                	test   al,al
  5ab762:	74 0b                	je     5ab76f
  5ab764:	8b 85 18 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe8]
  5ab76a:	e9 d5 12 00 00       	jmp    5aca44
  5ab76f:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab776:	48 89 c7             	mov    rdi,rax
  5ab779:	e8 22 ed 00 00       	call   5ba4a0
  5ab77e:	89 85 18 ff ff ff    	mov    DWORD PTR [rbp-0xe8],eax
  5ab784:	e9 65 12 00 00       	jmp    5ac9ee
  5ab789:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab790:	be 00 00 00 00       	mov    esi,0x0
  5ab795:	48 89 c7             	mov    rdi,rax
  5ab798:	e8 ad 37 02 00       	call   5cef4a
  5ab79d:	85 c0                	test   eax,eax
  5ab79f:	0f 94 c0             	sete   al
  5ab7a2:	84 c0                	test   al,al
  5ab7a4:	74 0a                	je     5ab7b0
  5ab7a6:	b8 00 00 00 00       	mov    eax,0x0
  5ab7ab:	e9 94 12 00 00       	jmp    5aca44
  5ab7b0:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab7b7:	48 89 c7             	mov    rdi,rax
  5ab7ba:	e8 c5 31 02 00       	call   5ce984
  5ab7bf:	89 85 18 ff ff ff    	mov    DWORD PTR [rbp-0xe8],eax
  5ab7c5:	e9 24 12 00 00       	jmp    5ac9ee
  5ab7ca:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab7d1:	be 00 01 00 00       	mov    esi,0x100
  5ab7d6:	48 89 c7             	mov    rdi,rax
  5ab7d9:	e8 04 91 f2 ff       	call   4d48e2
  5ab7de:	85 c0                	test   eax,eax
  5ab7e0:	0f 94 c0             	sete   al
  5ab7e3:	84 c0                	test   al,al
  5ab7e5:	0f 84 c0 11 00 00    	je     5ac9ab
  5ab7eb:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab7f2:	ba 01 00 00 00       	mov    edx,0x1
  5ab7f7:	be 00 01 00 00       	mov    esi,0x100
  5ab7fc:	48 89 c7             	mov    rdi,rax
  5ab7ff:	e8 94 db ff ff       	call   5a9398
  5ab804:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab80b:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ab811:	83 f8 0d             	cmp    eax,0xd
  5ab814:	74 10                	je     5ab826
  5ab816:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab81d:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ab823:	83 f8 11             	cmp    eax,0x11
  5ab826:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5ab82d:	00 00 00 
  5ab830:	e9 b9 11 00 00       	jmp    5ac9ee
  5ab835:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab83c:	be 00 01 00 00       	mov    esi,0x100
  5ab841:	48 89 c7             	mov    rdi,rax
  5ab844:	e8 99 90 f2 ff       	call   4d48e2
  5ab849:	85 c0                	test   eax,eax
  5ab84b:	0f 95 c0             	setne  al
  5ab84e:	84 c0                	test   al,al
  5ab850:	0f 84 58 11 00 00    	je     5ac9ae
  5ab856:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab85d:	ba 00 00 00 00       	mov    edx,0x0
  5ab862:	be 00 01 00 00       	mov    esi,0x100
  5ab867:	48 89 c7             	mov    rdi,rax
  5ab86a:	e8 29 db ff ff       	call   5a9398
  5ab86f:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab876:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ab87c:	83 f8 0d             	cmp    eax,0xd
  5ab87f:	74 10                	je     5ab891
  5ab881:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab888:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ab88e:	83 f8 11             	cmp    eax,0x11
  5ab891:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5ab898:	00 00 00 
  5ab89b:	e9 4e 11 00 00       	jmp    5ac9ee
  5ab8a0:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab8a7:	be 01 00 00 00       	mov    esi,0x1
  5ab8ac:	48 89 c7             	mov    rdi,rax
  5ab8af:	e8 ce 2f 00 00       	call   5ae882
  5ab8b4:	89 85 18 ff ff ff    	mov    DWORD PTR [rbp-0xe8],eax
  5ab8ba:	e9 2f 11 00 00       	jmp    5ac9ee
  5ab8bf:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab8c6:	be 00 00 00 00       	mov    esi,0x0
  5ab8cb:	48 89 c7             	mov    rdi,rax
  5ab8ce:	e8 af 2f 00 00       	call   5ae882
  5ab8d3:	89 85 18 ff ff ff    	mov    DWORD PTR [rbp-0xe8],eax
  5ab8d9:	e9 10 11 00 00       	jmp    5ac9ee
  5ab8de:	83 7d 10 00          	cmp    DWORD PTR [rbp+0x10],0x0
  5ab8e2:	0f 95 c0             	setne  al
  5ab8e5:	0f b6 d8             	movzx  ebx,al
  5ab8e8:	48 8b 95 68 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x198]
  5ab8ef:	8b 8d 20 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xe0]
  5ab8f5:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab8fc:	41 89 d8             	mov    r8d,ebx
  5ab8ff:	48 89 c6             	mov    rsi,rax
  5ab902:	48 8b 05 df 10 8e 01 	mov    rax,QWORD PTR [rip+0x18e10df]        # 1e8c9e8
  5ab909:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5ab910:	e8 bb 48 0a 00       	call   6501d0
  5ab915:	e9 d4 10 00 00       	jmp    5ac9ee
  5ab91a:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab921:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ab927:	83 f8 07             	cmp    eax,0x7
  5ab92a:	74 12                	je     5ab93e
  5ab92c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab933:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ab939:	83 f8 08             	cmp    eax,0x8
  5ab93c:	75 17                	jne    5ab955
  5ab93e:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab945:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5ab94c:	98                   	cwde
  5ab94d:	3b 85 1c ff ff ff    	cmp    eax,DWORD PTR [rbp-0xe4]
  5ab953:	74 0a                	je     5ab95f
  5ab955:	b8 00 00 00 00       	mov    eax,0x0
  5ab95a:	e9 e5 10 00 00       	jmp    5aca44
  5ab95f:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab966:	48 89 c7             	mov    rdi,rax
  5ab969:	e8 8a bb 02 00       	call   5d74f8
  5ab96e:	48 89 85 28 ff ff ff 	mov    QWORD PTR [rbp-0xd8],rax
  5ab975:	48 83 bd 28 ff ff ff 	cmp    QWORD PTR [rbp-0xd8],0x0
  5ab97c:	00 
  5ab97d:	75 0a                	jne    5ab989
  5ab97f:	b8 00 00 00 00       	mov    eax,0x0
  5ab984:	e9 bb 10 00 00       	jmp    5aca44
  5ab989:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab990:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5ab997:	0f be d0             	movsx  edx,al
  5ab99a:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab9a1:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5ab9a8:	98                   	cwde
  5ab9a9:	48 8b 8d 78 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x188]
  5ab9b0:	48 8d 99 d8 14 00 00 	lea    rbx,[rcx+0x14d8]
  5ab9b7:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ab9bd:	41 b8 00 00 00 00    	mov    r8d,0x0
  5ab9c3:	b9 00 00 00 00       	mov    ecx,0x0
  5ab9c8:	89 c6                	mov    esi,eax
  5ab9ca:	48 89 df             	mov    rdi,rbx
  5ab9cd:	e8 4c 88 10 00       	call   6b421e
  5ab9d2:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5ab9d9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ab9dc:	48 83 c0 10          	add    rax,0x10
  5ab9e0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ab9e3:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5ab9ea:	be 04 00 00 00       	mov    esi,0x4
  5ab9ef:	48 89 d7             	mov    rdi,rdx
  5ab9f2:	ff d0                	call   rax
  5ab9f4:	89 85 34 ff ff ff    	mov    DWORD PTR [rbp-0xcc],eax
  5ab9fa:	83 bd 34 ff ff ff 0d 	cmp    DWORD PTR [rbp-0xcc],0xd
  5aba01:	75 3e                	jne    5aba41
  5aba03:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5aba0a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aba10:	be c2 00 00 00       	mov    esi,0xc2
  5aba15:	48 89 c7             	mov    rdi,rax
  5aba18:	e8 1d 8e f2 ff       	call   4d483a
  5aba1d:	89 c2                	mov    edx,eax
  5aba1f:	83 e2 fe             	and    edx,0xfffffffe
  5aba22:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5aba29:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aba2f:	b9 00 00 00 00       	mov    ecx,0x0
  5aba34:	be c2 00 00 00       	mov    esi,0xc2
  5aba39:	48 89 c7             	mov    rdi,rax
  5aba3c:	e8 9f f1 05 00       	call   60abe0
  5aba41:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5aba48:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5aba4f:	0f be c0             	movsx  eax,al
  5aba52:	89 85 38 ff ff ff    	mov    DWORD PTR [rbp-0xc8],eax
  5aba58:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5aba5f:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5aba66:	98                   	cwde
  5aba67:	89 85 3c ff ff ff    	mov    DWORD PTR [rbp-0xc4],eax
  5aba6d:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5aba74:	0f b6 80 a0 13 00 00 	movzx  eax,BYTE PTR [rax+0x13a0]
  5aba7b:	3c 01                	cmp    al,0x1
  5aba7d:	75 2a                	jne    5abaa9
  5aba7f:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5aba86:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5aba89:	48 83 c0 10          	add    rax,0x10
  5aba8d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5aba90:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5aba97:	be 16 00 00 00       	mov    esi,0x16
  5aba9c:	48 89 d7             	mov    rdi,rdx
  5aba9f:	ff d0                	call   rax
  5abaa1:	89 85 3c ff ff ff    	mov    DWORD PTR [rbp-0xc4],eax
  5abaa7:	eb 3a                	jmp    5abae3
  5abaa9:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abab0:	0f b6 80 a0 13 00 00 	movzx  eax,BYTE PTR [rax+0x13a0]
  5abab7:	3c 02                	cmp    al,0x2
  5abab9:	75 28                	jne    5abae3
  5ababb:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5abac2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5abac5:	48 83 c0 10          	add    rax,0x10
  5abac9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5abacc:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5abad3:	be 17 00 00 00       	mov    esi,0x17
  5abad8:	48 89 d7             	mov    rdi,rdx
  5abadb:	ff d0                	call   rax
  5abadd:	89 85 3c ff ff ff    	mov    DWORD PTR [rbp-0xc4],eax
  5abae3:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abaea:	66 c7 80 88 13 00 00 	mov    WORD PTR [rax+0x1388],0x0
  5abaf1:	00 00 
  5abaf3:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abafa:	c6 80 8a 13 00 00 00 	mov    BYTE PTR [rax+0x138a],0x0
  5abb01:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abb08:	66 c7 80 b8 18 00 00 	mov    WORD PTR [rax+0x18b8],0x0
  5abb0f:	00 00 
  5abb11:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abb18:	66 c7 80 b6 18 00 00 	mov    WORD PTR [rax+0x18b6],0x0
  5abb1f:	00 00 
  5abb21:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abb28:	ba 00 00 00 00       	mov    edx,0x0
  5abb2d:	be 00 10 00 00       	mov    esi,0x1000
  5abb32:	48 89 c7             	mov    rdi,rax
  5abb35:	e8 5e d8 ff ff       	call   5a9398
  5abb3a:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abb41:	ba 01 00 00 00       	mov    edx,0x1
  5abb46:	be 00 04 00 00       	mov    esi,0x400
  5abb4b:	48 89 c7             	mov    rdi,rax
  5abb4e:	e8 45 d8 ff ff       	call   5a9398
  5abb53:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abb5a:	48 89 c7             	mov    rdi,rax
  5abb5d:	e8 14 a7 00 00       	call   5b6276
  5abb62:	48 83 bd 10 ff ff ff 	cmp    QWORD PTR [rbp-0xf0],0x0
  5abb69:	00 
  5abb6a:	75 11                	jne    5abb7d
  5abb6c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abb73:	48 89 c7             	mov    rdi,rax
  5abb76:	e8 81 2b 02 00       	call   5ce6fc
  5abb7b:	eb 07                	jmp    5abb84
  5abb7d:	48 8b 85 10 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf0]
  5abb84:	48 89 85 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rax
  5abb8b:	48 83 bd 40 ff ff ff 	cmp    QWORD PTR [rbp-0xc0],0x0
  5abb92:	00 
  5abb93:	0f 84 b6 00 00 00    	je     5abc4f
  5abb99:	48 c7 85 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],0x0
  5abba0:	00 00 00 00 
  5abba4:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abbab:	8b 80 40 12 00 00    	mov    eax,DWORD PTR [rax+0x1240]
  5abbb1:	85 c0                	test   eax,eax
  5abbb3:	7e 2c                	jle    5abbe1
  5abbb5:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abbbc:	8b 90 40 12 00 00    	mov    edx,DWORD PTR [rax+0x1240]
  5abbc2:	48 8b 05 ff 28 8e 01 	mov    rax,QWORD PTR [rip+0x18e28ff]        # 1e8e4c8
  5abbc9:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5abbd0:	89 d6                	mov    esi,edx
  5abbd2:	48 89 c7             	mov    rdi,rax
  5abbd5:	e8 54 f8 f0 ff       	call   4bb42e
  5abbda:	48 89 85 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rax
  5abbe1:	48 8b b5 48 ff ff ff 	mov    rsi,QWORD PTR [rbp-0xb8]
  5abbe8:	48 8b 8d 78 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x188]
  5abbef:	8b 95 38 ff ff ff    	mov    edx,DWORD PTR [rbp-0xc8]
  5abbf5:	8b 9d 3c ff ff ff    	mov    ebx,DWORD PTR [rbp-0xc4]
  5abbfb:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  5abc02:	c7 44 24 08 02 00 00 	mov    DWORD PTR [rsp+0x8],0x2
  5abc09:	00 
  5abc0a:	c7 04 24 05 00 00 00 	mov    DWORD PTR [rsp],0x5
  5abc11:	41 b9 04 00 00 00    	mov    r9d,0x4
  5abc17:	49 89 f0             	mov    r8,rsi
  5abc1a:	89 de                	mov    esi,ebx
  5abc1c:	48 89 c7             	mov    rdi,rax
  5abc1f:	e8 8e 47 f3 ff       	call   4e03b2
  5abc24:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  5abc2b:	48 8b 9d 78 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x188]
  5abc32:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  5abc39:	41 b8 0c 00 00 00    	mov    r8d,0xc
  5abc3f:	b9 00 00 00 00       	mov    ecx,0x0
  5abc44:	48 89 de             	mov    rsi,rbx
  5abc47:	48 89 c7             	mov    rdi,rax
  5abc4a:	e8 07 48 f3 ff       	call   4e0456
  5abc4f:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5abc56:	00 00 00 
  5abc59:	e9 90 0d 00 00       	jmp    5ac9ee
  5abc5e:	8b 8d 1c ff ff ff    	mov    ecx,DWORD PTR [rbp-0xe4]
  5abc64:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abc6b:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5abc6e:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abc75:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5abc78:	89 c6                	mov    esi,eax
  5abc7a:	48 8b 05 67 0d 8e 01 	mov    rax,QWORD PTR [rip+0x18e0d67]        # 1e8c9e8
  5abc81:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5abc88:	e8 7d 57 09 00       	call   64140a
  5abc8d:	89 85 5c ff ff ff    	mov    DWORD PTR [rbp-0xa4],eax
  5abc93:	83 bd 5c ff ff ff 00 	cmp    DWORD PTR [rbp-0xa4],0x0
  5abc9a:	0f 84 11 0d 00 00    	je     5ac9b1
  5abca0:	48 8b 05 21 28 8e 01 	mov    rax,QWORD PTR [rip+0x18e2821]        # 1e8e4c8
  5abca7:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5abcae:	8b 95 5c ff ff ff    	mov    edx,DWORD PTR [rbp-0xa4]
  5abcb4:	89 d6                	mov    esi,edx
  5abcb6:	48 89 c7             	mov    rdi,rax
  5abcb9:	e8 70 f7 f0 ff       	call   4bb42e
  5abcbe:	48 89 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rax
  5abcc5:	48 83 bd 60 ff ff ff 	cmp    QWORD PTR [rbp-0xa0],0x0
  5abccc:	00 
  5abccd:	0f 84 e1 0c 00 00    	je     5ac9b4
  5abcd3:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  5abcda:	48 8d 8d c8 fe ff ff 	lea    rcx,[rbp-0x138]
  5abce1:	48 8d 95 cc fe ff ff 	lea    rdx,[rbp-0x134]
  5abce8:	49 89 c8             	mov    r8,rcx
  5abceb:	48 89 d1             	mov    rcx,rdx
  5abcee:	ba 00 40 00 00       	mov    edx,0x4000
  5abcf3:	be 00 40 00 00       	mov    esi,0x4000
  5abcf8:	48 89 c7             	mov    rdi,rax
  5abcfb:	e8 12 40 05 00       	call   5ffd12
  5abd00:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abd07:	48 8d 8d c0 fe ff ff 	lea    rcx,[rbp-0x140]
  5abd0e:	48 8d 95 c4 fe ff ff 	lea    rdx,[rbp-0x13c]
  5abd15:	49 89 c8             	mov    r8,rcx
  5abd18:	48 89 d1             	mov    rcx,rdx
  5abd1b:	ba 00 40 00 00       	mov    edx,0x4000
  5abd20:	be 00 40 00 00       	mov    esi,0x4000
  5abd25:	48 89 c7             	mov    rdi,rax
  5abd28:	e8 e5 3f 05 00       	call   5ffd12
  5abd2d:	8b 8d c8 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x138]
  5abd33:	8b 95 cc fe ff ff    	mov    edx,DWORD PTR [rbp-0x134]
  5abd39:	8b 9d c0 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x140]
  5abd3f:	8b 85 c4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x13c]
  5abd45:	89 de                	mov    esi,ebx
  5abd47:	89 c7                	mov    edi,eax
  5abd49:	e8 33 b0 f6 ff       	call   516d81
  5abd4e:	89 85 58 ff ff ff    	mov    DWORD PTR [rbp-0xa8],eax
  5abd54:	8b 85 58 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa8]
  5abd5a:	be 40 00 00 00       	mov    esi,0x40
  5abd5f:	89 c7                	mov    edi,eax
  5abd61:	e8 75 b1 f6 ff       	call   516edb
  5abd66:	89 85 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],eax
  5abd6c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abd73:	48 89 c7             	mov    rdi,rax
  5abd76:	e8 1b 48 05 00       	call   600596
  5abd7b:	3b 85 54 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xac]
  5abd81:	0f 95 c0             	setne  al
  5abd84:	84 c0                	test   al,al
  5abd86:	0f 84 2b 0c 00 00    	je     5ac9b7
  5abd8c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abd93:	8b 95 54 ff ff ff    	mov    edx,DWORD PTR [rbp-0xac]
  5abd99:	89 d6                	mov    esi,edx
  5abd9b:	48 89 c7             	mov    rdi,rax
  5abd9e:	e8 0b 48 05 00       	call   6005ae
  5abda3:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5abdaa:	00 00 00 
  5abdad:	e9 3c 0c 00 00       	jmp    5ac9ee
  5abdb2:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5abdb9:	00 00 00 
  5abdbc:	e9 2d 0c 00 00       	jmp    5ac9ee
  5abdc1:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5abdc8:	00 00 00 
  5abdcb:	e9 1e 0c 00 00       	jmp    5ac9ee
  5abdd0:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5abdd7:	00 00 00 
  5abdda:	e9 0f 0c 00 00       	jmp    5ac9ee
  5abddf:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5abde6:	00 00 00 
  5abde9:	e9 00 0c 00 00       	jmp    5ac9ee
  5abdee:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abdf5:	48 89 c7             	mov    rdi,rax
  5abdf8:	e8 79 a4 00 00       	call   5b6276
  5abdfd:	e9 ec 0b 00 00       	jmp    5ac9ee
  5abe02:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5abe09:	00 00 00 
  5abe0c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abe13:	8b 8d 20 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xe0]
  5abe19:	8b 95 1c ff ff ff    	mov    edx,DWORD PTR [rbp-0xe4]
  5abe1f:	41 b9 00 00 00 00    	mov    r9d,0x0
  5abe25:	41 b8 00 00 00 00    	mov    r8d,0x0
  5abe2b:	48 89 c6             	mov    rsi,rax
  5abe2e:	48 8b 05 b3 0b 8e 01 	mov    rax,QWORD PTR [rip+0x18e0bb3]        # 1e8c9e8
  5abe35:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5abe3c:	e8 af 43 09 00       	call   6401f0
  5abe41:	e9 a8 0b 00 00       	jmp    5ac9ee
  5abe46:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5abe4d:	00 00 00 
  5abe50:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abe57:	be 01 00 00 00       	mov    esi,0x1
  5abe5c:	48 89 c7             	mov    rdi,rax
  5abe5f:	e8 7e 8a f2 ff       	call   4d48e2
  5abe64:	85 c0                	test   eax,eax
  5abe66:	0f 95 c0             	setne  al
  5abe69:	84 c0                	test   al,al
  5abe6b:	74 59                	je     5abec6
  5abe6d:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5abe74:	00 00 00 
  5abe77:	48 8b 05 42 13 8e 01 	mov    rax,QWORD PTR [rip+0x18e1342]        # 1e8d1c0
  5abe7e:	48 8d 80 00 cd 01 00 	lea    rax,[rax+0x1cd00]
  5abe85:	48 89 c7             	mov    rdi,rax
  5abe88:	e8 4b f5 e9 ff       	call   44b3d8
  5abe8d:	41 89 c4             	mov    r12d,eax
  5abe90:	48 8b 05 29 13 8e 01 	mov    rax,QWORD PTR [rip+0x18e1329]        # 1e8d1c0
  5abe97:	48 8d 98 00 cd 01 00 	lea    rbx,[rax+0x1cd00]
  5abe9e:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abea5:	48 89 c7             	mov    rdi,rax
  5abea8:	e8 5b e0 f0 ff       	call   4b9f08
  5abead:	44 89 e1             	mov    ecx,r12d
  5abeb0:	48 89 da             	mov    rdx,rbx
  5abeb3:	48 8d 35 36 b7 dd 00 	lea    rsi,[rip+0xddb736]        # 13875f0
  5abeba:	89 c7                	mov    edi,eax
  5abebc:	e8 ab 7e 15 00       	call   703d6c
  5abec1:	e9 28 0b 00 00       	jmp    5ac9ee
  5abec6:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abecd:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5abed3:	85 c0                	test   eax,eax
  5abed5:	74 7d                	je     5abf54
  5abed7:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abede:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5abee4:	83 f8 01             	cmp    eax,0x1
  5abee7:	75 12                	jne    5abefb
  5abee9:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abef0:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5abef6:	83 f8 02             	cmp    eax,0x2
  5abef9:	74 59                	je     5abf54
  5abefb:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5abf02:	00 00 00 
  5abf05:	48 8b 05 b4 12 8e 01 	mov    rax,QWORD PTR [rip+0x18e12b4]        # 1e8d1c0
  5abf0c:	48 8d 80 00 8a 01 00 	lea    rax,[rax+0x18a00]
  5abf13:	48 89 c7             	mov    rdi,rax
  5abf16:	e8 bd f4 e9 ff       	call   44b3d8
  5abf1b:	41 89 c4             	mov    r12d,eax
  5abf1e:	48 8b 05 9b 12 8e 01 	mov    rax,QWORD PTR [rip+0x18e129b]        # 1e8d1c0
  5abf25:	48 8d 98 00 8a 01 00 	lea    rbx,[rax+0x18a00]
  5abf2c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abf33:	48 89 c7             	mov    rdi,rax
  5abf36:	e8 cd df f0 ff       	call   4b9f08
  5abf3b:	44 89 e1             	mov    ecx,r12d
  5abf3e:	48 89 da             	mov    rdx,rbx
  5abf41:	48 8d 35 a8 b6 dd 00 	lea    rsi,[rip+0xddb6a8]        # 13875f0
  5abf48:	89 c7                	mov    edi,eax
  5abf4a:	e8 1d 7e 15 00       	call   703d6c
  5abf4f:	e9 9a 0a 00 00       	jmp    5ac9ee
  5abf54:	83 bd 54 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1ac],0x0
  5abf5b:	0f 85 b1 00 00 00    	jne    5ac012
  5abf61:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5abf68:	00 00 00 
  5abf6b:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  5abf71:	69 c0 e8 03 00 00    	imul   eax,eax,0x3e8
  5abf77:	89 c3                	mov    ebx,eax
  5abf79:	03 9d 20 ff ff ff    	add    ebx,DWORD PTR [rbp-0xe0]
  5abf7f:	44 8b a5 74 fe ff ff 	mov    r12d,DWORD PTR [rbp-0x18c]
  5abf86:	e8 bd 19 6e 00       	call   c8d948
  5abf8b:	48 8b 95 10 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xf0]
  5abf92:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  5abf96:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5abf9d:	00 
  5abf9e:	41 b9 00 00 00 00    	mov    r9d,0x0
  5abfa4:	45 89 e0             	mov    r8d,r12d
  5abfa7:	48 89 d1             	mov    rcx,rdx
  5abfaa:	48 8d 15 40 b6 dd 00 	lea    rdx,[rip+0xddb640]        # 13875f1
  5abfb1:	be 0e 00 00 00       	mov    esi,0xe
  5abfb6:	48 89 c7             	mov    rdi,rax
  5abfb9:	e8 6c 1a 6e 00       	call   c8da2a
  5abfbe:	48 83 bd 10 ff ff ff 	cmp    QWORD PTR [rbp-0xf0],0x0
  5abfc5:	00 
  5abfc6:	0f 84 ee 09 00 00    	je     5ac9ba
  5abfcc:	48 8b 85 10 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf0]
  5abfd3:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5abfd9:	85 c0                	test   eax,eax
  5abfdb:	0f 88 dc 09 00 00    	js     5ac9bd
  5abfe1:	48 8b 85 10 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf0]
  5abfe8:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5abfee:	b9 00 00 00 00       	mov    ecx,0x0
  5abff3:	ba 20 00 00 00       	mov    edx,0x20
  5abff8:	89 c6                	mov    esi,eax
  5abffa:	48 8b 05 e7 09 8e 01 	mov    rax,QWORD PTR [rip+0x18e09e7]        # 1e8c9e8
  5ac001:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5ac008:	e8 6d 37 0a 00       	call   64f77a
  5ac00d:	e9 dc 09 00 00       	jmp    5ac9ee
  5ac012:	c7 85 bc fe ff ff 00 	mov    DWORD PTR [rbp-0x144],0x0
  5ac019:	00 00 00 
  5ac01c:	c7 85 b8 fe ff ff 00 	mov    DWORD PTR [rbp-0x148],0x0
  5ac023:	00 00 00 
  5ac026:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac02d:	48 8d 95 b8 fe ff ff 	lea    rdx,[rbp-0x148]
  5ac034:	48 8d 8d bc fe ff ff 	lea    rcx,[rbp-0x144]
  5ac03b:	48 89 ce             	mov    rsi,rcx
  5ac03e:	48 89 c7             	mov    rdi,rax
  5ac041:	e8 44 3c 05 00       	call   5ffc8a
  5ac046:	8b 95 bc fe ff ff    	mov    edx,DWORD PTR [rbp-0x144]
  5ac04c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac053:	89 90 f4 12 00 00    	mov    DWORD PTR [rax+0x12f4],edx
  5ac059:	8b 95 b8 fe ff ff    	mov    edx,DWORD PTR [rbp-0x148]
  5ac05f:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac066:	89 90 f8 12 00 00    	mov    DWORD PTR [rax+0x12f8],edx
  5ac06c:	8b 85 20 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe0]
  5ac072:	c1 e0 10             	shl    eax,0x10
  5ac075:	89 c2                	mov    edx,eax
  5ac077:	03 95 1c ff ff ff    	add    edx,DWORD PTR [rbp-0xe4]
  5ac07d:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac084:	89 90 fc 12 00 00    	mov    DWORD PTR [rax+0x12fc],edx
  5ac08a:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac091:	c7 80 00 13 00 00 00 	mov    DWORD PTR [rax+0x1300],0xa0a0000
  5ac098:	00 0a 0a 
  5ac09b:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac0a2:	48 89 c7             	mov    rdi,rax
  5ac0a5:	e8 62 c7 00 00       	call   5b880c
  5ac0aa:	85 c0                	test   eax,eax
  5ac0ac:	0f 95 c0             	setne  al
  5ac0af:	84 c0                	test   al,al
  5ac0b1:	74 22                	je     5ac0d5
  5ac0b3:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac0ba:	8b 80 b0 18 00 00    	mov    eax,DWORD PTR [rax+0x18b0]
  5ac0c0:	8d 50 ff             	lea    edx,[rax-0x1]
  5ac0c3:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac0ca:	89 90 b0 18 00 00    	mov    DWORD PTR [rax+0x18b0],edx
  5ac0d0:	e9 19 09 00 00       	jmp    5ac9ee
  5ac0d5:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5ac0dc:	00 00 00 
  5ac0df:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac0e6:	66 c7 80 88 13 00 00 	mov    WORD PTR [rax+0x1388],0x0
  5ac0ed:	00 00 
  5ac0ef:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac0f6:	c6 80 8a 13 00 00 00 	mov    BYTE PTR [rax+0x138a],0x0
  5ac0fd:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac104:	48 89 c7             	mov    rdi,rax
  5ac107:	e8 6a a1 00 00       	call   5b6276
  5ac10c:	e9 dd 08 00 00       	jmp    5ac9ee
  5ac111:	48 83 bd 10 ff ff ff 	cmp    QWORD PTR [rbp-0xf0],0x0
  5ac118:	00 
  5ac119:	74 1f                	je     5ac13a
  5ac11b:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac122:	be 02 00 00 00       	mov    esi,0x2
  5ac127:	48 89 c7             	mov    rdi,rax
  5ac12a:	e8 b3 87 f2 ff       	call   4d48e2
  5ac12f:	85 c0                	test   eax,eax
  5ac131:	74 07                	je     5ac13a
  5ac133:	b8 01 00 00 00       	mov    eax,0x1
  5ac138:	eb 05                	jmp    5ac13f
  5ac13a:	b8 00 00 00 00       	mov    eax,0x0
  5ac13f:	84 c0                	test   al,al
  5ac141:	0f 84 79 08 00 00    	je     5ac9c0
  5ac147:	48 8b 85 10 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf0]
  5ac14e:	48 05 a8 03 00 00    	add    rax,0x3a8
  5ac154:	be 0a 00 00 00       	mov    esi,0xa
  5ac159:	48 89 c7             	mov    rdi,rax
  5ac15c:	e8 1b d8 1b 00       	call   76997c
  5ac161:	89 85 6c ff ff ff    	mov    DWORD PTR [rbp-0x94],eax
  5ac167:	83 bd 6c ff ff ff 00 	cmp    DWORD PTR [rbp-0x94],0x0
  5ac16e:	0f 8e 4f 08 00 00    	jle    5ac9c3
  5ac174:	48 8b 05 4d 23 8e 01 	mov    rax,QWORD PTR [rip+0x18e234d]        # 1e8e4c8
  5ac17b:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  5ac182:	8b 95 6c ff ff ff    	mov    edx,DWORD PTR [rbp-0x94]
  5ac188:	89 d6                	mov    esi,edx
  5ac18a:	48 89 c7             	mov    rdi,rax
  5ac18d:	e8 ee 7c f4 ff       	call   4f3e80
  5ac192:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  5ac199:	48 83 bd 70 ff ff ff 	cmp    QWORD PTR [rbp-0x90],0x0
  5ac1a0:	00 
  5ac1a1:	0f 84 1f 08 00 00    	je     5ac9c6
  5ac1a7:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac1ae:	ba 00 00 00 00       	mov    edx,0x0
  5ac1b3:	be 02 00 00 00       	mov    esi,0x2
  5ac1b8:	48 89 c7             	mov    rdi,rax
  5ac1bb:	e8 d8 d1 ff ff       	call   5a9398
  5ac1c0:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  5ac1c7:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5ac1ce:	66 85 c0             	test   ax,ax
  5ac1d1:	74 19                	je     5ac1ec
  5ac1d3:	48 8b 95 78 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x188]
  5ac1da:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  5ac1e1:	48 89 d6             	mov    rsi,rdx
  5ac1e4:	48 89 c7             	mov    rdi,rax
  5ac1e7:	e8 d0 fe 19 00       	call   74c0bc
  5ac1ec:	48 8b 85 10 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf0]
  5ac1f3:	48 05 20 5b 00 00    	add    rax,0x5b20
  5ac1f9:	48 89 c7             	mov    rdi,rax
  5ac1fc:	e8 b3 4b f6 ff       	call   510db4
  5ac201:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac208:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ac20e:	be 00 01 00 00       	mov    esi,0x100
  5ac213:	48 89 c7             	mov    rdi,rax
  5ac216:	e8 b9 38 06 00       	call   60fad4
  5ac21b:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  5ac222:	8b 80 74 05 00 00    	mov    eax,DWORD PTR [rax+0x574]
  5ac228:	85 c0                	test   eax,eax
  5ac22a:	0f 84 99 07 00 00    	je     5ac9c9
  5ac230:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  5ac237:	48 89 c7             	mov    rdi,rax
  5ac23a:	e8 9d dc f0 ff       	call   4b9edc
  5ac23f:	89 c2                	mov    edx,eax
  5ac241:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  5ac248:	48 8d 35 af b3 dd 00 	lea    rsi,[rip+0xddb3af]        # 13875fe
  5ac24f:	48 89 c7             	mov    rdi,rax
  5ac252:	b8 00 00 00 00       	mov    eax,0x0
  5ac257:	e8 5c fd e9 ff       	call   44bfb8
  5ac25c:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  5ac263:	8b 90 74 05 00 00    	mov    edx,DWORD PTR [rax+0x574]
  5ac269:	48 8b 85 10 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf0]
  5ac270:	48 8d 8d a0 fe ff ff 	lea    rcx,[rbp-0x160]
  5ac277:	41 b9 01 00 00 00    	mov    r9d,0x1
  5ac27d:	49 89 c8             	mov    r8,rcx
  5ac280:	48 8d 0d 7a b3 dd 00 	lea    rcx,[rip+0xddb37a]        # 1387601
  5ac287:	48 89 c6             	mov    rsi,rax
  5ac28a:	48 8b 05 57 07 8e 01 	mov    rax,QWORD PTR [rip+0x18e0757]        # 1e8c9e8
  5ac291:	48 89 c7             	mov    rdi,rax
  5ac294:	e8 73 54 f0 ff       	call   4b170c
  5ac299:	e9 50 07 00 00       	jmp    5ac9ee
  5ac29e:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5ac2a5:	00 00 00 
  5ac2a8:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  5ac2ae:	89 85 78 ff ff ff    	mov    DWORD PTR [rbp-0x88],eax
  5ac2b4:	8b 85 20 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe0]
  5ac2ba:	89 85 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],eax
  5ac2c0:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  5ac2c6:	89 c6                	mov    esi,eax
  5ac2c8:	48 8b 05 51 16 8e 01 	mov    rax,QWORD PTR [rip+0x18e1651]        # 1e8d920
  5ac2cf:	48 89 c7             	mov    rdi,rax
  5ac2d2:	e8 79 af 02 00       	call   5d7250
  5ac2d7:	83 f8 19             	cmp    eax,0x19
  5ac2da:	75 5d                	jne    5ac339
  5ac2dc:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac2e3:	48 8d 90 d8 14 00 00 	lea    rdx,[rax+0x14d8]
  5ac2ea:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  5ac2f0:	89 c6                	mov    esi,eax
  5ac2f2:	48 89 d7             	mov    rdi,rdx
  5ac2f5:	e8 f4 12 fc ff       	call   56d5ee
  5ac2fa:	85 c0                	test   eax,eax
  5ac2fc:	74 3b                	je     5ac339
  5ac2fe:	83 bd 7c ff ff ff 00 	cmp    DWORD PTR [rbp-0x84],0x0
  5ac305:	7e 32                	jle    5ac339
  5ac307:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac30e:	48 8d 88 d8 14 00 00 	lea    rcx,[rax+0x14d8]
  5ac315:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  5ac31b:	ba 01 00 00 00       	mov    edx,0x1
  5ac320:	89 c6                	mov    esi,eax
  5ac322:	48 89 cf             	mov    rdi,rcx
  5ac325:	e8 bc 61 f4 ff       	call   4f24e6
  5ac32a:	3b 85 7c ff ff ff    	cmp    eax,DWORD PTR [rbp-0x84]
  5ac330:	7c 07                	jl     5ac339
  5ac332:	b8 01 00 00 00       	mov    eax,0x1
  5ac337:	eb 05                	jmp    5ac33e
  5ac339:	b8 00 00 00 00       	mov    eax,0x0
  5ac33e:	84 c0                	test   al,al
  5ac340:	0f 84 86 06 00 00    	je     5ac9cc
  5ac346:	8b 95 7c ff ff ff    	mov    edx,DWORD PTR [rbp-0x84]
  5ac34c:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  5ac352:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5ac358:	b9 00 00 00 00       	mov    ecx,0x0
  5ac35d:	89 c6                	mov    esi,eax
  5ac35f:	48 8b 05 ba 15 8e 01 	mov    rax,QWORD PTR [rip+0x18e15ba]        # 1e8d920
  5ac366:	48 89 c7             	mov    rdi,rax
  5ac369:	e8 d2 3d 11 00       	call   6c0140
  5ac36e:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  5ac372:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  5ac377:	0f 84 52 06 00 00    	je     5ac9cf
  5ac37d:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac384:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5ac387:	8b 95 7c ff ff ff    	mov    edx,DWORD PTR [rbp-0x84]
  5ac38d:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5ac391:	41 b8 00 00 00 00    	mov    r8d,0x0
  5ac397:	b9 01 00 00 00       	mov    ecx,0x1
  5ac39c:	89 de                	mov    esi,ebx
  5ac39e:	48 89 c7             	mov    rdi,rax
  5ac3a1:	e8 76 26 0f 00       	call   69ea1c
  5ac3a6:	85 c0                	test   eax,eax
  5ac3a8:	0f 95 c0             	setne  al
  5ac3ab:	84 c0                	test   al,al
  5ac3ad:	0f 84 1f 06 00 00    	je     5ac9d2
  5ac3b3:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac3ba:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5ac3bd:	8b 95 7c ff ff ff    	mov    edx,DWORD PTR [rbp-0x84]
  5ac3c3:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5ac3c7:	41 b8 00 00 00 00    	mov    r8d,0x0
  5ac3cd:	b9 00 00 00 00       	mov    ecx,0x0
  5ac3d2:	89 de                	mov    esi,ebx
  5ac3d4:	48 89 c7             	mov    rdi,rax
  5ac3d7:	e8 40 26 0f 00       	call   69ea1c
  5ac3dc:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac3e3:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  5ac3e6:	89 c1                	mov    ecx,eax
  5ac3e8:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac3ef:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5ac3f2:	8b 95 7c ff ff ff    	mov    edx,DWORD PTR [rbp-0x84]
  5ac3f8:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5ac3fc:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ac402:	41 89 c8             	mov    r8d,ecx
  5ac405:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5ac40a:	89 de                	mov    esi,ebx
  5ac40c:	48 89 c7             	mov    rdi,rax
  5ac40f:	e8 f0 63 0f 00       	call   6a2804
  5ac414:	e9 d5 05 00 00       	jmp    5ac9ee
  5ac419:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5ac420:	00 00 00 
  5ac423:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5ac429:	25 ff ff 00 00       	and    eax,0xffff
  5ac42e:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
  5ac431:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5ac437:	c1 f8 10             	sar    eax,0x10
  5ac43a:	89 45 8c             	mov    DWORD PTR [rbp-0x74],eax
  5ac43d:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  5ac440:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  5ac443:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5ac449:	b9 00 00 00 00       	mov    ecx,0x0
  5ac44e:	89 c6                	mov    esi,eax
  5ac450:	48 8b 05 c9 14 8e 01 	mov    rax,QWORD PTR [rip+0x18e14c9]        # 1e8d920
  5ac457:	48 89 c7             	mov    rdi,rax
  5ac45a:	e8 e1 3c 11 00       	call   6c0140
  5ac45f:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  5ac463:	48 83 7d 90 00       	cmp    QWORD PTR [rbp-0x70],0x0
  5ac468:	0f 84 67 05 00 00    	je     5ac9d5
  5ac46e:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5ac472:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ac475:	48 83 c0 10          	add    rax,0x10
  5ac479:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ac47c:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  5ac480:	be 1a 00 00 00       	mov    esi,0x1a
  5ac485:	48 89 d7             	mov    rdi,rdx
  5ac488:	ff d0                	call   rax
  5ac48a:	83 e0 04             	and    eax,0x4
  5ac48d:	85 c0                	test   eax,eax
  5ac48f:	0f 94 c0             	sete   al
  5ac492:	84 c0                	test   al,al
  5ac494:	0f 85 3e 05 00 00    	jne    5ac9d8
  5ac49a:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  5ac4a0:	89 85 9c fe ff ff    	mov    DWORD PTR [rbp-0x164],eax
  5ac4a6:	8b 85 20 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe0]
  5ac4ac:	89 85 98 fe ff ff    	mov    DWORD PTR [rbp-0x168],eax
  5ac4b2:	48 c7 45 98 00 00 00 	mov    QWORD PTR [rbp-0x68],0x0
  5ac4b9:	00 
  5ac4ba:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  5ac4c0:	83 f8 ff             	cmp    eax,0xffffffff
  5ac4c3:	75 5d                	jne    5ac522
  5ac4c5:	8b 85 98 fe ff ff    	mov    eax,DWORD PTR [rbp-0x168]
  5ac4cb:	89 c1                	mov    ecx,eax
  5ac4cd:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac4d4:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5ac4d7:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac4de:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5ac4e1:	89 c6                	mov    esi,eax
  5ac4e3:	48 8b 05 fe 04 8e 01 	mov    rax,QWORD PTR [rip+0x18e04fe]        # 1e8c9e8
  5ac4ea:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5ac4f1:	e8 14 4f 09 00       	call   64140a
  5ac4f6:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  5ac4f9:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  5ac4fd:	0f 8e d8 04 00 00    	jle    5ac9db
  5ac503:	48 8b 05 be 1f 8e 01 	mov    rax,QWORD PTR [rip+0x18e1fbe]        # 1e8e4c8
  5ac50a:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5ac511:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  5ac514:	89 d6                	mov    esi,edx
  5ac516:	48 89 c7             	mov    rdi,rax
  5ac519:	e8 10 ef f0 ff       	call   4bb42e
  5ac51e:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  5ac522:	48 c7 45 a0 00 00 00 	mov    QWORD PTR [rbp-0x60],0x0
  5ac529:	00 
  5ac52a:	48 c7 45 a8 00 00 00 	mov    QWORD PTR [rbp-0x58],0x0
  5ac531:	00 
  5ac532:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  5ac537:	74 17                	je     5ac550
  5ac539:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ac53d:	48 89 c7             	mov    rdi,rax
  5ac540:	e8 a9 d9 f0 ff       	call   4b9eee
  5ac545:	85 c0                	test   eax,eax
  5ac547:	74 07                	je     5ac550
  5ac549:	b8 01 00 00 00       	mov    eax,0x1
  5ac54e:	eb 05                	jmp    5ac555
  5ac550:	b8 00 00 00 00       	mov    eax,0x0
  5ac555:	84 c0                	test   al,al
  5ac557:	74 2a                	je     5ac583
  5ac559:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ac55d:	48 89 c7             	mov    rdi,rax
  5ac560:	e8 a3 d9 f0 ff       	call   4b9f08
  5ac565:	89 c2                	mov    edx,eax
  5ac567:	48 8b 05 5a 1f 8e 01 	mov    rax,QWORD PTR [rip+0x18e1f5a]        # 1e8e4c8
  5ac56e:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5ac575:	89 d6                	mov    esi,edx
  5ac577:	48 89 c7             	mov    rdi,rax
  5ac57a:	e8 bd 89 f2 ff       	call   4d4f3c
  5ac57f:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  5ac583:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac58a:	48 89 c7             	mov    rdi,rax
  5ac58d:	e8 5c d9 f0 ff       	call   4b9eee
  5ac592:	85 c0                	test   eax,eax
  5ac594:	0f 95 c0             	setne  al
  5ac597:	84 c0                	test   al,al
  5ac599:	74 2d                	je     5ac5c8
  5ac59b:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac5a2:	48 89 c7             	mov    rdi,rax
  5ac5a5:	e8 5e d9 f0 ff       	call   4b9f08
  5ac5aa:	89 c2                	mov    edx,eax
  5ac5ac:	48 8b 05 15 1f 8e 01 	mov    rax,QWORD PTR [rip+0x18e1f15]        # 1e8e4c8
  5ac5b3:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5ac5ba:	89 d6                	mov    esi,edx
  5ac5bc:	48 89 c7             	mov    rdi,rax
  5ac5bf:	e8 78 89 f2 ff       	call   4d4f3c
  5ac5c4:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  5ac5c8:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5ac5cc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ac5cf:	48 83 c0 10          	add    rax,0x10
  5ac5d3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ac5d6:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  5ac5da:	be 04 00 00 00       	mov    esi,0x4
  5ac5df:	48 89 d7             	mov    rdi,rdx
  5ac5e2:	ff d0                	call   rax
  5ac5e4:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  5ac5e7:	83 7d b4 02          	cmp    DWORD PTR [rbp-0x4c],0x2
  5ac5eb:	74 0a                	je     5ac5f7
  5ac5ed:	83 7d b4 15          	cmp    DWORD PTR [rbp-0x4c],0x15
  5ac5f1:	0f 85 e7 03 00 00    	jne    5ac9de
  5ac5f7:	48 8b 05 ca 1e 8e 01 	mov    rax,QWORD PTR [rip+0x18e1eca]        # 1e8e4c8
  5ac5fe:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5ac601:	89 c2                	mov    edx,eax
  5ac603:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac60a:	48 8d 88 d8 14 00 00 	lea    rcx,[rax+0x14d8]
  5ac611:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  5ac614:	89 c6                	mov    esi,eax
  5ac616:	48 89 cf             	mov    rdi,rcx
  5ac619:	e8 14 8e 10 00       	call   6b5432
  5ac61e:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  5ac621:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  5ac625:	0f 8f b6 03 00 00    	jg     5ac9e1
  5ac62b:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac632:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5ac635:	48 8d b5 98 fe ff ff 	lea    rsi,[rbp-0x168]
  5ac63c:	48 8d 8d 9c fe ff ff 	lea    rcx,[rbp-0x164]
  5ac643:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  5ac646:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5ac64a:	49 89 f0             	mov    r8,rsi
  5ac64d:	89 de                	mov    esi,ebx
  5ac64f:	48 89 c7             	mov    rdi,rax
  5ac652:	e8 1f 41 0f 00       	call   6a0776
  5ac657:	85 c0                	test   eax,eax
  5ac659:	0f 94 c0             	sete   al
  5ac65c:	84 c0                	test   al,al
  5ac65e:	0f 85 80 03 00 00    	jne    5ac9e4
  5ac664:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  5ac66a:	83 f8 ff             	cmp    eax,0xffffffff
  5ac66d:	75 5d                	jne    5ac6cc
  5ac66f:	8b 85 98 fe ff ff    	mov    eax,DWORD PTR [rbp-0x168]
  5ac675:	89 c1                	mov    ecx,eax
  5ac677:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac67e:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5ac681:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac688:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5ac68b:	89 c6                	mov    esi,eax
  5ac68d:	48 8b 05 54 03 8e 01 	mov    rax,QWORD PTR [rip+0x18e0354]        # 1e8c9e8
  5ac694:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5ac69b:	e8 6a 4d 09 00       	call   64140a
  5ac6a0:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  5ac6a3:	83 7d c8 00          	cmp    DWORD PTR [rbp-0x38],0x0
  5ac6a7:	0f 8e 3a 03 00 00    	jle    5ac9e7
  5ac6ad:	48 8b 05 14 1e 8e 01 	mov    rax,QWORD PTR [rip+0x18e1e14]        # 1e8e4c8
  5ac6b4:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5ac6bb:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  5ac6be:	89 d6                	mov    esi,edx
  5ac6c0:	48 89 c7             	mov    rdi,rax
  5ac6c3:	e8 66 ed f0 ff       	call   4bb42e
  5ac6c8:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  5ac6cc:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac6d3:	48 8d 98 d8 14 00 00 	lea    rbx,[rax+0x14d8]
  5ac6da:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  5ac6dd:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  5ac6e0:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ac6e6:	41 b8 00 00 00 00    	mov    r8d,0x0
  5ac6ec:	b9 00 00 00 00       	mov    ecx,0x0
  5ac6f1:	89 c6                	mov    esi,eax
  5ac6f3:	48 89 df             	mov    rdi,rbx
  5ac6f6:	e8 23 7b 10 00       	call   6b421e
  5ac6fb:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac702:	48 8d 95 90 fe ff ff 	lea    rdx,[rbp-0x170]
  5ac709:	48 8d 8d 94 fe ff ff 	lea    rcx,[rbp-0x16c]
  5ac710:	48 89 ce             	mov    rsi,rcx
  5ac713:	48 89 c7             	mov    rdi,rax
  5ac716:	e8 6f 35 05 00       	call   5ffc8a
  5ac71b:	c7 85 8c fe ff ff 00 	mov    DWORD PTR [rbp-0x174],0x0
  5ac722:	00 00 00 
  5ac725:	c7 85 88 fe ff ff 00 	mov    DWORD PTR [rbp-0x178],0x0
  5ac72c:	00 00 00 
  5ac72f:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  5ac735:	83 f8 ff             	cmp    eax,0xffffffff
  5ac738:	75 2d                	jne    5ac767
  5ac73a:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  5ac73f:	0f 84 a5 02 00 00    	je     5ac9ea
  5ac745:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ac749:	48 8d 95 88 fe ff ff 	lea    rdx,[rbp-0x178]
  5ac750:	48 8d 8d 8c fe ff ff 	lea    rcx,[rbp-0x174]
  5ac757:	48 89 ce             	mov    rsi,rcx
  5ac75a:	48 89 c7             	mov    rdi,rax
  5ac75d:	e8 28 35 05 00       	call   5ffc8a
  5ac762:	e9 cd 00 00 00       	jmp    5ac834
  5ac767:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  5ac76d:	83 f8 fe             	cmp    eax,0xfffffffe
  5ac770:	0f 85 a6 00 00 00    	jne    5ac81c
  5ac776:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac77d:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5ac783:	89 c6                	mov    esi,eax
  5ac785:	48 8b 05 74 18 8e 01 	mov    rax,QWORD PTR [rip+0x18e1874]        # 1e8e000
  5ac78c:	48 89 c7             	mov    rdi,rax
  5ac78f:	e8 14 b1 02 00       	call   5d78a8
  5ac794:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5ac797:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  5ac79e:	00 
  5ac79f:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  5ac7a3:	7e 4b                	jle    5ac7f0
  5ac7a5:	48 8b 05 a4 ea 8d 01 	mov    rax,QWORD PTR [rip+0x18deaa4]        # 1e8b250
  5ac7ac:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  5ac7af:	3b 45 cc             	cmp    eax,DWORD PTR [rbp-0x34]
  5ac7b2:	7e 3c                	jle    5ac7f0
  5ac7b4:	48 8b 05 45 18 8e 01 	mov    rax,QWORD PTR [rip+0x18e1845]        # 1e8e000
  5ac7bb:	48 89 c7             	mov    rdi,rax
  5ac7be:	e8 0f b1 02 00       	call   5d78d2
  5ac7c3:	48 89 c1             	mov    rcx,rax
  5ac7c6:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  5ac7c9:	48 63 d0             	movsxd rdx,eax
  5ac7cc:	48 89 d0             	mov    rax,rdx
  5ac7cf:	48 c1 e0 03          	shl    rax,0x3
  5ac7d3:	48 01 d0             	add    rax,rdx
  5ac7d6:	48 c1 e0 05          	shl    rax,0x5
  5ac7da:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5ac7de:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5ac7e2:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  5ac7e7:	74 07                	je     5ac7f0
  5ac7e9:	b8 01 00 00 00       	mov    eax,0x1
  5ac7ee:	eb 05                	jmp    5ac7f5
  5ac7f0:	b8 00 00 00 00       	mov    eax,0x0
  5ac7f5:	84 c0                	test   al,al
  5ac7f7:	0f 84 f0 01 00 00    	je     5ac9ed
  5ac7fd:	48 8d 95 88 fe ff ff 	lea    rdx,[rbp-0x178]
  5ac804:	48 8d 8d 8c fe ff ff 	lea    rcx,[rbp-0x174]
  5ac80b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5ac80f:	48 89 ce             	mov    rsi,rcx
  5ac812:	48 89 c7             	mov    rdi,rax
  5ac815:	e8 9a b2 02 00       	call   5d7ab4
  5ac81a:	eb 18                	jmp    5ac834
  5ac81c:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  5ac822:	89 85 8c fe ff ff    	mov    DWORD PTR [rbp-0x174],eax
  5ac828:	8b 85 98 fe ff ff    	mov    eax,DWORD PTR [rbp-0x168]
  5ac82e:	89 85 88 fe ff ff    	mov    DWORD PTR [rbp-0x178],eax
  5ac834:	8b 95 94 fe ff ff    	mov    edx,DWORD PTR [rbp-0x16c]
  5ac83a:	8b 85 8c fe ff ff    	mov    eax,DWORD PTR [rbp-0x174]
  5ac840:	39 c2                	cmp    edx,eax
  5ac842:	75 10                	jne    5ac854
  5ac844:	8b 95 90 fe ff ff    	mov    edx,DWORD PTR [rbp-0x170]
  5ac84a:	8b 85 88 fe ff ff    	mov    eax,DWORD PTR [rbp-0x178]
  5ac850:	39 c2                	cmp    edx,eax
  5ac852:	74 4a                	je     5ac89e
  5ac854:	8b 8d 88 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x178]
  5ac85a:	8b 95 8c fe ff ff    	mov    edx,DWORD PTR [rbp-0x174]
  5ac860:	8b 9d 90 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x170]
  5ac866:	8b 85 94 fe ff ff    	mov    eax,DWORD PTR [rbp-0x16c]
  5ac86c:	89 de                	mov    esi,ebx
  5ac86e:	89 c7                	mov    edi,eax
  5ac870:	e8 0c a5 f6 ff       	call   516d81
  5ac875:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5ac878:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5ac87b:	be 40 00 00 00       	mov    esi,0x40
  5ac880:	89 c7                	mov    edi,eax
  5ac882:	e8 54 a6 f6 ff       	call   516edb
  5ac887:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5ac88a:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac891:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  5ac894:	89 d6                	mov    esi,edx
  5ac896:	48 89 c7             	mov    rdi,rax
  5ac899:	e8 10 3d 05 00       	call   6005ae
  5ac89e:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  5ac8a3:	75 11                	jne    5ac8b6
  5ac8a5:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac8ac:	48 89 c7             	mov    rdi,rax
  5ac8af:	e8 48 1e 02 00       	call   5ce6fc
  5ac8b4:	eb 04                	jmp    5ac8ba
  5ac8b6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5ac8ba:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  5ac8be:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  5ac8c3:	74 37                	je     5ac8fc
  5ac8c5:	48 8b 75 98          	mov    rsi,QWORD PTR [rbp-0x68]
  5ac8c9:	48 8b 8d 78 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x188]
  5ac8d0:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  5ac8d3:	8b 5d 88             	mov    ebx,DWORD PTR [rbp-0x78]
  5ac8d6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ac8da:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5ac8e1:	ff 
  5ac8e2:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5ac8e9:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ac8ef:	49 89 f0             	mov    r8,rsi
  5ac8f2:	89 de                	mov    esi,ebx
  5ac8f4:	48 89 c7             	mov    rdi,rax
  5ac8f7:	e8 b6 3a f3 ff       	call   4e03b2
  5ac8fc:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  5ac8ff:	8b 4d 88             	mov    ecx,DWORD PTR [rbp-0x78]
  5ac902:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac909:	89 ce                	mov    esi,ecx
  5ac90b:	48 89 c7             	mov    rdi,rax
  5ac90e:	e8 b9 65 01 00       	call   5c2ecc
  5ac913:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac91a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ac920:	be 00 02 00 00       	mov    esi,0x200
  5ac925:	48 89 c7             	mov    rdi,rax
  5ac928:	e8 a7 31 06 00       	call   60fad4
  5ac92d:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac934:	8b 4d 8c             	mov    ecx,DWORD PTR [rbp-0x74]
  5ac937:	8b 55 88             	mov    edx,DWORD PTR [rbp-0x78]
  5ac93a:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ac940:	f3 0f 10 05 5c 70 de 	movss  xmm0,DWORD PTR [rip+0xde705c]        # 13939a4
  5ac947:	00 
  5ac948:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5ac94e:	48 89 c6             	mov    rsi,rax
  5ac951:	48 8b 05 c8 0f 8e 01 	mov    rax,QWORD PTR [rip+0x18e0fc8]        # 1e8d920
  5ac958:	48 89 c7             	mov    rdi,rax
  5ac95b:	e8 ea 48 11 00       	call   6c124a
  5ac960:	44 8b ad 98 fe ff ff 	mov    r13d,DWORD PTR [rbp-0x168]
  5ac967:	44 8b a5 9c fe ff ff 	mov    r12d,DWORD PTR [rbp-0x164]
  5ac96e:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ac975:	48 89 c7             	mov    rdi,rax
  5ac978:	e8 3f 7f f2 ff       	call   4d48bc
  5ac97d:	89 c3                	mov    ebx,eax
  5ac97f:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  5ac982:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5ac986:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ac98c:	45 89 e8             	mov    r8d,r13d
  5ac98f:	44 89 e1             	mov    ecx,r12d
  5ac992:	89 de                	mov    esi,ebx
  5ac994:	48 89 c7             	mov    rdi,rax
  5ac997:	e8 68 5e 0f 00       	call   6a2804
  5ac99c:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5ac9a3:	00 00 00 
  5ac9a6:	eb 46                	jmp    5ac9ee
  5ac9a8:	90                   	nop
  5ac9a9:	eb 43                	jmp    5ac9ee
  5ac9ab:	90                   	nop
  5ac9ac:	eb 40                	jmp    5ac9ee
  5ac9ae:	90                   	nop
  5ac9af:	eb 3d                	jmp    5ac9ee
  5ac9b1:	90                   	nop
  5ac9b2:	eb 3a                	jmp    5ac9ee
  5ac9b4:	90                   	nop
  5ac9b5:	eb 37                	jmp    5ac9ee
  5ac9b7:	90                   	nop
  5ac9b8:	eb 34                	jmp    5ac9ee
  5ac9ba:	90                   	nop
  5ac9bb:	eb 31                	jmp    5ac9ee
  5ac9bd:	90                   	nop
  5ac9be:	eb 2e                	jmp    5ac9ee
  5ac9c0:	90                   	nop
  5ac9c1:	eb 2b                	jmp    5ac9ee
  5ac9c3:	90                   	nop
  5ac9c4:	eb 28                	jmp    5ac9ee
  5ac9c6:	90                   	nop
  5ac9c7:	eb 25                	jmp    5ac9ee
  5ac9c9:	90                   	nop
  5ac9ca:	eb 22                	jmp    5ac9ee
  5ac9cc:	90                   	nop
  5ac9cd:	eb 1f                	jmp    5ac9ee
  5ac9cf:	90                   	nop
  5ac9d0:	eb 1c                	jmp    5ac9ee
  5ac9d2:	90                   	nop
  5ac9d3:	eb 19                	jmp    5ac9ee
  5ac9d5:	90                   	nop
  5ac9d6:	eb 16                	jmp    5ac9ee
  5ac9d8:	90                   	nop
  5ac9d9:	eb 13                	jmp    5ac9ee
  5ac9db:	90                   	nop
  5ac9dc:	eb 10                	jmp    5ac9ee
  5ac9de:	90                   	nop
  5ac9df:	eb 0d                	jmp    5ac9ee
  5ac9e1:	90                   	nop
  5ac9e2:	eb 0a                	jmp    5ac9ee
  5ac9e4:	90                   	nop
  5ac9e5:	eb 07                	jmp    5ac9ee
  5ac9e7:	90                   	nop
  5ac9e8:	eb 04                	jmp    5ac9ee
  5ac9ea:	90                   	nop
  5ac9eb:	eb 01                	jmp    5ac9ee
  5ac9ed:	90                   	nop
  5ac9ee:	83 bd 18 ff ff ff 00 	cmp    DWORD PTR [rbp-0xe8],0x0
  5ac9f5:	74 47                	je     5aca3e
  5ac9f7:	8b 85 74 fe ff ff    	mov    eax,DWORD PTR [rbp-0x18c]
  5ac9fd:	0f b6 d0             	movzx  edx,al
  5aca00:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5aca07:	8b bd 24 ff ff ff    	mov    edi,DWORD PTR [rbp-0xdc]
  5aca0d:	8b b5 20 ff ff ff    	mov    esi,DWORD PTR [rbp-0xe0]
  5aca13:	8b 8d 1c ff ff ff    	mov    ecx,DWORD PTR [rbp-0xe4]
  5aca19:	8b 9d 54 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x1ac]
  5aca1f:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5aca22:	41 89 f9             	mov    r9d,edi
  5aca25:	41 89 f0             	mov    r8d,esi
  5aca28:	48 89 c6             	mov    rsi,rax
  5aca2b:	48 8b 05 b6 ff 8d 01 	mov    rax,QWORD PTR [rip+0x18dffb6]        # 1e8c9e8
  5aca32:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5aca39:	e8 72 ca 09 00       	call   6494b0
  5aca3e:	8b 85 18 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe8]
  5aca44:	48 81 c4 a8 01 00 00 	add    rsp,0x1a8
  5aca4b:	5b                   	pop    rbx
  5aca4c:	41 5c                	pop    r12
  5aca4e:	41 5d                	pop    r13
  5aca50:	c9                   	leave
  5aca51:	c3                   	ret
# FUNCTION 0x6401f0 0x6405ff
  6401f0:	55                   	push   rbp
  6401f1:	48 89 e5             	mov    rbp,rsp
  6401f4:	53                   	push   rbx
  6401f5:	48 83 ec 68          	sub    rsp,0x68
  6401f9:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  6401fd:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  640201:	89 55 ac             	mov    DWORD PTR [rbp-0x54],edx
  640204:	89 4d a8             	mov    DWORD PTR [rbp-0x58],ecx
  640207:	44 89 45 a4          	mov    DWORD PTR [rbp-0x5c],r8d
  64020b:	44 89 4d a0          	mov    DWORD PTR [rbp-0x60],r9d
  64020f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  640213:	48 8b 00             	mov    rax,QWORD PTR [rax]
  640216:	48 83 c0 10          	add    rax,0x10
  64021a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64021d:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  640221:	48 89 d7             	mov    rdi,rdx
  640224:	ff d0                	call   rax
  640226:	85 c0                	test   eax,eax
  640228:	0f 95 c0             	setne  al
  64022b:	84 c0                	test   al,al
  64022d:	0f 84 c0 03 00 00    	je     6405f3
  640233:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  640237:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  64023b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64023f:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  640242:	85 c0                	test   eax,eax
  640244:	79 0a                	jns    640250
  640246:	b8 00 00 00 00       	mov    eax,0x0
  64024b:	e9 a8 03 00 00       	jmp    6405f8
  640250:	48 8b 05 11 dd 84 01 	mov    rax,QWORD PTR [rip+0x184dd11]        # 1e8df68
  640257:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  64025a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64025e:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  640261:	48 98                	cdqe
  640263:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  64026a:	48 8d 3c 02          	lea    rdi,[rdx+rax*1]
  64026e:	4c 8d 45 d4          	lea    r8,[rbp-0x2c]
  640272:	48 8d 75 d8          	lea    rsi,[rbp-0x28]
  640276:	48 8d 4d dc          	lea    rcx,[rbp-0x24]
  64027a:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  64027d:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  640280:	48 8d 5d cc          	lea    rbx,[rbp-0x34]
  640284:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  640289:	48 8d 5d d0          	lea    rbx,[rbp-0x30]
  64028d:	48 89 1c 24          	mov    QWORD PTR [rsp],rbx
  640291:	4d 89 c1             	mov    r9,r8
  640294:	49 89 f0             	mov    r8,rsi
  640297:	89 c6                	mov    esi,eax
  640299:	e8 40 98 09 00       	call   6d9ade
  64029e:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6402a1:	85 c0                	test   eax,eax
  6402a3:	0f 89 90 00 00 00    	jns    640339
  6402a9:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6402ac:	83 f8 ff             	cmp    eax,0xffffffff
  6402af:	75 3c                	jne    6402ed
  6402b1:	48 8b 05 b0 dc 84 01 	mov    rax,QWORD PTR [rip+0x184dcb0]        # 1e8df68
  6402b8:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6402bb:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6402bf:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  6402c2:	48 98                	cdqe
  6402c4:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  6402cb:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6402cf:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  6402d2:	8b 4d a8             	mov    ecx,DWORD PTR [rbp-0x58]
  6402d5:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  6402d8:	89 c6                	mov    esi,eax
  6402da:	48 8d 3d 1f 5b d6 00 	lea    rdi,[rip+0xd65b1f]        # 13a5e00
  6402e1:	b8 00 00 00 00       	mov    eax,0x0
  6402e6:	e8 79 ec 91 00       	call   f5ef64
  6402eb:	eb 42                	jmp    64032f
  6402ed:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6402f0:	83 f8 fe             	cmp    eax,0xfffffffe
  6402f3:	75 3a                	jne    64032f
  6402f5:	48 8b 05 6c dc 84 01 	mov    rax,QWORD PTR [rip+0x184dc6c]        # 1e8df68
  6402fc:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6402ff:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  640303:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  640306:	48 98                	cdqe
  640308:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  64030f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  640313:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  640316:	8b 4d a8             	mov    ecx,DWORD PTR [rbp-0x58]
  640319:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  64031c:	89 c6                	mov    esi,eax
  64031e:	48 8d 3d 0b 5b d6 00 	lea    rdi,[rip+0xd65b0b]        # 13a5e30
  640325:	b8 00 00 00 00       	mov    eax,0x0
  64032a:	e8 35 ec 91 00       	call   f5ef64
  64032f:	b8 00 00 00 00       	mov    eax,0x0
  640334:	e9 bf 02 00 00       	jmp    6405f8
  640339:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64033d:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  640340:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  640343:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  640347:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  64034a:	85 c0                	test   eax,eax
  64034c:	0f 88 c7 00 00 00    	js     640419
  640352:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  640356:	48 89 c7             	mov    rdi,rax
  640359:	e8 cc 45 e9 ff       	call   4d492a
  64035e:	85 c0                	test   eax,eax
  640360:	0f 94 c0             	sete   al
  640363:	84 c0                	test   al,al
  640365:	74 70                	je     6403d7
  640367:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64036b:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  640371:	83 f8 04             	cmp    eax,0x4
  640374:	75 07                	jne    64037d
  640376:	b8 02 00 00 00       	mov    eax,0x2
  64037b:	eb 05                	jmp    640382
  64037d:	b8 00 00 00 00       	mov    eax,0x0
  640382:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  640386:	8b 92 84 00 00 00    	mov    edx,DWORD PTR [rdx+0x84]
  64038c:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  640390:	8b 99 80 00 00 00    	mov    ebx,DWORD PTR [rcx+0x80]
  640396:	48 8b 0d cb db 84 01 	mov    rcx,QWORD PTR [rip+0x184dbcb]        # 1e8df68
  64039d:	48 8b 31             	mov    rsi,QWORD PTR [rcx]
  6403a0:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  6403a4:	8b 49 74             	mov    ecx,DWORD PTR [rcx+0x74]
  6403a7:	48 63 c9             	movsxd rcx,ecx
  6403aa:	48 69 c9 70 0c 00 00 	imul   rcx,rcx,0xc70
  6403b1:	48 8d 0c 0e          	lea    rcx,[rsi+rcx*1]
  6403b5:	48 8b 71 18          	mov    rsi,QWORD PTR [rcx+0x18]
  6403b9:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  6403bd:	8b 49 7c             	mov    ecx,DWORD PTR [rcx+0x7c]
  6403c0:	48 63 c9             	movsxd rcx,ecx
  6403c3:	48 69 c9 88 1f 00 00 	imul   rcx,rcx,0x1f88
  6403ca:	48 8d 3c 0e          	lea    rdi,[rsi+rcx*1]
  6403ce:	89 c1                	mov    ecx,eax
  6403d0:	89 de                	mov    esi,ebx
  6403d2:	e8 b5 00 09 00       	call   6d048c
  6403d7:	83 7d a4 00          	cmp    DWORD PTR [rbp-0x5c],0x0
  6403db:	74 3c                	je     640419
  6403dd:	c6 45 c0 29          	mov    BYTE PTR [rbp-0x40],0x29
  6403e1:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6403e5:	48 89 c7             	mov    rdi,rax
  6403e8:	e8 dd 9a e7 ff       	call   4b9eca
  6403ed:	89 45 c1             	mov    DWORD PTR [rbp-0x3f],eax
  6403f0:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6403f4:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  6403f8:	41 b8 64 00 00 00    	mov    r8d,0x64
  6403fe:	b9 09 00 00 00       	mov    ecx,0x9
  640403:	48 89 c6             	mov    rsi,rax
  640406:	48 8b 05 db c5 84 01 	mov    rax,QWORD PTR [rip+0x184c5db]        # 1e8c9e8
  64040d:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  640414:	e8 31 80 00 00       	call   64844a
  640419:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  64041c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  640420:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx
  640423:	48 8b 05 3e db 84 01 	mov    rax,QWORD PTR [rip+0x184db3e]        # 1e8df68
  64042a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  64042d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  640431:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  640434:	48 98                	cdqe
  640436:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  64043d:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  640441:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  640445:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  640448:	48 98                	cdqe
  64044a:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  640451:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  640455:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  640458:	89 c2                	mov    edx,eax
  64045a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64045e:	89 50 78             	mov    DWORD PTR [rax+0x78],edx
  640461:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  640464:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  640468:	89 90 80 00 00 00    	mov    DWORD PTR [rax+0x80],edx
  64046e:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  640471:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  640475:	89 90 84 00 00 00    	mov    DWORD PTR [rax+0x84],edx
  64047b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64047f:	c7 80 88 00 00 00 00 	mov    DWORD PTR [rax+0x88],0x0
  640486:	00 00 00 
  640489:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  64048c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  640490:	89 90 8c 00 00 00    	mov    DWORD PTR [rax+0x8c],edx
  640496:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  640499:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64049d:	89 90 90 00 00 00    	mov    DWORD PTR [rax+0x90],edx
  6404a3:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6404a6:	39 45 ec             	cmp    DWORD PTR [rbp-0x14],eax
  6404a9:	0f 84 8b 00 00 00    	je     64053a
  6404af:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6404b3:	48 89 c7             	mov    rdi,rax
  6404b6:	e8 01 44 e9 ff       	call   4d48bc
  6404bb:	89 c1                	mov    ecx,eax
  6404bd:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6404c0:	48 8b 05 a1 da 84 01 	mov    rax,QWORD PTR [rip+0x184daa1]        # 1e8df68
  6404c7:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6404ca:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6404ce:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  6404d1:	48 98                	cdqe
  6404d3:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  6404da:	48 01 c3             	add    rbx,rax
  6404dd:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6404e0:	89 c6                	mov    esi,eax
  6404e2:	48 89 df             	mov    rdi,rbx
  6404e5:	e8 f4 cb 09 00       	call   6dd0de
  6404ea:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6404ee:	48 89 c7             	mov    rdi,rax
  6404f1:	e8 f8 99 e7 ff       	call   4b9eee
  6404f6:	85 c0                	test   eax,eax
  6404f8:	0f 95 c0             	setne  al
  6404fb:	84 c0                	test   al,al
  6404fd:	74 3b                	je     64053a
  6404ff:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  640503:	48 89 c7             	mov    rdi,rax
  640506:	e8 fd 99 e7 ff       	call   4b9f08
  64050b:	89 c1                	mov    ecx,eax
  64050d:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  640510:	48 8b 05 51 da 84 01 	mov    rax,QWORD PTR [rip+0x184da51]        # 1e8df68
  640517:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  64051a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64051e:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  640521:	48 98                	cdqe
  640523:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  64052a:	48 01 c3             	add    rbx,rax
  64052d:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  640530:	89 c6                	mov    esi,eax
  640532:	48 89 df             	mov    rdi,rbx
  640535:	e8 c8 cf 09 00       	call   6dd502
  64053a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64053e:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  640544:	83 f8 04             	cmp    eax,0x4
  640547:	74 10                	je     640559
  640549:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64054d:	48 89 c7             	mov    rdi,rax
  640550:	e8 d5 43 e9 ff       	call   4d492a
  640555:	85 c0                	test   eax,eax
  640557:	75 07                	jne    640560
  640559:	b8 01 00 00 00       	mov    eax,0x1
  64055e:	eb 05                	jmp    640565
  640560:	b8 00 00 00 00       	mov    eax,0x0
  640565:	84 c0                	test   al,al
  640567:	74 11                	je     64057a
  640569:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  64056c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  640570:	89 d6                	mov    esi,edx
  640572:	48 89 c7             	mov    rdi,rax
  640575:	e8 22 dd f8 ff       	call   5ce29c
  64057a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64057e:	c7 80 88 00 00 00 00 	mov    DWORD PTR [rax+0x88],0x0
  640585:	00 00 00 
  640588:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64058c:	ba 01 00 00 00       	mov    edx,0x1
  640591:	be 00 00 00 01       	mov    esi,0x1000000
  640596:	48 89 c7             	mov    rdi,rax
  640599:	e8 fa 8d f6 ff       	call   5a9398
  64059e:	83 7d a0 00          	cmp    DWORD PTR [rbp-0x60],0x0
  6405a2:	74 2e                	je     6405d2
  6405a4:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6405a8:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  6405af:	41 b9 00 00 00 00    	mov    r9d,0x0
  6405b5:	41 b8 00 00 00 00    	mov    r8d,0x0
  6405bb:	b9 00 00 00 00       	mov    ecx,0x0
  6405c0:	ba 00 00 00 00       	mov    edx,0x0
  6405c5:	be 0d 00 00 00       	mov    esi,0xd
  6405ca:	48 89 c7             	mov    rdi,rax
  6405cd:	e8 de ab f6 ff       	call   5ab1b0
  6405d2:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6405d6:	48 8d 90 58 10 00 00 	lea    rdx,[rax+0x1058]
  6405dd:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6405e1:	48 89 c6             	mov    rsi,rax
  6405e4:	48 89 d7             	mov    rdi,rdx
  6405e7:	e8 ee 02 fb ff       	call   5f08da
  6405ec:	b8 01 00 00 00       	mov    eax,0x1
  6405f1:	eb 05                	jmp    6405f8
  6405f3:	b8 00 00 00 00       	mov    eax,0x0
  6405f8:	48 83 c4 68          	add    rsp,0x68
  6405fc:	5b                   	pop    rbx
  6405fd:	c9                   	leave
  6405fe:	c3                   	ret
# FUNCTION 0x5bbd96 0x5bc02b
  5bbd96:	55                   	push   rbp
  5bbd97:	48 89 e5             	mov    rbp,rsp
  5bbd9a:	53                   	push   rbx
  5bbd9b:	48 83 ec 28          	sub    rsp,0x28
  5bbd9f:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5bbda3:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  5bbda6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbdaa:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5bbdb0:	83 f8 07             	cmp    eax,0x7
  5bbdb3:	75 29                	jne    5bbdde
  5bbdb5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbdb9:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5bbdc0:	98                   	cwde
  5bbdc1:	89 c6                	mov    esi,eax
  5bbdc3:	48 8b 05 56 1b 8d 01 	mov    rax,QWORD PTR [rip+0x18d1b56]        # 1e8d920
  5bbdca:	48 89 c7             	mov    rdi,rax
  5bbdcd:	e8 7e b4 01 00       	call   5d7250
  5bbdd2:	83 f8 17             	cmp    eax,0x17
  5bbdd5:	75 07                	jne    5bbdde
  5bbdd7:	b8 01 00 00 00       	mov    eax,0x1
  5bbddc:	eb 05                	jmp    5bbde3
  5bbdde:	b8 00 00 00 00       	mov    eax,0x0
  5bbde3:	0f b6 c0             	movzx  eax,al
  5bbde6:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5bbde9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbded:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bbdf3:	be 77 01 00 00       	mov    esi,0x177
  5bbdf8:	48 89 c7             	mov    rdi,rax
  5bbdfb:	e8 3a 8a f1 ff       	call   4d483a
  5bbe00:	85 c0                	test   eax,eax
  5bbe02:	75 0d                	jne    5bbe11
  5bbe04:	83 7d d4 20          	cmp    DWORD PTR [rbp-0x2c],0x20
  5bbe08:	7e 07                	jle    5bbe11
  5bbe0a:	b8 01 00 00 00       	mov    eax,0x1
  5bbe0f:	eb 05                	jmp    5bbe16
  5bbe11:	b8 00 00 00 00       	mov    eax,0x0
  5bbe16:	84 c0                	test   al,al
  5bbe18:	74 07                	je     5bbe21
  5bbe1a:	c7 45 d4 1f 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1f
  5bbe21:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  5bbe28:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5bbe2b:	ba 43 08 21 84       	mov    edx,0x84210843
  5bbe30:	89 c8                	mov    eax,ecx
  5bbe32:	f7 ea                	imul   edx
  5bbe34:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  5bbe37:	89 c2                	mov    edx,eax
  5bbe39:	c1 fa 04             	sar    edx,0x4
  5bbe3c:	89 c8                	mov    eax,ecx
  5bbe3e:	c1 f8 1f             	sar    eax,0x1f
  5bbe41:	89 d1                	mov    ecx,edx
  5bbe43:	29 c1                	sub    ecx,eax
  5bbe45:	89 c8                	mov    eax,ecx
  5bbe47:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5bbe4a:	e9 a0 00 00 00       	jmp    5bbeef
  5bbe4f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbe53:	8b 88 f8 12 00 00    	mov    ecx,DWORD PTR [rax+0x12f8]
  5bbe59:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbe5d:	8b 90 f4 12 00 00    	mov    edx,DWORD PTR [rax+0x12f4]
  5bbe63:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbe67:	be 1f 00 00 00       	mov    esi,0x1f
  5bbe6c:	48 89 c7             	mov    rdi,rax
  5bbe6f:	e8 20 3f 04 00       	call   5ffd94
  5bbe74:	85 c0                	test   eax,eax
  5bbe76:	0f 95 c0             	setne  al
  5bbe79:	84 c0                	test   al,al
  5bbe7b:	74 57                	je     5bbed4
  5bbe7d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbe81:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bbe87:	be b9 00 00 00       	mov    esi,0xb9
  5bbe8c:	48 89 c7             	mov    rdi,rax
  5bbe8f:	e8 a6 89 f1 ff       	call   4d483a
  5bbe94:	85 c0                	test   eax,eax
  5bbe96:	0f 9f c0             	setg   al
  5bbe99:	84 c0                	test   al,al
  5bbe9b:	74 17                	je     5bbeb4
  5bbe9d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbea1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bbea7:	be 74 00 00 00       	mov    esi,0x74
  5bbeac:	48 89 c7             	mov    rdi,rax
  5bbeaf:	e8 e0 28 05 00       	call   60e794
  5bbeb4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbeb8:	48 8d 90 58 10 00 00 	lea    rdx,[rax+0x1058]
  5bbebf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbec3:	48 89 c6             	mov    rsi,rax
  5bbec6:	48 89 d7             	mov    rdi,rdx
  5bbec9:	e8 0c 4a 03 00       	call   5f08da
  5bbece:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  5bbed2:	eb 1b                	jmp    5bbeef
  5bbed4:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  5bbed8:	0f 85 42 01 00 00    	jne    5bc020
  5bbede:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbee2:	48 89 c7             	mov    rdi,rax
  5bbee5:	e8 8c a3 ff ff       	call   5b6276
  5bbeea:	e9 35 01 00 00       	jmp    5bc024
  5bbeef:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  5bbef2:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  5bbef5:	0f 9c c0             	setl   al
  5bbef8:	84 c0                	test   al,al
  5bbefa:	0f 85 4f ff ff ff    	jne    5bbe4f
  5bbf00:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5bbf03:	ba 43 08 21 84       	mov    edx,0x84210843
  5bbf08:	89 c8                	mov    eax,ecx
  5bbf0a:	f7 ea                	imul   edx
  5bbf0c:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  5bbf0f:	89 c2                	mov    edx,eax
  5bbf11:	c1 fa 04             	sar    edx,0x4
  5bbf14:	89 c8                	mov    eax,ecx
  5bbf16:	c1 f8 1f             	sar    eax,0x1f
  5bbf19:	29 c2                	sub    edx,eax
  5bbf1b:	89 d0                	mov    eax,edx
  5bbf1d:	c1 e0 05             	shl    eax,0x5
  5bbf20:	29 d0                	sub    eax,edx
  5bbf22:	89 ca                	mov    edx,ecx
  5bbf24:	29 c2                	sub    edx,eax
  5bbf26:	85 d2                	test   edx,edx
  5bbf28:	0f 84 be 00 00 00    	je     5bbfec
  5bbf2e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbf32:	8b b8 f8 12 00 00    	mov    edi,DWORD PTR [rax+0x12f8]
  5bbf38:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbf3c:	8b b0 f4 12 00 00    	mov    esi,DWORD PTR [rax+0x12f4]
  5bbf42:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5bbf45:	ba 43 08 21 84       	mov    edx,0x84210843
  5bbf4a:	89 c8                	mov    eax,ecx
  5bbf4c:	f7 ea                	imul   edx
  5bbf4e:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  5bbf51:	89 c2                	mov    edx,eax
  5bbf53:	c1 fa 04             	sar    edx,0x4
  5bbf56:	89 c8                	mov    eax,ecx
  5bbf58:	c1 f8 1f             	sar    eax,0x1f
  5bbf5b:	89 d3                	mov    ebx,edx
  5bbf5d:	29 c3                	sub    ebx,eax
  5bbf5f:	89 d8                	mov    eax,ebx
  5bbf61:	c1 e0 05             	shl    eax,0x5
  5bbf64:	29 d8                	sub    eax,ebx
  5bbf66:	89 cb                	mov    ebx,ecx
  5bbf68:	29 c3                	sub    ebx,eax
  5bbf6a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbf6e:	89 f9                	mov    ecx,edi
  5bbf70:	89 f2                	mov    edx,esi
  5bbf72:	89 de                	mov    esi,ebx
  5bbf74:	48 89 c7             	mov    rdi,rax
  5bbf77:	e8 18 3e 04 00       	call   5ffd94
  5bbf7c:	85 c0                	test   eax,eax
  5bbf7e:	0f 95 c0             	setne  al
  5bbf81:	84 c0                	test   al,al
  5bbf83:	74 53                	je     5bbfd8
  5bbf85:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbf89:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bbf8f:	be b9 00 00 00       	mov    esi,0xb9
  5bbf94:	48 89 c7             	mov    rdi,rax
  5bbf97:	e8 9e 88 f1 ff       	call   4d483a
  5bbf9c:	85 c0                	test   eax,eax
  5bbf9e:	0f 9f c0             	setg   al
  5bbfa1:	84 c0                	test   al,al
  5bbfa3:	74 17                	je     5bbfbc
  5bbfa5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbfa9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bbfaf:	be 74 00 00 00       	mov    esi,0x74
  5bbfb4:	48 89 c7             	mov    rdi,rax
  5bbfb7:	e8 d8 27 05 00       	call   60e794
  5bbfbc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbfc0:	48 8d 90 58 10 00 00 	lea    rdx,[rax+0x1058]
  5bbfc7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbfcb:	48 89 c6             	mov    rsi,rax
  5bbfce:	48 89 d7             	mov    rdi,rdx
  5bbfd1:	e8 04 49 03 00       	call   5f08da
  5bbfd6:	eb 14                	jmp    5bbfec
  5bbfd8:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  5bbfdc:	75 45                	jne    5bc023
  5bbfde:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbfe2:	48 89 c7             	mov    rdi,rax
  5bbfe5:	e8 8c a2 ff ff       	call   5b6276
  5bbfea:	eb 38                	jmp    5bc024
  5bbfec:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbff0:	ba 01 00 00 00       	mov    edx,0x1
  5bbff5:	be 00 00 00 01       	mov    esi,0x1000000
  5bbffa:	48 89 c7             	mov    rdi,rax
  5bbffd:	e8 96 d3 fe ff       	call   5a9398
  5bc002:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  5bc006:	75 1c                	jne    5bc024
  5bc008:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bc00c:	ba 00 00 00 00       	mov    edx,0x0
  5bc011:	be 00 04 00 00       	mov    esi,0x400
  5bc016:	48 89 c7             	mov    rdi,rax
  5bc019:	e8 7a d3 fe ff       	call   5a9398
  5bc01e:	eb 04                	jmp    5bc024
  5bc020:	90                   	nop
  5bc021:	eb 01                	jmp    5bc024
  5bc023:	90                   	nop
  5bc024:	48 83 c4 28          	add    rsp,0x28
  5bc028:	5b                   	pop    rbx
  5bc029:	c9                   	leave
  5bc02a:	c3                   	ret
# FUNCTION 0x5bcb1e 0x5bce03
  5bcb1e:	55                   	push   rbp
  5bcb1f:	48 89 e5             	mov    rbp,rsp
  5bcb22:	53                   	push   rbx
  5bcb23:	48 83 ec 38          	sub    rsp,0x38
  5bcb27:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  5bcb2b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcb2f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bcb35:	be a8 00 00 00       	mov    esi,0xa8
  5bcb3a:	48 89 c7             	mov    rdi,rax
  5bcb3d:	e8 f8 7c f1 ff       	call   4d483a
  5bcb42:	83 e0 02             	and    eax,0x2
  5bcb45:	85 c0                	test   eax,eax
  5bcb47:	0f 95 c0             	setne  al
  5bcb4a:	84 c0                	test   al,al
  5bcb4c:	74 11                	je     5bcb5f
  5bcb4e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcb52:	48 89 c7             	mov    rdi,rax
  5bcb55:	e8 1c 97 ff ff       	call   5b6276
  5bcb5a:	e9 9d 02 00 00       	jmp    5bcdfc
  5bcb5f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcb63:	0f b7 80 cc 14 00 00 	movzx  eax,WORD PTR [rax+0x14cc]
  5bcb6a:	66 83 f8 64          	cmp    ax,0x64
  5bcb6e:	7e 18                	jle    5bcb88
  5bcb70:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcb74:	ba 00 00 00 00       	mov    edx,0x0
  5bcb79:	be 00 00 00 02       	mov    esi,0x2000000
  5bcb7e:	48 89 c7             	mov    rdi,rax
  5bcb81:	e8 12 c8 fe ff       	call   5a9398
  5bcb86:	eb 24                	jmp    5bcbac
  5bcb88:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcb8c:	be 00 01 00 00       	mov    esi,0x100
  5bcb91:	48 89 c7             	mov    rdi,rax
  5bcb94:	e8 49 7d f1 ff       	call   4d48e2
  5bcb99:	89 c2                	mov    edx,eax
  5bcb9b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcb9f:	be 00 00 00 02       	mov    esi,0x2000000
  5bcba4:	48 89 c7             	mov    rdi,rax
  5bcba7:	e8 ec c7 fe ff       	call   5a9398
  5bcbac:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcbb0:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bcbb6:	be 77 01 00 00       	mov    esi,0x177
  5bcbbb:	48 89 c7             	mov    rdi,rax
  5bcbbe:	e8 77 7c f1 ff       	call   4d483a
  5bcbc3:	85 c0                	test   eax,eax
  5bcbc5:	0f 9f c0             	setg   al
  5bcbc8:	84 c0                	test   al,al
  5bcbca:	0f 84 bd 01 00 00    	je     5bcd8d
  5bcbd0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcbd4:	48 89 c7             	mov    rdi,rax
  5bcbd7:	e8 12 d3 ef ff       	call   4b9eee
  5bcbdc:	85 c0                	test   eax,eax
  5bcbde:	74 15                	je     5bcbf5
  5bcbe0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcbe4:	be 00 00 00 02       	mov    esi,0x2000000
  5bcbe9:	48 89 c7             	mov    rdi,rax
  5bcbec:	e8 f1 7c f1 ff       	call   4d48e2
  5bcbf1:	85 c0                	test   eax,eax
  5bcbf3:	74 07                	je     5bcbfc
  5bcbf5:	b8 01 00 00 00       	mov    eax,0x1
  5bcbfa:	eb 05                	jmp    5bcc01
  5bcbfc:	b8 00 00 00 00       	mov    eax,0x0
  5bcc01:	84 c0                	test   al,al
  5bcc03:	0f 84 76 01 00 00    	je     5bcd7f
  5bcc09:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcc0d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bcc13:	be 79 01 00 00       	mov    esi,0x179
  5bcc18:	48 89 c7             	mov    rdi,rax
  5bcc1b:	e8 1a 7c f1 ff       	call   4d483a
  5bcc20:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5bcc23:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  5bcc27:	0f 94 c0             	sete   al
  5bcc2a:	84 c0                	test   al,al
  5bcc2c:	74 07                	je     5bcc35
  5bcc2e:	c7 45 e4 12 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x12
  5bcc35:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcc39:	8b 80 cc 18 00 00    	mov    eax,DWORD PTR [rax+0x18cc]
  5bcc3f:	89 c2                	mov    edx,eax
  5bcc41:	c1 fa 1f             	sar    edx,0x1f
  5bcc44:	f7 7d e4             	idiv   DWORD PTR [rbp-0x1c]
  5bcc47:	89 d0                	mov    eax,edx
  5bcc49:	85 c0                	test   eax,eax
  5bcc4b:	0f 85 15 01 00 00    	jne    5bcd66
  5bcc51:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcc55:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bcc5b:	be 77 01 00 00       	mov    esi,0x177
  5bcc60:	48 89 c7             	mov    rdi,rax
  5bcc63:	e8 d2 7b f1 ff       	call   4d483a
  5bcc68:	89 c1                	mov    ecx,eax
  5bcc6a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcc6e:	8b 80 cc 18 00 00    	mov    eax,DWORD PTR [rax+0x18cc]
  5bcc74:	89 c2                	mov    edx,eax
  5bcc76:	c1 fa 1f             	sar    edx,0x1f
  5bcc79:	f7 7d e4             	idiv   DWORD PTR [rbp-0x1c]
  5bcc7c:	83 c0 01             	add    eax,0x1
  5bcc7f:	0f af c1             	imul   eax,ecx
  5bcc82:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  5bcc86:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5bcc8d:	b9 00 00 00 00       	mov    ecx,0x0
  5bcc92:	89 c2                	mov    edx,eax
  5bcc94:	be 7a 01 00 00       	mov    esi,0x17a
  5bcc99:	48 89 df             	mov    rdi,rbx
  5bcc9c:	e8 3f df 04 00       	call   60abe0
  5bcca1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcca5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bccab:	be 9a 00 00 00       	mov    esi,0x9a
  5bccb0:	48 89 c7             	mov    rdi,rax
  5bccb3:	e8 82 7b f1 ff       	call   4d483a
  5bccb8:	89 c3                	mov    ebx,eax
  5bccba:	c1 e3 08             	shl    ebx,0x8
  5bccbd:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bccc1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bccc7:	be 99 00 00 00       	mov    esi,0x99
  5bcccc:	48 89 c7             	mov    rdi,rax
  5bcccf:	e8 66 7b f1 ff       	call   4d483a
  5bccd4:	8d 04 03             	lea    eax,[rbx+rax*1]
  5bccd7:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  5bccda:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bccde:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bcce4:	48 89 c7             	mov    rdi,rax
  5bcce7:	e8 38 db 04 00       	call   60a824
  5bccec:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bccf0:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bccf6:	be 9a 00 00 00       	mov    esi,0x9a
  5bccfb:	48 89 c7             	mov    rdi,rax
  5bccfe:	e8 37 7b f1 ff       	call   4d483a
  5bcd03:	89 c3                	mov    ebx,eax
  5bcd05:	c1 e3 08             	shl    ebx,0x8
  5bcd08:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcd0c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bcd12:	be 99 00 00 00       	mov    esi,0x99
  5bcd17:	48 89 c7             	mov    rdi,rax
  5bcd1a:	e8 1b 7b f1 ff       	call   4d483a
  5bcd1f:	8d 04 03             	lea    eax,[rbx+rax*1]
  5bcd22:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5bcd25:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5bcd28:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  5bcd2b:	74 39                	je     5bcd66
  5bcd2d:	66 c7 45 d0 2c 00    	mov    WORD PTR [rbp-0x30],0x2c
  5bcd33:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5bcd36:	66 89 45 d2          	mov    WORD PTR [rbp-0x2e],ax
  5bcd3a:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  5bcd3e:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5bcd42:	41 b8 01 00 00 00    	mov    r8d,0x1
  5bcd48:	48 89 d1             	mov    rcx,rdx
  5bcd4b:	ba 01 00 00 00       	mov    edx,0x1
  5bcd50:	48 89 c6             	mov    rsi,rax
  5bcd53:	48 8b 05 8e fc 8c 01 	mov    rax,QWORD PTR [rip+0x18cfc8e]        # 1e8c9e8
  5bcd5a:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5bcd61:	e8 fc f4 08 00       	call   64c262
  5bcd66:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcd6a:	8b 80 cc 18 00 00    	mov    eax,DWORD PTR [rax+0x18cc]
  5bcd70:	8d 50 01             	lea    edx,[rax+0x1]
  5bcd73:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcd77:	89 90 cc 18 00 00    	mov    DWORD PTR [rax+0x18cc],edx
  5bcd7d:	eb 0e                	jmp    5bcd8d
  5bcd7f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcd83:	c7 80 cc 18 00 00 00 	mov    DWORD PTR [rax+0x18cc],0x0
  5bcd8a:	00 00 00 
  5bcd8d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcd91:	8b 80 fc 12 00 00    	mov    eax,DWORD PTR [rax+0x12fc]
  5bcd97:	c1 e8 10             	shr    eax,0x10
  5bcd9a:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5bcd9d:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  5bcda1:	7e 13                	jle    5bcdb6
  5bcda3:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  5bcda6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcdaa:	89 d6                	mov    esi,edx
  5bcdac:	48 89 c7             	mov    rdi,rax
  5bcdaf:	e8 e2 ef ff ff       	call   5bbd96
  5bcdb4:	eb 46                	jmp    5bcdfc
  5bcdb6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcdba:	be 00 00 00 02       	mov    esi,0x2000000
  5bcdbf:	48 89 c7             	mov    rdi,rax
  5bcdc2:	e8 1b 7b f1 ff       	call   4d48e2
  5bcdc7:	85 c0                	test   eax,eax
  5bcdc9:	74 07                	je     5bcdd2
  5bcdcb:	b8 9a 00 00 00       	mov    eax,0x9a
  5bcdd0:	eb 05                	jmp    5bcdd7
  5bcdd2:	b8 99 00 00 00       	mov    eax,0x99
  5bcdd7:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  5bcddb:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5bcde2:	89 c6                	mov    esi,eax
  5bcde4:	48 89 d7             	mov    rdi,rdx
  5bcde7:	e8 4e 7a f1 ff       	call   4d483a
  5bcdec:	89 c2                	mov    edx,eax
  5bcdee:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcdf2:	89 d6                	mov    esi,edx
  5bcdf4:	48 89 c7             	mov    rdi,rax
  5bcdf7:	e8 9a ef ff ff       	call   5bbd96
  5bcdfc:	48 83 c4 38          	add    rsp,0x38
  5bce00:	5b                   	pop    rbx
  5bce01:	c9                   	leave
  5bce02:	c3                   	ret
# FUNCTION 0x5ffd94 0x600595
  5ffd94:	55                   	push   rbp
  5ffd95:	48 89 e5             	mov    rbp,rsp
  5ffd98:	53                   	push   rbx
  5ffd99:	48 83 ec 78          	sub    rsp,0x78
  5ffd9d:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  5ffda1:	89 75 a4             	mov    DWORD PTR [rbp-0x5c],esi
  5ffda4:	89 55 a0             	mov    DWORD PTR [rbp-0x60],edx
  5ffda7:	89 4d 9c             	mov    DWORD PTR [rbp-0x64],ecx
  5ffdaa:	83 7d a4 00          	cmp    DWORD PTR [rbp-0x5c],0x0
  5ffdae:	7f 0a                	jg     5ffdba
  5ffdb0:	b8 00 00 00 00       	mov    eax,0x0
  5ffdb5:	e9 d4 07 00 00       	jmp    60058e
  5ffdba:	83 7d a4 1f          	cmp    DWORD PTR [rbp-0x5c],0x1f
  5ffdbe:	7e 07                	jle    5ffdc7
  5ffdc0:	c7 45 a4 1f 00 00 00 	mov    DWORD PTR [rbp-0x5c],0x1f
  5ffdc7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5ffdcb:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5ffdce:	85 c0                	test   eax,eax
  5ffdd0:	79 0a                	jns    5ffddc
  5ffdd2:	b8 00 00 00 00       	mov    eax,0x0
  5ffdd7:	e9 b2 07 00 00       	jmp    60058e
  5ffddc:	48 8d 4d b8          	lea    rcx,[rbp-0x48]
  5ffde0:	48 8d 55 bc          	lea    rdx,[rbp-0x44]
  5ffde4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5ffde8:	49 89 c8             	mov    r8,rcx
  5ffdeb:	48 89 d1             	mov    rcx,rdx
  5ffdee:	ba 00 00 00 00       	mov    edx,0x0
  5ffdf3:	be 00 00 00 00       	mov    esi,0x0
  5ffdf8:	48 89 c7             	mov    rdi,rax
  5ffdfb:	e8 12 ff ff ff       	call   5ffd12
  5ffe00:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  5ffe03:	89 c2                	mov    edx,eax
  5ffe05:	c1 e2 0a             	shl    edx,0xa
  5ffe08:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5ffe0c:	8b 80 8c 00 00 00    	mov    eax,DWORD PTR [rax+0x8c]
  5ffe12:	8d 04 02             	lea    eax,[rdx+rax*1]
  5ffe15:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  5ffe18:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  5ffe1b:	89 c2                	mov    edx,eax
  5ffe1d:	c1 e2 0a             	shl    edx,0xa
  5ffe20:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5ffe24:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  5ffe2a:	8d 04 02             	lea    eax,[rdx+rax*1]
  5ffe2d:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  5ffe30:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5ffe34:	8b 50 0c             	mov    edx,DWORD PTR [rax+0xc]
  5ffe37:	48 8b 05 8a e6 88 01 	mov    rax,QWORD PTR [rip+0x188e68a]        # 1e8e4c8
  5ffe3e:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5ffe45:	89 d6                	mov    esi,edx
  5ffe47:	48 89 c7             	mov    rdi,rax
  5ffe4a:	e8 df b5 eb ff       	call   4bb42e
  5ffe4f:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5ffe53:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  5ffe5a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5ffe5e:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  5ffe65:	0f be c0             	movsx  eax,al
  5ffe68:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  5ffe6b:	8b 4d b4             	mov    ecx,DWORD PTR [rbp-0x4c]
  5ffe6e:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  5ffe71:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  5ffe74:	48 8b 5d a8          	mov    rbx,QWORD PTR [rbp-0x58]
  5ffe78:	48 8d bb 18 01 00 00 	lea    rdi,[rbx+0x118]
  5ffe7f:	44 8b 45 9c          	mov    r8d,DWORD PTR [rbp-0x64]
  5ffe83:	8b 75 a0             	mov    esi,DWORD PTR [rbp-0x60]
  5ffe86:	48 8d 5d b4          	lea    rbx,[rbp-0x4c]
  5ffe8a:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  5ffe8f:	8b 5d a4             	mov    ebx,DWORD PTR [rbp-0x5c]
  5ffe92:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5ffe95:	45 89 c1             	mov    r9d,r8d
  5ffe98:	41 89 f0             	mov    r8d,esi
  5ffe9b:	89 c6                	mov    esi,eax
  5ffe9d:	e8 02 a0 fe ff       	call   5e9ea4
  5ffea2:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5ffea5:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  5ffea8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5ffeac:	89 d6                	mov    esi,edx
  5ffeae:	48 89 c7             	mov    rdi,rax
  5ffeb1:	e8 f8 06 00 00       	call   6005ae
  5ffeb6:	83 7d d0 01          	cmp    DWORD PTR [rbp-0x30],0x1
  5ffeba:	0f 85 b8 00 00 00    	jne    5fff78
  5ffec0:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5ffec3:	be 40 00 00 00       	mov    esi,0x40
  5ffec8:	89 c7                	mov    edi,eax
  5ffeca:	e8 af 79 fd ff       	call   5d787e
  5ffecf:	0f af 45 a4          	imul   eax,DWORD PTR [rbp-0x5c]
  5ffed3:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  5ffed6:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5ffed9:	be 40 00 00 00       	mov    esi,0x40
  5ffede:	89 c7                	mov    edi,eax
  5ffee0:	e8 6f 79 fd ff       	call   5d7854
  5ffee5:	0f af 45 a4          	imul   eax,DWORD PTR [rbp-0x5c]
  5ffee9:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  5ffeec:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5ffef0:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5ffef3:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  5ffef6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5ffefa:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5fff00:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5fff03:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5fff07:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  5fff0d:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5fff10:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5fff14:	8b 80 8c 00 00 00    	mov    eax,DWORD PTR [rax+0x8c]
  5fff1a:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5fff1d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5fff21:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  5fff27:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5fff2a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5fff2e:	8b 90 8c 00 00 00    	mov    edx,DWORD PTR [rax+0x8c]
  5fff34:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  5fff37:	01 c2                	add    edx,eax
  5fff39:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5fff3d:	89 90 8c 00 00 00    	mov    DWORD PTR [rax+0x8c],edx
  5fff43:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5fff47:	8b 90 90 00 00 00    	mov    edx,DWORD PTR [rax+0x90]
  5fff4d:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  5fff50:	01 c2                	add    edx,eax
  5fff52:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5fff56:	89 90 90 00 00 00    	mov    DWORD PTR [rax+0x90],edx
  5fff5c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5fff60:	be 00 04 00 00       	mov    esi,0x400
  5fff65:	48 89 c7             	mov    rdi,rax
  5fff68:	e8 51 6f fd ff       	call   5d6ebe
  5fff6d:	85 c0                	test   eax,eax
  5fff6f:	0f 94 c0             	sete   al
  5fff72:	84 c0                	test   al,al
  5fff74:	75 0c                	jne    5fff82
  5fff76:	eb 7a                	jmp    5ffff2
  5fff78:	b8 00 00 00 00       	mov    eax,0x0
  5fff7d:	e9 0c 06 00 00       	jmp    60058e
  5fff82:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5fff86:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5fff8c:	83 f8 04             	cmp    eax,0x4
  5fff8f:	75 07                	jne    5fff98
  5fff91:	b8 02 00 00 00       	mov    eax,0x2
  5fff96:	eb 05                	jmp    5fff9d
  5fff98:	b8 00 00 00 00       	mov    eax,0x0
  5fff9d:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5fffa1:	8b 92 84 00 00 00    	mov    edx,DWORD PTR [rdx+0x84]
  5fffa7:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  5fffab:	8b 99 80 00 00 00    	mov    ebx,DWORD PTR [rcx+0x80]
  5fffb1:	48 8b 0d b0 df 88 01 	mov    rcx,QWORD PTR [rip+0x188dfb0]        # 1e8df68
  5fffb8:	48 8b 31             	mov    rsi,QWORD PTR [rcx]
  5fffbb:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  5fffbf:	8b 49 74             	mov    ecx,DWORD PTR [rcx+0x74]
  5fffc2:	48 63 c9             	movsxd rcx,ecx
  5fffc5:	48 69 c9 70 0c 00 00 	imul   rcx,rcx,0xc70
  5fffcc:	48 8d 0c 0e          	lea    rcx,[rsi+rcx*1]
  5fffd0:	48 8b 71 18          	mov    rsi,QWORD PTR [rcx+0x18]
  5fffd4:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  5fffd8:	8b 49 7c             	mov    ecx,DWORD PTR [rcx+0x7c]
  5fffdb:	48 63 c9             	movsxd rcx,ecx
  5fffde:	48 69 c9 88 1f 00 00 	imul   rcx,rcx,0x1f88
  5fffe5:	48 8d 3c 0e          	lea    rdi,[rsi+rcx*1]
  5fffe9:	89 c1                	mov    ecx,eax
  5fffeb:	89 de                	mov    esi,ebx
  5fffed:	e8 9a 04 0d 00       	call   6d048c
  5ffff2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5ffff6:	8b 80 8c 00 00 00    	mov    eax,DWORD PTR [rax+0x8c]
  5ffffc:	85 c0                	test   eax,eax
  5ffffe:	79 33                	jns    600033
  600000:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600004:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  60000a:	8d 50 ff             	lea    edx,[rax-0x1]
  60000d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600011:	89 90 80 00 00 00    	mov    DWORD PTR [rax+0x80],edx
  600017:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60001b:	8b 80 8c 00 00 00    	mov    eax,DWORD PTR [rax+0x8c]
  600021:	8d 90 00 80 00 00    	lea    edx,[rax+0x8000]
  600027:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60002b:	89 90 8c 00 00 00    	mov    DWORD PTR [rax+0x8c],edx
  600031:	eb 42                	jmp    600075
  600033:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600037:	8b 80 8c 00 00 00    	mov    eax,DWORD PTR [rax+0x8c]
  60003d:	3d 00 80 00 00       	cmp    eax,0x8000
  600042:	7e 31                	jle    600075
  600044:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600048:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  60004e:	8d 50 01             	lea    edx,[rax+0x1]
  600051:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600055:	89 90 80 00 00 00    	mov    DWORD PTR [rax+0x80],edx
  60005b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60005f:	8b 80 8c 00 00 00    	mov    eax,DWORD PTR [rax+0x8c]
  600065:	8d 90 00 80 ff ff    	lea    edx,[rax-0x8000]
  60006b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60006f:	89 90 8c 00 00 00    	mov    DWORD PTR [rax+0x8c],edx
  600075:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600079:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  60007f:	85 c0                	test   eax,eax
  600081:	79 33                	jns    6000b6
  600083:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600087:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  60008d:	8d 50 ff             	lea    edx,[rax-0x1]
  600090:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600094:	89 90 84 00 00 00    	mov    DWORD PTR [rax+0x84],edx
  60009a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60009e:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  6000a4:	8d 90 00 80 00 00    	lea    edx,[rax+0x8000]
  6000aa:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6000ae:	89 90 90 00 00 00    	mov    DWORD PTR [rax+0x90],edx
  6000b4:	eb 42                	jmp    6000f8
  6000b6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6000ba:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  6000c0:	3d 00 80 00 00       	cmp    eax,0x8000
  6000c5:	7e 31                	jle    6000f8
  6000c7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6000cb:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  6000d1:	8d 50 01             	lea    edx,[rax+0x1]
  6000d4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6000d8:	89 90 84 00 00 00    	mov    DWORD PTR [rax+0x84],edx
  6000de:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6000e2:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  6000e8:	8d 90 00 80 ff ff    	lea    edx,[rax-0x8000]
  6000ee:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6000f2:	89 90 90 00 00 00    	mov    DWORD PTR [rax+0x90],edx
  6000f8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6000fc:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  600102:	85 c0                	test   eax,eax
  600104:	79 5c                	jns    600162
  600106:	48 8b 05 5b de 88 01 	mov    rax,QWORD PTR [rip+0x188de5b]        # 1e8df68
  60010d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  600110:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600114:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  600117:	48 98                	cdqe
  600119:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  600120:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  600124:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  600128:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60012c:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  60012f:	48 98                	cdqe
  600131:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  600138:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  60013c:	8b 90 30 01 00 00    	mov    edx,DWORD PTR [rax+0x130]
  600142:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600146:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx
  600149:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60014d:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  600153:	8d 50 10             	lea    edx,[rax+0x10]
  600156:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60015a:	89 90 80 00 00 00    	mov    DWORD PTR [rax+0x80],edx
  600160:	eb 69                	jmp    6001cb
  600162:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600166:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  60016c:	83 f8 0f             	cmp    eax,0xf
  60016f:	7e 5a                	jle    6001cb
  600171:	48 8b 05 f0 dd 88 01 	mov    rax,QWORD PTR [rip+0x188ddf0]        # 1e8df68
  600178:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  60017b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60017f:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  600182:	48 98                	cdqe
  600184:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  60018b:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  60018f:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  600193:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600197:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  60019a:	48 98                	cdqe
  60019c:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6001a3:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6001a7:	8b 90 40 01 00 00    	mov    edx,DWORD PTR [rax+0x140]
  6001ad:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6001b1:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx
  6001b4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6001b8:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  6001be:	8d 50 f0             	lea    edx,[rax-0x10]
  6001c1:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6001c5:	89 90 80 00 00 00    	mov    DWORD PTR [rax+0x80],edx
  6001cb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6001cf:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  6001d2:	85 c0                	test   eax,eax
  6001d4:	0f 88 6c 01 00 00    	js     600346
  6001da:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6001de:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  6001e4:	85 c0                	test   eax,eax
  6001e6:	79 5c                	jns    600244
  6001e8:	48 8b 05 79 dd 88 01 	mov    rax,QWORD PTR [rip+0x188dd79]        # 1e8df68
  6001ef:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6001f2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6001f6:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  6001f9:	48 98                	cdqe
  6001fb:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  600202:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  600206:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  60020a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60020e:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  600211:	48 98                	cdqe
  600213:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  60021a:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  60021e:	8b 90 38 01 00 00    	mov    edx,DWORD PTR [rax+0x138]
  600224:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600228:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx
  60022b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60022f:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  600235:	8d 50 20             	lea    edx,[rax+0x20]
  600238:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60023c:	89 90 84 00 00 00    	mov    DWORD PTR [rax+0x84],edx
  600242:	eb 69                	jmp    6002ad
  600244:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600248:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  60024e:	83 f8 1f             	cmp    eax,0x1f
  600251:	7e 5a                	jle    6002ad
  600253:	48 8b 05 0e dd 88 01 	mov    rax,QWORD PTR [rip+0x188dd0e]        # 1e8df68
  60025a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  60025d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600261:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  600264:	48 98                	cdqe
  600266:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  60026d:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  600271:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  600275:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600279:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  60027c:	48 98                	cdqe
  60027e:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  600285:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  600289:	8b 90 28 01 00 00    	mov    edx,DWORD PTR [rax+0x128]
  60028f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600293:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx
  600296:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60029a:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  6002a0:	8d 50 e0             	lea    edx,[rax-0x20]
  6002a3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6002a7:	89 90 84 00 00 00    	mov    DWORD PTR [rax+0x84],edx
  6002ad:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6002b1:	be 00 04 00 00       	mov    esi,0x400
  6002b6:	48 89 c7             	mov    rdi,rax
  6002b9:	e8 00 6c fd ff       	call   5d6ebe
  6002be:	85 c0                	test   eax,eax
  6002c0:	0f 94 c0             	sete   al
  6002c3:	84 c0                	test   al,al
  6002c5:	0f 84 49 01 00 00    	je     600414
  6002cb:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6002cf:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  6002d5:	83 f8 04             	cmp    eax,0x4
  6002d8:	75 07                	jne    6002e1
  6002da:	b8 02 00 00 00       	mov    eax,0x2
  6002df:	eb 05                	jmp    6002e6
  6002e1:	b8 00 00 00 00       	mov    eax,0x0
  6002e6:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  6002ea:	8b 92 84 00 00 00    	mov    edx,DWORD PTR [rdx+0x84]
  6002f0:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  6002f4:	8b 99 80 00 00 00    	mov    ebx,DWORD PTR [rcx+0x80]
  6002fa:	48 8b 0d 67 dc 88 01 	mov    rcx,QWORD PTR [rip+0x188dc67]        # 1e8df68
  600301:	48 8b 31             	mov    rsi,QWORD PTR [rcx]
  600304:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  600308:	8b 49 74             	mov    ecx,DWORD PTR [rcx+0x74]
  60030b:	48 63 c9             	movsxd rcx,ecx
  60030e:	48 69 c9 70 0c 00 00 	imul   rcx,rcx,0xc70
  600315:	48 8d 0c 0e          	lea    rcx,[rsi+rcx*1]
  600319:	48 8b 71 18          	mov    rsi,QWORD PTR [rcx+0x18]
  60031d:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  600321:	8b 49 7c             	mov    ecx,DWORD PTR [rcx+0x7c]
  600324:	48 63 c9             	movsxd rcx,ecx
  600327:	48 69 c9 88 1f 00 00 	imul   rcx,rcx,0x1f88
  60032e:	48 8d 3c 0e          	lea    rdi,[rsi+rcx*1]
  600332:	41 b8 00 00 00 00    	mov    r8d,0x0
  600338:	89 c1                	mov    ecx,eax
  60033a:	89 de                	mov    esi,ebx
  60033c:	e8 75 f7 0c 00       	call   6cfab6
  600341:	e9 ce 00 00 00       	jmp    600414
  600346:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60034a:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  60034d:	83 f8 ff             	cmp    eax,0xffffffff
  600350:	0f 85 be 00 00 00    	jne    600414
  600356:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60035a:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  60035d:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx
  600360:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600364:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  600367:	89 90 80 00 00 00    	mov    DWORD PTR [rax+0x80],edx
  60036d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600371:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  600374:	89 90 84 00 00 00    	mov    DWORD PTR [rax+0x84],edx
  60037a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60037e:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  600381:	89 90 8c 00 00 00    	mov    DWORD PTR [rax+0x8c],edx
  600387:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60038b:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  60038e:	89 90 90 00 00 00    	mov    DWORD PTR [rax+0x90],edx
  600394:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  600398:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  60039e:	83 f8 04             	cmp    eax,0x4
  6003a1:	75 07                	jne    6003aa
  6003a3:	b8 02 00 00 00       	mov    eax,0x2
  6003a8:	eb 05                	jmp    6003af
  6003aa:	b8 00 00 00 00       	mov    eax,0x0
  6003af:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  6003b3:	8b 92 84 00 00 00    	mov    edx,DWORD PTR [rdx+0x84]
  6003b9:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  6003bd:	8b 99 80 00 00 00    	mov    ebx,DWORD PTR [rcx+0x80]
  6003c3:	48 8b 0d 9e db 88 01 	mov    rcx,QWORD PTR [rip+0x188db9e]        # 1e8df68
  6003ca:	48 8b 31             	mov    rsi,QWORD PTR [rcx]
  6003cd:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  6003d1:	8b 49 74             	mov    ecx,DWORD PTR [rcx+0x74]
  6003d4:	48 63 c9             	movsxd rcx,ecx
  6003d7:	48 69 c9 70 0c 00 00 	imul   rcx,rcx,0xc70
  6003de:	48 8d 0c 0e          	lea    rcx,[rsi+rcx*1]
  6003e2:	48 8b 71 18          	mov    rsi,QWORD PTR [rcx+0x18]
  6003e6:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  6003ea:	8b 49 7c             	mov    ecx,DWORD PTR [rcx+0x7c]
  6003ed:	48 63 c9             	movsxd rcx,ecx
  6003f0:	48 69 c9 88 1f 00 00 	imul   rcx,rcx,0x1f88
  6003f7:	48 8d 3c 0e          	lea    rdi,[rsi+rcx*1]
  6003fb:	41 b8 00 00 00 00    	mov    r8d,0x0
  600401:	89 c1                	mov    ecx,eax
  600403:	89 de                	mov    esi,ebx
  600405:	e8 ac f6 0c 00       	call   6cfab6
  60040a:	b8 00 00 00 00       	mov    eax,0x0
  60040f:	e9 7a 01 00 00       	jmp    60058e
  600414:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600418:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  60041b:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  60041e:	0f 84 65 01 00 00    	je     600589
  600424:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600428:	8b 48 0c             	mov    ecx,DWORD PTR [rax+0xc]
  60042b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60042f:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  600432:	48 8b 05 2f db 88 01 	mov    rax,QWORD PTR [rip+0x188db2f]        # 1e8df68
  600439:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  60043c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600440:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  600443:	48 98                	cdqe
  600445:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  60044c:	48 01 c3             	add    rbx,rax
  60044f:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  600452:	89 c6                	mov    esi,eax
  600454:	48 89 df             	mov    rdi,rbx
  600457:	e8 82 cc 0d 00       	call   6dd0de
  60045c:	48 8b 05 05 db 88 01 	mov    rax,QWORD PTR [rip+0x188db05]        # 1e8df68
  600463:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  600466:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60046a:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  60046d:	48 98                	cdqe
  60046f:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  600476:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  60047a:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  60047e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600482:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  600485:	48 98                	cdqe
  600487:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  60048e:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  600492:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  600495:	89 c2                	mov    edx,eax
  600497:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60049b:	89 50 78             	mov    DWORD PTR [rax+0x78],edx
  60049e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6004a2:	48 89 c7             	mov    rdi,rax
  6004a5:	e8 44 9a eb ff       	call   4b9eee
  6004aa:	85 c0                	test   eax,eax
  6004ac:	74 15                	je     6004c3
  6004ae:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6004b2:	8b 80 3c 01 00 00    	mov    eax,DWORD PTR [rax+0x13c]
  6004b8:	85 c0                	test   eax,eax
  6004ba:	7e 07                	jle    6004c3
  6004bc:	b8 01 00 00 00       	mov    eax,0x1
  6004c1:	eb 05                	jmp    6004c8
  6004c3:	b8 00 00 00 00       	mov    eax,0x0
  6004c8:	84 c0                	test   al,al
  6004ca:	0f 84 b9 00 00 00    	je     600589
  6004d0:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6004d4:	8b 90 3c 01 00 00    	mov    edx,DWORD PTR [rax+0x13c]
  6004da:	48 8b 05 e7 df 88 01 	mov    rax,QWORD PTR [rip+0x188dfe7]        # 1e8e4c8
  6004e1:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  6004e8:	89 d6                	mov    esi,edx
  6004ea:	48 89 c7             	mov    rdi,rax
  6004ed:	e8 4a 4a ed ff       	call   4d4f3c
  6004f2:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6004f6:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6004fb:	0f 84 88 00 00 00    	je     600589
  600501:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600505:	8b 88 3c 01 00 00    	mov    ecx,DWORD PTR [rax+0x13c]
  60050b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  60050f:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  600512:	48 8b 05 4f da 88 01 	mov    rax,QWORD PTR [rip+0x188da4f]        # 1e8df68
  600519:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  60051c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600520:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  600523:	48 98                	cdqe
  600525:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  60052c:	48 01 c3             	add    rbx,rax
  60052f:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  600532:	89 c6                	mov    esi,eax
  600534:	48 89 df             	mov    rdi,rbx
  600537:	e8 c6 cf 0d 00       	call   6dd502
  60053c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600540:	8b 40 78             	mov    eax,DWORD PTR [rax+0x78]
  600543:	89 c1                	mov    ecx,eax
  600545:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600549:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  60054c:	89 c2                	mov    edx,eax
  60054e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  600552:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  600556:	48 81 c3 c8 51 00 00 	add    rbx,0x51c8
  60055d:	41 89 c8             	mov    r8d,ecx
  600560:	89 d1                	mov    ecx,edx
  600562:	48 89 c2             	mov    rdx,rax
  600565:	be 02 00 00 00       	mov    esi,0x2
  60056a:	48 89 df             	mov    rdi,rbx
  60056d:	e8 84 0f 20 00       	call   8014f6
  600572:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  600576:	48 05 a8 03 00 00    	add    rax,0x3a8
  60057c:	be 02 00 00 00       	mov    esi,0x2
  600581:	48 89 c7             	mov    rdi,rax
  600584:	e8 dd 80 16 00       	call   768666
  600589:	b8 01 00 00 00       	mov    eax,0x1
  60058e:	48 83 c4 78          	add    rsp,0x78
  600592:	5b                   	pop    rbx
  600593:	c9                   	leave
  600594:	c3                   	ret
# FUNCTION 0x5e9ea4 0x5ea5c2
  5e9ea4:	55                   	push   rbp
  5e9ea5:	48 89 e5             	mov    rbp,rsp
  5e9ea8:	53                   	push   rbx
  5e9ea9:	48 83 ec 58          	sub    rsp,0x58
  5e9ead:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  5e9eb1:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  5e9eb4:	89 55 b0             	mov    DWORD PTR [rbp-0x50],edx
  5e9eb7:	89 4d ac             	mov    DWORD PTR [rbp-0x54],ecx
  5e9eba:	44 89 45 a8          	mov    DWORD PTR [rbp-0x58],r8d
  5e9ebe:	44 89 4d a4          	mov    DWORD PTR [rbp-0x5c],r9d
  5e9ec2:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  5e9ec5:	89 c6                	mov    esi,eax
  5e9ec7:	c1 fe 0a             	sar    esi,0xa
  5e9eca:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5e9ecd:	89 c3                	mov    ebx,eax
  5e9ecf:	c1 fb 0a             	sar    ebx,0xa
  5e9ed2:	8b 4d a4             	mov    ecx,DWORD PTR [rbp-0x5c]
  5e9ed5:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  5e9ed8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9edc:	41 b9 10 00 00 00    	mov    r9d,0x10
  5e9ee2:	41 89 c8             	mov    r8d,ecx
  5e9ee5:	89 d1                	mov    ecx,edx
  5e9ee7:	89 f2                	mov    edx,esi
  5e9ee9:	89 de                	mov    esi,ebx
  5e9eeb:	48 89 c7             	mov    rdi,rax
  5e9eee:	e8 fd 06 00 00       	call   5ea5f0
  5e9ef3:	85 c0                	test   eax,eax
  5e9ef5:	0f 94 c0             	sete   al
  5e9ef8:	84 c0                	test   al,al
  5e9efa:	74 2b                	je     5e9f27
  5e9efc:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9f00:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  5e9f07:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9f0b:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  5e9f12:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9f16:	c7 40 1c 00 00 00 00 	mov    DWORD PTR [rax+0x1c],0x0
  5e9f1d:	b8 00 00 00 00       	mov    eax,0x0
  5e9f22:	e9 94 06 00 00       	jmp    5ea5bb
  5e9f27:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  5e9f2a:	89 c6                	mov    esi,eax
  5e9f2c:	c1 fe 0a             	sar    esi,0xa
  5e9f2f:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5e9f32:	89 c3                	mov    ebx,eax
  5e9f34:	c1 fb 0a             	sar    ebx,0xa
  5e9f37:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  5e9f3a:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  5e9f3d:	89 d1                	mov    ecx,edx
  5e9f3f:	89 c2                	mov    edx,eax
  5e9f41:	89 df                	mov    edi,ebx
  5e9f43:	e8 39 ce f2 ff       	call   516d81
  5e9f48:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  5e9f4b:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5e9f4e:	be 40 00 00 00       	mov    esi,0x40
  5e9f53:	89 c7                	mov    edi,eax
  5e9f55:	e8 24 d9 fe ff       	call   5d787e
  5e9f5a:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5e9f5e:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5e9f61:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5e9f64:	be 40 00 00 00       	mov    esi,0x40
  5e9f69:	89 c7                	mov    edi,eax
  5e9f6b:	e8 e4 d8 fe ff       	call   5d7854
  5e9f70:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5e9f74:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5e9f77:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  5e9f7a:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  5e9f7d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9f81:	89 ce                	mov    esi,ecx
  5e9f83:	48 89 c7             	mov    rdi,rax
  5e9f86:	e8 c7 06 00 00       	call   5ea652
  5e9f8b:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5e9f8e:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  5e9f92:	75 1e                	jne    5e9fb2
  5e9f94:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9f98:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  5e9f9f:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  5e9fa3:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5e9fa6:	89 10                	mov    DWORD PTR [rax],edx
  5e9fa8:	b8 01 00 00 00       	mov    eax,0x1
  5e9fad:	e9 09 06 00 00       	jmp    5ea5bb
  5e9fb2:	81 7d d8 ff 00 00 00 	cmp    DWORD PTR [rbp-0x28],0xff
  5e9fb9:	75 0a                	jne    5e9fc5
  5e9fbb:	b8 ff ff ff ff       	mov    eax,0xffffffff
  5e9fc0:	e9 f6 05 00 00       	jmp    5ea5bb
  5e9fc5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9fc9:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  5e9fcc:	85 c0                	test   eax,eax
  5e9fce:	0f 85 19 03 00 00    	jne    5ea2ed
  5e9fd4:	48 8b 05 8d 3f 8a 01 	mov    rax,QWORD PTR [rip+0x18a3f8d]        # 1e8df68
  5e9fdb:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5e9fde:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9fe2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5e9fe5:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5e9fe8:	48 98                	cdqe
  5e9fea:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5e9ff1:	48 8d 0c 02          	lea    rcx,[rdx+rax*1]
  5e9ff5:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  5e9ff8:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  5e9ffb:	89 c6                	mov    esi,eax
  5e9ffd:	48 89 cf             	mov    rdi,rcx
  5ea000:	e8 99 fc 0e 00       	call   6d9c9e
  5ea005:	0f b6 c0             	movzx  eax,al
  5ea008:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5ea00b:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  5ea00f:	74 3c                	je     5ea04d
  5ea011:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  5ea014:	89 c6                	mov    esi,eax
  5ea016:	c1 fe 0a             	sar    esi,0xa
  5ea019:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5ea01c:	89 c3                	mov    ebx,eax
  5ea01e:	c1 fb 0a             	sar    ebx,0xa
  5ea021:	8b 4d a4             	mov    ecx,DWORD PTR [rbp-0x5c]
  5ea024:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  5ea027:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea02b:	41 b9 40 00 00 00    	mov    r9d,0x40
  5ea031:	41 89 c8             	mov    r8d,ecx
  5ea034:	89 d1                	mov    ecx,edx
  5ea036:	89 f2                	mov    edx,esi
  5ea038:	89 de                	mov    esi,ebx
  5ea03a:	48 89 c7             	mov    rdi,rax
  5ea03d:	e8 ae 05 00 00       	call   5ea5f0
  5ea042:	85 c0                	test   eax,eax
  5ea044:	75 07                	jne    5ea04d
  5ea046:	b8 01 00 00 00       	mov    eax,0x1
  5ea04b:	eb 05                	jmp    5ea052
  5ea04d:	b8 00 00 00 00       	mov    eax,0x0
  5ea052:	84 c0                	test   al,al
  5ea054:	74 15                	je     5ea06b
  5ea056:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea05a:	c7 40 1c 00 00 00 00 	mov    DWORD PTR [rax+0x1c],0x0
  5ea061:	b8 00 00 00 00       	mov    eax,0x0
  5ea066:	e9 50 05 00 00       	jmp    5ea5bb
  5ea06b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea06f:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5ea072:	8d 50 01             	lea    edx,[rax+0x1]
  5ea075:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea079:	89 50 1c             	mov    DWORD PTR [rax+0x1c],edx
  5ea07c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea080:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5ea083:	83 f8 01             	cmp    eax,0x1
  5ea086:	7e 15                	jle    5ea09d
  5ea088:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea08c:	c7 40 1c 00 00 00 00 	mov    DWORD PTR [rax+0x1c],0x0
  5ea093:	b8 00 00 00 00       	mov    eax,0x0
  5ea098:	e9 1e 05 00 00       	jmp    5ea5bb
  5ea09d:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5ea0a0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea0a4:	89 d6                	mov    esi,edx
  5ea0a6:	48 89 c7             	mov    rdi,rax
  5ea0a9:	e8 14 05 00 00       	call   5ea5c2
  5ea0ae:	83 c0 08             	add    eax,0x8
  5ea0b1:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5ea0b4:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5ea0b7:	89 c2                	mov    edx,eax
  5ea0b9:	83 e2 07             	and    edx,0x7
  5ea0bc:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea0c0:	89 d6                	mov    esi,edx
  5ea0c2:	48 89 c7             	mov    rdi,rax
  5ea0c5:	e8 12 05 00 00       	call   5ea5dc
  5ea0ca:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5ea0cd:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea0d0:	be 40 00 00 00       	mov    esi,0x40
  5ea0d5:	89 c7                	mov    edi,eax
  5ea0d7:	e8 a2 d7 fe ff       	call   5d787e
  5ea0dc:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea0e0:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5ea0e3:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea0e6:	be 40 00 00 00       	mov    esi,0x40
  5ea0eb:	89 c7                	mov    edi,eax
  5ea0ed:	e8 62 d7 fe ff       	call   5d7854
  5ea0f2:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea0f6:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5ea0f9:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  5ea0fc:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  5ea0ff:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea103:	89 ce                	mov    esi,ecx
  5ea105:	48 89 c7             	mov    rdi,rax
  5ea108:	e8 45 05 00 00       	call   5ea652
  5ea10d:	85 c0                	test   eax,eax
  5ea10f:	0f 94 c0             	sete   al
  5ea112:	84 c0                	test   al,al
  5ea114:	74 73                	je     5ea189
  5ea116:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea11a:	c7 40 14 01 00 00 00 	mov    DWORD PTR [rax+0x14],0x1
  5ea121:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea125:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  5ea12c:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea12f:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  5ea132:	7d 11                	jge    5ea145
  5ea134:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea137:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5ea13a:	89 d1                	mov    ecx,edx
  5ea13c:	29 c1                	sub    ecx,eax
  5ea13e:	89 c8                	mov    eax,ecx
  5ea140:	83 f8 04             	cmp    eax,0x4
  5ea143:	7e 19                	jle    5ea15e
  5ea145:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea148:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  5ea14b:	7e 1e                	jle    5ea16b
  5ea14d:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5ea150:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5ea153:	89 d1                	mov    ecx,edx
  5ea155:	29 c1                	sub    ecx,eax
  5ea157:	89 c8                	mov    eax,ecx
  5ea159:	83 f8 3b             	cmp    eax,0x3b
  5ea15c:	7e 0d                	jle    5ea16b
  5ea15e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea162:	c7 40 18 00 00 00 00 	mov    DWORD PTR [rax+0x18],0x0
  5ea169:	eb 0b                	jmp    5ea176
  5ea16b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea16f:	c7 40 18 01 00 00 00 	mov    DWORD PTR [rax+0x18],0x1
  5ea176:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  5ea17a:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5ea17d:	89 10                	mov    DWORD PTR [rax],edx
  5ea17f:	b8 01 00 00 00       	mov    eax,0x1
  5ea184:	e9 32 04 00 00       	jmp    5ea5bb
  5ea189:	c7 45 dc 01 00 00 00 	mov    DWORD PTR [rbp-0x24],0x1
  5ea190:	e9 3f 01 00 00       	jmp    5ea2d4
  5ea195:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5ea198:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  5ea19b:	8d 04 02             	lea    eax,[rdx+rax*1]
  5ea19e:	89 c2                	mov    edx,eax
  5ea1a0:	83 e2 07             	and    edx,0x7
  5ea1a3:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea1a7:	89 d6                	mov    esi,edx
  5ea1a9:	48 89 c7             	mov    rdi,rax
  5ea1ac:	e8 2b 04 00 00       	call   5ea5dc
  5ea1b1:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5ea1b4:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea1b7:	be 40 00 00 00       	mov    esi,0x40
  5ea1bc:	89 c7                	mov    edi,eax
  5ea1be:	e8 bb d6 fe ff       	call   5d787e
  5ea1c3:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea1c7:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5ea1ca:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea1cd:	be 40 00 00 00       	mov    esi,0x40
  5ea1d2:	89 c7                	mov    edi,eax
  5ea1d4:	e8 7b d6 fe ff       	call   5d7854
  5ea1d9:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea1dd:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5ea1e0:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  5ea1e3:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  5ea1e6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea1ea:	89 ce                	mov    esi,ecx
  5ea1ec:	48 89 c7             	mov    rdi,rax
  5ea1ef:	e8 5e 04 00 00       	call   5ea652
  5ea1f4:	85 c0                	test   eax,eax
  5ea1f6:	0f 94 c0             	sete   al
  5ea1f9:	84 c0                	test   al,al
  5ea1fb:	74 34                	je     5ea231
  5ea1fd:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea201:	c7 40 14 01 00 00 00 	mov    DWORD PTR [rax+0x14],0x1
  5ea208:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea20c:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  5ea213:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea217:	c7 40 18 01 00 00 00 	mov    DWORD PTR [rax+0x18],0x1
  5ea21e:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  5ea222:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5ea225:	89 10                	mov    DWORD PTR [rax],edx
  5ea227:	b8 01 00 00 00       	mov    eax,0x1
  5ea22c:	e9 8a 03 00 00       	jmp    5ea5bb
  5ea231:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5ea234:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  5ea237:	89 d1                	mov    ecx,edx
  5ea239:	29 c1                	sub    ecx,eax
  5ea23b:	89 c8                	mov    eax,ecx
  5ea23d:	89 c2                	mov    edx,eax
  5ea23f:	83 e2 07             	and    edx,0x7
  5ea242:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea246:	89 d6                	mov    esi,edx
  5ea248:	48 89 c7             	mov    rdi,rax
  5ea24b:	e8 8c 03 00 00       	call   5ea5dc
  5ea250:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5ea253:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea256:	be 40 00 00 00       	mov    esi,0x40
  5ea25b:	89 c7                	mov    edi,eax
  5ea25d:	e8 1c d6 fe ff       	call   5d787e
  5ea262:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea266:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5ea269:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea26c:	be 40 00 00 00       	mov    esi,0x40
  5ea271:	89 c7                	mov    edi,eax
  5ea273:	e8 dc d5 fe ff       	call   5d7854
  5ea278:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea27c:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5ea27f:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  5ea282:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  5ea285:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea289:	89 ce                	mov    esi,ecx
  5ea28b:	48 89 c7             	mov    rdi,rax
  5ea28e:	e8 bf 03 00 00       	call   5ea652
  5ea293:	85 c0                	test   eax,eax
  5ea295:	0f 94 c0             	sete   al
  5ea298:	84 c0                	test   al,al
  5ea29a:	74 34                	je     5ea2d0
  5ea29c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea2a0:	c7 40 14 01 00 00 00 	mov    DWORD PTR [rax+0x14],0x1
  5ea2a7:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea2ab:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  5ea2b2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea2b6:	c7 40 18 00 00 00 00 	mov    DWORD PTR [rax+0x18],0x0
  5ea2bd:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  5ea2c1:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5ea2c4:	89 10                	mov    DWORD PTR [rax],edx
  5ea2c6:	b8 01 00 00 00       	mov    eax,0x1
  5ea2cb:	e9 eb 02 00 00       	jmp    5ea5bb
  5ea2d0:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  5ea2d4:	83 7d dc 03          	cmp    DWORD PTR [rbp-0x24],0x3
  5ea2d8:	0f 9e c0             	setle  al
  5ea2db:	84 c0                	test   al,al
  5ea2dd:	0f 85 b2 fe ff ff    	jne    5ea195
  5ea2e3:	b8 00 00 00 00       	mov    eax,0x0
  5ea2e8:	e9 ce 02 00 00       	jmp    5ea5bb
  5ea2ed:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea2f1:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  5ea2f4:	83 f8 59             	cmp    eax,0x59
  5ea2f7:	7e 15                	jle    5ea30e
  5ea2f9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea2fd:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  5ea304:	b8 00 00 00 00       	mov    eax,0x0
  5ea309:	e9 ad 02 00 00       	jmp    5ea5bb
  5ea30e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea312:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  5ea315:	8d 50 01             	lea    edx,[rax+0x1]
  5ea318:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea31c:	89 50 10             	mov    DWORD PTR [rax+0x10],edx
  5ea31f:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  5ea322:	be 40 00 00 00       	mov    esi,0x40
  5ea327:	89 c7                	mov    edi,eax
  5ea329:	e8 50 d5 fe ff       	call   5d787e
  5ea32e:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea332:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5ea335:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  5ea338:	be 40 00 00 00       	mov    esi,0x40
  5ea33d:	89 c7                	mov    edi,eax
  5ea33f:	e8 10 d5 fe ff       	call   5d7854
  5ea344:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea348:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5ea34b:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  5ea34e:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  5ea351:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea355:	89 ce                	mov    esi,ecx
  5ea357:	48 89 c7             	mov    rdi,rax
  5ea35a:	e8 f3 02 00 00       	call   5ea652
  5ea35f:	85 c0                	test   eax,eax
  5ea361:	0f 94 c0             	sete   al
  5ea364:	84 c0                	test   al,al
  5ea366:	74 13                	je     5ea37b
  5ea368:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  5ea36c:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  5ea36f:	89 10                	mov    DWORD PTR [rax],edx
  5ea371:	b8 01 00 00 00       	mov    eax,0x1
  5ea376:	e9 40 02 00 00       	jmp    5ea5bb
  5ea37b:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5ea37e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea382:	89 d6                	mov    esi,edx
  5ea384:	48 89 c7             	mov    rdi,rax
  5ea387:	e8 36 02 00 00       	call   5ea5c2
  5ea38c:	83 c0 08             	add    eax,0x8
  5ea38f:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  5ea392:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea396:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  5ea399:	83 f8 01             	cmp    eax,0x1
  5ea39c:	0f 85 0f 01 00 00    	jne    5ea4b1
  5ea3a2:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  5ea3a5:	89 c2                	mov    edx,eax
  5ea3a7:	83 e2 07             	and    edx,0x7
  5ea3aa:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea3ae:	89 d6                	mov    esi,edx
  5ea3b0:	48 89 c7             	mov    rdi,rax
  5ea3b3:	e8 24 02 00 00       	call   5ea5dc
  5ea3b8:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5ea3bb:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea3be:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  5ea3c1:	7d 11                	jge    5ea3d4
  5ea3c3:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea3c6:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5ea3c9:	89 d1                	mov    ecx,edx
  5ea3cb:	29 c1                	sub    ecx,eax
  5ea3cd:	89 c8                	mov    eax,ecx
  5ea3cf:	83 f8 04             	cmp    eax,0x4
  5ea3d2:	7e 19                	jle    5ea3ed
  5ea3d4:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea3d7:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  5ea3da:	7e 1e                	jle    5ea3fa
  5ea3dc:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5ea3df:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5ea3e2:	89 d1                	mov    ecx,edx
  5ea3e4:	29 c1                	sub    ecx,eax
  5ea3e6:	89 c8                	mov    eax,ecx
  5ea3e8:	83 f8 3b             	cmp    eax,0x3b
  5ea3eb:	7e 0d                	jle    5ea3fa
  5ea3ed:	c7 45 dc 01 00 00 00 	mov    DWORD PTR [rbp-0x24],0x1
  5ea3f4:	90                   	nop
  5ea3f5:	e9 88 00 00 00       	jmp    5ea482
  5ea3fa:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  5ea401:	eb 7f                	jmp    5ea482
  5ea403:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5ea406:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  5ea409:	8d 04 02             	lea    eax,[rdx+rax*1]
  5ea40c:	89 c2                	mov    edx,eax
  5ea40e:	83 e2 07             	and    edx,0x7
  5ea411:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea415:	89 d6                	mov    esi,edx
  5ea417:	48 89 c7             	mov    rdi,rax
  5ea41a:	e8 bd 01 00 00       	call   5ea5dc
  5ea41f:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5ea422:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea425:	be 40 00 00 00       	mov    esi,0x40
  5ea42a:	89 c7                	mov    edi,eax
  5ea42c:	e8 4d d4 fe ff       	call   5d787e
  5ea431:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea435:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5ea438:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea43b:	be 40 00 00 00       	mov    esi,0x40
  5ea440:	89 c7                	mov    edi,eax
  5ea442:	e8 0d d4 fe ff       	call   5d7854
  5ea447:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea44b:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5ea44e:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  5ea451:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  5ea454:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea458:	89 ce                	mov    esi,ecx
  5ea45a:	48 89 c7             	mov    rdi,rax
  5ea45d:	e8 f0 01 00 00       	call   5ea652
  5ea462:	85 c0                	test   eax,eax
  5ea464:	0f 94 c0             	sete   al
  5ea467:	84 c0                	test   al,al
  5ea469:	74 13                	je     5ea47e
  5ea46b:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  5ea46f:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5ea472:	89 10                	mov    DWORD PTR [rax],edx
  5ea474:	b8 01 00 00 00       	mov    eax,0x1
  5ea479:	e9 3d 01 00 00       	jmp    5ea5bb
  5ea47e:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  5ea482:	83 7d dc 03          	cmp    DWORD PTR [rbp-0x24],0x3
  5ea486:	0f 9e c0             	setle  al
  5ea489:	84 c0                	test   al,al
  5ea48b:	0f 85 72 ff ff ff    	jne    5ea403
  5ea491:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea495:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  5ea49c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea4a0:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  5ea4a7:	b8 00 00 00 00       	mov    eax,0x0
  5ea4ac:	e9 0a 01 00 00       	jmp    5ea5bb
  5ea4b1:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  5ea4b4:	89 c2                	mov    edx,eax
  5ea4b6:	83 e2 07             	and    edx,0x7
  5ea4b9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea4bd:	89 d6                	mov    esi,edx
  5ea4bf:	48 89 c7             	mov    rdi,rax
  5ea4c2:	e8 15 01 00 00       	call   5ea5dc
  5ea4c7:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5ea4ca:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea4cd:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  5ea4d0:	7d 11                	jge    5ea4e3
  5ea4d2:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea4d5:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5ea4d8:	89 d1                	mov    ecx,edx
  5ea4da:	29 c1                	sub    ecx,eax
  5ea4dc:	89 c8                	mov    eax,ecx
  5ea4de:	83 f8 04             	cmp    eax,0x4
  5ea4e1:	7e 19                	jle    5ea4fc
  5ea4e3:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea4e6:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  5ea4e9:	7e 1e                	jle    5ea509
  5ea4eb:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5ea4ee:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5ea4f1:	89 d1                	mov    ecx,edx
  5ea4f3:	29 c1                	sub    ecx,eax
  5ea4f5:	89 c8                	mov    eax,ecx
  5ea4f7:	83 f8 3b             	cmp    eax,0x3b
  5ea4fa:	7e 0d                	jle    5ea509
  5ea4fc:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  5ea503:	90                   	nop
  5ea504:	e9 88 00 00 00       	jmp    5ea591
  5ea509:	c7 45 dc 01 00 00 00 	mov    DWORD PTR [rbp-0x24],0x1
  5ea510:	eb 7f                	jmp    5ea591
  5ea512:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5ea515:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  5ea518:	89 d1                	mov    ecx,edx
  5ea51a:	29 c1                	sub    ecx,eax
  5ea51c:	89 c8                	mov    eax,ecx
  5ea51e:	89 c2                	mov    edx,eax
  5ea520:	83 e2 07             	and    edx,0x7
  5ea523:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea527:	89 d6                	mov    esi,edx
  5ea529:	48 89 c7             	mov    rdi,rax
  5ea52c:	e8 ab 00 00 00       	call   5ea5dc
  5ea531:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5ea534:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea537:	be 40 00 00 00       	mov    esi,0x40
  5ea53c:	89 c7                	mov    edi,eax
  5ea53e:	e8 3b d3 fe ff       	call   5d787e
  5ea543:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea547:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5ea54a:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea54d:	be 40 00 00 00       	mov    esi,0x40
  5ea552:	89 c7                	mov    edi,eax
  5ea554:	e8 fb d2 fe ff       	call   5d7854
  5ea559:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea55d:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5ea560:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  5ea563:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  5ea566:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea56a:	89 ce                	mov    esi,ecx
  5ea56c:	48 89 c7             	mov    rdi,rax
  5ea56f:	e8 de 00 00 00       	call   5ea652
  5ea574:	85 c0                	test   eax,eax
  5ea576:	0f 94 c0             	sete   al
  5ea579:	84 c0                	test   al,al
  5ea57b:	74 10                	je     5ea58d
  5ea57d:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  5ea581:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5ea584:	89 10                	mov    DWORD PTR [rax],edx
  5ea586:	b8 01 00 00 00       	mov    eax,0x1
  5ea58b:	eb 2e                	jmp    5ea5bb
  5ea58d:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  5ea591:	83 7d dc 03          	cmp    DWORD PTR [rbp-0x24],0x3
  5ea595:	0f 9e c0             	setle  al
  5ea598:	84 c0                	test   al,al
  5ea59a:	0f 85 72 ff ff ff    	jne    5ea512
  5ea5a0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea5a4:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  5ea5ab:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea5af:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  5ea5b6:	b8 00 00 00 00       	mov    eax,0x0
  5ea5bb:	48 83 c4 58          	add    rsp,0x58
  5ea5bf:	5b                   	pop    rbx
  5ea5c0:	c9                   	leave
  5ea5c1:	c3                   	ret
# FUNCTION 0x5aa094 0x5aaec5
  5aa094:	55                   	push   rbp
  5aa095:	48 89 e5             	mov    rbp,rsp
  5aa098:	53                   	push   rbx
  5aa099:	48 81 ec 88 00 00 00 	sub    rsp,0x88
  5aa0a0:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  5aa0a4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa0a8:	8b 90 e8 18 00 00    	mov    edx,DWORD PTR [rax+0x18e8]
  5aa0ae:	48 8b 05 13 44 8e 01 	mov    rax,QWORD PTR [rip+0x18e4413]        # 1e8e4c8
  5aa0b5:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5aa0b8:	39 c2                	cmp    edx,eax
  5aa0ba:	0f 84 df 0d 00 00    	je     5aae9f
  5aa0c0:	48 8b 05 01 44 8e 01 	mov    rax,QWORD PTR [rip+0x18e4401]        # 1e8e4c8
  5aa0c7:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5aa0ca:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa0ce:	89 90 e8 18 00 00    	mov    DWORD PTR [rax+0x18e8],edx
  5aa0d4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa0d8:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5aa0de:	83 f8 0b             	cmp    eax,0xb
  5aa0e1:	0f 84 bb 0d 00 00    	je     5aaea2
  5aa0e7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa0eb:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5aa0f1:	83 f8 04             	cmp    eax,0x4
  5aa0f4:	0f 85 94 06 00 00    	jne    5aa78e
  5aa0fa:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa0fe:	8b 90 48 13 00 00    	mov    edx,DWORD PTR [rax+0x1348]
  5aa104:	48 8b 05 bd 43 8e 01 	mov    rax,QWORD PTR [rip+0x18e43bd]        # 1e8e4c8
  5aa10b:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5aa112:	89 d6                	mov    esi,edx
  5aa114:	48 89 c7             	mov    rdi,rax
  5aa117:	e8 12 13 f1 ff       	call   4bb42e
  5aa11c:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  5aa120:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  5aa125:	74 2c                	je     5aa153
  5aa127:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5aa12b:	48 89 c7             	mov    rdi,rax
  5aa12e:	e8 97 fd f0 ff       	call   4b9eca
  5aa133:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa137:	8b 92 44 13 00 00    	mov    edx,DWORD PTR [rdx+0x1344]
  5aa13d:	39 d0                	cmp    eax,edx
  5aa13f:	75 12                	jne    5aa153
  5aa141:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5aa145:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  5aa148:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa14c:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5aa14f:	39 c2                	cmp    edx,eax
  5aa151:	74 07                	je     5aa15a
  5aa153:	b8 01 00 00 00       	mov    eax,0x1
  5aa158:	eb 05                	jmp    5aa15f
  5aa15a:	b8 00 00 00 00       	mov    eax,0x0
  5aa15f:	84 c0                	test   al,al
  5aa161:	74 13                	je     5aa176
  5aa163:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa167:	c7 80 40 18 00 00 00 	mov    DWORD PTR [rax+0x1840],0x0
  5aa16e:	00 00 00 
  5aa171:	e9 45 0d 00 00       	jmp    5aaebb
  5aa176:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa17a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aa180:	be 02 00 00 00       	mov    esi,0x2
  5aa185:	48 89 c7             	mov    rdi,rax
  5aa188:	e8 ad a6 f2 ff       	call   4d483a
  5aa18d:	85 c0                	test   eax,eax
  5aa18f:	0f 9e c0             	setle  al
  5aa192:	84 c0                	test   al,al
  5aa194:	74 13                	je     5aa1a9
  5aa196:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa19a:	c7 80 40 18 00 00 00 	mov    DWORD PTR [rax+0x1840],0x0
  5aa1a1:	00 00 00 
  5aa1a4:	e9 12 0d 00 00       	jmp    5aaebb
  5aa1a9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa1ad:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5aa1b0:	85 c0                	test   eax,eax
  5aa1b2:	0f 88 ed 0c 00 00    	js     5aaea5
  5aa1b8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa1bc:	8b 80 54 13 00 00    	mov    eax,DWORD PTR [rax+0x1354]
  5aa1c2:	85 c0                	test   eax,eax
  5aa1c4:	0f 84 de 0c 00 00    	je     5aaea8
  5aa1ca:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa1ce:	8b 90 84 00 00 00    	mov    edx,DWORD PTR [rax+0x84]
  5aa1d4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa1d8:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5aa1de:	48 8b 0d 83 3d 8e 01 	mov    rcx,QWORD PTR [rip+0x18e3d83]        # 1e8df68
  5aa1e5:	48 8b 19             	mov    rbx,QWORD PTR [rcx]
  5aa1e8:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  5aa1ec:	8b 49 74             	mov    ecx,DWORD PTR [rcx+0x74]
  5aa1ef:	48 63 c9             	movsxd rcx,ecx
  5aa1f2:	48 69 c9 70 0c 00 00 	imul   rcx,rcx,0xc70
  5aa1f9:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  5aa1fd:	48 8b 59 18          	mov    rbx,QWORD PTR [rcx+0x18]
  5aa201:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  5aa205:	8b 49 7c             	mov    ecx,DWORD PTR [rcx+0x7c]
  5aa208:	48 63 c9             	movsxd rcx,ecx
  5aa20b:	48 69 c9 88 1f 00 00 	imul   rcx,rcx,0x1f88
  5aa212:	48 01 cb             	add    rbx,rcx
  5aa215:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  5aa21c:	00 00 
  5aa21e:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aa225:	00 
  5aa226:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aa22d:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aa233:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa239:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5aa23e:	89 c6                	mov    esi,eax
  5aa240:	48 89 df             	mov    rdi,rbx
  5aa243:	e8 62 80 12 00       	call   6d22aa
  5aa248:	48 85 c0             	test   rax,rax
  5aa24b:	0f 85 63 04 00 00    	jne    5aa6b4
  5aa251:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa255:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  5aa25b:	8d 70 ff             	lea    esi,[rax-0x1]
  5aa25e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa262:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5aa268:	48 8b 15 f9 3c 8e 01 	mov    rdx,QWORD PTR [rip+0x18e3cf9]        # 1e8df68
  5aa26f:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  5aa272:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa276:	8b 52 74             	mov    edx,DWORD PTR [rdx+0x74]
  5aa279:	48 63 d2             	movsxd rdx,edx
  5aa27c:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  5aa283:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  5aa287:	48 8b 4a 18          	mov    rcx,QWORD PTR [rdx+0x18]
  5aa28b:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa28f:	8b 52 7c             	mov    edx,DWORD PTR [rdx+0x7c]
  5aa292:	48 63 d2             	movsxd rdx,edx
  5aa295:	48 69 d2 88 1f 00 00 	imul   rdx,rdx,0x1f88
  5aa29c:	48 8d 1c 11          	lea    rbx,[rcx+rdx*1]
  5aa2a0:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  5aa2a7:	00 00 
  5aa2a9:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aa2b0:	00 
  5aa2b1:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aa2b8:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aa2be:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa2c4:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5aa2c9:	89 f2                	mov    edx,esi
  5aa2cb:	89 c6                	mov    esi,eax
  5aa2cd:	48 89 df             	mov    rdi,rbx
  5aa2d0:	e8 d5 7f 12 00       	call   6d22aa
  5aa2d5:	48 85 c0             	test   rax,rax
  5aa2d8:	0f 85 d6 03 00 00    	jne    5aa6b4
  5aa2de:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa2e2:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  5aa2e8:	8d 70 01             	lea    esi,[rax+0x1]
  5aa2eb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa2ef:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5aa2f5:	48 8b 15 6c 3c 8e 01 	mov    rdx,QWORD PTR [rip+0x18e3c6c]        # 1e8df68
  5aa2fc:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  5aa2ff:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa303:	8b 52 74             	mov    edx,DWORD PTR [rdx+0x74]
  5aa306:	48 63 d2             	movsxd rdx,edx
  5aa309:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  5aa310:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  5aa314:	48 8b 4a 18          	mov    rcx,QWORD PTR [rdx+0x18]
  5aa318:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa31c:	8b 52 7c             	mov    edx,DWORD PTR [rdx+0x7c]
  5aa31f:	48 63 d2             	movsxd rdx,edx
  5aa322:	48 69 d2 88 1f 00 00 	imul   rdx,rdx,0x1f88
  5aa329:	48 8d 1c 11          	lea    rbx,[rcx+rdx*1]
  5aa32d:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  5aa334:	00 00 
  5aa336:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aa33d:	00 
  5aa33e:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aa345:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aa34b:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa351:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5aa356:	89 f2                	mov    edx,esi
  5aa358:	89 c6                	mov    esi,eax
  5aa35a:	48 89 df             	mov    rdi,rbx
  5aa35d:	e8 48 7f 12 00       	call   6d22aa
  5aa362:	48 85 c0             	test   rax,rax
  5aa365:	0f 85 49 03 00 00    	jne    5aa6b4
  5aa36b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa36f:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  5aa375:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa379:	8b 92 80 00 00 00    	mov    edx,DWORD PTR [rdx+0x80]
  5aa37f:	8d 72 ff             	lea    esi,[rdx-0x1]
  5aa382:	48 8b 15 df 3b 8e 01 	mov    rdx,QWORD PTR [rip+0x18e3bdf]        # 1e8df68
  5aa389:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  5aa38c:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa390:	8b 52 74             	mov    edx,DWORD PTR [rdx+0x74]
  5aa393:	48 63 d2             	movsxd rdx,edx
  5aa396:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  5aa39d:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  5aa3a1:	48 8b 4a 18          	mov    rcx,QWORD PTR [rdx+0x18]
  5aa3a5:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa3a9:	8b 52 7c             	mov    edx,DWORD PTR [rdx+0x7c]
  5aa3ac:	48 63 d2             	movsxd rdx,edx
  5aa3af:	48 69 d2 88 1f 00 00 	imul   rdx,rdx,0x1f88
  5aa3b6:	48 8d 1c 11          	lea    rbx,[rcx+rdx*1]
  5aa3ba:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  5aa3c1:	00 00 
  5aa3c3:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aa3ca:	00 
  5aa3cb:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aa3d2:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aa3d8:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa3de:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5aa3e3:	89 c2                	mov    edx,eax
  5aa3e5:	48 89 df             	mov    rdi,rbx
  5aa3e8:	e8 bd 7e 12 00       	call   6d22aa
  5aa3ed:	48 85 c0             	test   rax,rax
  5aa3f0:	0f 85 be 02 00 00    	jne    5aa6b4
  5aa3f6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa3fa:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  5aa400:	8d 50 ff             	lea    edx,[rax-0x1]
  5aa403:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa407:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5aa40d:	8d 58 ff             	lea    ebx,[rax-0x1]
  5aa410:	48 8b 05 51 3b 8e 01 	mov    rax,QWORD PTR [rip+0x18e3b51]        # 1e8df68
  5aa417:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  5aa41a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa41e:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5aa421:	48 98                	cdqe
  5aa423:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5aa42a:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5aa42e:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  5aa432:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa436:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5aa439:	48 98                	cdqe
  5aa43b:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  5aa442:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5aa446:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  5aa44d:	00 00 
  5aa44f:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aa456:	00 
  5aa457:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aa45e:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aa464:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa46a:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5aa46f:	89 de                	mov    esi,ebx
  5aa471:	48 89 c7             	mov    rdi,rax
  5aa474:	e8 31 7e 12 00       	call   6d22aa
  5aa479:	48 85 c0             	test   rax,rax
  5aa47c:	0f 85 32 02 00 00    	jne    5aa6b4
  5aa482:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa486:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  5aa48c:	8d 50 01             	lea    edx,[rax+0x1]
  5aa48f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa493:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5aa499:	8d 58 ff             	lea    ebx,[rax-0x1]
  5aa49c:	48 8b 05 c5 3a 8e 01 	mov    rax,QWORD PTR [rip+0x18e3ac5]        # 1e8df68
  5aa4a3:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  5aa4a6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa4aa:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5aa4ad:	48 98                	cdqe
  5aa4af:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5aa4b6:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5aa4ba:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  5aa4be:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa4c2:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5aa4c5:	48 98                	cdqe
  5aa4c7:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  5aa4ce:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5aa4d2:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  5aa4d9:	00 00 
  5aa4db:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aa4e2:	00 
  5aa4e3:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aa4ea:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aa4f0:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa4f6:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5aa4fb:	89 de                	mov    esi,ebx
  5aa4fd:	48 89 c7             	mov    rdi,rax
  5aa500:	e8 a5 7d 12 00       	call   6d22aa
  5aa505:	48 85 c0             	test   rax,rax
  5aa508:	0f 85 a6 01 00 00    	jne    5aa6b4
  5aa50e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa512:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  5aa518:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa51c:	8b 92 80 00 00 00    	mov    edx,DWORD PTR [rdx+0x80]
  5aa522:	8d 72 01             	lea    esi,[rdx+0x1]
  5aa525:	48 8b 15 3c 3a 8e 01 	mov    rdx,QWORD PTR [rip+0x18e3a3c]        # 1e8df68
  5aa52c:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  5aa52f:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa533:	8b 52 74             	mov    edx,DWORD PTR [rdx+0x74]
  5aa536:	48 63 d2             	movsxd rdx,edx
  5aa539:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  5aa540:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  5aa544:	48 8b 4a 18          	mov    rcx,QWORD PTR [rdx+0x18]
  5aa548:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa54c:	8b 52 7c             	mov    edx,DWORD PTR [rdx+0x7c]
  5aa54f:	48 63 d2             	movsxd rdx,edx
  5aa552:	48 69 d2 88 1f 00 00 	imul   rdx,rdx,0x1f88
  5aa559:	48 8d 1c 11          	lea    rbx,[rcx+rdx*1]
  5aa55d:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  5aa564:	00 00 
  5aa566:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aa56d:	00 
  5aa56e:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aa575:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aa57b:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa581:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5aa586:	89 c2                	mov    edx,eax
  5aa588:	48 89 df             	mov    rdi,rbx
  5aa58b:	e8 1a 7d 12 00       	call   6d22aa
  5aa590:	48 85 c0             	test   rax,rax
  5aa593:	0f 85 1b 01 00 00    	jne    5aa6b4
  5aa599:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa59d:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  5aa5a3:	8d 50 ff             	lea    edx,[rax-0x1]
  5aa5a6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa5aa:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5aa5b0:	8d 58 01             	lea    ebx,[rax+0x1]
  5aa5b3:	48 8b 05 ae 39 8e 01 	mov    rax,QWORD PTR [rip+0x18e39ae]        # 1e8df68
  5aa5ba:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  5aa5bd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa5c1:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5aa5c4:	48 98                	cdqe
  5aa5c6:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5aa5cd:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5aa5d1:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  5aa5d5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa5d9:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5aa5dc:	48 98                	cdqe
  5aa5de:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  5aa5e5:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5aa5e9:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  5aa5f0:	00 00 
  5aa5f2:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aa5f9:	00 
  5aa5fa:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aa601:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aa607:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa60d:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5aa612:	89 de                	mov    esi,ebx
  5aa614:	48 89 c7             	mov    rdi,rax
  5aa617:	e8 8e 7c 12 00       	call   6d22aa
  5aa61c:	48 85 c0             	test   rax,rax
  5aa61f:	0f 85 8f 00 00 00    	jne    5aa6b4
  5aa625:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa629:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  5aa62f:	8d 50 01             	lea    edx,[rax+0x1]
  5aa632:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa636:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5aa63c:	8d 58 01             	lea    ebx,[rax+0x1]
  5aa63f:	48 8b 05 22 39 8e 01 	mov    rax,QWORD PTR [rip+0x18e3922]        # 1e8df68
  5aa646:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  5aa649:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa64d:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5aa650:	48 98                	cdqe
  5aa652:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5aa659:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5aa65d:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  5aa661:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa665:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5aa668:	48 98                	cdqe
  5aa66a:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  5aa671:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5aa675:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  5aa67c:	00 00 
  5aa67e:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aa685:	00 
  5aa686:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aa68d:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aa693:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa699:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5aa69e:	89 de                	mov    esi,ebx
  5aa6a0:	48 89 c7             	mov    rdi,rax
  5aa6a3:	e8 02 7c 12 00       	call   6d22aa
  5aa6a8:	48 85 c0             	test   rax,rax
  5aa6ab:	75 07                	jne    5aa6b4
  5aa6ad:	b8 01 00 00 00       	mov    eax,0x1
  5aa6b2:	eb 05                	jmp    5aa6b9
  5aa6b4:	b8 00 00 00 00       	mov    eax,0x0
  5aa6b9:	84 c0                	test   al,al
  5aa6bb:	0f 84 ea 07 00 00    	je     5aaeab
  5aa6c1:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa6c5:	8b 90 84 00 00 00    	mov    edx,DWORD PTR [rax+0x84]
  5aa6cb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa6cf:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5aa6d5:	48 8b 0d 8c 38 8e 01 	mov    rcx,QWORD PTR [rip+0x18e388c]        # 1e8df68
  5aa6dc:	48 8b 19             	mov    rbx,QWORD PTR [rcx]
  5aa6df:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  5aa6e3:	8b 49 74             	mov    ecx,DWORD PTR [rcx+0x74]
  5aa6e6:	48 63 c9             	movsxd rcx,ecx
  5aa6e9:	48 69 c9 70 0c 00 00 	imul   rcx,rcx,0xc70
  5aa6f0:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  5aa6f4:	48 8b 59 18          	mov    rbx,QWORD PTR [rcx+0x18]
  5aa6f8:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  5aa6fc:	8b 49 7c             	mov    ecx,DWORD PTR [rcx+0x7c]
  5aa6ff:	48 63 c9             	movsxd rcx,ecx
  5aa702:	48 69 c9 88 1f 00 00 	imul   rcx,rcx,0x1f88
  5aa709:	48 01 cb             	add    rbx,rcx
  5aa70c:	b9 00 00 00 00       	mov    ecx,0x0
  5aa711:	89 c6                	mov    esi,eax
  5aa713:	48 89 df             	mov    rdi,rbx
  5aa716:	e8 71 5d 12 00       	call   6d048c
  5aa71b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa71f:	8b 90 84 00 00 00    	mov    edx,DWORD PTR [rax+0x84]
  5aa725:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa729:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5aa72f:	48 8b 0d 32 38 8e 01 	mov    rcx,QWORD PTR [rip+0x18e3832]        # 1e8df68
  5aa736:	48 8b 19             	mov    rbx,QWORD PTR [rcx]
  5aa739:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  5aa73d:	8b 49 74             	mov    ecx,DWORD PTR [rcx+0x74]
  5aa740:	48 63 c9             	movsxd rcx,ecx
  5aa743:	48 69 c9 70 0c 00 00 	imul   rcx,rcx,0xc70
  5aa74a:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  5aa74e:	48 8b 59 18          	mov    rbx,QWORD PTR [rcx+0x18]
  5aa752:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  5aa756:	8b 49 7c             	mov    ecx,DWORD PTR [rcx+0x7c]
  5aa759:	48 63 c9             	movsxd rcx,ecx
  5aa75c:	48 69 c9 88 1f 00 00 	imul   rcx,rcx,0x1f88
  5aa763:	48 01 cb             	add    rbx,rcx
  5aa766:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa76c:	b9 02 00 00 00       	mov    ecx,0x2
  5aa771:	89 c6                	mov    esi,eax
  5aa773:	48 89 df             	mov    rdi,rbx
  5aa776:	e8 3b 53 12 00       	call   6cfab6
  5aa77b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa77f:	c7 80 54 13 00 00 00 	mov    DWORD PTR [rax+0x1354],0x0
  5aa786:	00 00 00 
  5aa789:	e9 2d 07 00 00       	jmp    5aaebb
  5aa78e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa792:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5aa798:	83 f8 0e             	cmp    eax,0xe
  5aa79b:	0f 85 0e 01 00 00    	jne    5aa8af
  5aa7a1:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa7a5:	8b 90 48 13 00 00    	mov    edx,DWORD PTR [rax+0x1348]
  5aa7ab:	48 8b 05 16 3d 8e 01 	mov    rax,QWORD PTR [rip+0x18e3d16]        # 1e8e4c8
  5aa7b2:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5aa7b9:	89 d6                	mov    esi,edx
  5aa7bb:	48 89 c7             	mov    rdi,rax
  5aa7be:	e8 6b 0c f1 ff       	call   4bb42e
  5aa7c3:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  5aa7c7:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  5aa7cc:	74 2c                	je     5aa7fa
  5aa7ce:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5aa7d2:	48 89 c7             	mov    rdi,rax
  5aa7d5:	e8 f0 f6 f0 ff       	call   4b9eca
  5aa7da:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa7de:	8b 92 44 13 00 00    	mov    edx,DWORD PTR [rdx+0x1344]
  5aa7e4:	39 d0                	cmp    eax,edx
  5aa7e6:	75 12                	jne    5aa7fa
  5aa7e8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5aa7ec:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  5aa7ef:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa7f3:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5aa7f6:	39 c2                	cmp    edx,eax
  5aa7f8:	74 07                	je     5aa801
  5aa7fa:	b8 01 00 00 00       	mov    eax,0x1
  5aa7ff:	eb 05                	jmp    5aa806
  5aa801:	b8 00 00 00 00       	mov    eax,0x0
  5aa806:	84 c0                	test   al,al
  5aa808:	74 13                	je     5aa81d
  5aa80a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa80e:	c7 80 40 18 00 00 00 	mov    DWORD PTR [rax+0x1840],0x0
  5aa815:	00 00 00 
  5aa818:	e9 9e 06 00 00       	jmp    5aaebb
  5aa81d:	48 8b 05 dc 37 8e 01 	mov    rax,QWORD PTR [rip+0x18e37dc]        # 1e8e000
  5aa824:	48 89 c7             	mov    rdi,rax
  5aa827:	e8 a6 d0 02 00       	call   5d78d2
  5aa82c:	48 89 c1             	mov    rcx,rax
  5aa82f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa833:	8b 80 54 13 00 00    	mov    eax,DWORD PTR [rax+0x1354]
  5aa839:	48 63 d0             	movsxd rdx,eax
  5aa83c:	48 89 d0             	mov    rax,rdx
  5aa83f:	48 c1 e0 03          	shl    rax,0x3
  5aa843:	48 01 d0             	add    rax,rdx
  5aa846:	48 c1 e0 05          	shl    rax,0x5
  5aa84a:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5aa84e:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5aa852:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5aa857:	74 0c                	je     5aa865
  5aa859:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5aa85d:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  5aa860:	83 f8 ff             	cmp    eax,0xffffffff
  5aa863:	75 13                	jne    5aa878
  5aa865:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa869:	c7 80 40 18 00 00 00 	mov    DWORD PTR [rax+0x1840],0x0
  5aa870:	00 00 00 
  5aa873:	e9 43 06 00 00       	jmp    5aaebb
  5aa878:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa87c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aa882:	be 02 00 00 00       	mov    esi,0x2
  5aa887:	48 89 c7             	mov    rdi,rax
  5aa88a:	e8 ab 9f f2 ff       	call   4d483a
  5aa88f:	85 c0                	test   eax,eax
  5aa891:	0f 9e c0             	setle  al
  5aa894:	84 c0                	test   al,al
  5aa896:	0f 84 12 06 00 00    	je     5aaeae
  5aa89c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8a0:	c7 80 40 18 00 00 00 	mov    DWORD PTR [rax+0x1840],0x0
  5aa8a7:	00 00 00 
  5aa8aa:	e9 0c 06 00 00       	jmp    5aaebb
  5aa8af:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8b3:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5aa8b6:	85 c0                	test   eax,eax
  5aa8b8:	0f 8e f3 05 00 00    	jle    5aaeb1
  5aa8be:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8c2:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5aa8c8:	25 00 02 00 00       	and    eax,0x200
  5aa8cd:	85 c0                	test   eax,eax
  5aa8cf:	0f 85 df 05 00 00    	jne    5aaeb4
  5aa8d5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8d9:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5aa8df:	25 00 00 00 10       	and    eax,0x10000000
  5aa8e4:	85 c0                	test   eax,eax
  5aa8e6:	74 6f                	je     5aa957
  5aa8e8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8ec:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5aa8f2:	83 f8 05             	cmp    eax,0x5
  5aa8f5:	0f 84 bc 05 00 00    	je     5aaeb7
  5aa8fb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8ff:	be 05 00 00 00       	mov    esi,0x5
  5aa904:	48 89 c7             	mov    rdi,rax
  5aa907:	e8 ba 05 00 00       	call   5aaec6
  5aa90c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa910:	c7 80 f4 12 00 00 00 	mov    DWORD PTR [rax+0x12f4],0x0
  5aa917:	00 00 00 
  5aa91a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa91e:	c7 80 f8 12 00 00 00 	mov    DWORD PTR [rax+0x12f8],0x0
  5aa925:	00 00 00 
  5aa928:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa92c:	c7 80 fc 12 00 00 00 	mov    DWORD PTR [rax+0x12fc],0x0
  5aa933:	00 00 00 
  5aa936:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa93a:	c7 80 00 13 00 00 00 	mov    DWORD PTR [rax+0x1300],0x0
  5aa941:	00 00 00 
  5aa944:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa948:	c7 80 04 13 00 00 00 	mov    DWORD PTR [rax+0x1304],0x0
  5aa94f:	00 00 00 
  5aa952:	e9 64 05 00 00       	jmp    5aaebb
  5aa957:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa95b:	8b 80 b0 18 00 00    	mov    eax,DWORD PTR [rax+0x18b0]
  5aa961:	8d 50 01             	lea    edx,[rax+0x1]
  5aa964:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa968:	89 90 b0 18 00 00    	mov    DWORD PTR [rax+0x18b0],edx
  5aa96e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa972:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aa978:	be 02 00 00 00       	mov    esi,0x2
  5aa97d:	48 89 c7             	mov    rdi,rax
  5aa980:	e8 b5 9e f2 ff       	call   4d483a
  5aa985:	85 c0                	test   eax,eax
  5aa987:	0f 9e c0             	setle  al
  5aa98a:	84 c0                	test   al,al
  5aa98c:	0f 84 a5 00 00 00    	je     5aaa37
  5aa992:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa996:	8b 80 48 12 00 00    	mov    eax,DWORD PTR [rax+0x1248]
  5aa99c:	6b c0 64             	imul   eax,eax,0x64
  5aa99f:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa9a3:	8b 92 08 18 00 00    	mov    edx,DWORD PTR [rdx+0x1808]
  5aa9a9:	83 c2 01             	add    edx,0x1
  5aa9ac:	89 55 9c             	mov    DWORD PTR [rbp-0x64],edx
  5aa9af:	89 c2                	mov    edx,eax
  5aa9b1:	c1 fa 1f             	sar    edx,0x1f
  5aa9b4:	f7 7d 9c             	idiv   DWORD PTR [rbp-0x64]
  5aa9b7:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5aa9ba:	83 7d cc 64          	cmp    DWORD PTR [rbp-0x34],0x64
  5aa9be:	7e 09                	jle    5aa9c9
  5aa9c0:	c7 45 cc 64 00 00 00 	mov    DWORD PTR [rbp-0x34],0x64
  5aa9c7:	eb 0d                	jmp    5aa9d6
  5aa9c9:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  5aa9cd:	79 07                	jns    5aa9d6
  5aa9cf:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  5aa9d6:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  5aa9d9:	8d 0c c5 00 00 00 00 	lea    ecx,[rax*8+0x0]
  5aa9e0:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5aa9e5:	89 c8                	mov    eax,ecx
  5aa9e7:	f7 ea                	imul   edx
  5aa9e9:	c1 fa 05             	sar    edx,0x5
  5aa9ec:	89 c8                	mov    eax,ecx
  5aa9ee:	c1 f8 1f             	sar    eax,0x1f
  5aa9f1:	89 d1                	mov    ecx,edx
  5aa9f3:	29 c1                	sub    ecx,eax
  5aa9f5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa9f9:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  5aaa00:	0f be d0             	movsx  edx,al
  5aaa03:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa07:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5aaa0e:	00 
  5aaa0f:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aaa16:	00 
  5aaa17:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aaa1e:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aaa24:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aaa2a:	be 08 00 00 00       	mov    esi,0x8
  5aaa2f:	48 89 c7             	mov    rdi,rax
  5aaa32:	e8 1b 20 00 00       	call   5aca52
  5aaa37:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa3b:	be 02 00 00 00       	mov    esi,0x2
  5aaa40:	48 89 c7             	mov    rdi,rax
  5aaa43:	e8 76 c4 02 00       	call   5d6ebe
  5aaa48:	85 c0                	test   eax,eax
  5aaa4a:	0f 94 c0             	sete   al
  5aaa4d:	84 c0                	test   al,al
  5aaa4f:	74 12                	je     5aaa63
  5aaa51:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa55:	48 05 f8 0e 00 00    	add    rax,0xef8
  5aaa5b:	48 89 c7             	mov    rdi,rax
  5aaa5e:	e8 2f 09 fe ff       	call   58b392
  5aaa63:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa67:	48 89 c7             	mov    rdi,rax
  5aaa6a:	e8 5d 49 00 00       	call   5af3cc
  5aaa6f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa73:	48 8b 80 48 01 00 00 	mov    rax,QWORD PTR [rax+0x148]
  5aaa7a:	48 85 c0             	test   rax,rax
  5aaa7d:	74 5b                	je     5aaada
  5aaa7f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa83:	48 8b 80 48 01 00 00 	mov    rax,QWORD PTR [rax+0x148]
  5aaa8a:	83 e0 01             	and    eax,0x1
  5aaa8d:	84 c0                	test   al,al
  5aaa8f:	74 2a                	je     5aaabb
  5aaa91:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa95:	48 8b 80 50 01 00 00 	mov    rax,QWORD PTR [rax+0x150]
  5aaa9c:	48 03 45 a8          	add    rax,QWORD PTR [rbp-0x58]
  5aaaa0:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5aaaa3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaaa7:	48 8b 80 48 01 00 00 	mov    rax,QWORD PTR [rax+0x148]
  5aaaae:	48 83 e8 01          	sub    rax,0x1
  5aaab2:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5aaab6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5aaab9:	eb 0b                	jmp    5aaac6
  5aaabb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaabf:	48 8b 80 48 01 00 00 	mov    rax,QWORD PTR [rax+0x148]
  5aaac6:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aaaca:	48 8b 92 50 01 00 00 	mov    rdx,QWORD PTR [rdx+0x150]
  5aaad1:	48 03 55 a8          	add    rdx,QWORD PTR [rbp-0x58]
  5aaad5:	48 89 d7             	mov    rdi,rdx
  5aaad8:	ff d0                	call   rax
  5aaada:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaade:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5aaae4:	25 80 00 00 00       	and    eax,0x80
  5aaae9:	85 c0                	test   eax,eax
  5aaaeb:	75 0c                	jne    5aaaf9
  5aaaed:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaaf1:	48 89 c7             	mov    rdi,rax
  5aaaf4:	e8 21 50 00 00       	call   5afb1a
  5aaaf9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaafd:	48 89 c7             	mov    rdi,rax
  5aab00:	e8 e9 f3 f0 ff       	call   4b9eee
  5aab05:	85 c0                	test   eax,eax
  5aab07:	0f 95 c0             	setne  al
  5aab0a:	84 c0                	test   al,al
  5aab0c:	74 6c                	je     5aab7a
  5aab0e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aab12:	48 89 c7             	mov    rdi,rax
  5aab15:	e8 ee f3 f0 ff       	call   4b9f08
  5aab1a:	89 c2                	mov    edx,eax
  5aab1c:	48 8b 05 a5 39 8e 01 	mov    rax,QWORD PTR [rip+0x18e39a5]        # 1e8e4c8
  5aab23:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5aab2a:	89 d6                	mov    esi,edx
  5aab2c:	48 89 c7             	mov    rdi,rax
  5aab2f:	e8 08 a4 f2 ff       	call   4d4f3c
  5aab34:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5aab38:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  5aab3d:	74 1c                	je     5aab5b
  5aab3f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5aab43:	be 00 00 04 00       	mov    esi,0x40000
  5aab48:	48 89 c7             	mov    rdi,rax
  5aab4b:	e8 68 9e f2 ff       	call   4d49b8
  5aab50:	85 c0                	test   eax,eax
  5aab52:	74 07                	je     5aab5b
  5aab54:	b8 01 00 00 00       	mov    eax,0x1
  5aab59:	eb 05                	jmp    5aab60
  5aab5b:	b8 00 00 00 00       	mov    eax,0x0
  5aab60:	84 c0                	test   al,al
  5aab62:	0f 85 52 03 00 00    	jne    5aaeba
  5aab68:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aab6c:	48 05 d8 14 00 00    	add    rax,0x14d8
  5aab72:	48 89 c7             	mov    rdi,rax
  5aab75:	e8 84 9f 10 00       	call   6b4afe
  5aab7a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aab7e:	be 00 10 00 00       	mov    esi,0x1000
  5aab83:	48 89 c7             	mov    rdi,rax
  5aab86:	e8 57 9d f2 ff       	call   4d48e2
  5aab8b:	85 c0                	test   eax,eax
  5aab8d:	0f 95 c0             	setne  al
  5aab90:	84 c0                	test   al,al
  5aab92:	74 45                	je     5aabd9
  5aab94:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aab98:	48 89 c7             	mov    rdi,rax
  5aab9b:	e8 f6 8a 01 00       	call   5c3696
  5aaba0:	85 c0                	test   eax,eax
  5aaba2:	0f 94 c0             	sete   al
  5aaba5:	84 c0                	test   al,al
  5aaba7:	74 30                	je     5aabd9
  5aaba9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aabad:	66 c7 80 b8 18 00 00 	mov    WORD PTR [rax+0x18b8],0x0
  5aabb4:	00 00 
  5aabb6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aabba:	66 c7 80 b6 18 00 00 	mov    WORD PTR [rax+0x18b6],0x0
  5aabc1:	00 00 
  5aabc3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aabc7:	ba 00 00 00 00       	mov    edx,0x0
  5aabcc:	be 00 10 00 00       	mov    esi,0x1000
  5aabd1:	48 89 c7             	mov    rdi,rax
  5aabd4:	e8 bf e7 ff ff       	call   5a9398
  5aabd9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aabdd:	be 00 00 40 00       	mov    esi,0x400000
  5aabe2:	48 89 c7             	mov    rdi,rax
  5aabe5:	e8 f8 9c f2 ff       	call   4d48e2
  5aabea:	85 c0                	test   eax,eax
  5aabec:	0f 95 c0             	setne  al
  5aabef:	84 c0                	test   al,al
  5aabf1:	0f 84 fc 00 00 00    	je     5aacf3
  5aabf7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aabfb:	8b 50 70             	mov    edx,DWORD PTR [rax+0x70]
  5aabfe:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac02:	8b 80 a8 13 00 00    	mov    eax,DWORD PTR [rax+0x13a8]
  5aac08:	39 c2                	cmp    edx,eax
  5aac0a:	74 1b                	je     5aac27
  5aac0c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac10:	ba 00 00 00 00       	mov    edx,0x0
  5aac15:	be 00 00 40 00       	mov    esi,0x400000
  5aac1a:	48 89 c7             	mov    rdi,rax
  5aac1d:	e8 76 e7 ff ff       	call   5a9398
  5aac22:	e9 cc 00 00 00       	jmp    5aacf3
  5aac27:	48 8b 05 9a 38 8e 01 	mov    rax,QWORD PTR [rip+0x18e389a]        # 1e8e4c8
  5aac2e:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5aac31:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac35:	8b 80 bc 13 00 00    	mov    eax,DWORD PTR [rax+0x13bc]
  5aac3b:	39 c2                	cmp    edx,eax
  5aac3d:	0f 85 82 00 00 00    	jne    5aacc5
  5aac43:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac47:	8b 88 b0 13 00 00    	mov    ecx,DWORD PTR [rax+0x13b0]
  5aac4d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac51:	8b 90 ac 13 00 00    	mov    edx,DWORD PTR [rax+0x13ac]
  5aac57:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac5b:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aac61:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aac67:	48 89 c6             	mov    rsi,rax
  5aac6a:	48 8b 05 77 1d 8e 01 	mov    rax,QWORD PTR [rip+0x18e1d77]        # 1e8c9e8
  5aac71:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5aac78:	e8 73 55 09 00       	call   6401f0
  5aac7d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac81:	be 04 00 00 00       	mov    esi,0x4
  5aac86:	48 89 c7             	mov    rdi,rax
  5aac89:	e8 54 9c f2 ff       	call   4d48e2
  5aac8e:	85 c0                	test   eax,eax
  5aac90:	0f 94 c0             	sete   al
  5aac93:	84 c0                	test   al,al
  5aac95:	74 5c                	je     5aacf3
  5aac97:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac9b:	ba 01 00 00 00       	mov    edx,0x1
  5aaca0:	be 04 00 00 00       	mov    esi,0x4
  5aaca5:	48 89 c7             	mov    rdi,rax
  5aaca8:	e8 eb e6 ff ff       	call   5a9398
  5aacad:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aacb1:	ba 00 00 00 00       	mov    edx,0x0
  5aacb6:	be 08 00 00 00       	mov    esi,0x8
  5aacbb:	48 89 c7             	mov    rdi,rax
  5aacbe:	e8 d5 e6 ff ff       	call   5a9398
  5aacc3:	eb 2e                	jmp    5aacf3
  5aacc5:	48 8b 05 fc 37 8e 01 	mov    rax,QWORD PTR [rip+0x18e37fc]        # 1e8e4c8
  5aaccc:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5aaccf:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aacd3:	8b 80 bc 13 00 00    	mov    eax,DWORD PTR [rax+0x13bc]
  5aacd9:	39 c2                	cmp    edx,eax
  5aacdb:	7e 16                	jle    5aacf3
  5aacdd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aace1:	ba 00 00 00 00       	mov    edx,0x0
  5aace6:	be 00 00 40 00       	mov    esi,0x400000
  5aaceb:	48 89 c7             	mov    rdi,rax
  5aacee:	e8 a5 e6 ff ff       	call   5a9398
  5aacf3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aacf7:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aacfd:	be c1 00 00 00       	mov    esi,0xc1
  5aad02:	48 89 c7             	mov    rdi,rax
  5aad05:	e8 30 9b f2 ff       	call   4d483a
  5aad0a:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5aad0d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad11:	48 89 c7             	mov    rdi,rax
  5aad14:	e8 0b 60 02 00       	call   5d0d24
  5aad19:	85 c0                	test   eax,eax
  5aad1b:	0f 95 c0             	setne  al
  5aad1e:	84 c0                	test   al,al
  5aad20:	74 26                	je     5aad48
  5aad22:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5aad25:	89 c2                	mov    edx,eax
  5aad27:	80 ce 40             	or     dh,0x40
  5aad2a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad2e:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aad34:	b9 00 00 00 00       	mov    ecx,0x0
  5aad39:	be c1 00 00 00       	mov    esi,0xc1
  5aad3e:	48 89 c7             	mov    rdi,rax
  5aad41:	e8 9a fe 05 00       	call   60abe0
  5aad46:	eb 24                	jmp    5aad6c
  5aad48:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5aad4b:	89 c2                	mov    edx,eax
  5aad4d:	80 e6 bf             	and    dh,0xbf
  5aad50:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad54:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aad5a:	b9 00 00 00 00       	mov    ecx,0x0
  5aad5f:	be c1 00 00 00       	mov    esi,0xc1
  5aad64:	48 89 c7             	mov    rdi,rax
  5aad67:	e8 74 fe 05 00       	call   60abe0
  5aad6c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad70:	8b 80 20 19 00 00    	mov    eax,DWORD PTR [rax+0x1920]
  5aad76:	85 c0                	test   eax,eax
  5aad78:	7e 0c                	jle    5aad86
  5aad7a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad7e:	48 89 c7             	mov    rdi,rax
  5aad81:	e8 ea 36 02 00       	call   5ce470
  5aad86:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad8a:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5aad90:	83 f8 07             	cmp    eax,0x7
  5aad93:	0f 85 22 01 00 00    	jne    5aaebb
  5aad99:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad9d:	8b 80 48 13 00 00    	mov    eax,DWORD PTR [rax+0x1348]
  5aada3:	85 c0                	test   eax,eax
  5aada5:	0f 8e 10 01 00 00    	jle    5aaebb
  5aadab:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aadaf:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  5aadb5:	85 c0                	test   eax,eax
  5aadb7:	0f 8e fe 00 00 00    	jle    5aaebb
  5aadbd:	e8 73 ca 02 00       	call   5d7835
  5aadc2:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5aadc5:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  5aadc9:	0f 8e ec 00 00 00    	jle    5aaebb
  5aadcf:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aadd3:	8b 80 e0 18 00 00    	mov    eax,DWORD PTR [rax+0x18e0]
  5aadd9:	8d 50 01             	lea    edx,[rax+0x1]
  5aaddc:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aade0:	89 90 e0 18 00 00    	mov    DWORD PTR [rax+0x18e0],edx
  5aade6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aadea:	8b 80 e0 18 00 00    	mov    eax,DWORD PTR [rax+0x18e0]
  5aadf0:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  5aadf3:	0f 8c c2 00 00 00    	jl     5aaebb
  5aadf9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aadfd:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5aae03:	48 8b 05 be 36 8e 01 	mov    rax,QWORD PTR [rip+0x18e36be]        # 1e8e4c8
  5aae0a:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5aae11:	89 d6                	mov    esi,edx
  5aae13:	48 89 c7             	mov    rdi,rax
  5aae16:	e8 13 06 f1 ff       	call   4bb42e
  5aae1b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5aae1f:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5aae24:	74 31                	je     5aae57
  5aae26:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5aae2a:	48 89 c7             	mov    rdi,rax
  5aae2d:	e8 98 f0 f0 ff       	call   4b9eca
  5aae32:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aae36:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  5aae3c:	39 d0                	cmp    eax,edx
  5aae3e:	75 17                	jne    5aae57
  5aae40:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5aae44:	48 89 c7             	mov    rdi,rax
  5aae47:	e8 a2 f0 f0 ff       	call   4b9eee
  5aae4c:	85 c0                	test   eax,eax
  5aae4e:	74 07                	je     5aae57
  5aae50:	b8 01 00 00 00       	mov    eax,0x1
  5aae55:	eb 05                	jmp    5aae5c
  5aae57:	b8 00 00 00 00       	mov    eax,0x0
  5aae5c:	84 c0                	test   al,al
  5aae5e:	74 2f                	je     5aae8f
  5aae60:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5aae64:	48 89 c7             	mov    rdi,rax
  5aae67:	e8 28 4d 05 00       	call   5ffb94
  5aae6c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5aae70:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5aae75:	74 18                	je     5aae8f
  5aae77:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aae7b:	8b 90 48 13 00 00    	mov    edx,DWORD PTR [rax+0x1348]
  5aae81:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5aae85:	89 d6                	mov    esi,edx
  5aae87:	48 89 c7             	mov    rdi,rax
  5aae8a:	e8 1d 49 58 00       	call   b2f7ac
  5aae8f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aae93:	c7 80 e0 18 00 00 00 	mov    DWORD PTR [rax+0x18e0],0x0
  5aae9a:	00 00 00 
  5aae9d:	eb 1c                	jmp    5aaebb
  5aae9f:	90                   	nop
  5aaea0:	eb 19                	jmp    5aaebb
  5aaea2:	90                   	nop
  5aaea3:	eb 16                	jmp    5aaebb
  5aaea5:	90                   	nop
  5aaea6:	eb 13                	jmp    5aaebb
  5aaea8:	90                   	nop
  5aaea9:	eb 10                	jmp    5aaebb
  5aaeab:	90                   	nop
  5aaeac:	eb 0d                	jmp    5aaebb
  5aaeae:	90                   	nop
  5aaeaf:	eb 0a                	jmp    5aaebb
  5aaeb1:	90                   	nop
  5aaeb2:	eb 07                	jmp    5aaebb
  5aaeb4:	90                   	nop
  5aaeb5:	eb 04                	jmp    5aaebb
  5aaeb7:	90                   	nop
  5aaeb8:	eb 01                	jmp    5aaebb
  5aaeba:	90                   	nop
  5aaebb:	48 81 c4 88 00 00 00 	add    rsp,0x88
  5aaec2:	5b                   	pop    rbx
  5aaec3:	c9                   	leave
  5aaec4:	c3                   	ret
# FUNCTION 0x5ba534 0x5baadb
  5ba534:	55                   	push   rbp
  5ba535:	48 89 e5             	mov    rbp,rsp
  5ba538:	41 54                	push   r12
  5ba53a:	53                   	push   rbx
  5ba53b:	48 83 ec 70          	sub    rsp,0x70
  5ba53f:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  5ba543:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba547:	c7 80 fc 0e 00 00 00 	mov    DWORD PTR [rax+0xefc],0x0
  5ba54e:	00 00 00 
  5ba551:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba555:	c7 80 00 0f 00 00 00 	mov    DWORD PTR [rax+0xf00],0x0
  5ba55c:	00 00 00 
  5ba55f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba563:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ba569:	83 f8 0f             	cmp    eax,0xf
  5ba56c:	74 1e                	je     5ba58c
  5ba56e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba572:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ba578:	83 f8 0e             	cmp    eax,0xe
  5ba57b:	74 0f                	je     5ba58c
  5ba57d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba581:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ba587:	83 f8 10             	cmp    eax,0x10
  5ba58a:	75 0a                	jne    5ba596
  5ba58c:	b8 00 00 00 00       	mov    eax,0x0
  5ba591:	e9 3c 05 00 00       	jmp    5baad2
  5ba596:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba59a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ba5a0:	be a8 00 00 00       	mov    esi,0xa8
  5ba5a5:	48 89 c7             	mov    rdi,rax
  5ba5a8:	e8 8d a2 f1 ff       	call   4d483a
  5ba5ad:	83 e0 02             	and    eax,0x2
  5ba5b0:	85 c0                	test   eax,eax
  5ba5b2:	75 15                	jne    5ba5c9
  5ba5b4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba5b8:	be 00 00 40 00       	mov    esi,0x400000
  5ba5bd:	48 89 c7             	mov    rdi,rax
  5ba5c0:	e8 1d a3 f1 ff       	call   4d48e2
  5ba5c5:	85 c0                	test   eax,eax
  5ba5c7:	74 07                	je     5ba5d0
  5ba5c9:	b8 01 00 00 00       	mov    eax,0x1
  5ba5ce:	eb 05                	jmp    5ba5d5
  5ba5d0:	b8 00 00 00 00       	mov    eax,0x0
  5ba5d5:	84 c0                	test   al,al
  5ba5d7:	74 0a                	je     5ba5e3
  5ba5d9:	b8 00 00 00 00       	mov    eax,0x0
  5ba5de:	e9 ef 04 00 00       	jmp    5baad2
  5ba5e3:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba5e7:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5ba5ee:	0f be d0             	movsx  edx,al
  5ba5f1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba5f5:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5ba5fc:	98                   	cwde
  5ba5fd:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5ba603:	b9 00 00 00 00       	mov    ecx,0x0
  5ba608:	89 c6                	mov    esi,eax
  5ba60a:	48 8b 05 0f 33 8d 01 	mov    rax,QWORD PTR [rip+0x18d330f]        # 1e8d920
  5ba611:	48 89 c7             	mov    rdi,rax
  5ba614:	e8 27 5b 10 00       	call   6c0140
  5ba619:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  5ba61d:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  5ba622:	75 0a                	jne    5ba62e
  5ba624:	b8 00 00 00 00       	mov    eax,0x0
  5ba629:	e9 a4 04 00 00       	jmp    5baad2
  5ba62e:	48 8b 05 93 3e 8d 01 	mov    rax,QWORD PTR [rip+0x18d3e93]        # 1e8e4c8
  5ba635:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5ba638:	89 c2                	mov    edx,eax
  5ba63a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba63e:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5ba645:	98                   	cwde
  5ba646:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  5ba64a:	48 81 c1 d8 14 00 00 	add    rcx,0x14d8
  5ba651:	89 c6                	mov    esi,eax
  5ba653:	48 89 cf             	mov    rdi,rcx
  5ba656:	e8 d7 ad 0f 00       	call   6b5432
  5ba65b:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5ba65e:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  5ba662:	7e 0a                	jle    5ba66e
  5ba664:	b8 00 00 00 00       	mov    eax,0x0
  5ba669:	e9 64 04 00 00       	jmp    5baad2
  5ba66e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba672:	48 8d b0 f8 12 00 00 	lea    rsi,[rax+0x12f8]
  5ba679:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba67d:	48 8d 88 f4 12 00 00 	lea    rcx,[rax+0x12f4]
  5ba684:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba688:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5ba68f:	0f be d0             	movsx  edx,al
  5ba692:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba696:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5ba699:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba69d:	49 89 f0             	mov    r8,rsi
  5ba6a0:	89 de                	mov    esi,ebx
  5ba6a2:	48 89 c7             	mov    rdi,rax
  5ba6a5:	e8 cc 60 0e 00       	call   6a0776
  5ba6aa:	85 c0                	test   eax,eax
  5ba6ac:	0f 94 c0             	sete   al
  5ba6af:	84 c0                	test   al,al
  5ba6b1:	74 0a                	je     5ba6bd
  5ba6b3:	b8 00 00 00 00       	mov    eax,0x0
  5ba6b8:	e9 15 04 00 00       	jmp    5baad2
  5ba6bd:	48 c7 45 c0 00 00 00 	mov    QWORD PTR [rbp-0x40],0x0
  5ba6c4:	00 
  5ba6c5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba6c9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ba6cc:	48 83 c0 10          	add    rax,0x10
  5ba6d0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ba6d3:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ba6d7:	be 04 00 00 00       	mov    esi,0x4
  5ba6dc:	48 89 d7             	mov    rdi,rdx
  5ba6df:	ff d0                	call   rax
  5ba6e1:	83 f8 0e             	cmp    eax,0xe
  5ba6e4:	0f 94 c0             	sete   al
  5ba6e7:	84 c0                	test   al,al
  5ba6e9:	0f 84 3b 02 00 00    	je     5ba92a
  5ba6ef:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba6f3:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  5ba6f7:	48 8d 4d b4          	lea    rcx,[rbp-0x4c]
  5ba6fb:	48 89 ce             	mov    rsi,rcx
  5ba6fe:	48 89 c7             	mov    rdi,rax
  5ba701:	e8 84 55 04 00       	call   5ffc8a
  5ba706:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba70a:	8b 50 70             	mov    edx,DWORD PTR [rax+0x70]
  5ba70d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba711:	89 90 a8 13 00 00    	mov    DWORD PTR [rax+0x13a8],edx
  5ba717:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  5ba71a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba71e:	89 90 ac 13 00 00    	mov    DWORD PTR [rax+0x13ac],edx
  5ba724:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  5ba727:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba72b:	89 90 b0 13 00 00    	mov    DWORD PTR [rax+0x13b0],edx
  5ba731:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba735:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5ba73b:	89 c1                	mov    ecx,eax
  5ba73d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba741:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5ba744:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba748:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5ba74b:	89 c6                	mov    esi,eax
  5ba74d:	48 8b 05 94 22 8d 01 	mov    rax,QWORD PTR [rip+0x18d2294]        # 1e8c9e8
  5ba754:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5ba75b:	e8 aa 6c 08 00       	call   64140a
  5ba760:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5ba763:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  5ba767:	7e 26                	jle    5ba78f
  5ba769:	48 8b 05 58 3d 8d 01 	mov    rax,QWORD PTR [rip+0x18d3d58]        # 1e8e4c8
  5ba770:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5ba777:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  5ba77a:	89 d6                	mov    esi,edx
  5ba77c:	48 89 c7             	mov    rdi,rax
  5ba77f:	e8 aa 0c f0 ff       	call   4bb42e
  5ba784:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5ba788:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5ba78d:	75 07                	jne    5ba796
  5ba78f:	b8 01 00 00 00       	mov    eax,0x1
  5ba794:	eb 05                	jmp    5ba79b
  5ba796:	b8 00 00 00 00       	mov    eax,0x0
  5ba79b:	84 c0                	test   al,al
  5ba79d:	74 0a                	je     5ba7a9
  5ba79f:	b8 00 00 00 00       	mov    eax,0x0
  5ba7a4:	e9 29 03 00 00       	jmp    5baad2
  5ba7a9:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ba7ad:	48 8d 55 a8          	lea    rdx,[rbp-0x58]
  5ba7b1:	48 8d 4d ac          	lea    rcx,[rbp-0x54]
  5ba7b5:	48 89 ce             	mov    rsi,rcx
  5ba7b8:	48 89 c7             	mov    rdi,rax
  5ba7bb:	e8 ca 54 04 00       	call   5ffc8a
  5ba7c0:	8b 5d ac             	mov    ebx,DWORD PTR [rbp-0x54]
  5ba7c3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ba7c7:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  5ba7ce:	0f be c0             	movsx  eax,al
  5ba7d1:	be 40 00 00 00       	mov    esi,0x40
  5ba7d6:	89 c7                	mov    edi,eax
  5ba7d8:	e8 a1 d0 01 00       	call   5d787e
  5ba7dd:	89 c2                	mov    edx,eax
  5ba7df:	89 d0                	mov    eax,edx
  5ba7e1:	01 c0                	add    eax,eax
  5ba7e3:	01 d0                	add    eax,edx
  5ba7e5:	c1 e0 05             	shl    eax,0x5
  5ba7e8:	c1 f8 0a             	sar    eax,0xa
  5ba7eb:	89 da                	mov    edx,ebx
  5ba7ed:	29 c2                	sub    edx,eax
  5ba7ef:	89 d0                	mov    eax,edx
  5ba7f1:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5ba7f4:	8b 5d a8             	mov    ebx,DWORD PTR [rbp-0x58]
  5ba7f7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ba7fb:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  5ba802:	0f be c0             	movsx  eax,al
  5ba805:	be 40 00 00 00       	mov    esi,0x40
  5ba80a:	89 c7                	mov    edi,eax
  5ba80c:	e8 43 d0 01 00       	call   5d7854
  5ba811:	89 c2                	mov    edx,eax
  5ba813:	89 d0                	mov    eax,edx
  5ba815:	01 c0                	add    eax,eax
  5ba817:	01 d0                	add    eax,edx
  5ba819:	c1 e0 05             	shl    eax,0x5
  5ba81c:	c1 f8 0a             	sar    eax,0xa
  5ba81f:	89 da                	mov    edx,ebx
  5ba821:	29 c2                	sub    edx,eax
  5ba823:	89 d0                	mov    eax,edx
  5ba825:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  5ba828:	48 8b 05 39 37 8d 01 	mov    rax,QWORD PTR [rip+0x18d3739]        # 1e8df68
  5ba82f:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5ba832:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba836:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5ba839:	48 98                	cdqe
  5ba83b:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5ba842:	48 8d 0c 02          	lea    rcx,[rdx+rax*1]
  5ba846:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  5ba849:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ba84c:	89 c6                	mov    esi,eax
  5ba84e:	48 89 cf             	mov    rdi,rcx
  5ba851:	e8 48 f4 11 00       	call   6d9c9e
  5ba856:	0f b6 c0             	movzx  eax,al
  5ba859:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5ba85c:	83 7d ec 01          	cmp    DWORD PTR [rbp-0x14],0x1
  5ba860:	74 1c                	je     5ba87e
  5ba862:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba866:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5ba869:	89 90 b4 13 00 00    	mov    DWORD PTR [rax+0x13b4],edx
  5ba86f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba873:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  5ba876:	89 90 b8 13 00 00    	mov    DWORD PTR [rax+0x13b8],edx
  5ba87c:	eb 1a                	jmp    5ba898
  5ba87e:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  5ba881:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba885:	89 90 b4 13 00 00    	mov    DWORD PTR [rax+0x13b4],edx
  5ba88b:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  5ba88e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba892:	89 90 b8 13 00 00    	mov    DWORD PTR [rax+0x13b8],edx
  5ba898:	48 8b 05 29 3c 8d 01 	mov    rax,QWORD PTR [rip+0x18d3c29]        # 1e8e4c8
  5ba89f:	44 8b 60 1c          	mov    r12d,DWORD PTR [rax+0x1c]
  5ba8a3:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba8a7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ba8aa:	48 83 c0 20          	add    rax,0x20
  5ba8ae:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ba8b1:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5ba8b5:	0f b6 92 8a 13 00 00 	movzx  edx,BYTE PTR [rdx+0x138a]
  5ba8bc:	0f be d2             	movsx  edx,dl
  5ba8bf:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  5ba8c3:	48 8b 5d b8          	mov    rbx,QWORD PTR [rbp-0x48]
  5ba8c7:	be 14 00 00 00       	mov    esi,0x14
  5ba8cc:	48 89 df             	mov    rdi,rbx
  5ba8cf:	ff d0                	call   rax
  5ba8d1:	89 c2                	mov    edx,eax
  5ba8d3:	89 d0                	mov    eax,edx
  5ba8d5:	c1 e0 03             	shl    eax,0x3
  5ba8d8:	01 d0                	add    eax,edx
  5ba8da:	01 c0                	add    eax,eax
  5ba8dc:	41 8d 14 04          	lea    edx,[r12+rax*1]
  5ba8e0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba8e4:	89 90 bc 13 00 00    	mov    DWORD PTR [rax+0x13bc],edx
  5ba8ea:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba8ee:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5ba8f5:	0f be d0             	movsx  edx,al
  5ba8f8:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba8fc:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5ba903:	98                   	cwde
  5ba904:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  5ba908:	48 8d 99 d8 14 00 00 	lea    rbx,[rcx+0x14d8]
  5ba90f:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ba915:	41 b8 00 00 00 00    	mov    r8d,0x0
  5ba91b:	b9 00 00 00 00       	mov    ecx,0x0
  5ba920:	89 c6                	mov    esi,eax
  5ba922:	48 89 df             	mov    rdi,rbx
  5ba925:	e8 f4 98 0f 00       	call   6b421e
  5ba92a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba92e:	48 89 c7             	mov    rdi,rax
  5ba931:	e8 4a 93 00 00       	call   5c3c80
  5ba936:	85 c0                	test   eax,eax
  5ba938:	0f 94 c0             	sete   al
  5ba93b:	84 c0                	test   al,al
  5ba93d:	74 0a                	je     5ba949
  5ba93f:	b8 00 00 00 00       	mov    eax,0x0
  5ba944:	e9 89 01 00 00       	jmp    5baad2
  5ba949:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba94d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ba950:	48 83 c0 10          	add    rax,0x10
  5ba954:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ba957:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ba95b:	be 06 00 00 00       	mov    esi,0x6
  5ba960:	48 89 d7             	mov    rdi,rdx
  5ba963:	ff d0                	call   rax
  5ba965:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5ba968:	83 7d cc 03          	cmp    DWORD PTR [rbp-0x34],0x3
  5ba96c:	0f 84 8c 00 00 00    	je     5ba9fe
  5ba972:	83 7d cc 07          	cmp    DWORD PTR [rbp-0x34],0x7
  5ba976:	0f 84 82 00 00 00    	je     5ba9fe
  5ba97c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba980:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ba986:	be 08 01 00 00       	mov    esi,0x108
  5ba98b:	48 89 c7             	mov    rdi,rax
  5ba98e:	e8 a7 9e f1 ff       	call   4d483a
  5ba993:	85 c0                	test   eax,eax
  5ba995:	0f 9f c0             	setg   al
  5ba998:	84 c0                	test   al,al
  5ba99a:	74 23                	je     5ba9bf
  5ba99c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba9a0:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ba9a6:	b9 01 00 00 00       	mov    ecx,0x1
  5ba9ab:	ba ff ff ff ff       	mov    edx,0xffffffff
  5ba9b0:	be 08 01 00 00       	mov    esi,0x108
  5ba9b5:	48 89 c7             	mov    rdi,rax
  5ba9b8:	e8 23 02 05 00       	call   60abe0
  5ba9bd:	eb 58                	jmp    5baa17
  5ba9bf:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba9c3:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ba9c9:	be 07 01 00 00       	mov    esi,0x107
  5ba9ce:	48 89 c7             	mov    rdi,rax
  5ba9d1:	e8 64 9e f1 ff       	call   4d483a
  5ba9d6:	89 c7                	mov    edi,eax
  5ba9d8:	e8 23 a0 f1 ff       	call   4d4a00
  5ba9dd:	85 c0                	test   eax,eax
  5ba9df:	0f 94 c0             	sete   al
  5ba9e2:	84 c0                	test   al,al
  5ba9e4:	74 30                	je     5baa16
  5ba9e6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ba9ea:	ba 00 00 00 00       	mov    edx,0x0
  5ba9ef:	be 00 00 00 00       	mov    esi,0x0
  5ba9f4:	48 89 c7             	mov    rdi,rax
  5ba9f7:	e8 d0 84 00 00       	call   5c2ecc
  5ba9fc:	eb 19                	jmp    5baa17
  5ba9fe:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baa02:	ba 00 00 00 00       	mov    edx,0x0
  5baa07:	be 00 00 00 00       	mov    esi,0x0
  5baa0c:	48 89 c7             	mov    rdi,rax
  5baa0f:	e8 b8 84 00 00       	call   5c2ecc
  5baa14:	eb 01                	jmp    5baa17
  5baa16:	90                   	nop
  5baa17:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baa1b:	0f b6 80 ec 18 00 00 	movzx  eax,BYTE PTR [rax+0x18ec]
  5baa22:	0f be d0             	movsx  edx,al
  5baa25:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baa29:	89 90 ac 18 00 00    	mov    DWORD PTR [rax+0x18ac],edx
  5baa2f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baa33:	c7 80 b0 18 00 00 00 	mov    DWORD PTR [rax+0x18b0],0x0
  5baa3a:	00 00 00 
  5baa3d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baa41:	48 89 c7             	mov    rdi,rax
  5baa44:	e8 a5 f4 ef ff       	call   4b9eee
  5baa49:	85 c0                	test   eax,eax
  5baa4b:	74 0e                	je     5baa5b
  5baa4d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baa51:	48 89 c7             	mov    rdi,rax
  5baa54:	e8 3b 51 04 00       	call   5ffb94
  5baa59:	eb 0c                	jmp    5baa67
  5baa5b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baa5f:	48 89 c7             	mov    rdi,rax
  5baa62:	e8 95 3c 01 00       	call   5ce6fc
  5baa67:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5baa6b:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  5baa70:	74 4a                	je     5baabc
  5baa72:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baa76:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5baa7d:	0f be d0             	movsx  edx,al
  5baa80:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baa84:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5baa8b:	0f bf d8             	movsx  ebx,ax
  5baa8e:	48 8b 75 c0          	mov    rsi,QWORD PTR [rbp-0x40]
  5baa92:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  5baa96:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5baa9a:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5baaa1:	ff 
  5baaa2:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5baaa9:	41 b9 00 00 00 00    	mov    r9d,0x0
  5baaaf:	49 89 f0             	mov    r8,rsi
  5baab2:	89 de                	mov    esi,ebx
  5baab4:	48 89 c7             	mov    rdi,rax
  5baab7:	e8 f6 58 f2 ff       	call   4e03b2
  5baabc:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5baac0:	be 0e 00 00 00       	mov    esi,0xe
  5baac5:	48 89 c7             	mov    rdi,rax
  5baac8:	e8 f9 03 ff ff       	call   5aaec6
  5baacd:	b8 01 00 00 00       	mov    eax,0x1
  5baad2:	48 83 c4 70          	add    rsp,0x70
  5baad6:	5b                   	pop    rbx
  5baad7:	41 5c                	pop    r12
  5baad9:	c9                   	leave
  5baada:	c3                   	ret
# FUNCTION 0x5bab26 0x5bac31
  5bab26:	55                   	push   rbp
  5bab27:	48 89 e5             	mov    rbp,rsp
  5bab2a:	48 83 ec 20          	sub    rsp,0x20
  5bab2e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5bab32:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bab36:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5bab3d:	0f be d0             	movsx  edx,al
  5bab40:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bab44:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5bab4b:	98                   	cwde
  5bab4c:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5bab52:	b9 00 00 00 00       	mov    ecx,0x0
  5bab57:	89 c6                	mov    esi,eax
  5bab59:	48 8b 05 c0 2d 8d 01 	mov    rax,QWORD PTR [rip+0x18d2dc0]        # 1e8d920
  5bab60:	48 89 c7             	mov    rdi,rax
  5bab63:	e8 d8 55 10 00       	call   6c0140
  5bab68:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  5bab6c:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  5bab71:	74 28                	je     5bab9b
  5bab73:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5bab77:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bab7a:	48 83 c0 10          	add    rax,0x10
  5bab7e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bab81:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  5bab85:	be 04 00 00 00       	mov    esi,0x4
  5bab8a:	48 89 d7             	mov    rdi,rdx
  5bab8d:	ff d0                	call   rax
  5bab8f:	83 f8 0e             	cmp    eax,0xe
  5bab92:	75 07                	jne    5bab9b
  5bab94:	b8 01 00 00 00       	mov    eax,0x1
  5bab99:	eb 05                	jmp    5baba0
  5bab9b:	b8 00 00 00 00       	mov    eax,0x0
  5baba0:	84 c0                	test   al,al
  5baba2:	74 4f                	je     5babf3
  5baba4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5baba8:	8b 50 70             	mov    edx,DWORD PTR [rax+0x70]
  5babab:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5babaf:	8b 80 a8 13 00 00    	mov    eax,DWORD PTR [rax+0x13a8]
  5babb5:	39 c2                	cmp    edx,eax
  5babb7:	75 3a                	jne    5babf3
  5babb9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5babbd:	8b 88 b8 13 00 00    	mov    ecx,DWORD PTR [rax+0x13b8]
  5babc3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5babc7:	8b 90 b4 13 00 00    	mov    edx,DWORD PTR [rax+0x13b4]
  5babcd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5babd1:	41 b9 01 00 00 00    	mov    r9d,0x1
  5babd7:	41 b8 00 00 00 00    	mov    r8d,0x0
  5babdd:	48 89 c6             	mov    rsi,rax
  5babe0:	48 8b 05 01 1e 8d 01 	mov    rax,QWORD PTR [rip+0x18d1e01]        # 1e8c9e8
  5babe7:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5babee:	e8 fd 55 08 00       	call   6401f0
  5babf3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5babf7:	0f b6 80 ee 18 00 00 	movzx  eax,BYTE PTR [rax+0x18ee]
  5babfe:	0f be d0             	movsx  edx,al
  5bac01:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bac05:	89 90 ac 18 00 00    	mov    DWORD PTR [rax+0x18ac],edx
  5bac0b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bac0f:	c7 80 b0 18 00 00 00 	mov    DWORD PTR [rax+0x18b0],0x0
  5bac16:	00 00 00 
  5bac19:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bac1d:	be 10 00 00 00       	mov    esi,0x10
  5bac22:	48 89 c7             	mov    rdi,rax
  5bac25:	e8 9c 02 ff ff       	call   5aaec6
  5bac2a:	b8 01 00 00 00       	mov    eax,0x1
  5bac2f:	c9                   	leave
  5bac30:	c3                   	ret
# FUNCTION 0x6aa4c6 0x6aa604
  6aa4c6:	55                   	push   rbp
  6aa4c7:	48 89 e5             	mov    rbp,rsp
  6aa4ca:	53                   	push   rbx
  6aa4cb:	48 83 ec 68          	sub    rsp,0x68
  6aa4cf:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  6aa4d3:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  6aa4d6:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  6aa4d9:	89 4d bc             	mov    DWORD PTR [rbp-0x44],ecx
  6aa4dc:	44 89 45 b8          	mov    DWORD PTR [rbp-0x48],r8d
  6aa4e0:	48 8b 05 e1 3f 7e 01 	mov    rax,QWORD PTR [rip+0x17e3fe1]        # 1e8e4c8
  6aa4e7:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6aa4ee:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6aa4f1:	89 d6                	mov    esi,edx
  6aa4f3:	48 89 c7             	mov    rdi,rax
  6aa4f6:	e8 33 0f e1 ff       	call   4bb42e
  6aa4fb:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6aa4ff:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6aa504:	75 0a                	jne    6aa510
  6aa506:	b8 00 00 00 00       	mov    eax,0x0
  6aa50b:	e9 ed 00 00 00       	jmp    6aa5fd
  6aa510:	48 8b 05 51 3a 7e 01 	mov    rax,QWORD PTR [rip+0x17e3a51]        # 1e8df68
  6aa517:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6aa51a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6aa51e:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  6aa521:	48 98                	cdqe
  6aa523:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  6aa52a:	48 8d 3c 02          	lea    rdi,[rdx+rax*1]
  6aa52e:	4c 8d 45 dc          	lea    r8,[rbp-0x24]
  6aa532:	48 8d 75 e0          	lea    rsi,[rbp-0x20]
  6aa536:	48 8d 4d e4          	lea    rcx,[rbp-0x1c]
  6aa53a:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  6aa53d:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6aa540:	48 8d 5d d4          	lea    rbx,[rbp-0x2c]
  6aa544:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  6aa549:	48 8d 5d d8          	lea    rbx,[rbp-0x28]
  6aa54d:	48 89 1c 24          	mov    QWORD PTR [rsp],rbx
  6aa551:	4d 89 c1             	mov    r9,r8
  6aa554:	49 89 f0             	mov    r8,rsi
  6aa557:	89 c6                	mov    esi,eax
  6aa559:	e8 80 f5 02 00       	call   6d9ade
  6aa55e:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  6aa561:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6aa564:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  6aa567:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6aa56b:	89 de                	mov    esi,ebx
  6aa56d:	48 89 c7             	mov    rdi,rax
  6aa570:	e8 8b 70 f1 ff       	call   5c1600
  6aa575:	85 c0                	test   eax,eax
  6aa577:	0f 95 c0             	setne  al
  6aa57a:	84 c0                	test   al,al
  6aa57c:	74 34                	je     6aa5b2
  6aa57e:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  6aa581:	48 98                	cdqe
  6aa583:	48 89 c1             	mov    rcx,rax
  6aa586:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6aa589:	48 98                	cdqe
  6aa58b:	48 89 c2             	mov    rdx,rax
  6aa58e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6aa592:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  6aa599:	41 b9 01 00 00 00    	mov    r9d,0x1
  6aa59f:	41 b8 00 00 00 00    	mov    r8d,0x0
  6aa5a5:	be 0e 00 00 00       	mov    esi,0xe
  6aa5aa:	48 89 c7             	mov    rdi,rax
  6aa5ad:	e8 fe 0b f0 ff       	call   5ab1b0
  6aa5b2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6aa5b6:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  6aa5b9:	8b 4d c0             	mov    ecx,DWORD PTR [rbp-0x40]
  6aa5bc:	8b 5d c4             	mov    ebx,DWORD PTR [rbp-0x3c]
  6aa5bf:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6aa5c3:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  6aa5ca:	00 
  6aa5cb:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  6aa5d2:	00 
  6aa5d3:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  6aa5da:	00 
  6aa5db:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  6aa5e2:	41 b9 00 00 00 00    	mov    r9d,0x0
  6aa5e8:	41 b8 01 00 00 00    	mov    r8d,0x1
  6aa5ee:	89 de                	mov    esi,ebx
  6aa5f0:	48 89 c7             	mov    rdi,rax
  6aa5f3:	e8 8c 9e f0 ff       	call   5b4484
  6aa5f8:	b8 01 00 00 00       	mov    eax,0x1
  6aa5fd:	48 83 c4 68          	add    rsp,0x68
  6aa601:	5b                   	pop    rbx
  6aa602:	c9                   	leave
  6aa603:	c3                   	ret
# FUNCTION 0xc3aa1c 0xc3aa84
  c3aa1c:	55                   	push   rbp
  c3aa1d:	48 89 e5             	mov    rbp,rsp
  c3aa20:	48 83 ec 30          	sub    rsp,0x30
  c3aa24:	89 7d dc             	mov    DWORD PTR [rbp-0x24],edi
  c3aa27:	48 8d 45 dc          	lea    rax,[rbp-0x24]
  c3aa2b:	48 89 c6             	mov    rsi,rax
  c3aa2e:	48 8b 05 fb 01 25 01 	mov    rax,QWORD PTR [rip+0x12501fb]        # 1e8ac30
  c3aa35:	48 89 c7             	mov    rdi,rax
  c3aa38:	e8 ad 0d 00 00       	call   c3b7ea
  c3aa3d:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  c3aa41:	48 8b 05 e8 01 25 01 	mov    rax,QWORD PTR [rip+0x12501e8]        # 1e8ac30
  c3aa48:	48 89 c7             	mov    rdi,rax
  c3aa4b:	e8 c0 0d 00 00       	call   c3b810
  c3aa50:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  c3aa54:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  c3aa58:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  c3aa5c:	48 89 d6             	mov    rsi,rdx
  c3aa5f:	48 89 c7             	mov    rdi,rax
  c3aa62:	e8 c3 0d 00 00       	call   c3b82a
  c3aa67:	84 c0                	test   al,al
  c3aa69:	74 07                	je     c3aa72
  c3aa6b:	b8 00 00 00 00       	mov    eax,0x0
  c3aa70:	eb 10                	jmp    c3aa82
  c3aa72:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  c3aa76:	48 89 c7             	mov    rdi,rax
  c3aa79:	e8 ce 0d 00 00       	call   c3b84c
  c3aa7e:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  c3aa82:	c9                   	leave
  c3aa83:	c3                   	ret
# FUNCTION 0x64a1ae 0x64a69f
  64a1ae:	55                   	push   rbp
  64a1af:	48 89 e5             	mov    rbp,rsp
  64a1b2:	41 54                	push   r12
  64a1b4:	53                   	push   rbx
  64a1b5:	48 83 ec 60          	sub    rsp,0x60
  64a1b9:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  64a1bd:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  64a1c1:	89 55 ac             	mov    DWORD PTR [rbp-0x54],edx
  64a1c4:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  64a1c9:	0f 84 c0 04 00 00    	je     64a68f
  64a1cf:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  64a1d6:	00 
  64a1d7:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  64a1de:	00 
  64a1df:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64a1e3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a1e6:	48 83 c0 08          	add    rax,0x8
  64a1ea:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a1ed:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  64a1f1:	48 89 d7             	mov    rdi,rdx
  64a1f4:	ff d0                	call   rax
  64a1f6:	85 c0                	test   eax,eax
  64a1f8:	0f 95 c0             	setne  al
  64a1fb:	84 c0                	test   al,al
  64a1fd:	74 30                	je     64a22f
  64a1ff:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64a203:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  64a207:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a20b:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  64a211:	48 8b 05 b0 42 84 01 	mov    rax,QWORD PTR [rip+0x18442b0]        # 1e8e4c8
  64a218:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  64a21f:	89 d6                	mov    esi,edx
  64a221:	48 89 c7             	mov    rdi,rax
  64a224:	e8 05 12 e7 ff       	call   4bb42e
  64a229:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  64a22d:	eb 51                	jmp    64a280
  64a22f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64a233:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a236:	48 83 c0 10          	add    rax,0x10
  64a23a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a23d:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  64a241:	48 89 d7             	mov    rdi,rdx
  64a244:	ff d0                	call   rax
  64a246:	85 c0                	test   eax,eax
  64a248:	0f 95 c0             	setne  al
  64a24b:	84 c0                	test   al,al
  64a24d:	0f 84 3f 04 00 00    	je     64a692
  64a253:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64a257:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  64a25b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a25f:	48 89 c7             	mov    rdi,rax
  64a262:	e8 87 fc e6 ff       	call   4b9eee
  64a267:	85 c0                	test   eax,eax
  64a269:	0f 95 c0             	setne  al
  64a26c:	84 c0                	test   al,al
  64a26e:	74 10                	je     64a280
  64a270:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a274:	48 89 c7             	mov    rdi,rax
  64a277:	e8 18 59 fb ff       	call   5ffb94
  64a27c:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  64a280:	c6 45 c0 25          	mov    BYTE PTR [rbp-0x40],0x25
  64a284:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a288:	48 89 c7             	mov    rdi,rax
  64a28b:	e8 3a fc e6 ff       	call   4b9eca
  64a290:	89 45 c1             	mov    DWORD PTR [rbp-0x3f],eax
  64a293:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  64a297:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  64a29b:	48 8d 58 05          	lea    rbx,[rax+0x5]
  64a29f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64a2a3:	48 89 d1             	mov    rcx,rdx
  64a2a6:	48 89 da             	mov    rdx,rbx
  64a2a9:	48 89 c6             	mov    rsi,rax
  64a2ac:	48 8b 05 35 27 84 01 	mov    rax,QWORD PTR [rip+0x1842735]        # 1e8c9e8
  64a2b3:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  64a2ba:	e8 41 63 ff ff       	call   640600
  64a2bf:	8b 45 c5             	mov    eax,DWORD PTR [rbp-0x3b]
  64a2c2:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  64a2c5:	c1 e2 18             	shl    edx,0x18
  64a2c8:	01 d0                	add    eax,edx
  64a2ca:	89 45 c5             	mov    DWORD PTR [rbp-0x3b],eax
  64a2cd:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  64a2d0:	25 00 ff ff 00       	and    eax,0xffff00
  64a2d5:	c1 f8 08             	sar    eax,0x8
  64a2d8:	89 45 c9             	mov    DWORD PTR [rbp-0x37],eax
  64a2db:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a2df:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a2e5:	be 01 00 00 00       	mov    esi,0x1
  64a2ea:	48 89 c7             	mov    rdi,rax
  64a2ed:	e8 48 a5 e8 ff       	call   4d483a
  64a2f2:	3d 10 27 00 00       	cmp    eax,0x2710
  64a2f7:	0f 9f c0             	setg   al
  64a2fa:	84 c0                	test   al,al
  64a2fc:	74 69                	je     64a367
  64a2fe:	44 8b 65 c9          	mov    r12d,DWORD PTR [rbp-0x37]
  64a302:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a306:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a30c:	be 02 00 00 00       	mov    esi,0x2
  64a311:	48 89 c7             	mov    rdi,rax
  64a314:	e8 21 a5 e8 ff       	call   4d483a
  64a319:	89 c3                	mov    ebx,eax
  64a31b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a31f:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a325:	be 01 00 00 00       	mov    esi,0x1
  64a32a:	48 89 c7             	mov    rdi,rax
  64a32d:	e8 08 a5 e8 ff       	call   4d483a
  64a332:	89 c1                	mov    ecx,eax
  64a334:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  64a339:	89 c8                	mov    eax,ecx
  64a33b:	f7 ea                	imul   edx
  64a33d:	c1 fa 05             	sar    edx,0x5
  64a340:	89 c8                	mov    eax,ecx
  64a342:	c1 f8 1f             	sar    eax,0x1f
  64a345:	89 d1                	mov    ecx,edx
  64a347:	29 c1                	sub    ecx,eax
  64a349:	89 4d 98             	mov    DWORD PTR [rbp-0x68],ecx
  64a34c:	89 da                	mov    edx,ebx
  64a34e:	89 d0                	mov    eax,edx
  64a350:	c1 fa 1f             	sar    edx,0x1f
  64a353:	f7 7d 98             	idiv   DWORD PTR [rbp-0x68]
  64a356:	25 ff 00 00 00       	and    eax,0xff
  64a35b:	c1 e0 10             	shl    eax,0x10
  64a35e:	41 8d 04 04          	lea    eax,[r12+rax*1]
  64a362:	89 45 c9             	mov    DWORD PTR [rbp-0x37],eax
  64a365:	eb 75                	jmp    64a3dc
  64a367:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a36b:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a371:	be 01 00 00 00       	mov    esi,0x1
  64a376:	48 89 c7             	mov    rdi,rax
  64a379:	e8 bc a4 e8 ff       	call   4d483a
  64a37e:	85 c0                	test   eax,eax
  64a380:	0f 9f c0             	setg   al
  64a383:	84 c0                	test   al,al
  64a385:	74 55                	je     64a3dc
  64a387:	44 8b 65 c9          	mov    r12d,DWORD PTR [rbp-0x37]
  64a38b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a38f:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a395:	be 02 00 00 00       	mov    esi,0x2
  64a39a:	48 89 c7             	mov    rdi,rax
  64a39d:	e8 98 a4 e8 ff       	call   4d483a
  64a3a2:	6b d8 64             	imul   ebx,eax,0x64
  64a3a5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a3a9:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a3af:	be 01 00 00 00       	mov    esi,0x1
  64a3b4:	48 89 c7             	mov    rdi,rax
  64a3b7:	e8 7e a4 e8 ff       	call   4d483a
  64a3bc:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  64a3bf:	89 da                	mov    edx,ebx
  64a3c1:	89 d0                	mov    eax,edx
  64a3c3:	c1 fa 1f             	sar    edx,0x1f
  64a3c6:	f7 7d 9c             	idiv   DWORD PTR [rbp-0x64]
  64a3c9:	89 c1                	mov    ecx,eax
  64a3cb:	89 c8                	mov    eax,ecx
  64a3cd:	25 ff 00 00 00       	and    eax,0xff
  64a3d2:	c1 e0 10             	shl    eax,0x10
  64a3d5:	41 8d 04 04          	lea    eax,[r12+rax*1]
  64a3d9:	89 45 c9             	mov    DWORD PTR [rbp-0x37],eax
  64a3dc:	8b 55 c9             	mov    edx,DWORD PTR [rbp-0x37]
  64a3df:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a3e3:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  64a3ea:	0f be c0             	movsx  eax,al
  64a3ed:	83 e0 3f             	and    eax,0x3f
  64a3f0:	c1 e0 18             	shl    eax,0x18
  64a3f3:	8d 04 02             	lea    eax,[rdx+rax*1]
  64a3f6:	89 45 c9             	mov    DWORD PTR [rbp-0x37],eax
  64a3f9:	8b 5d c9             	mov    ebx,DWORD PTR [rbp-0x37]
  64a3fc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a400:	be 10 00 00 00       	mov    esi,0x10
  64a405:	48 89 c7             	mov    rdi,rax
  64a408:	e8 d5 a4 e8 ff       	call   4d48e2
  64a40d:	85 c0                	test   eax,eax
  64a40f:	74 07                	je     64a418
  64a411:	b8 00 00 00 40       	mov    eax,0x40000000
  64a416:	eb 05                	jmp    64a41d
  64a418:	b8 00 00 00 00       	mov    eax,0x0
  64a41d:	8d 04 03             	lea    eax,[rbx+rax*1]
  64a420:	89 45 c9             	mov    DWORD PTR [rbp-0x37],eax
  64a423:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a427:	be 10 00 00 00       	mov    esi,0x10
  64a42c:	48 89 c7             	mov    rdi,rax
  64a42f:	e8 ae a4 e8 ff       	call   4d48e2
  64a434:	85 c0                	test   eax,eax
  64a436:	0f 95 c0             	setne  al
  64a439:	84 c0                	test   al,al
  64a43b:	74 16                	je     64a453
  64a43d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a441:	ba 00 00 00 00       	mov    edx,0x0
  64a446:	be 10 00 00 00       	mov    esi,0x10
  64a44b:	48 89 c7             	mov    rdi,rax
  64a44e:	e8 45 ef f5 ff       	call   5a9398
  64a453:	66 c7 45 cd 00 00    	mov    WORD PTR [rbp-0x33],0x0
  64a459:	0f b7 5d cd          	movzx  ebx,WORD PTR [rbp-0x33]
  64a45d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a461:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a467:	be 9b 00 00 00       	mov    esi,0x9b
  64a46c:	48 89 c7             	mov    rdi,rax
  64a46f:	e8 c6 a3 e8 ff       	call   4d483a
  64a474:	83 e0 07             	and    eax,0x7
  64a477:	8d 04 03             	lea    eax,[rbx+rax*1]
  64a47a:	66 89 45 cd          	mov    WORD PTR [rbp-0x33],ax
  64a47e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a482:	be 05 00 00 00       	mov    esi,0x5
  64a487:	48 89 c7             	mov    rdi,rax
  64a48a:	e8 77 a4 e8 ff       	call   4d4906
  64a48f:	85 c0                	test   eax,eax
  64a491:	75 1c                	jne    64a4af
  64a493:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a497:	be 06 00 00 00       	mov    esi,0x6
  64a49c:	48 89 c7             	mov    rdi,rax
  64a49f:	e8 62 a4 e8 ff       	call   4d4906
  64a4a4:	85 c0                	test   eax,eax
  64a4a6:	75 07                	jne    64a4af
  64a4a8:	b8 01 00 00 00       	mov    eax,0x1
  64a4ad:	eb 05                	jmp    64a4b4
  64a4af:	b8 00 00 00 00       	mov    eax,0x0
  64a4b4:	84 c0                	test   al,al
  64a4b6:	74 0b                	je     64a4c3
  64a4b8:	0f b7 45 cd          	movzx  eax,WORD PTR [rbp-0x33]
  64a4bc:	83 c0 10             	add    eax,0x10
  64a4bf:	66 89 45 cd          	mov    WORD PTR [rbp-0x33],ax
  64a4c3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a4c7:	be 00 80 00 00       	mov    esi,0x8000
  64a4cc:	48 89 c7             	mov    rdi,rax
  64a4cf:	e8 0e a4 e8 ff       	call   4d48e2
  64a4d4:	85 c0                	test   eax,eax
  64a4d6:	0f 95 c0             	setne  al
  64a4d9:	84 c0                	test   al,al
  64a4db:	74 29                	je     64a506
  64a4dd:	0f b7 45 cd          	movzx  eax,WORD PTR [rbp-0x33]
  64a4e1:	66 05 00 20          	add    ax,0x2000
  64a4e5:	66 89 45 cd          	mov    WORD PTR [rbp-0x33],ax
  64a4e9:	0f b7 55 cd          	movzx  edx,WORD PTR [rbp-0x33]
  64a4ed:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a4f1:	8b 80 3c 13 00 00    	mov    eax,DWORD PTR [rax+0x133c]
  64a4f7:	83 e0 0f             	and    eax,0xf
  64a4fa:	c1 e0 08             	shl    eax,0x8
  64a4fd:	8d 04 02             	lea    eax,[rdx+rax*1]
  64a500:	66 89 45 cd          	mov    WORD PTR [rbp-0x33],ax
  64a504:	eb 29                	jmp    64a52f
  64a506:	0f b7 45 cd          	movzx  eax,WORD PTR [rbp-0x33]
  64a50a:	66 05 00 10          	add    ax,0x1000
  64a50e:	66 89 45 cd          	mov    WORD PTR [rbp-0x33],ax
  64a512:	0f b7 5d cd          	movzx  ebx,WORD PTR [rbp-0x33]
  64a516:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a51a:	48 89 c7             	mov    rdi,rax
  64a51d:	e8 d6 36 f8 ff       	call   5cdbf8
  64a522:	83 e0 0f             	and    eax,0xf
  64a525:	c1 e0 08             	shl    eax,0x8
  64a528:	8d 04 03             	lea    eax,[rbx+rax*1]
  64a52b:	66 89 45 cd          	mov    WORD PTR [rbp-0x33],ax
  64a52f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a533:	be 00 00 20 00       	mov    esi,0x200000
  64a538:	48 89 c7             	mov    rdi,rax
  64a53b:	e8 a2 a3 e8 ff       	call   4d48e2
  64a540:	85 c0                	test   eax,eax
  64a542:	0f 95 c0             	setne  al
  64a545:	84 c0                	test   al,al
  64a547:	74 0b                	je     64a554
  64a549:	0f b7 45 cd          	movzx  eax,WORD PTR [rbp-0x33]
  64a54d:	83 c0 40             	add    eax,0x40
  64a550:	66 89 45 cd          	mov    WORD PTR [rbp-0x33],ax
  64a554:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  64a559:	74 1c                	je     64a577
  64a55b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a55f:	be 04 00 00 00       	mov    esi,0x4
  64a564:	48 89 c7             	mov    rdi,rax
  64a567:	e8 4c a4 e8 ff       	call   4d49b8
  64a56c:	85 c0                	test   eax,eax
  64a56e:	74 07                	je     64a577
  64a570:	b8 01 00 00 00       	mov    eax,0x1
  64a575:	eb 05                	jmp    64a57c
  64a577:	b8 00 00 00 00       	mov    eax,0x0
  64a57c:	84 c0                	test   al,al
  64a57e:	74 0b                	je     64a58b
  64a580:	0f b7 45 cd          	movzx  eax,WORD PTR [rbp-0x33]
  64a584:	83 c0 08             	add    eax,0x8
  64a587:	66 89 45 cd          	mov    WORD PTR [rbp-0x33],ax
  64a58b:	66 c7 45 cf 00 00    	mov    WORD PTR [rbp-0x31],0x0
  64a591:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a595:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a59b:	be c1 00 00 00       	mov    esi,0xc1
  64a5a0:	48 89 c7             	mov    rdi,rax
  64a5a3:	e8 92 a2 e8 ff       	call   4d483a
  64a5a8:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  64a5ab:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  64a5ae:	83 e0 02             	and    eax,0x2
  64a5b1:	85 c0                	test   eax,eax
  64a5b3:	74 0b                	je     64a5c0
  64a5b5:	0f b7 45 cf          	movzx  eax,WORD PTR [rbp-0x31]
  64a5b9:	83 c8 01             	or     eax,0x1
  64a5bc:	66 89 45 cf          	mov    WORD PTR [rbp-0x31],ax
  64a5c0:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  64a5c3:	25 00 40 00 00       	and    eax,0x4000
  64a5c8:	85 c0                	test   eax,eax
  64a5ca:	74 1d                	je     64a5e9
  64a5cc:	0f b7 45 cf          	movzx  eax,WORD PTR [rbp-0x31]
  64a5d0:	89 c3                	mov    ebx,eax
  64a5d2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a5d6:	48 89 c7             	mov    rdi,rax
  64a5d9:	e8 46 67 f8 ff       	call   5d0d24
  64a5de:	83 e0 0f             	and    eax,0xf
  64a5e1:	01 c0                	add    eax,eax
  64a5e3:	09 d8                	or     eax,ebx
  64a5e5:	66 89 45 cf          	mov    WORD PTR [rbp-0x31],ax
  64a5e9:	83 7d ac 00          	cmp    DWORD PTR [rbp-0x54],0x0
  64a5ed:	79 6a                	jns    64a659
  64a5ef:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a5f3:	8b 80 3c 13 00 00    	mov    eax,DWORD PTR [rax+0x133c]
  64a5f9:	83 f8 0a             	cmp    eax,0xa
  64a5fc:	0f 84 93 00 00 00    	je     64a695
  64a602:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a606:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  64a60c:	83 f8 06             	cmp    eax,0x6
  64a60f:	75 24                	jne    64a635
  64a611:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  64a615:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  64a619:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  64a61d:	41 b8 00 04 00 00    	mov    r8d,0x400
  64a623:	b9 11 00 00 00       	mov    ecx,0x11
  64a628:	48 89 de             	mov    rsi,rbx
  64a62b:	48 89 c7             	mov    rdi,rax
  64a62e:	e8 17 de ff ff       	call   64844a
  64a633:	eb 61                	jmp    64a696
  64a635:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  64a639:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  64a63d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  64a641:	41 b8 64 00 00 00    	mov    r8d,0x64
  64a647:	b9 11 00 00 00       	mov    ecx,0x11
  64a64c:	48 89 de             	mov    rsi,rbx
  64a64f:	48 89 c7             	mov    rdi,rax
  64a652:	e8 f3 dd ff ff       	call   64844a
  64a657:	eb 3d                	jmp    64a696
  64a659:	48 8b 05 68 3e 84 01 	mov    rax,QWORD PTR [rip+0x1843e68]        # 1e8e4c8
  64a660:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  64a667:	48 85 c0             	test   rax,rax
  64a66a:	74 2a                	je     64a696
  64a66c:	48 8b 05 55 3e 84 01 	mov    rax,QWORD PTR [rip+0x1843e55]        # 1e8e4c8
  64a673:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  64a67a:	48 8d 5d c0          	lea    rbx,[rbp-0x40]
  64a67e:	8b 4d ac             	mov    ecx,DWORD PTR [rbp-0x54]
  64a681:	ba 11 00 00 00       	mov    edx,0x11
  64a686:	48 89 de             	mov    rsi,rbx
  64a689:	89 cf                	mov    edi,ecx
  64a68b:	ff d0                	call   rax
  64a68d:	eb 07                	jmp    64a696
  64a68f:	90                   	nop
  64a690:	eb 04                	jmp    64a696
  64a692:	90                   	nop
  64a693:	eb 01                	jmp    64a696
  64a695:	90                   	nop
  64a696:	48 83 c4 60          	add    rsp,0x60
  64a69a:	5b                   	pop    rbx
  64a69b:	41 5c                	pop    r12
  64a69d:	c9                   	leave
  64a69e:	c3                   	ret
