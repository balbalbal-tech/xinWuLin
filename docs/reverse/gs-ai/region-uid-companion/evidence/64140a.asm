
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000064140a:
  64140a:	55                   	push   rbp
  64140b:	48 89 e5             	mov    rbp,rsp
  64140e:	53                   	push   rbx
  64140f:	48 83 ec 48          	sub    rsp,0x48
  641413:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  641417:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  64141a:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  64141d:	89 4d bc             	mov    DWORD PTR [rbp-0x44],ecx
  641420:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  641424:	78 06                	js     64142c
  641426:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  64142a:	79 0a                	jns    641436
  64142c:	b8 00 00 00 00       	mov    eax,0x0
  641431:	e9 b1 01 00 00       	jmp    6415e7
  641436:	48 8b 05 2b cb 84 01 	mov    rax,QWORD PTR [rip+0x184cb2b]        # 1e8df68
  64143d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  641440:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  641443:	48 98                	cdqe
  641445:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  64144c:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  641450:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  641454:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  641458:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  64145c:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  64145f:	48 98                	cdqe
  641461:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  641468:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  64146c:	48 8d 58 08          	lea    rbx,[rax+0x8]
  641470:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  641473:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  641477:	b9 01 00 00 00       	mov    ecx,0x1
  64147c:	48 89 de             	mov    rsi,rbx
  64147f:	48 89 c7             	mov    rdi,rax
  641482:	e8 71 04 00 00       	call   6418f8
  641487:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  64148a:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  64148e:	7f 36                	jg     6414c6
  641490:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  641494:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  641498:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  64149b:	48 98                	cdqe
  64149d:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6414a4:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6414a8:	48 8d 58 38          	lea    rbx,[rax+0x38]
  6414ac:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  6414af:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6414b3:	b9 01 00 00 00       	mov    ecx,0x1
  6414b8:	48 89 de             	mov    rsi,rbx
  6414bb:	48 89 c7             	mov    rdi,rax
  6414be:	e8 35 04 00 00       	call   6418f8
  6414c3:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  6414c6:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6414ca:	0f 8f 14 01 00 00    	jg     6415e4
  6414d0:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  6414d7:	e9 f3 00 00 00       	jmp    6415cf
  6414dc:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6414e0:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6414e4:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6414e7:	48 98                	cdqe
  6414e9:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6414f0:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6414f4:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6414f7:	48 63 d2             	movsxd rdx,edx
  6414fa:	48 83 c2 48          	add    rdx,0x48
  6414fe:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  641502:	85 c0                	test   eax,eax
  641504:	0f 88 c0 00 00 00    	js     6415ca
  64150a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64150e:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  641512:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  641516:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  64151a:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  64151d:	48 98                	cdqe
  64151f:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  641526:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  64152a:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  64152d:	48 63 c9             	movsxd rcx,ecx
  641530:	48 83 c1 48          	add    rcx,0x48
  641534:	8b 44 88 08          	mov    eax,DWORD PTR [rax+rcx*4+0x8]
  641538:	48 98                	cdqe
  64153a:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  641541:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  641545:	48 8d 58 08          	lea    rbx,[rax+0x8]
  641549:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  64154c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  641550:	b9 01 00 00 00       	mov    ecx,0x1
  641555:	48 89 de             	mov    rsi,rbx
  641558:	48 89 c7             	mov    rdi,rax
  64155b:	e8 98 03 00 00       	call   6418f8
  641560:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  641563:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  641567:	7f 77                	jg     6415e0
  641569:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64156d:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  641571:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  641575:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  641579:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  64157c:	48 98                	cdqe
  64157e:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  641585:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  641589:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  64158c:	48 63 c9             	movsxd rcx,ecx
  64158f:	48 83 c1 48          	add    rcx,0x48
  641593:	8b 44 88 08          	mov    eax,DWORD PTR [rax+rcx*4+0x8]
  641597:	48 98                	cdqe
  641599:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6415a0:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6415a4:	48 8d 58 38          	lea    rbx,[rax+0x38]
  6415a8:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  6415ab:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6415af:	b9 01 00 00 00       	mov    ecx,0x1
  6415b4:	48 89 de             	mov    rsi,rbx
  6415b7:	48 89 c7             	mov    rdi,rax
  6415ba:	e8 39 03 00 00       	call   6418f8
  6415bf:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  6415c2:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6415c6:	7f 1b                	jg     6415e3
  6415c8:	eb 01                	jmp    6415cb
  6415ca:	90                   	nop
  6415cb:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  6415cf:	83 7d ec 07          	cmp    DWORD PTR [rbp-0x14],0x7
  6415d3:	0f 9e c0             	setle  al
  6415d6:	84 c0                	test   al,al
  6415d8:	0f 85 fe fe ff ff    	jne    6414dc
  6415de:	eb 04                	jmp    6415e4
  6415e0:	90                   	nop
  6415e1:	eb 01                	jmp    6415e4
  6415e3:	90                   	nop
  6415e4:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6415e7:	48 83 c4 48          	add    rsp,0x48
  6415eb:	5b                   	pop    rbx
  6415ec:	c9                   	leave
  6415ed:	c3                   	ret
