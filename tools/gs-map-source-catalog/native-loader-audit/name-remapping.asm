
<STATIC_INPUT_ROOT>/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004ce256:
  4ce256:	55                   	push   rbp
  4ce257:	48 89 e5             	mov    rbp,rsp
  4ce25a:	48 83 ec 30          	sub    rsp,0x30
  4ce25e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4ce262:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  4ce266:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  4ce26a:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  4ce26d:	44 89 45 d0          	mov    DWORD PTR [rbp-0x30],r8d
  4ce271:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  4ce276:	75 0b                	jne    4ce283
  4ce278:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  4ce27d:	0f 84 99 01 00 00    	je     4ce41c
  4ce283:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  4ce287:	7f 0a                	jg     4ce293
  4ce289:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  4ce28d:	0f 8e 8c 01 00 00    	jle    4ce41f
  4ce293:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ce297:	48 89 c7             	mov    rdi,rax
  4ce29a:	e8 6c 85 a8 00       	call   f5680b
  4ce29f:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  4ce2a2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ce2a6:	48 89 c7             	mov    rdi,rax
  4ce2a9:	e8 5d 85 a8 00       	call   f5680b
  4ce2ae:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4ce2b1:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  4ce2b8:	e9 a7 00 00 00       	jmp    4ce364
  4ce2bd:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4ce2c0:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4ce2c4:	48 98                	cdqe
  4ce2c6:	48 c1 e0 03          	shl    rax,0x3
  4ce2ca:	48 89 c1             	mov    rcx,rax
  4ce2cd:	48 c1 e1 04          	shl    rcx,0x4
  4ce2d1:	48 01 c8             	add    rax,rcx
  4ce2d4:	8b 04 10             	mov    eax,DWORD PTR [rax+rdx*1]
  4ce2d7:	3b 45 f8             	cmp    eax,DWORD PTR [rbp-0x8]
  4ce2da:	0f 85 80 00 00 00    	jne    4ce360
  4ce2e0:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4ce2e3:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4ce2e7:	48 98                	cdqe
  4ce2e9:	48 c1 e0 03          	shl    rax,0x3
  4ce2ed:	48 89 c1             	mov    rcx,rax
  4ce2f0:	48 c1 e1 04          	shl    rcx,0x4
  4ce2f4:	48 01 c8             	add    rax,rcx
  4ce2f7:	8b 44 10 04          	mov    eax,DWORD PTR [rax+rdx*1+0x4]
  4ce2fb:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  4ce2fe:	75 60                	jne    4ce360
  4ce300:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4ce303:	48 98                	cdqe
  4ce305:	48 c1 e0 03          	shl    rax,0x3
  4ce309:	48 89 c2             	mov    rdx,rax
  4ce30c:	48 c1 e2 04          	shl    rdx,0x4
  4ce310:	48 01 d0             	add    rax,rdx
  4ce313:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  4ce317:	48 8d 50 08          	lea    rdx,[rax+0x8]
  4ce31b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ce31f:	48 89 d6             	mov    rsi,rdx
  4ce322:	48 89 c7             	mov    rdi,rax
  4ce325:	e8 ee d8 f7 ff       	call   44bc18
  4ce32a:	85 c0                	test   eax,eax
  4ce32c:	75 32                	jne    4ce360
  4ce32e:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4ce331:	48 98                	cdqe
  4ce333:	48 c1 e0 03          	shl    rax,0x3
  4ce337:	48 89 c2             	mov    rdx,rax
  4ce33a:	48 c1 e2 04          	shl    rdx,0x4
  4ce33e:	48 01 d0             	add    rax,rdx
  4ce341:	48 83 c0 20          	add    rax,0x20
  4ce345:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  4ce349:	48 8d 50 08          	lea    rdx,[rax+0x8]
  4ce34d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ce351:	48 89 d6             	mov    rsi,rdx
  4ce354:	48 89 c7             	mov    rdi,rax
  4ce357:	e8 bc d8 f7 ff       	call   44bc18
  4ce35c:	85 c0                	test   eax,eax
  4ce35e:	74 1e                	je     4ce37e
  4ce360:	83 45 f4 01          	add    DWORD PTR [rbp-0xc],0x1
  4ce364:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ce368:	8b 80 c0 39 06 00    	mov    eax,DWORD PTR [rax+0x639c0]
  4ce36e:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  4ce371:	0f 9f c0             	setg   al
  4ce374:	84 c0                	test   al,al
  4ce376:	0f 85 41 ff ff ff    	jne    4ce2bd
  4ce37c:	eb 01                	jmp    4ce37f
  4ce37e:	90                   	nop
  4ce37f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ce383:	8b 80 c0 39 06 00    	mov    eax,DWORD PTR [rax+0x639c0]
  4ce389:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  4ce38c:	0f 8e 8e 00 00 00    	jle    4ce420
  4ce392:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  4ce395:	48 63 d0             	movsxd rdx,eax
  4ce398:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4ce39b:	48 98                	cdqe
  4ce39d:	48 c1 e0 03          	shl    rax,0x3
  4ce3a1:	48 89 c1             	mov    rcx,rax
  4ce3a4:	48 c1 e1 04          	shl    rcx,0x4
  4ce3a8:	48 01 c8             	add    rax,rcx
  4ce3ab:	48 83 c0 40          	add    rax,0x40
  4ce3af:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  4ce3b3:	48 8d 48 08          	lea    rcx,[rax+0x8]
  4ce3b7:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ce3bb:	48 89 ce             	mov    rsi,rcx
  4ce3be:	48 89 c7             	mov    rdi,rax
  4ce3c1:	e8 42 cc f7 ff       	call   44b008
  4ce3c6:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  4ce3c9:	48 98                	cdqe
  4ce3cb:	48 83 e8 01          	sub    rax,0x1
  4ce3cf:	48 03 45 e0          	add    rax,QWORD PTR [rbp-0x20]
  4ce3d3:	c6 00 00             	mov    BYTE PTR [rax],0x0
  4ce3d6:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  4ce3d9:	48 63 d0             	movsxd rdx,eax
  4ce3dc:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4ce3df:	48 98                	cdqe
  4ce3e1:	48 c1 e0 03          	shl    rax,0x3
  4ce3e5:	48 89 c1             	mov    rcx,rax
  4ce3e8:	48 c1 e1 04          	shl    rcx,0x4
  4ce3ec:	48 01 c8             	add    rax,rcx
  4ce3ef:	48 83 c0 60          	add    rax,0x60
  4ce3f3:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  4ce3f7:	48 8d 48 08          	lea    rcx,[rax+0x8]
  4ce3fb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ce3ff:	48 89 ce             	mov    rsi,rcx
  4ce402:	48 89 c7             	mov    rdi,rax
  4ce405:	e8 fe cb f7 ff       	call   44b008
  4ce40a:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  4ce40d:	48 98                	cdqe
  4ce40f:	48 83 e8 01          	sub    rax,0x1
  4ce413:	48 03 45 d8          	add    rax,QWORD PTR [rbp-0x28]
  4ce417:	c6 00 00             	mov    BYTE PTR [rax],0x0
  4ce41a:	eb 04                	jmp    4ce420
  4ce41c:	90                   	nop
  4ce41d:	eb 01                	jmp    4ce420
  4ce41f:	90                   	nop
  4ce420:	c9                   	leave
  4ce421:	c3                   	ret
  4ce422:	55                   	push   rbp
  4ce423:	48 89 e5             	mov    rbp,rsp
  4ce426:	48 83 ec 30          	sub    rsp,0x30
  4ce42a:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4ce42e:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  4ce432:	89 55 dc             	mov    DWORD PTR [rbp-0x24],edx
  4ce435:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  4ce43a:	0f 84 ff 00 00 00    	je     4ce53f
  4ce440:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  4ce444:	0f 84 f8 00 00 00    	je     4ce542
  4ce44a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ce44e:	48 89 c7             	mov    rdi,rax
  4ce451:	e8 b5 83 a8 00       	call   f5680b
  4ce456:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4ce459:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  4ce460:	eb 6d                	jmp    4ce4cf
  4ce462:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  4ce465:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4ce469:	48 98                	cdqe
  4ce46b:	48 c1 e0 03          	shl    rax,0x3
  4ce46f:	48 89 c1             	mov    rcx,rax
  4ce472:	48 c1 e1 04          	shl    rcx,0x4
  4ce476:	48 01 c8             	add    rax,rcx
  4ce479:	8b 04 10             	mov    eax,DWORD PTR [rax+rdx*1]
  4ce47c:	85 c0                	test   eax,eax
  4ce47e:	74 35                	je     4ce4b5
  4ce480:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  4ce483:	48 98                	cdqe
  4ce485:	48 c1 e0 03          	shl    rax,0x3
  4ce489:	48 89 c2             	mov    rdx,rax
  4ce48c:	48 c1 e2 04          	shl    rdx,0x4
  4ce490:	48 01 d0             	add    rax,rdx
  4ce493:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  4ce497:	48 8d 50 08          	lea    rdx,[rax+0x8]
  4ce49b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ce49f:	48 89 d6             	mov    rsi,rdx
  4ce4a2:	48 89 c7             	mov    rdi,rax
  4ce4a5:	e8 6e d7 f7 ff       	call   44bc18
  4ce4aa:	85 c0                	test   eax,eax
  4ce4ac:	75 07                	jne    4ce4b5
  4ce4ae:	b8 01 00 00 00       	mov    eax,0x1
  4ce4b3:	eb 05                	jmp    4ce4ba
  4ce4b5:	b8 00 00 00 00       	mov    eax,0x0
  4ce4ba:	0f b6 c0             	movzx  eax,al
  4ce4bd:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4ce4c0:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  4ce4c4:	0f 95 c0             	setne  al
  4ce4c7:	84 c0                	test   al,al
  4ce4c9:	75 1e                	jne    4ce4e9
  4ce4cb:	83 45 f8 01          	add    DWORD PTR [rbp-0x8],0x1
  4ce4cf:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ce4d3:	8b 80 c0 39 06 00    	mov    eax,DWORD PTR [rax+0x639c0]
  4ce4d9:	3b 45 f8             	cmp    eax,DWORD PTR [rbp-0x8]
  4ce4dc:	0f 9f c0             	setg   al
  4ce4df:	84 c0                	test   al,al
  4ce4e1:	0f 85 7b ff ff ff    	jne    4ce462
  4ce4e7:	eb 01                	jmp    4ce4ea
  4ce4e9:	90                   	nop
  4ce4ea:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ce4ee:	8b 80 c0 39 06 00    	mov    eax,DWORD PTR [rax+0x639c0]
  4ce4f4:	3b 45 f8             	cmp    eax,DWORD PTR [rbp-0x8]
  4ce4f7:	7e 4a                	jle    4ce543
  4ce4f9:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  4ce4fc:	48 63 d0             	movsxd rdx,eax
  4ce4ff:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  4ce502:	48 98                	cdqe
  4ce504:	48 c1 e0 03          	shl    rax,0x3
  4ce508:	48 89 c1             	mov    rcx,rax
  4ce50b:	48 c1 e1 04          	shl    rcx,0x4
  4ce50f:	48 01 c8             	add    rax,rcx
  4ce512:	48 83 c0 40          	add    rax,0x40
  4ce516:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  4ce51a:	48 8d 48 08          	lea    rcx,[rax+0x8]
  4ce51e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ce522:	48 89 ce             	mov    rsi,rcx
  4ce525:	48 89 c7             	mov    rdi,rax
  4ce528:	e8 db ca f7 ff       	call   44b008
  4ce52d:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  4ce530:	48 98                	cdqe
  4ce532:	48 83 e8 01          	sub    rax,0x1
  4ce536:	48 03 45 e0          	add    rax,QWORD PTR [rbp-0x20]
  4ce53a:	c6 00 00             	mov    BYTE PTR [rax],0x0
  4ce53d:	eb 04                	jmp    4ce543
  4ce53f:	90                   	nop
  4ce540:	eb 01                	jmp    4ce543
  4ce542:	90                   	nop
  4ce543:	c9                   	leave
