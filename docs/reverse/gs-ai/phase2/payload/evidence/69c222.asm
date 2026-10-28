
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000069c222:
  69c222:	55                   	push   rbp
  69c223:	48 89 e5             	mov    rbp,rsp
  69c226:	48 83 ec 70          	sub    rsp,0x70
  69c22a:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  69c22e:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  69c232:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  69c236:	89 4d a4             	mov    DWORD PTR [rbp-0x5c],ecx
  69c239:	4c 89 45 98          	mov    QWORD PTR [rbp-0x68],r8
  69c23d:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  69c241:	8b 00                	mov    eax,DWORD PTR [rax]
  69c243:	85 c0                	test   eax,eax
  69c245:	0f 88 cd 01 00 00    	js     69c418
  69c24b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  69c24f:	8b 00                	mov    eax,DWORD PTR [rax]
  69c251:	85 c0                	test   eax,eax
  69c253:	0f 88 bf 01 00 00    	js     69c418
  69c259:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  69c25d:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  69c260:	83 f8 01             	cmp    eax,0x1
  69c263:	0f 84 a0 01 00 00    	je     69c409
  69c269:	83 f8 01             	cmp    eax,0x1
  69c26c:	7f 09                	jg     69c277
  69c26e:	85 c0                	test   eax,eax
  69c270:	74 16                	je     69c288
  69c272:	e9 99 05 00 00       	jmp    69c810
  69c277:	83 f8 02             	cmp    eax,0x2
  69c27a:	0f 84 d0 00 00 00    	je     69c350
  69c280:	83 f8 03             	cmp    eax,0x3
  69c283:	e9 88 05 00 00       	jmp    69c810
  69c288:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  69c28b:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  69c28f:	48 63 d0             	movsxd rdx,eax
  69c292:	48 89 d0             	mov    rax,rdx
  69c295:	48 c1 e0 02          	shl    rax,0x2
  69c299:	48 01 d0             	add    rax,rdx
  69c29c:	48 01 c0             	add    rax,rax
  69c29f:	48 01 d0             	add    rax,rdx
  69c2a2:	48 c1 e0 05          	shl    rax,0x5
  69c2a6:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69c2aa:	48 05 94 00 00 00    	add    rax,0x94
  69c2b0:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69c2b3:	83 e0 02             	and    eax,0x2
  69c2b6:	85 c0                	test   eax,eax
  69c2b8:	74 20                	je     69c2da
  69c2ba:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  69c2be:	c7 00 ff ff ff ff    	mov    DWORD PTR [rax],0xffffffff
  69c2c4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  69c2c8:	48 89 c7             	mov    rdi,rax
  69c2cb:	e8 fa db e1 ff       	call   4b9eca
  69c2d0:	89 c2                	mov    edx,eax
  69c2d2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  69c2d6:	89 10                	mov    DWORD PTR [rax],edx
  69c2d8:	eb 71                	jmp    69c34b
  69c2da:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  69c2dd:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  69c2e1:	48 63 d0             	movsxd rdx,eax
  69c2e4:	48 89 d0             	mov    rax,rdx
  69c2e7:	48 c1 e0 02          	shl    rax,0x2
  69c2eb:	48 01 d0             	add    rax,rdx
  69c2ee:	48 01 c0             	add    rax,rax
  69c2f1:	48 01 d0             	add    rax,rdx
  69c2f4:	48 c1 e0 05          	shl    rax,0x5
  69c2f8:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69c2fc:	48 05 94 00 00 00    	add    rax,0x94
  69c302:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69c305:	25 00 00 08 00       	and    eax,0x80000
  69c30a:	85 c0                	test   eax,eax
  69c30c:	0f 84 e2 04 00 00    	je     69c7f4
  69c312:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  69c316:	48 89 c7             	mov    rdi,rax
  69c319:	e8 de 23 f3 ff       	call   5ce6fc
  69c31e:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  69c322:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  69c327:	0f 84 ca 04 00 00    	je     69c7f7
  69c32d:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  69c331:	c7 00 ff ff ff ff    	mov    DWORD PTR [rax],0xffffffff
  69c337:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  69c33b:	48 89 c7             	mov    rdi,rax
  69c33e:	e8 87 db e1 ff       	call   4b9eca
  69c343:	89 c2                	mov    edx,eax
  69c345:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  69c349:	89 10                	mov    DWORD PTR [rax],edx
  69c34b:	e9 c3 00 00 00       	jmp    69c413
  69c350:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  69c353:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  69c357:	48 63 d0             	movsxd rdx,eax
  69c35a:	48 89 d0             	mov    rax,rdx
  69c35d:	48 c1 e0 02          	shl    rax,0x2
  69c361:	48 01 d0             	add    rax,rdx
  69c364:	48 01 c0             	add    rax,rax
  69c367:	48 01 d0             	add    rax,rdx
  69c36a:	48 c1 e0 05          	shl    rax,0x5
  69c36e:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69c372:	48 05 94 00 00 00    	add    rax,0x94
  69c378:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69c37b:	83 f8 02             	cmp    eax,0x2
  69c37e:	75 20                	jne    69c3a0
  69c380:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  69c384:	c7 00 ff ff ff ff    	mov    DWORD PTR [rax],0xffffffff
  69c38a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  69c38e:	48 89 c7             	mov    rdi,rax
  69c391:	e8 34 db e1 ff       	call   4b9eca
  69c396:	89 c2                	mov    edx,eax
  69c398:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  69c39c:	89 10                	mov    DWORD PTR [rax],edx
  69c39e:	eb 67                	jmp    69c407
  69c3a0:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  69c3a3:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  69c3a7:	48 63 d0             	movsxd rdx,eax
  69c3aa:	48 89 d0             	mov    rax,rdx
  69c3ad:	48 c1 e0 02          	shl    rax,0x2
  69c3b1:	48 01 d0             	add    rax,rdx
  69c3b4:	48 01 c0             	add    rax,rax
  69c3b7:	48 01 d0             	add    rax,rdx
  69c3ba:	48 c1 e0 05          	shl    rax,0x5
  69c3be:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69c3c2:	48 05 94 00 00 00    	add    rax,0x94
  69c3c8:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69c3cb:	3d 00 00 08 00       	cmp    eax,0x80000
  69c3d0:	75 35                	jne    69c407
  69c3d2:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  69c3d6:	48 89 c7             	mov    rdi,rax
  69c3d9:	e8 1e 23 f3 ff       	call   5ce6fc
  69c3de:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  69c3e2:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  69c3e7:	74 1e                	je     69c407
  69c3e9:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  69c3ed:	c7 00 ff ff ff ff    	mov    DWORD PTR [rax],0xffffffff
  69c3f3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  69c3f7:	48 89 c7             	mov    rdi,rax
  69c3fa:	e8 cb da e1 ff       	call   4b9eca
  69c3ff:	89 c2                	mov    edx,eax
  69c401:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  69c405:	89 10                	mov    DWORD PTR [rax],edx
  69c407:	eb 0a                	jmp    69c413
  69c409:	b8 01 00 00 00       	mov    eax,0x1
  69c40e:	e9 02 04 00 00       	jmp    69c815
  69c413:	e9 d5 03 00 00       	jmp    69c7ed
  69c418:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  69c41c:	8b 00                	mov    eax,DWORD PTR [rax]
  69c41e:	83 f8 ff             	cmp    eax,0xffffffff
  69c421:	0f 85 67 01 00 00    	jne    69c58e
  69c427:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  69c42b:	8b 00                	mov    eax,DWORD PTR [rax]
  69c42d:	89 c1                	mov    ecx,eax
  69c42f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  69c433:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  69c436:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  69c43a:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  69c43d:	89 c6                	mov    esi,eax
  69c43f:	48 8b 05 a2 05 7f 01 	mov    rax,QWORD PTR [rip+0x17f05a2]        # 1e8c9e8
  69c446:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  69c44d:	e8 b8 4f fa ff       	call   64140a
  69c452:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  69c455:	48 8b 05 6c 20 7f 01 	mov    rax,QWORD PTR [rip+0x17f206c]        # 1e8e4c8
  69c45c:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  69c463:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  69c466:	89 d6                	mov    esi,edx
  69c468:	48 89 c7             	mov    rdi,rax
  69c46b:	e8 be ef e1 ff       	call   4bb42e
  69c470:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  69c474:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  69c478:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  69c47b:	83 f8 01             	cmp    eax,0x1
  69c47e:	0f 84 e2 00 00 00    	je     69c566
  69c484:	83 f8 01             	cmp    eax,0x1
  69c487:	7f 09                	jg     69c492
  69c489:	85 c0                	test   eax,eax
  69c48b:	74 12                	je     69c49f
  69c48d:	e9 7e 03 00 00       	jmp    69c810
  69c492:	83 f8 02             	cmp    eax,0x2
  69c495:	74 08                	je     69c49f
  69c497:	83 f8 03             	cmp    eax,0x3
  69c49a:	e9 71 03 00 00       	jmp    69c810
  69c49f:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  69c4a2:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  69c4a6:	48 63 d0             	movsxd rdx,eax
  69c4a9:	48 89 d0             	mov    rax,rdx
  69c4ac:	48 c1 e0 02          	shl    rax,0x2
  69c4b0:	48 01 d0             	add    rax,rdx
  69c4b3:	48 01 c0             	add    rax,rax
  69c4b6:	48 01 d0             	add    rax,rdx
  69c4b9:	48 c1 e0 05          	shl    rax,0x5
  69c4bd:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69c4c1:	48 05 94 00 00 00    	add    rax,0x94
  69c4c7:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69c4ca:	83 f8 02             	cmp    eax,0x2
  69c4cd:	75 23                	jne    69c4f2
  69c4cf:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  69c4d3:	c7 00 ff ff ff ff    	mov    DWORD PTR [rax],0xffffffff
  69c4d9:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  69c4dd:	48 89 c7             	mov    rdi,rax
  69c4e0:	e8 e5 d9 e1 ff       	call   4b9eca
  69c4e5:	89 c2                	mov    edx,eax
  69c4e7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  69c4eb:	89 10                	mov    DWORD PTR [rax],edx
  69c4ed:	e9 fb 02 00 00       	jmp    69c7ed
  69c4f2:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  69c4f5:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  69c4f9:	48 63 d0             	movsxd rdx,eax
  69c4fc:	48 89 d0             	mov    rax,rdx
  69c4ff:	48 c1 e0 02          	shl    rax,0x2
  69c503:	48 01 d0             	add    rax,rdx
  69c506:	48 01 c0             	add    rax,rax
  69c509:	48 01 d0             	add    rax,rdx
  69c50c:	48 c1 e0 05          	shl    rax,0x5
  69c510:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69c514:	48 05 94 00 00 00    	add    rax,0x94
  69c51a:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69c51d:	3d 00 00 08 00       	cmp    eax,0x80000
  69c522:	0f 85 c4 02 00 00    	jne    69c7ec
  69c528:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  69c52c:	48 89 c7             	mov    rdi,rax
  69c52f:	e8 c8 21 f3 ff       	call   5ce6fc
  69c534:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  69c538:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  69c53d:	0f 84 b7 02 00 00    	je     69c7fa
  69c543:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  69c547:	c7 00 ff ff ff ff    	mov    DWORD PTR [rax],0xffffffff
  69c54d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69c551:	48 89 c7             	mov    rdi,rax
  69c554:	e8 71 d9 e1 ff       	call   4b9eca
  69c559:	89 c2                	mov    edx,eax
  69c55b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  69c55f:	89 10                	mov    DWORD PTR [rax],edx
  69c561:	e9 87 02 00 00       	jmp    69c7ed
  69c566:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  69c56b:	0f 84 8c 02 00 00    	je     69c7fd
  69c571:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  69c575:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  69c579:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  69c57d:	48 89 ce             	mov    rsi,rcx
  69c580:	48 89 c7             	mov    rdi,rax
  69c583:	e8 02 37 f6 ff       	call   5ffc8a
  69c588:	90                   	nop
  69c589:	e9 5f 02 00 00       	jmp    69c7ed
  69c58e:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  69c592:	8b 00                	mov    eax,DWORD PTR [rax]
  69c594:	83 f8 fe             	cmp    eax,0xfffffffe
  69c597:	0f 85 63 02 00 00    	jne    69c800
  69c59d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  69c5a1:	8b 00                	mov    eax,DWORD PTR [rax]
  69c5a3:	89 c6                	mov    esi,eax
  69c5a5:	48 8b 05 54 1a 7f 01 	mov    rax,QWORD PTR [rip+0x17f1a54]        # 1e8e000
  69c5ac:	48 89 c7             	mov    rdi,rax
  69c5af:	e8 f4 b2 f3 ff       	call   5d78a8
  69c5b4:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  69c5b7:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  69c5bb:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  69c5be:	83 f8 01             	cmp    eax,0x1
  69c5c1:	0f 84 e1 01 00 00    	je     69c7a8
  69c5c7:	83 f8 02             	cmp    eax,0x2
  69c5ca:	0f 84 d3 00 00 00    	je     69c6a3
  69c5d0:	85 c0                	test   eax,eax
  69c5d2:	0f 85 2b 02 00 00    	jne    69c803
  69c5d8:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  69c5db:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  69c5df:	48 63 d0             	movsxd rdx,eax
  69c5e2:	48 89 d0             	mov    rax,rdx
  69c5e5:	48 c1 e0 02          	shl    rax,0x2
  69c5e9:	48 01 d0             	add    rax,rdx
  69c5ec:	48 01 c0             	add    rax,rax
  69c5ef:	48 01 d0             	add    rax,rdx
  69c5f2:	48 c1 e0 05          	shl    rax,0x5
  69c5f6:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69c5fa:	48 05 94 00 00 00    	add    rax,0x94
  69c600:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69c603:	83 e0 02             	and    eax,0x2
  69c606:	85 c0                	test   eax,eax
  69c608:	74 23                	je     69c62d
  69c60a:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  69c60e:	c7 00 ff ff ff ff    	mov    DWORD PTR [rax],0xffffffff
  69c614:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  69c618:	48 89 c7             	mov    rdi,rax
  69c61b:	e8 aa d8 e1 ff       	call   4b9eca
  69c620:	89 c2                	mov    edx,eax
  69c622:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  69c626:	89 10                	mov    DWORD PTR [rax],edx
  69c628:	e9 c0 01 00 00       	jmp    69c7ed
  69c62d:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  69c630:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  69c634:	48 63 d0             	movsxd rdx,eax
  69c637:	48 89 d0             	mov    rax,rdx
  69c63a:	48 c1 e0 02          	shl    rax,0x2
  69c63e:	48 01 d0             	add    rax,rdx
  69c641:	48 01 c0             	add    rax,rax
  69c644:	48 01 d0             	add    rax,rdx
  69c647:	48 c1 e0 05          	shl    rax,0x5
  69c64b:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69c64f:	48 05 94 00 00 00    	add    rax,0x94
  69c655:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69c658:	25 00 00 08 00       	and    eax,0x80000
  69c65d:	85 c0                	test   eax,eax
  69c65f:	0f 84 a1 01 00 00    	je     69c806
  69c665:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  69c669:	48 89 c7             	mov    rdi,rax
  69c66c:	e8 8b 20 f3 ff       	call   5ce6fc
  69c671:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  69c675:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  69c67a:	0f 84 89 01 00 00    	je     69c809
  69c680:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  69c684:	c7 00 ff ff ff ff    	mov    DWORD PTR [rax],0xffffffff
  69c68a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  69c68e:	48 89 c7             	mov    rdi,rax
  69c691:	e8 34 d8 e1 ff       	call   4b9eca
  69c696:	89 c2                	mov    edx,eax
  69c698:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  69c69c:	89 10                	mov    DWORD PTR [rax],edx
  69c69e:	e9 4a 01 00 00       	jmp    69c7ed
  69c6a3:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  69c6a6:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  69c6aa:	48 63 d0             	movsxd rdx,eax
  69c6ad:	48 89 d0             	mov    rax,rdx
  69c6b0:	48 c1 e0 02          	shl    rax,0x2
  69c6b4:	48 01 d0             	add    rax,rdx
  69c6b7:	48 01 c0             	add    rax,rax
  69c6ba:	48 01 d0             	add    rax,rdx
  69c6bd:	48 c1 e0 05          	shl    rax,0x5
  69c6c1:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69c6c5:	48 05 94 00 00 00    	add    rax,0x94
  69c6cb:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69c6ce:	83 f8 02             	cmp    eax,0x2
  69c6d1:	75 23                	jne    69c6f6
  69c6d3:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  69c6d7:	c7 00 ff ff ff ff    	mov    DWORD PTR [rax],0xffffffff
  69c6dd:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  69c6e1:	48 89 c7             	mov    rdi,rax
  69c6e4:	e8 e1 d7 e1 ff       	call   4b9eca
  69c6e9:	89 c2                	mov    edx,eax
  69c6eb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  69c6ef:	89 10                	mov    DWORD PTR [rax],edx
  69c6f1:	e9 f7 00 00 00       	jmp    69c7ed
  69c6f6:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  69c6f9:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  69c6fd:	48 63 d0             	movsxd rdx,eax
  69c700:	48 89 d0             	mov    rax,rdx
  69c703:	48 c1 e0 02          	shl    rax,0x2
  69c707:	48 01 d0             	add    rax,rdx
  69c70a:	48 01 c0             	add    rax,rax
  69c70d:	48 01 d0             	add    rax,rdx
  69c710:	48 c1 e0 05          	shl    rax,0x5
  69c714:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69c718:	48 05 94 00 00 00    	add    rax,0x94
  69c71e:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69c721:	3d 00 00 08 00       	cmp    eax,0x80000
  69c726:	75 3a                	jne    69c762
  69c728:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  69c72c:	48 89 c7             	mov    rdi,rax
  69c72f:	e8 c8 1f f3 ff       	call   5ce6fc
  69c734:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  69c738:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  69c73d:	74 23                	je     69c762
  69c73f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  69c743:	c7 00 ff ff ff ff    	mov    DWORD PTR [rax],0xffffffff
  69c749:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  69c74d:	48 89 c7             	mov    rdi,rax
  69c750:	e8 75 d7 e1 ff       	call   4b9eca
  69c755:	89 c2                	mov    edx,eax
  69c757:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  69c75b:	89 10                	mov    DWORD PTR [rax],edx
  69c75d:	e9 8b 00 00 00       	jmp    69c7ed
  69c762:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  69c766:	0f 8e a0 00 00 00    	jle    69c80c
  69c76c:	48 8b 05 8d 18 7f 01 	mov    rax,QWORD PTR [rip+0x17f188d]        # 1e8e000
  69c773:	48 89 c7             	mov    rdi,rax
  69c776:	e8 57 b1 f3 ff       	call   5d78d2
  69c77b:	48 89 c1             	mov    rcx,rax
  69c77e:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69c781:	48 63 d0             	movsxd rdx,eax
  69c784:	48 89 d0             	mov    rax,rdx
  69c787:	48 c1 e0 03          	shl    rax,0x3
  69c78b:	48 01 d0             	add    rax,rdx
  69c78e:	48 c1 e0 05          	shl    rax,0x5
  69c792:	48 01 c1             	add    rcx,rax
  69c795:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  69c799:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  69c79d:	48 89 c6             	mov    rsi,rax
  69c7a0:	48 89 cf             	mov    rdi,rcx
  69c7a3:	e8 0c b3 f3 ff       	call   5d7ab4
  69c7a8:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  69c7ac:	7e 61                	jle    69c80f
  69c7ae:	48 8b 05 4b 18 7f 01 	mov    rax,QWORD PTR [rip+0x17f184b]        # 1e8e000
  69c7b5:	48 89 c7             	mov    rdi,rax
  69c7b8:	e8 15 b1 f3 ff       	call   5d78d2
  69c7bd:	48 89 c1             	mov    rcx,rax
  69c7c0:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69c7c3:	48 63 d0             	movsxd rdx,eax
  69c7c6:	48 89 d0             	mov    rax,rdx
  69c7c9:	48 c1 e0 03          	shl    rax,0x3
  69c7cd:	48 01 d0             	add    rax,rdx
  69c7d0:	48 c1 e0 05          	shl    rax,0x5
  69c7d4:	48 01 c1             	add    rcx,rax
  69c7d7:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  69c7db:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  69c7df:	48 89 c6             	mov    rsi,rax
  69c7e2:	48 89 cf             	mov    rdi,rcx
  69c7e5:	e8 ca b2 f3 ff       	call   5d7ab4
  69c7ea:	eb 01                	jmp    69c7ed
  69c7ec:	90                   	nop
  69c7ed:	b8 01 00 00 00       	mov    eax,0x1
  69c7f2:	eb 21                	jmp    69c815
  69c7f4:	90                   	nop
  69c7f5:	eb 19                	jmp    69c810
  69c7f7:	90                   	nop
  69c7f8:	eb 16                	jmp    69c810
  69c7fa:	90                   	nop
  69c7fb:	eb 13                	jmp    69c810
  69c7fd:	90                   	nop
  69c7fe:	eb 10                	jmp    69c810
  69c800:	90                   	nop
  69c801:	eb 0d                	jmp    69c810
  69c803:	90                   	nop
  69c804:	eb 0a                	jmp    69c810
  69c806:	90                   	nop
  69c807:	eb 07                	jmp    69c810
  69c809:	90                   	nop
  69c80a:	eb 04                	jmp    69c810
  69c80c:	90                   	nop
  69c80d:	eb 01                	jmp    69c810
  69c80f:	90                   	nop
  69c810:	b8 00 00 00 00       	mov    eax,0x0
  69c815:	c9                   	leave
  69c816:	c3                   	ret
