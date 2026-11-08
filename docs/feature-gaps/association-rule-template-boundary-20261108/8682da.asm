  8682da:	55                   	push   rbp
  8682db:	48 89 e5             	mov    rbp,rsp
  8682de:	41 56                	push   r14
  8682e0:	41 55                	push   r13
  8682e2:	41 54                	push   r12
  8682e4:	53                   	push   rbx
  8682e5:	48 81 ec 20 04 00 00 	sub    rsp,0x420
  8682ec:	48 89 bd 28 fc ff ff 	mov    QWORD PTR [rbp-0x3d8],rdi
  8682f3:	89 b5 24 fc ff ff    	mov    DWORD PTR [rbp-0x3dc],esi
  8682f9:	89 95 20 fc ff ff    	mov    DWORD PTR [rbp-0x3e0],edx
  8682ff:	89 8d 1c fc ff ff    	mov    DWORD PTR [rbp-0x3e4],ecx
  868305:	44 89 85 18 fc ff ff 	mov    DWORD PTR [rbp-0x3e8],r8d
  86830c:	44 89 8d 14 fc ff ff 	mov    DWORD PTR [rbp-0x3ec],r9d
  868313:	48 8b 85 28 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d8]
  86831a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  86831d:	48 85 c0             	test   rax,rax
  868320:	0f 84 40 06 00 00    	je     868966
  868326:	48 8d 85 30 fc ff ff 	lea    rax,[rbp-0x3d0]
  86832d:	8b 95 24 fc ff ff    	mov    edx,DWORD PTR [rbp-0x3dc]
  868333:	48 8b 0d 8e 61 62 01 	mov    rcx,QWORD PTR [rip+0x162618e]        # 1e8e4c8
  86833a:	48 8d b1 18 de 12 00 	lea    rsi,[rcx+0x12de18]
  868341:	48 89 c7             	mov    rdi,rax
  868344:	e8 c1 ef 00 00       	call   87730a
  868349:	48 8b 85 28 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d8]
  868350:	48 8b 00             	mov    rax,QWORD PTR [rax]
  868353:	48 89 c7             	mov    rdi,rax
  868356:	e8 f7 b0 c7 ff       	call   4e3452
  86835b:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  86835f:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  868364:	0f 84 fc 05 00 00    	je     868966
  86836a:	8b 85 38 fc ff ff    	mov    eax,DWORD PTR [rbp-0x3c8]
  868370:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  868373:	8b 85 60 fc ff ff    	mov    eax,DWORD PTR [rbp-0x3a0]
  868379:	85 c0                	test   eax,eax
  86837b:	7e 09                	jle    868386
  86837d:	8b 85 60 fc ff ff    	mov    eax,DWORD PTR [rbp-0x3a0]
  868383:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  868386:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  868389:	89 c6                	mov    esi,eax
  86838b:	48 8b 05 8e 55 62 01 	mov    rax,QWORD PTR [rip+0x162558e]        # 1e8d920
  868392:	48 89 c7             	mov    rdi,rax
  868395:	e8 02 f0 d6 ff       	call   5d739c
  86839a:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  86839d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  8683a1:	48 8d 88 d8 14 00 00 	lea    rcx,[rax+0x14d8]
  8683a8:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  8683ab:	ba 01 00 00 00       	mov    edx,0x1
  8683b0:	89 c6                	mov    esi,eax
  8683b2:	48 89 cf             	mov    rdi,rcx
  8683b5:	e8 2c a1 c8 ff       	call   4f24e6
  8683ba:	85 c0                	test   eax,eax
  8683bc:	7f 08                	jg     8683c6
  8683be:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  8683c1:	3b 45 10             	cmp    eax,DWORD PTR [rbp+0x10]
  8683c4:	75 07                	jne    8683cd
  8683c6:	b8 01 00 00 00       	mov    eax,0x1
  8683cb:	eb 05                	jmp    8683d2
  8683cd:	b8 00 00 00 00       	mov    eax,0x0
  8683d2:	84 c0                	test   al,al
  8683d4:	0f 84 8c 05 00 00    	je     868966
  8683da:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  8683de:	48 05 c0 01 00 00    	add    rax,0x1c0
  8683e4:	be 8a 01 00 00       	mov    esi,0x18a
  8683e9:	48 89 c7             	mov    rdi,rax
  8683ec:	e8 49 c4 c6 ff       	call   4d483a
  8683f1:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  8683f4:	8b 85 34 fc ff ff    	mov    eax,DWORD PTR [rbp-0x3cc]
  8683fa:	83 f8 02             	cmp    eax,0x2
  8683fd:	74 29                	je     868428
  8683ff:	83 f8 02             	cmp    eax,0x2
  868402:	7f 07                	jg     86840b
  868404:	83 f8 01             	cmp    eax,0x1
  868407:	74 0e                	je     868417
  868409:	eb 50                	jmp    86845b
  86840b:	83 f8 03             	cmp    eax,0x3
  86840e:	74 29                	je     868439
  868410:	83 f8 04             	cmp    eax,0x4
  868413:	74 35                	je     86844a
  868415:	eb 44                	jmp    86845b
  868417:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  86841a:	8b 95 20 fc ff ff    	mov    edx,DWORD PTR [rbp-0x3e0]
  868420:	8d 04 02             	lea    eax,[rdx+rax*1]
  868423:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  868426:	eb 3a                	jmp    868462
  868428:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  86842b:	8b 95 1c fc ff ff    	mov    edx,DWORD PTR [rbp-0x3e4]
  868431:	8d 04 02             	lea    eax,[rdx+rax*1]
  868434:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  868437:	eb 29                	jmp    868462
  868439:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  86843c:	8b 95 18 fc ff ff    	mov    edx,DWORD PTR [rbp-0x3e8]
  868442:	8d 04 02             	lea    eax,[rdx+rax*1]
  868445:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  868448:	eb 18                	jmp    868462
  86844a:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  86844d:	8b 95 14 fc ff ff    	mov    edx,DWORD PTR [rbp-0x3ec]
  868453:	8d 04 02             	lea    eax,[rdx+rax*1]
  868456:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  868459:	eb 07                	jmp    868462
  86845b:	c7 45 c8 00 00 00 00 	mov    DWORD PTR [rbp-0x38],0x0
  868462:	c7 45 d0 00 00 00 00 	mov    DWORD PTR [rbp-0x30],0x0
  868469:	e9 e9 04 00 00       	jmp    868957
  86846e:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  868471:	48 98                	cdqe
  868473:	48 83 c0 14          	add    rax,0x14
  868477:	8b 84 85 38 fc ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x3c8]
  86847e:	85 c0                	test   eax,eax
  868480:	0f 84 c9 04 00 00    	je     86894f
  868486:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  868489:	48 98                	cdqe
  86848b:	8b 84 85 38 fc ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x3c8]
  868492:	85 c0                	test   eax,eax
  868494:	0f 84 b8 04 00 00    	je     868952
  86849a:	48 8b 85 28 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d8]
  8684a1:	48 8d 50 08          	lea    rdx,[rax+0x8]
  8684a5:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  8684a9:	48 89 c6             	mov    rsi,rax
  8684ac:	48 89 d7             	mov    rdi,rdx
  8684af:	e8 3e 84 00 00       	call   8708f2
  8684b4:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  8684b7:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  8684bb:	48 85 c0             	test   rax,rax
  8684be:	0f 84 8f 04 00 00    	je     868953
  8684c4:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  8684c7:	48 98                	cdqe
  8684c9:	48 83 c0 3c          	add    rax,0x3c
  8684cd:	8b 84 85 38 fc ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x3c8]
  8684d4:	83 f8 04             	cmp    eax,0x4
  8684d7:	0f 87 9d 01 00 00    	ja     86867a
  8684dd:	89 c0                	mov    eax,eax
  8684df:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  8684e6:	00
  8684e7:	48 8d 05 12 3e bb 00 	lea    rax,[rip+0xbb3e12]        # 141c300
  8684ee:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  8684f1:	48 63 d0             	movsxd rdx,eax
  8684f4:	48 8d 05 05 3e bb 00 	lea    rax,[rip+0xbb3e05]        # 141c300
  8684fb:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  8684ff:	ff e0                	jmp    rax
  868501:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  868505:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  868508:	48 98                	cdqe
  86850a:	48 83 c0 34          	add    rax,0x34
  86850e:	8b 84 85 30 fc ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x3d0]
  868515:	89 c1                	mov    ecx,eax
  868517:	0f af 4d c8          	imul   ecx,DWORD PTR [rbp-0x38]
  86851b:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  868520:	89 c8                	mov    eax,ecx
  868522:	f7 ea                	imul   edx
  868524:	c1 fa 05             	sar    edx,0x5
  868527:	89 c8                	mov    eax,ecx
  868529:	c1 f8 1f             	sar    eax,0x1f
  86852c:	89 d1                	mov    ecx,edx
  86852e:	29 c1                	sub    ecx,eax
  868530:	89 c8                	mov    eax,ecx
  868532:	89 43 04             	mov    DWORD PTR [rbx+0x4],eax
  868535:	e9 58 01 00 00       	jmp    868692
  86853a:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  86853e:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  868541:	48 63 d2             	movsxd rdx,edx
  868544:	48 83 c2 34          	add    rdx,0x34
  868548:	8b 94 95 30 fc ff ff 	mov    edx,DWORD PTR [rbp+rdx*4-0x3d0]
  86854f:	89 50 04             	mov    DWORD PTR [rax+0x4],edx
  868552:	e9 3b 01 00 00       	jmp    868692
  868557:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  86855b:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  86855e:	48 98                	cdqe
  868560:	48 83 c0 34          	add    rax,0x34
  868564:	8b 84 85 30 fc ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x3d0]
  86856b:	89 c6                	mov    esi,eax
  86856d:	66 be 00 00          	mov    si,0x0
  868571:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  868574:	48 98                	cdqe
  868576:	48 83 c0 34          	add    rax,0x34
  86857a:	8b 84 85 30 fc ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x3d0]
  868581:	25 ff ff 00 00       	and    eax,0xffff
  868586:	89 c1                	mov    ecx,eax
  868588:	0f af 4d c8          	imul   ecx,DWORD PTR [rbp-0x38]
  86858c:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  868591:	89 c8                	mov    eax,ecx
  868593:	f7 ea                	imul   edx
  868595:	c1 fa 05             	sar    edx,0x5
  868598:	89 c8                	mov    eax,ecx
  86859a:	c1 f8 1f             	sar    eax,0x1f
  86859d:	89 d1                	mov    ecx,edx
  86859f:	29 c1                	sub    ecx,eax
  8685a1:	89 c8                	mov    eax,ecx
  8685a3:	8d 04 06             	lea    eax,[rsi+rax*1]
  8685a6:	89 43 04             	mov    DWORD PTR [rbx+0x4],eax
  8685a9:	e9 e4 00 00 00       	jmp    868692
  8685ae:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  8685b2:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  8685b5:	48 98                	cdqe
  8685b7:	48 83 c0 34          	add    rax,0x34
  8685bb:	8b 84 85 30 fc ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x3d0]
  8685c2:	89 c2                	mov    edx,eax
  8685c4:	66 ba 00 00          	mov    dx,0x0
  8685c8:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  8685cb:	89 c3                	mov    ebx,eax
  8685cd:	0f af da             	imul   ebx,edx
  8685d0:	89 9d 0c fc ff ff    	mov    DWORD PTR [rbp-0x3f4],ebx
  8685d6:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  8685db:	8b 85 0c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3f4]
  8685e1:	f7 e2                	mul    edx
  8685e3:	c1 ea 05             	shr    edx,0x5
  8685e6:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  8685e9:	48 98                	cdqe
  8685eb:	48 83 c0 34          	add    rax,0x34
  8685ef:	8b 84 85 30 fc ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x3d0]
  8685f6:	25 ff ff 00 00       	and    eax,0xffff
  8685fb:	8d 04 02             	lea    eax,[rdx+rax*1]
  8685fe:	89 41 04             	mov    DWORD PTR [rcx+0x4],eax
  868601:	e9 8c 00 00 00       	jmp    868692
  868606:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  86860a:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  86860d:	48 98                	cdqe
  86860f:	48 83 c0 34          	add    rax,0x34
  868613:	8b 84 85 30 fc ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x3d0]
  86861a:	89 c2                	mov    edx,eax
  86861c:	66 ba 00 00          	mov    dx,0x0
  868620:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  868623:	89 c1                	mov    ecx,eax
  868625:	0f af ca             	imul   ecx,edx
  868628:	89 8d 0c fc ff ff    	mov    DWORD PTR [rbp-0x3f4],ecx
  86862e:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  868633:	8b 85 0c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3f4]
  868639:	f7 e2                	mul    edx
  86863b:	89 d6                	mov    esi,edx
  86863d:	c1 ee 05             	shr    esi,0x5
  868640:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  868643:	48 98                	cdqe
  868645:	48 83 c0 34          	add    rax,0x34
  868649:	8b 84 85 30 fc ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x3d0]
  868650:	25 ff ff 00 00       	and    eax,0xffff
  868655:	89 c1                	mov    ecx,eax
  868657:	0f af 4d c8          	imul   ecx,DWORD PTR [rbp-0x38]
  86865b:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  868660:	89 c8                	mov    eax,ecx
  868662:	f7 ea                	imul   edx
  868664:	c1 fa 05             	sar    edx,0x5
  868667:	89 c8                	mov    eax,ecx
  868669:	c1 f8 1f             	sar    eax,0x1f
  86866c:	89 d1                	mov    ecx,edx
  86866e:	29 c1                	sub    ecx,eax
  868670:	89 c8                	mov    eax,ecx
  868672:	8d 04 06             	lea    eax,[rsi+rax*1]
  868675:	89 43 04             	mov    DWORD PTR [rbx+0x4],eax
  868678:	eb 18                	jmp    868692
  86867a:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  86867e:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  868681:	48 63 d2             	movsxd rdx,edx
  868684:	48 83 c2 34          	add    rdx,0x34
  868688:	8b 94 95 30 fc ff ff 	mov    edx,DWORD PTR [rbp+rdx*4-0x3d0]
  86868f:	89 50 04             	mov    DWORD PTR [rax+0x4],edx
  868692:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  868696:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  868699:	48 63 d2             	movsxd rdx,edx
  86869c:	48 83 c2 14          	add    rdx,0x14
  8686a0:	8b 94 95 38 fc ff ff 	mov    edx,DWORD PTR [rbp+rdx*4-0x3c8]
  8686a7:	66 89 10             	mov    WORD PTR [rax],dx
  8686aa:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  8686ae:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  8686b1:	48 63 d2             	movsxd rdx,edx
  8686b4:	48 83 c2 78          	add    rdx,0x78
  8686b8:	8b 94 95 38 fc ff ff 	mov    edx,DWORD PTR [rbp+rdx*4-0x3c8]
  8686bf:	89 50 1c             	mov    DWORD PTR [rax+0x1c],edx
  8686c2:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  8686c6:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  8686c9:	48 63 d2             	movsxd rdx,edx
  8686cc:	48 83 c2 28          	add    rdx,0x28
  8686d0:	8b 94 95 38 fc ff ff 	mov    edx,DWORD PTR [rbp+rdx*4-0x3c8]
  8686d7:	89 50 18             	mov    DWORD PTR [rax+0x18],edx
  8686da:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  8686de:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  8686e1:	48 63 d2             	movsxd rdx,edx
  8686e4:	8b 94 95 38 fc ff ff 	mov    edx,DWORD PTR [rbp+rdx*4-0x3c8]
  8686eb:	89 50 14             	mov    DWORD PTR [rax+0x14],edx
  8686ee:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  8686f2:	8b 95 24 fc ff ff    	mov    edx,DWORD PTR [rbp-0x3dc]
  8686f8:	89 50 20             	mov    DWORD PTR [rax+0x20],edx
  8686fb:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  8686fe:	48 98                	cdqe
  868700:	48 83 c0 50          	add    rax,0x50
  868704:	8b 84 85 38 fc ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x3c8]
  86870b:	85 c0                	test   eax,eax
  86870d:	75 4b                	jne    86875a
  86870f:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  868712:	48 98                	cdqe
  868714:	48 83 c0 48          	add    rax,0x48
  868718:	8b 84 85 30 fc ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x3d0]
  86871f:	83 f8 ff             	cmp    eax,0xffffffff
  868722:	74 36                	je     86875a
  868724:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  868728:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  86872b:	48 98                	cdqe
  86872d:	48 83 c0 48          	add    rax,0x48
  868731:	8b 84 85 30 fc ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x3d0]
  868738:	89 c1                	mov    ecx,eax
  86873a:	0f af 4d c8          	imul   ecx,DWORD PTR [rbp-0x38]
  86873e:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  868743:	89 c8                	mov    eax,ecx
  868745:	f7 ea                	imul   edx
  868747:	c1 fa 05             	sar    edx,0x5
  86874a:	89 c8                	mov    eax,ecx
  86874c:	c1 f8 1f             	sar    eax,0x1f
  86874f:	89 d1                	mov    ecx,edx
  868751:	29 c1                	sub    ecx,eax
  868753:	89 c8                	mov    eax,ecx
  868755:	89 43 0c             	mov    DWORD PTR [rbx+0xc],eax
  868758:	eb 18                	jmp    868772
  86875a:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  86875e:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  868761:	48 63 d2             	movsxd rdx,edx
  868764:	48 83 c2 48          	add    rdx,0x48
  868768:	8b 94 95 30 fc ff ff 	mov    edx,DWORD PTR [rbp+rdx*4-0x3d0]
  86876f:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  868772:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  868776:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  868779:	48 63 d2             	movsxd rdx,edx
  86877c:	48 83 c2 70          	add    rdx,0x70
  868780:	8b 94 95 30 fc ff ff 	mov    edx,DWORD PTR [rbp+rdx*4-0x3d0]
  868787:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  86878a:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  86878d:	48 98                	cdqe
  86878f:	48 83 c0 64          	add    rax,0x64
  868793:	8b 84 85 38 fc ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x3c8]
  86879a:	85 c0                	test   eax,eax
  86879c:	75 4a                	jne    8687e8
  86879e:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  8687a1:	48 98                	cdqe
  8687a3:	48 83 c0 5c          	add    rax,0x5c
  8687a7:	8b 84 85 30 fc ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x3d0]
  8687ae:	85 c0                	test   eax,eax
  8687b0:	7e 36                	jle    8687e8
  8687b2:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  8687b6:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  8687b9:	48 98                	cdqe
  8687bb:	48 83 c0 5c          	add    rax,0x5c
  8687bf:	8b 84 85 30 fc ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x3d0]
  8687c6:	89 c1                	mov    ecx,eax
  8687c8:	0f af 4d c8          	imul   ecx,DWORD PTR [rbp-0x38]
  8687cc:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  8687d1:	89 c8                	mov    eax,ecx
  8687d3:	f7 ea                	imul   edx
  8687d5:	c1 fa 05             	sar    edx,0x5
  8687d8:	89 c8                	mov    eax,ecx
  8687da:	c1 f8 1f             	sar    eax,0x1f
  8687dd:	89 d1                	mov    ecx,edx
  8687df:	29 c1                	sub    ecx,eax
  8687e1:	89 c8                	mov    eax,ecx
  8687e3:	89 43 10             	mov    DWORD PTR [rbx+0x10],eax
  8687e6:	eb 18                	jmp    868800
  8687e8:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  8687ec:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  8687ef:	48 63 d2             	movsxd rdx,edx
  8687f2:	48 83 c2 5c          	add    rdx,0x5c
  8687f6:	8b 94 95 30 fc ff ff 	mov    edx,DWORD PTR [rbp+rdx*4-0x3d0]
  8687fd:	89 50 10             	mov    DWORD PTR [rax+0x10],edx
  868800:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  868804:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  868807:	83 f8 08             	cmp    eax,0x8
  86880a:	0f 85 10 01 00 00    	jne    868920
  868810:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  868817:	00
  868818:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  86881c:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  86881f:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  868823:	48 8d 8a d8 14 00 00 	lea    rcx,[rdx+0x14d8]
  86882a:	ba 01 00 00 00       	mov    edx,0x1
  86882f:	89 c6                	mov    esi,eax
  868831:	48 89 cf             	mov    rdi,rcx
  868834:	e8 ad 9c c8 ff       	call   4f24e6
  868839:	85 c0                	test   eax,eax
  86883b:	7f 2e                	jg     86886b
  86883d:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  868840:	48 98                	cdqe
  868842:	48 83 c0 0c          	add    rax,0xc
  868846:	8b 84 85 30 fc ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x3d0]
  86884d:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  868851:	48 8d 8a d8 14 00 00 	lea    rcx,[rdx+0x14d8]
  868858:	ba 01 00 00 00       	mov    edx,0x1
  86885d:	89 c6                	mov    esi,eax
  86885f:	48 89 cf             	mov    rdi,rcx
  868862:	e8 7f 9c c8 ff       	call   4f24e6
  868867:	85 c0                	test   eax,eax
  868869:	7e 07                	jle    868872
  86886b:	b8 01 00 00 00       	mov    eax,0x1
  868870:	eb 05                	jmp    868877
  868872:	b8 00 00 00 00       	mov    eax,0x0
  868877:	84 c0                	test   al,al
  868879:	0f 84 d4 00 00 00    	je     868953
  86887f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  868883:	44 8b 68 14          	mov    r13d,DWORD PTR [rax+0x14]
  868887:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  86888b:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  86888e:	ba ff ff ff ff       	mov    edx,0xffffffff
  868893:	85 c0                	test   eax,eax
  868895:	41 89 d4             	mov    r12d,edx
  868898:	44 0f 49 e0          	cmovns r12d,eax
  86889c:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  8688a0:	49 89 c6             	mov    r14,rax
  8688a3:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  8688a7:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  8688aa:	c1 e0 0a             	shl    eax,0xa
  8688ad:	8d 90 ff ff 00 00    	lea    edx,[rax+0xffff]
  8688b3:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  8688b7:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  8688ba:	8d 04 02             	lea    eax,[rdx+rax*1]
  8688bd:	89 c3                	mov    ebx,eax
  8688bf:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  8688c3:	48 89 c7             	mov    rdi,rax
  8688c6:	e8 11 16 c5 ff       	call   4b9edc
  8688cb:	44 89 6c 24 30       	mov    DWORD PTR [rsp+0x30],r13d
  8688d0:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  8688d7:	00
  8688d8:	c7 44 24 20 00 00 00 	mov    DWORD PTR [rsp+0x20],0x0
  8688df:	00
  8688e0:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  8688e7:	00
  8688e8:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  8688ef:	00
  8688f0:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  8688f7:	00
  8688f8:	44 89 24 24          	mov    DWORD PTR [rsp],r12d
  8688fc:	41 b9 01 00 00 00    	mov    r9d,0x1
  868902:	4d 89 f0             	mov    r8,r14
  868905:	b9 01 00 00 00       	mov    ecx,0x1
  86890a:	89 da                	mov    edx,ebx
  86890c:	89 c6                	mov    esi,eax
  86890e:	48 8b 05 d3 40 62 01 	mov    rax,QWORD PTR [rip+0x16240d3]        # 1e8c9e8
  868915:	48 8d 78 38          	lea    rdi,[rax+0x38]
  868919:	e8 86 6a ea ff       	call   70f3a4
  86891e:	eb 33                	jmp    868953
  868920:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  868924:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  868927:	83 f8 03             	cmp    eax,0x3
  86892a:	75 27                	jne    868953
  86892c:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  868930:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  868933:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  868937:	48 8d 8a c0 01 00 00 	lea    rcx,[rdx+0x1c0]
  86893e:	ba 01 00 00 00       	mov    edx,0x1
  868943:	89 c6                	mov    esi,eax
  868945:	48 89 cf             	mov    rdi,rcx
  868948:	e8 59 60 da ff       	call   60e9a6
  86894d:	eb 04                	jmp    868953
  86894f:	90                   	nop
  868950:	eb 01                	jmp    868953
  868952:	90                   	nop
  868953:	83 45 d0 01          	add    DWORD PTR [rbp-0x30],0x1
  868957:	83 7d d0 09          	cmp    DWORD PTR [rbp-0x30],0x9
  86895b:	0f 9e c0             	setle  al
  86895e:	84 c0                	test   al,al
  868960:	0f 85 08 fb ff ff    	jne    86846e
  868966:	48 81 c4 20 04 00 00 	add    rsp,0x420
  86896d:	5b                   	pop    rbx
  86896e:	41 5c                	pop    r12
  868970:	41 5d                	pop    r13
  868972:	41 5e                	pop    r14
  868974:	c9                   	leave
  868975:	c3                   	ret
