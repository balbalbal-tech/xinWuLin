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
  4ce544:	c3                   	ret
