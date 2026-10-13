Disassembly of section .text:

000000000049c282:
  49c282:	55                   	push   rbp
  49c283:	48 89 e5             	mov    rbp,rsp
  49c286:	53                   	push   rbx
  49c287:	48 83 ec 38          	sub    rsp,0x38
  49c28b:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  49c28f:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  49c293:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  49c297:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  49c29e:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  49c2a3:	75 0a                	jne    49c2af
  49c2a5:	b8 00 00 00 00       	mov    eax,0x0
  49c2aa:	e9 9b 02 00 00       	jmp    49c54a
  49c2af:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  49c2b3:	48 83 c0 18          	add    rax,0x18
  49c2b7:	be 01 00 00 00       	mov    esi,0x1
  49c2bc:	48 89 c7             	mov    rdi,rax
  49c2bf:	e8 c2 50 ac 00       	call   f61386
  49c2c4:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  49c2c7:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  49c2cb:	75 51                	jne    49c31e
  49c2cd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  49c2d1:	48 83 c0 18          	add    rax,0x18
  49c2d5:	48 89 c7             	mov    rdi,rax
  49c2d8:	e8 57 64 00 00       	call   4a2734
  49c2dd:	89 c1                	mov    ecx,eax
  49c2df:	ba b8 cd 35 01       	mov    edx,0x135cdb8
  49c2e4:	be 08 c7 35 01       	mov    esi,0x135c708
  49c2e9:	bf 04 00 00 00       	mov    edi,0x4
  49c2ee:	b8 00 00 00 00       	mov    eax,0x0
  49c2f3:	e8 a4 3f ac 00       	call   f6029c
  49c2f8:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  49c2fc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  49c2ff:	48 83 c0 50          	add    rax,0x50
  49c303:	48 8b 00             	mov    rax,QWORD PTR [rax]
  49c306:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  49c30a:	be 3f 42 0f 00       	mov    esi,0xf423f
  49c30f:	48 89 d7             	mov    rdi,rdx
  49c312:	ff d0                	call   rax
  49c314:	b8 00 00 00 00       	mov    eax,0x0
  49c319:	e9 2c 02 00 00       	jmp    49c54a
  49c31e:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  49c321:	8d 50 ff             	lea    edx,[rax-0x1]
  49c324:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  49c328:	89 10                	mov    DWORD PTR [rax],edx
  49c32a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  49c32e:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49c331:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  49c335:	8b 00                	mov    eax,DWORD PTR [rax]
  49c337:	48 98                	cdqe
  49c339:	48 c1 e0 03          	shl    rax,0x3
  49c33d:	48 89 c1             	mov    rcx,rax
  49c340:	48 c1 e1 04          	shl    rcx,0x4
  49c344:	48 01 c8             	add    rax,rcx
  49c347:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49c34b:	c7 40 60 00 00 00 00 	mov    DWORD PTR [rax+0x60],0x0
  49c352:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  49c356:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49c359:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  49c35d:	8b 00                	mov    eax,DWORD PTR [rax]
  49c35f:	48 98                	cdqe
  49c361:	48 c1 e0 03          	shl    rax,0x3
  49c365:	48 89 c1             	mov    rcx,rax
  49c368:	48 c1 e1 04          	shl    rcx,0x4
  49c36c:	48 01 c8             	add    rax,rcx
  49c36f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49c373:	c7 40 5c 00 00 00 00 	mov    DWORD PTR [rax+0x5c],0x0
  49c37a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  49c37e:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49c381:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  49c385:	8b 00                	mov    eax,DWORD PTR [rax]
  49c387:	48 98                	cdqe
  49c389:	48 c1 e0 03          	shl    rax,0x3
  49c38d:	48 89 c1             	mov    rcx,rax
  49c390:	48 c1 e1 04          	shl    rcx,0x4
  49c394:	48 01 c8             	add    rax,rcx
  49c397:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49c39b:	c7 40 68 00 00 00 00 	mov    DWORD PTR [rax+0x68],0x0
  49c3a2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  49c3a6:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49c3a9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  49c3ad:	8b 00                	mov    eax,DWORD PTR [rax]
  49c3af:	48 98                	cdqe
  49c3b1:	48 c1 e0 03          	shl    rax,0x3
  49c3b5:	48 89 c1             	mov    rcx,rax
  49c3b8:	48 c1 e1 04          	shl    rcx,0x4
  49c3bc:	48 01 c8             	add    rax,rcx
  49c3bf:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49c3c3:	c7 40 38 00 00 00 00 	mov    DWORD PTR [rax+0x38],0x0
  49c3ca:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  49c3ce:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49c3d1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  49c3d5:	8b 00                	mov    eax,DWORD PTR [rax]
  49c3d7:	48 98                	cdqe
  49c3d9:	48 c1 e0 03          	shl    rax,0x3
  49c3dd:	48 89 c1             	mov    rcx,rax
  49c3e0:	48 c1 e1 04          	shl    rcx,0x4
  49c3e4:	48 01 c8             	add    rax,rcx
  49c3e7:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  49c3eb:	bf 00 b9 f5 01       	mov    edi,0x1f5b900
  49c3f0:	e8 01 af fd ff       	call   4772f6
  49c3f5:	83 c0 5a             	add    eax,0x5a
  49c3f8:	89 43 48             	mov    DWORD PTR [rbx+0x48],eax
  49c3fb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  49c3ff:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49c402:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  49c406:	8b 00                	mov    eax,DWORD PTR [rax]
  49c408:	48 98                	cdqe
  49c40a:	48 c1 e0 03          	shl    rax,0x3
  49c40e:	48 89 c1             	mov    rcx,rax
  49c411:	48 c1 e1 04          	shl    rcx,0x4
  49c415:	48 01 c8             	add    rax,rcx
  49c418:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49c41c:	c7 40 4c 05 00 00 00 	mov    DWORD PTR [rax+0x4c],0x5
  49c423:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  49c427:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49c42a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  49c42e:	8b 00                	mov    eax,DWORD PTR [rax]
  49c430:	48 98                	cdqe
  49c432:	48 c1 e0 03          	shl    rax,0x3
  49c436:	48 89 c1             	mov    rcx,rax
  49c439:	48 c1 e1 04          	shl    rcx,0x4
  49c43d:	48 01 c8             	add    rax,rcx
  49c440:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49c444:	c7 40 50 00 00 00 00 	mov    DWORD PTR [rax+0x50],0x0
  49c44b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  49c44f:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49c452:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  49c456:	8b 00                	mov    eax,DWORD PTR [rax]
  49c458:	48 98                	cdqe
  49c45a:	48 c1 e0 03          	shl    rax,0x3
  49c45e:	48 89 c1             	mov    rcx,rax
  49c461:	48 c1 e1 04          	shl    rcx,0x4
  49c465:	48 01 c8             	add    rax,rcx
  49c468:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49c46c:	48 c7 40 40 00 00 00 	mov    QWORD PTR [rax+0x40],0x0
  49c473:	00 
  49c474:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  49c478:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49c47b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  49c47f:	8b 00                	mov    eax,DWORD PTR [rax]
  49c481:	48 98                	cdqe
  49c483:	48 c1 e0 03          	shl    rax,0x3
  49c487:	48 89 c1             	mov    rcx,rax
  49c48a:	48 c1 e1 04          	shl    rcx,0x4
  49c48e:	48 01 c8             	add    rax,rcx
  49c491:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49c495:	c7 40 54 00 00 00 00 	mov    DWORD PTR [rax+0x54],0x0
  49c49c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  49c4a0:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49c4a3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  49c4a7:	8b 00                	mov    eax,DWORD PTR [rax]
  49c4a9:	48 98                	cdqe
  49c4ab:	48 c1 e0 03          	shl    rax,0x3
  49c4af:	48 89 c1             	mov    rcx,rax
  49c4b2:	48 c1 e1 04          	shl    rcx,0x4
  49c4b6:	48 01 c8             	add    rax,rcx
  49c4b9:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49c4bd:	c7 40 58 00 00 00 00 	mov    DWORD PTR [rax+0x58],0x0
  49c4c4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  49c4c8:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49c4cb:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  49c4cf:	8b 00                	mov    eax,DWORD PTR [rax]
  49c4d1:	48 98                	cdqe
  49c4d3:	48 c1 e0 03          	shl    rax,0x3
  49c4d7:	48 89 c1             	mov    rcx,rax
  49c4da:	48 c1 e1 04          	shl    rcx,0x4
  49c4de:	48 01 c8             	add    rax,rcx
  49c4e1:	48 01 c2             	add    rdx,rax
  49c4e4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  49c4e8:	48 89 02             	mov    QWORD PTR [rdx],rax
  49c4eb:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  49c4ef:	48 8b 00             	mov    rax,QWORD PTR [rax]
  49c4f2:	48 83 c0 50          	add    rax,0x50
  49c4f6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  49c4f9:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  49c4fd:	8b 12                	mov    edx,DWORD PTR [rdx]
  49c4ff:	48 63 d2             	movsxd rdx,edx
  49c502:	48 89 d1             	mov    rcx,rdx
  49c505:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  49c509:	48 89 ce             	mov    rsi,rcx
  49c50c:	48 89 d7             	mov    rdi,rdx
  49c50f:	ff d0                	call   rax
  49c511:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  49c515:	8b 00                	mov    eax,DWORD PTR [rax]
  49c517:	89 c6                	mov    esi,eax
  49c519:	bf 00 58 f6 01       	mov    edi,0x1f65800
  49c51e:	e8 5b 9e fe ff       	call   48637e
  49c523:	48 89 c2             	mov    rdx,rax
  49c526:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  49c52a:	8b 00                	mov    eax,DWORD PTR [rax]
  49c52c:	48 89 d1             	mov    rcx,rdx
  49c52f:	89 c2                	mov    edx,eax
  49c531:	be 38 c7 35 01       	mov    esi,0x135c738
  49c536:	bf 06 00 00 00       	mov    edi,0x6
  49c53b:	b8 00 00 00 00       	mov    eax,0x0
  49c540:	e8 57 3d ac 00       	call   f6029c
  49c545:	b8 01 00 00 00       	mov    eax,0x1
  49c54a:	48 83 c4 38          	add    rsp,0x38
  49c54e:	5b                   	pop    rbx
  49c54f:	c9                   	leave
  49c550:	c3                   	ret
