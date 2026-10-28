
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006a6200:
  6a6200:	55                   	push   rbp
  6a6201:	48 89 e5             	mov    rbp,rsp
  6a6204:	41 54                	push   r12
  6a6206:	53                   	push   rbx
  6a6207:	48 81 ec e0 03 00 00 	sub    rsp,0x3e0
  6a620e:	48 89 bd 38 fc ff ff 	mov    QWORD PTR [rbp-0x3c8],rdi
  6a6215:	48 89 b5 30 fc ff ff 	mov    QWORD PTR [rbp-0x3d0],rsi
  6a621c:	89 95 2c fc ff ff    	mov    DWORD PTR [rbp-0x3d4],edx
  6a6222:	89 8d 28 fc ff ff    	mov    DWORD PTR [rbp-0x3d8],ecx
  6a6228:	83 bd 28 fc ff ff 01 	cmp    DWORD PTR [rbp-0x3d8],0x1
  6a622f:	0f 8e 00 0f 00 00    	jle    6a7135
  6a6235:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a623c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a623f:	48 83 c0 48          	add    rax,0x48
  6a6243:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6a6246:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a624c:	48 63 d0             	movsxd rdx,eax
  6a624f:	48 89 d0             	mov    rax,rdx
  6a6252:	48 c1 e0 02          	shl    rax,0x2
  6a6256:	48 01 d0             	add    rax,rdx
  6a6259:	48 01 c0             	add    rax,rax
  6a625c:	48 01 d0             	add    rax,rdx
  6a625f:	48 c1 e0 05          	shl    rax,0x5
  6a6263:	48 05 94 00 00 00    	add    rax,0x94
  6a6269:	48 03 85 38 fc ff ff 	add    rax,QWORD PTR [rbp-0x3c8]
  6a6270:	48 8d 50 08          	lea    rdx,[rax+0x8]
  6a6274:	8b b5 28 fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d8]
  6a627a:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6281:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a6287:	49 89 d0             	mov    r8,rdx
  6a628a:	b9 00 00 00 00       	mov    ecx,0x0
  6a628f:	48 8d 15 9a e0 d0 00 	lea    rdx,[rip+0xd0e09a]        # 13b4330
  6a6296:	48 89 c7             	mov    rdi,rax
  6a6299:	ff d3                	call   rbx
  6a629b:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a62a2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a62a5:	48 83 c0 48          	add    rax,0x48
  6a62a9:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6a62ac:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a62b2:	48 63 d0             	movsxd rdx,eax
  6a62b5:	48 89 d0             	mov    rax,rdx
  6a62b8:	48 c1 e0 02          	shl    rax,0x2
  6a62bc:	48 01 d0             	add    rax,rdx
  6a62bf:	48 01 c0             	add    rax,rax
  6a62c2:	48 01 d0             	add    rax,rdx
  6a62c5:	48 c1 e0 05          	shl    rax,0x5
  6a62c9:	48 05 9c 00 00 00    	add    rax,0x9c
  6a62cf:	48 03 85 38 fc ff ff 	add    rax,QWORD PTR [rbp-0x3c8]
  6a62d6:	48 8d 50 08          	lea    rdx,[rax+0x8]
  6a62da:	8b b5 28 fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d8]
  6a62e0:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a62e7:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a62ed:	49 89 d0             	mov    r8,rdx
  6a62f0:	b9 00 00 00 00       	mov    ecx,0x0
  6a62f5:	48 8d 15 40 e0 d0 00 	lea    rdx,[rip+0xd0e040]        # 13b433c
  6a62fc:	48 89 c7             	mov    rdi,rax
  6a62ff:	ff d3                	call   rbx
  6a6301:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6308:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a630b:	48 83 c0 48          	add    rax,0x48
  6a630f:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6a6312:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6318:	48 63 d0             	movsxd rdx,eax
  6a631b:	48 89 d0             	mov    rax,rdx
  6a631e:	48 c1 e0 02          	shl    rax,0x2
  6a6322:	48 01 d0             	add    rax,rdx
  6a6325:	48 01 c0             	add    rax,rax
  6a6328:	48 01 d0             	add    rax,rdx
  6a632b:	48 c1 e0 05          	shl    rax,0x5
  6a632f:	48 05 d0 00 00 00    	add    rax,0xd0
  6a6335:	48 03 85 38 fc ff ff 	add    rax,QWORD PTR [rbp-0x3c8]
  6a633c:	48 8d 50 08          	lea    rdx,[rax+0x8]
  6a6340:	8b b5 28 fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6346:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a634d:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a6353:	49 89 d0             	mov    r8,rdx
  6a6356:	b9 00 00 00 00       	mov    ecx,0x0
  6a635b:	48 8d 15 e3 df d0 00 	lea    rdx,[rip+0xd0dfe3]        # 13b4345
  6a6362:	48 89 c7             	mov    rdi,rax
  6a6365:	ff d3                	call   rbx
  6a6367:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a636e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a6371:	48 83 c0 48          	add    rax,0x48
  6a6375:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6a6378:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a637e:	48 63 d0             	movsxd rdx,eax
  6a6381:	48 89 d0             	mov    rax,rdx
  6a6384:	48 c1 e0 02          	shl    rax,0x2
  6a6388:	48 01 d0             	add    rax,rdx
  6a638b:	48 01 c0             	add    rax,rax
  6a638e:	48 01 d0             	add    rax,rdx
  6a6391:	48 c1 e0 05          	shl    rax,0x5
  6a6395:	48 05 c8 00 00 00    	add    rax,0xc8
  6a639b:	48 03 85 38 fc ff ff 	add    rax,QWORD PTR [rbp-0x3c8]
  6a63a2:	48 8d 50 08          	lea    rdx,[rax+0x8]
  6a63a6:	8b b5 28 fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d8]
  6a63ac:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a63b3:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a63b9:	49 89 d0             	mov    r8,rdx
  6a63bc:	b9 64 00 00 00       	mov    ecx,0x64
  6a63c1:	48 8d 15 87 df d0 00 	lea    rdx,[rip+0xd0df87]        # 13b434f
  6a63c8:	48 89 c7             	mov    rdi,rax
  6a63cb:	ff d3                	call   rbx
  6a63cd:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a63d4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a63d7:	48 83 c0 48          	add    rax,0x48
  6a63db:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6a63de:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a63e4:	48 63 d0             	movsxd rdx,eax
  6a63e7:	48 89 d0             	mov    rax,rdx
  6a63ea:	48 c1 e0 02          	shl    rax,0x2
  6a63ee:	48 01 d0             	add    rax,rdx
  6a63f1:	48 01 c0             	add    rax,rax
  6a63f4:	48 01 d0             	add    rax,rdx
  6a63f7:	48 c1 e0 05          	shl    rax,0x5
  6a63fb:	48 05 d4 00 00 00    	add    rax,0xd4
  6a6401:	48 03 85 38 fc ff ff 	add    rax,QWORD PTR [rbp-0x3c8]
  6a6408:	48 8d 50 08          	lea    rdx,[rax+0x8]
  6a640c:	8b b5 28 fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6412:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6419:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a641f:	49 89 d0             	mov    r8,rdx
  6a6422:	b9 00 00 00 00       	mov    ecx,0x0
  6a6427:	48 8d 15 2c df d0 00 	lea    rdx,[rip+0xd0df2c]        # 13b435a
  6a642e:	48 89 c7             	mov    rdi,rax
  6a6431:	ff d3                	call   rbx
  6a6433:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a643a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a643d:	48 83 c0 48          	add    rax,0x48
  6a6441:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6a6444:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a644a:	48 63 d0             	movsxd rdx,eax
  6a644d:	48 89 d0             	mov    rax,rdx
  6a6450:	48 c1 e0 02          	shl    rax,0x2
  6a6454:	48 01 d0             	add    rax,rdx
  6a6457:	48 01 c0             	add    rax,rax
  6a645a:	48 01 d0             	add    rax,rdx
  6a645d:	48 c1 e0 05          	shl    rax,0x5
  6a6461:	48 05 cc 00 00 00    	add    rax,0xcc
  6a6467:	48 03 85 38 fc ff ff 	add    rax,QWORD PTR [rbp-0x3c8]
  6a646e:	48 8d 50 08          	lea    rdx,[rax+0x8]
  6a6472:	8b b5 28 fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6478:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a647f:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a6485:	49 89 d0             	mov    r8,rdx
  6a6488:	b9 64 00 00 00       	mov    ecx,0x64
  6a648d:	48 8d 15 d3 de d0 00 	lea    rdx,[rip+0xd0ded3]        # 13b4367
  6a6494:	48 89 c7             	mov    rdi,rax
  6a6497:	ff d3                	call   rbx
  6a6499:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a64a0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a64a3:	48 83 c0 48          	add    rax,0x48
  6a64a7:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6a64aa:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a64b0:	48 63 d0             	movsxd rdx,eax
  6a64b3:	48 89 d0             	mov    rax,rdx
  6a64b6:	48 c1 e0 02          	shl    rax,0x2
  6a64ba:	48 01 d0             	add    rax,rdx
  6a64bd:	48 01 c0             	add    rax,rax
  6a64c0:	48 01 d0             	add    rax,rdx
  6a64c3:	48 c1 e0 05          	shl    rax,0x5
  6a64c7:	48 05 e4 00 00 00    	add    rax,0xe4
  6a64cd:	48 03 85 38 fc ff ff 	add    rax,QWORD PTR [rbp-0x3c8]
  6a64d4:	48 8d 50 08          	lea    rdx,[rax+0x8]
  6a64d8:	8b b5 28 fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d8]
  6a64de:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a64e5:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a64eb:	49 89 d0             	mov    r8,rdx
  6a64ee:	b9 00 00 00 00       	mov    ecx,0x0
  6a64f3:	48 8d 15 7b de d0 00 	lea    rdx,[rip+0xd0de7b]        # 13b4375
  6a64fa:	48 89 c7             	mov    rdi,rax
  6a64fd:	ff d3                	call   rbx
  6a64ff:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6506:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a6509:	48 83 c0 48          	add    rax,0x48
  6a650d:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6a6510:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6516:	48 63 d0             	movsxd rdx,eax
  6a6519:	48 89 d0             	mov    rax,rdx
  6a651c:	48 c1 e0 02          	shl    rax,0x2
  6a6520:	48 01 d0             	add    rax,rdx
  6a6523:	48 01 c0             	add    rax,rax
  6a6526:	48 01 d0             	add    rax,rdx
  6a6529:	48 c1 e0 05          	shl    rax,0x5
  6a652d:	48 05 8c 01 00 00    	add    rax,0x18c
  6a6533:	48 03 85 38 fc ff ff 	add    rax,QWORD PTR [rbp-0x3c8]
  6a653a:	48 8d 50 08          	lea    rdx,[rax+0x8]
  6a653e:	8b b5 28 fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6544:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a654b:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a6551:	49 89 d0             	mov    r8,rdx
  6a6554:	b9 00 00 00 00       	mov    ecx,0x0
  6a6559:	48 8d 15 27 de d0 00 	lea    rdx,[rip+0xd0de27]        # 13b4387
  6a6560:	48 89 c7             	mov    rdi,rax
  6a6563:	ff d3                	call   rbx
  6a6565:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a656c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a656f:	48 83 c0 48          	add    rax,0x48
  6a6573:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6a6576:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a657c:	48 63 d0             	movsxd rdx,eax
  6a657f:	48 89 d0             	mov    rax,rdx
  6a6582:	48 c1 e0 02          	shl    rax,0x2
  6a6586:	48 01 d0             	add    rax,rdx
  6a6589:	48 01 c0             	add    rax,rax
  6a658c:	48 01 d0             	add    rax,rdx
  6a658f:	48 c1 e0 05          	shl    rax,0x5
  6a6593:	48 05 90 01 00 00    	add    rax,0x190
  6a6599:	48 03 85 38 fc ff ff 	add    rax,QWORD PTR [rbp-0x3c8]
  6a65a0:	48 8d 50 08          	lea    rdx,[rax+0x8]
  6a65a4:	8b b5 28 fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d8]
  6a65aa:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a65b1:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a65b7:	49 89 d0             	mov    r8,rdx
  6a65ba:	b9 00 00 00 00       	mov    ecx,0x0
  6a65bf:	48 8d 15 cb dd d0 00 	lea    rdx,[rip+0xd0ddcb]        # 13b4391
  6a65c6:	48 89 c7             	mov    rdi,rax
  6a65c9:	ff d3                	call   rbx
  6a65cb:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a65d2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a65d5:	48 83 c0 48          	add    rax,0x48
  6a65d9:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6a65dc:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a65e2:	48 63 d0             	movsxd rdx,eax
  6a65e5:	48 89 d0             	mov    rax,rdx
  6a65e8:	48 c1 e0 02          	shl    rax,0x2
  6a65ec:	48 01 d0             	add    rax,rdx
  6a65ef:	48 01 c0             	add    rax,rax
  6a65f2:	48 01 d0             	add    rax,rdx
  6a65f5:	48 c1 e0 05          	shl    rax,0x5
  6a65f9:	48 05 94 01 00 00    	add    rax,0x194
  6a65ff:	48 03 85 38 fc ff ff 	add    rax,QWORD PTR [rbp-0x3c8]
  6a6606:	48 8d 50 08          	lea    rdx,[rax+0x8]
  6a660a:	8b b5 28 fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6610:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6617:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a661d:	49 89 d0             	mov    r8,rdx
  6a6620:	b9 00 00 00 00       	mov    ecx,0x0
  6a6625:	48 8d 15 78 dd d0 00 	lea    rdx,[rip+0xd0dd78]        # 13b43a4
  6a662c:	48 89 c7             	mov    rdi,rax
  6a662f:	ff d3                	call   rbx
  6a6631:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6638:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a663b:	48 83 c0 48          	add    rax,0x48
  6a663f:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6a6642:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6648:	48 63 d0             	movsxd rdx,eax
  6a664b:	48 89 d0             	mov    rax,rdx
  6a664e:	48 c1 e0 02          	shl    rax,0x2
  6a6652:	48 01 d0             	add    rax,rdx
  6a6655:	48 01 c0             	add    rax,rax
  6a6658:	48 01 d0             	add    rax,rdx
  6a665b:	48 83 c0 01          	add    rax,0x1
  6a665f:	48 c1 e0 05          	shl    rax,0x5
  6a6663:	48 05 90 00 00 00    	add    rax,0x90
  6a6669:	48 03 85 38 fc ff ff 	add    rax,QWORD PTR [rbp-0x3c8]
  6a6670:	48 8d 50 08          	lea    rdx,[rax+0x8]
  6a6674:	8b b5 28 fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d8]
  6a667a:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6681:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a6687:	49 89 d0             	mov    r8,rdx
  6a668a:	b9 00 00 00 00       	mov    ecx,0x0
  6a668f:	48 8d 15 1d dd d0 00 	lea    rdx,[rip+0xd0dd1d]        # 13b43b3
  6a6696:	48 89 c7             	mov    rdi,rax
  6a6699:	ff d3                	call   rbx
  6a669b:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a66a1:	48 8b 8d 38 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a66a8:	48 63 d0             	movsxd rdx,eax
  6a66ab:	48 89 d0             	mov    rax,rdx
  6a66ae:	48 c1 e0 02          	shl    rax,0x2
  6a66b2:	48 01 d0             	add    rax,rdx
  6a66b5:	48 01 c0             	add    rax,rax
  6a66b8:	48 01 d0             	add    rax,rdx
  6a66bb:	48 c1 e0 05          	shl    rax,0x5
  6a66bf:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a66c3:	48 05 a0 00 00 00    	add    rax,0xa0
  6a66c9:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  6a66d0:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a66d6:	48 8b 8d 38 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a66dd:	48 63 d0             	movsxd rdx,eax
  6a66e0:	48 89 d0             	mov    rax,rdx
  6a66e3:	48 c1 e0 02          	shl    rax,0x2
  6a66e7:	48 01 d0             	add    rax,rdx
  6a66ea:	48 01 c0             	add    rax,rax
  6a66ed:	48 01 d0             	add    rax,rdx
  6a66f0:	48 c1 e0 05          	shl    rax,0x5
  6a66f4:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a66f8:	48 05 a4 00 00 00    	add    rax,0xa4
  6a66fe:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  6a6705:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a670c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a670f:	48 83 c0 30          	add    rax,0x30
  6a6713:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a6716:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  6a671a:	8b b5 28 fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6720:	48 8b 9d 30 fc ff ff 	mov    rbx,QWORD PTR [rbp-0x3d0]
  6a6727:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  6a672e:	41 b9 08 00 00 00    	mov    r9d,0x8
  6a6734:	49 89 d0             	mov    r8,rdx
  6a6737:	48 8d 0d 80 dc d0 00 	lea    rcx,[rip+0xd0dc80]        # 13b43be
  6a673e:	48 8d 15 7a dc d0 00 	lea    rdx,[rip+0xd0dc7a]        # 13b43bf
  6a6745:	48 89 df             	mov    rdi,rbx
  6a6748:	ff d0                	call   rax
  6a674a:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6a674e:	48 8d 35 77 dc d0 00 	lea    rsi,[rip+0xd0dc77]        # 13b43cc
  6a6755:	48 89 c7             	mov    rdi,rax
  6a6758:	e8 ab 4a da ff       	call   44b208
  6a675d:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  6a6761:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  6a6766:	0f 95 c0             	setne  al
  6a6769:	84 c0                	test   al,al
  6a676b:	0f 84 07 01 00 00    	je     6a6878
  6a6771:	44 8b a5 2c fc ff ff 	mov    r12d,DWORD PTR [rbp-0x3d4]
  6a6778:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6a677c:	48 89 c7             	mov    rdi,rax
  6a677f:	e8 14 4b da ff       	call   44b298
  6a6784:	89 c1                	mov    ecx,eax
  6a6786:	48 8b 9d 38 fc ff ff 	mov    rbx,QWORD PTR [rbp-0x3c8]
  6a678d:	49 63 d4             	movsxd rdx,r12d
  6a6790:	48 89 d0             	mov    rax,rdx
  6a6793:	48 c1 e0 02          	shl    rax,0x2
  6a6797:	48 01 d0             	add    rax,rdx
  6a679a:	48 01 c0             	add    rax,rax
  6a679d:	48 01 d0             	add    rax,rdx
  6a67a0:	48 c1 e0 05          	shl    rax,0x5
  6a67a4:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6a67a8:	48 05 a0 00 00 00    	add    rax,0xa0
  6a67ae:	89 48 08             	mov    DWORD PTR [rax+0x8],ecx
  6a67b1:	48 8d 35 14 dc d0 00 	lea    rsi,[rip+0xd0dc14]        # 13b43cc
  6a67b8:	bf 00 00 00 00       	mov    edi,0x0
  6a67bd:	e8 46 4a da ff       	call   44b208
  6a67c2:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  6a67c6:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  6a67cb:	0f 95 c0             	setne  al
  6a67ce:	84 c0                	test   al,al
  6a67d0:	0f 84 a2 00 00 00    	je     6a6878
  6a67d6:	8b b5 2c fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d4]
  6a67dc:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a67e2:	48 8b 8d 38 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a67e9:	48 63 d0             	movsxd rdx,eax
  6a67ec:	48 89 d0             	mov    rax,rdx
  6a67ef:	48 c1 e0 02          	shl    rax,0x2
  6a67f3:	48 01 d0             	add    rax,rdx
  6a67f6:	48 01 c0             	add    rax,rax
  6a67f9:	48 01 d0             	add    rax,rdx
  6a67fc:	48 c1 e0 05          	shl    rax,0x5
  6a6800:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a6804:	48 05 a0 00 00 00    	add    rax,0xa0
  6a680a:	8b 48 08             	mov    ecx,DWORD PTR [rax+0x8]
  6a680d:	48 8b 9d 38 fc ff ff 	mov    rbx,QWORD PTR [rbp-0x3c8]
  6a6814:	48 63 d6             	movsxd rdx,esi
  6a6817:	48 89 d0             	mov    rax,rdx
  6a681a:	48 c1 e0 02          	shl    rax,0x2
  6a681e:	48 01 d0             	add    rax,rdx
  6a6821:	48 01 c0             	add    rax,rax
  6a6824:	48 01 d0             	add    rax,rdx
  6a6827:	48 c1 e0 05          	shl    rax,0x5
  6a682b:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6a682f:	48 05 a4 00 00 00    	add    rax,0xa4
  6a6835:	89 48 08             	mov    DWORD PTR [rax+0x8],ecx
  6a6838:	44 8b a5 2c fc ff ff 	mov    r12d,DWORD PTR [rbp-0x3d4]
  6a683f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6a6843:	48 89 c7             	mov    rdi,rax
  6a6846:	e8 4d 4a da ff       	call   44b298
  6a684b:	89 c1                	mov    ecx,eax
  6a684d:	48 8b 9d 38 fc ff ff 	mov    rbx,QWORD PTR [rbp-0x3c8]
  6a6854:	49 63 d4             	movsxd rdx,r12d
  6a6857:	48 89 d0             	mov    rax,rdx
  6a685a:	48 c1 e0 02          	shl    rax,0x2
  6a685e:	48 01 d0             	add    rax,rdx
  6a6861:	48 01 c0             	add    rax,rax
  6a6864:	48 01 d0             	add    rax,rdx
  6a6867:	48 c1 e0 05          	shl    rax,0x5
  6a686b:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6a686f:	48 05 a0 00 00 00    	add    rax,0xa0
  6a6875:	89 48 08             	mov    DWORD PTR [rax+0x8],ecx
  6a6878:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a687e:	48 8b 8d 38 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6885:	48 63 d0             	movsxd rdx,eax
  6a6888:	48 89 d0             	mov    rax,rdx
  6a688b:	48 c1 e0 02          	shl    rax,0x2
  6a688f:	48 01 d0             	add    rax,rdx
  6a6892:	48 01 c0             	add    rax,rax
  6a6895:	48 01 d0             	add    rax,rdx
  6a6898:	48 c1 e0 05          	shl    rax,0x5
  6a689c:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a68a0:	48 05 00 01 00 00    	add    rax,0x100
  6a68a6:	c7 40 08 ff ff ff ff 	mov    DWORD PTR [rax+0x8],0xffffffff
  6a68ad:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a68b3:	48 8b 8d 38 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a68ba:	48 63 d0             	movsxd rdx,eax
  6a68bd:	48 89 d0             	mov    rax,rdx
  6a68c0:	48 c1 e0 02          	shl    rax,0x2
  6a68c4:	48 01 d0             	add    rax,rdx
  6a68c7:	48 01 c0             	add    rax,rax
  6a68ca:	48 01 d0             	add    rax,rdx
  6a68cd:	48 c1 e0 05          	shl    rax,0x5
  6a68d1:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a68d5:	48 05 04 01 00 00    	add    rax,0x104
  6a68db:	c7 40 08 ff ff ff ff 	mov    DWORD PTR [rax+0x8],0xffffffff
  6a68e2:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a68e8:	48 8b 8d 38 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a68ef:	48 63 d0             	movsxd rdx,eax
  6a68f2:	48 89 d0             	mov    rax,rdx
  6a68f5:	48 c1 e0 02          	shl    rax,0x2
  6a68f9:	48 01 d0             	add    rax,rdx
  6a68fc:	48 01 c0             	add    rax,rax
  6a68ff:	48 01 d0             	add    rax,rdx
  6a6902:	48 c1 e0 05          	shl    rax,0x5
  6a6906:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a690a:	48 05 08 01 00 00    	add    rax,0x108
  6a6910:	c7 40 08 ff ff ff ff 	mov    DWORD PTR [rax+0x8],0xffffffff
  6a6917:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a691d:	48 8b 8d 38 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6924:	48 63 d0             	movsxd rdx,eax
  6a6927:	48 89 d0             	mov    rax,rdx
  6a692a:	48 c1 e0 02          	shl    rax,0x2
  6a692e:	48 01 d0             	add    rax,rdx
  6a6931:	48 01 c0             	add    rax,rax
  6a6934:	48 01 d0             	add    rax,rdx
  6a6937:	48 c1 e0 05          	shl    rax,0x5
  6a693b:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a693f:	48 05 10 01 00 00    	add    rax,0x110
  6a6945:	c7 40 08 ff ff ff ff 	mov    DWORD PTR [rax+0x8],0xffffffff
  6a694c:	c7 45 dc 01 00 00 00 	mov    DWORD PTR [rbp-0x24],0x1
  6a6953:	e9 89 02 00 00       	jmp    6a6be1
  6a6958:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6a695b:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6a695f:	48 8d 35 68 da d0 00 	lea    rsi,[rip+0xd0da68]        # 13b43ce
  6a6966:	48 89 c7             	mov    rdi,rax
  6a6969:	b8 00 00 00 00       	mov    eax,0x0
  6a696e:	e8 45 56 da ff       	call   44bfb8
  6a6973:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a697a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a697d:	48 83 c0 30          	add    rax,0x30
  6a6981:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a6984:	48 8d 8d 40 fc ff ff 	lea    rcx,[rbp-0x3c0]
  6a698b:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  6a698f:	8b b5 28 fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6995:	48 8b 9d 30 fc ff ff 	mov    rbx,QWORD PTR [rbp-0x3d0]
  6a699c:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  6a69a3:	41 b9 20 00 00 00    	mov    r9d,0x20
  6a69a9:	49 89 c8             	mov    r8,rcx
  6a69ac:	48 8d 0d 0b da d0 00 	lea    rcx,[rip+0xd0da0b]        # 13b43be
  6a69b3:	48 89 df             	mov    rdi,rbx
  6a69b6:	ff d0                	call   rax
  6a69b8:	0f b6 85 40 fc ff ff 	movzx  eax,BYTE PTR [rbp-0x3c0]
  6a69bf:	84 c0                	test   al,al
  6a69c1:	0f 84 15 02 00 00    	je     6a6bdc
  6a69c7:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6a69ca:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6a69ce:	48 8d 35 09 da d0 00 	lea    rsi,[rip+0xd0da09]        # 13b43de
  6a69d5:	48 89 c7             	mov    rdi,rax
  6a69d8:	b8 00 00 00 00       	mov    eax,0x0
  6a69dd:	e8 d6 55 da ff       	call   44bfb8
  6a69e2:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a69e9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a69ec:	48 83 c0 48          	add    rax,0x48
  6a69f0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a69f3:	48 8d 4d ac          	lea    rcx,[rbp-0x54]
  6a69f7:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  6a69fb:	8b b5 28 fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6a01:	48 8b 9d 30 fc ff ff 	mov    rbx,QWORD PTR [rbp-0x3d0]
  6a6a08:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a6a0e:	49 89 c8             	mov    r8,rcx
  6a6a11:	b9 00 00 00 00       	mov    ecx,0x0
  6a6a16:	48 89 df             	mov    rdi,rbx
  6a6a19:	ff d0                	call   rax
  6a6a1b:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  6a6a22:	eb 74                	jmp    6a6a98
  6a6a24:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6a6a27:	48 98                	cdqe
  6a6a29:	48 89 c2             	mov    rdx,rax
  6a6a2c:	48 c1 e2 05          	shl    rdx,0x5
  6a6a30:	48 8d 05 09 e0 d0 00 	lea    rax,[rip+0xd0e009]        # 13b4a40
  6a6a37:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6a6a3b:	48 89 c2             	mov    rdx,rax
  6a6a3e:	48 8d 85 40 fc ff ff 	lea    rax,[rbp-0x3c0]
  6a6a45:	48 89 d6             	mov    rsi,rdx
  6a6a48:	48 89 c7             	mov    rdi,rax
  6a6a4b:	e8 c8 51 da ff       	call   44bc18
  6a6a50:	85 c0                	test   eax,eax
  6a6a52:	75 40                	jne    6a6a94
  6a6a54:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6a5a:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6a6a5d:	83 c2 01             	add    edx,0x1
  6a6a60:	8b 5d ac             	mov    ebx,DWORD PTR [rbp-0x54]
  6a6a63:	48 8b 8d 38 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6a6a:	48 63 f2             	movsxd rsi,edx
  6a6a6d:	48 63 d0             	movsxd rdx,eax
  6a6a70:	48 89 d0             	mov    rax,rdx
  6a6a73:	48 c1 e0 02          	shl    rax,0x2
  6a6a77:	48 01 d0             	add    rax,rdx
  6a6a7a:	48 01 c0             	add    rax,rax
  6a6a7d:	48 01 d0             	add    rax,rdx
  6a6a80:	48 c1 e0 03          	shl    rax,0x3
  6a6a84:	48 01 f0             	add    rax,rsi
  6a6a87:	48 83 c0 24          	add    rax,0x24
  6a6a8b:	89 5c 81 08          	mov    DWORD PTR [rcx+rax*4+0x8],ebx
  6a6a8f:	e9 49 01 00 00       	jmp    6a6bdd
  6a6a94:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  6a6a98:	83 7d e0 17          	cmp    DWORD PTR [rbp-0x20],0x17
  6a6a9c:	0f 9e c0             	setle  al
  6a6a9f:	84 c0                	test   al,al
  6a6aa1:	75 81                	jne    6a6a24
  6a6aa3:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  6a6aaa:	eb 74                	jmp    6a6b20
  6a6aac:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6a6aaf:	48 98                	cdqe
  6a6ab1:	48 89 c2             	mov    rdx,rax
  6a6ab4:	48 c1 e2 05          	shl    rdx,0x5
  6a6ab8:	48 8d 05 81 e2 d0 00 	lea    rax,[rip+0xd0e281]        # 13b4d40
  6a6abf:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6a6ac3:	48 89 c2             	mov    rdx,rax
  6a6ac6:	48 8d 85 40 fc ff ff 	lea    rax,[rbp-0x3c0]
  6a6acd:	48 89 d6             	mov    rsi,rdx
  6a6ad0:	48 89 c7             	mov    rdi,rax
  6a6ad3:	e8 40 51 da ff       	call   44bc18
  6a6ad8:	85 c0                	test   eax,eax
  6a6ada:	75 40                	jne    6a6b1c
  6a6adc:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6ae2:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6a6ae5:	83 c2 19             	add    edx,0x19
  6a6ae8:	8b 5d ac             	mov    ebx,DWORD PTR [rbp-0x54]
  6a6aeb:	48 8b 8d 38 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6af2:	48 63 f2             	movsxd rsi,edx
  6a6af5:	48 63 d0             	movsxd rdx,eax
  6a6af8:	48 89 d0             	mov    rax,rdx
  6a6afb:	48 c1 e0 02          	shl    rax,0x2
  6a6aff:	48 01 d0             	add    rax,rdx
  6a6b02:	48 01 c0             	add    rax,rax
  6a6b05:	48 01 d0             	add    rax,rdx
  6a6b08:	48 c1 e0 03          	shl    rax,0x3
  6a6b0c:	48 01 f0             	add    rax,rsi
  6a6b0f:	48 83 c0 24          	add    rax,0x24
  6a6b13:	89 5c 81 08          	mov    DWORD PTR [rcx+rax*4+0x8],ebx
  6a6b17:	e9 c1 00 00 00       	jmp    6a6bdd
  6a6b1c:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  6a6b20:	83 7d e0 25          	cmp    DWORD PTR [rbp-0x20],0x25
  6a6b24:	0f 9e c0             	setle  al
  6a6b27:	84 c0                	test   al,al
  6a6b29:	75 81                	jne    6a6aac
  6a6b2b:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  6a6b32:	e9 94 00 00 00       	jmp    6a6bcb
  6a6b37:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6a6b3a:	48 98                	cdqe
  6a6b3c:	48 89 c2             	mov    rdx,rax
  6a6b3f:	48 c1 e2 06          	shl    rdx,0x6
  6a6b43:	48 8d 05 b6 e6 d0 00 	lea    rax,[rip+0xd0e6b6]        # 13b5200
  6a6b4a:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6a6b4e:	48 89 c2             	mov    rdx,rax
  6a6b51:	48 8d 85 40 fc ff ff 	lea    rax,[rbp-0x3c0]
  6a6b58:	48 89 d6             	mov    rsi,rdx
  6a6b5b:	48 89 c7             	mov    rdi,rax
  6a6b5e:	e8 b5 50 da ff       	call   44bc18
  6a6b63:	85 c0                	test   eax,eax
  6a6b65:	75 60                	jne    6a6bc7
  6a6b67:	83 7d e0 0c          	cmp    DWORD PTR [rbp-0x20],0xc
  6a6b6b:	7e 1d                	jle    6a6b8a
  6a6b6d:	83 7d e0 18          	cmp    DWORD PTR [rbp-0x20],0x18
  6a6b71:	7f 17                	jg     6a6b8a
  6a6b73:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6a6b76:	83 e8 0d             	sub    eax,0xd
  6a6b79:	48 8b 95 38 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x3c8]
  6a6b80:	48 98                	cdqe
  6a6b82:	c6 84 02 78 1d 00 00 	mov    BYTE PTR [rdx+rax*1+0x1d78],0x1
  6a6b89:	01 
  6a6b8a:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6b90:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6a6b93:	83 c2 3f             	add    edx,0x3f
  6a6b96:	8b 5d ac             	mov    ebx,DWORD PTR [rbp-0x54]
  6a6b99:	48 8b 8d 38 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6ba0:	48 63 f2             	movsxd rsi,edx
  6a6ba3:	48 63 d0             	movsxd rdx,eax
  6a6ba6:	48 89 d0             	mov    rax,rdx
  6a6ba9:	48 c1 e0 02          	shl    rax,0x2
  6a6bad:	48 01 d0             	add    rax,rdx
  6a6bb0:	48 01 c0             	add    rax,rax
  6a6bb3:	48 01 d0             	add    rax,rdx
  6a6bb6:	48 c1 e0 03          	shl    rax,0x3
  6a6bba:	48 01 f0             	add    rax,rsi
  6a6bbd:	48 83 c0 24          	add    rax,0x24
  6a6bc1:	89 5c 81 08          	mov    DWORD PTR [rcx+rax*4+0x8],ebx
  6a6bc5:	eb 16                	jmp    6a6bdd
  6a6bc7:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  6a6bcb:	83 7d e0 18          	cmp    DWORD PTR [rbp-0x20],0x18
  6a6bcf:	0f 9e c0             	setle  al
  6a6bd2:	84 c0                	test   al,al
  6a6bd4:	0f 85 5d ff ff ff    	jne    6a6b37
  6a6bda:	eb 01                	jmp    6a6bdd
  6a6bdc:	90                   	nop
  6a6bdd:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  6a6be1:	83 7d dc 14          	cmp    DWORD PTR [rbp-0x24],0x14
  6a6be5:	0f 9e c0             	setle  al
  6a6be8:	84 c0                	test   al,al
  6a6bea:	0f 85 68 fd ff ff    	jne    6a6958
  6a6bf0:	48 c7 85 a0 fe ff ff 	mov    QWORD PTR [rbp-0x160],0x0
  6a6bf7:	00 00 00 00 
  6a6bfb:	48 8d 95 a8 fe ff ff 	lea    rdx,[rbp-0x158]
  6a6c02:	b8 00 00 00 00       	mov    eax,0x0
  6a6c07:	b9 1f 00 00 00       	mov    ecx,0x1f
  6a6c0c:	48 89 d7             	mov    rdi,rdx
  6a6c0f:	f3 48 ab             	rep stos QWORD PTR es:[rdi],rax
  6a6c12:	48 89 fa             	mov    rdx,rdi
  6a6c15:	89 02                	mov    DWORD PTR [rdx],eax
  6a6c17:	48 83 c2 04          	add    rdx,0x4
  6a6c1b:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6c22:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a6c25:	48 83 c0 30          	add    rax,0x30
  6a6c29:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a6c2c:	48 8d 95 a0 fe ff ff 	lea    rdx,[rbp-0x160]
  6a6c33:	8b b5 28 fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6c39:	48 8b 9d 30 fc ff ff 	mov    rbx,QWORD PTR [rbp-0x3d0]
  6a6c40:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  6a6c47:	41 b9 04 01 00 00    	mov    r9d,0x104
  6a6c4d:	49 89 d0             	mov    r8,rdx
  6a6c50:	48 8d 0d 67 d7 d0 00 	lea    rcx,[rip+0xd0d767]        # 13b43be
  6a6c57:	48 8d 15 8f d7 d0 00 	lea    rdx,[rip+0xd0d78f]        # 13b43ed
  6a6c5e:	48 89 df             	mov    rdi,rbx
  6a6c61:	ff d0                	call   rax
  6a6c63:	0f b6 85 a0 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x160]
  6a6c6a:	84 c0                	test   al,al
  6a6c6c:	0f 84 c6 04 00 00    	je     6a7138
  6a6c72:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  6a6c79:	00 
  6a6c7a:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  6a6c81:	48 89 c6             	mov    rsi,rax
  6a6c84:	48 8b 05 15 66 7e 01 	mov    rax,QWORD PTR [rip+0x17e6615]        # 1e8d2a0
  6a6c8b:	48 89 c7             	mov    rdi,rax
  6a6c8e:	e8 f9 f7 04 00       	call   6f648c
  6a6c93:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6a6c97:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  6a6c9c:	75 41                	jne    6a6cdf
  6a6c9e:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  6a6ca5:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6a6ca8:	89 c6                	mov    esi,eax
  6a6caa:	48 8b 05 6f 6c 7e 01 	mov    rax,QWORD PTR [rip+0x17e6c6f]        # 1e8d920
  6a6cb1:	48 89 c7             	mov    rdi,rax
  6a6cb4:	e8 83 06 f3 ff       	call   5d733c
  6a6cb9:	48 89 c2             	mov    rdx,rax
  6a6cbc:	48 8b 05 fd 64 7e 01 	mov    rax,QWORD PTR [rip+0x17e64fd]        # 1e8d1c0
  6a6cc3:	48 8d 80 00 52 03 00 	lea    rax,[rax+0x35200]
  6a6cca:	48 89 d6             	mov    rsi,rdx
  6a6ccd:	48 89 c7             	mov    rdi,rax
  6a6cd0:	b8 00 00 00 00       	mov    eax,0x0
  6a6cd5:	e8 8e 41 da ff       	call   44ae68
  6a6cda:	e9 5a 04 00 00       	jmp    6a7139
  6a6cdf:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  6a6ce6:	e9 84 02 00 00       	jmp    6a6f6f
  6a6ceb:	c7 45 e8 01 00 00 00 	mov    DWORD PTR [rbp-0x18],0x1
  6a6cf2:	c7 45 a8 00 00 00 00 	mov    DWORD PTR [rbp-0x58],0x0
  6a6cf9:	48 8d 55 a8          	lea    rdx,[rbp-0x58]
  6a6cfd:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a6d01:	48 89 d6             	mov    rsi,rdx
  6a6d04:	48 89 c7             	mov    rdi,rax
  6a6d07:	e8 42 0c 8c 00       	call   f6794e
  6a6d0c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a6d10:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a6d13:	48 83 c0 38          	add    rax,0x38
  6a6d17:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6a6d1a:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6a6d1d:	48 98                	cdqe
  6a6d1f:	48 89 c2             	mov    rdx,rax
  6a6d22:	48 c1 e2 05          	shl    rdx,0x5
  6a6d26:	48 8d 05 53 dc d0 00 	lea    rax,[rip+0xd0dc53]        # 13b4980
  6a6d2d:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6a6d31:	48 89 c1             	mov    rcx,rax
  6a6d34:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  6a6d37:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a6d3b:	8b 95 2c fc ff ff    	mov    edx,DWORD PTR [rbp-0x3d4]
  6a6d41:	89 14 24             	mov    DWORD PTR [rsp],edx
  6a6d44:	41 89 f1             	mov    r9d,esi
  6a6d47:	49 89 c8             	mov    r8,rcx
  6a6d4a:	48 8d 0d a9 d6 d0 00 	lea    rcx,[rip+0xd0d6a9]        # 13b43fa
  6a6d51:	ba 01 00 00 00       	mov    edx,0x1
  6a6d56:	48 8d 35 a1 d6 d0 00 	lea    rsi,[rip+0xd0d6a1]        # 13b43fe
  6a6d5d:	48 89 c7             	mov    rdi,rax
  6a6d60:	b8 00 00 00 00       	mov    eax,0x0
  6a6d65:	ff d3                	call   rbx
  6a6d67:	85 c0                	test   eax,eax
  6a6d69:	0f 95 c0             	setne  al
  6a6d6c:	88 45 ef             	mov    BYTE PTR [rbp-0x11],al
  6a6d6f:	0f b6 45 ef          	movzx  eax,BYTE PTR [rbp-0x11]
  6a6d73:	83 f0 01             	xor    eax,0x1
  6a6d76:	84 c0                	test   al,al
  6a6d78:	74 43                	je     6a6dbd
  6a6d7a:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6a6d7d:	48 98                	cdqe
  6a6d7f:	48 89 c2             	mov    rdx,rax
  6a6d82:	48 c1 e2 05          	shl    rdx,0x5
  6a6d86:	48 8d 05 f3 db d0 00 	lea    rax,[rip+0xd0dbf3]        # 13b4980
  6a6d8d:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6a6d91:	48 8d 9d a0 fe ff ff 	lea    rbx,[rbp-0x160]
  6a6d98:	8b 8d 2c fc ff ff    	mov    ecx,DWORD PTR [rbp-0x3d4]
  6a6d9e:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6a6da1:	49 89 d8             	mov    r8,rbx
  6a6da4:	48 89 c6             	mov    rsi,rax
  6a6da7:	48 8d 3d 62 d6 d0 00 	lea    rdi,[rip+0xd0d662]        # 13b4410
  6a6dae:	b8 00 00 00 00       	mov    eax,0x0
  6a6db3:	e8 b0 40 da ff       	call   44ae68
  6a6db8:	e9 ae 01 00 00       	jmp    6a6f6b
  6a6dbd:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a6dc1:	be ff ff ff ff       	mov    esi,0xffffffff
  6a6dc6:	48 89 c7             	mov    rdi,rax
  6a6dc9:	e8 72 2f e1 ff       	call   4b9d40
  6a6dce:	83 f8 01             	cmp    eax,0x1
  6a6dd1:	0f 94 c0             	sete   al
  6a6dd4:	84 c0                	test   al,al
  6a6dd6:	74 4a                	je     6a6e22
  6a6dd8:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a6ddc:	48 89 c7             	mov    rdi,rax
  6a6ddf:	e8 82 a5 00 00       	call   6b1366
  6a6de4:	89 c2                	mov    edx,eax
  6a6de6:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a6dea:	89 d6                	mov    esi,edx
  6a6dec:	48 89 c7             	mov    rdi,rax
  6a6def:	e8 30 30 e1 ff       	call   4b9e24
  6a6df4:	f2 0f 10 0d 04 94 d1 	movsd  xmm1,QWORD PTR [rip+0xd19404]        # 13c0200
  6a6dfb:	00 
  6a6dfc:	66 0f 2e c1          	ucomisd xmm0,xmm1
  6a6e00:	0f 94 c0             	sete   al
  6a6e03:	0f 9b c2             	setnp  dl
  6a6e06:	21 d0                	and    eax,edx
  6a6e08:	84 c0                	test   al,al
  6a6e0a:	74 16                	je     6a6e22
  6a6e0c:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  6a6e0f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a6e13:	89 d6                	mov    esi,edx
  6a6e15:	48 89 c7             	mov    rdi,rax
  6a6e18:	e8 71 0b 8c 00       	call   f6798e
  6a6e1d:	e9 49 01 00 00       	jmp    6a6f6b
  6a6e22:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a6e26:	be ff ff ff ff       	mov    esi,0xffffffff
  6a6e2b:	48 89 c7             	mov    rdi,rax
  6a6e2e:	e8 0d 2f e1 ff       	call   4b9d40
  6a6e33:	83 f8 02             	cmp    eax,0x2
  6a6e36:	0f 95 c0             	setne  al
  6a6e39:	84 c0                	test   al,al
  6a6e3b:	0f 84 95 00 00 00    	je     6a6ed6
  6a6e41:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6a6e44:	48 98                	cdqe
  6a6e46:	48 89 c2             	mov    rdx,rax
  6a6e49:	48 c1 e2 05          	shl    rdx,0x5
  6a6e4d:	48 8d 05 2c db d0 00 	lea    rax,[rip+0xd0db2c]        # 13b4980
  6a6e54:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6a6e58:	48 89 c2             	mov    rdx,rax
  6a6e5b:	48 8d b5 a0 fe ff ff 	lea    rsi,[rbp-0x160]
  6a6e62:	8b 9d 2c fc ff ff    	mov    ebx,DWORD PTR [rbp-0x3d4]
  6a6e68:	8b 4d e8             	mov    ecx,DWORD PTR [rbp-0x18]
  6a6e6b:	48 8d 85 40 fc ff ff 	lea    rax,[rbp-0x3c0]
  6a6e72:	49 89 f1             	mov    r9,rsi
  6a6e75:	41 89 d8             	mov    r8d,ebx
  6a6e78:	48 8d 35 c9 d5 d0 00 	lea    rsi,[rip+0xd0d5c9]        # 13b4448
  6a6e7f:	48 89 c7             	mov    rdi,rax
  6a6e82:	b8 00 00 00 00       	mov    eax,0x0
  6a6e87:	e8 2c 51 da ff       	call   44bfb8
  6a6e8c:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  6a6e8f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a6e93:	89 d6                	mov    esi,edx
  6a6e95:	48 89 c7             	mov    rdi,rax
  6a6e98:	e8 f1 0a 8c 00       	call   f6798e
  6a6e9d:	48 8d 85 40 fc ff ff 	lea    rax,[rbp-0x3c0]
  6a6ea4:	48 89 c7             	mov    rdi,rax
  6a6ea7:	b8 00 00 00 00       	mov    eax,0x0
  6a6eac:	e8 b3 80 8b 00       	call   f5ef64
  6a6eb1:	48 8d 85 40 fc ff ff 	lea    rax,[rbp-0x3c0]
  6a6eb8:	48 89 c7             	mov    rdi,rax
  6a6ebb:	e8 a8 50 da ff       	call   44bf68
  6a6ec0:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  6a6ec3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a6ec7:	89 d6                	mov    esi,edx
  6a6ec9:	48 89 c7             	mov    rdi,rax
  6a6ecc:	e8 bd 0a 8c 00       	call   f6798e
  6a6ed1:	e9 63 02 00 00       	jmp    6a7139
  6a6ed6:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a6eda:	48 89 c7             	mov    rdi,rax
  6a6edd:	e8 84 a4 00 00       	call   6b1366
  6a6ee2:	89 c2                	mov    edx,eax
  6a6ee4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a6ee8:	89 d6                	mov    esi,edx
  6a6eea:	48 89 c7             	mov    rdi,rax
  6a6eed:	e8 6e 2f e1 ff       	call   4b9e60
  6a6ef2:	48 89 c2             	mov    rdx,rax
  6a6ef5:	48 8d 85 70 fd ff ff 	lea    rax,[rbp-0x290]
  6a6efc:	48 89 d6             	mov    rsi,rdx
  6a6eff:	48 89 c7             	mov    rdi,rax
  6a6f02:	e8 e1 44 da ff       	call   44b3e8
  6a6f07:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  6a6f0a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a6f0e:	89 d6                	mov    esi,edx
  6a6f10:	48 89 c7             	mov    rdi,rax
  6a6f13:	e8 76 0a 8c 00       	call   f6798e
  6a6f18:	83 7d e4 02          	cmp    DWORD PTR [rbp-0x1c],0x2
  6a6f1c:	7f 23                	jg     6a6f41
  6a6f1e:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  6a6f21:	8b 8d 2c fc ff ff    	mov    ecx,DWORD PTR [rbp-0x3d4]
  6a6f27:	48 8d 95 70 fd ff ff 	lea    rdx,[rbp-0x290]
  6a6f2e:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  6a6f35:	89 de                	mov    esi,ebx
  6a6f37:	48 89 c7             	mov    rdi,rax
  6a6f3a:	e8 07 02 00 00       	call   6a7146
  6a6f3f:	eb 21                	jmp    6a6f62
  6a6f41:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  6a6f44:	8b 8d 2c fc ff ff    	mov    ecx,DWORD PTR [rbp-0x3d4]
  6a6f4a:	48 8d 95 70 fd ff ff 	lea    rdx,[rbp-0x290]
  6a6f51:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  6a6f58:	89 de                	mov    esi,ebx
  6a6f5a:	48 89 c7             	mov    rdi,rax
  6a6f5d:	e8 34 04 00 00       	call   6a7396
  6a6f62:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  6a6f66:	e9 87 fd ff ff       	jmp    6a6cf2
  6a6f6b:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  6a6f6f:	83 7d e4 05          	cmp    DWORD PTR [rbp-0x1c],0x5
  6a6f73:	0f 9e c0             	setle  al
  6a6f76:	84 c0                	test   al,al
  6a6f78:	0f 85 6d fd ff ff    	jne    6a6ceb
  6a6f7e:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6f84:	48 8b 8d 38 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6f8b:	48 63 d0             	movsxd rdx,eax
  6a6f8e:	48 89 d0             	mov    rax,rdx
  6a6f91:	48 c1 e0 02          	shl    rax,0x2
  6a6f95:	48 01 d0             	add    rax,rdx
  6a6f98:	48 01 c0             	add    rax,rax
  6a6f9b:	48 01 d0             	add    rax,rdx
  6a6f9e:	48 c1 e0 05          	shl    rax,0x5
  6a6fa2:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a6fa6:	48 05 9c 00 00 00    	add    rax,0x9c
  6a6fac:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6a6faf:	85 c0                	test   eax,eax
  6a6fb1:	7e 65                	jle    6a7018
  6a6fb3:	8b b5 2c fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d4]
  6a6fb9:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6fbf:	48 8b 8d 38 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6fc6:	48 63 d0             	movsxd rdx,eax
  6a6fc9:	48 89 d0             	mov    rax,rdx
  6a6fcc:	48 c1 e0 02          	shl    rax,0x2
  6a6fd0:	48 01 d0             	add    rax,rdx
  6a6fd3:	48 01 c0             	add    rax,rax
  6a6fd6:	48 01 d0             	add    rax,rdx
  6a6fd9:	48 c1 e0 05          	shl    rax,0x5
  6a6fdd:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a6fe1:	48 05 9c 00 00 00    	add    rax,0x9c
  6a6fe7:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6a6fea:	8d 48 20             	lea    ecx,[rax+0x20]
  6a6fed:	48 8b 9d 38 fc ff ff 	mov    rbx,QWORD PTR [rbp-0x3c8]
  6a6ff4:	48 63 d6             	movsxd rdx,esi
  6a6ff7:	48 89 d0             	mov    rax,rdx
  6a6ffa:	48 c1 e0 02          	shl    rax,0x2
  6a6ffe:	48 01 d0             	add    rax,rdx
  6a7001:	48 01 c0             	add    rax,rax
  6a7004:	48 01 d0             	add    rax,rdx
  6a7007:	48 c1 e0 05          	shl    rax,0x5
  6a700b:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6a700f:	48 05 9c 00 00 00    	add    rax,0x9c
  6a7015:	89 48 08             	mov    DWORD PTR [rax+0x8],ecx
  6a7018:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a701e:	48 8b 8d 38 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a7025:	48 63 d0             	movsxd rdx,eax
  6a7028:	48 89 d0             	mov    rax,rdx
  6a702b:	48 c1 e0 02          	shl    rax,0x2
  6a702f:	48 01 d0             	add    rax,rdx
  6a7032:	48 01 c0             	add    rax,rax
  6a7035:	48 01 d0             	add    rax,rdx
  6a7038:	48 c1 e0 05          	shl    rax,0x5
  6a703c:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a7040:	48 05 d8 00 00 00    	add    rax,0xd8
  6a7046:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6a7049:	85 c0                	test   eax,eax
  6a704b:	7e 65                	jle    6a70b2
  6a704d:	8b b5 2c fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d4]
  6a7053:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a7059:	48 8b 8d 38 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a7060:	48 63 d0             	movsxd rdx,eax
  6a7063:	48 89 d0             	mov    rax,rdx
  6a7066:	48 c1 e0 02          	shl    rax,0x2
  6a706a:	48 01 d0             	add    rax,rdx
  6a706d:	48 01 c0             	add    rax,rax
  6a7070:	48 01 d0             	add    rax,rdx
  6a7073:	48 c1 e0 05          	shl    rax,0x5
  6a7077:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a707b:	48 05 d8 00 00 00    	add    rax,0xd8
  6a7081:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6a7084:	8d 48 fa             	lea    ecx,[rax-0x6]
  6a7087:	48 8b 9d 38 fc ff ff 	mov    rbx,QWORD PTR [rbp-0x3c8]
  6a708e:	48 63 d6             	movsxd rdx,esi
  6a7091:	48 89 d0             	mov    rax,rdx
  6a7094:	48 c1 e0 02          	shl    rax,0x2
  6a7098:	48 01 d0             	add    rax,rdx
  6a709b:	48 01 c0             	add    rax,rax
  6a709e:	48 01 d0             	add    rax,rdx
  6a70a1:	48 c1 e0 05          	shl    rax,0x5
  6a70a5:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6a70a9:	48 05 d8 00 00 00    	add    rax,0xd8
  6a70af:	89 48 08             	mov    DWORD PTR [rax+0x8],ecx
  6a70b2:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a70b8:	48 8b 8d 38 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a70bf:	48 63 d0             	movsxd rdx,eax
  6a70c2:	48 89 d0             	mov    rax,rdx
  6a70c5:	48 c1 e0 02          	shl    rax,0x2
  6a70c9:	48 01 d0             	add    rax,rdx
  6a70cc:	48 01 c0             	add    rax,rax
  6a70cf:	48 01 d0             	add    rax,rdx
  6a70d2:	48 c1 e0 05          	shl    rax,0x5
  6a70d6:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a70da:	48 05 d8 00 00 00    	add    rax,0xd8
  6a70e0:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6a70e3:	85 c0                	test   eax,eax
  6a70e5:	79 35                	jns    6a711c
  6a70e7:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a70ed:	48 8b 8d 38 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a70f4:	48 63 d0             	movsxd rdx,eax
  6a70f7:	48 89 d0             	mov    rax,rdx
  6a70fa:	48 c1 e0 02          	shl    rax,0x2
  6a70fe:	48 01 d0             	add    rax,rdx
  6a7101:	48 01 c0             	add    rax,rax
  6a7104:	48 01 d0             	add    rax,rdx
  6a7107:	48 c1 e0 05          	shl    rax,0x5
  6a710b:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a710f:	48 05 d8 00 00 00    	add    rax,0xd8
  6a7115:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  6a711c:	8b 95 2c fc ff ff    	mov    edx,DWORD PTR [rbp-0x3d4]
  6a7122:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  6a7129:	89 d6                	mov    esi,edx
  6a712b:	48 89 c7             	mov    rdi,rax
  6a712e:	e8 b9 6a ff ff       	call   69dbec
  6a7133:	eb 04                	jmp    6a7139
  6a7135:	90                   	nop
  6a7136:	eb 01                	jmp    6a7139
  6a7138:	90                   	nop
  6a7139:	48 81 c4 e0 03 00 00 	add    rsp,0x3e0
  6a7140:	5b                   	pop    rbx
  6a7141:	41 5c                	pop    r12
  6a7143:	c9                   	leave
  6a7144:	c3                   	ret
