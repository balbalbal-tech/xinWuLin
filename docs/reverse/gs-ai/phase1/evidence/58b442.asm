
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000058b442:
  58b442:	55                   	push   rbp
  58b443:	48 89 e5             	mov    rbp,rsp
  58b446:	53                   	push   rbx
  58b447:	48 83 ec 48          	sub    rsp,0x48
  58b44b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  58b44f:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  58b453:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  58b457:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  58b45e:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  58b465:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  58b46c:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  58b473:	eb 19                	jmp    58b48e
  58b475:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  58b478:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  58b47c:	48 63 d2             	movsxd rdx,edx
  58b47f:	48 83 c2 14          	add    rdx,0x14
  58b483:	8b 44 90 04          	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  58b487:	01 45 dc             	add    DWORD PTR [rbp-0x24],eax
  58b48a:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  58b48e:	83 7d e8 03          	cmp    DWORD PTR [rbp-0x18],0x3
  58b492:	0f 9e c0             	setle  al
  58b495:	84 c0                	test   al,al
  58b497:	75 dc                	jne    58b475
  58b499:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  58b49d:	7f 2c                	jg     58b4cb
  58b49f:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  58b4a4:	74 0a                	je     58b4b0
  58b4a6:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  58b4aa:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  58b4b0:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  58b4b5:	74 0a                	je     58b4c1
  58b4b7:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  58b4bb:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  58b4c1:	b8 ff ff ff ff       	mov    eax,0xffffffff
  58b4c6:	e9 ff 00 00 00       	jmp    58b5ca
  58b4cb:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  58b4d2:	e9 a3 00 00 00       	jmp    58b57a
  58b4d7:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  58b4da:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  58b4de:	48 63 d2             	movsxd rdx,edx
  58b4e1:	48 83 c2 14          	add    rdx,0x14
  58b4e5:	8b 44 90 04          	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  58b4e9:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  58b4ec:	7e 1b                	jle    58b509
  58b4ee:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  58b4f1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  58b4f5:	48 63 d2             	movsxd rdx,edx
  58b4f8:	48 83 c2 14          	add    rdx,0x14
  58b4fc:	8b 44 90 04          	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  58b500:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  58b503:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  58b506:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  58b509:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  58b50c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  58b510:	48 63 d2             	movsxd rdx,edx
  58b513:	48 83 c2 14          	add    rdx,0x14
  58b517:	8b 5c 90 04          	mov    ebx,DWORD PTR [rax+rdx*4+0x4]
  58b51b:	e8 c8 09 ec ff       	call   44bee8
  58b520:	89 c2                	mov    edx,eax
  58b522:	c1 fa 1f             	sar    edx,0x1f
  58b525:	f7 7d dc             	idiv   DWORD PTR [rbp-0x24]
  58b528:	89 d0                	mov    eax,edx
  58b52a:	39 c3                	cmp    ebx,eax
  58b52c:	0f 9f c0             	setg   al
  58b52f:	84 c0                	test   al,al
  58b531:	74 43                	je     58b576
  58b533:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  58b538:	74 18                	je     58b552
  58b53a:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  58b53d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  58b541:	48 63 d2             	movsxd rdx,edx
  58b544:	48 83 c2 0c          	add    rdx,0xc
  58b548:	8b 54 90 04          	mov    edx,DWORD PTR [rax+rdx*4+0x4]
  58b54c:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  58b550:	89 10                	mov    DWORD PTR [rax],edx
  58b552:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  58b557:	74 18                	je     58b571
  58b559:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  58b55c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  58b560:	48 63 d2             	movsxd rdx,edx
  58b563:	48 83 c2 10          	add    rdx,0x10
  58b567:	8b 54 90 04          	mov    edx,DWORD PTR [rax+rdx*4+0x4]
  58b56b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  58b56f:	89 10                	mov    DWORD PTR [rax],edx
  58b571:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  58b574:	eb 54                	jmp    58b5ca
  58b576:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  58b57a:	83 7d ec 03          	cmp    DWORD PTR [rbp-0x14],0x3
  58b57e:	0f 9e c0             	setle  al
  58b581:	84 c0                	test   al,al
  58b583:	0f 85 4e ff ff ff    	jne    58b4d7
  58b589:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  58b58e:	74 18                	je     58b5a8
  58b590:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  58b593:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  58b597:	48 63 d2             	movsxd rdx,edx
  58b59a:	48 83 c2 0c          	add    rdx,0xc
  58b59e:	8b 54 90 04          	mov    edx,DWORD PTR [rax+rdx*4+0x4]
  58b5a2:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  58b5a6:	89 10                	mov    DWORD PTR [rax],edx
  58b5a8:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  58b5ad:	74 18                	je     58b5c7
  58b5af:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  58b5b2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  58b5b6:	48 63 d2             	movsxd rdx,edx
  58b5b9:	48 83 c2 10          	add    rdx,0x10
  58b5bd:	8b 54 90 04          	mov    edx,DWORD PTR [rax+rdx*4+0x4]
  58b5c1:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  58b5c5:	89 10                	mov    DWORD PTR [rax],edx
  58b5c7:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  58b5ca:	48 83 c4 48          	add    rsp,0x48
  58b5ce:	5b                   	pop    rbx
  58b5cf:	c9                   	leave
  58b5d0:	c3                   	ret
