
missile-region-audit-20261108/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000006fd142:
  6fd142:	55                   	push   rbp
  6fd143:	48 89 e5             	mov    rbp,rsp
  6fd146:	53                   	push   rbx
  6fd147:	48 81 ec 98 00 00 00 	sub    rsp,0x98
  6fd14e:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  6fd152:	89 75 94             	mov    DWORD PTR [rbp-0x6c],esi
  6fd155:	89 55 90             	mov    DWORD PTR [rbp-0x70],edx
  6fd158:	89 4d 8c             	mov    DWORD PTR [rbp-0x74],ecx
  6fd15b:	44 89 45 88          	mov    DWORD PTR [rbp-0x78],r8d
  6fd15f:	44 89 4d 84          	mov    DWORD PTR [rbp-0x7c],r9d
  6fd163:	83 7d 88 00          	cmp    DWORD PTR [rbp-0x78],0x0
  6fd167:	7e 09                	jle    6fd172
  6fd169:	81 7d 88 e8 03 00 00 	cmp    DWORD PTR [rbp-0x78],0x3e8
  6fd170:	7e 0a                	jle    6fd17c
  6fd172:	b8 00 00 00 00       	mov    eax,0x0
  6fd177:	e9 65 07 00 00       	jmp    6fd8e1
  6fd17c:	48 8b 05 45 13 79 01 	mov    rax,QWORD PTR [rip+0x1791345]        # 1e8e4c8
  6fd183:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  6fd18a:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  6fd18d:	89 d6                	mov    esi,edx
  6fd18f:	48 89 c7             	mov    rdi,rax
  6fd192:	e8 a5 7d dd ff       	call   4d4f3c
  6fd197:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  6fd19b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6fd19f:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  6fd1a5:	48 8b 05 1c 13 79 01 	mov    rax,QWORD PTR [rip+0x179131c]        # 1e8e4c8
  6fd1ac:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6fd1b3:	89 d6                	mov    esi,edx
  6fd1b5:	48 89 c7             	mov    rdi,rax
  6fd1b8:	e8 71 e2 db ff       	call   4bb42e
  6fd1bd:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  6fd1c1:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  6fd1c6:	74 1c                	je     6fd1e4
  6fd1c8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6fd1cc:	be 00 01 00 00       	mov    esi,0x100
  6fd1d1:	48 89 c7             	mov    rdi,rax
  6fd1d4:	e8 df 77 dd ff       	call   4d49b8
  6fd1d9:	85 c0                	test   eax,eax
  6fd1db:	75 07                	jne    6fd1e4
  6fd1dd:	b8 01 00 00 00       	mov    eax,0x1
  6fd1e2:	eb 05                	jmp    6fd1e9
  6fd1e4:	b8 00 00 00 00       	mov    eax,0x0
  6fd1e9:	84 c0                	test   al,al
  6fd1eb:	74 0a                	je     6fd1f7
  6fd1ed:	b8 00 00 00 00       	mov    eax,0x0
  6fd1f2:	e9 ea 06 00 00       	jmp    6fd8e1
  6fd1f7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6fd1fb:	be 08 00 00 00       	mov    esi,0x8
  6fd200:	48 89 c7             	mov    rdi,rax
  6fd203:	e8 da 76 dd ff       	call   4d48e2
  6fd208:	85 c0                	test   eax,eax
  6fd20a:	0f 94 c0             	sete   al
  6fd20d:	84 c0                	test   al,al
  6fd20f:	74 0a                	je     6fd21b
  6fd211:	b8 00 00 00 00       	mov    eax,0x0
  6fd216:	e9 c6 06 00 00       	jmp    6fd8e1
  6fd21b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6fd21f:	be 80 00 00 00       	mov    esi,0x80
  6fd224:	48 89 c7             	mov    rdi,rax
  6fd227:	e8 d6 77 de ff       	call   4e4a02
  6fd22c:	85 c0                	test   eax,eax
  6fd22e:	0f 95 c0             	setne  al
  6fd231:	84 c0                	test   al,al
  6fd233:	74 0a                	je     6fd23f
  6fd235:	b8 00 00 00 00       	mov    eax,0x0
  6fd23a:	e9 a2 06 00 00       	jmp    6fd8e1
  6fd23f:	83 7d 90 00          	cmp    DWORD PTR [rbp-0x70],0x0
  6fd243:	78 0c                	js     6fd251
  6fd245:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6fd249:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  6fd24c:	3b 45 90             	cmp    eax,DWORD PTR [rbp-0x70]
  6fd24f:	7f 0a                	jg     6fd25b
  6fd251:	b8 00 00 00 00       	mov    eax,0x0
  6fd256:	e9 86 06 00 00       	jmp    6fd8e1
  6fd25b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6fd25f:	8b 80 5c 03 00 00    	mov    eax,DWORD PTR [rax+0x35c]
  6fd265:	3b 45 90             	cmp    eax,DWORD PTR [rbp-0x70]
  6fd268:	74 28                	je     6fd292
  6fd26a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6fd26e:	48 05 ac 00 00 00    	add    rax,0xac
  6fd274:	48 89 c6             	mov    rsi,rax
  6fd277:	48 8d 3d 0c 90 cd 00 	lea    rdi,[rip+0xcd900c]        # 13d628a
  6fd27e:	b8 00 00 00 00       	mov    eax,0x0
  6fd283:	e8 dc 1c 86 00       	call   f5ef64
  6fd288:	b8 00 00 00 00       	mov    eax,0x0
  6fd28d:	e9 4f 06 00 00       	jmp    6fd8e1
  6fd292:	83 7d 8c 00          	cmp    DWORD PTR [rbp-0x74],0x0
  6fd296:	78 0c                	js     6fd2a4
  6fd298:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6fd29c:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6fd29f:	3b 45 8c             	cmp    eax,DWORD PTR [rbp-0x74]
  6fd2a2:	7f 0a                	jg     6fd2ae
  6fd2a4:	b8 00 00 00 00       	mov    eax,0x0
  6fd2a9:	e9 33 06 00 00       	jmp    6fd8e1
  6fd2ae:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6fd2b2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6fd2b5:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6fd2b8:	48 63 d2             	movsxd rdx,edx
  6fd2bb:	48 c1 e2 03          	shl    rdx,0x3
  6fd2bf:	48 01 d0             	add    rax,rdx
  6fd2c2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6fd2c5:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  6fd2c8:	48 63 d2             	movsxd rdx,edx
  6fd2cb:	48 c1 e2 02          	shl    rdx,0x2
  6fd2cf:	48 01 d0             	add    rax,rdx
  6fd2d2:	8b 00                	mov    eax,DWORD PTR [rax]
  6fd2d4:	85 c0                	test   eax,eax
  6fd2d6:	78 31                	js     6fd309
  6fd2d8:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6fd2dc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6fd2df:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6fd2e2:	48 63 d2             	movsxd rdx,edx
  6fd2e5:	48 c1 e2 03          	shl    rdx,0x3
  6fd2e9:	48 01 d0             	add    rax,rdx
  6fd2ec:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6fd2ef:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  6fd2f2:	48 63 d2             	movsxd rdx,edx
  6fd2f5:	48 c1 e2 02          	shl    rdx,0x2
  6fd2f9:	48 01 d0             	add    rax,rdx
  6fd2fc:	8b 10                	mov    edx,DWORD PTR [rax]
  6fd2fe:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6fd302:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6fd305:	39 c2                	cmp    edx,eax
  6fd307:	7c 0a                	jl     6fd313
  6fd309:	b8 00 00 00 00       	mov    eax,0x0
  6fd30e:	e9 ce 05 00 00       	jmp    6fd8e1
  6fd313:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6fd317:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6fd31a:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6fd31d:	48 63 d2             	movsxd rdx,edx
  6fd320:	48 c1 e2 03          	shl    rdx,0x3
  6fd324:	48 01 d0             	add    rax,rdx
  6fd327:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6fd32a:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  6fd32d:	48 63 d2             	movsxd rdx,edx
  6fd330:	48 c1 e2 02          	shl    rdx,0x2
  6fd334:	48 01 d0             	add    rax,rdx
  6fd337:	8b 00                	mov    eax,DWORD PTR [rax]
  6fd339:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  6fd33c:	c7 45 b4 00 00 00 00 	mov    DWORD PTR [rbp-0x4c],0x0
  6fd343:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6fd347:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fd34b:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6fd34e:	48 98                	cdqe
  6fd350:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fd357:	48 8d 0c 02          	lea    rcx,[rdx+rax*1]
  6fd35b:	48 8d 55 b4          	lea    rdx,[rbp-0x4c]
  6fd35f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6fd363:	48 89 c6             	mov    rsi,rax
  6fd366:	48 89 cf             	mov    rdi,rcx
  6fd369:	e8 4c 1d 05 00       	call   74f0ba
  6fd36e:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  6fd372:	c7 45 d0 00 00 00 00 	mov    DWORD PTR [rbp-0x30],0x0
  6fd379:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  6fd37c:	85 c0                	test   eax,eax
  6fd37e:	75 1c                	jne    6fd39c
  6fd380:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6fd384:	48 05 a8 03 00 00    	add    rax,0x3a8
  6fd38a:	be 02 00 00 00       	mov    esi,0x2
  6fd38f:	48 89 c7             	mov    rdi,rax
  6fd392:	e8 ed 75 dd ff       	call   4d4984
  6fd397:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  6fd39a:	eb 59                	jmp    6fd3f5
  6fd39c:	48 8b 05 25 11 79 01 	mov    rax,QWORD PTR [rip+0x1791125]        # 1e8e4c8
  6fd3a3:	0f b7 80 14 06 13 00 	movzx  eax,WORD PTR [rax+0x130614]
  6fd3aa:	0f bf c8             	movsx  ecx,ax
  6fd3ad:	48 8b 05 14 11 79 01 	mov    rax,QWORD PTR [rip+0x1791114]        # 1e8e4c8
  6fd3b4:	0f b7 80 12 06 13 00 	movzx  eax,WORD PTR [rax+0x130612]
  6fd3bb:	0f bf d0             	movsx  edx,ax
  6fd3be:	48 8b 05 03 11 79 01 	mov    rax,QWORD PTR [rip+0x1791103]        # 1e8e4c8
  6fd3c5:	0f b7 80 10 06 13 00 	movzx  eax,WORD PTR [rax+0x130610]
  6fd3cc:	98                   	cwde
  6fd3cd:	48 8b 5d b8          	mov    rbx,QWORD PTR [rbp-0x48]
  6fd3d1:	48 81 c3 a8 03 00 00 	add    rbx,0x3a8
  6fd3d8:	41 b9 00 00 00 00    	mov    r9d,0x0
  6fd3de:	41 89 c8             	mov    r8d,ecx
  6fd3e1:	89 d1                	mov    ecx,edx
  6fd3e3:	89 c2                	mov    edx,eax
  6fd3e5:	be 02 00 00 00       	mov    esi,0x2
  6fd3ea:	48 89 df             	mov    rdi,rbx
  6fd3ed:	e8 50 8c 06 00       	call   766042
  6fd3f2:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  6fd3f5:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  6fd3f8:	85 c0                	test   eax,eax
  6fd3fa:	75 09                	jne    6fd405
  6fd3fc:	c7 45 88 e7 03 00 00 	mov    DWORD PTR [rbp-0x78],0x3e7
  6fd403:	eb 26                	jmp    6fd42b
  6fd405:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  6fd408:	89 85 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],eax
  6fd40e:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  6fd411:	89 c2                	mov    edx,eax
  6fd413:	c1 fa 1f             	sar    edx,0x1f
  6fd416:	f7 bd 7c ff ff ff    	idiv   DWORD PTR [rbp-0x84]
  6fd41c:	3b 45 88             	cmp    eax,DWORD PTR [rbp-0x78]
  6fd41f:	7d 0a                	jge    6fd42b
  6fd421:	b8 00 00 00 00       	mov    eax,0x0
  6fd426:	e9 b6 04 00 00       	jmp    6fd8e1
  6fd42b:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  6fd42e:	0f af 45 88          	imul   eax,DWORD PTR [rbp-0x78]
  6fd432:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  6fd435:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6fd438:	0f af 45 88          	imul   eax,DWORD PTR [rbp-0x78]
  6fd43c:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  6fd43f:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  6fd442:	85 c0                	test   eax,eax
  6fd444:	7f 07                	jg     6fd44d
  6fd446:	c7 45 a4 01 00 00 00 	mov    DWORD PTR [rbp-0x5c],0x1
  6fd44d:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  6fd451:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  6fd455:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6fd459:	48 89 ce             	mov    rsi,rcx
  6fd45c:	48 89 c7             	mov    rdi,rax
  6fd45f:	e8 28 fc ff ff       	call   6fd08c
  6fd464:	85 c0                	test   eax,eax
  6fd466:	0f 94 c0             	sete   al
  6fd469:	84 c0                	test   al,al
  6fd46b:	74 0a                	je     6fd477
  6fd46d:	b8 00 00 00 00       	mov    eax,0x0
  6fd472:	e9 6a 04 00 00       	jmp    6fd8e1
  6fd477:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6fd47b:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fd47f:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6fd482:	48 98                	cdqe
  6fd484:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fd48b:	48 01 c2             	add    rdx,rax
  6fd48e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6fd492:	48 89 c6             	mov    rsi,rax
  6fd495:	48 89 d7             	mov    rdi,rdx
  6fd498:	e8 97 1d 05 00       	call   74f234
  6fd49d:	85 c0                	test   eax,eax
  6fd49f:	0f 94 c0             	sete   al
  6fd4a2:	84 c0                	test   al,al
  6fd4a4:	74 0a                	je     6fd4b0
  6fd4a6:	b8 00 00 00 00       	mov    eax,0x0
  6fd4ab:	e9 31 04 00 00       	jmp    6fd8e1
  6fd4b0:	48 8b 05 11 10 79 01 	mov    rax,QWORD PTR [rip+0x1791011]        # 1e8e4c8
  6fd4b7:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  6fd4ba:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  6fd4be:	48 8b 4a 08          	mov    rcx,QWORD PTR [rdx+0x8]
  6fd4c2:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6fd4c5:	48 63 d2             	movsxd rdx,edx
  6fd4c8:	48 69 d2 e8 06 00 00 	imul   rdx,rdx,0x6e8
  6fd4cf:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6fd4d3:	89 c6                	mov    esi,eax
  6fd4d5:	48 89 d7             	mov    rdi,rdx
  6fd4d8:	e8 4f fc 04 00       	call   74d12c
  6fd4dd:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6fd4e1:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fd4e5:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6fd4e8:	48 98                	cdqe
  6fd4ea:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fd4f1:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6fd4f5:	ba 00 00 00 00       	mov    edx,0x0
  6fd4fa:	48 89 c6             	mov    rsi,rax
  6fd4fd:	48 8b 05 c4 0f 79 01 	mov    rax,QWORD PTR [rip+0x1790fc4]        # 1e8e4c8
  6fd504:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  6fd50b:	e8 e8 b3 07 00       	call   7788f8
  6fd510:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6fd513:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  6fd517:	75 0a                	jne    6fd523
  6fd519:	b8 00 00 00 00       	mov    eax,0x0
  6fd51e:	e9 be 03 00 00       	jmp    6fd8e1
  6fd523:	48 8b 05 9e 0f 79 01 	mov    rax,QWORD PTR [rip+0x1790f9e]        # 1e8e4c8
  6fd52a:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  6fd531:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6fd534:	89 d6                	mov    esi,edx
  6fd536:	48 89 c7             	mov    rdi,rax
  6fd539:	e8 42 69 df ff       	call   4f3e80
  6fd53e:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  6fd542:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6fd546:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fd54a:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6fd54d:	48 98                	cdqe
  6fd54f:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fd556:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6fd55a:	48 89 c7             	mov    rdi,rax
  6fd55d:	e8 ee f9 04 00       	call   74cf50
  6fd562:	85 c0                	test   eax,eax
  6fd564:	0f 95 c0             	setne  al
  6fd567:	84 c0                	test   al,al
  6fd569:	74 58                	je     6fd5c3
  6fd56b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6fd56f:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fd573:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6fd576:	48 98                	cdqe
  6fd578:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fd57f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6fd583:	0f b7 80 8a 00 00 00 	movzx  eax,WORD PTR [rax+0x8a]
  6fd58a:	66 83 f8 01          	cmp    ax,0x1
  6fd58e:	7e 33                	jle    6fd5c3
  6fd590:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6fd594:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  6fd59b:	98                   	cwde
  6fd59c:	0f af 45 88          	imul   eax,DWORD PTR [rbp-0x78]
  6fd5a0:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  6fd5a3:	81 7d e0 30 75 00 00 	cmp    DWORD PTR [rbp-0x20],0x7530
  6fd5aa:	7e 07                	jle    6fd5b3
  6fd5ac:	c7 45 e0 30 75 00 00 	mov    DWORD PTR [rbp-0x20],0x7530
  6fd5b3:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6fd5b6:	89 c2                	mov    edx,eax
  6fd5b8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6fd5bc:	66 89 90 96 00 00 00 	mov    WORD PTR [rax+0x96],dx
  6fd5c3:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  6fd5c6:	83 f8 01             	cmp    eax,0x1
  6fd5c9:	0f 85 30 01 00 00    	jne    6fd6ff
  6fd5cf:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6fd5d3:	48 8d 98 a8 03 00 00 	lea    rbx,[rax+0x3a8]
  6fd5da:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6fd5de:	b9 00 00 00 00       	mov    ecx,0x0
  6fd5e3:	ba 02 00 00 00       	mov    edx,0x2
  6fd5e8:	48 89 c6             	mov    rsi,rax
  6fd5eb:	48 89 df             	mov    rdi,rbx
  6fd5ee:	e8 6b 4a 06 00       	call   76205e
  6fd5f3:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  6fd5f6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6fd5fa:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fd5fe:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6fd601:	48 98                	cdqe
  6fd603:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fd60a:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6fd60e:	48 89 c7             	mov    rdi,rax
  6fd611:	e8 3a f9 04 00       	call   74cf50
  6fd616:	85 c0                	test   eax,eax
  6fd618:	74 2c                	je     6fd646
  6fd61a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6fd61e:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fd622:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6fd625:	48 98                	cdqe
  6fd627:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fd62e:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6fd632:	0f b7 80 8a 00 00 00 	movzx  eax,WORD PTR [rax+0x8a]
  6fd639:	66 83 f8 01          	cmp    ax,0x1
  6fd63d:	7e 07                	jle    6fd646
  6fd63f:	b8 01 00 00 00       	mov    eax,0x1
  6fd644:	eb 05                	jmp    6fd64b
  6fd646:	b8 00 00 00 00       	mov    eax,0x0
  6fd64b:	84 c0                	test   al,al
  6fd64d:	74 63                	je     6fd6b2
  6fd64f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6fd653:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  6fd65a:	98                   	cwde
  6fd65b:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  6fd65e:	7e 0a                	jle    6fd66a
  6fd660:	b8 00 00 00 00       	mov    eax,0x0
  6fd665:	e9 77 02 00 00       	jmp    6fd8e1
  6fd66a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6fd66e:	0f b7 80 cc 04 00 00 	movzx  eax,WORD PTR [rax+0x4cc]
  6fd675:	0f bf d0             	movsx  edx,ax
  6fd678:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6fd67c:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  6fd683:	98                   	cwde
  6fd684:	0f af c2             	imul   eax,edx
  6fd687:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  6fd68b:	48 81 c2 a8 03 00 00 	add    rdx,0x3a8
  6fd692:	89 c6                	mov    esi,eax
  6fd694:	48 89 d7             	mov    rdi,rdx
  6fd697:	e8 8e e8 06 00       	call   76bf2a
  6fd69c:	3d 9f 86 01 00       	cmp    eax,0x1869f
  6fd6a1:	0f 9f c0             	setg   al
  6fd6a4:	84 c0                	test   al,al
  6fd6a6:	74 57                	je     6fd6ff
  6fd6a8:	b8 00 00 00 00       	mov    eax,0x0
  6fd6ad:	e9 2f 02 00 00       	jmp    6fd8e1
  6fd6b2:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6fd6b5:	3b 45 88             	cmp    eax,DWORD PTR [rbp-0x78]
  6fd6b8:	7d 0a                	jge    6fd6c4
  6fd6ba:	b8 00 00 00 00       	mov    eax,0x0
  6fd6bf:	e9 1d 02 00 00       	jmp    6fd8e1
  6fd6c4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6fd6c8:	0f b7 80 cc 04 00 00 	movzx  eax,WORD PTR [rax+0x4cc]
  6fd6cf:	98                   	cwde
  6fd6d0:	0f af 45 88          	imul   eax,DWORD PTR [rbp-0x78]
  6fd6d4:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  6fd6d8:	48 81 c2 a8 03 00 00 	add    rdx,0x3a8
  6fd6df:	89 c6                	mov    esi,eax
  6fd6e1:	48 89 d7             	mov    rdi,rdx
  6fd6e4:	e8 41 e8 06 00       	call   76bf2a
  6fd6e9:	3d 9f 86 01 00       	cmp    eax,0x1869f
  6fd6ee:	0f 9f c0             	setg   al
  6fd6f1:	84 c0                	test   al,al
  6fd6f3:	74 0a                	je     6fd6ff
  6fd6f5:	b8 00 00 00 00       	mov    eax,0x0
  6fd6fa:	e9 e2 01 00 00       	jmp    6fd8e1
  6fd6ff:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6fd703:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  6fd707:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6fd70a:	48 63 d2             	movsxd rdx,edx
  6fd70d:	48 c1 e2 02          	shl    rdx,0x2
  6fd711:	48 01 d0             	add    rax,rdx
  6fd714:	8b 10                	mov    edx,DWORD PTR [rax]
  6fd716:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6fd71a:	89 90 d0 04 00 00    	mov    DWORD PTR [rax+0x4d0],edx
  6fd720:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6fd724:	ba 01 00 00 00       	mov    edx,0x1
  6fd729:	be 01 00 00 00       	mov    esi,0x1
  6fd72e:	48 89 c7             	mov    rdi,rax
  6fd731:	e8 b0 f7 04 00       	call   74cee6
  6fd736:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6fd73a:	ba 01 00 00 00       	mov    edx,0x1
  6fd73f:	be 00 20 00 00       	mov    esi,0x2000
  6fd744:	48 89 c7             	mov    rdi,rax
  6fd747:	e8 9a f7 04 00       	call   74cee6
  6fd74c:	e8 f7 01 59 00       	call   c8d948
  6fd751:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  6fd755:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  6fd759:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  6fd760:	00 
  6fd761:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  6fd768:	00 
  6fd769:	49 89 c9             	mov    r9,rcx
  6fd76c:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  6fd772:	48 89 d1             	mov    rcx,rdx
  6fd775:	48 8d 15 29 8b cd 00 	lea    rdx,[rip+0xcd8b29]        # 13d62a5
  6fd77c:	be 00 00 00 00       	mov    esi,0x0
  6fd781:	48 89 c7             	mov    rdi,rax
  6fd784:	e8 a1 02 59 00       	call   c8da2a
  6fd789:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6fd78d:	48 8d 98 a8 03 00 00 	lea    rbx,[rax+0x3a8]
  6fd794:	8b 4d 18             	mov    ecx,DWORD PTR [rbp+0x18]
  6fd797:	8b 55 84             	mov    edx,DWORD PTR [rbp-0x7c]
  6fd79a:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6fd79d:	41 b9 00 00 00 00    	mov    r9d,0x0
  6fd7a3:	41 89 c8             	mov    r8d,ecx
  6fd7a6:	8b 4d 10             	mov    ecx,DWORD PTR [rbp+0x10]
  6fd7a9:	89 c6                	mov    esi,eax
  6fd7ab:	48 89 df             	mov    rdi,rbx
  6fd7ae:	e8 ab 55 06 00       	call   762d5e
  6fd7b3:	85 c0                	test   eax,eax
  6fd7b5:	0f 9f c0             	setg   al
  6fd7b8:	84 c0                	test   al,al
  6fd7ba:	74 2d                	je     6fd7e9
  6fd7bc:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  6fd7c0:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  6fd7c4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6fd7c8:	48 89 ce             	mov    rsi,rcx
  6fd7cb:	48 89 c7             	mov    rdi,rax
  6fd7ce:	e8 15 f9 ff ff       	call   6fd0e8
  6fd7d3:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6fd7d6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6fd7da:	89 d6                	mov    esi,edx
  6fd7dc:	48 89 c7             	mov    rdi,rax
  6fd7df:	e8 f9 c2 37 00       	call   a79add
  6fd7e4:	e9 f3 00 00 00       	jmp    6fd8dc
  6fd7e9:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6fd7ed:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  6fd7f1:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6fd7f4:	48 98                	cdqe
  6fd7f6:	48 69 c0 e8 06 00 00 	imul   rax,rax,0x6e8
  6fd7fd:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6fd801:	48 89 c7             	mov    rdi,rax
  6fd804:	e8 47 f7 04 00       	call   74cf50
  6fd809:	85 c0                	test   eax,eax
  6fd80b:	0f 95 c0             	setne  al
  6fd80e:	84 c0                	test   al,al
  6fd810:	74 67                	je     6fd879
  6fd812:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  6fd815:	89 c2                	mov    edx,eax
  6fd817:	c1 fa 1f             	sar    edx,0x1f
  6fd81a:	f7 7d 88             	idiv   DWORD PTR [rbp-0x78]
  6fd81d:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  6fd820:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6fd824:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  6fd82b:	98                   	cwde
  6fd82c:	0f af 45 e8          	imul   eax,DWORD PTR [rbp-0x18]
  6fd830:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  6fd834:	0f b7 92 8a 00 00 00 	movzx  edx,WORD PTR [rdx+0x8a]
  6fd83b:	0f bf d2             	movsx  edx,dx
  6fd83e:	89 95 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],edx
  6fd844:	89 c2                	mov    edx,eax
  6fd846:	c1 fa 1f             	sar    edx,0x1f
  6fd849:	f7 bd 7c ff ff ff    	idiv   DWORD PTR [rbp-0x84]
  6fd84f:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6fd852:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  6fd855:	2b 45 ec             	sub    eax,DWORD PTR [rbp-0x14]
  6fd858:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  6fd85b:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  6fd85e:	85 c0                	test   eax,eax
  6fd860:	7e 17                	jle    6fd879
  6fd862:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  6fd866:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  6fd86a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6fd86e:	48 89 ce             	mov    rsi,rcx
  6fd871:	48 89 c7             	mov    rdi,rax
  6fd874:	e8 6f f8 ff ff       	call   6fd0e8
  6fd879:	e8 ca 00 59 00       	call   c8d948
  6fd87e:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  6fd882:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  6fd886:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  6fd88d:	00 
  6fd88e:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  6fd895:	00 
  6fd896:	49 89 c9             	mov    r9,rcx
  6fd899:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  6fd89f:	48 89 d1             	mov    rcx,rdx
  6fd8a2:	48 8d 15 08 8a cd 00 	lea    rdx,[rip+0xcd8a08]        # 13d62b1
  6fd8a9:	be 01 00 00 00       	mov    esi,0x1
  6fd8ae:	48 89 c7             	mov    rdi,rax
  6fd8b1:	e8 74 01 59 00       	call   c8da2a
  6fd8b6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6fd8ba:	48 89 c7             	mov    rdi,rax
  6fd8bd:	e8 1a c6 db ff       	call   4b9edc
  6fd8c2:	ba 00 00 00 00       	mov    edx,0x0
  6fd8c7:	89 c6                	mov    esi,eax
  6fd8c9:	48 8b 05 f8 0b 79 01 	mov    rax,QWORD PTR [rip+0x1790bf8]        # 1e8e4c8
  6fd8d0:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  6fd8d7:	e8 3c c5 07 00       	call   779e18
  6fd8dc:	b8 01 00 00 00       	mov    eax,0x1
  6fd8e1:	48 81 c4 98 00 00 00 	add    rsp,0x98
  6fd8e8:	5b                   	pop    rbx
  6fd8e9:	c9                   	leave
  6fd8ea:	c3                   	ret
