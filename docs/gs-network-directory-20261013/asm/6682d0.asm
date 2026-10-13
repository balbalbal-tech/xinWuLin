
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006682d0:
  6682d0:	55                   	push   rbp
  6682d1:	48 89 e5             	mov    rbp,rsp
  6682d4:	53                   	push   rbx
  6682d5:	48 81 ec 88 00 00 00 	sub    rsp,0x88
  6682dc:	48 89 7d 88          	mov    QWORD PTR [rbp-0x78],rdi
  6682e0:	89 75 84             	mov    DWORD PTR [rbp-0x7c],esi
  6682e3:	48 89 95 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rdx
  6682ea:	89 8d 74 ff ff ff    	mov    DWORD PTR [rbp-0x8c],ecx
  6682f0:	48 8b 05 d1 61 82 01 	mov    rax,QWORD PTR [rip+0x18261d1]        # 1e8e4c8
  6682f7:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  6682fe:	8b 55 84             	mov    edx,DWORD PTR [rbp-0x7c]
  668301:	89 d6                	mov    esi,edx
  668303:	48 89 c7             	mov    rdi,rax
  668306:	e8 31 cc e6 ff       	call   4d4f3c
  66830b:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  66830f:	c7 45 b0 00 00 00 00 	mov    DWORD PTR [rbp-0x50],0x0
  668316:	c7 45 b4 00 00 00 00 	mov    DWORD PTR [rbp-0x4c],0x0
  66831d:	c7 45 b8 00 00 00 00 	mov    DWORD PTR [rbp-0x48],0x0
  668324:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  668328:	48 8b 90 cc 5c 00 00 	mov    rdx,QWORD PTR [rax+0x5ccc]
  66832f:	48 89 55 c0          	mov    QWORD PTR [rbp-0x40],rdx
  668333:	8b 80 d4 5c 00 00    	mov    eax,DWORD PTR [rax+0x5cd4]
  668339:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  66833c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  668340:	8b 80 cc 5c 00 00    	mov    eax,DWORD PTR [rax+0x5ccc]
  668346:	83 f8 01             	cmp    eax,0x1
  668349:	0f 85 0c 01 00 00    	jne    66845b
  66834f:	8b 5d c8             	mov    ebx,DWORD PTR [rbp-0x38]
  668352:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  668355:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  668358:	48 63 d0             	movsxd rdx,eax
  66835b:	48 89 d0             	mov    rax,rdx
  66835e:	48 01 c0             	add    rax,rax
  668361:	48 01 d0             	add    rax,rdx
  668364:	48 c1 e0 03          	shl    rax,0x3
  668368:	48 05 f0 03 00 00    	add    rax,0x3f0
  66836e:	48 03 45 d0          	add    rax,QWORD PTR [rbp-0x30]
  668372:	48 83 c0 08          	add    rax,0x8
  668376:	89 da                	mov    edx,ebx
  668378:	89 ce                	mov    esi,ecx
  66837a:	48 89 c7             	mov    rdi,rax
  66837d:	e8 98 bc 0d 00       	call   74401a
  668382:	85 c0                	test   eax,eax
  668384:	75 2b                	jne    6683b1
  668386:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  66838a:	8b 75 b8             	mov    esi,DWORD PTR [rbp-0x48]
  66838d:	48 8b 5d c0          	mov    rbx,QWORD PTR [rbp-0x40]
  668391:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  668394:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  668398:	41 89 f0             	mov    r8d,esi
  66839b:	48 89 de             	mov    rsi,rbx
  66839e:	48 89 c7             	mov    rdi,rax
  6683a1:	e8 c6 59 e7 ff       	call   4ddd6c
  6683a6:	85 c0                	test   eax,eax
  6683a8:	74 07                	je     6683b1
  6683aa:	b8 01 00 00 00       	mov    eax,0x1
  6683af:	eb 05                	jmp    6683b6
  6683b1:	b8 00 00 00 00       	mov    eax,0x0
  6683b6:	84 c0                	test   al,al
  6683b8:	74 1d                	je     6683d7
  6683ba:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6683be:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6683c2:	48 89 90 cc 5c 00 00 	mov    QWORD PTR [rax+0x5ccc],rdx
  6683c9:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  6683cc:	89 90 d4 5c 00 00    	mov    DWORD PTR [rax+0x5cd4],edx
  6683d2:	e9 df 01 00 00       	jmp    6685b6
  6683d7:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6683db:	48 8d 90 28 04 00 00 	lea    rdx,[rax+0x428]
  6683e2:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  6683e6:	48 89 c6             	mov    rsi,rax
  6683e9:	48 89 d7             	mov    rdi,rdx
  6683ec:	e8 01 c1 0d 00       	call   7444f2
  6683f1:	85 c0                	test   eax,eax
  6683f3:	0f 95 c0             	setne  al
  6683f6:	84 c0                	test   al,al
  6683f8:	0f 84 0c 06 00 00    	je     668a0a
  6683fe:	c7 45 c0 02 00 00 00 	mov    DWORD PTR [rbp-0x40],0x2
  668405:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  668408:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  66840b:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  66840e:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  668411:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  668415:	8b 75 b8             	mov    esi,DWORD PTR [rbp-0x48]
  668418:	48 8b 5d c0          	mov    rbx,QWORD PTR [rbp-0x40]
  66841c:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  66841f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  668423:	41 89 f0             	mov    r8d,esi
  668426:	48 89 de             	mov    rsi,rbx
  668429:	48 89 c7             	mov    rdi,rax
  66842c:	e8 3b 59 e7 ff       	call   4ddd6c
  668431:	85 c0                	test   eax,eax
  668433:	0f 95 c0             	setne  al
  668436:	84 c0                	test   al,al
  668438:	0f 84 cf 05 00 00    	je     668a0d
  66843e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  668442:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  668446:	48 89 90 cc 5c 00 00 	mov    QWORD PTR [rax+0x5ccc],rdx
  66844d:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  668450:	89 90 d4 5c 00 00    	mov    DWORD PTR [rax+0x5cd4],edx
  668456:	e9 5b 01 00 00       	jmp    6685b6
  66845b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66845f:	8b 80 cc 5c 00 00    	mov    eax,DWORD PTR [rax+0x5ccc]
  668465:	83 f8 02             	cmp    eax,0x2
  668468:	74 22                	je     66848c
  66846a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66846e:	8b 80 cc 5c 00 00    	mov    eax,DWORD PTR [rax+0x5ccc]
  668474:	83 f8 03             	cmp    eax,0x3
  668477:	74 13                	je     66848c
  668479:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66847d:	8b 80 cc 5c 00 00    	mov    eax,DWORD PTR [rax+0x5ccc]
  668483:	83 f8 07             	cmp    eax,0x7
  668486:	0f 85 2a 01 00 00    	jne    6685b6
  66848c:	8b 5d c8             	mov    ebx,DWORD PTR [rbp-0x38]
  66848f:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  668492:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  668495:	48 63 d0             	movsxd rdx,eax
  668498:	48 89 d0             	mov    rax,rdx
  66849b:	48 01 c0             	add    rax,rax
  66849e:	48 01 d0             	add    rax,rdx
  6684a1:	48 c1 e0 03          	shl    rax,0x3
  6684a5:	48 05 f0 03 00 00    	add    rax,0x3f0
  6684ab:	48 03 45 d0          	add    rax,QWORD PTR [rbp-0x30]
  6684af:	48 83 c0 08          	add    rax,0x8
  6684b3:	89 da                	mov    edx,ebx
  6684b5:	89 ce                	mov    esi,ecx
  6684b7:	48 89 c7             	mov    rdi,rax
  6684ba:	e8 5b bb 0d 00       	call   74401a
  6684bf:	85 c0                	test   eax,eax
  6684c1:	75 2b                	jne    6684ee
  6684c3:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  6684c7:	8b 75 b8             	mov    esi,DWORD PTR [rbp-0x48]
  6684ca:	48 8b 5d c0          	mov    rbx,QWORD PTR [rbp-0x40]
  6684ce:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  6684d1:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6684d5:	41 89 f0             	mov    r8d,esi
  6684d8:	48 89 de             	mov    rsi,rbx
  6684db:	48 89 c7             	mov    rdi,rax
  6684de:	e8 89 58 e7 ff       	call   4ddd6c
  6684e3:	85 c0                	test   eax,eax
  6684e5:	74 07                	je     6684ee
  6684e7:	b8 01 00 00 00       	mov    eax,0x1
  6684ec:	eb 05                	jmp    6684f3
  6684ee:	b8 00 00 00 00       	mov    eax,0x0
  6684f3:	84 c0                	test   al,al
  6684f5:	74 1d                	je     668514
  6684f7:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6684fb:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6684ff:	48 89 90 cc 5c 00 00 	mov    QWORD PTR [rax+0x5ccc],rdx
  668506:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  668509:	89 90 d4 5c 00 00    	mov    DWORD PTR [rax+0x5cd4],edx
  66850f:	e9 a2 00 00 00       	jmp    6685b6
  668514:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  668518:	8b 80 cc 5c 00 00    	mov    eax,DWORD PTR [rax+0x5ccc]
  66851e:	48 63 d0             	movsxd rdx,eax
  668521:	48 89 d0             	mov    rax,rdx
  668524:	48 01 c0             	add    rax,rax
  668527:	48 01 d0             	add    rax,rdx
  66852a:	48 c1 e0 03          	shl    rax,0x3
  66852e:	48 05 f0 03 00 00    	add    rax,0x3f0
  668534:	48 03 45 d0          	add    rax,QWORD PTR [rbp-0x30]
  668538:	48 8d 50 08          	lea    rdx,[rax+0x8]
  66853c:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  668540:	48 89 c6             	mov    rsi,rax
  668543:	48 89 d7             	mov    rdi,rdx
  668546:	e8 a7 bf 0d 00       	call   7444f2
  66854b:	85 c0                	test   eax,eax
  66854d:	0f 95 c0             	setne  al
  668550:	84 c0                	test   al,al
  668552:	0f 84 b8 04 00 00    	je     668a10
  668558:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66855c:	8b 80 cc 5c 00 00    	mov    eax,DWORD PTR [rax+0x5ccc]
  668562:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  668565:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  668568:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  66856b:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  66856e:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  668571:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  668575:	8b 75 b8             	mov    esi,DWORD PTR [rbp-0x48]
  668578:	48 8b 5d c0          	mov    rbx,QWORD PTR [rbp-0x40]
  66857c:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  66857f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  668583:	41 89 f0             	mov    r8d,esi
  668586:	48 89 de             	mov    rsi,rbx
  668589:	48 89 c7             	mov    rdi,rax
  66858c:	e8 db 57 e7 ff       	call   4ddd6c
  668591:	85 c0                	test   eax,eax
  668593:	0f 95 c0             	setne  al
  668596:	84 c0                	test   al,al
  668598:	0f 84 75 04 00 00    	je     668a13
  66859e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6685a2:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6685a6:	48 89 90 cc 5c 00 00 	mov    QWORD PTR [rax+0x5ccc],rdx
  6685ad:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  6685b0:	89 90 d4 5c 00 00    	mov    DWORD PTR [rax+0x5cd4],edx
  6685b6:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  6685bb:	0f 84 53 04 00 00    	je     668a14
  6685c1:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6685c8:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  6685cc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6685d0:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  6685d3:	83 e0 07             	and    eax,0x7
  6685d6:	88 45 e1             	mov    BYTE PTR [rbp-0x1f],al
  6685d9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6685dd:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  6685e0:	83 e0 18             	and    eax,0x18
  6685e3:	c1 f8 03             	sar    eax,0x3
  6685e6:	88 45 e0             	mov    BYTE PTR [rbp-0x20],al
  6685e9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6685ed:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  6685f0:	25 e0 00 00 00       	and    eax,0xe0
  6685f5:	c1 f8 05             	sar    eax,0x5
  6685f8:	88 45 e2             	mov    BYTE PTR [rbp-0x1e],al
  6685fb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6685ff:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  668602:	c1 f8 08             	sar    eax,0x8
  668605:	83 e0 3f             	and    eax,0x3f
  668608:	88 45 e3             	mov    BYTE PTR [rbp-0x1d],al
  66860b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66860f:	8b 40 05             	mov    eax,DWORD PTR [rax+0x5]
  668612:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  668615:	83 7d e4 ff          	cmp    DWORD PTR [rbp-0x1c],0xffffffff
  668619:	75 1d                	jne    668638
  66861b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66861f:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  668623:	48 89 90 cc 5c 00 00 	mov    QWORD PTR [rax+0x5ccc],rdx
  66862a:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  66862d:	89 90 d4 5c 00 00    	mov    DWORD PTR [rax+0x5cd4],edx
  668633:	e9 dc 03 00 00       	jmp    668a14
  668638:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  66863c:	74 7e                	je     6686bc
  66863e:	80 7d e2 04          	cmp    BYTE PTR [rbp-0x1e],0x4
  668642:	75 08                	jne    66864c
  668644:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  668647:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  66864a:	eb 1b                	jmp    668667
  66864c:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  66864f:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  668653:	48 81 c2 a8 03 00 00 	add    rdx,0x3a8
  66865a:	89 c6                	mov    esi,eax
  66865c:	48 89 d7             	mov    rdi,rdx
  66865f:	e8 b2 d7 0f 00       	call   765e16
  668664:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  668667:	0f be 7d e3          	movsx  edi,BYTE PTR [rbp-0x1d]
  66866b:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  66866e:	0f be 5d e2          	movsx  ebx,BYTE PTR [rbp-0x1e]
  668672:	48 8d 75 98          	lea    rsi,[rbp-0x68]
  668676:	48 8d 4d 9c          	lea    rcx,[rbp-0x64]
  66867a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66867e:	41 89 f9             	mov    r9d,edi
  668681:	49 89 f0             	mov    r8,rsi
  668684:	89 de                	mov    esi,ebx
  668686:	48 89 c7             	mov    rdi,rax
  668689:	e8 98 5b e7 ff       	call   4de226
  66868e:	85 c0                	test   eax,eax
  668690:	0f 95 c0             	setne  al
  668693:	84 c0                	test   al,al
  668695:	74 25                	je     6686bc
  668697:	8b 55 98             	mov    edx,DWORD PTR [rbp-0x68]
  66869a:	8b 5d 9c             	mov    ebx,DWORD PTR [rbp-0x64]
  66869d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6686a1:	41 b9 00 00 00 00    	mov    r9d,0x0
  6686a7:	41 b8 00 00 00 00    	mov    r8d,0x0
  6686ad:	b9 00 00 00 00       	mov    ecx,0x0
  6686b2:	89 de                	mov    esi,ebx
  6686b4:	48 89 c7             	mov    rdi,rax
  6686b7:	e8 52 5e e7 ff       	call   4de50e
  6686bc:	80 7d e2 00          	cmp    BYTE PTR [rbp-0x1e],0x0
  6686c0:	74 0a                	je     6686cc
  6686c2:	80 7d e2 04          	cmp    BYTE PTR [rbp-0x1e],0x4
  6686c6:	0f 85 73 02 00 00    	jne    66893f
  6686cc:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6686d0:	8b 80 cc 5c 00 00    	mov    eax,DWORD PTR [rax+0x5ccc]
  6686d6:	83 f8 04             	cmp    eax,0x4
  6686d9:	0f 85 3e 01 00 00    	jne    66881d
  6686df:	0f be 55 e0          	movsx  edx,BYTE PTR [rbp-0x20]
  6686e3:	0f be 45 e1          	movsx  eax,BYTE PTR [rbp-0x1f]
  6686e7:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  6686eb:	48 98                	cdqe
  6686ed:	48 63 ca             	movsxd rcx,edx
  6686f0:	48 89 c2             	mov    rdx,rax
  6686f3:	48 01 d2             	add    rdx,rdx
  6686f6:	48 01 c2             	add    rdx,rax
  6686f9:	48 8d 04 95 00 00 00 	lea    rax,[rdx*4+0x0]
  668700:	00 
  668701:	48 89 c2             	mov    rdx,rax
  668704:	48 89 c8             	mov    rax,rcx
  668707:	48 01 c0             	add    rax,rax
  66870a:	48 01 c8             	add    rax,rcx
  66870d:	48 c1 e0 05          	shl    rax,0x5
  668711:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  668715:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  668719:	48 05 40 5b 00 00    	add    rax,0x5b40
  66871f:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  668722:	85 c0                	test   eax,eax
  668724:	0f 84 92 00 00 00    	je     6687bc
  66872a:	c7 45 b0 04 00 00 00 	mov    DWORD PTR [rbp-0x50],0x4
  668731:	0f be 55 e0          	movsx  edx,BYTE PTR [rbp-0x20]
  668735:	0f be 45 e1          	movsx  eax,BYTE PTR [rbp-0x1f]
  668739:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  66873d:	48 98                	cdqe
  66873f:	48 63 ca             	movsxd rcx,edx
  668742:	48 89 c2             	mov    rdx,rax
  668745:	48 01 d2             	add    rdx,rdx
  668748:	48 01 c2             	add    rdx,rax
  66874b:	48 8d 04 95 00 00 00 	lea    rax,[rdx*4+0x0]
  668752:	00 
  668753:	48 89 c2             	mov    rdx,rax
  668756:	48 89 c8             	mov    rax,rcx
  668759:	48 01 c0             	add    rax,rax
  66875c:	48 01 c8             	add    rax,rcx
  66875f:	48 c1 e0 05          	shl    rax,0x5
  668763:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  668767:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  66876b:	48 05 40 5b 00 00    	add    rax,0x5b40
  668771:	8b 00                	mov    eax,DWORD PTR [rax]
  668773:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  668776:	0f be 55 e0          	movsx  edx,BYTE PTR [rbp-0x20]
  66877a:	0f be 45 e1          	movsx  eax,BYTE PTR [rbp-0x1f]
  66877e:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  668782:	48 98                	cdqe
  668784:	48 63 ca             	movsxd rcx,edx
  668787:	48 89 c2             	mov    rdx,rax
  66878a:	48 01 d2             	add    rdx,rdx
  66878d:	48 01 c2             	add    rdx,rax
  668790:	48 8d 04 95 00 00 00 	lea    rax,[rdx*4+0x0]
  668797:	00 
  668798:	48 89 c2             	mov    rdx,rax
  66879b:	48 89 c8             	mov    rax,rcx
  66879e:	48 01 c0             	add    rax,rax
  6687a1:	48 01 c8             	add    rax,rcx
  6687a4:	48 c1 e0 05          	shl    rax,0x5
  6687a8:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6687ac:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6687b0:	48 05 40 5b 00 00    	add    rax,0x5b40
  6687b6:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  6687b9:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  6687bc:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6687c0:	8b 80 d4 5c 00 00    	mov    eax,DWORD PTR [rax+0x5cd4]
  6687c6:	85 c0                	test   eax,eax
  6687c8:	7e 36                	jle    668800
  6687ca:	0f be 7d e3          	movsx  edi,BYTE PTR [rbp-0x1d]
  6687ce:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6687d2:	8b b0 d0 5c 00 00    	mov    esi,DWORD PTR [rax+0x5cd0]
  6687d8:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6687dc:	8b 80 d4 5c 00 00    	mov    eax,DWORD PTR [rax+0x5cd4]
  6687e2:	89 c1                	mov    ecx,eax
  6687e4:	0f be 55 e1          	movsx  edx,BYTE PTR [rbp-0x1f]
  6687e8:	0f be 5d e0          	movsx  ebx,BYTE PTR [rbp-0x20]
  6687ec:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6687f0:	41 89 f9             	mov    r9d,edi
  6687f3:	41 89 f0             	mov    r8d,esi
  6687f6:	89 de                	mov    esi,ebx
  6687f8:	48 89 c7             	mov    rdi,rax
  6687fb:	e8 0e 5d e7 ff       	call   4de50e
  668800:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  668804:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  668808:	48 89 90 cc 5c 00 00 	mov    QWORD PTR [rax+0x5ccc],rdx
  66880f:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  668812:	89 90 d4 5c 00 00    	mov    DWORD PTR [rax+0x5cd4],edx
  668818:	e9 f7 01 00 00       	jmp    668a14
  66881d:	0f be 55 e0          	movsx  edx,BYTE PTR [rbp-0x20]
  668821:	0f be 45 e1          	movsx  eax,BYTE PTR [rbp-0x1f]
  668825:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  668829:	48 98                	cdqe
  66882b:	48 63 ca             	movsxd rcx,edx
  66882e:	48 89 c2             	mov    rdx,rax
  668831:	48 01 d2             	add    rdx,rdx
  668834:	48 01 c2             	add    rdx,rax
  668837:	48 8d 04 95 00 00 00 	lea    rax,[rdx*4+0x0]
  66883e:	00 
  66883f:	48 89 c2             	mov    rdx,rax
  668842:	48 89 c8             	mov    rax,rcx
  668845:	48 01 c0             	add    rax,rax
  668848:	48 01 c8             	add    rax,rcx
  66884b:	48 c1 e0 05          	shl    rax,0x5
  66884f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  668853:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  668857:	48 05 40 5b 00 00    	add    rax,0x5b40
  66885d:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  668860:	85 c0                	test   eax,eax
  668862:	0f 84 ab 00 00 00    	je     668913
  668868:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66886c:	c7 80 cc 5c 00 00 04 	mov    DWORD PTR [rax+0x5ccc],0x4
  668873:	00 00 00 
  668876:	0f be 55 e0          	movsx  edx,BYTE PTR [rbp-0x20]
  66887a:	0f be 45 e1          	movsx  eax,BYTE PTR [rbp-0x1f]
  66887e:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  668882:	48 98                	cdqe
  668884:	48 63 ca             	movsxd rcx,edx
  668887:	48 89 c2             	mov    rdx,rax
  66888a:	48 01 d2             	add    rdx,rdx
  66888d:	48 01 c2             	add    rdx,rax
  668890:	48 8d 04 95 00 00 00 	lea    rax,[rdx*4+0x0]
  668897:	00 
  668898:	48 89 c2             	mov    rdx,rax
  66889b:	48 89 c8             	mov    rax,rcx
  66889e:	48 01 c0             	add    rax,rax
  6688a1:	48 01 c8             	add    rax,rcx
  6688a4:	48 c1 e0 05          	shl    rax,0x5
  6688a8:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6688ac:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6688b0:	48 05 40 5b 00 00    	add    rax,0x5b40
  6688b6:	8b 00                	mov    eax,DWORD PTR [rax]
  6688b8:	89 c2                	mov    edx,eax
  6688ba:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6688be:	89 90 d0 5c 00 00    	mov    DWORD PTR [rax+0x5cd0],edx
  6688c4:	0f be 55 e0          	movsx  edx,BYTE PTR [rbp-0x20]
  6688c8:	0f be 45 e1          	movsx  eax,BYTE PTR [rbp-0x1f]
  6688cc:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  6688d0:	48 98                	cdqe
  6688d2:	48 63 ca             	movsxd rcx,edx
  6688d5:	48 89 c2             	mov    rdx,rax
  6688d8:	48 01 d2             	add    rdx,rdx
  6688db:	48 01 c2             	add    rdx,rax
  6688de:	48 8d 04 95 00 00 00 	lea    rax,[rdx*4+0x0]
  6688e5:	00 
  6688e6:	48 89 c2             	mov    rdx,rax
  6688e9:	48 89 c8             	mov    rax,rcx
  6688ec:	48 01 c0             	add    rax,rax
  6688ef:	48 01 c8             	add    rax,rcx
  6688f2:	48 c1 e0 05          	shl    rax,0x5
  6688f6:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6688fa:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6688fe:	48 05 40 5b 00 00    	add    rax,0x5b40
  668904:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  668907:	89 c2                	mov    edx,eax
  668909:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66890d:	89 90 d4 5c 00 00    	mov    DWORD PTR [rax+0x5cd4],edx
  668913:	0f be 7d e3          	movsx  edi,BYTE PTR [rbp-0x1d]
  668917:	0f be 75 e2          	movsx  esi,BYTE PTR [rbp-0x1e]
  66891b:	0f be 55 e1          	movsx  edx,BYTE PTR [rbp-0x1f]
  66891f:	0f be 5d e0          	movsx  ebx,BYTE PTR [rbp-0x20]
  668923:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  668926:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66892a:	41 89 f9             	mov    r9d,edi
  66892d:	41 89 f0             	mov    r8d,esi
  668930:	89 de                	mov    esi,ebx
  668932:	48 89 c7             	mov    rdi,rax
  668935:	e8 d4 5b e7 ff       	call   4de50e
  66893a:	e9 d5 00 00 00       	jmp    668a14
  66893f:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  668942:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  668946:	48 81 c2 a8 03 00 00 	add    rdx,0x3a8
  66894d:	89 c6                	mov    esi,eax
  66894f:	48 89 d7             	mov    rdi,rdx
  668952:	e8 bf d4 0f 00       	call   765e16
  668957:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  66895a:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  66895e:	0f 8e b0 00 00 00    	jle    668a14
  668964:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  668967:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  66896b:	48 63 d0             	movsxd rdx,eax
  66896e:	48 89 d0             	mov    rax,rdx
  668971:	48 c1 e0 02          	shl    rax,0x2
  668975:	48 01 d0             	add    rax,rdx
  668978:	48 c1 e0 02          	shl    rax,0x2
  66897c:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  668980:	48 05 40 06 00 00    	add    rax,0x640
  668986:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  668989:	83 f8 01             	cmp    eax,0x1
  66898c:	74 2a                	je     6689b8
  66898e:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  668991:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  668995:	48 63 d0             	movsxd rdx,eax
  668998:	48 89 d0             	mov    rax,rdx
  66899b:	48 c1 e0 02          	shl    rax,0x2
  66899f:	48 01 d0             	add    rax,rdx
  6689a2:	48 c1 e0 02          	shl    rax,0x2
  6689a6:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6689aa:	48 05 40 06 00 00    	add    rax,0x640
  6689b0:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  6689b3:	83 f8 02             	cmp    eax,0x2
  6689b6:	75 5c                	jne    668a14
  6689b8:	0f be 75 e2          	movsx  esi,BYTE PTR [rbp-0x1e]
  6689bc:	0f be 55 e1          	movsx  edx,BYTE PTR [rbp-0x1f]
  6689c0:	0f be 5d e0          	movsx  ebx,BYTE PTR [rbp-0x20]
  6689c4:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  6689c7:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6689cb:	41 b9 00 00 00 00    	mov    r9d,0x0
  6689d1:	41 89 f0             	mov    r8d,esi
  6689d4:	89 de                	mov    esi,ebx
  6689d6:	48 89 c7             	mov    rdi,rax
  6689d9:	e8 30 5b e7 ff       	call   4de50e
  6689de:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6689e2:	c7 80 cc 5c 00 00 00 	mov    DWORD PTR [rax+0x5ccc],0x0
  6689e9:	00 00 00 
  6689ec:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6689f0:	c7 80 d0 5c 00 00 00 	mov    DWORD PTR [rax+0x5cd0],0x0
  6689f7:	00 00 00 
  6689fa:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6689fe:	c7 80 d4 5c 00 00 00 	mov    DWORD PTR [rax+0x5cd4],0x0
  668a05:	00 00 00 
  668a08:	eb 0a                	jmp    668a14
  668a0a:	90                   	nop
  668a0b:	eb 07                	jmp    668a14
  668a0d:	90                   	nop
  668a0e:	eb 04                	jmp    668a14
  668a10:	90                   	nop
  668a11:	eb 01                	jmp    668a14
  668a13:	90                   	nop
  668a14:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  668a18:	48 89 c7             	mov    rdi,rax
  668a1b:	e8 b6 5a e7 ff       	call   4de4d6
  668a20:	48 81 c4 88 00 00 00 	add    rsp,0x88
  668a27:	5b                   	pop    rbx
  668a28:	c9                   	leave
  668a29:	c3                   	ret
