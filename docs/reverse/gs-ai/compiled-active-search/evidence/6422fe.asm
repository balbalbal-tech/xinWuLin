
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006422fe:
  6422fe:	55                   	push   rbp
  6422ff:	48 89 e5             	mov    rbp,rsp
  642302:	53                   	push   rbx
  642303:	48 83 ec 78          	sub    rsp,0x78
  642307:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  64230b:	48 89 75 a0          	mov    QWORD PTR [rbp-0x60],rsi
  64230f:	89 55 9c             	mov    DWORD PTR [rbp-0x64],edx
  642312:	89 4d 98             	mov    DWORD PTR [rbp-0x68],ecx
  642315:	4c 89 45 90          	mov    QWORD PTR [rbp-0x70],r8
  642319:	4c 89 4d 88          	mov    QWORD PTR [rbp-0x78],r9
  64231d:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  642324:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  64232b:	00 
  64232c:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  642333:	00 
  642334:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  64233b:	00 
  64233c:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  642340:	c7 00 ff ff 00 00    	mov    DWORD PTR [rax],0xffff
  642346:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  64234a:	48 8d 55 c4          	lea    rdx,[rbp-0x3c]
  64234e:	48 8d 4d c8          	lea    rcx,[rbp-0x38]
  642352:	48 89 ce             	mov    rsi,rcx
  642355:	48 89 c7             	mov    rdi,rax
  642358:	e8 2d d9 fb ff       	call   5ffc8a
  64235d:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  642361:	48 89 c7             	mov    rdi,rax
  642364:	e8 3f 00 eb ff       	call   4f23a8
  642369:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  64236d:	e9 d1 01 00 00       	jmp    642543
  642372:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  642376:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  642379:	48 8b 05 48 c1 84 01 	mov    rax,QWORD PTR [rip+0x184c148]        # 1e8e4c8
  642380:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  642387:	89 d6                	mov    esi,edx
  642389:	48 89 c7             	mov    rdi,rax
  64238c:	e8 9d 90 e7 ff       	call   4bb42e
  642391:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  642395:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  64239a:	0f 84 80 01 00 00    	je     642520
  6423a0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6423a4:	48 89 c7             	mov    rdi,rax
  6423a7:	e8 1e 7b e7 ff       	call   4b9eca
  6423ac:	3b 45 10             	cmp    eax,DWORD PTR [rbp+0x10]
  6423af:	0f 94 c0             	sete   al
  6423b2:	84 c0                	test   al,al
  6423b4:	0f 85 69 01 00 00    	jne    642523
  6423ba:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6423be:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  6423c4:	83 f8 0d             	cmp    eax,0xd
  6423c7:	75 38                	jne    642401
  6423c9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6423cd:	48 89 c7             	mov    rdi,rax
  6423d0:	e8 e7 24 e9 ff       	call   4d48bc
  6423d5:	89 c3                	mov    ebx,eax
  6423d7:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6423db:	48 89 c7             	mov    rdi,rax
  6423de:	e8 d9 24 e9 ff       	call   4d48bc
  6423e3:	b9 00 00 00 00       	mov    ecx,0x0
  6423e8:	89 da                	mov    edx,ebx
  6423ea:	89 c6                	mov    esi,eax
  6423ec:	48 8b 05 d5 c0 84 01 	mov    rax,QWORD PTR [rip+0x184c0d5]        # 1e8e4c8
  6423f3:	48 8d 78 28          	lea    rdi,[rax+0x28]
  6423f7:	e8 0e 6b e8 ff       	call   4c8f0a
  6423fc:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6423ff:	eb 1e                	jmp    64241f
  642401:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  642405:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  642409:	48 89 c6             	mov    rsi,rax
  64240c:	48 8b 05 b5 c0 84 01 	mov    rax,QWORD PTR [rip+0x184c0b5]        # 1e8e4c8
  642413:	48 8d 78 28          	lea    rdi,[rax+0x28]
  642417:	e8 ac 69 e8 ff       	call   4c8dc8
  64241c:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  64241f:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  642422:	23 45 98             	and    eax,DWORD PTR [rbp-0x68]
  642425:	85 c0                	test   eax,eax
  642427:	0f 84 f9 00 00 00    	je     642526
  64242d:	83 7d 18 00          	cmp    DWORD PTR [rbp+0x18],0x0
  642431:	75 17                	jne    64244a
  642433:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  642437:	48 89 c7             	mov    rdi,rax
  64243a:	e8 c1 e6 f8 ff       	call   5d0b00
  64243f:	85 c0                	test   eax,eax
  642441:	75 07                	jne    64244a
  642443:	b8 01 00 00 00       	mov    eax,0x1
  642448:	eb 05                	jmp    64244f
  64244a:	b8 00 00 00 00       	mov    eax,0x0
  64244f:	84 c0                	test   al,al
  642451:	0f 85 d2 00 00 00    	jne    642529
  642457:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64245b:	be 05 00 00 00       	mov    esi,0x5
  642460:	48 89 c7             	mov    rdi,rax
  642463:	e8 9e 24 e9 ff       	call   4d4906
  642468:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  64246b:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  64246f:	0f 85 b7 00 00 00    	jne    64252c
  642475:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  642479:	be 06 00 00 00       	mov    esi,0x6
  64247e:	48 89 c7             	mov    rdi,rax
  642481:	e8 80 24 e9 ff       	call   4d4906
  642486:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  642489:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  64248d:	0f 85 9c 00 00 00    	jne    64252f
  642493:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  642497:	48 05 c0 01 00 00    	add    rax,0x1c0
  64249d:	be c2 00 00 00       	mov    esi,0xc2
  6424a2:	48 89 c7             	mov    rdi,rax
  6424a5:	e8 90 23 e9 ff       	call   4d483a
  6424aa:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  6424ad:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6424b0:	83 e0 01             	and    eax,0x1
  6424b3:	84 c0                	test   al,al
  6424b5:	75 7b                	jne    642532
  6424b7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6424bb:	48 8d 55 bc          	lea    rdx,[rbp-0x44]
  6424bf:	48 8d 4d c0          	lea    rcx,[rbp-0x40]
  6424c3:	48 89 ce             	mov    rsi,rcx
  6424c6:	48 89 c7             	mov    rdi,rax
  6424c9:	e8 bc d7 fb ff       	call   5ffc8a
  6424ce:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  6424d1:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6424d4:	29 c2                	sub    edx,eax
  6424d6:	89 d0                	mov    eax,edx
  6424d8:	c1 f8 1f             	sar    eax,0x1f
  6424db:	31 c2                	xor    edx,eax
  6424dd:	29 c2                	sub    edx,eax
  6424df:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  6424e2:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6424e5:	89 cb                	mov    ebx,ecx
  6424e7:	29 c3                	sub    ebx,eax
  6424e9:	89 d8                	mov    eax,ebx
  6424eb:	89 c1                	mov    ecx,eax
  6424ed:	c1 f9 1f             	sar    ecx,0x1f
  6424f0:	31 c8                	xor    eax,ecx
  6424f2:	29 c8                	sub    eax,ecx
  6424f4:	8d 04 02             	lea    eax,[rdx+rax*1]
  6424f7:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  6424fa:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6424fd:	3b 45 9c             	cmp    eax,DWORD PTR [rbp-0x64]
  642500:	7d 31                	jge    642533
  642502:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  642506:	8b 00                	mov    eax,DWORD PTR [rax]
  642508:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  64250b:	7e 26                	jle    642533
  64250d:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  642511:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  642514:	89 10                	mov    DWORD PTR [rax],edx
  642516:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64251a:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  64251e:	eb 13                	jmp    642533
  642520:	90                   	nop
  642521:	eb 10                	jmp    642533
  642523:	90                   	nop
  642524:	eb 0d                	jmp    642533
  642526:	90                   	nop
  642527:	eb 0a                	jmp    642533
  642529:	90                   	nop
  64252a:	eb 07                	jmp    642533
  64252c:	90                   	nop
  64252d:	eb 04                	jmp    642533
  64252f:	90                   	nop
  642530:	eb 01                	jmp    642533
  642532:	90                   	nop
  642533:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  642537:	48 89 c7             	mov    rdi,rax
  64253a:	e8 cd fd ea ff       	call   4f230c
  64253f:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  642543:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  642548:	0f 95 c0             	setne  al
  64254b:	84 c0                	test   al,al
  64254d:	0f 85 1f fe ff ff    	jne    642372
  642553:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  642557:	48 83 c4 78          	add    rsp,0x78
  64255b:	5b                   	pop    rbx
  64255c:	c9                   	leave
  64255d:	c3                   	ret
