
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006d1478 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x716e>:
  6d1478:	55                                              	push   rbp
  6d1479:	48 89 e5                                        	mov    rbp,rsp
  6d147c:	53                                              	push   rbx
  6d147d:	48 83 ec 68                                     	sub    rsp,0x68
  6d1481:	48 89 7d b8                                     	mov    QWORD PTR [rbp-0x48],rdi
  6d1485:	48 89 75 b0                                     	mov    QWORD PTR [rbp-0x50],rsi
  6d1489:	89 55 ac                                        	mov    DWORD PTR [rbp-0x54],edx
  6d148c:	48 89 4d a0                                     	mov    QWORD PTR [rbp-0x60],rcx
  6d1490:	4c 89 45 98                                     	mov    QWORD PTR [rbp-0x68],r8
  6d1494:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  6d1498:	48 05 c8 00 00 00                               	add    rax,0xc8
  6d149e:	48 89 c7                                        	mov    rdi,rax
  6d14a1:	e8 02 0f e2 ff                                  	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  6d14a6:	48 89 45 e0                                     	mov    QWORD PTR [rbp-0x20],rax
  6d14aa:	e9 ff 00 00 00                                  	jmp    6d15ae <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x72a4>
  6d14af:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  6d14b3:	8b 40 18                                        	mov    eax,DWORD PTR [rax+0x18]
  6d14b6:	89 45 e8                                        	mov    DWORD PTR [rbp-0x18],eax
  6d14b9:	48 8b 05 08 d0 7b 01                            	mov    rax,QWORD PTR [rip+0x17bd008]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6d14c0:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  6d14c7:	8b 55 e8                                        	mov    edx,DWORD PTR [rbp-0x18]
  6d14ca:	89 d6                                           	mov    esi,edx
  6d14cc:	48 89 c7                                        	mov    rdi,rax
  6d14cf:	e8 68 3a e0 ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  6d14d4:	48 89 45 d0                                     	mov    QWORD PTR [rbp-0x30],rax
  6d14d8:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  6d14dc:	8b 90 78 01 00 00                               	mov    edx,DWORD PTR [rax+0x178]
  6d14e2:	48 8b 05 df cf 7b 01                            	mov    rax,QWORD PTR [rip+0x17bcfdf]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6d14e9:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  6d14f0:	89 d6                                           	mov    esi,edx
  6d14f2:	48 89 c7                                        	mov    rdi,rax
  6d14f5:	e8 34 9f de ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  6d14fa:	48 89 45 c8                                     	mov    QWORD PTR [rbp-0x38],rax
  6d14fe:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  6d1502:	8b 80 fc 02 00 00                               	mov    eax,DWORD PTR [rax+0x2fc]
  6d1508:	85 c0                                           	test   eax,eax
  6d150a:	78 15                                           	js     6d1521 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7217>
  6d150c:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  6d1510:	be 04 00 00 00                                  	mov    esi,0x4
  6d1515:	48 89 c7                                        	mov    rdi,rax
  6d1518:	e8 9b 34 e0 ff                                  	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  6d151d:	85 c0                                           	test   eax,eax
  6d151f:	74 0a                                           	je     6d152b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7221>
  6d1521:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  6d1525:	48 3b 45 98                                     	cmp    rax,QWORD PTR [rbp-0x68]
  6d1529:	75 07                                           	jne    6d1532 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7228>
  6d152b:	b8 01 00 00 00                                  	mov    eax,0x1
  6d1530:	eb 05                                           	jmp    6d1537 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x722d>
  6d1532:	b8 00 00 00 00                                  	mov    eax,0x0
  6d1537:	84 c0                                           	test   al,al
  6d1539:	74 54                                           	je     6d158f <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7285>
  6d153b:	48 8b 55 b0                                     	mov    rdx,QWORD PTR [rbp-0x50]
  6d153f:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  6d1543:	0f b6 00                                        	movzx  eax,BYTE PTR [rax]
  6d1546:	0f b6 c0                                        	movzx  eax,al
  6d1549:	48 8b 5d c8                                     	mov    rbx,QWORD PTR [rbp-0x38]
  6d154d:	48 8b 4d 98                                     	mov    rcx,QWORD PTR [rbp-0x68]
  6d1551:	49 89 d8                                        	mov    r8,rbx
  6d1554:	89 c6                                           	mov    esi,eax
  6d1556:	48 8b 05 8b b4 7b 01                            	mov    rax,QWORD PTR [rip+0x17bb48b]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  6d155d:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  6d1564:	e8 17 ee f7 ff                                  	call   650380 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x5860>
  6d1569:	48 8b 05 58 cf 7b 01                            	mov    rax,QWORD PTR [rip+0x17bcf58]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6d1570:	48 8b 80 20 0b 13 00                            	mov    rax,QWORD PTR [rax+0x130b20]
  6d1577:	8b 55 ac                                        	mov    edx,DWORD PTR [rbp-0x54]
  6d157a:	48 8b 4d d0                                     	mov    rcx,QWORD PTR [rbp-0x30]
  6d157e:	8b 89 fc 02 00 00                               	mov    ecx,DWORD PTR [rcx+0x2fc]
  6d1584:	48 8b 5d b0                                     	mov    rbx,QWORD PTR [rbp-0x50]
  6d1588:	48 89 de                                        	mov    rsi,rbx
  6d158b:	89 cf                                           	mov    edi,ecx
  6d158d:	ff d0                                           	call   rax
  6d158f:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  6d1593:	8b 00                                           	mov    eax,DWORD PTR [rax]
  6d1595:	8d 50 ff                                        	lea    edx,[rax-0x1]
  6d1598:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  6d159c:	89 10                                           	mov    DWORD PTR [rax],edx
  6d159e:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  6d15a2:	48 89 c7                                        	mov    rdi,rax
  6d15a5:	e8 62 0d e2 ff                                  	call   4f230c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x948a>
  6d15aa:	48 89 45 e0                                     	mov    QWORD PTR [rbp-0x20],rax
  6d15ae:	48 83 7d e0 00                                  	cmp    QWORD PTR [rbp-0x20],0x0
  6d15b3:	74 11                                           	je     6d15c6 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x72bc>
  6d15b5:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  6d15b9:	8b 00                                           	mov    eax,DWORD PTR [rax]
  6d15bb:	85 c0                                           	test   eax,eax
  6d15bd:	7e 07                                           	jle    6d15c6 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x72bc>
  6d15bf:	b8 01 00 00 00                                  	mov    eax,0x1
  6d15c4:	eb 05                                           	jmp    6d15cb <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x72c1>
  6d15c6:	b8 00 00 00 00                                  	mov    eax,0x0
  6d15cb:	84 c0                                           	test   al,al
  6d15cd:	0f 85 dc fe ff ff                               	jne    6d14af <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x71a5>
  6d15d3:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  6d15d7:	48 05 f8 00 00 00                               	add    rax,0xf8
  6d15dd:	48 89 c7                                        	mov    rdi,rax
  6d15e0:	e8 c3 0d e2 ff                                  	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  6d15e5:	48 89 45 e0                                     	mov    QWORD PTR [rbp-0x20],rax
  6d15e9:	e9 8a 00 00 00                                  	jmp    6d1678 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x736e>
  6d15ee:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  6d15f2:	8b 40 18                                        	mov    eax,DWORD PTR [rax+0x18]
  6d15f5:	89 45 ec                                        	mov    DWORD PTR [rbp-0x14],eax
  6d15f8:	48 8b 05 c9 ce 7b 01                            	mov    rax,QWORD PTR [rip+0x17bcec9]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6d15ff:	48 8b 80 a8 07 13 00                            	mov    rax,QWORD PTR [rax+0x1307a8]
  6d1606:	8b 55 ec                                        	mov    edx,DWORD PTR [rbp-0x14]
  6d1609:	89 d6                                           	mov    esi,edx
  6d160b:	48 89 c7                                        	mov    rdi,rax
  6d160e:	e8 cd 3d e0 ff                                  	call   4d53e0 <_ZN9KBlueBossD1Ev@@Base+0x8fa>
  6d1613:	48 89 45 d8                                     	mov    QWORD PTR [rbp-0x28],rax
  6d1617:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d161b:	8b 80 50 01 00 00                               	mov    eax,DWORD PTR [rax+0x150]
  6d1621:	85 c0                                           	test   eax,eax
  6d1623:	78 34                                           	js     6d1659 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x734f>
  6d1625:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d1629:	8b 80 98 01 00 00                               	mov    eax,DWORD PTR [rax+0x198]
  6d162f:	85 c0                                           	test   eax,eax
  6d1631:	74 26                                           	je     6d1659 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x734f>
  6d1633:	48 8b 05 8e ce 7b 01                            	mov    rax,QWORD PTR [rip+0x17bce8e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6d163a:	48 8b 80 20 0b 13 00                            	mov    rax,QWORD PTR [rax+0x130b20]
  6d1641:	8b 55 ac                                        	mov    edx,DWORD PTR [rbp-0x54]
  6d1644:	48 8b 4d d8                                     	mov    rcx,QWORD PTR [rbp-0x28]
  6d1648:	8b 89 50 01 00 00                               	mov    ecx,DWORD PTR [rcx+0x150]
  6d164e:	48 8b 5d b0                                     	mov    rbx,QWORD PTR [rbp-0x50]
  6d1652:	48 89 de                                        	mov    rsi,rbx
  6d1655:	89 cf                                           	mov    edi,ecx
  6d1657:	ff d0                                           	call   rax
  6d1659:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  6d165d:	8b 00                                           	mov    eax,DWORD PTR [rax]
  6d165f:	8d 50 ff                                        	lea    edx,[rax-0x1]
  6d1662:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  6d1666:	89 10                                           	mov    DWORD PTR [rax],edx
  6d1668:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  6d166c:	48 89 c7                                        	mov    rdi,rax
  6d166f:	e8 98 0c e2 ff                                  	call   4f230c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x948a>
  6d1674:	48 89 45 e0                                     	mov    QWORD PTR [rbp-0x20],rax
  6d1678:	48 83 7d e0 00                                  	cmp    QWORD PTR [rbp-0x20],0x0
  6d167d:	74 11                                           	je     6d1690 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7386>
  6d167f:	48 8b 45 a0                                     	mov    rax,QWORD PTR [rbp-0x60]
  6d1683:	8b 00                                           	mov    eax,DWORD PTR [rax]
  6d1685:	85 c0                                           	test   eax,eax
  6d1687:	7e 07                                           	jle    6d1690 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7386>
  6d1689:	b8 01 00 00 00                                  	mov    eax,0x1
  6d168e:	eb 05                                           	jmp    6d1695 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x738b>
  6d1690:	b8 00 00 00 00                                  	mov    eax,0x0
  6d1695:	84 c0                                           	test   al,al
  6d1697:	0f 85 51 ff ff ff                               	jne    6d15ee <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x72e4>
  6d169d:	48 83 c4 68                                     	add    rsp,0x68
  6d16a1:	5b                                              	pop    rbx
  6d16a2:	c9                                              	leave
  6d16a3:	c3                                              	ret
