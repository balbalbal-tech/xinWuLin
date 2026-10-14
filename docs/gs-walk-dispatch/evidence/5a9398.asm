SO2GameSvrD.unpacked.elf:     file format elf64-x86-64
Disassembly of section .text:
00000000005a9398:
  5a9398:	55                   	push   rbp
  5a9399:	48 89 e5             	mov    rbp,rsp
  5a939c:	48 83 ec 20          	sub    rsp,0x20
  5a93a0:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5a93a4:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  5a93a7:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  5a93aa:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5a93ad:	83 f8 08             	cmp    eax,0x8
  5a93b0:	75 42                	jne    5a93f4
  5a93b2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a93b6:	48 89 c7             	mov    rdi,rax
  5a93b9:	e8 4a 0b f1 ff       	call   4b9f08
  5a93be:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  5a93c1:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  5a93c5:	75 20                	jne    5a93e7
  5a93c7:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  5a93ca:	89 c6                	mov    esi,eax
  5a93cc:	48 8b 05 f5 50 8e 01 	mov    rax,QWORD PTR [rip+0x18e50f5]        # 1e8e4c8
  5a93d3:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5a93d7:	e8 de 3b f2 ff       	call   4ccfba
  5a93dc:	85 c0                	test   eax,eax
  5a93de:	74 07                	je     5a93e7
  5a93e0:	b8 01 00 00 00       	mov    eax,0x1
  5a93e5:	eb 05                	jmp    5a93ec
  5a93e7:	b8 00 00 00 00       	mov    eax,0x0
  5a93ec:	84 c0                	test   al,al
  5a93ee:	0f 85 c8 00 00 00    	jne    5a94bc
  5a93f4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a93f8:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5a93fe:	83 f8 0d             	cmp    eax,0xd
  5a9401:	75 0e                	jne    5a9411
  5a9403:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5a9406:	3d 00 00 08 00       	cmp    eax,0x80000
  5a940b:	0f 84 ae 00 00 00    	je     5a94bf
  5a9411:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  5a9418:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a941c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5a9422:	be 82 01 00 00       	mov    esi,0x182
  5a9427:	48 89 c7             	mov    rdi,rax
  5a942a:	e8 0b b4 f2 ff       	call   4d483a
  5a942f:	85 c0                	test   eax,eax
  5a9431:	74 23                	je     5a9456
  5a9433:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a9437:	8b 90 48 14 00 00    	mov    edx,DWORD PTR [rax+0x1448]
  5a943d:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5a9440:	21 d0                	and    eax,edx
  5a9442:	85 c0                	test   eax,eax
  5a9444:	0f 94 c0             	sete   al
  5a9447:	0f b6 c0             	movzx  eax,al
  5a944a:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  5a944d:	75 07                	jne    5a9456
  5a944f:	b8 01 00 00 00       	mov    eax,0x1
  5a9454:	eb 05                	jmp    5a945b
  5a9456:	b8 00 00 00 00       	mov    eax,0x0
  5a945b:	84 c0                	test   al,al
  5a945d:	74 07                	je     5a9466
  5a945f:	c7 45 f8 01 00 00 00 	mov    DWORD PTR [rbp-0x8],0x1
  5a9466:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  5a946a:	74 1b                	je     5a9487
  5a946c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a9470:	8b 90 48 14 00 00    	mov    edx,DWORD PTR [rax+0x1448]
  5a9476:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5a9479:	09 c2                	or     edx,eax
  5a947b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a947f:	89 90 48 14 00 00    	mov    DWORD PTR [rax+0x1448],edx
  5a9485:	eb 1b                	jmp    5a94a2
  5a9487:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a948b:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5a9491:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5a9494:	f7 d2                	not    edx
  5a9496:	21 c2                	and    edx,eax
  5a9498:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a949c:	89 90 48 14 00 00    	mov    DWORD PTR [rax+0x1448],edx
  5a94a2:	83 7d f8 00          	cmp    DWORD PTR [rbp-0x8],0x0
  5a94a6:	74 18                	je     5a94c0
  5a94a8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a94ac:	48 05 c0 01 00 00    	add    rax,0x1c0
  5a94b2:	48 89 c7             	mov    rdi,rax
  5a94b5:	e8 c6 00 06 00       	call   609580
  5a94ba:	eb 04                	jmp    5a94c0
  5a94bc:	90                   	nop
  5a94bd:	eb 01                	jmp    5a94c0
  5a94bf:	90                   	nop
  5a94c0:	c9                   	leave
  5a94c1:	c3                   	ret
