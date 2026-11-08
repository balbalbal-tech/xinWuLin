Static verified ELF disassembly; nearest-symbol annotations removed.

  cca2c0:	55                   	push   rbp
  cca2c1:	48 89 e5             	mov    rbp,rsp
  cca2c4:	41 54                	push   r12
  cca2c6:	53                   	push   rbx
  cca2c7:	48 81 ec b0 00 00 00 	sub    rsp,0xb0
  cca2ce:	48 89 bd 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rdi
  cca2d5:	48 89 b5 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rsi
  cca2dc:	48 89 95 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rdx
  cca2e3:	48 8b 9d 60 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xa0]
  cca2ea:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca2f1:	48 89 c7             	mov    rdi,rax
  cca2f4:	e8 0b f8 ff ff       	call   cc9b04
  cca2f9:	48 39 c3             	cmp    rbx,rax
  cca2fc:	0f 94 c0             	sete   al
  cca2ff:	84 c0                	test   al,al
  cca301:	0f 84 ee 00 00 00    	je     cca3f5
  cca307:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca30e:	48 89 c7             	mov    rdi,rax
  cca311:	e8 96 0c 00 00       	call   ccafac
  cca316:	48 85 c0             	test   rax,rax
  cca319:	74 56                	je     cca371
  cca31b:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  cca322:	48 8d 45 8f          	lea    rax,[rbp-0x71]
  cca326:	48 89 d6             	mov    rsi,rdx
  cca329:	48 89 c7             	mov    rdi,rax
  cca32c:	e8 1f 06 00 00       	call   cca950
  cca331:	48 89 c3             	mov    rbx,rax
  cca334:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca33b:	48 89 c7             	mov    rdi,rax
  cca33e:	e8 57 0c 00 00       	call   ccaf9a
  cca343:	48 8b 00             	mov    rax,QWORD PTR [rax]
  cca346:	48 89 c7             	mov    rdi,rax
  cca349:	e8 b2 f6 ff ff       	call   cc9a00
  cca34e:	48 89 c1             	mov    rcx,rax
  cca351:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca358:	48 89 da             	mov    rdx,rbx
  cca35b:	48 89 ce             	mov    rsi,rcx
  cca35e:	48 89 c7             	mov    rdi,rax
  cca361:	e8 3a a7 79 ff       	call   464aa0
  cca366:	84 c0                	test   al,al
  cca368:	74 07                	je     cca371
  cca36a:	b8 01 00 00 00       	mov    eax,0x1
  cca36f:	eb 05                	jmp    cca376
  cca371:	b8 00 00 00 00       	mov    eax,0x0
  cca376:	84 c0                	test   al,al
  cca378:	74 32                	je     cca3ac
  cca37a:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca381:	48 89 c7             	mov    rdi,rax
  cca384:	e8 11 0c 00 00       	call   ccaf9a
  cca389:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  cca38c:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  cca393:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca39a:	be 00 00 00 00       	mov    esi,0x0
  cca39f:	48 89 c7             	mov    rdi,rax
  cca3a2:	e8 17 0c 00 00       	call   ccafbe
  cca3a7:	e9 c8 03 00 00       	jmp    cca774
  cca3ac:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  cca3b3:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca3ba:	48 89 d6             	mov    rsi,rdx
  cca3bd:	48 89 c7             	mov    rdi,rax
  cca3c0:	e8 dd 0c 00 00       	call   ccb0a2
  cca3c5:	48 89 c1             	mov    rcx,rax
  cca3c8:	89 d0                	mov    eax,edx
  cca3ca:	48 89 8d 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rcx
  cca3d1:	89 85 48 ff ff ff    	mov    DWORD PTR [rbp-0xb8],eax
  cca3d7:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  cca3de:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  cca3e2:	0f b6 85 48 ff ff ff 	movzx  eax,BYTE PTR [rbp-0xb8]
  cca3e9:	88 45 98             	mov    BYTE PTR [rbp-0x68],al
  cca3ec:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  cca3f0:	e9 7f 03 00 00       	jmp    cca774
  cca3f5:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  cca3fc:	48 89 c7             	mov    rdi,rax
  cca3ff:	e8 fc f5 ff ff       	call   cc9a00
  cca404:	48 89 c3             	mov    rbx,rax
  cca407:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  cca40e:	48 8d 45 ae          	lea    rax,[rbp-0x52]
  cca412:	48 89 d6             	mov    rsi,rdx
  cca415:	48 89 c7             	mov    rdi,rax
  cca418:	e8 33 05 00 00       	call   cca950
  cca41d:	48 89 c1             	mov    rcx,rax
  cca420:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca427:	48 89 da             	mov    rdx,rbx
  cca42a:	48 89 ce             	mov    rsi,rcx
  cca42d:	48 89 c7             	mov    rdi,rax
  cca430:	e8 6b a6 79 ff       	call   464aa0
  cca435:	84 c0                	test   al,al
  cca437:	0f 84 71 01 00 00    	je     cca5ae
  cca43d:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  cca444:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  cca448:	48 8b 9d 60 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xa0]
  cca44f:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca456:	48 89 c7             	mov    rdi,rax
  cca459:	e8 b6 0e 00 00       	call   ccb314
  cca45e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  cca461:	48 39 c3             	cmp    rbx,rax
  cca464:	0f 94 c0             	sete   al
  cca467:	84 c0                	test   al,al
  cca469:	74 48                	je     cca4b3
  cca46b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca472:	48 89 c7             	mov    rdi,rax
  cca475:	e8 9a 0e 00 00       	call   ccb314
  cca47a:	4c 8b 20             	mov    r12,QWORD PTR [rax]
  cca47d:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca484:	48 89 c7             	mov    rdi,rax
  cca487:	e8 88 0e 00 00       	call   ccb314
  cca48c:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  cca48f:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  cca496:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca49d:	48 89 d1             	mov    rcx,rdx
  cca4a0:	4c 89 e2             	mov    rdx,r12
  cca4a3:	48 89 de             	mov    rsi,rbx
  cca4a6:	48 89 c7             	mov    rdi,rax
  cca4a9:	e8 10 0b 00 00       	call   ccafbe
  cca4ae:	e9 c1 02 00 00       	jmp    cca774
  cca4b3:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  cca4ba:	48 8d 45 af          	lea    rax,[rbp-0x51]
  cca4be:	48 89 d6             	mov    rsi,rdx
  cca4c1:	48 89 c7             	mov    rdi,rax
  cca4c4:	e8 87 04 00 00       	call   cca950
  cca4c9:	48 89 c3             	mov    rbx,rax
  cca4cc:	48 8d 45 80          	lea    rax,[rbp-0x80]
  cca4d0:	48 89 c7             	mov    rdi,rax
  cca4d3:	e8 4e 0e 00 00       	call   ccb326
  cca4d8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  cca4db:	48 89 c7             	mov    rdi,rax
  cca4de:	e8 1d f5 ff ff       	call   cc9a00
  cca4e3:	48 89 c1             	mov    rcx,rax
  cca4e6:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca4ed:	48 89 da             	mov    rdx,rbx
  cca4f0:	48 89 ce             	mov    rsi,rcx
  cca4f3:	48 89 c7             	mov    rdi,rax
  cca4f6:	e8 a5 a5 79 ff       	call   464aa0
  cca4fb:	84 c0                	test   al,al
  cca4fd:	74 66                	je     cca565
  cca4ff:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  cca503:	48 89 c7             	mov    rdi,rax
  cca506:	e8 21 04 00 00       	call   cca92c
  cca50b:	48 85 c0             	test   rax,rax
  cca50e:	0f 94 c0             	sete   al
  cca511:	84 c0                	test   al,al
  cca513:	74 24                	je     cca539
  cca515:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  cca519:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  cca520:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca527:	be 00 00 00 00       	mov    esi,0x0
  cca52c:	48 89 c7             	mov    rdi,rax
  cca52f:	e8 8a 0a 00 00       	call   ccafbe
  cca534:	e9 3b 02 00 00       	jmp    cca774
  cca539:	48 8b 95 60 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa0]
  cca540:	48 8b 9d 60 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xa0]
  cca547:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  cca54e:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca555:	48 89 de             	mov    rsi,rbx
  cca558:	48 89 c7             	mov    rdi,rax
  cca55b:	e8 5e 0a 00 00       	call   ccafbe
  cca560:	e9 0f 02 00 00       	jmp    cca774
  cca565:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  cca56c:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca573:	48 89 d6             	mov    rsi,rdx
  cca576:	48 89 c7             	mov    rdi,rax
  cca579:	e8 24 0b 00 00       	call   ccb0a2
  cca57e:	48 89 c1             	mov    rcx,rax
  cca581:	89 d0                	mov    eax,edx
  cca583:	48 89 8d 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rcx
  cca58a:	89 85 48 ff ff ff    	mov    DWORD PTR [rbp-0xb8],eax
  cca590:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  cca597:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  cca59b:	0f b6 85 48 ff ff ff 	movzx  eax,BYTE PTR [rbp-0xb8]
  cca5a2:	88 45 b8             	mov    BYTE PTR [rbp-0x48],al
  cca5a5:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  cca5a9:	e9 c6 01 00 00       	jmp    cca774
  cca5ae:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  cca5b5:	48 8d 45 ce          	lea    rax,[rbp-0x32]
  cca5b9:	48 89 d6             	mov    rsi,rdx
  cca5bc:	48 89 c7             	mov    rdi,rax
  cca5bf:	e8 8c 03 00 00       	call   cca950
  cca5c4:	48 89 c3             	mov    rbx,rax
  cca5c7:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  cca5ce:	48 89 c7             	mov    rdi,rax
  cca5d1:	e8 2a f4 ff ff       	call   cc9a00
  cca5d6:	48 89 c1             	mov    rcx,rax
  cca5d9:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca5e0:	48 89 da             	mov    rdx,rbx
  cca5e3:	48 89 ce             	mov    rsi,rcx
  cca5e6:	48 89 c7             	mov    rdi,rax
  cca5e9:	e8 b2 a4 79 ff       	call   464aa0
  cca5ee:	84 c0                	test   al,al
  cca5f0:	0f 84 61 01 00 00    	je     cca757
  cca5f6:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  cca5fd:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  cca604:	48 8b 9d 60 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xa0]
  cca60b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca612:	48 89 c7             	mov    rdi,rax
  cca615:	e8 80 09 00 00       	call   ccaf9a
  cca61a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  cca61d:	48 39 c3             	cmp    rbx,rax
  cca620:	0f 94 c0             	sete   al
  cca623:	84 c0                	test   al,al
  cca625:	74 32                	je     cca659
  cca627:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca62e:	48 89 c7             	mov    rdi,rax
  cca631:	e8 64 09 00 00       	call   ccaf9a
  cca636:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  cca639:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  cca640:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca647:	be 00 00 00 00       	mov    esi,0x0
  cca64c:	48 89 c7             	mov    rdi,rax
  cca64f:	e8 6a 09 00 00       	call   ccafbe
  cca654:	e9 1b 01 00 00       	jmp    cca774
  cca659:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  cca660:	48 89 c7             	mov    rdi,rax
  cca663:	e8 e6 0c 00 00       	call   ccb34e
  cca668:	48 8b 00             	mov    rax,QWORD PTR [rax]
  cca66b:	48 89 c7             	mov    rdi,rax
  cca66e:	e8 8d f3 ff ff       	call   cc9a00
  cca673:	48 89 c3             	mov    rbx,rax
  cca676:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  cca67d:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  cca681:	48 89 d6             	mov    rsi,rdx
  cca684:	48 89 c7             	mov    rdi,rax
  cca687:	e8 c4 02 00 00       	call   cca950
  cca68c:	48 89 c1             	mov    rcx,rax
  cca68f:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca696:	48 89 da             	mov    rdx,rbx
  cca699:	48 89 ce             	mov    rsi,rcx
  cca69c:	48 89 c7             	mov    rdi,rax
  cca69f:	e8 fc a3 79 ff       	call   464aa0
  cca6a4:	84 c0                	test   al,al
  cca6a6:	74 69                	je     cca711
  cca6a8:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  cca6af:	48 89 c7             	mov    rdi,rax
  cca6b2:	e8 75 02 00 00       	call   cca92c
  cca6b7:	48 85 c0             	test   rax,rax
  cca6ba:	0f 94 c0             	sete   al
  cca6bd:	84 c0                	test   al,al
  cca6bf:	74 27                	je     cca6e8
  cca6c1:	48 8b 95 60 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa0]
  cca6c8:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  cca6cf:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca6d6:	be 00 00 00 00       	mov    esi,0x0
  cca6db:	48 89 c7             	mov    rdi,rax
  cca6de:	e8 db 08 00 00       	call   ccafbe
  cca6e3:	e9 8c 00 00 00       	jmp    cca774
  cca6e8:	48 8b 95 70 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x90]
  cca6ef:	48 8b 9d 70 ff ff ff 	mov    rbx,QWORD PTR [rbp-0x90]
  cca6f6:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  cca6fd:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca704:	48 89 de             	mov    rsi,rbx
  cca707:	48 89 c7             	mov    rdi,rax
  cca70a:	e8 af 08 00 00       	call   ccafbe
  cca70f:	eb 63                	jmp    cca774
  cca711:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  cca718:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  cca71f:	48 89 d6             	mov    rsi,rdx
  cca722:	48 89 c7             	mov    rdi,rax
  cca725:	e8 78 09 00 00       	call   ccb0a2
  cca72a:	48 89 c1             	mov    rcx,rax
  cca72d:	89 d0                	mov    eax,edx
  cca72f:	48 89 8d 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rcx
  cca736:	89 85 48 ff ff ff    	mov    DWORD PTR [rbp-0xb8],eax
  cca73c:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  cca743:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  cca747:	0f b6 85 48 ff ff ff 	movzx  eax,BYTE PTR [rbp-0xb8]
  cca74e:	88 45 d8             	mov    BYTE PTR [rbp-0x28],al
  cca751:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  cca755:	eb 1d                	jmp    cca774
  cca757:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  cca75e:	48 89 c2             	mov    rdx,rax
  cca761:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  cca765:	48 89 d6             	mov    rsi,rdx
  cca768:	48 89 c7             	mov    rdi,rax
  cca76b:	e8 38 f4 ff ff       	call   cc9ba8
  cca770:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  cca774:	48 81 c4 b0 00 00 00 	add    rsp,0xb0
  cca77b:	5b                   	pop    rbx
  cca77c:	41 5c                	pop    r12
  cca77e:	c9                   	leave
  cca77f:	c3                   	ret
