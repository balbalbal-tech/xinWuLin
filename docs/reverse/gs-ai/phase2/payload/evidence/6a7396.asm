
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006a7396:
  6a7396:	55                   	push   rbp
  6a7397:	48 89 e5             	mov    rbp,rsp
  6a739a:	48 83 ec 50          	sub    rsp,0x50
  6a739e:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  6a73a2:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  6a73a5:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  6a73a9:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  6a73ac:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  6a73b3:	00 
  6a73b4:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6a73b8:	48 8d 35 0d d0 d0 00 	lea    rsi,[rip+0xd0d00d]        # 13b43cc
  6a73bf:	48 89 c7             	mov    rdi,rax
  6a73c2:	e8 41 3e da ff       	call   44b208
  6a73c7:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  6a73cb:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6a73ce:	83 f8 04             	cmp    eax,0x4
  6a73d1:	0f 84 f6 00 00 00    	je     6a74cd
  6a73d7:	83 f8 05             	cmp    eax,0x5
  6a73da:	0f 84 d4 01 00 00    	je     6a75b4
  6a73e0:	83 f8 03             	cmp    eax,0x3
  6a73e3:	0f 85 70 03 00 00    	jne    6a7759
  6a73e9:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6a73ec:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6a73f0:	48 63 d2             	movsxd rdx,edx
  6a73f3:	48 81 c2 60 07 00 00 	add    rdx,0x760
  6a73fa:	8b 44 90 04          	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  6a73fe:	83 f8 13             	cmp    eax,0x13
  6a7401:	0f 8f 55 03 00 00    	jg     6a775c
  6a7407:	8b 4d b4             	mov    ecx,DWORD PTR [rbp-0x4c]
  6a740a:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6a740d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6a7411:	48 63 d2             	movsxd rdx,edx
  6a7414:	48 81 c2 60 07 00 00 	add    rdx,0x760
  6a741b:	8b 44 90 04          	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  6a741f:	48 63 d0             	movsxd rdx,eax
  6a7422:	48 89 d0             	mov    rax,rdx
  6a7425:	48 c1 e0 03          	shl    rax,0x3
  6a7429:	48 01 d0             	add    rax,rdx
  6a742c:	48 c1 e0 03          	shl    rax,0x3
  6a7430:	48 63 d1             	movsxd rdx,ecx
  6a7433:	48 69 d2 a0 05 00 00 	imul   rdx,rdx,0x5a0
  6a743a:	48 01 d0             	add    rax,rdx
  6a743d:	48 05 d0 1d 00 00    	add    rax,0x1dd0
  6a7443:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  6a7447:	48 83 c0 08          	add    rax,0x8
  6a744b:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6a744f:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  6a7456:	eb 3d                	jmp    6a7495
  6a7458:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6a745b:	48 98                	cdqe
  6a745d:	48 89 c2             	mov    rdx,rax
  6a7460:	48 c1 e2 05          	shl    rdx,0x5
  6a7464:	48 8d 05 f5 e7 d0 00 	lea    rax,[rip+0xd0e7f5]        # 13b5c60
  6a746b:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6a746f:	48 89 c2             	mov    rdx,rax
  6a7472:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6a7476:	48 89 d6             	mov    rsi,rdx
  6a7479:	48 89 c7             	mov    rdi,rax
  6a747c:	e8 97 47 da ff       	call   44bc18
  6a7481:	85 c0                	test   eax,eax
  6a7483:	75 0c                	jne    6a7491
  6a7485:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a7489:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  6a748c:	89 50 3c             	mov    DWORD PTR [rax+0x3c],edx
  6a748f:	eb 0f                	jmp    6a74a0
  6a7491:	83 45 f4 01          	add    DWORD PTR [rbp-0xc],0x1
  6a7495:	83 7d f4 25          	cmp    DWORD PTR [rbp-0xc],0x25
  6a7499:	0f 9e c0             	setle  al
  6a749c:	84 c0                	test   al,al
  6a749e:	75 b8                	jne    6a7458
  6a74a0:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6a74a3:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  6a74a7:	48 63 c8             	movsxd rcx,eax
  6a74aa:	48 81 c1 60 07 00 00 	add    rcx,0x760
  6a74b1:	8b 54 8a 04          	mov    edx,DWORD PTR [rdx+rcx*4+0x4]
  6a74b5:	8d 4a 01             	lea    ecx,[rdx+0x1]
  6a74b8:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  6a74bc:	48 98                	cdqe
  6a74be:	48 05 60 07 00 00    	add    rax,0x760
  6a74c4:	89 4c 82 04          	mov    DWORD PTR [rdx+rax*4+0x4],ecx
  6a74c8:	e9 c9 01 00 00       	jmp    6a7696
  6a74cd:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6a74d0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6a74d4:	48 63 d2             	movsxd rdx,edx
  6a74d7:	48 81 c2 fc 24 00 00 	add    rdx,0x24fc
  6a74de:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6a74e2:	83 f8 13             	cmp    eax,0x13
  6a74e5:	0f 8f 74 02 00 00    	jg     6a775f
  6a74eb:	8b 4d b4             	mov    ecx,DWORD PTR [rbp-0x4c]
  6a74ee:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6a74f1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6a74f5:	48 63 d2             	movsxd rdx,edx
  6a74f8:	48 81 c2 fc 24 00 00 	add    rdx,0x24fc
  6a74ff:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6a7503:	48 63 d0             	movsxd rdx,eax
  6a7506:	48 89 d0             	mov    rax,rdx
  6a7509:	48 c1 e0 03          	shl    rax,0x3
  6a750d:	48 01 d0             	add    rax,rdx
  6a7510:	48 c1 e0 03          	shl    rax,0x3
  6a7514:	48 63 d1             	movsxd rdx,ecx
  6a7517:	48 69 d2 a0 05 00 00 	imul   rdx,rdx,0x5a0
  6a751e:	48 01 d0             	add    rax,rdx
  6a7521:	48 05 40 94 00 00    	add    rax,0x9440
  6a7527:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  6a752b:	48 83 c0 0c          	add    rax,0xc
  6a752f:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6a7533:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  6a753a:	eb 3d                	jmp    6a7579
  6a753c:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  6a753f:	48 98                	cdqe
  6a7541:	48 89 c2             	mov    rdx,rax
  6a7544:	48 c1 e2 06          	shl    rdx,0x6
  6a7548:	48 8d 05 d1 eb d0 00 	lea    rax,[rip+0xd0ebd1]        # 13b6120
  6a754f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6a7553:	48 89 c2             	mov    rdx,rax
  6a7556:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6a755a:	48 89 d6             	mov    rsi,rdx
  6a755d:	48 89 c7             	mov    rdi,rax
  6a7560:	e8 b3 46 da ff       	call   44bc18
  6a7565:	85 c0                	test   eax,eax
  6a7567:	75 0c                	jne    6a7575
  6a7569:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a756d:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  6a7570:	89 50 3c             	mov    DWORD PTR [rax+0x3c],edx
  6a7573:	eb 12                	jmp    6a7587
  6a7575:	83 45 f8 01          	add    DWORD PTR [rbp-0x8],0x1
  6a7579:	81 7d f8 41 02 00 00 	cmp    DWORD PTR [rbp-0x8],0x241
  6a7580:	0f 9e c0             	setle  al
  6a7583:	84 c0                	test   al,al
  6a7585:	75 b5                	jne    6a753c
  6a7587:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6a758a:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  6a758e:	48 63 c8             	movsxd rcx,eax
  6a7591:	48 81 c1 fc 24 00 00 	add    rcx,0x24fc
  6a7598:	8b 54 8a 08          	mov    edx,DWORD PTR [rdx+rcx*4+0x8]
  6a759c:	8d 4a 01             	lea    ecx,[rdx+0x1]
  6a759f:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  6a75a3:	48 98                	cdqe
  6a75a5:	48 05 fc 24 00 00    	add    rax,0x24fc
  6a75ab:	89 4c 82 08          	mov    DWORD PTR [rdx+rax*4+0x8],ecx
  6a75af:	e9 e2 00 00 00       	jmp    6a7696
  6a75b4:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6a75b7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6a75bb:	48 63 d2             	movsxd rdx,edx
  6a75be:	48 81 c2 98 42 00 00 	add    rdx,0x4298
  6a75c5:	8b 44 90 0c          	mov    eax,DWORD PTR [rax+rdx*4+0xc]
  6a75c9:	83 f8 13             	cmp    eax,0x13
  6a75cc:	0f 8f 90 01 00 00    	jg     6a7762
  6a75d2:	8b 4d b4             	mov    ecx,DWORD PTR [rbp-0x4c]
  6a75d5:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6a75d8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6a75dc:	48 63 d2             	movsxd rdx,edx
  6a75df:	48 81 c2 98 42 00 00 	add    rdx,0x4298
  6a75e6:	8b 44 90 0c          	mov    eax,DWORD PTR [rax+rdx*4+0xc]
  6a75ea:	48 63 d0             	movsxd rdx,eax
  6a75ed:	48 89 d0             	mov    rax,rdx
  6a75f0:	48 c1 e0 03          	shl    rax,0x3
  6a75f4:	48 01 d0             	add    rax,rdx
  6a75f7:	48 c1 e0 03          	shl    rax,0x3
  6a75fb:	48 63 d1             	movsxd rdx,ecx
  6a75fe:	48 69 d2 a0 05 00 00 	imul   rdx,rdx,0x5a0
  6a7605:	48 01 d0             	add    rax,rdx
  6a7608:	48 05 c0 0a 01 00    	add    rax,0x10ac0
  6a760e:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  6a7612:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6a7616:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  6a761d:	eb 43                	jmp    6a7662
  6a761f:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  6a7622:	48 98                	cdqe
  6a7624:	48 89 c2             	mov    rdx,rax
  6a7627:	48 c1 e2 06          	shl    rdx,0x6
  6a762b:	48 8d 05 6e 7b d1 00 	lea    rax,[rip+0xd17b6e]        # 13bf1a0
  6a7632:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6a7636:	48 89 c2             	mov    rdx,rax
  6a7639:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6a763d:	48 89 d6             	mov    rsi,rdx
  6a7640:	48 89 c7             	mov    rdi,rax
  6a7643:	e8 d0 45 da ff       	call   44bc18
  6a7648:	85 c0                	test   eax,eax
  6a764a:	75 12                	jne    6a765e
  6a764c:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  6a764f:	8d 90 42 02 00 00    	lea    edx,[rax+0x242]
  6a7655:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a7659:	89 50 3c             	mov    DWORD PTR [rax+0x3c],edx
  6a765c:	eb 0f                	jmp    6a766d
  6a765e:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  6a7662:	83 7d fc 3f          	cmp    DWORD PTR [rbp-0x4],0x3f
  6a7666:	0f 9e c0             	setle  al
  6a7669:	84 c0                	test   al,al
  6a766b:	75 b2                	jne    6a761f
  6a766d:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6a7670:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  6a7674:	48 63 c8             	movsxd rcx,eax
  6a7677:	48 81 c1 98 42 00 00 	add    rcx,0x4298
  6a767e:	8b 54 8a 0c          	mov    edx,DWORD PTR [rdx+rcx*4+0xc]
  6a7682:	8d 4a 01             	lea    ecx,[rdx+0x1]
  6a7685:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  6a7689:	48 98                	cdqe
  6a768b:	48 05 98 42 00 00    	add    rax,0x4298
  6a7691:	89 4c 82 0c          	mov    DWORD PTR [rdx+rax*4+0xc],ecx
  6a7695:	90                   	nop
  6a7696:	c7 45 f0 00 00 00 00 	mov    DWORD PTR [rbp-0x10],0x0
  6a769d:	eb 4f                	jmp    6a76ee
  6a769f:	48 8d 35 26 cd d0 00 	lea    rsi,[rip+0xd0cd26]        # 13b43cc
  6a76a6:	bf 00 00 00 00       	mov    edi,0x0
  6a76ab:	e8 58 3b da ff       	call   44b208
  6a76b0:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6a76b4:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  6a76b9:	74 2f                	je     6a76ea
  6a76bb:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a76bf:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6a76c2:	84 c0                	test   al,al
  6a76c4:	74 24                	je     6a76ea
  6a76c6:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a76ca:	48 89 c7             	mov    rdi,rax
  6a76cd:	e8 c6 3b da ff       	call   44b298
  6a76d2:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6a76d5:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  6a76d8:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a76dc:	48 63 d2             	movsxd rdx,edx
  6a76df:	48 8d 4a 04          	lea    rcx,[rdx+0x4]
  6a76e3:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6a76e6:	89 54 88 04          	mov    DWORD PTR [rax+rcx*4+0x4],edx
  6a76ea:	83 45 f0 01          	add    DWORD PTR [rbp-0x10],0x1
  6a76ee:	83 7d f0 09          	cmp    DWORD PTR [rbp-0x10],0x9
  6a76f2:	0f 9e c0             	setle  al
  6a76f5:	84 c0                	test   al,al
  6a76f7:	75 a6                	jne    6a769f
  6a76f9:	c7 45 f0 00 00 00 00 	mov    DWORD PTR [rbp-0x10],0x0
  6a7700:	eb 4a                	jmp    6a774c
  6a7702:	48 8d 35 c3 cc d0 00 	lea    rsi,[rip+0xd0ccc3]        # 13b43cc
  6a7709:	bf 00 00 00 00       	mov    edi,0x0
  6a770e:	e8 f5 3a da ff       	call   44b208
  6a7713:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6a7717:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  6a771c:	74 2a                	je     6a7748
  6a771e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a7722:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6a7725:	84 c0                	test   al,al
  6a7727:	74 1f                	je     6a7748
  6a7729:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a772d:	48 89 c7             	mov    rdi,rax
  6a7730:	e8 63 3b da ff       	call   44b298
  6a7735:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6a7738:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  6a773b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a773f:	48 63 d2             	movsxd rdx,edx
  6a7742:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  6a7745:	89 0c 90             	mov    DWORD PTR [rax+rdx*4],ecx
  6a7748:	83 45 f0 01          	add    DWORD PTR [rbp-0x10],0x1
  6a774c:	83 7d f0 04          	cmp    DWORD PTR [rbp-0x10],0x4
  6a7750:	0f 9e c0             	setle  al
  6a7753:	84 c0                	test   al,al
  6a7755:	75 ab                	jne    6a7702
  6a7757:	eb 0a                	jmp    6a7763
  6a7759:	90                   	nop
  6a775a:	eb 07                	jmp    6a7763
  6a775c:	90                   	nop
  6a775d:	eb 04                	jmp    6a7763
  6a775f:	90                   	nop
  6a7760:	eb 01                	jmp    6a7763
  6a7762:	90                   	nop
  6a7763:	c9                   	leave
  6a7764:	c3                   	ret
