Static disassembly from verified derived ELF; nearest-symbol annotations removed.

  6dd394:	55                   	push   rbp
  6dd395:	48 89 e5             	mov    rbp,rsp
  6dd398:	53                   	push   rbx
  6dd399:	48 83 ec 28          	sub    rsp,0x28
  6dd39d:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6dd3a1:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  6dd3a4:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  6dd3a7:	89 4d dc             	mov    DWORD PTR [rbp-0x24],ecx
  6dd3aa:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6dd3ae:	7e 41                	jle    6dd3f1
  6dd3b0:	48 8b 05 99 de 7a 01 	mov    rax,QWORD PTR [rip+0x17ade99]        # 1e8b250
  6dd3b7:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  6dd3ba:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  6dd3bd:	7e 32                	jle    6dd3f1
  6dd3bf:	48 8b 05 3a 0c 7b 01 	mov    rax,QWORD PTR [rip+0x17b0c3a]        # 1e8e000
  6dd3c6:	48 89 c7             	mov    rdi,rax
  6dd3c9:	e8 04 a5 ef ff       	call   5d78d2
  6dd3ce:	48 89 c1             	mov    rcx,rax
  6dd3d1:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6dd3d4:	48 63 d0             	movsxd rdx,eax
  6dd3d7:	48 89 d0             	mov    rax,rdx
  6dd3da:	48 c1 e0 03          	shl    rax,0x3
  6dd3de:	48 01 d0             	add    rax,rdx
  6dd3e1:	48 c1 e0 05          	shl    rax,0x5
  6dd3e5:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dd3e9:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6dd3ec:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  6dd3ef:	74 07                	je     6dd3f8
  6dd3f1:	b8 01 00 00 00       	mov    eax,0x1
  6dd3f6:	eb 05                	jmp    6dd3fd
  6dd3f8:	b8 00 00 00 00       	mov    eax,0x0
  6dd3fd:	84 c0                	test   al,al
  6dd3ff:	0f 85 f4 00 00 00    	jne    6dd4f9
  6dd405:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  6dd409:	78 2a                	js     6dd435
  6dd40b:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  6dd40f:	78 24                	js     6dd435
  6dd411:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6dd415:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6dd419:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6dd41c:	48 98                	cdqe
  6dd41e:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6dd425:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6dd429:	48 89 c7             	mov    rdi,rax
  6dd42c:	e8 bb e5 fb ff       	call   69b9ec
  6dd431:	85 c0                	test   eax,eax
  6dd433:	75 07                	jne    6dd43c
  6dd435:	b8 01 00 00 00       	mov    eax,0x1
  6dd43a:	eb 05                	jmp    6dd441
  6dd43c:	b8 00 00 00 00       	mov    eax,0x0
  6dd441:	84 c0                	test   al,al
  6dd443:	74 2a                	je     6dd46f
  6dd445:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6dd449:	48 8d 58 38          	lea    rbx,[rax+0x38]
  6dd44d:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6dd450:	41 b8 00 00 00 00    	mov    r8d,0x0
  6dd456:	b9 00 00 00 00       	mov    ecx,0x0
  6dd45b:	89 c2                	mov    edx,eax
  6dd45d:	be a1 0f 00 00       	mov    esi,0xfa1
  6dd462:	48 89 df             	mov    rdi,rbx
  6dd465:	e8 8a b1 ff ff       	call   6d85f4
  6dd46a:	e9 8b 00 00 00       	jmp    6dd4fa
  6dd46f:	48 8b 05 f2 0a 7b 01 	mov    rax,QWORD PTR [rip+0x17b0af2]        # 1e8df68
  6dd476:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6dd479:	48 8b 05 80 0b 7b 01 	mov    rax,QWORD PTR [rip+0x17b0b80]        # 1e8e000
  6dd480:	48 89 c7             	mov    rdi,rax
  6dd483:	e8 4a a4 ef ff       	call   5d78d2
  6dd488:	48 89 c1             	mov    rcx,rax
  6dd48b:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6dd48e:	48 63 d0             	movsxd rdx,eax
  6dd491:	48 89 d0             	mov    rax,rdx
  6dd494:	48 c1 e0 03          	shl    rax,0x3
  6dd498:	48 01 d0             	add    rax,rdx
  6dd49b:	48 c1 e0 05          	shl    rax,0x5
  6dd49f:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6dd4a3:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  6dd4a6:	48 98                	cdqe
  6dd4a8:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  6dd4af:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6dd4b3:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6dd4b7:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6dd4ba:	48 98                	cdqe
  6dd4bc:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6dd4c3:	48 01 c2             	add    rdx,rax
  6dd4c6:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6dd4c9:	89 c6                	mov    esi,eax
  6dd4cb:	48 89 d7             	mov    rdi,rdx
  6dd4ce:	e8 7f 1d ff ff       	call   6cf252
  6dd4d3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6dd4d7:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6dd4db:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6dd4de:	48 98                	cdqe
  6dd4e0:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6dd4e7:	48 01 c2             	add    rdx,rax
  6dd4ea:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6dd4ed:	89 c6                	mov    esi,eax
  6dd4ef:	48 89 d7             	mov    rdi,rdx
  6dd4f2:	e8 75 1c ff ff       	call   6cf16c
  6dd4f7:	eb 01                	jmp    6dd4fa
  6dd4f9:	90                   	nop
  6dd4fa:	48 83 c4 28          	add    rsp,0x28
  6dd4fe:	5b                   	pop    rbx
  6dd4ff:	c9                   	leave
  6dd500:	c3                   	ret
