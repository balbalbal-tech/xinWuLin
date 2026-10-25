
cloudlane-task-native-inventory/derived.data:     file format elf64-x86-64


Disassembly of section .text:

000000000077a1fc:
  77a1fc:	55                   	push   rbp
  77a1fd:	48 89 e5             	mov    rbp,rsp
  77a200:	41 54                	push   r12
  77a202:	53                   	push   rbx
  77a203:	48 83 c4 80          	add    rsp,0xffffffffffffff80
  77a207:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  77a20b:	89 75 a4             	mov    DWORD PTR [rbp-0x5c],esi
  77a20e:	48 89 55 98          	mov    QWORD PTR [rbp-0x68],rdx
  77a212:	89 4d 94             	mov    DWORD PTR [rbp-0x6c],ecx
  77a215:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  77a21a:	75 0a                	jne    77a226
  77a21c:	b8 ff ff ff ff       	mov    eax,0xffffffff
  77a221:	e9 ac 02 00 00       	jmp    77a4d2
  77a226:	48 8b 05 9b 42 71 01 	mov    rax,QWORD PTR [rip+0x171429b]        # 1e8e4c8
  77a22d:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  77a234:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  77a237:	89 d6                	mov    esi,edx
  77a239:	48 89 c7             	mov    rdi,rax
  77a23c:	e8 fb ac d5 ff       	call   4d4f3c
  77a241:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  77a245:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  77a24a:	75 0a                	jne    77a256
  77a24c:	b8 ff ff ff ff       	mov    eax,0xffffffff
  77a251:	e9 7c 02 00 00       	jmp    77a4d2
  77a256:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  77a25a:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  77a25d:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  77a260:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  77a263:	89 c7                	mov    edi,eax
  77a265:	e8 5c 86 7e 00       	call   f628c6
  77a26a:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  77a26d:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  77a274:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  77a27b:	eb 47                	jmp    77a2c4
  77a27d:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  77a280:	3b 45 c0             	cmp    eax,DWORD PTR [rbp-0x40]
  77a283:	7c 20                	jl     77a2a5
  77a285:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  77a289:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  77a28d:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  77a290:	48 63 d2             	movsxd rdx,edx
  77a293:	48 c1 e2 04          	shl    rdx,0x4
  77a297:	48 01 d0             	add    rax,rdx
  77a29a:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  77a29d:	03 45 c0             	add    eax,DWORD PTR [rbp-0x40]
  77a2a0:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  77a2a3:	7f 31                	jg     77a2d6
  77a2a5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  77a2a9:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  77a2ad:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  77a2b0:	48 63 d2             	movsxd rdx,edx
  77a2b3:	48 c1 e2 04          	shl    rdx,0x4
  77a2b7:	48 01 d0             	add    rax,rdx
  77a2ba:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  77a2bd:	01 45 c0             	add    DWORD PTR [rbp-0x40],eax
  77a2c0:	83 45 c4 01          	add    DWORD PTR [rbp-0x3c],0x1
  77a2c4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  77a2c8:	8b 00                	mov    eax,DWORD PTR [rax]
  77a2ca:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  77a2cd:	0f 9f c0             	setg   al
  77a2d0:	84 c0                	test   al,al
  77a2d2:	75 a9                	jne    77a27d
  77a2d4:	eb 01                	jmp    77a2d7
  77a2d6:	90                   	nop
  77a2d7:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  77a2db:	8b 00                	mov    eax,DWORD PTR [rax]
  77a2dd:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  77a2e0:	75 0a                	jne    77a2ec
  77a2e2:	b8 ff ff ff ff       	mov    eax,0xffffffff
  77a2e7:	e9 e6 01 00 00       	jmp    77a4d2
  77a2ec:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  77a2f0:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  77a2f4:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  77a2f7:	48 63 d2             	movsxd rdx,edx
  77a2fa:	48 c1 e2 04          	shl    rdx,0x4
  77a2fe:	48 01 d0             	add    rax,rdx
  77a301:	8b 00                	mov    eax,DWORD PTR [rax]
  77a303:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  77a306:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  77a30a:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  77a30e:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  77a311:	48 63 d2             	movsxd rdx,edx
  77a314:	48 c1 e2 04          	shl    rdx,0x4
  77a318:	48 01 d0             	add    rax,rdx
  77a31b:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  77a31e:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  77a321:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  77a325:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  77a329:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  77a32c:	48 63 d2             	movsxd rdx,edx
  77a32f:	48 c1 e2 04          	shl    rdx,0x4
  77a333:	48 01 d0             	add    rax,rdx
  77a336:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  77a339:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  77a33c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  77a340:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  77a343:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  77a347:	8b 52 18             	mov    edx,DWORD PTR [rdx+0x18]
  77a34a:	89 55 8c             	mov    DWORD PTR [rbp-0x74],edx
  77a34d:	89 c2                	mov    edx,eax
  77a34f:	c1 fa 1f             	sar    edx,0x1f
  77a352:	f7 7d 8c             	idiv   DWORD PTR [rbp-0x74]
  77a355:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  77a358:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  77a35c:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  77a35f:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  77a363:	8b 52 14             	mov    edx,DWORD PTR [rdx+0x14]
  77a366:	89 55 8c             	mov    DWORD PTR [rbp-0x74],edx
  77a369:	89 c2                	mov    edx,eax
  77a36b:	c1 fa 1f             	sar    edx,0x1f
  77a36e:	f7 7d 8c             	idiv   DWORD PTR [rbp-0x74]
  77a371:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  77a374:	8b 75 d0             	mov    esi,DWORD PTR [rbp-0x30]
  77a377:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  77a37a:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  77a37d:	8b 5d c8             	mov    ebx,DWORD PTR [rbp-0x38]
  77a380:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  77a384:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  77a38b:	41 89 f1             	mov    r9d,esi
  77a38e:	41 89 c8             	mov    r8d,ecx
  77a391:	b9 00 00 00 00       	mov    ecx,0x0
  77a396:	89 de                	mov    esi,ebx
  77a398:	48 89 c7             	mov    rdi,rax
  77a39b:	e8 9a f8 ff ff       	call   779c3a
  77a3a0:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  77a3a3:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  77a3a7:	0f 8e 22 01 00 00    	jle    77a4cf
  77a3ad:	48 8b 05 14 41 71 01 	mov    rax,QWORD PTR [rip+0x1714114]        # 1e8e4c8
  77a3b4:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  77a3bb:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  77a3be:	89 d6                	mov    esi,edx
  77a3c0:	48 89 c7             	mov    rdi,rax
  77a3c3:	e8 b8 9a d7 ff       	call   4f3e80
  77a3c8:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  77a3cc:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  77a3d0:	48 89 c7             	mov    rdi,rax
  77a3d3:	e8 ae 2b fd ff       	call   74cf86
  77a3d8:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  77a3db:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  77a3df:	ba 01 00 00 00       	mov    edx,0x1
  77a3e4:	be 01 00 00 00       	mov    esi,0x1
  77a3e9:	48 89 c7             	mov    rdi,rax
  77a3ec:	e8 f5 2a fd ff       	call   74cee6
  77a3f1:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  77a3f6:	0f 84 d3 00 00 00    	je     77a4cf
  77a3fc:	83 7d c8 00          	cmp    DWORD PTR [rbp-0x38],0x0
  77a400:	75 1e                	jne    77a420
  77a402:	83 7d ec 0e          	cmp    DWORD PTR [rbp-0x14],0xe
  77a406:	7e 2c                	jle    77a434
  77a408:	83 7d ec 64          	cmp    DWORD PTR [rbp-0x14],0x64
  77a40c:	74 26                	je     77a434
  77a40e:	83 7d ec 65          	cmp    DWORD PTR [rbp-0x14],0x65
  77a412:	74 20                	je     77a434
  77a414:	83 7d ec 67          	cmp    DWORD PTR [rbp-0x14],0x67
  77a418:	74 1a                	je     77a434
  77a41a:	83 7d ec 66          	cmp    DWORD PTR [rbp-0x14],0x66
  77a41e:	74 14                	je     77a434
  77a420:	83 7d c8 02          	cmp    DWORD PTR [rbp-0x38],0x2
  77a424:	0f 85 a5 00 00 00    	jne    77a4cf
  77a42a:	83 7d ec 12          	cmp    DWORD PTR [rbp-0x14],0x12
  77a42e:	0f 85 9b 00 00 00    	jne    77a4cf
  77a434:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  77a438:	48 89 c7             	mov    rdi,rax
  77a43b:	e8 7e 2b fd ff       	call   74cfbe
  77a440:	89 c3                	mov    ebx,eax
  77a442:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  77a446:	48 89 c7             	mov    rdi,rax
  77a449:	e8 38 2b fd ff       	call   74cf86
  77a44e:	41 89 c4             	mov    r12d,eax
  77a451:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  77a455:	48 89 c7             	mov    rdi,rax
  77a458:	e8 f3 2a fd ff       	call   74cf50
  77a45d:	89 c1                	mov    ecx,eax
  77a45f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  77a463:	0f b7 40 74          	movzx  eax,WORD PTR [rax+0x74]
  77a467:	0f bf d0             	movsx  edx,ax
  77a46a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  77a46e:	48 8d b8 5a 05 00 00 	lea    rdi,[rax+0x55a]
  77a475:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  77a479:	48 8d b0 54 05 00 00 	lea    rsi,[rax+0x554]
  77a480:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  77a484:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  77a487:	45 89 e1             	mov    r9d,r12d
  77a48a:	41 89 c8             	mov    r8d,ecx
  77a48d:	89 d1                	mov    ecx,edx
  77a48f:	48 89 fa             	mov    rdx,rdi
  77a492:	48 89 c7             	mov    rdi,rax
  77a495:	e8 8e 2b 00 00       	call   77d028
  77a49a:	85 c0                	test   eax,eax
  77a49c:	0f 9f c0             	setg   al
  77a49f:	84 c0                	test   al,al
  77a4a1:	74 2c                	je     77a4cf
  77a4a3:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  77a4a7:	ba 00 00 00 00       	mov    edx,0x0
  77a4ac:	be 01 00 00 00       	mov    esi,0x1
  77a4b1:	48 89 c7             	mov    rdi,rax
  77a4b4:	e8 2d 2a fd ff       	call   74cee6
  77a4b9:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  77a4bd:	ba 00 00 00 00       	mov    edx,0x0
  77a4c2:	be 00 20 00 00       	mov    esi,0x2000
  77a4c7:	48 89 c7             	mov    rdi,rax
  77a4ca:	e8 17 2a fd ff       	call   74cee6
  77a4cf:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  77a4d2:	48 83 ec 80          	sub    rsp,0xffffffffffffff80
  77a4d6:	5b                   	pop    rbx
  77a4d7:	41 5c                	pop    r12
  77a4d9:	c9                   	leave
  77a4da:	c3                   	ret
