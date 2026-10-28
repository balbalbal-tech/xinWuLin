
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006954a6:
  6954a6:	55                   	push   rbp
  6954a7:	48 89 e5             	mov    rbp,rsp
  6954aa:	53                   	push   rbx
  6954ab:	48 83 ec 48          	sub    rsp,0x48
  6954af:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6954b3:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  6954b6:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  6954b9:	89 4d cc             	mov    DWORD PTR [rbp-0x34],ecx
  6954bc:	44 89 45 c8          	mov    DWORD PTR [rbp-0x38],r8d
  6954c0:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  6954c4:	79 0a                	jns    6954d0
  6954c6:	b8 ff ff ff ff       	mov    eax,0xffffffff
  6954cb:	e9 98 02 00 00       	jmp    695768
  6954d0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6954d4:	48 89 c7             	mov    rdi,rax
  6954d7:	e8 24 65 00 00       	call   69ba00
  6954dc:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  6954df:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6954e2:	85 c0                	test   eax,eax
  6954e4:	7f 1b                	jg     695501
  6954e6:	48 8d 3d d3 d2 d1 00 	lea    rdi,[rip+0xd1d2d3]        # 13b27c0
  6954ed:	b8 00 00 00 00       	mov    eax,0x0
  6954f2:	e8 71 59 db ff       	call   44ae68
  6954f7:	b8 ff ff ff ff       	mov    eax,0xffffffff
  6954fc:	e9 67 02 00 00       	jmp    695768
  695501:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  695505:	48 8b 48 78          	mov    rcx,QWORD PTR [rax+0x78]
  695509:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  69550c:	48 63 d0             	movsxd rdx,eax
  69550f:	48 89 d0             	mov    rax,rdx
  695512:	48 c1 e0 03          	shl    rax,0x3
  695516:	48 01 d0             	add    rax,rdx
  695519:	48 c1 e0 05          	shl    rax,0x5
  69551d:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  695521:	48 8d b8 a0 00 00 00 	lea    rdi,[rax+0xa0]
  695528:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  69552c:	48 8b 48 78          	mov    rcx,QWORD PTR [rax+0x78]
  695530:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  695533:	48 63 d0             	movsxd rdx,eax
  695536:	48 89 d0             	mov    rax,rdx
  695539:	48 c1 e0 03          	shl    rax,0x3
  69553d:	48 01 d0             	add    rax,rdx
  695540:	48 c1 e0 05          	shl    rax,0x5
  695544:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  695548:	48 8d b0 9c 00 00 00 	lea    rsi,[rax+0x9c]
  69554f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  695553:	48 8b 48 78          	mov    rcx,QWORD PTR [rax+0x78]
  695557:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  69555a:	48 63 d0             	movsxd rdx,eax
  69555d:	48 89 d0             	mov    rax,rdx
  695560:	48 c1 e0 03          	shl    rax,0x3
  695564:	48 01 d0             	add    rax,rdx
  695567:	48 c1 e0 05          	shl    rax,0x5
  69556b:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69556f:	4c 8d 88 98 00 00 00 	lea    r9,[rax+0x98]
  695576:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  69557a:	48 8b 48 78          	mov    rcx,QWORD PTR [rax+0x78]
  69557e:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  695581:	48 63 d0             	movsxd rdx,eax
  695584:	48 89 d0             	mov    rax,rdx
  695587:	48 c1 e0 03          	shl    rax,0x3
  69558b:	48 01 d0             	add    rax,rdx
  69558e:	48 c1 e0 05          	shl    rax,0x5
  695592:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  695596:	4c 8d 80 94 00 00 00 	lea    r8,[rax+0x94]
  69559d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6955a1:	48 8b 48 78          	mov    rcx,QWORD PTR [rax+0x78]
  6955a5:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6955a8:	48 63 d0             	movsxd rdx,eax
  6955ab:	48 89 d0             	mov    rax,rdx
  6955ae:	48 c1 e0 03          	shl    rax,0x3
  6955b2:	48 01 d0             	add    rax,rdx
  6955b5:	48 c1 e0 05          	shl    rax,0x5
  6955b9:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6955bd:	48 8d 88 90 00 00 00 	lea    rcx,[rax+0x90]
  6955c4:	48 8b 05 9d 89 7f 01 	mov    rax,QWORD PTR [rip+0x17f899d]        # 1e8df68
  6955cb:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6955ce:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6955d1:	48 98                	cdqe
  6955d3:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  6955da:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  6955de:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6955e1:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  6955e4:	48 89 7c 24 08       	mov    QWORD PTR [rsp+0x8],rdi
  6955e9:	48 89 34 24          	mov    QWORD PTR [rsp],rsi
  6955ed:	89 c6                	mov    esi,eax
  6955ef:	48 89 df             	mov    rdi,rbx
  6955f2:	e8 e7 44 04 00       	call   6d9ade
  6955f7:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  6955fe:	00 
  6955ff:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  695603:	48 8b 48 78          	mov    rcx,QWORD PTR [rax+0x78]
  695607:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  69560a:	48 63 d0             	movsxd rdx,eax
  69560d:	48 89 d0             	mov    rax,rdx
  695610:	48 c1 e0 03          	shl    rax,0x3
  695614:	48 01 d0             	add    rax,rdx
  695617:	48 c1 e0 05          	shl    rax,0x5
  69561b:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69561f:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  695625:	85 c0                	test   eax,eax
  695627:	79 0a                	jns    695633
  695629:	b8 ff ff ff ff       	mov    eax,0xffffffff
  69562e:	e9 35 01 00 00       	jmp    695768
  695633:	48 8b 05 2e 89 7f 01 	mov    rax,QWORD PTR [rip+0x17f892e]        # 1e8df68
  69563a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  69563d:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  695640:	48 98                	cdqe
  695642:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  695649:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  69564d:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  695651:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  695655:	48 8b 58 78          	mov    rbx,QWORD PTR [rax+0x78]
  695659:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  69565c:	48 63 d0             	movsxd rdx,eax
  69565f:	48 89 d0             	mov    rax,rdx
  695662:	48 c1 e0 03          	shl    rax,0x3
  695666:	48 01 d0             	add    rax,rdx
  695669:	48 c1 e0 05          	shl    rax,0x5
  69566d:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  695671:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  695677:	48 98                	cdqe
  695679:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  695680:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  695684:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  695688:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  69568d:	75 0a                	jne    695699
  69568f:	b8 ff ff ff ff       	mov    eax,0xffffffff
  695694:	e9 cf 00 00 00       	jmp    695768
  695699:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69569d:	48 89 c7             	mov    rdi,rax
  6956a0:	e8 47 63 00 00       	call   69b9ec
  6956a5:	85 c0                	test   eax,eax
  6956a7:	0f 94 c0             	sete   al
  6956aa:	84 c0                	test   al,al
  6956ac:	74 0a                	je     6956b8
  6956ae:	b8 ff ff ff ff       	mov    eax,0xffffffff
  6956b3:	e9 b0 00 00 00       	jmp    695768
  6956b8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6956bc:	48 8b 48 78          	mov    rcx,QWORD PTR [rax+0x78]
  6956c0:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6956c3:	48 63 d0             	movsxd rdx,eax
  6956c6:	48 89 d0             	mov    rax,rdx
  6956c9:	48 c1 e0 03          	shl    rax,0x3
  6956cd:	48 01 d0             	add    rax,rdx
  6956d0:	48 c1 e0 05          	shl    rax,0x5
  6956d4:	48 8d 14 01          	lea    rdx,[rcx+rax*1]
  6956d8:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6956db:	89 42 2c             	mov    DWORD PTR [rdx+0x2c],eax
  6956de:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6956e2:	48 8b 48 78          	mov    rcx,QWORD PTR [rax+0x78]
  6956e6:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6956e9:	48 63 d0             	movsxd rdx,eax
  6956ec:	48 89 d0             	mov    rax,rdx
  6956ef:	48 c1 e0 03          	shl    rax,0x3
  6956f3:	48 01 d0             	add    rax,rdx
  6956f6:	48 c1 e0 05          	shl    rax,0x5
  6956fa:	48 8d 14 01          	lea    rdx,[rcx+rax*1]
  6956fe:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  695701:	89 42 3c             	mov    DWORD PTR [rdx+0x3c],eax
  695704:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  695707:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69570b:	89 d6                	mov    esi,edx
  69570d:	48 89 c7             	mov    rdi,rax
  695710:	e8 57 9a 03 00       	call   6cf16c
  695715:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  695718:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  69571c:	89 d6                	mov    esi,edx
  69571e:	48 89 c7             	mov    rdi,rax
  695721:	e8 98 ba 8c 00       	call   f611be
  695726:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  695729:	85 c0                	test   eax,eax
  69572b:	74 38                	je     695765
  69572d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  695731:	48 8d 50 10          	lea    rdx,[rax+0x10]
  695735:	48 8d 45 c8          	lea    rax,[rbp-0x38]
  695739:	48 89 c6             	mov    rsi,rax
  69573c:	48 89 d7             	mov    rdi,rdx
  69573f:	e8 14 f5 e3 ff       	call   4d4c58
  695744:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  695747:	89 10                	mov    DWORD PTR [rax],edx
  695749:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  69574d:	48 8d 50 40          	lea    rdx,[rax+0x40]
  695751:	48 8d 45 e4          	lea    rax,[rbp-0x1c]
  695755:	48 89 c6             	mov    rsi,rax
  695758:	48 89 d7             	mov    rdi,rdx
  69575b:	e8 3a 39 fc ff       	call   65909a
  695760:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  695763:	89 10                	mov    DWORD PTR [rax],edx
  695765:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  695768:	48 83 c4 48          	add    rsp,0x48
  69576c:	5b                   	pop    rbx
  69576d:	c9                   	leave
  69576e:	c3                   	ret
