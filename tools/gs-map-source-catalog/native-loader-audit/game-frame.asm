
<STATIC_INPUT_ROOT>/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000067b2e5:
  67b2e5:	55                   	push   rbp
  67b2e6:	48 89 e5             	mov    rbp,rsp
  67b2e9:	53                   	push   rbx
  67b2ea:	48 83 ec 58          	sub    rsp,0x58
  67b2ee:	89 7d dc             	mov    DWORD PTR [rbp-0x24],edi
  67b2f1:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  67b2f8:	48 8b 05 c9 31 81 01 	mov    rax,QWORD PTR [rip+0x18131c9]        # 1e8e4c8
  67b2ff:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  67b302:	48 8b 05 bf 31 81 01 	mov    rax,QWORD PTR [rip+0x18131bf]        # 1e8e4c8
  67b309:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  67b30c:	89 d1                	mov    ecx,edx
  67b30e:	29 c1                	sub    ecx,eax
  67b310:	89 c8                	mov    eax,ecx
  67b312:	69 d0 e8 03 00 00    	imul   edx,eax,0x3e8
  67b318:	48 8b 05 a9 31 81 01 	mov    rax,QWORD PTR [rip+0x18131a9]        # 1e8e4c8
  67b31f:	8b 80 08 ef 12 00    	mov    eax,DWORD PTR [rax+0x12ef08]
  67b325:	0f af 45 dc          	imul   eax,DWORD PTR [rbp-0x24]
  67b329:	89 d1                	mov    ecx,edx
  67b32b:	29 c1                	sub    ecx,eax
  67b32d:	89 c8                	mov    eax,ecx
  67b32f:	85 c0                	test   eax,eax
  67b331:	7f 0a                	jg     67b33d
  67b333:	b8 01 00 00 00       	mov    eax,0x1
  67b338:	e9 fd 00 00 00       	jmp    67b43a
  67b33d:	e8 96 fa dc ff       	call   44add8
  67b342:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  67b345:	8b 05 a5 f7 02 02    	mov    eax,DWORD PTR [rip+0x202f7a5]        # 26aaaf0
  67b34b:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  67b34e:	89 d1                	mov    ecx,edx
  67b350:	29 c1                	sub    ecx,eax
  67b352:	89 c8                	mov    eax,ecx
  67b354:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  67b357:	8b 05 97 f7 02 02    	mov    eax,DWORD PTR [rip+0x202f797]        # 26aaaf4
  67b35d:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  67b360:	89 d1                	mov    ecx,edx
  67b362:	29 c1                	sub    ecx,eax
  67b364:	89 c8                	mov    eax,ecx
  67b366:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  67b369:	81 7d e8 3f 42 0f 00 	cmp    DWORD PTR [rbp-0x18],0xf423f
  67b370:	0f 86 af 00 00 00    	jbe    67b425
  67b376:	8b 05 74 f7 02 02    	mov    eax,DWORD PTR [rip+0x202f774]        # 26aaaf0
  67b37c:	85 c0                	test   eax,eax
  67b37e:	0f 84 a1 00 00 00    	je     67b425
  67b384:	48 8b 05 3d 31 81 01 	mov    rax,QWORD PTR [rip+0x181313d]        # 1e8e4c8
  67b38b:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  67b38e:	48 8b 05 33 31 81 01 	mov    rax,QWORD PTR [rip+0x1813133]        # 1e8e4c8
  67b395:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  67b398:	89 d1                	mov    ecx,edx
  67b39a:	29 c1                	sub    ecx,eax
  67b39c:	89 c8                	mov    eax,ecx
  67b39e:	69 d0 e8 03 00 00    	imul   edx,eax,0x3e8
  67b3a4:	48 8b 05 1d 31 81 01 	mov    rax,QWORD PTR [rip+0x181311d]        # 1e8e4c8
  67b3ab:	8b 80 08 ef 12 00    	mov    eax,DWORD PTR [rax+0x12ef08]
  67b3b1:	0f af 45 dc          	imul   eax,DWORD PTR [rbp-0x24]
  67b3b5:	89 d7                	mov    edi,edx
  67b3b7:	29 c7                	sub    edi,eax
  67b3b9:	48 8b 05 08 31 81 01 	mov    rax,QWORD PTR [rip+0x1813108]        # 1e8e4c8
  67b3c0:	8b 90 08 ef 12 00    	mov    edx,DWORD PTR [rax+0x12ef08]
  67b3c6:	48 8b 05 fb 30 81 01 	mov    rax,QWORD PTR [rip+0x18130fb]        # 1e8e4c8
  67b3cd:	8b 70 20             	mov    esi,DWORD PTR [rax+0x20]
  67b3d0:	48 8b 05 f1 30 81 01 	mov    rax,QWORD PTR [rip+0x18130f1]        # 1e8e4c8
  67b3d7:	8b 58 1c             	mov    ebx,DWORD PTR [rax+0x1c]
  67b3da:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  67b3dd:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  67b3e0:	89 4c 24 20          	mov    DWORD PTR [rsp+0x20],ecx
  67b3e4:	8b 4d e8             	mov    ecx,DWORD PTR [rbp-0x18]
  67b3e7:	89 4c 24 18          	mov    DWORD PTR [rsp+0x18],ecx
  67b3eb:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  67b3ee:	89 4c 24 10          	mov    DWORD PTR [rsp+0x10],ecx
  67b3f2:	89 7c 24 08          	mov    DWORD PTR [rsp+0x8],edi
  67b3f6:	89 14 24             	mov    DWORD PTR [rsp],edx
  67b3f9:	41 89 f1             	mov    r9d,esi
  67b3fc:	41 89 d8             	mov    r8d,ebx
  67b3ff:	89 c1                	mov    ecx,eax
  67b401:	48 8d 15 d8 41 d3 00 	lea    rdx,[rip+0xd341d8]        # 13af5e0
  67b408:	48 8d 35 f9 25 d3 00 	lea    rsi,[rip+0xd325f9]        # 13ada08
  67b40f:	bf 04 00 00 00       	mov    edi,0x4
  67b414:	b8 00 00 00 00       	mov    eax,0x0
  67b419:	e8 7e 4e 8e 00       	call   f6029c
  67b41e:	c7 45 e0 01 00 00 00 	mov    DWORD PTR [rbp-0x20],0x1
  67b425:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  67b428:	89 05 c2 f6 02 02    	mov    DWORD PTR [rip+0x202f6c2],eax        # 26aaaf0
  67b42e:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  67b431:	89 05 bd f6 02 02    	mov    DWORD PTR [rip+0x202f6bd],eax        # 26aaaf4
  67b437:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  67b43a:	48 83 c4 58          	add    rsp,0x58
  67b43e:	5b                   	pop    rbx
  67b43f:	c9                   	leave
  67b440:	c3                   	ret
  67b441:	90                   	nop
  67b442:	55                   	push   rbp
  67b443:	48 89 e5             	mov    rbp,rsp
  67b446:	53                   	push   rbx
  67b447:	48 81 ec 98 00 00 00 	sub    rsp,0x98
  67b44e:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  67b452:	48 89 75 90          	mov    QWORD PTR [rbp-0x70],rsi
  67b456:	48 8b 05 6b 30 81 01 	mov    rax,QWORD PTR [rip+0x181306b]        # 1e8e4c8
  67b45d:	48 8d b8 b8 a9 12 00 	lea    rdi,[rax+0x12a9b8]
  67b464:	e8 35 75 8e 00       	call   f6299e
  67b469:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  67b46c:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  67b46f:	89 c7                	mov    edi,eax
  67b471:	e8 6f fe ff ff       	call   67b2e5
  67b476:	85 c0                	test   eax,eax
  67b478:	0f 95 c0             	setne  al
  67b47b:	84 c0                	test   al,al
  67b47d:	0f 84 92 03 00 00    	je     67b815
  67b483:	c7 45 a0 00 00 00 00 	mov    DWORD PTR [rbp-0x60],0x0
  67b48a:	c7 45 a4 00 00 00 00 	mov    DWORD PTR [rbp-0x5c],0x0
  67b491:	c7 45 a8 00 00 00 00 	mov    DWORD PTR [rbp-0x58],0x0
  67b498:	c7 45 ac 00 00 00 00 	mov    DWORD PTR [rbp-0x54],0x0
  67b49f:	c7 45 b0 00 00 00 00 	mov    DWORD PTR [rbp-0x50],0x0
  67b4a6:	c7 45 b4 00 00 00 00 	mov    DWORD PTR [rbp-0x4c],0x0
  67b4ad:	e8 26 f9 dc ff       	call   44add8
  67b4b2:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  67b4b5:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  67b4b9:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  67b4bf:	48 8b 05 02 30 81 01 	mov    rax,QWORD PTR [rip+0x1813002]        # 1e8e4c8
  67b4c6:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  67b4c9:	8d 50 01             	lea    edx,[rax+0x1]
  67b4cc:	48 8b 05 f5 2f 81 01 	mov    rax,QWORD PTR [rip+0x1812ff5]        # 1e8e4c8
  67b4d3:	89 50 1c             	mov    DWORD PTR [rax+0x1c],edx
  67b4d6:	48 8b 05 eb 2f 81 01 	mov    rax,QWORD PTR [rip+0x1812feb]        # 1e8e4c8
  67b4dd:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  67b4e0:	ba c3 9c e8 50       	mov    edx,0x50e89cc3
  67b4e5:	89 c8                	mov    eax,ecx
  67b4e7:	f7 ea                	imul   edx
  67b4e9:	c1 fa 0a             	sar    edx,0xa
  67b4ec:	89 c8                	mov    eax,ecx
  67b4ee:	c1 f8 1f             	sar    eax,0x1f
  67b4f1:	89 d3                	mov    ebx,edx
  67b4f3:	29 c3                	sub    ebx,eax
  67b4f5:	89 d8                	mov    eax,ebx
  67b4f7:	69 c0 a8 0c 00 00    	imul   eax,eax,0xca8
  67b4fd:	89 ca                	mov    edx,ecx
  67b4ff:	29 c2                	sub    edx,eax
  67b501:	89 d0                	mov    eax,edx
  67b503:	85 c0                	test   eax,eax
  67b505:	75 22                	jne    67b529
  67b507:	48 8b 05 ba 2f 81 01 	mov    rax,QWORD PTR [rip+0x1812fba]        # 1e8e4c8
  67b50e:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  67b511:	89 c2                	mov    edx,eax
  67b513:	48 8d 35 93 25 d3 00 	lea    rsi,[rip+0xd32593]        # 13adaad
  67b51a:	bf 06 00 00 00       	mov    edi,0x6
  67b51f:	b8 00 00 00 00       	mov    eax,0x0
  67b524:	e8 73 4d 8e 00       	call   f6029c
  67b529:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  67b52c:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  67b52f:	e8 a4 f8 dc ff       	call   44add8
  67b534:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  67b537:	8b 05 a3 f5 02 02    	mov    eax,DWORD PTR [rip+0x202f5a3]        # 26aaae0
  67b53d:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  67b540:	89 d1                	mov    ecx,edx
  67b542:	29 c1                	sub    ecx,eax
  67b544:	89 c8                	mov    eax,ecx
  67b546:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  67b549:	8b 05 95 f5 02 02    	mov    eax,DWORD PTR [rip+0x202f595]        # 26aaae4
  67b54f:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  67b552:	89 d3                	mov    ebx,edx
  67b554:	29 c3                	sub    ebx,eax
  67b556:	89 d8                	mov    eax,ebx
  67b558:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  67b55b:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  67b55e:	89 05 7c f5 02 02    	mov    DWORD PTR [rip+0x202f57c],eax        # 26aaae0
  67b564:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  67b567:	89 05 77 f5 02 02    	mov    DWORD PTR [rip+0x202f577],eax        # 26aaae4
  67b56d:	48 8b 05 54 2f 81 01 	mov    rax,QWORD PTR [rip+0x1812f54]        # 1e8e4c8
  67b574:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  67b577:	48 8b 05 4a 2f 81 01 	mov    rax,QWORD PTR [rip+0x1812f4a]        # 1e8e4c8
  67b57e:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  67b581:	89 d1                	mov    ecx,edx
  67b583:	29 c1                	sub    ecx,eax
  67b585:	89 c8                	mov    eax,ecx
  67b587:	3d b3 00 00 00       	cmp    eax,0xb3
  67b58c:	0f 8e 9b 00 00 00    	jle    67b62d
  67b592:	48 8b 05 2f 2f 81 01 	mov    rax,QWORD PTR [rip+0x1812f2f]        # 1e8e4c8
  67b599:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  67b59c:	48 8b 05 25 2f 81 01 	mov    rax,QWORD PTR [rip+0x1812f25]        # 1e8e4c8
  67b5a3:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  67b5a6:	89 d3                	mov    ebx,edx
  67b5a8:	29 c3                	sub    ebx,eax
  67b5aa:	89 d8                	mov    eax,ebx
  67b5ac:	69 c0 e8 03 00 00    	imul   eax,eax,0x3e8
  67b5b2:	48 8b 15 0f 2f 81 01 	mov    rdx,QWORD PTR [rip+0x1812f0f]        # 1e8e4c8
  67b5b9:	8b 52 14             	mov    edx,DWORD PTR [rdx+0x14]
  67b5bc:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  67b5bf:	89 cb                	mov    ebx,ecx
  67b5c1:	29 d3                	sub    ebx,edx
  67b5c3:	89 da                	mov    edx,ebx
  67b5c5:	89 55 8c             	mov    DWORD PTR [rbp-0x74],edx
  67b5c8:	89 c2                	mov    edx,eax
  67b5ca:	c1 fa 1f             	sar    edx,0x1f
  67b5cd:	f7 7d 8c             	idiv   DWORD PTR [rbp-0x74]
  67b5d0:	89 c2                	mov    edx,eax
  67b5d2:	48 8b 05 ef 2e 81 01 	mov    rax,QWORD PTR [rip+0x1812eef]        # 1e8e4c8
  67b5d9:	89 90 04 ef 12 00    	mov    DWORD PTR [rax+0x12ef04],edx
  67b5df:	48 8b 05 e2 2e 81 01 	mov    rax,QWORD PTR [rip+0x1812ee2]        # 1e8e4c8
  67b5e6:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  67b5e9:	48 8b 05 d8 2e 81 01 	mov    rax,QWORD PTR [rip+0x1812ed8]        # 1e8e4c8
  67b5f0:	89 50 18             	mov    DWORD PTR [rax+0x18],edx
  67b5f3:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  67b5f6:	48 8b 05 cb 2e 81 01 	mov    rax,QWORD PTR [rip+0x1812ecb]        # 1e8e4c8
  67b5fd:	89 50 14             	mov    DWORD PTR [rax+0x14],edx
  67b600:	48 8b 05 c1 2e 81 01 	mov    rax,QWORD PTR [rip+0x1812ec1]        # 1e8e4c8
  67b607:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  67b60a:	48 8b 05 b7 2e 81 01 	mov    rax,QWORD PTR [rip+0x1812eb7]        # 1e8e4c8
  67b611:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  67b614:	89 d1                	mov    ecx,edx
  67b616:	29 c1                	sub    ecx,eax
  67b618:	89 c8                	mov    eax,ecx
  67b61a:	3d 1f fd 00 00       	cmp    eax,0xfd1f
  67b61f:	7e 0c                	jle    67b62d
  67b621:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  67b625:	48 89 c7             	mov    rdi,rax
  67b628:	e8 37 29 00 00       	call   67df64
  67b62d:	e8 a6 f7 dc ff       	call   44add8
  67b632:	2b 45 c8             	sub    eax,DWORD PTR [rbp-0x38]
  67b635:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  67b638:	e8 a3 a6 25 00       	call   8d5ce0
  67b63d:	e8 96 f7 dc ff       	call   44add8
  67b642:	2b 45 c8             	sub    eax,DWORD PTR [rbp-0x38]
  67b645:	89 45 a8             	mov    DWORD PTR [rbp-0x58],eax
  67b648:	48 8b 05 79 2e 81 01 	mov    rax,QWORD PTR [rip+0x1812e79]        # 1e8e4c8
  67b64f:	48 8d b8 b8 a9 12 00 	lea    rdi,[rax+0x12a9b8]
  67b656:	e8 43 73 8e 00       	call   f6299e
  67b65b:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  67b65e:	48 8b 05 03 29 81 01 	mov    rax,QWORD PTR [rip+0x1812903]        # 1e8df68
  67b665:	48 89 c7             	mov    rdi,rax
  67b668:	e8 d7 d0 06 00       	call   6e8744
  67b66d:	e8 66 f7 dc ff       	call   44add8
  67b672:	2b 45 c8             	sub    eax,DWORD PTR [rbp-0x38]
  67b675:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  67b678:	48 8b 05 49 2e 81 01 	mov    rax,QWORD PTR [rip+0x1812e49]        # 1e8e4c8
  67b67f:	48 8d b8 b8 a9 12 00 	lea    rdi,[rax+0x12a9b8]
  67b686:	e8 13 73 8e 00       	call   f6299e
  67b68b:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  67b68e:	48 8b 05 d3 28 81 01 	mov    rax,QWORD PTR [rip+0x18128d3]        # 1e8df68
  67b695:	48 89 c7             	mov    rdi,rax
  67b698:	e8 b1 c8 06 00       	call   6e7f4e
  67b69d:	e8 36 f7 dc ff       	call   44add8
  67b6a2:	2b 45 c8             	sub    eax,DWORD PTR [rbp-0x38]
  67b6a5:	89 45 b0             	mov    DWORD PTR [rbp-0x50],eax
  67b6a8:	bf 04 00 00 00       	mov    edi,0x4
  67b6ad:	e8 42 87 00 00       	call   683df4
  67b6b2:	85 c0                	test   eax,eax
  67b6b4:	0f 95 c0             	setne  al
  67b6b7:	84 c0                	test   al,al
  67b6b9:	74 44                	je     67b6ff
  67b6bb:	48 8b 05 06 2e 81 01 	mov    rax,QWORD PTR [rip+0x1812e06]        # 1e8e4c8
  67b6c2:	48 8d b8 b8 a9 12 00 	lea    rdi,[rax+0x12a9b8]
  67b6c9:	e8 d0 72 8e 00       	call   f6299e
  67b6ce:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  67b6d1:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  67b6d4:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  67b6d7:	29 c2                	sub    edx,eax
  67b6d9:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  67b6dc:	8b 4d e0             	mov    ecx,DWORD PTR [rbp-0x20]
  67b6df:	89 cb                	mov    ebx,ecx
  67b6e1:	29 c3                	sub    ebx,eax
  67b6e3:	89 d8                	mov    eax,ebx
  67b6e5:	89 d1                	mov    ecx,edx
  67b6e7:	89 c2                	mov    edx,eax
  67b6e9:	48 8d 35 d8 23 d3 00 	lea    rsi,[rip+0xd323d8]        # 13adac8
  67b6f0:	bf 06 00 00 00       	mov    edi,0x6
  67b6f5:	b8 00 00 00 00       	mov    eax,0x0
  67b6fa:	e8 9d 4b 8e 00       	call   f6029c
  67b6ff:	e8 52 53 66 00       	call   ce0a56
  67b704:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  67b707:	48 83 c2 10          	add    rdx,0x10
  67b70b:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  67b70e:	48 89 c7             	mov    rdi,rax
  67b711:	ff d2                	call   rdx
  67b713:	48 8b 05 ae 2d 81 01 	mov    rax,QWORD PTR [rip+0x1812dae]        # 1e8e4c8
  67b71a:	48 8d b8 38 2f 1a 00 	lea    rdi,[rax+0x1a2f38]
  67b721:	e8 3a 4c 4f 00       	call   b70360
  67b726:	48 8b 05 9b 2d 81 01 	mov    rax,QWORD PTR [rip+0x1812d9b]        # 1e8e4c8
  67b72d:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  67b730:	89 c3                	mov    ebx,eax
  67b732:	e8 f3 c5 67 00       	call   cf7d2a
  67b737:	89 de                	mov    esi,ebx
  67b739:	48 89 c7             	mov    rdi,rax
  67b73c:	e8 bd df 67 00       	call   cf96fe
  67b741:	48 8b 05 80 2d 81 01 	mov    rax,QWORD PTR [rip+0x1812d80]        # 1e8e4c8
  67b748:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  67b74b:	89 c3                	mov    ebx,eax
  67b74d:	e8 f6 21 61 00       	call   c8d948
  67b752:	89 de                	mov    esi,ebx
  67b754:	48 89 c7             	mov    rdi,rax
  67b757:	e8 92 21 61 00       	call   c8d8ee
  67b75c:	e8 77 f6 dc ff       	call   44add8
  67b761:	2b 45 c8             	sub    eax,DWORD PTR [rbp-0x38]
  67b764:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  67b767:	e8 6c f6 dc ff       	call   44add8
  67b76c:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  67b76f:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  67b772:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  67b775:	89 d1                	mov    ecx,edx
  67b777:	29 c1                	sub    ecx,eax
  67b779:	89 c8                	mov    eax,ecx
  67b77b:	3d 40 42 0f 00       	cmp    eax,0xf4240
  67b780:	0f 86 99 00 00 00    	jbe    67b81f
  67b786:	c7 45 ec 05 00 00 00 	mov    DWORD PTR [rbp-0x14],0x5
  67b78d:	eb 25                	jmp    67b7b4
  67b78f:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  67b792:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  67b795:	48 98                	cdqe
  67b797:	8b 54 85 a0          	mov    edx,DWORD PTR [rbp+rax*4-0x60]
  67b79b:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  67b79e:	83 e8 01             	sub    eax,0x1
  67b7a1:	48 98                	cdqe
  67b7a3:	8b 44 85 a0          	mov    eax,DWORD PTR [rbp+rax*4-0x60]
  67b7a7:	29 c2                	sub    edx,eax
  67b7a9:	48 63 c1             	movsxd rax,ecx
  67b7ac:	89 54 85 a0          	mov    DWORD PTR [rbp+rax*4-0x60],edx
  67b7b0:	83 6d ec 01          	sub    DWORD PTR [rbp-0x14],0x1
  67b7b4:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  67b7b8:	0f 9f c0             	setg   al
  67b7bb:	84 c0                	test   al,al
  67b7bd:	75 d0                	jne    67b78f
  67b7bf:	8b 75 b4             	mov    esi,DWORD PTR [rbp-0x4c]
  67b7c2:	8b 5d b0             	mov    ebx,DWORD PTR [rbp-0x50]
  67b7c5:	8b 4d ac             	mov    ecx,DWORD PTR [rbp-0x54]
  67b7c8:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  67b7cb:	8b 7d a4             	mov    edi,DWORD PTR [rbp-0x5c]
  67b7ce:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  67b7d1:	44 8b 45 e4          	mov    r8d,DWORD PTR [rbp-0x1c]
  67b7d5:	41 29 c0             	sub    r8d,eax
  67b7d8:	48 8b 05 e9 2c 81 01 	mov    rax,QWORD PTR [rip+0x1812ce9]        # 1e8e4c8
  67b7df:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  67b7e2:	89 74 24 18          	mov    DWORD PTR [rsp+0x18],esi
  67b7e6:	89 5c 24 10          	mov    DWORD PTR [rsp+0x10],ebx
  67b7ea:	89 4c 24 08          	mov    DWORD PTR [rsp+0x8],ecx
  67b7ee:	89 14 24             	mov    DWORD PTR [rsp],edx
  67b7f1:	41 89 f9             	mov    r9d,edi
  67b7f4:	48 8d 0d f0 22 d3 00 	lea    rcx,[rip+0xd322f0]        # 13adaeb
  67b7fb:	89 c2                	mov    edx,eax
  67b7fd:	48 8d 35 04 23 d3 00 	lea    rsi,[rip+0xd32304]        # 13adb08
  67b804:	bf 04 00 00 00       	mov    edi,0x4
  67b809:	b8 00 00 00 00       	mov    eax,0x0
  67b80e:	e8 89 4a 8e 00       	call   f6029c
  67b813:	eb 0a                	jmp    67b81f
  67b815:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  67b819:	c7 00 01 00 00 00    	mov    DWORD PTR [rax],0x1
  67b81f:	48 8b 05 a2 2c 81 01 	mov    rax,QWORD PTR [rip+0x1812ca2]        # 1e8e4c8
  67b826:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  67b829:	48 81 c4 98 00 00 00 	add    rsp,0x98
  67b830:	5b                   	pop    rbx
  67b831:	c9                   	leave
  67b832:	c3                   	ret
  67b833:	90                   	nop
