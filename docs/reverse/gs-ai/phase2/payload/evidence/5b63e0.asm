
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005b63e0:
  5b63e0:	55                   	push   rbp
  5b63e1:	48 89 e5             	mov    rbp,rsp
  5b63e4:	53                   	push   rbx
  5b63e5:	48 81 ec 88 00 00 00 	sub    rsp,0x88
  5b63ec:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  5b63f0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b63f4:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5b63fa:	83 f8 12             	cmp    eax,0x12
  5b63fd:	74 2d                	je     5b642c
  5b63ff:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6403:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5b6409:	83 f8 18             	cmp    eax,0x18
  5b640c:	74 1e                	je     5b642c
  5b640e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6412:	48 05 4c 14 00 00    	add    rax,0x144c
  5b6418:	48 89 c7             	mov    rdi,rax
  5b641b:	e8 ba 0a 02 00       	call   5d6eda
  5b6420:	83 f8 01             	cmp    eax,0x1
  5b6423:	7e 07                	jle    5b642c
  5b6425:	b8 01 00 00 00       	mov    eax,0x1
  5b642a:	eb 05                	jmp    5b6431
  5b642c:	b8 00 00 00 00       	mov    eax,0x0
  5b6431:	84 c0                	test   al,al
  5b6433:	74 0a                	je     5b643f
  5b6435:	b8 00 00 00 00       	mov    eax,0x0
  5b643a:	e9 97 05 00 00       	jmp    5b69d6
  5b643f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6443:	be 1b 00 00 00       	mov    esi,0x1b
  5b6448:	48 89 c7             	mov    rdi,rax
  5b644b:	e8 b6 e4 f1 ff       	call   4d4906
  5b6450:	85 c0                	test   eax,eax
  5b6452:	74 1c                	je     5b6470
  5b6454:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6458:	be 01 00 00 00       	mov    esi,0x1
  5b645d:	48 89 c7             	mov    rdi,rax
  5b6460:	e8 9f 8e 01 00       	call   5cf304
  5b6465:	85 c0                	test   eax,eax
  5b6467:	75 07                	jne    5b6470
  5b6469:	b8 01 00 00 00       	mov    eax,0x1
  5b646e:	eb 05                	jmp    5b6475
  5b6470:	b8 00 00 00 00       	mov    eax,0x0
  5b6475:	84 c0                	test   al,al
  5b6477:	74 0a                	je     5b6483
  5b6479:	b8 00 00 00 00       	mov    eax,0x0
  5b647e:	e9 53 05 00 00       	jmp    5b69d6
  5b6483:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6487:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5b648d:	83 f8 07             	cmp    eax,0x7
  5b6490:	0f 85 44 01 00 00    	jne    5b65da
  5b6496:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b649a:	48 89 c7             	mov    rdi,rax
  5b649d:	e8 56 10 02 00       	call   5d74f8
  5b64a2:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5b64a6:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5b64ab:	75 0a                	jne    5b64b7
  5b64ad:	b8 00 00 00 00       	mov    eax,0x0
  5b64b2:	e9 1f 05 00 00       	jmp    5b69d6
  5b64b7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5b64bb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b64be:	48 83 c0 10          	add    rax,0x10
  5b64c2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b64c5:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5b64c9:	be 09 00 00 00       	mov    esi,0x9
  5b64ce:	48 89 d7             	mov    rdi,rdx
  5b64d1:	ff d0                	call   rax
  5b64d3:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  5b64d6:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5b64da:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b64dd:	48 83 c0 10          	add    rax,0x10
  5b64e1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b64e4:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5b64e8:	be 04 00 00 00       	mov    esi,0x4
  5b64ed:	48 89 d7             	mov    rdi,rdx
  5b64f0:	ff d0                	call   rax
  5b64f2:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5b64f5:	83 7d cc 14          	cmp    DWORD PTR [rbp-0x34],0x14
  5b64f9:	75 2e                	jne    5b6529
  5b64fb:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5b64ff:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b6502:	48 83 c0 18          	add    rax,0x18
  5b6506:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b6509:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5b650d:	0f b6 92 8a 13 00 00 	movzx  edx,BYTE PTR [rdx+0x138a]
  5b6514:	0f be d2             	movsx  edx,dl
  5b6517:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  5b651b:	be 42 00 00 00       	mov    esi,0x42
  5b6520:	48 89 cf             	mov    rdi,rcx
  5b6523:	ff d0                	call   rax
  5b6525:	85 c0                	test   eax,eax
  5b6527:	78 10                	js     5b6539
  5b6529:	83 7d cc 17          	cmp    DWORD PTR [rbp-0x34],0x17
  5b652d:	74 0a                	je     5b6539
  5b652f:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  5b6532:	83 e0 04             	and    eax,0x4
  5b6535:	85 c0                	test   eax,eax
  5b6537:	74 07                	je     5b6540
  5b6539:	b8 01 00 00 00       	mov    eax,0x1
  5b653e:	eb 05                	jmp    5b6545
  5b6540:	b8 00 00 00 00       	mov    eax,0x0
  5b6545:	84 c0                	test   al,al
  5b6547:	0f 84 83 00 00 00    	je     5b65d0
  5b654d:	c7 45 b0 00 00 00 00 	mov    DWORD PTR [rbp-0x50],0x0
  5b6554:	c7 45 ac 00 00 00 00 	mov    DWORD PTR [rbp-0x54],0x0
  5b655b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b655f:	48 8d 55 ac          	lea    rdx,[rbp-0x54]
  5b6563:	48 8d 4d b0          	lea    rcx,[rbp-0x50]
  5b6567:	48 89 ce             	mov    rsi,rcx
  5b656a:	48 89 c7             	mov    rdi,rax
  5b656d:	e8 18 97 04 00       	call   5ffc8a
  5b6572:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6576:	8b 88 f8 12 00 00    	mov    ecx,DWORD PTR [rax+0x12f8]
  5b657c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6580:	8b 90 f4 12 00 00    	mov    edx,DWORD PTR [rax+0x12f4]
  5b6586:	8b 5d ac             	mov    ebx,DWORD PTR [rbp-0x54]
  5b6589:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  5b658c:	89 de                	mov    esi,ebx
  5b658e:	89 c7                	mov    edi,eax
  5b6590:	e8 ec 07 f6 ff       	call   516d81
  5b6595:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5b6598:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  5b659b:	be 40 00 00 00       	mov    esi,0x40
  5b65a0:	89 c7                	mov    edi,eax
  5b65a2:	e8 34 09 f6 ff       	call   516edb
  5b65a7:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  5b65aa:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b65ae:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5b65b1:	89 d6                	mov    esi,edx
  5b65b3:	48 89 c7             	mov    rdi,rax
  5b65b6:	e8 f3 9f 04 00       	call   6005ae
  5b65bb:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b65bf:	c6 80 58 01 00 00 01 	mov    BYTE PTR [rax+0x158],0x1
  5b65c6:	b8 01 00 00 00       	mov    eax,0x1
  5b65cb:	e9 06 04 00 00       	jmp    5b69d6
  5b65d0:	b8 00 00 00 00       	mov    eax,0x0
  5b65d5:	e9 fc 03 00 00       	jmp    5b69d6
  5b65da:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b65de:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b65e4:	be 77 01 00 00       	mov    esi,0x177
  5b65e9:	48 89 c7             	mov    rdi,rax
  5b65ec:	e8 49 e2 f1 ff       	call   4d483a
  5b65f1:	85 c0                	test   eax,eax
  5b65f3:	7e 4f                	jle    5b6644
  5b65f5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b65f9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b65ff:	be 7a 01 00 00       	mov    esi,0x17a
  5b6604:	48 89 c7             	mov    rdi,rax
  5b6607:	e8 2e e2 f1 ff       	call   4d483a
  5b660c:	85 c0                	test   eax,eax
  5b660e:	7e 34                	jle    5b6644
  5b6610:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6614:	8b 80 20 13 00 00    	mov    eax,DWORD PTR [rax+0x1320]
  5b661a:	83 f8 02             	cmp    eax,0x2
  5b661d:	75 25                	jne    5b6644
  5b661f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6623:	48 89 c7             	mov    rdi,rax
  5b6626:	e8 c3 38 f0 ff       	call   4b9eee
  5b662b:	85 c0                	test   eax,eax
  5b662d:	74 1c                	je     5b664b
  5b662f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6633:	be 00 00 00 02       	mov    esi,0x2000000
  5b6638:	48 89 c7             	mov    rdi,rax
  5b663b:	e8 a2 e2 f1 ff       	call   4d48e2
  5b6640:	85 c0                	test   eax,eax
  5b6642:	75 07                	jne    5b664b
  5b6644:	b8 01 00 00 00       	mov    eax,0x1
  5b6649:	eb 05                	jmp    5b6650
  5b664b:	b8 00 00 00 00       	mov    eax,0x0
  5b6650:	84 c0                	test   al,al
  5b6652:	74 0e                	je     5b6662
  5b6654:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6658:	c7 80 cc 18 00 00 00 	mov    DWORD PTR [rax+0x18cc],0x0
  5b665f:	00 00 00 
  5b6662:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6666:	0f b7 80 cc 14 00 00 	movzx  eax,WORD PTR [rax+0x14cc]
  5b666d:	66 83 f8 64          	cmp    ax,0x64
  5b6671:	7e 18                	jle    5b668b
  5b6673:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6677:	ba 00 00 00 00       	mov    edx,0x0
  5b667c:	be 00 00 00 02       	mov    esi,0x2000000
  5b6681:	48 89 c7             	mov    rdi,rax
  5b6684:	e8 0f 2d ff ff       	call   5a9398
  5b6689:	eb 24                	jmp    5b66af
  5b668b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b668f:	be 00 01 00 00       	mov    esi,0x100
  5b6694:	48 89 c7             	mov    rdi,rax
  5b6697:	e8 46 e2 f1 ff       	call   4d48e2
  5b669c:	89 c2                	mov    edx,eax
  5b669e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b66a2:	be 00 00 00 02       	mov    esi,0x2000000
  5b66a7:	48 89 c7             	mov    rdi,rax
  5b66aa:	e8 e9 2c ff ff       	call   5a9398
  5b66af:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b66b3:	be 00 01 00 00       	mov    esi,0x100
  5b66b8:	48 89 c7             	mov    rdi,rax
  5b66bb:	e8 22 e2 f1 ff       	call   4d48e2
  5b66c0:	85 c0                	test   eax,eax
  5b66c2:	75 1b                	jne    5b66df
  5b66c4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b66c8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b66ce:	be 99 00 00 00       	mov    esi,0x99
  5b66d3:	48 89 c7             	mov    rdi,rax
  5b66d6:	e8 5f e1 f1 ff       	call   4d483a
  5b66db:	85 c0                	test   eax,eax
  5b66dd:	7e 30                	jle    5b670f
  5b66df:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b66e3:	be 00 01 00 00       	mov    esi,0x100
  5b66e8:	48 89 c7             	mov    rdi,rax
  5b66eb:	e8 f2 e1 f1 ff       	call   4d48e2
  5b66f0:	85 c0                	test   eax,eax
  5b66f2:	74 22                	je     5b6716
  5b66f4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b66f8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b66fe:	be 9a 00 00 00       	mov    esi,0x9a
  5b6703:	48 89 c7             	mov    rdi,rax
  5b6706:	e8 2f e1 f1 ff       	call   4d483a
  5b670b:	85 c0                	test   eax,eax
  5b670d:	7f 07                	jg     5b6716
  5b670f:	b8 01 00 00 00       	mov    eax,0x1
  5b6714:	eb 05                	jmp    5b671b
  5b6716:	b8 00 00 00 00       	mov    eax,0x0
  5b671b:	84 c0                	test   al,al
  5b671d:	74 0a                	je     5b6729
  5b671f:	b8 00 00 00 00       	mov    eax,0x0
  5b6724:	e9 ad 02 00 00       	jmp    5b69d6
  5b6729:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b672d:	48 89 c7             	mov    rdi,rax
  5b6730:	e8 b9 37 f0 ff       	call   4b9eee
  5b6735:	85 c0                	test   eax,eax
  5b6737:	74 25                	je     5b675e
  5b6739:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b673d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b6743:	be c1 00 00 00       	mov    esi,0xc1
  5b6748:	48 89 c7             	mov    rdi,rax
  5b674b:	e8 ea e0 f1 ff       	call   4d483a
  5b6750:	83 e0 08             	and    eax,0x8
  5b6753:	85 c0                	test   eax,eax
  5b6755:	75 07                	jne    5b675e
  5b6757:	b8 01 00 00 00       	mov    eax,0x1
  5b675c:	eb 05                	jmp    5b6763
  5b675e:	b8 00 00 00 00       	mov    eax,0x0
  5b6763:	84 c0                	test   al,al
  5b6765:	0f 84 72 01 00 00    	je     5b68dd
  5b676b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b676f:	c7 80 fc 0e 00 00 00 	mov    DWORD PTR [rax+0xefc],0x0
  5b6776:	00 00 00 
  5b6779:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b677d:	48 89 c7             	mov    rdi,rax
  5b6780:	e8 0f 94 04 00       	call   5ffb94
  5b6785:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5b6789:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b678d:	0f b6 80 2c 5b 00 00 	movzx  eax,BYTE PTR [rax+0x5b2c]
  5b6794:	3c ff                	cmp    al,0xff
  5b6796:	74 30                	je     5b67c8
  5b6798:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b679c:	0f b6 80 2c 5b 00 00 	movzx  eax,BYTE PTR [rax+0x5b2c]
  5b67a3:	3c 03                	cmp    al,0x3
  5b67a5:	7f 21                	jg     5b67c8
  5b67a7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b67ab:	8b 98 24 5b 00 00    	mov    ebx,DWORD PTR [rax+0x5b24]
  5b67b1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b67b5:	48 89 c7             	mov    rdi,rax
  5b67b8:	e8 0d 37 f0 ff       	call   4b9eca
  5b67bd:	39 c3                	cmp    ebx,eax
  5b67bf:	75 07                	jne    5b67c8
  5b67c1:	b8 01 00 00 00       	mov    eax,0x1
  5b67c6:	eb 05                	jmp    5b67cd
  5b67c8:	b8 00 00 00 00       	mov    eax,0x0
  5b67cd:	84 c0                	test   al,al
  5b67cf:	0f 84 08 01 00 00    	je     5b68dd
  5b67d5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b67d9:	8b 88 20 5b 00 00    	mov    ecx,DWORD PTR [rax+0x5b20]
  5b67df:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b67e3:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5b67e6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b67ea:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5b67ed:	89 c6                	mov    esi,eax
  5b67ef:	48 8b 05 f2 61 8d 01 	mov    rax,QWORD PTR [rip+0x18d61f2]        # 1e8c9e8
  5b67f6:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5b67fd:	e8 08 ac 08 00       	call   64140a
  5b6802:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  5b6805:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  5b6809:	0f 8e ce 00 00 00    	jle    5b68dd
  5b680f:	48 8b 05 b2 7c 8d 01 	mov    rax,QWORD PTR [rip+0x18d7cb2]        # 1e8e4c8
  5b6816:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b681d:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  5b6820:	89 d6                	mov    esi,edx
  5b6822:	48 89 c7             	mov    rdi,rax
  5b6825:	e8 04 4c f0 ff       	call   4bb42e
  5b682a:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5b682e:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5b6833:	0f 84 92 00 00 00    	je     5b68cb
  5b6839:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b683d:	be 00 00 00 02       	mov    esi,0x2000000
  5b6842:	48 89 c7             	mov    rdi,rax
  5b6845:	e8 98 e0 f1 ff       	call   4d48e2
  5b684a:	85 c0                	test   eax,eax
  5b684c:	74 07                	je     5b6855
  5b684e:	b8 9a 00 00 00       	mov    eax,0x9a
  5b6853:	eb 05                	jmp    5b685a
  5b6855:	b8 99 00 00 00       	mov    eax,0x99
  5b685a:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5b685e:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5b6865:	89 c6                	mov    esi,eax
  5b6867:	48 89 d7             	mov    rdi,rdx
  5b686a:	e8 cb df f1 ff       	call   4d483a
  5b686f:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5b6872:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5b6875:	89 c2                	mov    edx,eax
  5b6877:	c1 e2 10             	shl    edx,0x10
  5b687a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b687e:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  5b6881:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  5b6884:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6888:	8b 88 f8 12 00 00    	mov    ecx,DWORD PTR [rax+0x12f8]
  5b688e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6892:	8b 90 f4 12 00 00    	mov    edx,DWORD PTR [rax+0x12f4]
  5b6898:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5b689c:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5b68a3:	00 
  5b68a4:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5b68ab:	00 
  5b68ac:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b68b3:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b68b9:	41 89 d8             	mov    r8d,ebx
  5b68bc:	be 02 00 00 00       	mov    esi,0x2
  5b68c1:	48 89 c7             	mov    rdi,rax
  5b68c4:	e8 89 61 ff ff       	call   5aca52
  5b68c9:	eb 12                	jmp    5b68dd
  5b68cb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b68cf:	48 05 20 5b 00 00    	add    rax,0x5b20
  5b68d5:	48 89 c7             	mov    rdi,rax
  5b68d8:	e8 d7 a4 f5 ff       	call   510db4
  5b68dd:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b68e1:	48 8d 4d b8          	lea    rcx,[rbp-0x48]
  5b68e5:	48 8d 55 bc          	lea    rdx,[rbp-0x44]
  5b68e9:	49 89 c8             	mov    r8,rcx
  5b68ec:	48 89 d1             	mov    rcx,rdx
  5b68ef:	ba 00 00 00 00       	mov    edx,0x0
  5b68f4:	be 00 00 00 00       	mov    esi,0x0
  5b68f9:	48 89 c7             	mov    rdi,rax
  5b68fc:	e8 11 94 04 00       	call   5ffd12
  5b6901:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  5b6904:	89 c2                	mov    edx,eax
  5b6906:	c1 e2 0a             	shl    edx,0xa
  5b6909:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b690d:	8b 80 8c 00 00 00    	mov    eax,DWORD PTR [rax+0x8c]
  5b6913:	8d 04 02             	lea    eax,[rdx+rax*1]
  5b6916:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  5b6919:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  5b691c:	89 c2                	mov    edx,eax
  5b691e:	c1 e2 0a             	shl    edx,0xa
  5b6921:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6925:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  5b692b:	8d 04 02             	lea    eax,[rdx+rax*1]
  5b692e:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  5b6931:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6935:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  5b693c:	0f be c0             	movsx  eax,al
  5b693f:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  5b6942:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6946:	44 8b 80 f8 12 00 00 	mov    r8d,DWORD PTR [rax+0x12f8]
  5b694d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6951:	8b b0 f4 12 00 00    	mov    esi,DWORD PTR [rax+0x12f4]
  5b6957:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b695b:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  5b6962:	0f be c8             	movsx  ecx,al
  5b6965:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  5b6968:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  5b696b:	48 8b 5d 98          	mov    rbx,QWORD PTR [rbp-0x68]
  5b696f:	48 8d bb 18 01 00 00 	lea    rdi,[rbx+0x118]
  5b6976:	48 8d 5d b4          	lea    rbx,[rbp-0x4c]
  5b697a:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  5b697f:	c7 04 24 0a 00 00 00 	mov    DWORD PTR [rsp],0xa
  5b6986:	45 89 c1             	mov    r9d,r8d
  5b6989:	41 89 f0             	mov    r8d,esi
  5b698c:	89 c6                	mov    esi,eax
  5b698e:	e8 11 35 03 00       	call   5e9ea4
  5b6993:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  5b6996:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b699a:	89 d6                	mov    esi,edx
  5b699c:	48 89 c7             	mov    rdi,rax
  5b699f:	e8 0a 9c 04 00       	call   6005ae
  5b69a4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b69a8:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5b69ae:	83 f8 01             	cmp    eax,0x1
  5b69b1:	75 0d                	jne    5b69c0
  5b69b3:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b69b7:	c6 80 58 01 00 00 01 	mov    BYTE PTR [rax+0x158],0x1
  5b69be:	eb 11                	jmp    5b69d1
  5b69c0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b69c4:	be 01 00 00 00       	mov    esi,0x1
  5b69c9:	48 89 c7             	mov    rdi,rax
  5b69cc:	e8 f5 44 ff ff       	call   5aaec6
  5b69d1:	b8 01 00 00 00       	mov    eax,0x1
  5b69d6:	48 81 c4 88 00 00 00 	add    rsp,0x88
  5b69dd:	5b                   	pop    rbx
  5b69de:	c9                   	leave
  5b69df:	c3                   	ret
