  6ce362:	55                   	push   rbp
  6ce363:	48 89 e5             	mov    rbp,rsp
  6ce366:	53                   	push   rbx
  6ce367:	48 83 ec 58          	sub    rsp,0x58
  6ce36b:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  6ce36f:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  6ce373:	89 55 ac             	mov    DWORD PTR [rbp-0x54],edx
  6ce376:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6ce37a:	48 05 70 09 00 00    	add    rax,0x970
  6ce380:	ba 00 08 00 00       	mov    edx,0x800
  6ce385:	be 00 00 00 00       	mov    esi,0x0
  6ce38a:	48 89 c7             	mov    rdi,rax
  6ce38d:	e8 d6 ce d7 ff       	call   44b268
  6ce392:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  6ce397:	74 06                	je     6ce39f
  6ce399:	83 7d ac 0b          	cmp    DWORD PTR [rbp-0x54],0xb
  6ce39d:	77 0a                	ja     6ce3a9
  6ce39f:	b8 00 00 00 00       	mov    eax,0x0
  6ce3a4:	e9 fa 00 00 00       	jmp    6ce4a3
  6ce3a9:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6ce3ad:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce3b0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce3b3:	48 8d 5d d0          	lea    rbx,[rbp-0x30]
  6ce3b7:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  6ce3bb:	ba 0c 00 00 00       	mov    edx,0xc
  6ce3c0:	48 89 de             	mov    rsi,rbx
  6ce3c3:	48 89 cf             	mov    rdi,rcx
  6ce3c6:	ff d0                	call   rax
  6ce3c8:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  6ce3cb:	89 c0                	mov    eax,eax
  6ce3cd:	48 c1 e0 03          	shl    rax,0x3
  6ce3d1:	48 8d 50 0c          	lea    rdx,[rax+0xc]
  6ce3d5:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  6ce3d8:	48 39 c2             	cmp    rdx,rax
  6ce3db:	74 0a                	je     6ce3e7
  6ce3dd:	b8 00 00 00 00       	mov    eax,0x0
  6ce3e2:	e9 bc 00 00 00       	jmp    6ce4a3
  6ce3e7:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  6ce3ee:	e9 9a 00 00 00       	jmp    6ce48d
  6ce3f3:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6ce3f7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce3fa:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce3fd:	48 8d 5d c0          	lea    rbx,[rbp-0x40]
  6ce401:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  6ce405:	ba 08 00 00 00       	mov    edx,0x8
  6ce40a:	48 89 de             	mov    rsi,rbx
  6ce40d:	48 89 cf             	mov    rdi,rcx
  6ce410:	ff d0                	call   rax
  6ce412:	0f b6 45 c1          	movzx  eax,BYTE PTR [rbp-0x3f]
  6ce416:	3c 1f                	cmp    al,0x1f
  6ce418:	77 6b                	ja     6ce485
  6ce41a:	0f b6 45 c0          	movzx  eax,BYTE PTR [rbp-0x40]
  6ce41e:	0f b6 d0             	movzx  edx,al
  6ce421:	0f b6 45 c2          	movzx  eax,BYTE PTR [rbp-0x3e]
  6ce425:	0f b6 c0             	movzx  eax,al
  6ce428:	8d 04 02             	lea    eax,[rdx+rax*1]
  6ce42b:	83 e8 01             	sub    eax,0x1
  6ce42e:	83 f8 0f             	cmp    eax,0xf
  6ce431:	7f 55                	jg     6ce488
  6ce433:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  6ce43a:	eb 36                	jmp    6ce472
  6ce43c:	0f b6 45 c0          	movzx  eax,BYTE PTR [rbp-0x40]
  6ce440:	0f b6 c0             	movzx  eax,al
  6ce443:	89 c3                	mov    ebx,eax
  6ce445:	03 5d ec             	add    ebx,DWORD PTR [rbp-0x14]
  6ce448:	0f b6 45 c1          	movzx  eax,BYTE PTR [rbp-0x3f]
  6ce44c:	0f b6 c8             	movzx  ecx,al
  6ce44f:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6ce452:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6ce456:	48 63 c9             	movsxd rcx,ecx
  6ce459:	48 63 db             	movsxd rbx,ebx
  6ce45c:	48 c1 e3 05          	shl    rbx,0x5
  6ce460:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6ce464:	48 81 c1 5c 02 00 00 	add    rcx,0x25c
  6ce46b:	89 14 88             	mov    DWORD PTR [rax+rcx*4],edx
  6ce46e:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  6ce472:	0f b6 45 c2          	movzx  eax,BYTE PTR [rbp-0x3e]
  6ce476:	0f b6 c0             	movzx  eax,al
  6ce479:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  6ce47c:	0f 9f c0             	setg   al
  6ce47f:	84 c0                	test   al,al
  6ce481:	75 b9                	jne    6ce43c
  6ce483:	eb 04                	jmp    6ce489
  6ce485:	90                   	nop
  6ce486:	eb 01                	jmp    6ce489
  6ce488:	90                   	nop
  6ce489:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  6ce48d:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  6ce490:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  6ce493:	0f 9f c0             	setg   al
  6ce496:	84 c0                	test   al,al
  6ce498:	0f 85 55 ff ff ff    	jne    6ce3f3
  6ce49e:	b8 01 00 00 00       	mov    eax,0x1
  6ce4a3:	48 83 c4 58          	add    rsp,0x58
  6ce4a7:	5b                   	pop    rbx
  6ce4a8:	c9                   	leave
  6ce4a9:	c3                   	ret
