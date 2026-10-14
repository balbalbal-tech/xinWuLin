
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000060b250:
  60b250:	c3                   	ret
  60b251:	90                   	nop
  60b252:	55                   	push   rbp
  60b253:	48 89 e5             	mov    rbp,rsp
  60b256:	48 83 ec 30          	sub    rsp,0x30
  60b25a:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  60b25e:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  60b262:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60b266:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b269:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  60b26c:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  60b26f:	89 c6                	mov    esi,eax
  60b271:	48 8b 05 a8 26 88 01 	mov    rax,QWORD PTR [rip+0x18826a8]        # 1e8d920
  60b278:	48 89 c7             	mov    rdi,rax
  60b27b:	e8 5a b4 00 00       	call   6166da
  60b280:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  60b283:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60b287:	48 05 98 0a 00 00    	add    rax,0xa98
  60b28d:	48 89 c7             	mov    rdi,rax
  60b290:	e8 13 71 ee ff       	call   4f23a8
  60b295:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  60b299:	e9 11 01 00 00       	jmp    60b3af
  60b29e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b2a2:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60b2a5:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  60b2a8:	39 c2                	cmp    edx,eax
  60b2aa:	74 4f                	je     60b2fb
  60b2ac:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b2b0:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60b2b3:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  60b2b6:	39 c2                	cmp    edx,eax
  60b2b8:	74 41                	je     60b2fb
  60b2ba:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b2be:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b2c1:	89 c6                	mov    esi,eax
  60b2c3:	48 8b 05 56 26 88 01 	mov    rax,QWORD PTR [rip+0x1882656]        # 1e8d920
  60b2ca:	48 89 c7             	mov    rdi,rax
  60b2cd:	e8 08 b4 00 00       	call   6166da
  60b2d2:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  60b2d5:	74 24                	je     60b2fb
  60b2d7:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b2db:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b2de:	89 c6                	mov    esi,eax
  60b2e0:	48 8b 05 39 26 88 01 	mov    rax,QWORD PTR [rip+0x1882639]        # 1e8d920
  60b2e7:	48 89 c7             	mov    rdi,rax
  60b2ea:	e8 eb b3 00 00       	call   6166da
  60b2ef:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  60b2f2:	74 07                	je     60b2fb
  60b2f4:	b8 01 00 00 00       	mov    eax,0x1
  60b2f9:	eb 05                	jmp    60b300
  60b2fb:	b8 00 00 00 00       	mov    eax,0x0
  60b300:	84 c0                	test   al,al
  60b302:	74 15                	je     60b319
  60b304:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b308:	48 89 c7             	mov    rdi,rax
  60b30b:	e8 fc 6f ee ff       	call   4f230c
  60b310:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  60b314:	e9 96 00 00 00       	jmp    60b3af
  60b319:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  60b320:	eb 62                	jmp    60b384
  60b322:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  60b325:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b329:	48 63 d2             	movsxd rdx,edx
  60b32c:	48 83 c2 06          	add    rdx,0x6
  60b330:	8b 54 d0 10          	mov    edx,DWORD PTR [rax+rdx*8+0x10]
  60b334:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  60b337:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60b33b:	48 63 c9             	movsxd rcx,ecx
  60b33e:	48 83 c1 06          	add    rcx,0x6
  60b342:	8b 44 c8 10          	mov    eax,DWORD PTR [rax+rcx*8+0x10]
  60b346:	39 c2                	cmp    edx,eax
  60b348:	7e 07                	jle    60b351
  60b34a:	b8 01 00 00 00       	mov    eax,0x1
  60b34f:	eb 73                	jmp    60b3c4
  60b351:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  60b354:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b358:	48 63 d2             	movsxd rdx,edx
  60b35b:	48 83 c2 06          	add    rdx,0x6
  60b35f:	8b 54 d0 10          	mov    edx,DWORD PTR [rax+rdx*8+0x10]
  60b363:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  60b366:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60b36a:	48 63 c9             	movsxd rcx,ecx
  60b36d:	48 83 c1 06          	add    rcx,0x6
  60b371:	8b 44 c8 10          	mov    eax,DWORD PTR [rax+rcx*8+0x10]
  60b375:	39 c2                	cmp    edx,eax
  60b377:	7d 07                	jge    60b380
  60b379:	b8 00 00 00 00       	mov    eax,0x0
  60b37e:	eb 44                	jmp    60b3c4
  60b380:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  60b384:	83 7d fc 13          	cmp    DWORD PTR [rbp-0x4],0x13
  60b388:	0f 9e c0             	setle  al
  60b38b:	84 c0                	test   al,al
  60b38d:	75 93                	jne    60b322
  60b38f:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b393:	8b 50 2c             	mov    edx,DWORD PTR [rax+0x2c]
  60b396:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60b39a:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  60b39d:	39 c2                	cmp    edx,eax
  60b39f:	76 07                	jbe    60b3a8
  60b3a1:	b8 01 00 00 00       	mov    eax,0x1
  60b3a6:	eb 1c                	jmp    60b3c4
  60b3a8:	b8 00 00 00 00       	mov    eax,0x0
  60b3ad:	eb 15                	jmp    60b3c4
  60b3af:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  60b3b4:	0f 95 c0             	setne  al
  60b3b7:	84 c0                	test   al,al
  60b3b9:	0f 85 df fe ff ff    	jne    60b29e
  60b3bf:	b8 00 00 00 00       	mov    eax,0x0
  60b3c4:	c9                   	leave
  60b3c5:	c3                   	ret
  60b3c6:	55                   	push   rbp
  60b3c7:	48 89 e5             	mov    rbp,rsp
  60b3ca:	48 83 ec 20          	sub    rsp,0x20
  60b3ce:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  60b3d2:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  60b3d5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60b3d9:	48 05 98 0a 00 00    	add    rax,0xa98
  60b3df:	48 89 c7             	mov    rdi,rax
  60b3e2:	e8 c1 6f ee ff       	call   4f23a8
  60b3e7:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  60b3eb:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  60b3f2:	eb 49                	jmp    60b43d
  60b3f4:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b3f8:	0f b6 80 dc 00 00 00 	movzx  eax,BYTE PTR [rax+0xdc]
  60b3ff:	84 c0                	test   al,al
  60b401:	74 2a                	je     60b42d
  60b403:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b407:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b40a:	89 c6                	mov    esi,eax
  60b40c:	48 8b 05 0d 25 88 01 	mov    rax,QWORD PTR [rip+0x188250d]        # 1e8d920
  60b413:	48 89 c7             	mov    rdi,rax
  60b416:	e8 bf b2 00 00       	call   6166da
  60b41b:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  60b41e:	0f 94 c0             	sete   al
  60b421:	84 c0                	test   al,al
  60b423:	0f 85 82 00 00 00    	jne    60b4ab
  60b429:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  60b42d:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b431:	48 89 c7             	mov    rdi,rax
  60b434:	e8 d3 6e ee ff       	call   4f230c
  60b439:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  60b43d:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  60b442:	0f 95 c0             	setne  al
  60b445:	84 c0                	test   al,al
  60b447:	75 ab                	jne    60b3f4
  60b449:	83 7d fc 03          	cmp    DWORD PTR [rbp-0x4],0x3
  60b44d:	7e 5d                	jle    60b4ac
  60b44f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60b453:	48 05 98 0a 00 00    	add    rax,0xa98
  60b459:	48 89 c7             	mov    rdi,rax
  60b45c:	e8 47 6f ee ff       	call   4f23a8
  60b461:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  60b465:	eb 36                	jmp    60b49d
  60b467:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b46b:	0f b6 80 dc 00 00 00 	movzx  eax,BYTE PTR [rax+0xdc]
  60b472:	84 c0                	test   al,al
  60b474:	74 17                	je     60b48d
  60b476:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b47a:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60b47d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60b481:	89 d6                	mov    esi,edx
  60b483:	48 89 c7             	mov    rdi,rax
  60b486:	e8 41 01 00 00       	call   60b5cc
  60b48b:	eb 1f                	jmp    60b4ac
  60b48d:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b491:	48 89 c7             	mov    rdi,rax
  60b494:	e8 73 6e ee ff       	call   4f230c
  60b499:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  60b49d:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  60b4a2:	0f 95 c0             	setne  al
  60b4a5:	84 c0                	test   al,al
  60b4a7:	75 be                	jne    60b467
  60b4a9:	eb 01                	jmp    60b4ac
  60b4ab:	90                   	nop
  60b4ac:	c9                   	leave
  60b4ad:	c3                   	ret
  60b4ae:	55                   	push   rbp
  60b4af:	48 89 e5             	mov    rbp,rsp
  60b4b2:	53                   	push   rbx
  60b4b3:	48 83 ec 58          	sub    rsp,0x58
  60b4b7:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  60b4bb:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  60b4bf:	89 55 ac             	mov    DWORD PTR [rbp-0x54],edx
  60b4c2:	89 4d a8             	mov    DWORD PTR [rbp-0x58],ecx
  60b4c5:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  60b4c9:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b4cc:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  60b4cf:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  60b4d2:	89 c6                	mov    esi,eax
  60b4d4:	48 8b 05 45 24 88 01 	mov    rax,QWORD PTR [rip+0x1882445]        # 1e8d920
  60b4db:	48 89 c7             	mov    rdi,rax
  60b4de:	e8 f7 b1 00 00       	call   6166da
  60b4e3:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  60b4e6:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  60b4ea:	75 05                	jne    60b4f1
  60b4ec:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  60b4ef:	eb 03                	jmp    60b4f4
  60b4f1:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  60b4f4:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  60b4f7:	48 8b 05 22 24 88 01 	mov    rax,QWORD PTR [rip+0x1882422]        # 1e8d920
  60b4fe:	48 8d b8 98 00 00 00 	lea    rdi,[rax+0x98]
  60b505:	e8 e8 b9 00 00       	call   616ef2
  60b50a:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60b50e:	48 8d 45 cc          	lea    rax,[rbp-0x34]
  60b512:	48 89 c6             	mov    rsi,rax
  60b515:	48 8b 05 04 24 88 01 	mov    rax,QWORD PTR [rip+0x1882404]        # 1e8d920
  60b51c:	48 8d b8 98 00 00 00 	lea    rdi,[rax+0x98]
  60b523:	e8 8a b9 00 00       	call   616eb2
  60b528:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  60b52c:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  60b530:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  60b534:	48 89 d6             	mov    rsi,rdx
  60b537:	48 89 c7             	mov    rdi,rax
  60b53a:	e8 cd b9 00 00       	call   616f0c
  60b53f:	84 c0                	test   al,al
  60b541:	74 37                	je     60b57a
  60b543:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  60b547:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60b54b:	48 89 d6             	mov    rsi,rdx
  60b54e:	48 89 c7             	mov    rdi,rax
  60b551:	e8 fc fc ff ff       	call   60b252
  60b556:	84 c0                	test   al,al
  60b558:	74 20                	je     60b57a
  60b55a:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  60b55f:	74 62                	je     60b5c3
  60b561:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  60b565:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60b568:	48 83 c0 08          	add    rax,0x8
  60b56c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60b56f:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  60b573:	48 89 d7             	mov    rdi,rdx
  60b576:	ff d0                	call   rax
  60b578:	eb 4a                	jmp    60b5c4
  60b57a:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  60b57e:	0f b6 80 dc 00 00 00 	movzx  eax,BYTE PTR [rax+0xdc]
  60b585:	84 c0                	test   al,al
  60b587:	74 11                	je     60b59a
  60b589:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  60b58c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60b590:	89 d6                	mov    esi,edx
  60b592:	48 89 c7             	mov    rdi,rax
  60b595:	e8 2c fe ff ff       	call   60b3c6
  60b59a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60b59e:	48 8d 98 98 0a 00 00 	lea    rbx,[rax+0xa98]
  60b5a5:	8b 75 a8             	mov    esi,DWORD PTR [rbp-0x58]
  60b5a8:	8b 4d ac             	mov    ecx,DWORD PTR [rbp-0x54]
  60b5ab:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  60b5af:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60b5b3:	41 89 f0             	mov    r8d,esi
  60b5b6:	48 89 de             	mov    rsi,rbx
  60b5b9:	48 89 c7             	mov    rdi,rax
  60b5bc:	e8 0f 02 00 00       	call   60b7d0
  60b5c1:	eb 01                	jmp    60b5c4
  60b5c3:	90                   	nop
  60b5c4:	48 83 c4 58          	add    rsp,0x58
  60b5c8:	5b                   	pop    rbx
  60b5c9:	c9                   	leave
  60b5ca:	c3                   	ret
  60b5cb:	90                   	nop
  60b5cc:	55                   	push   rbp
  60b5cd:	48 89 e5             	mov    rbp,rsp
  60b5d0:	53                   	push   rbx
  60b5d1:	48 83 ec 48          	sub    rsp,0x48
  60b5d5:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  60b5d9:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  60b5dc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b5e0:	48 8d 90 98 0a 00 00 	lea    rdx,[rax+0xa98]
  60b5e7:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  60b5ea:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b5ee:	89 ce                	mov    esi,ecx
  60b5f0:	48 89 c7             	mov    rdi,rax
  60b5f3:	e8 08 14 00 00       	call   60ca00
  60b5f8:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  60b5fc:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  60b601:	75 0a                	jne    60b60d
  60b603:	b8 00 00 00 00       	mov    eax,0x0
  60b608:	e9 d3 00 00 00       	jmp    60b6e0
  60b60d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60b611:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  60b614:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  60b617:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  60b61e:	00 
  60b61f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b623:	48 8d 90 98 0a 00 00 	lea    rdx,[rax+0xa98]
  60b62a:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  60b62d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b631:	89 ce                	mov    esi,ecx
  60b633:	48 89 c7             	mov    rdi,rax
  60b636:	e8 5f 14 00 00       	call   60ca9a
  60b63b:	85 c0                	test   eax,eax
  60b63d:	0f 95 c0             	setne  al
  60b640:	84 c0                	test   al,al
  60b642:	0f 84 93 00 00 00    	je     60b6db
  60b648:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b64c:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60b653:	48 89 c7             	mov    rdi,rax
  60b656:	e8 93 e8 ea ff       	call   4b9eee
  60b65b:	85 c0                	test   eax,eax
  60b65d:	74 15                	je     60b674
  60b65f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b663:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60b66a:	48 89 c7             	mov    rdi,rax
  60b66d:	e8 22 45 ff ff       	call   5ffb94
  60b672:	eb 13                	jmp    60b687
  60b674:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b678:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60b67f:	48 89 c7             	mov    rdi,rax
  60b682:	e8 75 30 fc ff       	call   5ce6fc
  60b687:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  60b68b:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  60b690:	74 42                	je     60b6d4
  60b692:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b696:	48 8b b0 90 0a 00 00 	mov    rsi,QWORD PTR [rax+0xa90]
  60b69d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b6a1:	48 8b 88 90 0a 00 00 	mov    rcx,QWORD PTR [rax+0xa90]
  60b6a8:	8b 5d c4             	mov    ebx,DWORD PTR [rbp-0x3c]
  60b6ab:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  60b6ae:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60b6b2:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  60b6b9:	ff 
  60b6ba:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  60b6c1:	41 b9 03 00 00 00    	mov    r9d,0x3
  60b6c7:	49 89 f0             	mov    r8,rsi
  60b6ca:	89 de                	mov    esi,ebx
  60b6cc:	48 89 c7             	mov    rdi,rax
  60b6cf:	e8 de 4c ed ff       	call   4e03b2
  60b6d4:	b8 01 00 00 00       	mov    eax,0x1
  60b6d9:	eb 05                	jmp    60b6e0
  60b6db:	b8 00 00 00 00       	mov    eax,0x0
  60b6e0:	48 83 c4 48          	add    rsp,0x48
  60b6e4:	5b                   	pop    rbx
  60b6e5:	c9                   	leave
  60b6e6:	c3                   	ret
  60b6e7:	90                   	nop
  60b6e8:	55                   	push   rbp
  60b6e9:	48 89 e5             	mov    rbp,rsp
  60b6ec:	53                   	push   rbx
  60b6ed:	48 83 ec 28          	sub    rsp,0x28
  60b6f1:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  60b6f5:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  60b6f9:	89 55 dc             	mov    DWORD PTR [rbp-0x24],edx
  60b6fc:	89 4d d8             	mov    DWORD PTR [rbp-0x28],ecx
  60b6ff:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60b703:	48 8d 98 c8 0a 00 00 	lea    rbx,[rax+0xac8]
  60b70a:	8b 75 d8             	mov    esi,DWORD PTR [rbp-0x28]
  60b70d:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  60b710:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  60b714:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60b718:	41 89 f0             	mov    r8d,esi
  60b71b:	48 89 de             	mov    rsi,rbx
  60b71e:	48 89 c7             	mov    rdi,rax
  60b721:	e8 aa 00 00 00       	call   60b7d0
  60b726:	48 83 c4 28          	add    rsp,0x28
  60b72a:	5b                   	pop    rbx
  60b72b:	c9                   	leave
  60b72c:	c3                   	ret
  60b72d:	90                   	nop
  60b72e:	55                   	push   rbp
  60b72f:	48 89 e5             	mov    rbp,rsp
  60b732:	48 83 ec 10          	sub    rsp,0x10
  60b736:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  60b73a:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  60b73d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60b741:	48 8d 90 c8 0a 00 00 	lea    rdx,[rax+0xac8]
  60b748:	8b 4d f4             	mov    ecx,DWORD PTR [rbp-0xc]
  60b74b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60b74f:	89 ce                	mov    esi,ecx
  60b751:	48 89 c7             	mov    rdi,rax
  60b754:	e8 41 13 00 00       	call   60ca9a
  60b759:	c9                   	leave
  60b75a:	c3                   	ret
  60b75b:	90                   	nop
  60b75c:	55                   	push   rbp
  60b75d:	48 89 e5             	mov    rbp,rsp
  60b760:	53                   	push   rbx
  60b761:	48 83 ec 28          	sub    rsp,0x28
  60b765:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  60b769:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  60b76d:	89 55 dc             	mov    DWORD PTR [rbp-0x24],edx
  60b770:	89 4d d8             	mov    DWORD PTR [rbp-0x28],ecx
  60b773:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60b777:	48 8d 98 58 0b 00 00 	lea    rbx,[rax+0xb58]
  60b77e:	8b 75 d8             	mov    esi,DWORD PTR [rbp-0x28]
  60b781:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  60b784:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  60b788:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60b78c:	41 89 f0             	mov    r8d,esi
  60b78f:	48 89 de             	mov    rsi,rbx
  60b792:	48 89 c7             	mov    rdi,rax
  60b795:	e8 36 00 00 00       	call   60b7d0
  60b79a:	48 83 c4 28          	add    rsp,0x28
  60b79e:	5b                   	pop    rbx
  60b79f:	c9                   	leave
  60b7a0:	c3                   	ret
  60b7a1:	90                   	nop
  60b7a2:	55                   	push   rbp
  60b7a3:	48 89 e5             	mov    rbp,rsp
  60b7a6:	48 83 ec 10          	sub    rsp,0x10
  60b7aa:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  60b7ae:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  60b7b1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60b7b5:	48 8d 90 58 0b 00 00 	lea    rdx,[rax+0xb58]
  60b7bc:	8b 4d f4             	mov    ecx,DWORD PTR [rbp-0xc]
  60b7bf:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60b7c3:	89 ce                	mov    esi,ecx
  60b7c5:	48 89 c7             	mov    rdi,rax
  60b7c8:	e8 cd 12 00 00       	call   60ca9a
  60b7cd:	c9                   	leave
  60b7ce:	c3                   	ret
  60b7cf:	90                   	nop
  60b7d0:	55                   	push   rbp
  60b7d1:	48 89 e5             	mov    rbp,rsp
  60b7d4:	53                   	push   rbx
  60b7d5:	48 81 ec d8 00 00 00 	sub    rsp,0xd8
  60b7dc:	48 89 bd 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rdi
  60b7e3:	48 89 b5 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rsi
  60b7ea:	48 89 95 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rdx
  60b7f1:	89 8d 44 ff ff ff    	mov    DWORD PTR [rbp-0xbc],ecx
  60b7f7:	44 89 85 40 ff ff ff 	mov    DWORD PTR [rbp-0xc0],r8d
  60b7fe:	48 c7 45 b0 00 00 00 	mov    QWORD PTR [rbp-0x50],0x0
  60b805:	00 
  60b806:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60b80d:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  60b810:	85 c0                	test   eax,eax
  60b812:	7e 54                	jle    60b868
  60b814:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60b81b:	8b 50 28             	mov    edx,DWORD PTR [rax+0x28]
  60b81e:	48 8b 05 a3 2c 88 01 	mov    rax,QWORD PTR [rip+0x1882ca3]        # 1e8e4c8
  60b825:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  60b82c:	89 d6                	mov    esi,edx
  60b82e:	48 89 c7             	mov    rdi,rax
  60b831:	e8 f8 fb ea ff       	call   4bb42e
  60b836:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  60b83a:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  60b83f:	74 27                	je     60b868
  60b841:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  60b845:	48 89 c7             	mov    rdi,rax
  60b848:	e8 7d e6 ea ff       	call   4b9eca
  60b84d:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  60b854:	8b 52 24             	mov    edx,DWORD PTR [rdx+0x24]
  60b857:	39 d0                	cmp    eax,edx
  60b859:	0f 95 c0             	setne  al
  60b85c:	84 c0                	test   al,al
  60b85e:	74 08                	je     60b868
  60b860:	48 c7 45 b0 00 00 00 	mov    QWORD PTR [rbp-0x50],0x0
  60b867:	00 
  60b868:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  60b86f:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60b876:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b879:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  60b87c:	89 c6                	mov    esi,eax
  60b87e:	48 8b 05 9b 20 88 01 	mov    rax,QWORD PTR [rip+0x188209b]        # 1e8d920
  60b885:	48 89 c7             	mov    rdi,rax
  60b888:	e8 a3 84 0b 00       	call   6c3d30
  60b88d:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  60b890:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  60b894:	7e 6d                	jle    60b903
  60b896:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  60b899:	89 c6                	mov    esi,eax
  60b89b:	48 8b 05 7e 20 88 01 	mov    rax,QWORD PTR [rip+0x188207e]        # 1e8d920
  60b8a2:	48 89 c7             	mov    rdi,rax
  60b8a5:	e8 a6 b9 fc ff       	call   5d7250
  60b8aa:	83 f8 19             	cmp    eax,0x19
  60b8ad:	0f 94 c0             	sete   al
  60b8b0:	84 c0                	test   al,al
  60b8b2:	74 24                	je     60b8d8
  60b8b4:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60b8bb:	48 8d 90 58 0b 00 00 	lea    rdx,[rax+0xb58]
  60b8c2:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  60b8c5:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60b8cc:	89 ce                	mov    esi,ecx
  60b8ce:	48 89 c7             	mov    rdi,rax
  60b8d1:	e8 36 0d 00 00       	call   60c60c
  60b8d6:	eb 22                	jmp    60b8fa
  60b8d8:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60b8df:	48 8d 90 98 0a 00 00 	lea    rdx,[rax+0xa98]
  60b8e6:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  60b8e9:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60b8f0:	89 ce                	mov    esi,ecx
  60b8f2:	48 89 c7             	mov    rdi,rax
  60b8f5:	e8 12 0d 00 00       	call   60c60c
  60b8fa:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  60b8fe:	e9 6c ff ff ff       	jmp    60b86f
  60b903:	90                   	nop
  60b904:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60b90b:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60b912:	48 89 c7             	mov    rdi,rax
  60b915:	e8 7a 42 ff ff       	call   5ffb94
  60b91a:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  60b91e:	83 bd 40 ff ff ff 00 	cmp    DWORD PTR [rbp-0xc0],0x0
  60b925:	0f 84 be 0a 00 00    	je     60c3e9
  60b92b:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  60b932:	48 89 c7             	mov    rdi,rax
  60b935:	e8 6e 6a ee ff       	call   4f23a8
  60b93a:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  60b93e:	c6 45 d7 00          	mov    BYTE PTR [rbp-0x29],0x0
  60b942:	e9 11 03 00 00       	jmp    60bc58
  60b947:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b94b:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b94e:	85 c0                	test   eax,eax
  60b950:	75 15                	jne    60b967
  60b952:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b956:	48 89 c7             	mov    rdi,rax
  60b959:	e8 ae 69 ee ff       	call   4f230c
  60b95e:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  60b962:	e9 f1 02 00 00       	jmp    60bc58
  60b967:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b96b:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b96e:	89 c6                	mov    esi,eax
  60b970:	48 8b 05 a9 1f 88 01 	mov    rax,QWORD PTR [rip+0x1881fa9]        # 1e8d920
  60b977:	48 89 c7             	mov    rdi,rax
  60b97a:	e8 8f ba fc ff       	call   5d740e
  60b97f:	85 c0                	test   eax,eax
  60b981:	74 3b                	je     60b9be
  60b983:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60b98a:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b98d:	89 c6                	mov    esi,eax
  60b98f:	48 8b 05 8a 1f 88 01 	mov    rax,QWORD PTR [rip+0x1881f8a]        # 1e8d920
  60b996:	48 89 c7             	mov    rdi,rax
  60b999:	e8 70 ba fc ff       	call   5d740e
  60b99e:	85 c0                	test   eax,eax
  60b9a0:	74 1c                	je     60b9be
  60b9a2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b9a6:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60b9a9:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60b9b0:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b9b3:	39 c2                	cmp    edx,eax
  60b9b5:	74 07                	je     60b9be
  60b9b7:	b8 01 00 00 00       	mov    eax,0x1
  60b9bc:	eb 05                	jmp    60b9c3
  60b9be:	b8 00 00 00 00       	mov    eax,0x0
  60b9c3:	84 c0                	test   al,al
  60b9c5:	0f 84 86 00 00 00    	je     60ba51
  60b9cb:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b9cf:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b9d2:	89 c6                	mov    esi,eax
  60b9d4:	48 8b 05 45 1f 88 01 	mov    rax,QWORD PTR [rip+0x1881f45]        # 1e8d920
  60b9db:	48 89 c7             	mov    rdi,rax
  60b9de:	e8 f7 ac 00 00       	call   6166da
  60b9e3:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  60b9e6:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60b9ed:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b9f0:	89 c6                	mov    esi,eax
  60b9f2:	48 8b 05 27 1f 88 01 	mov    rax,QWORD PTR [rip+0x1881f27]        # 1e8d920
  60b9f9:	48 89 c7             	mov    rdi,rax
  60b9fc:	e8 d9 ac 00 00       	call   6166da
  60ba01:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  60ba04:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  60ba07:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  60ba0a:	7d 05                	jge    60ba11
  60ba0c:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  60ba0f:	eb 03                	jmp    60ba14
  60ba11:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  60ba14:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  60ba17:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  60ba1a:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  60ba1d:	7e 05                	jle    60ba24
  60ba1f:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  60ba22:	eb 03                	jmp    60ba27
  60ba24:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  60ba27:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  60ba2a:	81 7d e0 84 00 00 00 	cmp    DWORD PTR [rbp-0x20],0x84
  60ba31:	75 1e                	jne    60ba51
  60ba33:	81 7d e4 67 01 00 00 	cmp    DWORD PTR [rbp-0x1c],0x167
  60ba3a:	75 15                	jne    60ba51
  60ba3c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60ba40:	48 89 c7             	mov    rdi,rax
  60ba43:	e8 c4 68 ee ff       	call   4f230c
  60ba48:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  60ba4c:	e9 07 02 00 00       	jmp    60bc58
  60ba51:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60ba55:	0f b6 40 35          	movzx  eax,BYTE PTR [rax+0x35]
  60ba59:	84 c0                	test   al,al
  60ba5b:	74 13                	je     60ba70
  60ba5d:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60ba64:	0f b6 40 35          	movzx  eax,BYTE PTR [rax+0x35]
  60ba68:	84 c0                	test   al,al
  60ba6a:	0f 85 fa 01 00 00    	jne    60bc6a
  60ba70:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60ba74:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60ba77:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60ba7e:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60ba81:	39 c2                	cmp    edx,eax
  60ba83:	0f 84 f2 00 00 00    	je     60bb7b
  60ba89:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60ba8d:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60ba90:	89 c6                	mov    esi,eax
  60ba92:	48 8b 05 87 1e 88 01 	mov    rax,QWORD PTR [rip+0x1881e87]        # 1e8d920
  60ba99:	48 89 c7             	mov    rdi,rax
  60ba9c:	e8 6d b9 fc ff       	call   5d740e
  60baa1:	85 c0                	test   eax,eax
  60baa3:	0f 84 d9 00 00 00    	je     60bb82
  60baa9:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bab0:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bab3:	89 c6                	mov    esi,eax
  60bab5:	48 8b 05 64 1e 88 01 	mov    rax,QWORD PTR [rip+0x1881e64]        # 1e8d920
  60babc:	48 89 c7             	mov    rdi,rax
  60babf:	e8 4a b9 fc ff       	call   5d740e
  60bac4:	85 c0                	test   eax,eax
  60bac6:	0f 84 b6 00 00 00    	je     60bb82
  60bacc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bad0:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bad3:	89 c6                	mov    esi,eax
  60bad5:	48 8b 05 44 1e 88 01 	mov    rax,QWORD PTR [rip+0x1881e44]        # 1e8d920
  60badc:	48 89 c7             	mov    rdi,rax
  60badf:	e8 f6 ab 00 00       	call   6166da
  60bae4:	89 c3                	mov    ebx,eax
  60bae6:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60baed:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60baf0:	89 c6                	mov    esi,eax
  60baf2:	48 8b 05 27 1e 88 01 	mov    rax,QWORD PTR [rip+0x1881e27]        # 1e8d920
  60baf9:	48 89 c7             	mov    rdi,rax
  60bafc:	e8 d9 ab 00 00       	call   6166da
  60bb01:	39 c3                	cmp    ebx,eax
  60bb03:	74 76                	je     60bb7b
  60bb05:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bb09:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bb0c:	89 c6                	mov    esi,eax
  60bb0e:	48 8b 05 0b 1e 88 01 	mov    rax,QWORD PTR [rip+0x1881e0b]        # 1e8d920
  60bb15:	48 89 c7             	mov    rdi,rax
  60bb18:	e8 33 b7 fc ff       	call   5d7250
  60bb1d:	83 f8 0a             	cmp    eax,0xa
  60bb20:	75 60                	jne    60bb82
  60bb22:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bb29:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bb2c:	89 c6                	mov    esi,eax
  60bb2e:	48 8b 05 eb 1d 88 01 	mov    rax,QWORD PTR [rip+0x1881deb]        # 1e8d920
  60bb35:	48 89 c7             	mov    rdi,rax
  60bb38:	e8 13 b7 fc ff       	call   5d7250
  60bb3d:	83 f8 0a             	cmp    eax,0xa
  60bb40:	75 40                	jne    60bb82
  60bb42:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bb46:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bb49:	89 c6                	mov    esi,eax
  60bb4b:	48 8b 05 ce 1d 88 01 	mov    rax,QWORD PTR [rip+0x1881dce]        # 1e8d920
  60bb52:	48 89 c7             	mov    rdi,rax
  60bb55:	e8 42 b8 fc ff       	call   5d739c
  60bb5a:	89 c3                	mov    ebx,eax
  60bb5c:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bb63:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bb66:	89 c6                	mov    esi,eax
  60bb68:	48 8b 05 b1 1d 88 01 	mov    rax,QWORD PTR [rip+0x1881db1]        # 1e8d920
  60bb6f:	48 89 c7             	mov    rdi,rax
  60bb72:	e8 25 b8 fc ff       	call   5d739c
  60bb77:	39 c3                	cmp    ebx,eax
  60bb79:	75 07                	jne    60bb82
  60bb7b:	b8 01 00 00 00       	mov    eax,0x1
  60bb80:	eb 05                	jmp    60bb87
  60bb82:	b8 00 00 00 00       	mov    eax,0x0
  60bb87:	84 c0                	test   al,al
  60bb89:	74 2f                	je     60bbba
  60bb8b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bb8f:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bb92:	89 c6                	mov    esi,eax
  60bb94:	48 8b 05 85 1d 88 01 	mov    rax,QWORD PTR [rip+0x1881d85]        # 1e8d920
  60bb9b:	48 89 c7             	mov    rdi,rax
  60bb9e:	e8 ad b6 fc ff       	call   5d7250
  60bba3:	83 f8 19             	cmp    eax,0x19
  60bba6:	0f 95 c0             	setne  al
  60bba9:	84 c0                	test   al,al
  60bbab:	0f 84 bc 00 00 00    	je     60bc6d
  60bbb1:	c6 45 d7 01          	mov    BYTE PTR [rbp-0x29],0x1
  60bbb5:	e9 ba 00 00 00       	jmp    60bc74
  60bbba:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bbbe:	0f b6 40 32          	movzx  eax,BYTE PTR [rax+0x32]
  60bbc2:	3c 11                	cmp    al,0x11
  60bbc4:	75 14                	jne    60bbda
  60bbc6:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bbcd:	0f b6 40 32          	movzx  eax,BYTE PTR [rax+0x32]
  60bbd1:	3c 11                	cmp    al,0x11
  60bbd3:	75 73                	jne    60bc48
  60bbd5:	e9 9a 00 00 00       	jmp    60bc74
  60bbda:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bbde:	0f b6 40 32          	movzx  eax,BYTE PTR [rax+0x32]
  60bbe2:	3c 12                	cmp    al,0x12
  60bbe4:	74 62                	je     60bc48
  60bbe6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bbea:	0f b6 40 32          	movzx  eax,BYTE PTR [rax+0x32]
  60bbee:	3c 13                	cmp    al,0x13
  60bbf0:	74 56                	je     60bc48
  60bbf2:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bbf9:	0f b6 40 32          	movzx  eax,BYTE PTR [rax+0x32]
  60bbfd:	3c 12                	cmp    al,0x12
  60bbff:	74 47                	je     60bc48
  60bc01:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bc05:	0f b6 40 31          	movzx  eax,BYTE PTR [rax+0x31]
  60bc09:	84 c0                	test   al,al
  60bc0b:	74 20                	je     60bc2d
  60bc0d:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bc14:	0f b6 40 31          	movzx  eax,BYTE PTR [rax+0x31]
  60bc18:	0f b6 d0             	movzx  edx,al
  60bc1b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bc1f:	0f b6 40 31          	movzx  eax,BYTE PTR [rax+0x31]
  60bc23:	0f b6 c0             	movzx  eax,al
  60bc26:	83 c0 01             	add    eax,0x1
  60bc29:	39 c2                	cmp    edx,eax
  60bc2b:	74 43                	je     60bc70
  60bc2d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bc31:	0f b6 40 31          	movzx  eax,BYTE PTR [rax+0x31]
  60bc35:	3c 04                	cmp    al,0x4
  60bc37:	75 0f                	jne    60bc48
  60bc39:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bc40:	0f b6 40 31          	movzx  eax,BYTE PTR [rax+0x31]
  60bc44:	3c 01                	cmp    al,0x1
  60bc46:	74 2b                	je     60bc73
  60bc48:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bc4c:	48 89 c7             	mov    rdi,rax
  60bc4f:	e8 b8 66 ee ff       	call   4f230c
  60bc54:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  60bc58:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  60bc5d:	0f 95 c0             	setne  al
  60bc60:	84 c0                	test   al,al
  60bc62:	0f 85 df fc ff ff    	jne    60b947
  60bc68:	eb 0a                	jmp    60bc74
  60bc6a:	90                   	nop
  60bc6b:	eb 07                	jmp    60bc74
  60bc6d:	90                   	nop
  60bc6e:	eb 04                	jmp    60bc74
  60bc70:	90                   	nop
  60bc71:	eb 01                	jmp    60bc74
  60bc73:	90                   	nop
  60bc74:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  60bc79:	0f 84 66 06 00 00    	je     60c2e5
  60bc7f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bc83:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60bc86:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bc8d:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bc90:	39 c2                	cmp    edx,eax
  60bc92:	0f 84 f2 00 00 00    	je     60bd8a
  60bc98:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bc9c:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bc9f:	89 c6                	mov    esi,eax
  60bca1:	48 8b 05 78 1c 88 01 	mov    rax,QWORD PTR [rip+0x1881c78]        # 1e8d920
  60bca8:	48 89 c7             	mov    rdi,rax
  60bcab:	e8 5e b7 fc ff       	call   5d740e
  60bcb0:	85 c0                	test   eax,eax
  60bcb2:	0f 84 d9 00 00 00    	je     60bd91
  60bcb8:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bcbf:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bcc2:	89 c6                	mov    esi,eax
  60bcc4:	48 8b 05 55 1c 88 01 	mov    rax,QWORD PTR [rip+0x1881c55]        # 1e8d920
  60bccb:	48 89 c7             	mov    rdi,rax
  60bcce:	e8 3b b7 fc ff       	call   5d740e
  60bcd3:	85 c0                	test   eax,eax
  60bcd5:	0f 84 b6 00 00 00    	je     60bd91
  60bcdb:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bcdf:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bce2:	89 c6                	mov    esi,eax
  60bce4:	48 8b 05 35 1c 88 01 	mov    rax,QWORD PTR [rip+0x1881c35]        # 1e8d920
  60bceb:	48 89 c7             	mov    rdi,rax
  60bcee:	e8 e7 a9 00 00       	call   6166da
  60bcf3:	89 c3                	mov    ebx,eax
  60bcf5:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bcfc:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bcff:	89 c6                	mov    esi,eax
  60bd01:	48 8b 05 18 1c 88 01 	mov    rax,QWORD PTR [rip+0x1881c18]        # 1e8d920
  60bd08:	48 89 c7             	mov    rdi,rax
  60bd0b:	e8 ca a9 00 00       	call   6166da
  60bd10:	39 c3                	cmp    ebx,eax
  60bd12:	74 76                	je     60bd8a
  60bd14:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bd18:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bd1b:	89 c6                	mov    esi,eax
  60bd1d:	48 8b 05 fc 1b 88 01 	mov    rax,QWORD PTR [rip+0x1881bfc]        # 1e8d920
  60bd24:	48 89 c7             	mov    rdi,rax
  60bd27:	e8 24 b5 fc ff       	call   5d7250
  60bd2c:	83 f8 0a             	cmp    eax,0xa
  60bd2f:	75 60                	jne    60bd91
  60bd31:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bd38:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bd3b:	89 c6                	mov    esi,eax
  60bd3d:	48 8b 05 dc 1b 88 01 	mov    rax,QWORD PTR [rip+0x1881bdc]        # 1e8d920
  60bd44:	48 89 c7             	mov    rdi,rax
  60bd47:	e8 04 b5 fc ff       	call   5d7250
  60bd4c:	83 f8 0a             	cmp    eax,0xa
  60bd4f:	75 40                	jne    60bd91
  60bd51:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bd55:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bd58:	89 c6                	mov    esi,eax
  60bd5a:	48 8b 05 bf 1b 88 01 	mov    rax,QWORD PTR [rip+0x1881bbf]        # 1e8d920
  60bd61:	48 89 c7             	mov    rdi,rax
  60bd64:	e8 33 b6 fc ff       	call   5d739c
  60bd69:	89 c3                	mov    ebx,eax
  60bd6b:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bd72:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bd75:	89 c6                	mov    esi,eax
  60bd77:	48 8b 05 a2 1b 88 01 	mov    rax,QWORD PTR [rip+0x1881ba2]        # 1e8d920
  60bd7e:	48 89 c7             	mov    rdi,rax
  60bd81:	e8 16 b6 fc ff       	call   5d739c
  60bd86:	39 c3                	cmp    ebx,eax
  60bd88:	75 07                	jne    60bd91
  60bd8a:	b8 01 00 00 00       	mov    eax,0x1
  60bd8f:	eb 05                	jmp    60bd96
  60bd91:	b8 00 00 00 00       	mov    eax,0x0
  60bd96:	88 45 eb             	mov    BYTE PTR [rbp-0x15],al
  60bd99:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bd9d:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bda0:	89 c6                	mov    esi,eax
  60bda2:	48 8b 05 77 1b 88 01 	mov    rax,QWORD PTR [rip+0x1881b77]        # 1e8d920
  60bda9:	48 89 c7             	mov    rdi,rax
  60bdac:	e8 9f b4 fc ff       	call   5d7250
  60bdb1:	83 f8 19             	cmp    eax,0x19
  60bdb4:	75 22                	jne    60bdd8
  60bdb6:	80 7d eb 00          	cmp    BYTE PTR [rbp-0x15],0x0
  60bdba:	74 1c                	je     60bdd8
  60bdbc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bdc0:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  60bdc3:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bdca:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  60bdcd:	39 c2                	cmp    edx,eax
  60bdcf:	75 07                	jne    60bdd8
  60bdd1:	b8 01 00 00 00       	mov    eax,0x1
  60bdd6:	eb 05                	jmp    60bddd
  60bdd8:	b8 00 00 00 00       	mov    eax,0x0
  60bddd:	84 c0                	test   al,al
  60bddf:	74 48                	je     60be29
  60bde1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bde5:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60bde8:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60bdef:	89 d6                	mov    esi,edx
  60bdf1:	48 89 c7             	mov    rdi,rax
  60bdf4:	e8 a9 f9 ff ff       	call   60b7a2
  60bdf9:	48 83 bd 48 ff ff ff 	cmp    QWORD PTR [rbp-0xb8],0x0
  60be00:	00 
  60be01:	0f 84 f3 07 00 00    	je     60c5fa
  60be07:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60be0e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60be11:	48 83 c0 08          	add    rax,0x8
  60be15:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60be18:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  60be1f:	48 89 d7             	mov    rdi,rdx
  60be22:	ff d0                	call   rax
  60be24:	e9 d8 07 00 00       	jmp    60c601
  60be29:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60be2d:	0f b6 40 33          	movzx  eax,BYTE PTR [rax+0x33]
  60be31:	3c 06                	cmp    al,0x6
  60be33:	75 4e                	jne    60be83
  60be35:	80 7d eb 00          	cmp    BYTE PTR [rbp-0x15],0x0
  60be39:	74 48                	je     60be83
  60be3b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60be3f:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60be42:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60be49:	89 d6                	mov    esi,edx
  60be4b:	48 89 c7             	mov    rdi,rax
  60be4e:	e8 79 f7 ff ff       	call   60b5cc
  60be53:	48 83 bd 48 ff ff ff 	cmp    QWORD PTR [rbp-0xb8],0x0
  60be5a:	00 
  60be5b:	0f 84 9c 07 00 00    	je     60c5fd
  60be61:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60be68:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60be6b:	48 83 c0 08          	add    rax,0x8
  60be6f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60be72:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  60be79:	48 89 d7             	mov    rdi,rdx
  60be7c:	ff d0                	call   rax
  60be7e:	e9 7e 07 00 00       	jmp    60c601
  60be83:	0f b6 45 d7          	movzx  eax,BYTE PTR [rbp-0x29]
  60be87:	83 f0 01             	xor    eax,0x1
  60be8a:	84 c0                	test   al,al
  60be8c:	75 19                	jne    60bea7
  60be8e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60be92:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  60be95:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60be9c:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  60be9f:	39 c2                	cmp    edx,eax
  60bea1:	0f 8f 0e 04 00 00    	jg     60c2b5
  60bea7:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60beae:	c7 80 c0 09 00 00 01 	mov    DWORD PTR [rax+0x9c0],0x1
  60beb5:	00 00 00 
  60beb8:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  60bebd:	0f 84 c9 00 00 00    	je     60bf8c
  60bec3:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  60beca:	e9 8c 00 00 00       	jmp    60bf5b
  60becf:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  60bed2:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60bed9:	48 63 d2             	movsxd rdx,edx
  60bedc:	48 81 c2 c8 02 00 00 	add    rdx,0x2c8
  60bee3:	8b 54 90 08          	mov    edx,DWORD PTR [rax+rdx*4+0x8]
  60bee7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60beeb:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60beee:	39 c2                	cmp    edx,eax
  60bef0:	75 65                	jne    60bf57
  60bef2:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  60bef5:	48 98                	cdqe
  60bef7:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  60befe:	00 
  60beff:	48 8d 05 ba 22 d9 00 	lea    rax,[rip+0xd922ba]        # 139e1c0
  60bf06:	8b 14 02             	mov    edx,DWORD PTR [rdx+rax*1]
  60bf09:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60bf0d:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  60bf14:	41 b9 00 00 00 00    	mov    r9d,0x0
  60bf1a:	41 b8 00 00 00 00    	mov    r8d,0x0
  60bf20:	b9 00 00 00 00       	mov    ecx,0x0
  60bf25:	48 89 c6             	mov    rsi,rax
  60bf28:	48 8b 05 b9 0a 88 01 	mov    rax,QWORD PTR [rip+0x1880ab9]        # 1e8c9e8
  60bf2f:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60bf36:	e8 25 06 04 00       	call   64c560
  60bf3b:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  60bf3e:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60bf45:	48 63 d2             	movsxd rdx,edx
  60bf48:	48 81 c2 c8 02 00 00 	add    rdx,0x2c8
  60bf4f:	c7 44 90 08 00 00 00 	mov    DWORD PTR [rax+rdx*4+0x8],0x0
  60bf56:	00 
  60bf57:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  60bf5b:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  60bf5e:	83 f8 27             	cmp    eax,0x27
  60bf61:	0f 96 c0             	setbe  al
  60bf64:	84 c0                	test   al,al
  60bf66:	0f 85 63 ff ff ff    	jne    60becf
  60bf6c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bf70:	48 8d 50 18          	lea    rdx,[rax+0x18]
  60bf74:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60bf7b:	48 05 f8 0a 00 00    	add    rax,0xaf8
  60bf81:	48 89 d6             	mov    rsi,rdx
  60bf84:	48 89 c7             	mov    rdi,rax
  60bf87:	e8 a2 af 00 00       	call   616f2e
  60bf8c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bf90:	0f b6 40 36          	movzx  eax,BYTE PTR [rax+0x36]
  60bf94:	84 c0                	test   al,al
  60bf96:	0f 84 8d 00 00 00    	je     60c029
  60bf9c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bfa0:	c6 40 36 00          	mov    BYTE PTR [rax+0x36],0x0
  60bfa4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bfa8:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60bfab:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bfb2:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bfb5:	39 c2                	cmp    edx,eax
  60bfb7:	74 07                	je     60bfc0
  60bfb9:	b8 01 00 00 00       	mov    eax,0x1
  60bfbe:	eb 05                	jmp    60bfc5
  60bfc0:	b8 00 00 00 00       	mov    eax,0x0
  60bfc5:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  60bfc9:	44 8b 42 38          	mov    r8d,DWORD PTR [rdx+0x38]
  60bfcd:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  60bfd1:	8b 52 18             	mov    edx,DWORD PTR [rdx+0x18]
  60bfd4:	89 d7                	mov    edi,edx
  60bfd6:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  60bfda:	0f b6 52 34          	movzx  edx,BYTE PTR [rdx+0x34]
  60bfde:	0f be d2             	movsx  edx,dl
  60bfe1:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  60bfe5:	48 8d 71 3c          	lea    rsi,[rcx+0x3c]
  60bfe9:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  60bff0:	48 8b 99 90 0a 00 00 	mov    rbx,QWORD PTR [rcx+0xa90]
  60bff7:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  60bffe:	00 
  60bfff:	48 c7 44 24 08 00 00 	mov    QWORD PTR [rsp+0x8],0x0
  60c006:	00 00 
  60c008:	89 04 24             	mov    DWORD PTR [rsp],eax
  60c00b:	45 89 c1             	mov    r9d,r8d
  60c00e:	41 89 f8             	mov    r8d,edi
  60c011:	89 d1                	mov    ecx,edx
  60c013:	48 89 f2             	mov    rdx,rsi
  60c016:	48 89 de             	mov    rsi,rbx
  60c019:	48 8b 05 c8 09 88 01 	mov    rax,QWORD PTR [rip+0x18809c8]        # 1e8c9e8
  60c020:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60c024:	e8 d5 4b 10 00       	call   710bfe
  60c029:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c02d:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c030:	89 c6                	mov    esi,eax
  60c032:	48 8b 05 e7 18 88 01 	mov    rax,QWORD PTR [rip+0x18818e7]        # 1e8d920
  60c039:	48 89 c7             	mov    rdi,rax
  60c03c:	e8 0f b2 fc ff       	call   5d7250
  60c041:	83 f8 19             	cmp    eax,0x19
  60c044:	75 0e                	jne    60c054
  60c046:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  60c04b:	74 07                	je     60c054
  60c04d:	b8 01 00 00 00       	mov    eax,0x1
  60c052:	eb 05                	jmp    60c059
  60c054:	b8 00 00 00 00       	mov    eax,0x0
  60c059:	84 c0                	test   al,al
  60c05b:	0f 84 58 01 00 00    	je     60c1b9
  60c061:	48 c7 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],0x0
  60c068:	00 00 00 00 
  60c06c:	48 c7 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],0x0
  60c073:	00 00 00 00 
  60c077:	48 c7 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],0x0
  60c07e:	00 00 00 00 
  60c082:	48 c7 85 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],0x0
  60c089:	00 00 00 00 
  60c08d:	48 c7 45 80 00 00 00 	mov    QWORD PTR [rbp-0x80],0x0
  60c094:	00 
  60c095:	48 c7 45 88 00 00 00 	mov    QWORD PTR [rbp-0x78],0x0
  60c09c:	00 
  60c09d:	48 c7 45 90 00 00 00 	mov    QWORD PTR [rbp-0x70],0x0
  60c0a4:	00 
  60c0a5:	48 c7 45 98 00 00 00 	mov    QWORD PTR [rbp-0x68],0x0
  60c0ac:	00 
  60c0ad:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c0b1:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c0b4:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  60c0b8:	89 c6                	mov    esi,eax
  60c0ba:	48 8b 05 5f 18 88 01 	mov    rax,QWORD PTR [rip+0x188185f]        # 1e8d920
  60c0c1:	48 89 c7             	mov    rdi,rax
  60c0c4:	e8 85 a5 00 00       	call   61664e
  60c0c9:	85 c0                	test   eax,eax
  60c0cb:	0f 95 c0             	setne  al
  60c0ce:	84 c0                	test   al,al
  60c0d0:	74 5e                	je     60c130
  60c0d2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c0d6:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  60c0d9:	48 8b 05 e0 10 88 01 	mov    rax,QWORD PTR [rip+0x18810e0]        # 1e8d1c0
  60c0e0:	48 8d 98 00 39 02 00 	lea    rbx,[rax+0x23900]
  60c0e7:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
  60c0eb:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  60c0f2:	48 89 de             	mov    rsi,rbx
  60c0f5:	48 89 c7             	mov    rdi,rax
  60c0f8:	b8 00 00 00 00       	mov    eax,0x0
  60c0fd:	e8 b6 fe e3 ff       	call   44bfb8
  60c102:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60c106:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  60c10c:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  60c113:	48 89 d1             	mov    rcx,rdx
  60c116:	ba 3b 00 00 00       	mov    edx,0x3b
  60c11b:	89 c6                	mov    esi,eax
  60c11d:	48 8b 05 c4 08 88 01 	mov    rax,QWORD PTR [rip+0x18808c4]        # 1e8c9e8
  60c124:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60c12b:	e8 2a 21 04 00       	call   64e25a
  60c130:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c137:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c13a:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  60c13e:	89 c6                	mov    esi,eax
  60c140:	48 8b 05 d9 17 88 01 	mov    rax,QWORD PTR [rip+0x18817d9]        # 1e8d920
  60c147:	48 89 c7             	mov    rdi,rax
  60c14a:	e8 ff a4 00 00       	call   61664e
  60c14f:	85 c0                	test   eax,eax
  60c151:	0f 95 c0             	setne  al
  60c154:	84 c0                	test   al,al
  60c156:	74 61                	je     60c1b9
  60c158:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c15f:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  60c162:	48 8b 05 57 10 88 01 	mov    rax,QWORD PTR [rip+0x1881057]        # 1e8d1c0
  60c169:	48 8d 98 00 39 02 00 	lea    rbx,[rax+0x23900]
  60c170:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
  60c174:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  60c17b:	48 89 de             	mov    rsi,rbx
  60c17e:	48 89 c7             	mov    rdi,rax
  60c181:	b8 00 00 00 00       	mov    eax,0x0
  60c186:	e8 2d fe e3 ff       	call   44bfb8
  60c18b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60c18f:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  60c195:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  60c19c:	48 89 d1             	mov    rcx,rdx
  60c19f:	ba 3c 00 00 00       	mov    edx,0x3c
  60c1a4:	89 c6                	mov    esi,eax
  60c1a6:	48 8b 05 3b 08 88 01 	mov    rax,QWORD PTR [rip+0x188083b]        # 1e8c9e8
  60c1ad:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60c1b4:	e8 a1 20 04 00       	call   64e25a
  60c1b9:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  60c1c0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c1c4:	48 89 d6             	mov    rsi,rdx
  60c1c7:	48 89 c7             	mov    rdi,rax
  60c1ca:	e8 2b a3 00 00       	call   6164fa
  60c1cf:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c1d6:	0f b6 80 d4 0c 00 00 	movzx  eax,BYTE PTR [rax+0xcd4]
  60c1dd:	84 c0                	test   al,al
  60c1df:	0f 84 87 00 00 00    	je     60c26c
  60c1e5:	83 bd 44 ff ff ff 00 	cmp    DWORD PTR [rbp-0xbc],0x0
  60c1ec:	74 7e                	je     60c26c
  60c1ee:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c1f2:	c6 40 36 01          	mov    BYTE PTR [rax+0x36],0x1
  60c1f6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c1fa:	8b 58 38             	mov    ebx,DWORD PTR [rax+0x38]
  60c1fd:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c201:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  60c204:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c208:	44 8b 40 2c          	mov    r8d,DWORD PTR [rax+0x2c]
  60c20c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c210:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c213:	89 c7                	mov    edi,eax
  60c215:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c219:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60c21d:	0f be d0             	movsx  edx,al
  60c220:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c224:	48 8d 70 3c          	lea    rsi,[rax+0x3c]
  60c228:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c22f:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60c236:	c7 44 24 18 01 00 00 	mov    DWORD PTR [rsp+0x18],0x1
  60c23d:	00 
  60c23e:	89 5c 24 10          	mov    DWORD PTR [rsp+0x10],ebx
  60c242:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  60c246:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  60c24b:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  60c24e:	45 89 c1             	mov    r9d,r8d
  60c251:	41 89 f8             	mov    r8d,edi
  60c254:	89 d1                	mov    ecx,edx
  60c256:	48 89 f2             	mov    rdx,rsi
  60c259:	48 89 c6             	mov    rsi,rax
  60c25c:	48 8b 05 85 07 88 01 	mov    rax,QWORD PTR [rip+0x1880785]        # 1e8c9e8
  60c263:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60c267:	e8 42 36 10 00       	call   70f8ae
  60c26c:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c273:	c7 80 c0 09 00 00 00 	mov    DWORD PTR [rax+0x9c0],0x0
  60c27a:	00 00 00 
  60c27d:	48 83 bd 48 ff ff ff 	cmp    QWORD PTR [rbp-0xb8],0x0
  60c284:	00 
  60c285:	74 1d                	je     60c2a4
  60c287:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c28e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60c291:	48 83 c0 08          	add    rax,0x8
  60c295:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60c298:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  60c29f:	48 89 d7             	mov    rdi,rdx
  60c2a2:	ff d0                	call   rax
  60c2a4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c2a8:	48 89 85 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rax
  60c2af:	90                   	nop
  60c2b0:	e9 33 02 00 00       	jmp    60c4e8
  60c2b5:	48 83 bd 48 ff ff ff 	cmp    QWORD PTR [rbp-0xb8],0x0
  60c2bc:	00 
  60c2bd:	0f 84 3d 03 00 00    	je     60c600
  60c2c3:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c2ca:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60c2cd:	48 83 c0 08          	add    rax,0x8
  60c2d1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60c2d4:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  60c2db:	48 89 d7             	mov    rdi,rdx
  60c2de:	ff d0                	call   rax
  60c2e0:	e9 1c 03 00 00       	jmp    60c601
  60c2e5:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  60c2ec:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  60c2f3:	48 89 d6             	mov    rsi,rdx
  60c2f6:	48 89 c7             	mov    rdi,rax
  60c2f9:	e8 12 85 ec ff       	call   4d4810
  60c2fe:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c305:	0f b6 80 d4 0c 00 00 	movzx  eax,BYTE PTR [rax+0xcd4]
  60c30c:	84 c0                	test   al,al
  60c30e:	0f 84 a0 00 00 00    	je     60c3b4
  60c314:	83 bd 44 ff ff ff 00 	cmp    DWORD PTR [rbp-0xbc],0x0
  60c31b:	0f 84 93 00 00 00    	je     60c3b4
  60c321:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c328:	c6 40 36 01          	mov    BYTE PTR [rax+0x36],0x1
  60c32c:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c333:	8b 58 38             	mov    ebx,DWORD PTR [rax+0x38]
  60c336:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c33d:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  60c340:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c347:	44 8b 40 2c          	mov    r8d,DWORD PTR [rax+0x2c]
  60c34b:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c352:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c355:	89 c7                	mov    edi,eax
  60c357:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c35e:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60c362:	0f be d0             	movsx  edx,al
  60c365:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c36c:	48 8d 70 3c          	lea    rsi,[rax+0x3c]
  60c370:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c377:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60c37e:	c7 44 24 18 01 00 00 	mov    DWORD PTR [rsp+0x18],0x1
  60c385:	00 
  60c386:	89 5c 24 10          	mov    DWORD PTR [rsp+0x10],ebx
  60c38a:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  60c38e:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  60c393:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  60c396:	45 89 c1             	mov    r9d,r8d
  60c399:	41 89 f8             	mov    r8d,edi
  60c39c:	89 d1                	mov    ecx,edx
  60c39e:	48 89 f2             	mov    rdx,rsi
  60c3a1:	48 89 c6             	mov    rsi,rax
  60c3a4:	48 8b 05 3d 06 88 01 	mov    rax,QWORD PTR [rip+0x188063d]        # 1e8c9e8
  60c3ab:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60c3af:	e8 fa 34 10 00       	call   70f8ae
  60c3b4:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c3bb:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c3be:	89 45 a8             	mov    DWORD PTR [rbp-0x58],eax
  60c3c1:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c3c8:	48 8d 90 b8 0b 00 00 	lea    rdx,[rax+0xbb8]
  60c3cf:	48 8d 45 a8          	lea    rax,[rbp-0x58]
  60c3d3:	48 89 c6             	mov    rsi,rax
  60c3d6:	48 89 d7             	mov    rdi,rdx
  60c3d9:	e8 92 73 ee ff       	call   4f3770
  60c3de:	c7 00 01 00 00 00    	mov    DWORD PTR [rax],0x1
  60c3e4:	e9 ff 00 00 00       	jmp    60c4e8
  60c3e9:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  60c3f0:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  60c3f7:	48 89 d6             	mov    rsi,rdx
  60c3fa:	48 89 c7             	mov    rdi,rax
  60c3fd:	e8 0e 84 ec ff       	call   4d4810
  60c402:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c409:	0f b6 80 d4 0c 00 00 	movzx  eax,BYTE PTR [rax+0xcd4]
  60c410:	84 c0                	test   al,al
  60c412:	0f 84 a0 00 00 00    	je     60c4b8
  60c418:	83 bd 44 ff ff ff 00 	cmp    DWORD PTR [rbp-0xbc],0x0
  60c41f:	0f 84 93 00 00 00    	je     60c4b8
  60c425:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c42c:	c6 40 36 01          	mov    BYTE PTR [rax+0x36],0x1
  60c430:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c437:	8b 58 38             	mov    ebx,DWORD PTR [rax+0x38]
  60c43a:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c441:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  60c444:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c44b:	44 8b 40 2c          	mov    r8d,DWORD PTR [rax+0x2c]
  60c44f:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c456:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c459:	89 c7                	mov    edi,eax
  60c45b:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c462:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60c466:	0f be d0             	movsx  edx,al
  60c469:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c470:	48 8d 70 3c          	lea    rsi,[rax+0x3c]
  60c474:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c47b:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60c482:	c7 44 24 18 01 00 00 	mov    DWORD PTR [rsp+0x18],0x1
  60c489:	00 
  60c48a:	89 5c 24 10          	mov    DWORD PTR [rsp+0x10],ebx
  60c48e:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  60c492:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  60c497:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  60c49a:	45 89 c1             	mov    r9d,r8d
  60c49d:	41 89 f8             	mov    r8d,edi
  60c4a0:	89 d1                	mov    ecx,edx
  60c4a2:	48 89 f2             	mov    rdx,rsi
  60c4a5:	48 89 c6             	mov    rsi,rax
  60c4a8:	48 8b 05 39 05 88 01 	mov    rax,QWORD PTR [rip+0x1880539]        # 1e8c9e8
  60c4af:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60c4b3:	e8 f6 33 10 00       	call   70f8ae
  60c4b8:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c4bf:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c4c2:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  60c4c5:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c4cc:	48 8d 90 b8 0b 00 00 	lea    rdx,[rax+0xbb8]
  60c4d3:	48 8d 45 ac          	lea    rax,[rbp-0x54]
  60c4d7:	48 89 c6             	mov    rsi,rax
  60c4da:	48 89 d7             	mov    rdi,rdx
  60c4dd:	e8 8e 72 ee ff       	call   4f3770
  60c4e2:	c7 00 01 00 00 00    	mov    DWORD PTR [rax],0x1
  60c4e8:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c4ef:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c4f2:	89 c6                	mov    esi,eax
  60c4f4:	48 8b 05 25 14 88 01 	mov    rax,QWORD PTR [rip+0x1881425]        # 1e8d920
  60c4fb:	48 89 c7             	mov    rdi,rax
  60c4fe:	e8 4d ad fc ff       	call   5d7250
  60c503:	83 f8 19             	cmp    eax,0x19
  60c506:	75 0e                	jne    60c516
  60c508:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  60c50d:	74 07                	je     60c516
  60c50f:	b8 01 00 00 00       	mov    eax,0x1
  60c514:	eb 05                	jmp    60c51b
  60c516:	b8 00 00 00 00       	mov    eax,0x0
  60c51b:	84 c0                	test   al,al
  60c51d:	0f 84 de 00 00 00    	je     60c601
  60c523:	48 c7 45 80 00 00 00 	mov    QWORD PTR [rbp-0x80],0x0
  60c52a:	00 
  60c52b:	48 c7 45 88 00 00 00 	mov    QWORD PTR [rbp-0x78],0x0
  60c532:	00 
  60c533:	48 c7 45 90 00 00 00 	mov    QWORD PTR [rbp-0x70],0x0
  60c53a:	00 
  60c53b:	48 c7 45 98 00 00 00 	mov    QWORD PTR [rbp-0x68],0x0
  60c542:	00 
  60c543:	48 c7 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],0x0
  60c54a:	00 00 00 00 
  60c54e:	48 c7 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],0x0
  60c555:	00 00 00 00 
  60c559:	48 c7 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],0x0
  60c560:	00 00 00 00 
  60c564:	48 c7 85 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],0x0
  60c56b:	00 00 00 00 
  60c56f:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c576:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c579:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  60c580:	89 c6                	mov    esi,eax
  60c582:	48 8b 05 97 13 88 01 	mov    rax,QWORD PTR [rip+0x1881397]        # 1e8d920
  60c589:	48 89 c7             	mov    rdi,rax
  60c58c:	e8 bd a0 00 00       	call   61664e
  60c591:	85 c0                	test   eax,eax
  60c593:	0f 95 c0             	setne  al
  60c596:	84 c0                	test   al,al
  60c598:	74 67                	je     60c601
  60c59a:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c5a1:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  60c5a4:	48 8b 05 15 0c 88 01 	mov    rax,QWORD PTR [rip+0x1880c15]        # 1e8d1c0
  60c5ab:	48 8d 98 00 39 02 00 	lea    rbx,[rax+0x23900]
  60c5b2:	48 8d 8d 60 ff ff ff 	lea    rcx,[rbp-0xa0]
  60c5b9:	48 8d 45 80          	lea    rax,[rbp-0x80]
  60c5bd:	48 89 de             	mov    rsi,rbx
  60c5c0:	48 89 c7             	mov    rdi,rax
  60c5c3:	b8 00 00 00 00       	mov    eax,0x0
  60c5c8:	e8 eb f9 e3 ff       	call   44bfb8
  60c5cd:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60c5d1:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  60c5d7:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  60c5db:	48 89 d1             	mov    rcx,rdx
  60c5de:	ba 3c 00 00 00       	mov    edx,0x3c
  60c5e3:	89 c6                	mov    esi,eax
  60c5e5:	48 8b 05 fc 03 88 01 	mov    rax,QWORD PTR [rip+0x18803fc]        # 1e8c9e8
  60c5ec:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60c5f3:	e8 62 1c 04 00       	call   64e25a
  60c5f8:	eb 07                	jmp    60c601
  60c5fa:	90                   	nop
  60c5fb:	eb 04                	jmp    60c601
  60c5fd:	90                   	nop
  60c5fe:	eb 01                	jmp    60c601
  60c600:	90                   	nop
  60c601:	48 81 c4 d8 00 00 00 	add    rsp,0xd8
  60c608:	5b                   	pop    rbx
  60c609:	c9                   	leave
  60c60a:	c3                   	ret
  60c60b:	90                   	nop
  60c60c:	55                   	push   rbp
  60c60d:	48 89 e5             	mov    rbp,rsp
  60c610:	53                   	push   rbx
  60c611:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
  60c618:	48 89 bd 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rdi
  60c61f:	89 b5 74 ff ff ff    	mov    DWORD PTR [rbp-0x8c],esi
  60c625:	48 89 95 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rdx
  60c62c:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  60c633:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  60c63a:	48 89 c7             	mov    rdi,rax
  60c63d:	e8 66 5d ee ff       	call   4f23a8
  60c642:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60c646:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60c64d:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60c654:	48 89 c7             	mov    rdi,rax
  60c657:	e8 38 35 ff ff       	call   5ffb94
  60c65c:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  60c660:	e9 7d 03 00 00       	jmp    60c9e2
  60c665:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c669:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c66c:	85 c0                	test   eax,eax
  60c66e:	75 15                	jne    60c685
  60c670:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c674:	48 89 c7             	mov    rdi,rax
  60c677:	e8 90 5c ee ff       	call   4f230c
  60c67c:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60c680:	e9 5d 03 00 00       	jmp    60c9e2
  60c685:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c689:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60c68c:	8b 85 74 ff ff ff    	mov    eax,DWORD PTR [rbp-0x8c]
  60c692:	39 c2                	cmp    edx,eax
  60c694:	74 79                	je     60c70f
  60c696:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c69a:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c69d:	89 c6                	mov    esi,eax
  60c69f:	48 8b 05 7a 12 88 01 	mov    rax,QWORD PTR [rip+0x188127a]        # 1e8d920
  60c6a6:	48 89 c7             	mov    rdi,rax
  60c6a9:	e8 60 ad fc ff       	call   5d740e
  60c6ae:	85 c0                	test   eax,eax
  60c6b0:	74 64                	je     60c716
  60c6b2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c6b6:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c6b9:	89 c6                	mov    esi,eax
  60c6bb:	48 8b 05 5e 12 88 01 	mov    rax,QWORD PTR [rip+0x188125e]        # 1e8d920
  60c6c2:	48 89 c7             	mov    rdi,rax
  60c6c5:	e8 10 a0 00 00       	call   6166da
  60c6ca:	3b 85 74 ff ff ff    	cmp    eax,DWORD PTR [rbp-0x8c]
  60c6d0:	74 3d                	je     60c70f
  60c6d2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c6d6:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c6d9:	89 c6                	mov    esi,eax
  60c6db:	48 8b 05 3e 12 88 01 	mov    rax,QWORD PTR [rip+0x188123e]        # 1e8d920
  60c6e2:	48 89 c7             	mov    rdi,rax
  60c6e5:	e8 66 ab fc ff       	call   5d7250
  60c6ea:	83 f8 0a             	cmp    eax,0xa
  60c6ed:	75 27                	jne    60c716
  60c6ef:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c6f3:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c6f6:	89 c6                	mov    esi,eax
  60c6f8:	48 8b 05 21 12 88 01 	mov    rax,QWORD PTR [rip+0x1881221]        # 1e8d920
  60c6ff:	48 89 c7             	mov    rdi,rax
  60c702:	e8 95 ac fc ff       	call   5d739c
  60c707:	3b 85 74 ff ff ff    	cmp    eax,DWORD PTR [rbp-0x8c]
  60c70d:	75 07                	jne    60c716
  60c70f:	b8 01 00 00 00       	mov    eax,0x1
  60c714:	eb 05                	jmp    60c71b
  60c716:	b8 00 00 00 00       	mov    eax,0x0
  60c71b:	84 c0                	test   al,al
  60c71d:	0f 84 af 02 00 00    	je     60c9d2
  60c723:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c727:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c72a:	89 c6                	mov    esi,eax
  60c72c:	48 8b 05 ed 11 88 01 	mov    rax,QWORD PTR [rip+0x18811ed]        # 1e8d920
  60c733:	48 89 c7             	mov    rdi,rax
  60c736:	e8 15 ab fc ff       	call   5d7250
  60c73b:	83 f8 19             	cmp    eax,0x19
  60c73e:	75 0e                	jne    60c74e
  60c740:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  60c745:	74 07                	je     60c74e
  60c747:	b8 01 00 00 00       	mov    eax,0x1
  60c74c:	eb 05                	jmp    60c753
  60c74e:	b8 00 00 00 00       	mov    eax,0x0
  60c753:	84 c0                	test   al,al
  60c755:	0f 84 bd 00 00 00    	je     60c818
  60c75b:	48 c7 45 a0 00 00 00 	mov    QWORD PTR [rbp-0x60],0x0
  60c762:	00 
  60c763:	48 c7 45 a8 00 00 00 	mov    QWORD PTR [rbp-0x58],0x0
  60c76a:	00 
  60c76b:	48 c7 45 b0 00 00 00 	mov    QWORD PTR [rbp-0x50],0x0
  60c772:	00 
  60c773:	48 c7 45 b8 00 00 00 	mov    QWORD PTR [rbp-0x48],0x0
  60c77a:	00 
  60c77b:	48 c7 45 80 00 00 00 	mov    QWORD PTR [rbp-0x80],0x0
  60c782:	00 
  60c783:	48 c7 45 88 00 00 00 	mov    QWORD PTR [rbp-0x78],0x0
  60c78a:	00 
  60c78b:	48 c7 45 90 00 00 00 	mov    QWORD PTR [rbp-0x70],0x0
  60c792:	00 
  60c793:	48 c7 45 98 00 00 00 	mov    QWORD PTR [rbp-0x68],0x0
  60c79a:	00 
  60c79b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c79f:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c7a2:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  60c7a6:	89 c6                	mov    esi,eax
  60c7a8:	48 8b 05 71 11 88 01 	mov    rax,QWORD PTR [rip+0x1881171]        # 1e8d920
  60c7af:	48 89 c7             	mov    rdi,rax
  60c7b2:	e8 97 9e 00 00       	call   61664e
  60c7b7:	85 c0                	test   eax,eax
  60c7b9:	0f 95 c0             	setne  al
  60c7bc:	84 c0                	test   al,al
  60c7be:	74 58                	je     60c818
  60c7c0:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c7c4:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  60c7c7:	48 8b 05 f2 09 88 01 	mov    rax,QWORD PTR [rip+0x18809f2]        # 1e8d1c0
  60c7ce:	48 8d 98 00 39 02 00 	lea    rbx,[rax+0x23900]
  60c7d5:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
  60c7d9:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  60c7dd:	48 89 de             	mov    rsi,rbx
  60c7e0:	48 89 c7             	mov    rdi,rax
  60c7e3:	b8 00 00 00 00       	mov    eax,0x0
  60c7e8:	e8 cb f7 e3 ff       	call   44bfb8
  60c7ed:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60c7f1:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  60c7f7:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  60c7fb:	48 89 d1             	mov    rcx,rdx
  60c7fe:	ba 3b 00 00 00       	mov    edx,0x3b
  60c803:	89 c6                	mov    esi,eax
  60c805:	48 8b 05 dc 01 88 01 	mov    rax,QWORD PTR [rip+0x18801dc]        # 1e8c9e8
  60c80c:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60c813:	e8 42 1a 04 00       	call   64e25a
  60c818:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  60c81d:	0f 84 c7 00 00 00    	je     60c8ea
  60c823:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  60c82a:	e9 8c 00 00 00       	jmp    60c8bb
  60c82f:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  60c832:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60c839:	48 63 d2             	movsxd rdx,edx
  60c83c:	48 81 c2 c8 02 00 00 	add    rdx,0x2c8
  60c843:	8b 54 90 08          	mov    edx,DWORD PTR [rax+rdx*4+0x8]
  60c847:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c84b:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c84e:	39 c2                	cmp    edx,eax
  60c850:	75 65                	jne    60c8b7
  60c852:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  60c855:	48 98                	cdqe
  60c857:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  60c85e:	00 
  60c85f:	48 8d 05 5a 19 d9 00 	lea    rax,[rip+0xd9195a]        # 139e1c0
  60c866:	8b 14 02             	mov    edx,DWORD PTR [rdx+rax*1]
  60c869:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60c86d:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  60c874:	41 b9 00 00 00 00    	mov    r9d,0x0
  60c87a:	41 b8 00 00 00 00    	mov    r8d,0x0
  60c880:	b9 00 00 00 00       	mov    ecx,0x0
  60c885:	48 89 c6             	mov    rsi,rax
  60c888:	48 8b 05 59 01 88 01 	mov    rax,QWORD PTR [rip+0x1880159]        # 1e8c9e8
  60c88f:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60c896:	e8 c5 fc 03 00       	call   64c560
  60c89b:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  60c89e:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60c8a5:	48 63 d2             	movsxd rdx,edx
  60c8a8:	48 81 c2 c8 02 00 00 	add    rdx,0x2c8
  60c8af:	c7 44 90 08 00 00 00 	mov    DWORD PTR [rax+rdx*4+0x8],0x0
  60c8b6:	00 
  60c8b7:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  60c8bb:	83 7d ec 09          	cmp    DWORD PTR [rbp-0x14],0x9
  60c8bf:	0f 9e c0             	setle  al
  60c8c2:	84 c0                	test   al,al
  60c8c4:	0f 85 65 ff ff ff    	jne    60c82f
  60c8ca:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c8ce:	48 8d 50 18          	lea    rdx,[rax+0x18]
  60c8d2:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60c8d9:	48 05 f8 0a 00 00    	add    rax,0xaf8
  60c8df:	48 89 d6             	mov    rsi,rdx
  60c8e2:	48 89 c7             	mov    rdi,rax
  60c8e5:	e8 44 a6 00 00       	call   616f2e
  60c8ea:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  60c8f1:	00 
  60c8f2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c8f6:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c8f9:	89 c2                	mov    edx,eax
  60c8fb:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60c902:	89 d6                	mov    esi,edx
  60c904:	48 89 c7             	mov    rdi,rax
  60c907:	e8 2a 22 00 00       	call   60eb36
  60c90c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c910:	0f b6 40 36          	movzx  eax,BYTE PTR [rax+0x36]
  60c914:	84 c0                	test   al,al
  60c916:	74 6f                	je     60c987
  60c918:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c91c:	c6 40 36 00          	mov    BYTE PTR [rax+0x36],0x0
  60c920:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c924:	8b 70 38             	mov    esi,DWORD PTR [rax+0x38]
  60c927:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c92b:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c92e:	89 c1                	mov    ecx,eax
  60c930:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c934:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60c938:	0f be d0             	movsx  edx,al
  60c93b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c93f:	48 8d 58 3c          	lea    rbx,[rax+0x3c]
  60c943:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60c94a:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60c951:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  60c958:	00 
  60c959:	48 c7 44 24 08 00 00 	mov    QWORD PTR [rsp+0x8],0x0
  60c960:	00 00 
  60c962:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  60c969:	41 89 f1             	mov    r9d,esi
  60c96c:	41 89 c8             	mov    r8d,ecx
  60c96f:	89 d1                	mov    ecx,edx
  60c971:	48 89 da             	mov    rdx,rbx
  60c974:	48 89 c6             	mov    rsi,rax
  60c977:	48 8b 05 6a 00 88 01 	mov    rax,QWORD PTR [rip+0x188006a]        # 1e8c9e8
  60c97e:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60c982:	e8 77 42 10 00       	call   710bfe
  60c987:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c98b:	48 89 c7             	mov    rdi,rax
  60c98e:	e8 79 59 ee ff       	call   4f230c
  60c993:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  60c997:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c99b:	48 89 c7             	mov    rdi,rax
  60c99e:	e8 a1 59 ee ff       	call   4f2344
  60c9a3:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  60c9a8:	74 17                	je     60c9c1
  60c9aa:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c9ae:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60c9b1:	48 83 c0 08          	add    rax,0x8
  60c9b5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60c9b8:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  60c9bc:	48 89 d7             	mov    rdi,rdx
  60c9bf:	ff d0                	call   rax
  60c9c1:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  60c9c5:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60c9c9:	c7 45 cc 01 00 00 00 	mov    DWORD PTR [rbp-0x34],0x1
  60c9d0:	eb 10                	jmp    60c9e2
  60c9d2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c9d6:	48 89 c7             	mov    rdi,rax
  60c9d9:	e8 2e 59 ee ff       	call   4f230c
  60c9de:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60c9e2:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  60c9e7:	0f 95 c0             	setne  al
  60c9ea:	84 c0                	test   al,al
  60c9ec:	0f 85 73 fc ff ff    	jne    60c665
  60c9f2:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  60c9f5:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
  60c9fc:	5b                   	pop    rbx
  60c9fd:	c9                   	leave
  60c9fe:	c3                   	ret
  60c9ff:	90                   	nop
  60ca00:	55                   	push   rbp
  60ca01:	48 89 e5             	mov    rbp,rsp
  60ca04:	48 83 ec 30          	sub    rsp,0x30
  60ca08:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  60ca0c:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  60ca0f:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  60ca13:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60ca17:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60ca1e:	48 89 c7             	mov    rdi,rax
  60ca21:	e8 6e 31 ff ff       	call   5ffb94
  60ca26:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  60ca2a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60ca2e:	48 89 c7             	mov    rdi,rax
  60ca31:	e8 72 59 ee ff       	call   4f23a8
  60ca36:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  60ca3a:	eb 4b                	jmp    60ca87
  60ca3c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60ca40:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60ca43:	85 c0                	test   eax,eax
  60ca45:	74 0c                	je     60ca53
  60ca47:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60ca4b:	0f b6 40 37          	movzx  eax,BYTE PTR [rax+0x37]
  60ca4f:	84 c0                	test   al,al
  60ca51:	74 12                	je     60ca65
  60ca53:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60ca57:	48 89 c7             	mov    rdi,rax
  60ca5a:	e8 ad 58 ee ff       	call   4f230c
  60ca5f:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  60ca63:	eb 22                	jmp    60ca87
  60ca65:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60ca69:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60ca6c:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  60ca6f:	75 06                	jne    60ca77
  60ca71:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60ca75:	eb 21                	jmp    60ca98
  60ca77:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60ca7b:	48 89 c7             	mov    rdi,rax
  60ca7e:	e8 89 58 ee ff       	call   4f230c
  60ca83:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  60ca87:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  60ca8c:	0f 95 c0             	setne  al
  60ca8f:	84 c0                	test   al,al
  60ca91:	75 a9                	jne    60ca3c
  60ca93:	b8 00 00 00 00       	mov    eax,0x0
  60ca98:	c9                   	leave
  60ca99:	c3                   	ret
  60ca9a:	55                   	push   rbp
  60ca9b:	48 89 e5             	mov    rbp,rsp
  60ca9e:	53                   	push   rbx
  60ca9f:	48 81 ec d8 00 00 00 	sub    rsp,0xd8
  60caa6:	48 89 bd 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rdi
  60caad:	89 b5 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],esi
  60cab3:	48 89 95 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rdx
  60caba:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  60cac1:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60cac8:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60cacf:	48 89 c7             	mov    rdi,rax
  60cad2:	e8 bd 30 ff ff       	call   5ffb94
  60cad7:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60cadb:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60cae2:	48 89 c7             	mov    rdi,rax
  60cae5:	e8 be 58 ee ff       	call   4f23a8
  60caea:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  60caee:	e9 03 03 00 00       	jmp    60cdf6
  60caf3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60caf7:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60cafa:	85 c0                	test   eax,eax
  60cafc:	75 15                	jne    60cb13
  60cafe:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cb02:	48 89 c7             	mov    rdi,rax
  60cb05:	e8 02 58 ee ff       	call   4f230c
  60cb0a:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  60cb0e:	e9 e3 02 00 00       	jmp    60cdf6
  60cb13:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cb17:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60cb1a:	8b 85 54 ff ff ff    	mov    eax,DWORD PTR [rbp-0xac]
  60cb20:	39 c2                	cmp    edx,eax
  60cb22:	0f 85 be 02 00 00    	jne    60cde6
  60cb28:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cb2c:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60cb2f:	89 c6                	mov    esi,eax
  60cb31:	48 8b 05 e8 0d 88 01 	mov    rax,QWORD PTR [rip+0x1880de8]        # 1e8d920
  60cb38:	48 89 c7             	mov    rdi,rax
  60cb3b:	e8 10 a7 fc ff       	call   5d7250
  60cb40:	83 f8 19             	cmp    eax,0x19
  60cb43:	75 0e                	jne    60cb53
  60cb45:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  60cb4a:	74 07                	je     60cb53
  60cb4c:	b8 01 00 00 00       	mov    eax,0x1
  60cb51:	eb 05                	jmp    60cb58
  60cb53:	b8 00 00 00 00       	mov    eax,0x0
  60cb58:	84 c0                	test   al,al
  60cb5a:	0f 84 cd 00 00 00    	je     60cc2d
  60cb60:	48 c7 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],0x0
  60cb67:	00 00 00 00 
  60cb6b:	48 8d 9d 68 ff ff ff 	lea    rbx,[rbp-0x98]
  60cb72:	b8 00 00 00 00       	mov    eax,0x0
  60cb77:	ba 07 00 00 00       	mov    edx,0x7
  60cb7c:	48 89 df             	mov    rdi,rbx
  60cb7f:	48 89 d1             	mov    rcx,rdx
  60cb82:	f3 48 ab             	rep stos QWORD PTR es:[rdi],rax
  60cb85:	48 c7 45 a0 00 00 00 	mov    QWORD PTR [rbp-0x60],0x0
  60cb8c:	00 
  60cb8d:	48 c7 45 a8 00 00 00 	mov    QWORD PTR [rbp-0x58],0x0
  60cb94:	00 
  60cb95:	48 c7 45 b0 00 00 00 	mov    QWORD PTR [rbp-0x50],0x0
  60cb9c:	00 
  60cb9d:	48 c7 45 b8 00 00 00 	mov    QWORD PTR [rbp-0x48],0x0
  60cba4:	00 
  60cba5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cba9:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60cbac:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  60cbb0:	89 c6                	mov    esi,eax
  60cbb2:	48 8b 05 67 0d 88 01 	mov    rax,QWORD PTR [rip+0x1880d67]        # 1e8d920
  60cbb9:	48 89 c7             	mov    rdi,rax
  60cbbc:	e8 8d 9a 00 00       	call   61664e
  60cbc1:	85 c0                	test   eax,eax
  60cbc3:	0f 95 c0             	setne  al
  60cbc6:	84 c0                	test   al,al
  60cbc8:	74 63                	je     60cc2d
  60cbca:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cbce:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  60cbd1:	48 8b 05 e8 05 88 01 	mov    rax,QWORD PTR [rip+0x18805e8]        # 1e8d1c0
  60cbd8:	48 8d 90 00 39 02 00 	lea    rdx,[rax+0x23900]
  60cbdf:	48 8d 5d a0          	lea    rbx,[rbp-0x60]
  60cbe3:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  60cbea:	49 89 d8             	mov    r8,rbx
  60cbed:	be 40 00 00 00       	mov    esi,0x40
  60cbf2:	48 89 c7             	mov    rdi,rax
  60cbf5:	b8 00 00 00 00       	mov    eax,0x0
  60cbfa:	e8 89 e9 e3 ff       	call   44b588
  60cbff:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60cc03:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  60cc09:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  60cc10:	48 89 d1             	mov    rcx,rdx
  60cc13:	ba 3b 00 00 00       	mov    edx,0x3b
  60cc18:	89 c6                	mov    esi,eax
  60cc1a:	48 8b 05 c7 fd 87 01 	mov    rax,QWORD PTR [rip+0x187fdc7]        # 1e8c9e8
  60cc21:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60cc28:	e8 2d 16 04 00       	call   64e25a
  60cc2d:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  60cc32:	0f 84 c6 00 00 00    	je     60ccfe
  60cc38:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  60cc3f:	e9 8b 00 00 00       	jmp    60cccf
  60cc44:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  60cc47:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60cc4e:	48 63 d2             	movsxd rdx,edx
  60cc51:	48 81 c2 c8 02 00 00 	add    rdx,0x2c8
  60cc58:	8b 54 90 08          	mov    edx,DWORD PTR [rax+rdx*4+0x8]
  60cc5c:	8b 85 54 ff ff ff    	mov    eax,DWORD PTR [rbp-0xac]
  60cc62:	39 c2                	cmp    edx,eax
  60cc64:	75 65                	jne    60cccb
  60cc66:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  60cc69:	48 98                	cdqe
  60cc6b:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  60cc72:	00 
  60cc73:	48 8d 05 46 15 d9 00 	lea    rax,[rip+0xd91546]        # 139e1c0
  60cc7a:	8b 14 02             	mov    edx,DWORD PTR [rdx+rax*1]
  60cc7d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60cc81:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  60cc88:	41 b9 00 00 00 00    	mov    r9d,0x0
  60cc8e:	41 b8 00 00 00 00    	mov    r8d,0x0
  60cc94:	b9 00 00 00 00       	mov    ecx,0x0
  60cc99:	48 89 c6             	mov    rsi,rax
  60cc9c:	48 8b 05 45 fd 87 01 	mov    rax,QWORD PTR [rip+0x187fd45]        # 1e8c9e8
  60cca3:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60ccaa:	e8 b1 f8 03 00       	call   64c560
  60ccaf:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  60ccb2:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60ccb9:	48 63 d2             	movsxd rdx,edx
  60ccbc:	48 81 c2 c8 02 00 00 	add    rdx,0x2c8
  60ccc3:	c7 44 90 08 00 00 00 	mov    DWORD PTR [rax+rdx*4+0x8],0x0
  60ccca:	00 
  60cccb:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  60cccf:	83 7d ec 09          	cmp    DWORD PTR [rbp-0x14],0x9
  60ccd3:	0f 9e c0             	setle  al
  60ccd6:	84 c0                	test   al,al
  60ccd8:	0f 85 66 ff ff ff    	jne    60cc44
  60ccde:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60cce5:	48 8d 90 f8 0a 00 00 	lea    rdx,[rax+0xaf8]
  60ccec:	48 8d 85 54 ff ff ff 	lea    rax,[rbp-0xac]
  60ccf3:	48 89 c6             	mov    rsi,rax
  60ccf6:	48 89 d7             	mov    rdi,rdx
  60ccf9:	e8 30 a2 00 00       	call   616f2e
  60ccfe:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  60cd05:	00 
  60cd06:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cd0a:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60cd0d:	89 c2                	mov    edx,eax
  60cd0f:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60cd16:	89 d6                	mov    esi,edx
  60cd18:	48 89 c7             	mov    rdi,rax
  60cd1b:	e8 16 1e 00 00       	call   60eb36
  60cd20:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cd24:	0f b6 40 36          	movzx  eax,BYTE PTR [rax+0x36]
  60cd28:	84 c0                	test   al,al
  60cd2a:	74 6f                	je     60cd9b
  60cd2c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cd30:	c6 40 36 00          	mov    BYTE PTR [rax+0x36],0x0
  60cd34:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cd38:	8b 70 38             	mov    esi,DWORD PTR [rax+0x38]
  60cd3b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cd3f:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60cd42:	89 c1                	mov    ecx,eax
  60cd44:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cd48:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60cd4c:	0f be d0             	movsx  edx,al
  60cd4f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cd53:	48 8d 58 3c          	lea    rbx,[rax+0x3c]
  60cd57:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60cd5e:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60cd65:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  60cd6c:	00 
  60cd6d:	48 c7 44 24 08 00 00 	mov    QWORD PTR [rsp+0x8],0x0
  60cd74:	00 00 
  60cd76:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  60cd7d:	41 89 f1             	mov    r9d,esi
  60cd80:	41 89 c8             	mov    r8d,ecx
  60cd83:	89 d1                	mov    ecx,edx
  60cd85:	48 89 da             	mov    rdx,rbx
  60cd88:	48 89 c6             	mov    rsi,rax
  60cd8b:	48 8b 05 56 fc 87 01 	mov    rax,QWORD PTR [rip+0x187fc56]        # 1e8c9e8
  60cd92:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60cd96:	e8 63 3e 10 00       	call   710bfe
  60cd9b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cd9f:	48 89 c7             	mov    rdi,rax
  60cda2:	e8 65 55 ee ff       	call   4f230c
  60cda7:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  60cdab:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cdaf:	48 89 c7             	mov    rdi,rax
  60cdb2:	e8 8d 55 ee ff       	call   4f2344
  60cdb7:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  60cdbc:	74 17                	je     60cdd5
  60cdbe:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cdc2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60cdc5:	48 83 c0 08          	add    rax,0x8
  60cdc9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60cdcc:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  60cdd0:	48 89 d7             	mov    rdi,rdx
  60cdd3:	ff d0                	call   rax
  60cdd5:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  60cdd9:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  60cddd:	c7 45 cc 01 00 00 00 	mov    DWORD PTR [rbp-0x34],0x1
  60cde4:	eb 10                	jmp    60cdf6
  60cde6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cdea:	48 89 c7             	mov    rdi,rax
  60cded:	e8 1a 55 ee ff       	call   4f230c
  60cdf2:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  60cdf6:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  60cdfb:	0f 95 c0             	setne  al
  60cdfe:	84 c0                	test   al,al
  60ce00:	0f 85 ed fc ff ff    	jne    60caf3
  60ce06:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  60ce09:	48 81 c4 d8 00 00 00 	add    rsp,0xd8
  60ce10:	5b                   	pop    rbx
  60ce11:	c9                   	leave
  60ce12:	c3                   	ret
  60ce13:	90                   	nop
  60ce14:	55                   	push   rbp
  60ce15:	48 89 e5             	mov    rbp,rsp
  60ce18:	53                   	push   rbx
  60ce19:	48 83 ec 38          	sub    rsp,0x38
  60ce1d:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  60ce21:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  60ce25:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  60ce2a:	0f 84 df 00 00 00    	je     60cf0f
  60ce30:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  60ce34:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  60ce3a:	85 c0                	test   eax,eax
  60ce3c:	0f 88 d0 00 00 00    	js     60cf12
  60ce42:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60ce46:	48 05 98 0a 00 00    	add    rax,0xa98
  60ce4c:	48 89 c7             	mov    rdi,rax
  60ce4f:	e8 54 55 ee ff       	call   4f23a8
  60ce54:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  60ce58:	e9 a0 00 00 00       	jmp    60cefd
  60ce5d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60ce61:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60ce64:	89 c6                	mov    esi,eax
  60ce66:	48 8b 05 b3 0a 88 01 	mov    rax,QWORD PTR [rip+0x1880ab3]        # 1e8d920
  60ce6d:	48 89 c7             	mov    rdi,rax
  60ce70:	e8 99 a5 fc ff       	call   5d740e
  60ce75:	85 c0                	test   eax,eax
  60ce77:	0f 95 c0             	setne  al
  60ce7a:	84 c0                	test   al,al
  60ce7c:	74 6f                	je     60ceed
  60ce7e:	c6 45 d0 27          	mov    BYTE PTR [rbp-0x30],0x27
  60ce82:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60ce86:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60ce8d:	48 89 c7             	mov    rdi,rax
  60ce90:	e8 35 d0 ea ff       	call   4b9eca
  60ce95:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  60ce98:	c6 45 d9 0b          	mov    BYTE PTR [rbp-0x27],0xb
  60ce9c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60cea0:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60cea3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60cea7:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  60ceaa:	c1 e0 10             	shl    eax,0x10
  60cead:	8d 04 02             	lea    eax,[rdx+rax*1]
  60ceb0:	89 45 da             	mov    DWORD PTR [rbp-0x26],eax
  60ceb3:	c7 45 de 01 00 00 00 	mov    DWORD PTR [rbp-0x22],0x1
  60ceba:	c7 45 e2 00 00 00 00 	mov    DWORD PTR [rbp-0x1e],0x0
  60cec1:	c6 45 e6 01          	mov    BYTE PTR [rbp-0x1a],0x1
  60cec5:	48 8b 05 fc 15 88 01 	mov    rax,QWORD PTR [rip+0x18815fc]        # 1e8e4c8
  60cecc:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  60ced3:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  60ced7:	8b 8a fc 02 00 00    	mov    ecx,DWORD PTR [rdx+0x2fc]
  60cedd:	48 8d 5d d0          	lea    rbx,[rbp-0x30]
  60cee1:	ba 17 00 00 00       	mov    edx,0x17
  60cee6:	48 89 de             	mov    rsi,rbx
  60cee9:	89 cf                	mov    edi,ecx
  60ceeb:	ff d0                	call   rax
  60ceed:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60cef1:	48 89 c7             	mov    rdi,rax
  60cef4:	e8 13 54 ee ff       	call   4f230c
  60cef9:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  60cefd:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  60cf02:	0f 95 c0             	setne  al
  60cf05:	84 c0                	test   al,al
  60cf07:	0f 85 50 ff ff ff    	jne    60ce5d
  60cf0d:	eb 04                	jmp    60cf13
  60cf0f:	90                   	nop
  60cf10:	eb 01                	jmp    60cf13
  60cf12:	90                   	nop
  60cf13:	48 83 c4 38          	add    rsp,0x38
  60cf17:	5b                   	pop    rbx
  60cf18:	c9                   	leave
  60cf19:	c3                   	ret
  60cf1a:	55                   	push   rbp
  60cf1b:	48 89 e5             	mov    rbp,rsp
  60cf1e:	48 83 ec 20          	sub    rsp,0x20
  60cf22:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  60cf26:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  60cf29:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  60cf2d:	0f 84 a8 00 00 00    	je     60cfdb
  60cf33:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60cf37:	48 05 98 0a 00 00    	add    rax,0xa98
  60cf3d:	48 89 c7             	mov    rdi,rax
  60cf40:	e8 63 54 ee ff       	call   4f23a8
  60cf45:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  60cf49:	eb 2f                	jmp    60cf7a
  60cf4b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60cf4f:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60cf52:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  60cf55:	75 13                	jne    60cf6a
  60cf57:	48 8b 05 6a 15 88 01 	mov    rax,QWORD PTR [rip+0x188156a]        # 1e8e4c8
  60cf5e:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  60cf61:	89 c2                	mov    edx,eax
  60cf63:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60cf67:	89 50 2c             	mov    DWORD PTR [rax+0x2c],edx
  60cf6a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60cf6e:	48 89 c7             	mov    rdi,rax
  60cf71:	e8 96 53 ee ff       	call   4f230c
  60cf76:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  60cf7a:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  60cf7f:	0f 95 c0             	setne  al
  60cf82:	84 c0                	test   al,al
  60cf84:	75 c5                	jne    60cf4b
  60cf86:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60cf8a:	48 05 c8 0a 00 00    	add    rax,0xac8
  60cf90:	48 89 c7             	mov    rdi,rax
  60cf93:	e8 10 54 ee ff       	call   4f23a8
  60cf98:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  60cf9c:	eb 2f                	jmp    60cfcd
  60cf9e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60cfa2:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60cfa5:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  60cfa8:	75 13                	jne    60cfbd
  60cfaa:	48 8b 05 17 15 88 01 	mov    rax,QWORD PTR [rip+0x1881517]        # 1e8e4c8
  60cfb1:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  60cfb4:	89 c2                	mov    edx,eax
  60cfb6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60cfba:	89 50 2c             	mov    DWORD PTR [rax+0x2c],edx
  60cfbd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60cfc1:	48 89 c7             	mov    rdi,rax
  60cfc4:	e8 43 53 ee ff       	call   4f230c
  60cfc9:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  60cfcd:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  60cfd2:	0f 95 c0             	setne  al
  60cfd5:	84 c0                	test   al,al
  60cfd7:	75 c5                	jne    60cf9e
  60cfd9:	eb 01                	jmp    60cfdc
  60cfdb:	90                   	nop
  60cfdc:	c9                   	leave
  60cfdd:	c3                   	ret
