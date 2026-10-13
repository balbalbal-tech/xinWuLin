
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000053159a <_ZN16KPlayerSyncCheck21CheckSyncCampRelationEP4KNpc@@Base>:
  53159a:	55                   	push   rbp
  53159b:	48 89 e5             	mov    rbp,rsp
  53159e:	53                   	push   rbx
  53159f:	48 83 ec 58          	sub    rsp,0x58
  5315a3:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  5315a7:	48 89 75 a0          	mov    QWORD PTR [rbp-0x60],rsi
  5315ab:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5315af:	48 8b 80 a0 01 00 00 	mov    rax,QWORD PTR [rax+0x1a0]
  5315b6:	48 85 c0             	test   rax,rax
  5315b9:	0f 84 f9 01 00 00    	je     5317b8 <_ZN16KPlayerSyncCheck21CheckSyncCampRelationEP4KNpc@@Base+0x21e>
  5315bf:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5315c3:	48 8b 80 a0 01 00 00 	mov    rax,QWORD PTR [rax+0x1a0]
  5315ca:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5315d0:	85 c0                	test   eax,eax
  5315d2:	0f 88 e3 01 00 00    	js     5317bb <_ZN16KPlayerSyncCheck21CheckSyncCampRelationEP4KNpc@@Base+0x221>
  5315d8:	48 8b 05 e9 ce 95 01 	mov    rax,QWORD PTR [rip+0x195cee9]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5315df:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  5315e6:	48 85 c0             	test   rax,rax
  5315e9:	0f 84 cf 01 00 00    	je     5317be <_ZN16KPlayerSyncCheck21CheckSyncCampRelationEP4KNpc@@Base+0x224>
  5315ef:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5315f3:	48 05 50 01 00 00    	add    rax,0x150
  5315f9:	48 89 c7             	mov    rdi,rax
  5315fc:	e8 b5 7c 00 00       	call   5392b6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79e8>
  531601:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  531605:	e9 7b 01 00 00       	jmp    531785 <_ZN16KPlayerSyncCheck21CheckSyncCampRelationEP4KNpc@@Base+0x1eb>
  53160a:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  53160e:	48 89 c7             	mov    rdi,rax
  531611:	e8 6e 7d 00 00       	call   539384 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ab6>
  531616:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  53161c:	f7 d0                	not    eax
  53161e:	c1 e8 1f             	shr    eax,0x1f
  531621:	84 c0                	test   al,al
  531623:	0f 84 4b 01 00 00    	je     531774 <_ZN16KPlayerSyncCheck21CheckSyncCampRelationEP4KNpc@@Base+0x1da>
  531629:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  53162d:	48 89 c7             	mov    rdi,rax
  531630:	e8 4f 7d 00 00       	call   539384 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ab6>
  531635:	48 89 c6             	mov    rsi,rax
  531638:	48 8b 05 89 ce 95 01 	mov    rax,QWORD PTR [rip+0x195ce89]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  53163f:	48 8d b8 f0 2c 17 00 	lea    rdi,[rax+0x172cf0]
  531646:	e8 01 1c 43 00       	call   96324c <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x34f61>
  53164b:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  53164f:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  531653:	48 89 c7             	mov    rdi,rax
  531656:	e8 29 7d 00 00       	call   539384 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ab6>
  53165b:	48 83 c0 40          	add    rax,0x40
  53165f:	48 89 c6             	mov    rsi,rax
  531662:	48 8b 05 5f ce 95 01 	mov    rax,QWORD PTR [rip+0x195ce5f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  531669:	48 8d b8 f0 2c 17 00 	lea    rdi,[rax+0x172cf0]
  531670:	e8 d7 1b 43 00       	call   96324c <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x34f61>
  531675:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  531679:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  53167e:	74 2e                	je     5316ae <_ZN16KPlayerSyncCheck21CheckSyncCampRelationEP4KNpc@@Base+0x114>
  531680:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  531685:	74 27                	je     5316ae <_ZN16KPlayerSyncCheck21CheckSyncCampRelationEP4KNpc@@Base+0x114>
  531687:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  53168b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  53168f:	48 89 c6             	mov    rsi,rax
  531692:	48 8b 05 2f ce 95 01 	mov    rax,QWORD PTR [rip+0x195ce2f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  531699:	48 8d b8 b0 2f 1a 00 	lea    rdi,[rax+0x1a2fb0]
  5316a0:	e8 b3 8c 43 00       	call   96a358 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c06d>
  5316a5:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5316a8:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  5316ac:	75 07                	jne    5316b5 <_ZN16KPlayerSyncCheck21CheckSyncCampRelationEP4KNpc@@Base+0x11b>
  5316ae:	b8 01 00 00 00       	mov    eax,0x1
  5316b3:	eb 05                	jmp    5316ba <_ZN16KPlayerSyncCheck21CheckSyncCampRelationEP4KNpc@@Base+0x120>
  5316b5:	b8 00 00 00 00       	mov    eax,0x0
  5316ba:	84 c0                	test   al,al
  5316bc:	74 07                	je     5316c5 <_ZN16KPlayerSyncCheck21CheckSyncCampRelationEP4KNpc@@Base+0x12b>
  5316be:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  5316c5:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  5316c9:	48 89 c7             	mov    rdi,rax
  5316cc:	e8 b3 7c 00 00       	call   539384 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ab6>
  5316d1:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5316d7:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  5316da:	0f 95 c0             	setne  al
  5316dd:	84 c0                	test   al,al
  5316df:	0f 84 8f 00 00 00    	je     531774 <_ZN16KPlayerSyncCheck21CheckSyncCampRelationEP4KNpc@@Base+0x1da>
  5316e5:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  5316e9:	48 89 c7             	mov    rdi,rax
  5316ec:	e8 93 7c 00 00       	call   539384 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ab6>
  5316f1:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5316f4:	89 90 80 00 00 00    	mov    DWORD PTR [rax+0x80],edx
  5316fa:	c6 45 b0 88          	mov    BYTE PTR [rbp-0x50],0x88
  5316fe:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  531702:	48 89 c7             	mov    rdi,rax
  531705:	e8 7a 7c 00 00       	call   539384 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ab6>
  53170a:	48 89 c7             	mov    rdi,rax
  53170d:	e8 d7 4f a2 00       	call   f566e9 <_ZN17KStateChessConfigD1Ev@@Base+0x2823>
  531712:	89 45 b1             	mov    DWORD PTR [rbp-0x4f],eax
  531715:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  531719:	48 89 c7             	mov    rdi,rax
  53171c:	e8 63 7c 00 00       	call   539384 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ab6>
  531721:	48 83 c0 40          	add    rax,0x40
  531725:	48 89 c7             	mov    rdi,rax
  531728:	e8 bc 4f a2 00       	call   f566e9 <_ZN17KStateChessConfigD1Ev@@Base+0x2823>
  53172d:	89 45 b5             	mov    DWORD PTR [rbp-0x4b],eax
  531730:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  531734:	48 89 c7             	mov    rdi,rax
  531737:	e8 48 7c 00 00       	call   539384 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ab6>
  53173c:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  531742:	89 45 b9             	mov    DWORD PTR [rbp-0x47],eax
  531745:	48 8b 05 7c cd 95 01 	mov    rax,QWORD PTR [rip+0x195cd7c]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  53174c:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  531753:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  531757:	48 8b 92 a0 01 00 00 	mov    rdx,QWORD PTR [rdx+0x1a0]
  53175e:	8b 8a fc 02 00 00    	mov    ecx,DWORD PTR [rdx+0x2fc]
  531764:	48 8d 5d b0          	lea    rbx,[rbp-0x50]
  531768:	ba 0d 00 00 00       	mov    edx,0xd
  53176d:	48 89 de             	mov    rsi,rbx
  531770:	89 cf                	mov    edi,ecx
  531772:	ff d0                	call   rax
  531774:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  531778:	be 00 00 00 00       	mov    esi,0x0
  53177d:	48 89 c7             	mov    rdi,rax
  531780:	e8 bd 7b 00 00       	call   539342 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7a74>
  531785:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531789:	48 05 50 01 00 00    	add    rax,0x150
  53178f:	48 89 c7             	mov    rdi,rax
  531792:	e8 45 7b 00 00       	call   5392dc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7a0e>
  531797:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  53179b:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  53179f:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  5317a3:	48 89 d6             	mov    rsi,rdx
  5317a6:	48 89 c7             	mov    rdi,rax
  5317a9:	e8 57 7b 00 00       	call   539305 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7a37>
  5317ae:	84 c0                	test   al,al
  5317b0:	0f 85 54 fe ff ff    	jne    53160a <_ZN16KPlayerSyncCheck21CheckSyncCampRelationEP4KNpc@@Base+0x70>
  5317b6:	eb 07                	jmp    5317bf <_ZN16KPlayerSyncCheck21CheckSyncCampRelationEP4KNpc@@Base+0x225>
  5317b8:	90                   	nop
  5317b9:	eb 04                	jmp    5317bf <_ZN16KPlayerSyncCheck21CheckSyncCampRelationEP4KNpc@@Base+0x225>
  5317bb:	90                   	nop
  5317bc:	eb 01                	jmp    5317bf <_ZN16KPlayerSyncCheck21CheckSyncCampRelationEP4KNpc@@Base+0x225>
  5317be:	90                   	nop
  5317bf:	48 83 c4 58          	add    rsp,0x58
  5317c3:	5b                   	pop    rbx
  5317c4:	c9                   	leave
  5317c5:	c3                   	ret
