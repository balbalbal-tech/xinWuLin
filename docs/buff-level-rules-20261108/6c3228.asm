
../missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

00000000006c3228 <.data+0x2c3228>:
  6c3228:	55                   	push   rbp
  6c3229:	48 89 e5             	mov    rbp,rsp
  6c322c:	41 54                	push   r12
  6c322e:	53                   	push   rbx
  6c322f:	48 81 ec 10 01 00 00 	sub    rsp,0x110
  6c3236:	48 89 bd f8 fe ff ff 	mov    QWORD PTR [rbp-0x108],rdi
  6c323d:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c3244:	48 89 c7             	mov    rdi,rax
  6c3247:	e8 86 86 d9 ff       	call   0x45b8d2
  6c324c:	ba 00 00 00 00       	mov    edx,0x0
  6c3251:	be 00 00 00 00       	mov    esi,0x0
  6c3256:	48 8d 3d 83 ef cf 00 	lea    rdi,[rip+0xcfef83]        # 0x13c21e0
  6c325d:	e8 c6 38 89 00       	call   0xf56b28
  6c3262:	48 89 c2             	mov    rdx,rax
  6c3265:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c326c:	48 89 d6             	mov    rsi,rdx
  6c326f:	48 89 c7             	mov    rdi,rax
  6c3272:	e8 8b 86 d9 ff       	call   0x45b902
  6c3277:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c327e:	48 89 c7             	mov    rdi,rax
  6c3281:	e8 ac 86 d9 ff       	call   0x45b932
  6c3286:	83 f0 01             	xor    eax,0x1
  6c3289:	84 c0                	test   al,al
  6c328b:	74 27                	je     0x6c32b4
  6c328d:	48 8d 15 4c ef cf 00 	lea    rdx,[rip+0xcfef4c]        # 0x13c21e0
  6c3294:	48 8d 35 6d ee cf 00 	lea    rsi,[rip+0xcfee6d]        # 0x13c2108
  6c329b:	bf 03 00 00 00       	mov    edi,0x3
  6c32a0:	b8 00 00 00 00       	mov    eax,0x0
  6c32a5:	e8 f2 cf 89 00       	call   0xf6029c
  6c32aa:	bb 00 00 00 00       	mov    ebx,0x0
  6c32af:	e9 81 08 00 00       	jmp    0x6c3b35
  6c32b4:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c32bb:	48 05 88 02 00 00    	add    rax,0x288
  6c32c1:	48 89 c7             	mov    rdi,rax
  6c32c4:	e8 a9 3e f5 ff       	call   0x617172
  6c32c9:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c32d0:	48 05 b8 02 00 00    	add    rax,0x2b8
  6c32d6:	48 89 c7             	mov    rdi,rax
  6c32d9:	e8 94 3e f5 ff       	call   0x617172
  6c32de:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  6c32e5:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6c32e8:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  6c32ef:	48 8d 35 0a ef cf 00 	lea    rsi,[rip+0xcfef0a]        # 0x13c2200
  6c32f6:	48 89 c7             	mov    rdi,rax
  6c32f9:	b8 00 00 00 00       	mov    eax,0x0
  6c32fe:	e8 b5 8c d8 ff       	call   0x44bfb8
  6c3303:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  6c3307:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6c330e:	ba 40 00 00 00       	mov    edx,0x40
  6c3313:	be 00 00 00 00       	mov    esi,0x0
  6c3318:	48 89 c7             	mov    rdi,rax
  6c331b:	e8 48 7f d8 ff       	call   0x44b268
  6c3320:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c3327:	48 89 c7             	mov    rdi,rax
  6c332a:	e8 1b 86 d9 ff       	call   0x45b94a
  6c332f:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6c3332:	48 83 c2 78          	add    rdx,0x78
  6c3336:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6c3339:	48 8d 8d 00 ff ff ff 	lea    rcx,[rbp-0x100]
  6c3340:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  6c3347:	41 b8 10 00 00 00    	mov    r8d,0x10
  6c334d:	48 8d 35 b7 ee cf 00 	lea    rsi,[rip+0xcfeeb7]        # 0x13c220b
  6c3354:	48 89 c7             	mov    rdi,rax
  6c3357:	ff d3                	call   rbx
  6c3359:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  6c335c:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  6c3360:	0f 8e cf 02 00 00    	jle    0x6c3635
  6c3366:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  6c336d:	eb 61                	jmp    0x6c33d0
  6c336f:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c3372:	48 98                	cdqe
  6c3374:	8b 94 85 00 ff ff ff 	mov    edx,DWORD PTR [rbp+rax*4-0x100]
  6c337b:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c3382:	89 d6                	mov    esi,edx
  6c3384:	48 89 c7             	mov    rdi,rax
  6c3387:	e8 82 40 f1 ff       	call   0x5d740e
  6c338c:	85 c0                	test   eax,eax
  6c338e:	0f 94 c0             	sete   al
  6c3391:	84 c0                	test   al,al
  6c3393:	74 37                	je     0x6c33cc
  6c3395:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c3398:	48 98                	cdqe
  6c339a:	8b 84 85 00 ff ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x100]
  6c33a1:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  6c33a8:	4c 8d 05 31 ee cf 00 	lea    r8,[rip+0xcfee31]        # 0x13c21e0
  6c33af:	48 89 d1             	mov    rcx,rdx
  6c33b2:	89 c2                	mov    edx,eax
  6c33b4:	48 8d 35 65 ee cf 00 	lea    rsi,[rip+0xcfee65]        # 0x13c2220
  6c33bb:	bf 03 00 00 01       	mov    edi,0x1000003
  6c33c0:	b8 00 00 00 00       	mov    eax,0x0
  6c33c5:	e8 d2 ce 89 00       	call   0xf6029c
  6c33ca:	eb 11                	jmp    0x6c33dd
  6c33cc:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  6c33d0:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c33d3:	3b 45 d0             	cmp    eax,DWORD PTR [rbp-0x30]
  6c33d6:	0f 9c c0             	setl   al
  6c33d9:	84 c0                	test   al,al
  6c33db:	75 92                	jne    0x6c336f
  6c33dd:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c33e0:	3b 45 d0             	cmp    eax,DWORD PTR [rbp-0x30]
  6c33e3:	0f 85 4f 02 00 00    	jne    0x6c3638
  6c33e9:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  6c33f0:	e9 81 00 00 00       	jmp    0x6c3476
  6c33f5:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c33f8:	48 98                	cdqe
  6c33fa:	8b 94 85 00 ff ff ff 	mov    edx,DWORD PTR [rbp+rax*4-0x100]
  6c3401:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c3408:	89 d6                	mov    esi,edx
  6c340a:	48 89 c7             	mov    rdi,rax
  6c340d:	e8 3e 3e f1 ff       	call   0x5d7250
  6c3412:	83 f8 0a             	cmp    eax,0xa
  6c3415:	0f 94 c0             	sete   al
  6c3418:	84 c0                	test   al,al
  6c341a:	74 2c                	je     0x6c3448
  6c341c:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  6c341f:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c3422:	48 98                	cdqe
  6c3424:	8b 94 85 00 ff ff ff 	mov    edx,DWORD PTR [rbp+rax*4-0x100]
  6c342b:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c3432:	89 d6                	mov    esi,edx
  6c3434:	48 89 c7             	mov    rdi,rax
  6c3437:	e8 60 3f f1 ff       	call   0x5d739c
  6c343c:	48 63 d3             	movsxd rdx,ebx
  6c343f:	89 84 95 00 ff ff ff 	mov    DWORD PTR [rbp+rdx*4-0x100],eax
  6c3446:	eb 2a                	jmp    0x6c3472
  6c3448:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  6c344b:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c344e:	48 98                	cdqe
  6c3450:	8b 94 85 00 ff ff ff 	mov    edx,DWORD PTR [rbp+rax*4-0x100]
  6c3457:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c345e:	89 d6                	mov    esi,edx
  6c3460:	48 89 c7             	mov    rdi,rax
  6c3463:	e8 72 32 f5 ff       	call   0x6166da
  6c3468:	48 63 d3             	movsxd rdx,ebx
  6c346b:	89 84 95 00 ff ff ff 	mov    DWORD PTR [rbp+rdx*4-0x100],eax
  6c3472:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  6c3476:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c3479:	3b 45 d0             	cmp    eax,DWORD PTR [rbp-0x30]
  6c347c:	0f 9c c0             	setl   al
  6c347f:	84 c0                	test   al,al
  6c3481:	0f 85 6e ff ff ff    	jne    0x6c33f5
  6c3487:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  6c348e:	e9 8c 01 00 00       	jmp    0x6c361f
  6c3493:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  6c349a:	e9 6b 01 00 00       	jmp    0x6c360a
  6c349f:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6c34a2:	48 98                	cdqe
  6c34a4:	8b 94 85 00 ff ff ff 	mov    edx,DWORD PTR [rbp+rax*4-0x100]
  6c34ab:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c34ae:	48 98                	cdqe
  6c34b0:	8b 84 85 00 ff ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x100]
  6c34b7:	39 c2                	cmp    edx,eax
  6c34b9:	0f 84 f1 00 00 00    	je     0x6c35b0
  6c34bf:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6c34c2:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6c34c9:	48 63 d2             	movsxd rdx,edx
  6c34cc:	48 c1 e2 02          	shl    rdx,0x2
  6c34d0:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  6c34d4:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c34db:	48 05 88 02 00 00    	add    rax,0x288
  6c34e1:	48 89 d6             	mov    rsi,rdx
  6c34e4:	48 89 c7             	mov    rdi,rax
  6c34e7:	e8 e6 1b e3 ff       	call   0x4f50d2
  6c34ec:	48 89 c7             	mov    rdi,rax
  6c34ef:	e8 ee 1d e3 ff       	call   0x4f52e2
  6c34f4:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  6c34fb:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  6c34fe:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6c3505:	48 63 d2             	movsxd rdx,edx
  6c3508:	48 c1 e2 02          	shl    rdx,0x2
  6c350c:	4c 8d 24 10          	lea    r12,[rax+rdx*1]
  6c3510:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6c3513:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6c351a:	48 63 d2             	movsxd rdx,edx
  6c351d:	48 c1 e2 02          	shl    rdx,0x2
  6c3521:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  6c3525:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c352c:	48 05 88 02 00 00    	add    rax,0x288
  6c3532:	48 89 d6             	mov    rsi,rdx
  6c3535:	48 89 c7             	mov    rdi,rax
  6c3538:	e8 95 1b e3 ff       	call   0x4f50d2
  6c353d:	48 89 c7             	mov    rdi,rax
  6c3540:	e8 9d 1d e3 ff       	call   0x4f52e2
  6c3545:	48 89 c3             	mov    rbx,rax
  6c3548:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6c354b:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6c3552:	48 63 d2             	movsxd rdx,edx
  6c3555:	48 c1 e2 02          	shl    rdx,0x2
  6c3559:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  6c355d:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c3564:	48 05 88 02 00 00    	add    rax,0x288
  6c356a:	48 89 d6             	mov    rsi,rdx
  6c356d:	48 89 c7             	mov    rdi,rax
  6c3570:	e8 5d 1b e3 ff       	call   0x4f50d2
  6c3575:	48 89 c7             	mov    rdi,rax
  6c3578:	e8 3f 1d e3 ff       	call   0x4f52bc
  6c357d:	4c 89 e2             	mov    rdx,r12
  6c3580:	48 89 de             	mov    rsi,rbx
  6c3583:	48 89 c7             	mov    rdi,rax
  6c3586:	e8 d0 83 ff ff       	call   0x6bb95b
  6c358b:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  6c358f:	48 8d 95 70 ff ff ff 	lea    rdx,[rbp-0x90]
  6c3596:	48 8d 45 80          	lea    rax,[rbp-0x80]
  6c359a:	48 89 d6             	mov    rsi,rdx
  6c359d:	48 89 c7             	mov    rdi,rax
  6c35a0:	e8 e4 1d e3 ff       	call   0x4f5389
  6c35a5:	84 c0                	test   al,al
  6c35a7:	74 07                	je     0x6c35b0
  6c35a9:	b8 01 00 00 00       	mov    eax,0x1
  6c35ae:	eb 05                	jmp    0x6c35b5
  6c35b0:	b8 00 00 00 00       	mov    eax,0x0
  6c35b5:	84 c0                	test   al,al
  6c35b7:	74 4d                	je     0x6c3606
  6c35b9:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  6c35bc:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6c35c3:	48 63 d2             	movsxd rdx,edx
  6c35c6:	48 c1 e2 02          	shl    rdx,0x2
  6c35ca:	48 8d 1c 10          	lea    rbx,[rax+rdx*1]
  6c35ce:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6c35d1:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6c35d8:	48 63 d2             	movsxd rdx,edx
  6c35db:	48 c1 e2 02          	shl    rdx,0x2
  6c35df:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  6c35e3:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c35ea:	48 05 88 02 00 00    	add    rax,0x288
  6c35f0:	48 89 d6             	mov    rsi,rdx
  6c35f3:	48 89 c7             	mov    rdi,rax
  6c35f6:	e8 d7 1a e3 ff       	call   0x4f50d2
  6c35fb:	48 89 de             	mov    rsi,rbx
  6c35fe:	48 89 c7             	mov    rdi,rax
  6c3601:	e8 52 1a e3 ff       	call   0x4f5058
  6c3606:	83 45 d8 01          	add    DWORD PTR [rbp-0x28],0x1
  6c360a:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6c360d:	3b 45 d0             	cmp    eax,DWORD PTR [rbp-0x30]
  6c3610:	0f 9c c0             	setl   al
  6c3613:	84 c0                	test   al,al
  6c3615:	0f 85 84 fe ff ff    	jne    0x6c349f
  6c361b:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  6c361f:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c3622:	3b 45 d0             	cmp    eax,DWORD PTR [rbp-0x30]
  6c3625:	0f 9c c0             	setl   al
  6c3628:	84 c0                	test   al,al
  6c362a:	0f 85 63 fe ff ff    	jne    0x6c3493
  6c3630:	e9 b0 fc ff ff       	jmp    0x6c32e5
  6c3635:	90                   	nop
  6c3636:	eb 01                	jmp    0x6c3639
  6c3638:	90                   	nop
  6c3639:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  6c3640:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6c3643:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  6c364a:	48 8d 35 af eb cf 00 	lea    rsi,[rip+0xcfebaf]        # 0x13c2200
  6c3651:	48 89 c7             	mov    rdi,rax
  6c3654:	b8 00 00 00 00       	mov    eax,0x0
  6c3659:	e8 5a 89 d8 ff       	call   0x44bfb8
  6c365e:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  6c3662:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6c3669:	ba 40 00 00 00       	mov    edx,0x40
  6c366e:	be 00 00 00 00       	mov    esi,0x0
  6c3673:	48 89 c7             	mov    rdi,rax
  6c3676:	e8 ed 7b d8 ff       	call   0x44b268
  6c367b:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c3682:	48 89 c7             	mov    rdi,rax
  6c3685:	e8 c0 82 d9 ff       	call   0x45b94a
  6c368a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6c368d:	48 83 c2 78          	add    rdx,0x78
  6c3691:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6c3694:	48 8d 8d 00 ff ff ff 	lea    rcx,[rbp-0x100]
  6c369b:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  6c36a2:	41 b8 10 00 00 00    	mov    r8d,0x10
  6c36a8:	48 8d 35 bd eb cf 00 	lea    rsi,[rip+0xcfebbd]        # 0x13c226c
  6c36af:	48 89 c7             	mov    rdi,rax
  6c36b2:	ff d3                	call   rbx
  6c36b4:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  6c36b7:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6c36bb:	0f 8e c9 02 00 00    	jle    0x6c398a
  6c36c1:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  6c36c8:	eb 61                	jmp    0x6c372b
  6c36ca:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6c36cd:	48 98                	cdqe
  6c36cf:	8b 94 85 00 ff ff ff 	mov    edx,DWORD PTR [rbp+rax*4-0x100]
  6c36d6:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c36dd:	89 d6                	mov    esi,edx
  6c36df:	48 89 c7             	mov    rdi,rax
  6c36e2:	e8 27 3d f1 ff       	call   0x5d740e
  6c36e7:	85 c0                	test   eax,eax
  6c36e9:	0f 94 c0             	sete   al
  6c36ec:	84 c0                	test   al,al
  6c36ee:	74 37                	je     0x6c3727
  6c36f0:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6c36f3:	48 98                	cdqe
  6c36f5:	8b 84 85 00 ff ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x100]
  6c36fc:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  6c3703:	4c 8d 05 d6 ea cf 00 	lea    r8,[rip+0xcfead6]        # 0x13c21e0
  6c370a:	48 89 d1             	mov    rcx,rdx
  6c370d:	89 c2                	mov    edx,eax
  6c370f:	48 8d 35 6a eb cf 00 	lea    rsi,[rip+0xcfeb6a]        # 0x13c2280
  6c3716:	bf 03 00 00 00       	mov    edi,0x3
  6c371b:	b8 00 00 00 00       	mov    eax,0x0
  6c3720:	e8 77 cb 89 00       	call   0xf6029c
  6c3725:	eb 11                	jmp    0x6c3738
  6c3727:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  6c372b:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6c372e:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  6c3731:	0f 9c c0             	setl   al
  6c3734:	84 c0                	test   al,al
  6c3736:	75 92                	jne    0x6c36ca
  6c3738:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6c373b:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  6c373e:	0f 85 49 02 00 00    	jne    0x6c398d
  6c3744:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  6c374b:	e9 81 00 00 00       	jmp    0x6c37d1
  6c3750:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6c3753:	48 98                	cdqe
  6c3755:	8b 94 85 00 ff ff ff 	mov    edx,DWORD PTR [rbp+rax*4-0x100]
  6c375c:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c3763:	89 d6                	mov    esi,edx
  6c3765:	48 89 c7             	mov    rdi,rax
  6c3768:	e8 e3 3a f1 ff       	call   0x5d7250
  6c376d:	83 f8 0a             	cmp    eax,0xa
  6c3770:	0f 94 c0             	sete   al
  6c3773:	84 c0                	test   al,al
  6c3775:	74 2c                	je     0x6c37a3
  6c3777:	8b 5d e0             	mov    ebx,DWORD PTR [rbp-0x20]
  6c377a:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6c377d:	48 98                	cdqe
  6c377f:	8b 94 85 00 ff ff ff 	mov    edx,DWORD PTR [rbp+rax*4-0x100]
  6c3786:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c378d:	89 d6                	mov    esi,edx
  6c378f:	48 89 c7             	mov    rdi,rax
  6c3792:	e8 05 3c f1 ff       	call   0x5d739c
  6c3797:	48 63 d3             	movsxd rdx,ebx
  6c379a:	89 84 95 00 ff ff ff 	mov    DWORD PTR [rbp+rdx*4-0x100],eax
  6c37a1:	eb 2a                	jmp    0x6c37cd
  6c37a3:	8b 5d e0             	mov    ebx,DWORD PTR [rbp-0x20]
  6c37a6:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6c37a9:	48 98                	cdqe
  6c37ab:	8b 94 85 00 ff ff ff 	mov    edx,DWORD PTR [rbp+rax*4-0x100]
  6c37b2:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c37b9:	89 d6                	mov    esi,edx
  6c37bb:	48 89 c7             	mov    rdi,rax
  6c37be:	e8 17 2f f5 ff       	call   0x6166da
  6c37c3:	48 63 d3             	movsxd rdx,ebx
  6c37c6:	89 84 95 00 ff ff ff 	mov    DWORD PTR [rbp+rdx*4-0x100],eax
  6c37cd:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  6c37d1:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6c37d4:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  6c37d7:	0f 9c c0             	setl   al
  6c37da:	84 c0                	test   al,al
  6c37dc:	0f 85 6e ff ff ff    	jne    0x6c3750
  6c37e2:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  6c37e9:	e9 86 01 00 00       	jmp    0x6c3974
  6c37ee:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  6c37f5:	e9 65 01 00 00       	jmp    0x6c395f
  6c37fa:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6c37fd:	48 98                	cdqe
  6c37ff:	8b 94 85 00 ff ff ff 	mov    edx,DWORD PTR [rbp+rax*4-0x100]
  6c3806:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6c3809:	48 98                	cdqe
  6c380b:	8b 84 85 00 ff ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x100]
  6c3812:	39 c2                	cmp    edx,eax
  6c3814:	0f 84 eb 00 00 00    	je     0x6c3905
  6c381a:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6c381d:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6c3824:	48 63 d2             	movsxd rdx,edx
  6c3827:	48 c1 e2 02          	shl    rdx,0x2
  6c382b:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  6c382f:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c3836:	48 05 b8 02 00 00    	add    rax,0x2b8
  6c383c:	48 89 d6             	mov    rsi,rdx
  6c383f:	48 89 c7             	mov    rdi,rax
  6c3842:	e8 8b 18 e3 ff       	call   0x4f50d2
  6c3847:	48 89 c7             	mov    rdi,rax
  6c384a:	e8 93 1a e3 ff       	call   0x4f52e2
  6c384f:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  6c3853:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6c3856:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6c385d:	48 63 d2             	movsxd rdx,edx
  6c3860:	48 c1 e2 02          	shl    rdx,0x2
  6c3864:	4c 8d 24 10          	lea    r12,[rax+rdx*1]
  6c3868:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6c386b:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6c3872:	48 63 d2             	movsxd rdx,edx
  6c3875:	48 c1 e2 02          	shl    rdx,0x2
  6c3879:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  6c387d:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c3884:	48 05 b8 02 00 00    	add    rax,0x2b8
  6c388a:	48 89 d6             	mov    rsi,rdx
  6c388d:	48 89 c7             	mov    rdi,rax
  6c3890:	e8 3d 18 e3 ff       	call   0x4f50d2
  6c3895:	48 89 c7             	mov    rdi,rax
  6c3898:	e8 45 1a e3 ff       	call   0x4f52e2
  6c389d:	48 89 c3             	mov    rbx,rax
  6c38a0:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6c38a3:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6c38aa:	48 63 d2             	movsxd rdx,edx
  6c38ad:	48 c1 e2 02          	shl    rdx,0x2
  6c38b1:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  6c38b5:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c38bc:	48 05 b8 02 00 00    	add    rax,0x2b8
  6c38c2:	48 89 d6             	mov    rsi,rdx
  6c38c5:	48 89 c7             	mov    rdi,rax
  6c38c8:	e8 05 18 e3 ff       	call   0x4f50d2
  6c38cd:	48 89 c7             	mov    rdi,rax
  6c38d0:	e8 e7 19 e3 ff       	call   0x4f52bc
  6c38d5:	4c 89 e2             	mov    rdx,r12
  6c38d8:	48 89 de             	mov    rsi,rbx
  6c38db:	48 89 c7             	mov    rdi,rax
  6c38de:	e8 78 80 ff ff       	call   0x6bb95b
  6c38e3:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  6c38e7:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  6c38eb:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  6c38ef:	48 89 d6             	mov    rsi,rdx
  6c38f2:	48 89 c7             	mov    rdi,rax
  6c38f5:	e8 8f 1a e3 ff       	call   0x4f5389
  6c38fa:	84 c0                	test   al,al
  6c38fc:	74 07                	je     0x6c3905
  6c38fe:	b8 01 00 00 00       	mov    eax,0x1
  6c3903:	eb 05                	jmp    0x6c390a
  6c3905:	b8 00 00 00 00       	mov    eax,0x0
  6c390a:	84 c0                	test   al,al
  6c390c:	74 4d                	je     0x6c395b
  6c390e:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6c3911:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6c3918:	48 63 d2             	movsxd rdx,edx
  6c391b:	48 c1 e2 02          	shl    rdx,0x2
  6c391f:	48 8d 1c 10          	lea    rbx,[rax+rdx*1]
  6c3923:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6c3926:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6c392d:	48 63 d2             	movsxd rdx,edx
  6c3930:	48 c1 e2 02          	shl    rdx,0x2
  6c3934:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  6c3938:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c393f:	48 05 b8 02 00 00    	add    rax,0x2b8
  6c3945:	48 89 d6             	mov    rsi,rdx
  6c3948:	48 89 c7             	mov    rdi,rax
  6c394b:	e8 82 17 e3 ff       	call   0x4f50d2
  6c3950:	48 89 de             	mov    rsi,rbx
  6c3953:	48 89 c7             	mov    rdi,rax
  6c3956:	e8 fd 16 e3 ff       	call   0x4f5058
  6c395b:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  6c395f:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6c3962:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  6c3965:	0f 9c c0             	setl   al
  6c3968:	84 c0                	test   al,al
  6c396a:	0f 85 8a fe ff ff    	jne    0x6c37fa
  6c3970:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  6c3974:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6c3977:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  6c397a:	0f 9c c0             	setl   al
  6c397d:	84 c0                	test   al,al
  6c397f:	0f 85 69 fe ff ff    	jne    0x6c37ee
  6c3985:	e9 b6 fc ff ff       	jmp    0x6c3640
  6c398a:	90                   	nop
  6c398b:	eb 01                	jmp    0x6c398e
  6c398d:	90                   	nop
  6c398e:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  6c3995:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6c3998:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  6c399f:	48 8d 35 5a e8 cf 00 	lea    rsi,[rip+0xcfe85a]        # 0x13c2200
  6c39a6:	48 89 c7             	mov    rdi,rax
  6c39a9:	b8 00 00 00 00       	mov    eax,0x0
  6c39ae:	e8 05 86 d8 ff       	call   0x44bfb8
  6c39b3:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  6c39b7:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6c39be:	ba 40 00 00 00       	mov    edx,0x40
  6c39c3:	be 00 00 00 00       	mov    esi,0x0
  6c39c8:	48 89 c7             	mov    rdi,rax
  6c39cb:	e8 98 78 d8 ff       	call   0x44b268
  6c39d0:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c39d7:	48 89 c7             	mov    rdi,rax
  6c39da:	e8 6b 7f d9 ff       	call   0x45b94a
  6c39df:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6c39e2:	48 83 c2 78          	add    rdx,0x78
  6c39e6:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6c39e9:	48 8d 8d 00 ff ff ff 	lea    rcx,[rbp-0x100]
  6c39f0:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  6c39f7:	41 b8 10 00 00 00    	mov    r8d,0x10
  6c39fd:	48 8d 35 c5 e8 cf 00 	lea    rsi,[rip+0xcfe8c5]        # 0x13c22c9
  6c3a04:	48 89 c7             	mov    rdi,rax
  6c3a07:	ff d3                	call   rbx
  6c3a09:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  6c3a0c:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  6c3a10:	0f 8e f2 00 00 00    	jle    0x6c3b08
  6c3a16:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  6c3a1d:	eb 61                	jmp    0x6c3a80
  6c3a1f:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6c3a22:	48 98                	cdqe
  6c3a24:	8b 94 85 00 ff ff ff 	mov    edx,DWORD PTR [rbp+rax*4-0x100]
  6c3a2b:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c3a32:	89 d6                	mov    esi,edx
  6c3a34:	48 89 c7             	mov    rdi,rax
  6c3a37:	e8 d2 39 f1 ff       	call   0x5d740e
  6c3a3c:	85 c0                	test   eax,eax
  6c3a3e:	0f 94 c0             	sete   al
  6c3a41:	84 c0                	test   al,al
  6c3a43:	74 37                	je     0x6c3a7c
  6c3a45:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6c3a48:	48 98                	cdqe
  6c3a4a:	8b 84 85 00 ff ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x100]
  6c3a51:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  6c3a58:	4c 8d 05 81 e7 cf 00 	lea    r8,[rip+0xcfe781]        # 0x13c21e0
  6c3a5f:	48 89 d1             	mov    rcx,rdx
  6c3a62:	89 c2                	mov    edx,eax
  6c3a64:	48 8d 35 6d e8 cf 00 	lea    rsi,[rip+0xcfe86d]        # 0x13c22d8
  6c3a6b:	bf 03 00 00 00       	mov    edi,0x3
  6c3a70:	b8 00 00 00 00       	mov    eax,0x0
  6c3a75:	e8 22 c8 89 00       	call   0xf6029c
  6c3a7a:	eb 11                	jmp    0x6c3a8d
  6c3a7c:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  6c3a80:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6c3a83:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  6c3a86:	0f 9c c0             	setl   al
  6c3a89:	84 c0                	test   al,al
  6c3a8b:	75 92                	jne    0x6c3a1f
  6c3a8d:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6c3a90:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  6c3a93:	75 76                	jne    0x6c3b0b
  6c3a95:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  6c3a9c:	eb 58                	jmp    0x6c3af6
  6c3a9e:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6c3aa1:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6c3aa8:	48 63 d2             	movsxd rdx,edx
  6c3aab:	48 c1 e2 02          	shl    rdx,0x2
  6c3aaf:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  6c3ab3:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  6c3aba:	48 05 98 00 00 00    	add    rax,0x98
  6c3ac0:	48 89 d6             	mov    rsi,rdx
  6c3ac3:	48 89 c7             	mov    rdi,rax
  6c3ac6:	e8 47 72 00 00       	call   0x6cad12
  6c3acb:	48 89 c1             	mov    rcx,rax
  6c3ace:	89 d0                	mov    eax,edx
  6c3ad0:	48 89 8d e0 fe ff ff 	mov    QWORD PTR [rbp-0x120],rcx
  6c3ad7:	89 85 e8 fe ff ff    	mov    DWORD PTR [rbp-0x118],eax
  6c3add:	48 8b 85 e0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x120]
  6c3ae4:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  6c3ae8:	0f b6 85 e8 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x118]
  6c3aef:	88 45 b8             	mov    BYTE PTR [rbp-0x48],al
  6c3af2:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  6c3af6:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6c3af9:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  6c3afc:	0f 9c c0             	setl   al
  6c3aff:	84 c0                	test   al,al
  6c3b01:	75 9b                	jne    0x6c3a9e
  6c3b03:	e9 8d fe ff ff       	jmp    0x6c3995
  6c3b08:	90                   	nop
  6c3b09:	eb 01                	jmp    0x6c3b0c
  6c3b0b:	90                   	nop
  6c3b0c:	bb 01 00 00 00       	mov    ebx,0x1
  6c3b11:	eb 22                	jmp    0x6c3b35
  6c3b13:	89 d3                	mov    ebx,edx
  6c3b15:	49 89 c4             	mov    r12,rax
  6c3b18:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c3b1f:	48 89 c7             	mov    rdi,rax
  6c3b22:	e8 c1 7d d9 ff       	call   0x45b8e8
  6c3b27:	4c 89 e0             	mov    rax,r12
  6c3b2a:	48 63 d3             	movsxd rdx,ebx
  6c3b2d:	48 89 c7             	mov    rdi,rax
  6c3b30:	e8 f3 7c d8 ff       	call   0x44b828
  6c3b35:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c3b3c:	48 89 c7             	mov    rdi,rax
  6c3b3f:	e8 a4 7d d9 ff       	call   0x45b8e8
  6c3b44:	89 d8                	mov    eax,ebx
  6c3b46:	48 81 c4 10 01 00 00 	add    rsp,0x110
  6c3b4d:	5b                   	pop    rbx
  6c3b4e:	41 5c                	pop    r12
  6c3b50:	c9                   	leave
  6c3b51:	c3                   	ret
