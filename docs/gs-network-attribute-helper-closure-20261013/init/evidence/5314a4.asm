
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005314a4 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x4ee>:
  5314a4:	55                                              	push   rbp
  5314a5:	48 89 e5                                        	mov    rbp,rsp
  5314a8:	48 83 ec 40                                     	sub    rsp,0x40
  5314ac:	48 89 7d d8                                     	mov    QWORD PTR [rbp-0x28],rdi
  5314b0:	48 89 75 d0                                     	mov    QWORD PTR [rbp-0x30],rsi
  5314b4:	48 89 55 c8                                     	mov    QWORD PTR [rbp-0x38],rdx
  5314b8:	48 83 7d d0 00                                  	cmp    QWORD PTR [rbp-0x30],0x0
  5314bd:	0f 84 d1 00 00 00                               	je     531594 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x5de>
  5314c3:	48 83 7d c8 00                                  	cmp    QWORD PTR [rbp-0x38],0x0
  5314c8:	0f 84 c9 00 00 00                               	je     531597 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x5e1>
  5314ce:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5314d2:	48 05 50 01 00 00                               	add    rax,0x150
  5314d8:	48 89 c7                                        	mov    rdi,rax
  5314db:	e8 d6 7d 00 00                                  	call   5392b6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79e8>
  5314e0:	48 89 45 e0                                     	mov    QWORD PTR [rbp-0x20],rax
  5314e4:	eb 7b                                           	jmp    531561 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x5ab>
  5314e6:	48 8d 45 e0                                     	lea    rax,[rbp-0x20]
  5314ea:	48 89 c7                                        	mov    rdi,rax
  5314ed:	e8 92 7e 00 00                                  	call   539384 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ab6>
  5314f2:	48 8b 55 d0                                     	mov    rdx,QWORD PTR [rbp-0x30]
  5314f6:	48 89 d6                                        	mov    rsi,rdx
  5314f9:	48 89 c7                                        	mov    rdi,rax
  5314fc:	e8 17 a7 f1 ff                                  	call   44bc18 <strcmp@plt>
  531501:	85 c0                                           	test   eax,eax
  531503:	75 2a                                           	jne    53152f <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x579>
  531505:	48 8d 45 e0                                     	lea    rax,[rbp-0x20]
  531509:	48 89 c7                                        	mov    rdi,rax
  53150c:	e8 73 7e 00 00                                  	call   539384 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ab6>
  531511:	48 83 c0 40                                     	add    rax,0x40
  531515:	48 8b 55 c8                                     	mov    rdx,QWORD PTR [rbp-0x38]
  531519:	48 89 d6                                        	mov    rsi,rdx
  53151c:	48 89 c7                                        	mov    rdi,rax
  53151f:	e8 f4 a6 f1 ff                                  	call   44bc18 <strcmp@plt>
  531524:	85 c0                                           	test   eax,eax
  531526:	75 07                                           	jne    53152f <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x579>
  531528:	b8 01 00 00 00                                  	mov    eax,0x1
  53152d:	eb 05                                           	jmp    531534 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x57e>
  53152f:	b8 00 00 00 00                                  	mov    eax,0x0
  531534:	84 c0                                           	test   al,al
  531536:	74 18                                           	je     531550 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x59a>
  531538:	48 8d 45 e0                                     	lea    rax,[rbp-0x20]
  53153c:	48 89 c7                                        	mov    rdi,rax
  53153f:	e8 40 7e 00 00                                  	call   539384 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ab6>
  531544:	c7 80 80 00 00 00 ff ff ff ff                   	mov    DWORD PTR [rax+0x80],0xffffffff
  53154e:	eb 48                                           	jmp    531598 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x5e2>
  531550:	48 8d 45 e0                                     	lea    rax,[rbp-0x20]
  531554:	be 00 00 00 00                                  	mov    esi,0x0
  531559:	48 89 c7                                        	mov    rdi,rax
  53155c:	e8 e1 7d 00 00                                  	call   539342 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7a74>
  531561:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  531565:	48 05 50 01 00 00                               	add    rax,0x150
  53156b:	48 89 c7                                        	mov    rdi,rax
  53156e:	e8 69 7d 00 00                                  	call   5392dc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7a0e>
  531573:	48 89 45 f0                                     	mov    QWORD PTR [rbp-0x10],rax
  531577:	48 8d 55 f0                                     	lea    rdx,[rbp-0x10]
  53157b:	48 8d 45 e0                                     	lea    rax,[rbp-0x20]
  53157f:	48 89 d6                                        	mov    rsi,rdx
  531582:	48 89 c7                                        	mov    rdi,rax
  531585:	e8 7b 7d 00 00                                  	call   539305 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7a37>
  53158a:	84 c0                                           	test   al,al
  53158c:	0f 85 54 ff ff ff                               	jne    5314e6 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x530>
  531592:	eb 04                                           	jmp    531598 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x5e2>
  531594:	90                                              	nop
  531595:	eb 01                                           	jmp    531598 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x5e2>
  531597:	90                                              	nop
  531598:	c9                                              	leave
  531599:	c3                                              	ret
