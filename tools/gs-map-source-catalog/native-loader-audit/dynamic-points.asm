
<STATIC_INPUT_ROOT>/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006dc41e:
  6dc41e:	55                   	push   rbp
  6dc41f:	48 89 e5             	mov    rbp,rsp
  6dc422:	53                   	push   rbx
  6dc423:	48 83 ec 38          	sub    rsp,0x38
  6dc427:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6dc42b:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  6dc42f:	89 55 cc             	mov    DWORD PTR [rbp-0x34],edx
  6dc432:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  6dc437:	74 06                	je     6dc43f
  6dc439:	83 7d cc ff          	cmp    DWORD PTR [rbp-0x34],0xffffffff
  6dc43d:	75 0a                	jne    6dc449
  6dc43f:	b8 00 00 00 00       	mov    eax,0x0
  6dc444:	e9 f1 01 00 00       	jmp    6dc63a
  6dc449:	c7 45 e8 ff ff ff ff 	mov    DWORD PTR [rbp-0x18],0xffffffff
  6dc450:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  6dc457:	e9 26 01 00 00       	jmp    6dc582
  6dc45c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6dc460:	48 8b 80 e8 0a 00 00 	mov    rax,QWORD PTR [rax+0xae8]
  6dc467:	48 85 c0             	test   rax,rax
  6dc46a:	75 47                	jne    6dc4b3
  6dc46c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6dc470:	8b 98 d8 0a 00 00    	mov    ebx,DWORD PTR [rax+0xad8]
  6dc476:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6dc47a:	48 89 c7             	mov    rdi,rax
  6dc47d:	e8 76 fc d6 ff       	call   44c0f8
  6dc482:	48 89 c2             	mov    rdx,rax
  6dc485:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  6dc488:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6dc48c:	41 89 c9             	mov    r9d,ecx
  6dc48f:	41 89 d8             	mov    r8d,ebx
  6dc492:	48 89 d1             	mov    rcx,rdx
  6dc495:	48 89 c2             	mov    rdx,rax
  6dc498:	48 8d 35 91 36 cf 00 	lea    rsi,[rip+0xcf3691]        # 13cfb30
  6dc49f:	bf 03 00 00 01       	mov    edi,0x1000003
  6dc4a4:	b8 00 00 00 00       	mov    eax,0x0
  6dc4a9:	e8 ee 3d 88 00       	call   f6029c
  6dc4ae:	e9 cb 00 00 00       	jmp    6dc57e
  6dc4b3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6dc4b7:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dc4be:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6dc4c1:	48 63 d0             	movsxd rdx,eax
  6dc4c4:	48 89 d0             	mov    rax,rdx
  6dc4c7:	48 c1 e0 02          	shl    rax,0x2
  6dc4cb:	48 01 d0             	add    rax,rdx
  6dc4ce:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dc4d5:	00 
  6dc4d6:	48 01 d0             	add    rax,rdx
  6dc4d9:	48 c1 e0 03          	shl    rax,0x3
  6dc4dd:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dc4e1:	48 83 c0 20          	add    rax,0x20
  6dc4e5:	48 85 c0             	test   rax,rax
  6dc4e8:	75 44                	jne    6dc52e
  6dc4ea:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6dc4ee:	8b 98 d8 0a 00 00    	mov    ebx,DWORD PTR [rax+0xad8]
  6dc4f4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6dc4f8:	48 89 c7             	mov    rdi,rax
  6dc4fb:	e8 f8 fb d6 ff       	call   44c0f8
  6dc500:	48 89 c2             	mov    rdx,rax
  6dc503:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  6dc506:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6dc50a:	41 89 c9             	mov    r9d,ecx
  6dc50d:	41 89 d8             	mov    r8d,ebx
  6dc510:	48 89 d1             	mov    rcx,rdx
  6dc513:	48 89 c2             	mov    rdx,rax
  6dc516:	48 8d 35 8b 36 cf 00 	lea    rsi,[rip+0xcf368b]        # 13cfba8
  6dc51d:	bf 03 00 00 01       	mov    edi,0x1000003
  6dc522:	b8 00 00 00 00       	mov    eax,0x0
  6dc527:	e8 70 3d 88 00       	call   f6029c
  6dc52c:	eb 50                	jmp    6dc57e
  6dc52e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6dc532:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dc539:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6dc53c:	48 63 d0             	movsxd rdx,eax
  6dc53f:	48 89 d0             	mov    rax,rdx
  6dc542:	48 c1 e0 02          	shl    rax,0x2
  6dc546:	48 01 d0             	add    rax,rdx
  6dc549:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dc550:	00 
  6dc551:	48 01 d0             	add    rax,rdx
  6dc554:	48 c1 e0 03          	shl    rax,0x3
  6dc558:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dc55c:	48 8d 48 20          	lea    rcx,[rax+0x20]
  6dc560:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6dc564:	ba 20 00 00 00       	mov    edx,0x20
  6dc569:	48 89 ce             	mov    rsi,rcx
  6dc56c:	48 89 c7             	mov    rdi,rax
  6dc56f:	e8 c4 eb d6 ff       	call   44b138
  6dc574:	85 c0                	test   eax,eax
  6dc576:	75 06                	jne    6dc57e
  6dc578:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6dc57b:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  6dc57e:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  6dc582:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6dc586:	8b 80 d8 0a 00 00    	mov    eax,DWORD PTR [rax+0xad8]
  6dc58c:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  6dc58f:	0f 9f c0             	setg   al
  6dc592:	84 c0                	test   al,al
  6dc594:	0f 85 c2 fe ff ff    	jne    6dc45c
  6dc59a:	83 7d e8 ff          	cmp    DWORD PTR [rbp-0x18],0xffffffff
  6dc59e:	75 0a                	jne    6dc5aa
  6dc5a0:	b8 00 00 00 00       	mov    eax,0x0
  6dc5a5:	e9 90 00 00 00       	jmp    6dc63a
  6dc5aa:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6dc5ae:	48 8b 80 f8 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf8]
  6dc5b5:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6dc5b8:	48 63 d2             	movsxd rdx,edx
  6dc5bb:	48 c1 e2 03          	shl    rdx,0x3
  6dc5bf:	48 01 d0             	add    rax,rdx
  6dc5c2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dc5c5:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6dc5c8:	48 63 d2             	movsxd rdx,edx
  6dc5cb:	48 c1 e2 02          	shl    rdx,0x2
  6dc5cf:	48 01 d0             	add    rax,rdx
  6dc5d2:	8b 10                	mov    edx,DWORD PTR [rax]
  6dc5d4:	83 ea 01             	sub    edx,0x1
  6dc5d7:	89 10                	mov    DWORD PTR [rax],edx
  6dc5d9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6dc5dd:	48 8b 80 f8 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf8]
  6dc5e4:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6dc5e7:	48 63 d2             	movsxd rdx,edx
  6dc5ea:	48 c1 e2 03          	shl    rdx,0x3
  6dc5ee:	48 01 d0             	add    rax,rdx
  6dc5f1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dc5f4:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6dc5f7:	48 63 d2             	movsxd rdx,edx
  6dc5fa:	48 c1 e2 02          	shl    rdx,0x2
  6dc5fe:	48 01 d0             	add    rax,rdx
  6dc601:	8b 00                	mov    eax,DWORD PTR [rax]
  6dc603:	85 c0                	test   eax,eax
  6dc605:	79 2e                	jns    6dc635
  6dc607:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6dc60b:	48 8b 80 f8 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf8]
  6dc612:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6dc615:	48 63 d2             	movsxd rdx,edx
  6dc618:	48 c1 e2 03          	shl    rdx,0x3
  6dc61c:	48 01 d0             	add    rax,rdx
  6dc61f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dc622:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6dc625:	48 63 d2             	movsxd rdx,edx
  6dc628:	48 c1 e2 02          	shl    rdx,0x2
  6dc62c:	48 01 d0             	add    rax,rdx
  6dc62f:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  6dc635:	b8 01 00 00 00       	mov    eax,0x1
  6dc63a:	48 83 c4 38          	add    rsp,0x38
  6dc63e:	5b                   	pop    rbx
  6dc63f:	c9                   	leave
  6dc640:	c3                   	ret
  6dc641:	90                   	nop
  6dc642:	55                   	push   rbp
  6dc643:	48 89 e5             	mov    rbp,rsp
  6dc646:	53                   	push   rbx
  6dc647:	48 83 ec 68          	sub    rsp,0x68
  6dc64b:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  6dc64f:	48 89 75 a0          	mov    QWORD PTR [rbp-0x60],rsi
  6dc653:	48 89 55 98          	mov    QWORD PTR [rbp-0x68],rdx
  6dc657:	48 89 4d 90          	mov    QWORD PTR [rbp-0x70],rcx
  6dc65b:	48 83 7d a0 00       	cmp    QWORD PTR [rbp-0x60],0x0
  6dc660:	75 0a                	jne    6dc66c
  6dc662:	b8 ff ff ff ff       	mov    eax,0xffffffff
  6dc667:	e9 fd 03 00 00       	jmp    6dca69
  6dc66c:	c7 45 b4 ff ff ff ff 	mov    DWORD PTR [rbp-0x4c],0xffffffff
  6dc673:	c7 45 b8 00 00 00 00 	mov    DWORD PTR [rbp-0x48],0x0
  6dc67a:	c7 45 bc 00 00 00 00 	mov    DWORD PTR [rbp-0x44],0x0
  6dc681:	eb 4f                	jmp    6dc6d2
  6dc683:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dc687:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dc68e:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6dc691:	48 63 d0             	movsxd rdx,eax
  6dc694:	48 89 d0             	mov    rax,rdx
  6dc697:	48 c1 e0 02          	shl    rax,0x2
  6dc69b:	48 01 d0             	add    rax,rdx
  6dc69e:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dc6a5:	00 
  6dc6a6:	48 01 d0             	add    rax,rdx
  6dc6a9:	48 c1 e0 03          	shl    rax,0x3
  6dc6ad:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dc6b1:	48 8d 50 20          	lea    rdx,[rax+0x20]
  6dc6b5:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6dc6b9:	48 89 d6             	mov    rsi,rdx
  6dc6bc:	48 89 c7             	mov    rdi,rax
  6dc6bf:	e8 54 f5 d6 ff       	call   44bc18
  6dc6c4:	85 c0                	test   eax,eax
  6dc6c6:	75 06                	jne    6dc6ce
  6dc6c8:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6dc6cb:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  6dc6ce:	83 45 bc 01          	add    DWORD PTR [rbp-0x44],0x1
  6dc6d2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dc6d6:	8b 80 d8 0a 00 00    	mov    eax,DWORD PTR [rax+0xad8]
  6dc6dc:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  6dc6df:	0f 9f c0             	setg   al
  6dc6e2:	84 c0                	test   al,al
  6dc6e4:	75 9d                	jne    6dc683
  6dc6e6:	83 7d b4 ff          	cmp    DWORD PTR [rbp-0x4c],0xffffffff
  6dc6ea:	75 0a                	jne    6dc6f6
  6dc6ec:	b8 ff ff ff ff       	mov    eax,0xffffffff
  6dc6f1:	e9 73 03 00 00       	jmp    6dca69
  6dc6f6:	c7 45 c0 01 00 00 00 	mov    DWORD PTR [rbp-0x40],0x1
  6dc6fd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dc701:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dc708:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6dc70b:	48 63 d0             	movsxd rdx,eax
  6dc70e:	48 89 d0             	mov    rax,rdx
  6dc711:	48 c1 e0 02          	shl    rax,0x2
  6dc715:	48 01 d0             	add    rax,rdx
  6dc718:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dc71f:	00 
  6dc720:	48 01 d0             	add    rax,rdx
  6dc723:	48 c1 e0 03          	shl    rax,0x3
  6dc727:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dc72b:	0f b7 40 44          	movzx  eax,WORD PTR [rax+0x44]
  6dc72f:	0f bf c8             	movsx  ecx,ax
  6dc732:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dc736:	48 8b 98 e0 0a 00 00 	mov    rbx,QWORD PTR [rax+0xae0]
  6dc73d:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6dc740:	48 63 d0             	movsxd rdx,eax
  6dc743:	48 89 d0             	mov    rax,rdx
  6dc746:	48 c1 e0 02          	shl    rax,0x2
  6dc74a:	48 01 d0             	add    rax,rdx
  6dc74d:	48 01 c0             	add    rax,rax
  6dc750:	48 01 d0             	add    rax,rdx
  6dc753:	48 c1 e0 02          	shl    rax,0x2
  6dc757:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6dc75b:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  6dc75e:	39 c1                	cmp    ecx,eax
  6dc760:	0f 8f 51 01 00 00    	jg     6dc8b7
  6dc766:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  6dc76d:	e9 04 01 00 00       	jmp    6dc876
  6dc772:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dc776:	48 8b 80 f8 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf8]
  6dc77d:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6dc780:	48 63 d2             	movsxd rdx,edx
  6dc783:	48 c1 e2 03          	shl    rdx,0x3
  6dc787:	48 01 d0             	add    rax,rdx
  6dc78a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dc78d:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6dc790:	48 63 d2             	movsxd rdx,edx
  6dc793:	48 c1 e2 02          	shl    rdx,0x2
  6dc797:	48 01 d0             	add    rax,rdx
  6dc79a:	8b 00                	mov    eax,DWORD PTR [rax]
  6dc79c:	85 c0                	test   eax,eax
  6dc79e:	0f 85 ce 00 00 00    	jne    6dc872
  6dc7a4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dc7a8:	48 8b 80 f0 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf0]
  6dc7af:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6dc7b2:	48 63 d2             	movsxd rdx,edx
  6dc7b5:	48 c1 e2 03          	shl    rdx,0x3
  6dc7b9:	48 01 d0             	add    rax,rdx
  6dc7bc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dc7bf:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6dc7c2:	48 63 d2             	movsxd rdx,edx
  6dc7c5:	48 c1 e2 03          	shl    rdx,0x3
  6dc7c9:	48 01 d0             	add    rax,rdx
  6dc7cc:	8b 00                	mov    eax,DWORD PTR [rax]
  6dc7ce:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  6dc7d1:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dc7d5:	48 8b 80 f0 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf0]
  6dc7dc:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6dc7df:	48 63 d2             	movsxd rdx,edx
  6dc7e2:	48 c1 e2 03          	shl    rdx,0x3
  6dc7e6:	48 01 d0             	add    rax,rdx
  6dc7e9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dc7ec:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6dc7ef:	48 63 d2             	movsxd rdx,edx
  6dc7f2:	48 c1 e2 03          	shl    rdx,0x3
  6dc7f6:	48 01 d0             	add    rax,rdx
  6dc7f9:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  6dc7fc:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  6dc7ff:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6dc802:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  6dc805:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dc809:	89 ce                	mov    esi,ecx
  6dc80b:	48 89 c7             	mov    rdi,rax
  6dc80e:	e8 4b d8 ff ff       	call   6da05e
  6dc813:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6dc816:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  6dc81a:	74 06                	je     6dc822
  6dc81c:	83 7d ec 04          	cmp    DWORD PTR [rbp-0x14],0x4
  6dc820:	75 50                	jne    6dc872
  6dc822:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6dc826:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6dc829:	89 10                	mov    DWORD PTR [rax],edx
  6dc82b:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6dc82f:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6dc832:	89 10                	mov    DWORD PTR [rax],edx
  6dc834:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dc838:	48 8b 80 f8 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf8]
  6dc83f:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6dc842:	48 63 d2             	movsxd rdx,edx
  6dc845:	48 c1 e2 03          	shl    rdx,0x3
  6dc849:	48 01 d0             	add    rax,rdx
  6dc84c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dc84f:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6dc852:	48 63 d2             	movsxd rdx,edx
  6dc855:	48 c1 e2 02          	shl    rdx,0x2
  6dc859:	48 01 d0             	add    rax,rdx
  6dc85c:	8b 10                	mov    edx,DWORD PTR [rax]
  6dc85e:	83 c2 01             	add    edx,0x1
  6dc861:	89 10                	mov    DWORD PTR [rax],edx
  6dc863:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6dc866:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  6dc869:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  6dc870:	eb 45                	jmp    6dc8b7
  6dc872:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  6dc876:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dc87a:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dc881:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6dc884:	48 63 d0             	movsxd rdx,eax
  6dc887:	48 89 d0             	mov    rax,rdx
  6dc88a:	48 c1 e0 02          	shl    rax,0x2
  6dc88e:	48 01 d0             	add    rax,rdx
  6dc891:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dc898:	00 
  6dc899:	48 01 d0             	add    rax,rdx
  6dc89c:	48 c1 e0 03          	shl    rax,0x3
  6dc8a0:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dc8a4:	0f b7 40 44          	movzx  eax,WORD PTR [rax+0x44]
  6dc8a8:	98                   	cwde
  6dc8a9:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  6dc8ac:	0f 9f c0             	setg   al
  6dc8af:	84 c0                	test   al,al
  6dc8b1:	0f 85 bb fe ff ff    	jne    6dc772
  6dc8b7:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  6dc8bb:	0f 84 cd 00 00 00    	je     6dc98e
  6dc8c1:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dc8c5:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dc8cc:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6dc8cf:	48 63 d0             	movsxd rdx,eax
  6dc8d2:	48 89 d0             	mov    rax,rdx
  6dc8d5:	48 c1 e0 02          	shl    rax,0x2
  6dc8d9:	48 01 d0             	add    rax,rdx
  6dc8dc:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dc8e3:	00 
  6dc8e4:	48 01 d0             	add    rax,rdx
  6dc8e7:	48 c1 e0 03          	shl    rax,0x3
  6dc8eb:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dc8ef:	0f b7 40 44          	movzx  eax,WORD PTR [rax+0x44]
  6dc8f3:	98                   	cwde
  6dc8f4:	89 c7                	mov    edi,eax
  6dc8f6:	e8 cb 5f 88 00       	call   f628c6
  6dc8fb:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  6dc8fe:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dc902:	48 8b 80 f0 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf0]
  6dc909:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6dc90c:	48 63 d2             	movsxd rdx,edx
  6dc90f:	48 c1 e2 03          	shl    rdx,0x3
  6dc913:	48 01 d0             	add    rax,rdx
  6dc916:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dc919:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  6dc91c:	48 63 d2             	movsxd rdx,edx
  6dc91f:	48 c1 e2 03          	shl    rdx,0x3
  6dc923:	48 01 d0             	add    rax,rdx
  6dc926:	8b 10                	mov    edx,DWORD PTR [rax]
  6dc928:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6dc92c:	89 10                	mov    DWORD PTR [rax],edx
  6dc92e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dc932:	48 8b 80 f0 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf0]
  6dc939:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6dc93c:	48 63 d2             	movsxd rdx,edx
  6dc93f:	48 c1 e2 03          	shl    rdx,0x3
  6dc943:	48 01 d0             	add    rax,rdx
  6dc946:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dc949:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  6dc94c:	48 63 d2             	movsxd rdx,edx
  6dc94f:	48 c1 e2 03          	shl    rdx,0x3
  6dc953:	48 01 d0             	add    rax,rdx
  6dc956:	8b 50 04             	mov    edx,DWORD PTR [rax+0x4]
  6dc959:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6dc95d:	89 10                	mov    DWORD PTR [rax],edx
  6dc95f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dc963:	48 8b 80 f8 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf8]
  6dc96a:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6dc96d:	48 63 d2             	movsxd rdx,edx
  6dc970:	48 c1 e2 03          	shl    rdx,0x3
  6dc974:	48 01 d0             	add    rax,rdx
  6dc977:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dc97a:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  6dc97d:	48 63 d2             	movsxd rdx,edx
  6dc980:	48 c1 e2 02          	shl    rdx,0x2
  6dc984:	48 01 d0             	add    rax,rdx
  6dc987:	8b 10                	mov    edx,DWORD PTR [rax]
  6dc989:	83 c2 01             	add    edx,0x1
  6dc98c:	89 10                	mov    DWORD PTR [rax],edx
  6dc98e:	bf 40 00 00 00       	mov    edi,0x40
  6dc993:	e8 2e 5f 88 00       	call   f628c6
  6dc998:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  6dc99b:	c7 45 c8 00 00 00 00 	mov    DWORD PTR [rbp-0x38],0x0
  6dc9a2:	c7 45 cc 01 00 00 00 	mov    DWORD PTR [rbp-0x34],0x1
  6dc9a9:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  6dc9b0:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  6dc9b7:	eb 76                	jmp    6dca2f
  6dc9b9:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6dc9bc:	be 40 00 00 00       	mov    esi,0x40
  6dc9c1:	89 c7                	mov    edi,eax
  6dc9c3:	e8 b6 ae ef ff       	call   5d787e
  6dc9c8:	01 c0                	add    eax,eax
  6dc9ca:	0f af 45 cc          	imul   eax,DWORD PTR [rbp-0x34]
  6dc9ce:	c1 f8 0a             	sar    eax,0xa
  6dc9d1:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  6dc9d4:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6dc9d7:	be 40 00 00 00       	mov    esi,0x40
  6dc9dc:	89 c7                	mov    edi,eax
  6dc9de:	e8 71 ae ef ff       	call   5d7854
  6dc9e3:	01 c0                	add    eax,eax
  6dc9e5:	0f af 45 cc          	imul   eax,DWORD PTR [rbp-0x34]
  6dc9e9:	c1 f8 0a             	sar    eax,0xa
  6dc9ec:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6dc9ef:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6dc9f3:	8b 00                	mov    eax,DWORD PTR [rax]
  6dc9f5:	89 c2                	mov    edx,eax
  6dc9f7:	03 55 d4             	add    edx,DWORD PTR [rbp-0x2c]
  6dc9fa:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6dc9fe:	8b 00                	mov    eax,DWORD PTR [rax]
  6dca00:	89 c1                	mov    ecx,eax
  6dca02:	03 4d d0             	add    ecx,DWORD PTR [rbp-0x30]
  6dca05:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dca09:	89 ce                	mov    esi,ecx
  6dca0b:	48 89 c7             	mov    rdi,rax
  6dca0e:	e8 f7 da ff ff       	call   6da50a
  6dca13:	0f b6 c0             	movzx  eax,al
  6dca16:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  6dca19:	83 7d c8 00          	cmp    DWORD PTR [rbp-0x38],0x0
  6dca1d:	75 24                	jne    6dca43
  6dca1f:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  6dca22:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  6dca25:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6dca28:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  6dca2b:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  6dca2f:	81 7d cc f9 00 00 00 	cmp    DWORD PTR [rbp-0x34],0xf9
  6dca36:	0f 9e c0             	setle  al
  6dca39:	84 c0                	test   al,al
  6dca3b:	0f 85 78 ff ff ff    	jne    6dc9b9
  6dca41:	eb 01                	jmp    6dca44
  6dca43:	90                   	nop
  6dca44:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6dca48:	8b 00                	mov    eax,DWORD PTR [rax]
  6dca4a:	89 c2                	mov    edx,eax
  6dca4c:	03 55 d8             	add    edx,DWORD PTR [rbp-0x28]
  6dca4f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6dca53:	89 10                	mov    DWORD PTR [rax],edx
  6dca55:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6dca59:	8b 00                	mov    eax,DWORD PTR [rax]
  6dca5b:	89 c2                	mov    edx,eax
  6dca5d:	03 55 dc             	add    edx,DWORD PTR [rbp-0x24]
  6dca60:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6dca64:	89 10                	mov    DWORD PTR [rax],edx
  6dca66:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  6dca69:	48 83 c4 68          	add    rsp,0x68
  6dca6d:	5b                   	pop    rbx
  6dca6e:	c9                   	leave
  6dca6f:	c3                   	ret
  6dca70:	55                   	push   rbp
  6dca71:	48 89 e5             	mov    rbp,rsp
  6dca74:	53                   	push   rbx
  6dca75:	48 83 ec 58          	sub    rsp,0x58
  6dca79:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  6dca7d:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  6dca80:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  6dca84:	48 89 4d a0          	mov    QWORD PTR [rbp-0x60],rcx
  6dca88:	c7 45 c4 01 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x1
  6dca8f:	c7 45 c8 00 00 00 00 	mov    DWORD PTR [rbp-0x38],0x0
  6dca96:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6dca9a:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dcaa1:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6dcaa4:	48 63 d0             	movsxd rdx,eax
  6dcaa7:	48 89 d0             	mov    rax,rdx
  6dcaaa:	48 c1 e0 02          	shl    rax,0x2
  6dcaae:	48 01 d0             	add    rax,rdx
  6dcab1:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dcab8:	00 
  6dcab9:	48 01 d0             	add    rax,rdx
  6dcabc:	48 c1 e0 03          	shl    rax,0x3
  6dcac0:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dcac4:	0f b7 40 44          	movzx  eax,WORD PTR [rax+0x44]
  6dcac8:	0f bf c8             	movsx  ecx,ax
  6dcacb:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6dcacf:	48 8b 98 e0 0a 00 00 	mov    rbx,QWORD PTR [rax+0xae0]
  6dcad6:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6dcad9:	48 63 d0             	movsxd rdx,eax
  6dcadc:	48 89 d0             	mov    rax,rdx
  6dcadf:	48 c1 e0 02          	shl    rax,0x2
  6dcae3:	48 01 d0             	add    rax,rdx
  6dcae6:	48 01 c0             	add    rax,rax
  6dcae9:	48 01 d0             	add    rax,rdx
  6dcaec:	48 c1 e0 02          	shl    rax,0x2
  6dcaf0:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6dcaf4:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  6dcaf7:	39 c1                	cmp    ecx,eax
  6dcaf9:	0f 8f 9b 01 00 00    	jg     6dcc9a
  6dcaff:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  6dcb06:	e9 4e 01 00 00       	jmp    6dcc59
  6dcb0b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6dcb0f:	48 8b 80 f8 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf8]
  6dcb16:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6dcb19:	48 63 d2             	movsxd rdx,edx
  6dcb1c:	48 c1 e2 03          	shl    rdx,0x3
  6dcb20:	48 01 d0             	add    rax,rdx
  6dcb23:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dcb26:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6dcb29:	48 63 d2             	movsxd rdx,edx
  6dcb2c:	48 c1 e2 02          	shl    rdx,0x2
  6dcb30:	48 01 d0             	add    rax,rdx
  6dcb33:	8b 00                	mov    eax,DWORD PTR [rax]
  6dcb35:	85 c0                	test   eax,eax
  6dcb37:	0f 85 18 01 00 00    	jne    6dcc55
  6dcb3d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6dcb41:	48 8b 80 f0 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf0]
  6dcb48:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6dcb4b:	48 63 d2             	movsxd rdx,edx
  6dcb4e:	48 c1 e2 03          	shl    rdx,0x3
  6dcb52:	48 01 d0             	add    rax,rdx
  6dcb55:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dcb58:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6dcb5b:	48 63 d2             	movsxd rdx,edx
  6dcb5e:	48 c1 e2 03          	shl    rdx,0x3
  6dcb62:	48 01 d0             	add    rax,rdx
  6dcb65:	8b 50 04             	mov    edx,DWORD PTR [rax+0x4]
  6dcb68:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6dcb6c:	48 8b 80 f0 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf0]
  6dcb73:	8b 4d b4             	mov    ecx,DWORD PTR [rbp-0x4c]
  6dcb76:	48 63 c9             	movsxd rcx,ecx
  6dcb79:	48 c1 e1 03          	shl    rcx,0x3
  6dcb7d:	48 01 c8             	add    rax,rcx
  6dcb80:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dcb83:	8b 4d e8             	mov    ecx,DWORD PTR [rbp-0x18]
  6dcb86:	48 63 c9             	movsxd rcx,ecx
  6dcb89:	48 c1 e1 03          	shl    rcx,0x3
  6dcb8d:	48 01 c8             	add    rax,rcx
  6dcb90:	8b 08                	mov    ecx,DWORD PTR [rax]
  6dcb92:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6dcb96:	89 ce                	mov    esi,ecx
  6dcb98:	48 89 c7             	mov    rdi,rax
  6dcb9b:	e8 6a d9 ff ff       	call   6da50a
  6dcba0:	0f b6 c0             	movzx  eax,al
  6dcba3:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6dcba6:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  6dcbaa:	74 0a                	je     6dcbb6
  6dcbac:	83 7d ec 04          	cmp    DWORD PTR [rbp-0x14],0x4
  6dcbb0:	0f 85 9f 00 00 00    	jne    6dcc55
  6dcbb6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6dcbba:	48 8b 80 f0 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf0]
  6dcbc1:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6dcbc4:	48 63 d2             	movsxd rdx,edx
  6dcbc7:	48 c1 e2 03          	shl    rdx,0x3
  6dcbcb:	48 01 d0             	add    rax,rdx
  6dcbce:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dcbd1:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6dcbd4:	48 63 d2             	movsxd rdx,edx
  6dcbd7:	48 c1 e2 03          	shl    rdx,0x3
  6dcbdb:	48 01 d0             	add    rax,rdx
  6dcbde:	8b 10                	mov    edx,DWORD PTR [rax]
  6dcbe0:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dcbe4:	89 10                	mov    DWORD PTR [rax],edx
  6dcbe6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6dcbea:	48 8b 80 f0 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf0]
  6dcbf1:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6dcbf4:	48 63 d2             	movsxd rdx,edx
  6dcbf7:	48 c1 e2 03          	shl    rdx,0x3
  6dcbfb:	48 01 d0             	add    rax,rdx
  6dcbfe:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dcc01:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6dcc04:	48 63 d2             	movsxd rdx,edx
  6dcc07:	48 c1 e2 03          	shl    rdx,0x3
  6dcc0b:	48 01 d0             	add    rax,rdx
  6dcc0e:	8b 50 04             	mov    edx,DWORD PTR [rax+0x4]
  6dcc11:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6dcc15:	89 10                	mov    DWORD PTR [rax],edx
  6dcc17:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6dcc1b:	48 8b 80 f8 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf8]
  6dcc22:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6dcc25:	48 63 d2             	movsxd rdx,edx
  6dcc28:	48 c1 e2 03          	shl    rdx,0x3
  6dcc2c:	48 01 d0             	add    rax,rdx
  6dcc2f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dcc32:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6dcc35:	48 63 d2             	movsxd rdx,edx
  6dcc38:	48 c1 e2 02          	shl    rdx,0x2
  6dcc3c:	48 01 d0             	add    rax,rdx
  6dcc3f:	8b 10                	mov    edx,DWORD PTR [rax]
  6dcc41:	83 c2 01             	add    edx,0x1
  6dcc44:	89 10                	mov    DWORD PTR [rax],edx
  6dcc46:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6dcc49:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  6dcc4c:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  6dcc53:	eb 45                	jmp    6dcc9a
  6dcc55:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  6dcc59:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6dcc5d:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dcc64:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6dcc67:	48 63 d0             	movsxd rdx,eax
  6dcc6a:	48 89 d0             	mov    rax,rdx
  6dcc6d:	48 c1 e0 02          	shl    rax,0x2
  6dcc71:	48 01 d0             	add    rax,rdx
  6dcc74:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dcc7b:	00 
  6dcc7c:	48 01 d0             	add    rax,rdx
  6dcc7f:	48 c1 e0 03          	shl    rax,0x3
  6dcc83:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dcc87:	0f b7 40 44          	movzx  eax,WORD PTR [rax+0x44]
  6dcc8b:	98                   	cwde
  6dcc8c:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  6dcc8f:	0f 9f c0             	setg   al
  6dcc92:	84 c0                	test   al,al
  6dcc94:	0f 85 71 fe ff ff    	jne    6dcb0b
  6dcc9a:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  6dcc9e:	0f 84 cd 00 00 00    	je     6dcd71
  6dcca4:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6dcca8:	48 8b 88 e8 0a 00 00 	mov    rcx,QWORD PTR [rax+0xae8]
  6dccaf:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6dccb2:	48 63 d0             	movsxd rdx,eax
  6dccb5:	48 89 d0             	mov    rax,rdx
  6dccb8:	48 c1 e0 02          	shl    rax,0x2
  6dccbc:	48 01 d0             	add    rax,rdx
  6dccbf:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6dccc6:	00 
  6dccc7:	48 01 d0             	add    rax,rdx
  6dccca:	48 c1 e0 03          	shl    rax,0x3
  6dccce:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dccd2:	0f b7 40 44          	movzx  eax,WORD PTR [rax+0x44]
  6dccd6:	98                   	cwde
  6dccd7:	89 c7                	mov    edi,eax
  6dccd9:	e8 e8 5b 88 00       	call   f628c6
  6dccde:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  6dcce1:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6dcce5:	48 8b 80 f0 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf0]
  6dccec:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6dccef:	48 63 d2             	movsxd rdx,edx
  6dccf2:	48 c1 e2 03          	shl    rdx,0x3
  6dccf6:	48 01 d0             	add    rax,rdx
  6dccf9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dccfc:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  6dccff:	48 63 d2             	movsxd rdx,edx
  6dcd02:	48 c1 e2 03          	shl    rdx,0x3
  6dcd06:	48 01 d0             	add    rax,rdx
  6dcd09:	8b 10                	mov    edx,DWORD PTR [rax]
  6dcd0b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dcd0f:	89 10                	mov    DWORD PTR [rax],edx
  6dcd11:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6dcd15:	48 8b 80 f0 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf0]
  6dcd1c:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6dcd1f:	48 63 d2             	movsxd rdx,edx
  6dcd22:	48 c1 e2 03          	shl    rdx,0x3
  6dcd26:	48 01 d0             	add    rax,rdx
  6dcd29:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dcd2c:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  6dcd2f:	48 63 d2             	movsxd rdx,edx
  6dcd32:	48 c1 e2 03          	shl    rdx,0x3
  6dcd36:	48 01 d0             	add    rax,rdx
  6dcd39:	8b 50 04             	mov    edx,DWORD PTR [rax+0x4]
  6dcd3c:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6dcd40:	89 10                	mov    DWORD PTR [rax],edx
  6dcd42:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6dcd46:	48 8b 80 f8 0a 00 00 	mov    rax,QWORD PTR [rax+0xaf8]
  6dcd4d:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6dcd50:	48 63 d2             	movsxd rdx,edx
  6dcd53:	48 c1 e2 03          	shl    rdx,0x3
  6dcd57:	48 01 d0             	add    rax,rdx
  6dcd5a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dcd5d:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  6dcd60:	48 63 d2             	movsxd rdx,edx
  6dcd63:	48 c1 e2 02          	shl    rdx,0x2
  6dcd67:	48 01 d0             	add    rax,rdx
  6dcd6a:	8b 10                	mov    edx,DWORD PTR [rax]
  6dcd6c:	83 c2 01             	add    edx,0x1
  6dcd6f:	89 10                	mov    DWORD PTR [rax],edx
  6dcd71:	bf 40 00 00 00       	mov    edi,0x40
  6dcd76:	e8 4b 5b 88 00       	call   f628c6
  6dcd7b:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  6dcd7e:	c7 45 d0 00 00 00 00 	mov    DWORD PTR [rbp-0x30],0x0
  6dcd85:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  6dcd8c:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  6dcd93:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  6dcd9a:	eb 76                	jmp    6dce12
  6dcd9c:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6dcd9f:	be 40 00 00 00       	mov    esi,0x40
  6dcda4:	89 c7                	mov    edi,eax
  6dcda6:	e8 d3 aa ef ff       	call   5d787e
  6dcdab:	01 c0                	add    eax,eax
  6dcdad:	0f af 45 d4          	imul   eax,DWORD PTR [rbp-0x2c]
  6dcdb1:	c1 f8 0a             	sar    eax,0xa
  6dcdb4:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  6dcdb7:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6dcdba:	be 40 00 00 00       	mov    esi,0x40
  6dcdbf:	89 c7                	mov    edi,eax
  6dcdc1:	e8 8e aa ef ff       	call   5d7854
  6dcdc6:	01 c0                	add    eax,eax
  6dcdc8:	0f af 45 d4          	imul   eax,DWORD PTR [rbp-0x2c]
  6dcdcc:	c1 f8 0a             	sar    eax,0xa
  6dcdcf:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  6dcdd2:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6dcdd6:	8b 00                	mov    eax,DWORD PTR [rax]
  6dcdd8:	89 c2                	mov    edx,eax
  6dcdda:	03 55 dc             	add    edx,DWORD PTR [rbp-0x24]
  6dcddd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dcde1:	8b 00                	mov    eax,DWORD PTR [rax]
  6dcde3:	89 c1                	mov    ecx,eax
  6dcde5:	03 4d d8             	add    ecx,DWORD PTR [rbp-0x28]
  6dcde8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6dcdec:	89 ce                	mov    esi,ecx
  6dcdee:	48 89 c7             	mov    rdi,rax
  6dcdf1:	e8 14 d7 ff ff       	call   6da50a
  6dcdf6:	0f b6 c0             	movzx  eax,al
  6dcdf9:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  6dcdfc:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  6dce00:	75 24                	jne    6dce26
  6dce02:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6dce05:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  6dce08:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6dce0b:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  6dce0e:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  6dce12:	81 7d d4 f9 00 00 00 	cmp    DWORD PTR [rbp-0x2c],0xf9
  6dce19:	0f 9e c0             	setle  al
  6dce1c:	84 c0                	test   al,al
  6dce1e:	0f 85 78 ff ff ff    	jne    6dcd9c
  6dce24:	eb 01                	jmp    6dce27
  6dce26:	90                   	nop
  6dce27:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dce2b:	8b 00                	mov    eax,DWORD PTR [rax]
  6dce2d:	89 c2                	mov    edx,eax
  6dce2f:	03 55 e0             	add    edx,DWORD PTR [rbp-0x20]
  6dce32:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6dce36:	89 10                	mov    DWORD PTR [rax],edx
  6dce38:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6dce3c:	8b 00                	mov    eax,DWORD PTR [rax]
  6dce3e:	89 c2                	mov    edx,eax
  6dce40:	03 55 e4             	add    edx,DWORD PTR [rbp-0x1c]
  6dce43:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6dce47:	89 10                	mov    DWORD PTR [rax],edx
  6dce49:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  6dce4c:	48 83 c4 58          	add    rsp,0x58
  6dce50:	5b                   	pop    rbx
  6dce51:	c9                   	leave
  6dce52:	c3                   	ret
  6dce53:	90                   	nop
