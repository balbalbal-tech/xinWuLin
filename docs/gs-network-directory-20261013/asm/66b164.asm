
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066b164:
  66b164:	55                   	push   rbp
  66b165:	48 89 e5             	mov    rbp,rsp
  66b168:	53                   	push   rbx
  66b169:	48 81 ec a8 00 00 00 	sub    rsp,0xa8
  66b170:	48 89 bd 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rdi
  66b177:	89 b5 64 ff ff ff    	mov    DWORD PTR [rbp-0x9c],esi
  66b17d:	48 89 95 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rdx
  66b184:	89 8d 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],ecx
  66b18a:	83 bd 64 ff ff ff 00 	cmp    DWORD PTR [rbp-0x9c],0x0
  66b191:	0f 8e cf 03 00 00    	jle    66b566
  66b197:	81 bd 64 ff ff ff 07 	cmp    DWORD PTR [rbp-0x9c],0x707
  66b19e:	07 00 00 
  66b1a1:	0f 8f c2 03 00 00    	jg     66b569
  66b1a7:	48 8b 05 1a 33 82 01 	mov    rax,QWORD PTR [rip+0x182331a]        # 1e8e4c8
  66b1ae:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66b1b5:	8b 95 64 ff ff ff    	mov    edx,DWORD PTR [rbp-0x9c]
  66b1bb:	89 d6                	mov    esi,edx
  66b1bd:	48 89 c7             	mov    rdi,rax
  66b1c0:	e8 77 9d e6 ff       	call   4d4f3c
  66b1c5:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  66b1cc:	48 83 bd 70 ff ff ff 	cmp    QWORD PTR [rbp-0x90],0x0
  66b1d3:	00 
  66b1d4:	0f 84 92 03 00 00    	je     66b56c
  66b1da:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  66b1e1:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  66b1e5:	0f b6 c0             	movzx  eax,al
  66b1e8:	83 f8 0e             	cmp    eax,0xe
  66b1eb:	0f 87 7f 03 00 00    	ja     66b570
  66b1f1:	89 c0                	mov    eax,eax
  66b1f3:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  66b1fa:	00 
  66b1fb:	48 8d 05 f6 02 d4 00 	lea    rax,[rip+0xd402f6]        # 13ab4f8
  66b202:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  66b205:	48 63 d0             	movsxd rdx,eax
  66b208:	48 8d 05 e9 02 d4 00 	lea    rax,[rip+0xd402e9]        # 13ab4f8
  66b20f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  66b213:	ff e0                	jmp    rax
  66b215:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  66b21c:	48 89 85 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rax
  66b223:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  66b22a:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  66b22d:	48 8b 95 70 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x90]
  66b234:	48 8d 9a e8 0b 09 00 	lea    rbx,[rdx+0x90be8]
  66b23b:	41 b8 01 00 00 00    	mov    r8d,0x1
  66b241:	48 8d 0d ec 00 d4 00 	lea    rcx,[rip+0xd400ec]        # 13ab334
  66b248:	89 c2                	mov    edx,eax
  66b24a:	be 18 00 00 00       	mov    esi,0x18
  66b24f:	48 89 df             	mov    rdi,rbx
  66b252:	e8 49 8e 41 00       	call   a840a0
  66b257:	e9 14 03 00 00       	jmp    66b570
  66b25c:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  66b263:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  66b267:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  66b26b:	0f b6 40 0a          	movzx  eax,BYTE PTR [rax+0xa]
  66b26f:	0f b6 d0             	movzx  edx,al
  66b272:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  66b276:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  66b279:	48 8b 8d 70 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x90]
  66b280:	48 81 c1 e8 0b 09 00 	add    rcx,0x90be8
  66b287:	89 c6                	mov    esi,eax
  66b289:	48 89 cf             	mov    rdi,rcx
  66b28c:	e8 4d ab 41 00       	call   a85dde
  66b291:	e9 da 02 00 00       	jmp    66b570
  66b296:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  66b29d:	48 89 45 88          	mov    QWORD PTR [rbp-0x78],rax
  66b2a1:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  66b2a5:	48 8d 50 06          	lea    rdx,[rax+0x6]
  66b2a9:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  66b2b0:	48 05 e8 0b 09 00    	add    rax,0x90be8
  66b2b6:	41 b8 01 00 00 00    	mov    r8d,0x1
  66b2bc:	48 89 d1             	mov    rcx,rdx
  66b2bf:	ba 00 00 00 00       	mov    edx,0x0
  66b2c4:	be 07 00 00 00       	mov    esi,0x7
  66b2c9:	48 89 c7             	mov    rdi,rax
  66b2cc:	e8 cf 8d 41 00       	call   a840a0
  66b2d1:	e9 9a 02 00 00       	jmp    66b570
  66b2d6:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  66b2dd:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  66b2e1:	48 8d 3d b8 01 d4 00 	lea    rdi,[rip+0xd401b8]        # 13ab4a0
  66b2e8:	e8 1e b5 8e 00       	call   f5680b
  66b2ed:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  66b2f0:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  66b2f4:	48 8d 48 06          	lea    rcx,[rax+0x6]
  66b2f8:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  66b2ff:	8b 55 9c             	mov    edx,DWORD PTR [rbp-0x64]
  66b302:	41 b9 00 00 00 00    	mov    r9d,0x0
  66b308:	49 89 c8             	mov    r8,rcx
  66b30b:	48 8d 0d b2 01 d4 00 	lea    rcx,[rip+0xd401b2]        # 13ab4c4
  66b312:	48 89 c6             	mov    rsi,rax
  66b315:	48 8b 05 cc 16 82 01 	mov    rax,QWORD PTR [rip+0x18216cc]        # 1e8c9e8
  66b31c:	48 89 c7             	mov    rdi,rax
  66b31f:	e8 e8 63 e4 ff       	call   4b170c
  66b324:	e9 47 02 00 00       	jmp    66b570
  66b329:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  66b330:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  66b334:	48 8d 3d 65 01 d4 00 	lea    rdi,[rip+0xd40165]        # 13ab4a0
  66b33b:	e8 cb b4 8e 00       	call   f5680b
  66b340:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  66b343:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  66b347:	48 8d 48 06          	lea    rcx,[rax+0x6]
  66b34b:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  66b352:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  66b355:	41 b9 00 00 00 00    	mov    r9d,0x0
  66b35b:	49 89 c8             	mov    r8,rcx
  66b35e:	48 8d 0d 70 01 d4 00 	lea    rcx,[rip+0xd40170]        # 13ab4d5
  66b365:	48 89 c6             	mov    rsi,rax
  66b368:	48 8b 05 79 16 82 01 	mov    rax,QWORD PTR [rip+0x1821679]        # 1e8c9e8
  66b36f:	48 89 c7             	mov    rdi,rax
  66b372:	e8 95 63 e4 ff       	call   4b170c
  66b377:	e9 f4 01 00 00       	jmp    66b570
  66b37c:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  66b383:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  66b387:	48 8d 3d 12 01 d4 00 	lea    rdi,[rip+0xd40112]        # 13ab4a0
  66b38e:	e8 78 b4 8e 00       	call   f5680b
  66b393:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  66b396:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  66b39a:	48 8d 48 06          	lea    rcx,[rax+0x6]
  66b39e:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  66b3a5:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  66b3a8:	41 b9 00 00 00 00    	mov    r9d,0x0
  66b3ae:	49 89 c8             	mov    r8,rcx
  66b3b1:	48 8d 0d 2c 01 d4 00 	lea    rcx,[rip+0xd4012c]        # 13ab4e4
  66b3b8:	48 89 c6             	mov    rsi,rax
  66b3bb:	48 8b 05 26 16 82 01 	mov    rax,QWORD PTR [rip+0x1821626]        # 1e8c9e8
  66b3c2:	48 89 c7             	mov    rdi,rax
  66b3c5:	e8 42 63 e4 ff       	call   4b170c
  66b3ca:	e9 a1 01 00 00       	jmp    66b570
  66b3cf:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  66b3d6:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  66b3da:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  66b3e1:	48 05 e8 0b 09 00    	add    rax,0x90be8
  66b3e7:	41 b8 01 00 00 00    	mov    r8d,0x1
  66b3ed:	b9 00 00 00 00       	mov    ecx,0x0
  66b3f2:	ba 00 00 00 00       	mov    edx,0x0
  66b3f7:	be 06 00 00 00       	mov    esi,0x6
  66b3fc:	48 89 c7             	mov    rdi,rax
  66b3ff:	e8 9c 8c 41 00       	call   a840a0
  66b404:	e9 67 01 00 00       	jmp    66b570
  66b409:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  66b410:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  66b414:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  66b41b:	48 05 f8 68 00 00    	add    rax,0x68f8
  66b421:	be 0a 05 00 00       	mov    esi,0x50a
  66b426:	48 89 c7             	mov    rdi,rax
  66b429:	e8 b4 ad 17 00       	call   7e61e2
  66b42e:	48 8b 95 70 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x90]
  66b435:	48 8d 9a e8 0b 09 00 	lea    rbx,[rdx+0x90be8]
  66b43c:	b9 00 00 00 00       	mov    ecx,0x0
  66b441:	89 c2                	mov    edx,eax
  66b443:	be 11 00 00 00       	mov    esi,0x11
  66b448:	48 89 df             	mov    rdi,rbx
  66b44b:	e8 d2 8e 41 00       	call   a84322
  66b450:	e9 1b 01 00 00       	jmp    66b570
  66b455:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  66b45c:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  66b460:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66b464:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  66b467:	48 8b 95 70 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x90]
  66b46e:	48 8d 9a e8 0b 09 00 	lea    rbx,[rdx+0x90be8]
  66b475:	b9 00 00 00 00       	mov    ecx,0x0
  66b47a:	89 c2                	mov    edx,eax
  66b47c:	be 10 00 00 00       	mov    esi,0x10
  66b481:	48 89 df             	mov    rdi,rbx
  66b484:	e8 99 8e 41 00       	call   a84322
  66b489:	e9 e2 00 00 00       	jmp    66b570
  66b48e:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  66b495:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  66b499:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66b49d:	48 8d 50 06          	lea    rdx,[rax+0x6]
  66b4a1:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  66b4a8:	48 05 e8 0b 09 00    	add    rax,0x90be8
  66b4ae:	48 89 d1             	mov    rcx,rdx
  66b4b1:	ba 00 00 00 00       	mov    edx,0x0
  66b4b6:	be 08 00 00 00       	mov    esi,0x8
  66b4bb:	48 89 c7             	mov    rdi,rax
  66b4be:	e8 5f 8e 41 00       	call   a84322
  66b4c3:	e9 a8 00 00 00       	jmp    66b570
  66b4c8:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  66b4cf:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66b4d3:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66b4d7:	48 8d 50 06          	lea    rdx,[rax+0x6]
  66b4db:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66b4df:	8b 40 26             	mov    eax,DWORD PTR [rax+0x26]
  66b4e2:	48 8b 8d 70 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x90]
  66b4e9:	48 8d 99 e8 0b 09 00 	lea    rbx,[rcx+0x90be8]
  66b4f0:	48 89 d1             	mov    rcx,rdx
  66b4f3:	89 c2                	mov    edx,eax
  66b4f5:	be 0e 00 00 00       	mov    esi,0xe
  66b4fa:	48 89 df             	mov    rdi,rbx
  66b4fd:	e8 20 8e 41 00       	call   a84322
  66b502:	eb 6c                	jmp    66b570
  66b504:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  66b50b:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66b50f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66b513:	48 8d 50 06          	lea    rdx,[rax+0x6]
  66b517:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66b51b:	8b 40 26             	mov    eax,DWORD PTR [rax+0x26]
  66b51e:	48 8b 8d 70 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x90]
  66b525:	48 8d 99 e8 0b 09 00 	lea    rbx,[rcx+0x90be8]
  66b52c:	48 89 d1             	mov    rcx,rdx
  66b52f:	89 c2                	mov    edx,eax
  66b531:	be 0f 00 00 00       	mov    esi,0xf
  66b536:	48 89 df             	mov    rdi,rbx
  66b539:	e8 e4 8d 41 00       	call   a84322
  66b53e:	eb 30                	jmp    66b570
  66b540:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  66b547:	48 05 e8 0b 09 00    	add    rax,0x90be8
  66b54d:	b9 00 00 00 00       	mov    ecx,0x0
  66b552:	ba 00 00 00 00       	mov    edx,0x0
  66b557:	be 00 00 00 00       	mov    esi,0x0
  66b55c:	48 89 c7             	mov    rdi,rax
  66b55f:	e8 be 8d 41 00       	call   a84322
  66b564:	eb 0a                	jmp    66b570
  66b566:	90                   	nop
  66b567:	eb 07                	jmp    66b570
  66b569:	90                   	nop
  66b56a:	eb 04                	jmp    66b570
  66b56c:	90                   	nop
  66b56d:	eb 01                	jmp    66b570
  66b56f:	90                   	nop
  66b570:	48 81 c4 a8 00 00 00 	add    rsp,0xa8
  66b577:	5b                   	pop    rbx
  66b578:	c9                   	leave
  66b579:	c3                   	ret
