  6b5524:	55                   	push   rbp
  6b5525:	48 89 e5             	mov    rbp,rsp
  6b5528:	48 83 ec 30          	sub    rsp,0x30
  6b552c:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6b5530:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  6b5533:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6b5536:	85 c0                	test   eax,eax
  6b5538:	0f 88 a0 00 00 00    	js     6b55de
  6b553e:	48 8b 05 bb 8a 7d 01 	mov    rax,QWORD PTR [rip+0x17d8abb]        # 1e8e000
  6b5545:	48 89 c7             	mov    rdi,rax
  6b5548:	e8 85 23 f2 ff       	call   5d78d2
  6b554d:	48 89 c1             	mov    rcx,rax
  6b5550:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6b5553:	48 63 d0             	movsxd rdx,eax
  6b5556:	48 89 d0             	mov    rax,rdx
  6b5559:	48 c1 e0 03          	shl    rax,0x3
  6b555d:	48 01 d0             	add    rax,rdx
  6b5560:	48 c1 e0 05          	shl    rax,0x5
  6b5564:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6b5568:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  6b556c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6b5570:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  6b5574:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6b5577:	48 83 c0 10          	add    rax,0x10
  6b557b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6b557e:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  6b5582:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  6b5586:	be 00 00 00 00       	mov    esi,0x0
  6b558b:	48 89 d7             	mov    rdi,rdx
  6b558e:	ff d0                	call   rax
  6b5590:	89 c6                	mov    esi,eax
  6b5592:	48 8b 05 87 83 7d 01 	mov    rax,QWORD PTR [rip+0x17d8387]        # 1e8d920
  6b5599:	48 89 c7             	mov    rdi,rax
  6b559c:	e8 fb 1d f2 ff       	call   5d739c
  6b55a1:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6b55a4:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6b55a7:	85 c0                	test   eax,eax
  6b55a9:	7e 34                	jle    6b55df
  6b55ab:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  6b55af:	48 8d 4d ec          	lea    rcx,[rbp-0x14]
  6b55b3:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  6b55b7:	48 89 ce             	mov    rsi,rcx
  6b55ba:	48 89 c7             	mov    rdi,rax
  6b55bd:	e8 2c e9 f6 ff       	call   623eee
  6b55c2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6b55c6:	48 8d 90 10 03 00 00 	lea    rdx,[rax+0x310]
  6b55cd:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  6b55d1:	48 89 c6             	mov    rsi,rax
  6b55d4:	48 89 d7             	mov    rdi,rdx
  6b55d7:	e8 e4 64 00 00       	call   6bbac0
  6b55dc:	eb 01                	jmp    6b55df
  6b55de:	90                   	nop
  6b55df:	c9                   	leave
  6b55e0:	c3                   	ret
