Disassembly of section .text:

000000000048645e:
  48645e:	55                   	push   rbp
  48645f:	48 89 e5             	mov    rbp,rsp
  486462:	53                   	push   rbx
  486463:	48 83 ec 68          	sub    rsp,0x68
  486467:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  48646b:	c7 45 b8 00 00 00 00 	mov    DWORD PTR [rbp-0x48],0x0
  486472:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  486476:	48 8b 90 f8 00 00 00 	mov    rdx,QWORD PTR [rax+0xf8]
  48647d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  486481:	8b 80 00 01 00 00    	mov    eax,DWORD PTR [rax+0x100]
  486487:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  48648b:	48 8d 99 b0 00 00 00 	lea    rbx,[rcx+0xb0]
  486492:	48 8d 4d b8          	lea    rcx,[rbp-0x48]
  486496:	89 c6                	mov    esi,eax
  486498:	48 89 df             	mov    rdi,rbx
  48649b:	e8 a2 56 02 00       	call   4abb42
  4864a0:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  4864a3:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  4864a7:	0f 84 cf 03 00 00    	je     48687c
  4864ad:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4864b0:	85 c0                	test   eax,eax
  4864b2:	0f 84 c7 03 00 00    	je     48687f
  4864b8:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  4864bc:	48 8b 80 f8 00 00 00 	mov    rax,QWORD PTR [rax+0xf8]
  4864c3:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  4864c7:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  4864cb:	48 8b 80 f8 00 00 00 	mov    rax,QWORD PTR [rax+0xf8]
  4864d2:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  4864d5:	48 63 d2             	movsxd rdx,edx
  4864d8:	48 c1 e2 04          	shl    rdx,0x4
  4864dc:	48 01 d0             	add    rax,rdx
  4864df:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  4864e3:	e9 7c 03 00 00       	jmp    486864
  4864e8:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  4864ec:	8b 00                	mov    eax,DWORD PTR [rax]
  4864ee:	25 00 00 80 00       	and    eax,0x800000
  4864f3:	85 c0                	test   eax,eax
  4864f5:	74 26                	je     48651d
  4864f7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  4864fb:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  4864ff:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  486503:	48 8d 55 b4          	lea    rdx,[rbp-0x4c]
  486507:	48 89 ce             	mov    rsi,rcx
  48650a:	48 89 c7             	mov    rdi,rax
  48650d:	e8 70 5d 01 00       	call   49c282
  486512:	83 f0 01             	xor    eax,0x1
  486515:	84 c0                	test   al,al
  486517:	0f 85 3e 03 00 00    	jne    48685b
  48651d:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  486521:	8b 00                	mov    eax,DWORD PTR [rax]
  486523:	83 e0 01             	and    eax,0x1
  486526:	85 c0                	test   eax,eax
  486528:	0f 84 30 03 00 00    	je     48685e
  48652e:	48 c7 45 a8 00 00 00 	mov    QWORD PTR [rbp-0x58],0x0
  486535:	00 
  486536:	eb 01                	jmp    486539
  486538:	90                   	nop
  486539:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  48653d:	48 85 c0             	test   rax,rax
  486540:	74 1f                	je     486561
  486542:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  486546:	48 8b 00             	mov    rax,QWORD PTR [rax]
  486549:	48 83 c0 10          	add    rax,0x10
  48654d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  486550:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  486554:	48 89 d7             	mov    rdi,rdx
  486557:	ff d0                	call   rax
  486559:	48 c7 45 a8 00 00 00 	mov    QWORD PTR [rbp-0x58],0x0
  486560:	00 
  486561:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  486566:	0f 84 b8 02 00 00    	je     486824
  48656c:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  486570:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  486574:	48 85 c0             	test   rax,rax
  486577:	0f 84 aa 02 00 00    	je     486827
  48657d:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  486581:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  486585:	48 8b 00             	mov    rax,QWORD PTR [rax]
  486588:	48 83 c0 58          	add    rax,0x58
  48658c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  48658f:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  486593:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
  486597:	48 89 d7             	mov    rdi,rdx
  48659a:	ff d0                	call   rax
  48659c:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  48659f:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  4865a2:	3d 3f 42 0f 00       	cmp    eax,0xf423f
  4865a7:	75 41                	jne    4865ea
  4865a9:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  4865ad:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4865b1:	48 85 c0             	test   rax,rax
  4865b4:	0f 84 70 02 00 00    	je     48682a
  4865ba:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  4865be:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4865c2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4865c5:	48 83 c0 10          	add    rax,0x10
  4865c9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4865cc:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  4865d0:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
  4865d4:	48 89 d7             	mov    rdi,rdx
  4865d7:	ff d0                	call   rax
  4865d9:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  4865dd:	48 c7 40 08 00 00 00 	mov    QWORD PTR [rax+0x8],0x0
  4865e4:	00 
  4865e5:	e9 47 02 00 00       	jmp    486831
  4865ea:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  4865ed:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  4865f1:	89 d6                	mov    esi,edx
  4865f3:	48 89 c7             	mov    rdi,rax
  4865f6:	e8 37 83 00 00       	call   48e932
  4865fb:	85 c0                	test   eax,eax
  4865fd:	0f 94 c0             	sete   al
  486600:	84 c0                	test   al,al
  486602:	74 1e                	je     486622
  486604:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  486607:	89 c2                	mov    edx,eax
  486609:	be fb ad 35 01       	mov    esi,0x135adfb
  48660e:	bf 03 00 00 00       	mov    edi,0x3
  486613:	b8 00 00 00 00       	mov    eax,0x0
  486618:	e8 7f 9c ad 00       	call   f6029c
  48661d:	e9 0f 02 00 00       	jmp    486831
  486622:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  486626:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  48662a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  48662d:	48 83 c0 38          	add    rax,0x38
  486631:	48 8b 00             	mov    rax,QWORD PTR [rax]
  486634:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  486638:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
  48663c:	48 8d 4d a8          	lea    rcx,[rbp-0x58]
  486640:	48 89 ce             	mov    rsi,rcx
  486643:	48 89 d7             	mov    rdi,rdx
  486646:	ff d0                	call   rax
  486648:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  48664b:	83 7d bc fe          	cmp    DWORD PTR [rbp-0x44],0xfffffffe
  48664f:	0f 84 d8 01 00 00    	je     48682d
  486655:	83 7d bc ff          	cmp    DWORD PTR [rbp-0x44],0xffffffff
  486659:	75 31                	jne    48668c
  48665b:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  48665e:	89 c2                	mov    edx,eax
  486660:	be 18 ae 35 01       	mov    esi,0x135ae18
  486665:	bf 03 00 00 00       	mov    edi,0x3
  48666a:	b8 00 00 00 00       	mov    eax,0x0
  48666f:	e8 28 9c ad 00       	call   f6029c
  486674:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  486677:	89 c2                	mov    edx,eax
  486679:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  48667d:	89 d6                	mov    esi,edx
  48667f:	48 89 c7             	mov    rdi,rax
  486682:	e8 5d fd ff ff       	call   4863e4
  486687:	e9 a5 01 00 00       	jmp    486831
  48668c:	83 7d bc fd          	cmp    DWORD PTR [rbp-0x44],0xfffffffd
  486690:	0f 85 ba 00 00 00    	jne    486750
  486696:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  486699:	89 c2                	mov    edx,eax
  48669b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  48669f:	89 d6                	mov    esi,edx
  4866a1:	48 89 c7             	mov    rdi,rax
  4866a4:	e8 d5 fc ff ff       	call   48637e
  4866a9:	48 89 c2             	mov    rdx,rax
  4866ac:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  4866af:	48 89 d1             	mov    rcx,rdx
  4866b2:	89 c2                	mov    edx,eax
  4866b4:	be 48 ae 35 01       	mov    esi,0x135ae48
  4866b9:	bf 04 00 00 01       	mov    edi,0x1000004
  4866be:	b8 00 00 00 00       	mov    eax,0x0
  4866c3:	e8 d4 9b ad 00       	call   f6029c
  4866c8:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  4866cb:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  4866cf:	89 d6                	mov    esi,edx
  4866d1:	48 89 c7             	mov    rdi,rax
  4866d4:	e8 af 50 fd ff       	call   45b788
  4866d9:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4866dc:	48 c7 45 e8 a1 ae 35 	mov    QWORD PTR [rbp-0x18],0x135aea1
  4866e3:	01 
  4866e4:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  4866e8:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4866eb:	48 63 d0             	movsxd rdx,eax
  4866ee:	48 8b 05 8b 52 ad 01 	mov    rax,QWORD PTR [rip+0x1ad528b]        # 1f5b980
  4866f5:	be 40 00 00 00       	mov    esi,0x40
  4866fa:	48 89 c7             	mov    rdi,rax
  4866fd:	e8 14 03 1f 00       	call   676a16
  486702:	c6 45 a0 32          	mov    BYTE PTR [rbp-0x60],0x32
  486706:	c6 45 a1 20          	mov    BYTE PTR [rbp-0x5f],0x20
  48670a:	c7 45 a2 00 00 00 00 	mov    DWORD PTR [rbp-0x5e],0x0
  486711:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  486714:	48 8d 4d a0          	lea    rcx,[rbp-0x60]
  486718:	ba 06 00 00 00       	mov    edx,0x6
  48671d:	48 89 ce             	mov    rsi,rcx
  486720:	89 c7                	mov    edi,eax
  486722:	e8 cd f6 ff ff       	call   485df4
  486727:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  48672a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  48672e:	89 d6                	mov    esi,edx
  486730:	48 89 c7             	mov    rdi,rax
  486733:	e8 04 fd ff ff       	call   48643c
  486738:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  48673b:	89 c2                	mov    edx,eax
  48673d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  486741:	89 d6                	mov    esi,edx
  486743:	48 89 c7             	mov    rdi,rax
  486746:	e8 99 fc ff ff       	call   4863e4
  48674b:	e9 e1 00 00 00       	jmp    486831
  486750:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  486754:	48 8b 00             	mov    rax,QWORD PTR [rax]
  486757:	48 83 c0 18          	add    rax,0x18
  48675b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  48675e:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  486762:	48 89 d7             	mov    rdi,rdx
  486765:	ff d0                	call   rax
  486767:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  48676b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  48676f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  486772:	48 83 c0 20          	add    rax,0x20
  486776:	48 8b 00             	mov    rax,QWORD PTR [rax]
  486779:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  48677d:	48 89 d7             	mov    rdi,rdx
  486780:	ff d0                	call   rax
  486782:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  486785:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  486789:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  48678c:	0f b6 c0             	movzx  eax,al
  48678f:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  486792:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  486796:	78 09                	js     4867a1
  486798:	81 7d dc ff 00 00 00 	cmp    DWORD PTR [rbp-0x24],0xff
  48679f:	7e 1b                	jle    4867bc
  4867a1:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  4867a4:	89 c2                	mov    edx,eax
  4867a6:	be b8 ae 35 01       	mov    esi,0x135aeb8
  4867ab:	bf 03 00 00 00       	mov    edi,0x3
  4867b0:	b8 00 00 00 00       	mov    eax,0x0
  4867b5:	e8 e2 9a ad 00       	call   f6029c
  4867ba:	eb 75                	jmp    486831
  4867bc:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  4867bf:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  4867c2:	48 98                	cdqe
  4867c4:	48 05 00 01 00 00    	add    rax,0x100
  4867ca:	8b 04 85 20 ba f5 01 	mov    eax,DWORD PTR [rax*4+0x1f5ba20]
  4867d1:	03 45 d8             	add    eax,DWORD PTR [rbp-0x28]
  4867d4:	48 63 d2             	movsxd rdx,edx
  4867d7:	48 81 c2 00 01 00 00 	add    rdx,0x100
  4867de:	89 04 95 20 ba f5 01 	mov    DWORD PTR [rdx*4+0x1f5ba20],eax
  4867e5:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  4867e8:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  4867ec:	89 d6                	mov    esi,edx
  4867ee:	48 89 c7             	mov    rdi,rax
  4867f1:	e8 c0 52 01 00       	call   49bab6
  4867f6:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  4867f9:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  4867fc:	8b 5d b4             	mov    ebx,DWORD PTR [rbp-0x4c]
  4867ff:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  486803:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  486807:	89 de                	mov    esi,ebx
  486809:	48 89 c7             	mov    rdi,rax
  48680c:	e8 83 00 00 00       	call   486894
  486811:	83 f0 01             	xor    eax,0x1
  486814:	84 c0                	test   al,al
  486816:	75 18                	jne    486830
  486818:	83 7d e0 1e          	cmp    DWORD PTR [rbp-0x20],0x1e
  48681c:	0f 8e 16 fd ff ff    	jle    486538
  486822:	eb 0d                	jmp    486831
  486824:	90                   	nop
  486825:	eb 0a                	jmp    486831
  486827:	90                   	nop
  486828:	eb 07                	jmp    486831
  48682a:	90                   	nop
  48682b:	eb 04                	jmp    486831
  48682d:	90                   	nop
  48682e:	eb 01                	jmp    486831
  486830:	90                   	nop
  486831:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  486835:	48 85 c0             	test   rax,rax
  486838:	74 25                	je     48685f
  48683a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  48683e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  486841:	48 83 c0 10          	add    rax,0x10
  486845:	48 8b 00             	mov    rax,QWORD PTR [rax]
  486848:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  48684c:	48 89 d7             	mov    rdi,rdx
  48684f:	ff d0                	call   rax
  486851:	48 c7 45 a8 00 00 00 	mov    QWORD PTR [rbp-0x58],0x0
  486858:	00 
  486859:	eb 04                	jmp    48685f
  48685b:	90                   	nop
  48685c:	eb 01                	jmp    48685f
  48685e:	90                   	nop
  48685f:	48 83 45 c0 10       	add    QWORD PTR [rbp-0x40],0x10
  486864:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  486868:	48 3b 45 c8          	cmp    rax,QWORD PTR [rbp-0x38]
  48686c:	0f 92 c0             	setb   al
  48686f:	84 c0                	test   al,al
  486871:	0f 85 71 fc ff ff    	jne    4864e8
  486877:	e9 ef fb ff ff       	jmp    48646b
  48687c:	90                   	nop
  48687d:	eb 01                	jmp    486880
  48687f:	90                   	nop
  486880:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  486884:	48 89 c7             	mov    rdi,rax
  486887:	e8 ba 4e 01 00       	call   49b746
  48688c:	48 83 c4 68          	add    rsp,0x68
  486890:	5b                   	pop    rbx
  486891:	c9                   	leave
  486892:	c3                   	ret
