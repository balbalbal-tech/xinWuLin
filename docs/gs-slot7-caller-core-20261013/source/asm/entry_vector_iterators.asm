
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005392b6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79e8>:
  5392b6:	55                   	push   rbp
  5392b7:	48 89 e5             	mov    rbp,rsp
  5392ba:	48 83 ec 20          	sub    rsp,0x20
  5392be:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5392c2:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  5392c6:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  5392ca:	48 89 d6             	mov    rsi,rdx
  5392cd:	48 89 c7             	mov    rdi,rax
  5392d0:	e8 7d 02 00 00       	call   539552 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7c84>
  5392d5:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5392d9:	c9                   	leave
  5392da:	c3                   	ret
  5392db:	90                   	nop
  5392dc:	55                   	push   rbp
  5392dd:	48 89 e5             	mov    rbp,rsp
  5392e0:	48 83 ec 20          	sub    rsp,0x20
  5392e4:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5392e8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5392ec:	48 8d 50 08          	lea    rdx,[rax+0x8]
  5392f0:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  5392f4:	48 89 d6             	mov    rsi,rdx
  5392f7:	48 89 c7             	mov    rdi,rax
  5392fa:	e8 53 02 00 00       	call   539552 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7c84>
  5392ff:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  539303:	c9                   	leave
  539304:	c3                   	ret
  539305:	55                   	push   rbp
  539306:	48 89 e5             	mov    rbp,rsp
  539309:	53                   	push   rbx
  53930a:	48 83 ec 18          	sub    rsp,0x18
  53930e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  539312:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  539316:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  53931a:	48 89 c7             	mov    rdi,rax
  53931d:	e8 4c 02 00 00       	call   53956e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ca0>
  539322:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  539325:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  539329:	48 89 c7             	mov    rdi,rax
  53932c:	e8 3d 02 00 00       	call   53956e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ca0>
  539331:	48 8b 00             	mov    rax,QWORD PTR [rax]
  539334:	48 39 c3             	cmp    rbx,rax
  539337:	0f 95 c0             	setne  al
  53933a:	48 83 c4 18          	add    rsp,0x18
  53933e:	5b                   	pop    rbx
  53933f:	c9                   	leave
  539340:	c3                   	ret
  539341:	90                   	nop
  539342:	55                   	push   rbp
  539343:	48 89 e5             	mov    rbp,rsp
  539346:	48 83 ec 20          	sub    rsp,0x20
  53934a:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  53934e:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  539351:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  539355:	48 8b 00             	mov    rax,QWORD PTR [rax]
  539358:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  53935c:	48 8d 55 f8          	lea    rdx,[rbp-0x8]
  539360:	48 8d 88 84 00 00 00 	lea    rcx,[rax+0x84]
  539367:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  53936b:	48 89 08             	mov    QWORD PTR [rax],rcx
  53936e:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  539372:	48 89 d6             	mov    rsi,rdx
  539375:	48 89 c7             	mov    rdi,rax
  539378:	e8 d5 01 00 00       	call   539552 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7c84>
  53937d:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  539381:	c9                   	leave
  539382:	c3                   	ret
  539383:	90                   	nop
  539384:	55                   	push   rbp
  539385:	48 89 e5             	mov    rbp,rsp
  539388:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  53938c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  539390:	48 8b 00             	mov    rax,QWORD PTR [rax]
  539393:	c9                   	leave
  539394:	c3                   	ret
