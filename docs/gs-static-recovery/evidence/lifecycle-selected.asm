
# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-44c2f0.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000044c2f0 <.data+0x4c2f0>:
  44c2f0:	xor    ebp,ebp
  44c2f2:	mov    r9,rdx
  44c2f5:	pop    rsi
  44c2f6:	mov    rdx,rsp
  44c2f9:	and    rsp,0xfffffffffffffff0
  44c2fd:	push   rax
  44c2fe:	push   rsp
  44c2ff:	mov    r8,0x13540c0
  44c306:	mov    rcx,0x13540d0
  44c30d:	mov    rdi,0x44c3d4
  44c314:	call   0x44be28 ; 0x44be28 __libc_start_main@plt
  44c319:	hlt
  44c31a:	nop
  44c31b:	nop
  44c31c:	sub    rsp,0x8
  44c320:	mov    rax,QWORD PTR [rip+0x1a3e711]        # 0x1e8aa38 ; 0x1e8aa38 GOT __gmon_start__ => 0x0
  44c327:	test   rax,rax
  44c32a:	je     0x44c32e
  44c32c:	call   rax
  44c32e:	add    rsp,0x8
  44c332:	ret
  44c333:	nop
  44c334:	nop
  44c335:	nop
  44c336:	nop
  44c337:	nop
  44c338:	nop
  44c339:	nop
  44c33a:	nop
  44c33b:	nop
  44c33c:	nop
  44c33d:	nop
  44c33e:	nop
  44c33f:	nop
  44c340:	push   rbp
  44c341:	mov    rbp,rsp
  44c344:	push   rbx
  44c345:	sub    rsp,0x8
  44c349:	cmp    BYTE PTR [rip+0x1b0ed28],0x0        # 0x1f5b078
  44c350:	jne    0x44c39d
  44c352:	mov    ebx,0x1c1d290
  44c357:	mov    rax,QWORD PTR [rip+0x1b0ed22]        # 0x1f5b080
  44c35e:	sub    rbx,0x1c1d288
  44c365:	sar    rbx,0x3
  44c369:	sub    rbx,0x1
  44c36d:	cmp    rax,rbx
  44c370:	jae    0x44c396
  44c372:	nop    WORD PTR [rax+rax*1+0x0]
  44c378:	add    rax,0x1
  44c37c:	mov    QWORD PTR [rip+0x1b0ecfd],rax        # 0x1f5b080
  44c383:	call   QWORD PTR [rax*8+0x1c1d288]
  44c38a:	mov    rax,QWORD PTR [rip+0x1b0ecef]        # 0x1f5b080
  44c391:	cmp    rax,rbx
  44c394:	jb     0x44c378
  44c396:	mov    BYTE PTR [rip+0x1b0ecdb],0x1        # 0x1f5b078
  44c39d:	add    rsp,0x8
  44c3a1:	pop    rbx
  44c3a2:	leave
  44c3a3:	ret
  44c3a4:	data16 data16 cs nop WORD PTR [rax+rax*1+0x0]
  44c3b0:	cmp    QWORD PTR [rip+0x17d0ee0],0x0        # 0x1c1d298
  44c3b8:	push   rbp
  44c3b9:	mov    rbp,rsp
  44c3bc:	je     0x44c3d0
  44c3be:	mov    eax,0x0
  44c3c3:	test   rax,rax
  44c3c6:	je     0x44c3d0
  44c3c8:	mov    edi,0x1c1d298
  44c3cd:	leave
  44c3ce:	jmp    rax
  44c3d0:	leave
  44c3d1:	ret
  44c3d2:	nop
  44c3d3:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-44c3d4.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000044c3d4 <.data+0x4c3d4>:
  44c3d4:	push   rbp
  44c3d5:	mov    rbp,rsp
  44c3d8:	push   rbx
  44c3d9:	sub    rsp,0x28
  44c3dd:	mov    DWORD PTR [rbp-0x24],edi
  44c3e0:	mov    QWORD PTR [rbp-0x30],rsi
  44c3e4:	mov    esi,0x1356680 ; 0x1356680 'r_.._2021-03-28_22:32:16'
  44c3e9:	mov    edi,0x1356699 ; 0x1356699 'version: %s \n'
  44c3ee:	mov    eax,0x0
  44c3f3:	call   0x44ae68 ; 0x44ae68 printf@plt
  44c3f8:	mov    DWORD PTR [rbp-0x14],0x1
  44c3ff:	cmp    DWORD PTR [rbp-0x24],0x3
  44c403:	jne    0x44c42d
  44c405:	mov    rax,QWORD PTR [rbp-0x30]
  44c409:	add    rax,0x10
  44c40d:	mov    rbx,QWORD PTR [rax]
  44c410:	mov    rax,QWORD PTR [rbp-0x30]
  44c414:	add    rax,0x8
  44c418:	mov    rax,QWORD PTR [rax]
  44c41b:	mov    rdi,rax
  44c41e:	call   0x44b298 ; 0x44b298 atoi@plt
  44c423:	mov    rsi,rbx
  44c426:	mov    edi,eax
  44c428:	call   0x451fe1
  44c42d:	mov    edi,0x1f5b900
  44c432:	call   0x45220e
  44c437:	test   eax,eax
  44c439:	sete   al
  44c43c:	test   al,al
  44c43e:	je     0x44c45e
  44c440:	mov    edi,0x1f5b900
  44c445:	call   0x452fda
  44c44a:	mov    eax,0x0
  44c44f:	jmp    0x44c478
  44c451:	mov    edi,0x1f5b900
  44c456:	call   0x45318a
  44c45b:	mov    DWORD PTR [rbp-0x14],eax
  44c45e:	cmp    DWORD PTR [rbp-0x14],0x0
  44c462:	setne  al
  44c465:	test   al,al
  44c467:	jne    0x44c451
  44c469:	mov    edi,0x1f5b900
  44c46e:	call   0x452fda
  44c473:	mov    eax,0x1
  44c478:	add    rsp,0x28
  44c47c:	pop    rbx
  44c47d:	leave
  44c47e:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-45220e.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000045220e <.data+0x5220e>:
  45220e:	push   rbp
  45220f:	mov    rbp,rsp
  452212:	push   r12
  452214:	push   rbx
  452215:	sub    rsp,0x24e0
  45221c:	mov    QWORD PTR [rbp-0x24c8],rdi
  452223:	mov    rax,QWORD PTR [rbp-0x24c8]
  45222a:	mov    DWORD PTR [rax+0x7c],0x1
  452231:	mov    esi,0x1
  452236:	mov    edi,0x0
  45223b:	call   0xf55eb6
  452240:	mov    edi,0x1356b82
  452245:	call   0xf55fa3
  45224a:	mov    edx,0x1
  45224f:	mov    esi,0x1356b84 ; 0x1356b84 'Package'
  452254:	mov    edi,0x1356b8c ; 0x1356b8c '\\server_package.ini'
  452259:	call   0xf5590e
  45225e:	mov    edi,0x0
  452263:	call   0xf558fc
  452268:	lea    rax,[rbp-0x20]
  45226c:	mov    rdi,rax
  45226f:	call   0x45b8d2
  452274:	mov    DWORD PTR [rbp-0x4b8],0xffff
  45227e:	mov    DWORD PTR [rbp-0x4bc],0x1
  452288:	lea    rax,[rbp-0x24c0]
  45228f:	add    rax,0x1001
  452295:	mov    edx,0xb
  45229a:	mov    esi,0x1356ba0 ; 0x1356ba0 'GameServer'
  45229f:	mov    rdi,rax
  4522a2:	call   0x44bfc8 ; 0x44bfc8 memcpy@plt
  4522a7:	lea    rax,[rbp-0x24c0]
  4522ae:	mov    edx,0x5
  4522b3:	mov    esi,0x1356bab ; 0x1356bab 'logs'
  4522b8:	mov    rdi,rax
  4522bb:	call   0x44bfc8 ; 0x44bfc8 memcpy@plt
  4522c0:	lea    rax,[rbp-0x24c0]
  4522c7:	mov    esi,0x0
  4522cc:	mov    rdi,rax
  4522cf:	call   0xf6007d
  4522d4:	mov    ecx,0x1356bb0 ; 0x1356bb0 '22:32:16'
  4522d9:	mov    edx,0x1356bb9 ; 0x1356bb9 'Mar 28 2021'
  4522de:	mov    esi,0x1356bc8 ; 0x1356bc8 '[GameSvr][Version:%s %s] begin start up...'
  4522e3:	mov    edi,0x1000006
  4522e8:	mov    eax,0x0
  4522ed:	call   0xf6029c
  4522f2:	lea    rax,[rbp-0x30]
  4522f6:	mov    rdi,rax
  4522f9:	call   0x45b8d2
  4522fe:	mov    edx,0x0
  452303:	mov    esi,0x0
  452308:	mov    edi,0x1356bf3 ; 0x1356bf3 '\\settings\\gs_version.ini'
  45230d:	call   0xf56b28
  452312:	mov    rdx,rax
  452315:	lea    rax,[rbp-0x30]
  452319:	mov    rsi,rdx
  45231c:	mov    rdi,rax
  45231f:	call   0x45b902
  452324:	lea    rax,[rbp-0x30]
  452328:	mov    rdi,rax
  45232b:	call   0x45b932
  452330:	xor    eax,0x1
  452333:	test   al,al
  452335:	je     0x45235f
  452337:	mov    edi,0x1356c10 ; 0x1356c10 "Can't open settings\\gs_version.ini."
  45233c:	call   0x44bf68 ; 0x44bf68 puts@plt
  452341:	mov    esi,0x1356c38 ; 0x1356c38 "[Init] Can't open settings\\gs_version.ini.\n"
  452346:	mov    edi,0x3
  45234b:	mov    eax,0x0
  452350:	call   0xf6029c
  452355:	mov    ebx,0x0
  45235a:	jmp    0x452f93
  45235f:	lea    rax,[rbp-0x30]
  452363:	mov    rdi,rax
  452366:	call   0x45b94a
  45236b:	mov    rdx,QWORD PTR [rax]
  45236e:	add    rdx,0x50
  452372:	mov    rbx,QWORD PTR [rdx]
  452375:	mov    r8d,0x1f5b9f8
  45237b:	mov    ecx,0x0
  452380:	mov    edx,0x1356c64 ; 0x1356c64 'GameSvrVerion'
  452385:	mov    esi,0x1356c72 ; 0x1356c72 'version'
  45238a:	mov    rdi,rax
  45238d:	call   rbx
  45238f:	mov    eax,DWORD PTR [rip+0x1b09663]        # 0x1f5b9f8
  452395:	test   eax,eax
  452397:	jne    0x4523c1
  452399:	mov    edi,0x1356c80 ; 0x1356c80 'Got version is 0 from gs_version.ini, error.'
  45239e:	call   0x44bf68 ; 0x44bf68 puts@plt
  4523a3:	mov    esi,0x1356cb0 ; 0x1356cb0 '[Init] Got version is 0 from gs_version.ini, error.\n'
  4523a8:	mov    edi,0x3
  4523ad:	mov    eax,0x0
  4523b2:	call   0xf6029c
  4523b7:	mov    ebx,0x0
  4523bc:	jmp    0x452f93
  4523c1:	mov    edx,DWORD PTR [rip+0x1b09631]        # 0x1f5b9f8
  4523c7:	mov    rax,QWORD PTR [rbp-0x24c8]
  4523ce:	mov    DWORD PTR [rax+0xc],edx
  4523d1:	call   0xfa0143
  4523d6:	mov    edx,0x0
  4523db:	mov    esi,0x0
  4523e0:	mov    edi,0x1356ce5 ; 0x1356ce5 'version.ini'
  4523e5:	call   0xf56b28
  4523ea:	mov    rdx,rax
  4523ed:	lea    rax,[rbp-0x20]
  4523f1:	mov    rsi,rdx
  4523f4:	mov    rdi,rax
  4523f7:	call   0x45b902
  4523fc:	lea    rax,[rbp-0x20]
  452400:	mov    rdi,rax
  452403:	call   0x45b932
  452408:	test   al,al
  45240a:	je     0x45247e
  45240c:	lea    rax,[rbp-0x20]
  452410:	mov    rdi,rax
  452413:	call   0x45b94a
  452418:	mov    rdx,QWORD PTR [rax]
  45241b:	add    rdx,0x50
  45241f:	mov    rbx,QWORD PTR [rdx]
  452422:	mov    edx,DWORD PTR [rip+0x1b095d0]        # 0x1f5b9f8
  452428:	lea    rcx,[rbp-0x44]
  45242c:	mov    r8,rcx
  45242f:	mov    ecx,edx
  452431:	mov    edx,0x1356cf1 ; 0x1356cf1 'Upper'
  452436:	mov    esi,0x1356cf7 ; 0x1356cf7 'Version'
  45243b:	mov    rdi,rax
  45243e:	call   rbx
  452440:	mov    edx,DWORD PTR [rbp-0x44]
  452443:	mov    rax,QWORD PTR [rbp-0x24c8]
  45244a:	mov    esi,edx
  45244c:	mov    rdi,rax
  45244f:	call   0x45b7f6
  452454:	mov    rax,QWORD PTR [rbp-0x24c8]
  45245b:	mov    edx,DWORD PTR [rax+0xc]
  45245e:	mov    eax,DWORD PTR [rip+0x1b09594]        # 0x1f5b9f8
  452464:	mov    ecx,edx
  452466:	mov    edx,eax
  452468:	mov    esi,0x1356d00 ; 0x1356d00 'Succeeded in loading version.ini. Lower Version:%d Upper Version:%d'
  45246d:	mov    edi,0x1000006
  452472:	mov    eax,0x0
  452477:	call   0xf6029c
  45247c:	jmp    0x4524b1
  45247e:	mov    edx,DWORD PTR [rip+0x1b09574]        # 0x1f5b9f8
  452484:	mov    rax,QWORD PTR [rbp-0x24c8]
  45248b:	mov    esi,edx
  45248d:	mov    rdi,rax
  452490:	call   0x45b7f6
  452495:	mov    eax,DWORD PTR [rip+0x1b0955d]        # 0x1f5b9f8
  45249b:	mov    edx,eax
  45249d:	mov    esi,0x1356d48 ; 0x1356d48 "[Init] Can't open version.ini. GAMESVR_VERSION=%d "
  4524a2:	mov    edi,0x1000003
  4524a7:	mov    eax,0x0
  4524ac:	call   0xf6029c
  4524b1:	mov    edx,0x0
  4524b6:	mov    esi,0x0
  4524bb:	mov    edi,0x1356d7b ; 0x1356d7b 'servercfg.ini'
  4524c0:	call   0xf56b28
  4524c5:	mov    rdx,rax
  4524c8:	lea    rax,[rbp-0x20]
  4524cc:	mov    rsi,rdx
  4524cf:	mov    rdi,rax
  4524d2:	call   0x45b902
  4524d7:	lea    rax,[rbp-0x20]
  4524db:	mov    rdi,rax
  4524de:	call   0x45b932
  4524e3:	xor    eax,0x1
  4524e6:	test   al,al
  4524e8:	je     0x452508
  4524ea:	mov    esi,0x1356d90 ; 0x1356d90 "[Init] Can't open servercfg.ini"
  4524ef:	mov    edi,0x3
  4524f4:	mov    eax,0x0
  4524f9:	call   0xf6029c
  4524fe:	mov    ebx,0x0
  452503:	jmp    0x452f93
  452508:	call   0x45b7b6
  45250d:	test   eax,eax
  45250f:	sete   al
  452512:	test   al,al
  452514:	je     0x4525a7
  45251a:	lea    rax,[rbp-0x20]
  45251e:	mov    rdi,rax
  452521:	call   0x45b94a
  452526:	mov    rdx,QWORD PTR [rax]
  452529:	add    rdx,0x50
  45252d:	mov    rbx,QWORD PTR [rdx]
  452530:	lea    rdx,[rbp-0x48]
  452534:	mov    r8,rdx
  452537:	mov    ecx,0x1a05
  45253c:	mov    edx,0x1356db0 ; 0x1356db0 'Port'
  452541:	mov    esi,0x1356ba0 ; 0x1356ba0 'GameServer'
  452546:	mov    rdi,rax
  452549:	call   rbx
  45254b:	lea    rax,[rbp-0x20]
  45254f:	mov    rdi,rax
  452552:	call   0x45b94a
  452557:	mov    rdx,QWORD PTR [rax]
  45255a:	add    rdx,0x48
  45255e:	mov    rbx,QWORD PTR [rdx]
  452561:	lea    rdx,[rbp-0x1a0]
  452568:	mov    r9d,0x20
  45256e:	mov    r8,rdx
  452571:	mov    ecx,0x1356db5
  452576:	mov    edx,0x1356db6
  45257b:	mov    esi,0x1356ba0 ; 0x1356ba0 'GameServer'
  452580:	mov    rdi,rax
  452583:	call   rbx
  452585:	mov    eax,DWORD PTR [rbp-0x48]
  452588:	test   eax,eax
  45258a:	jne    0x452593
  45258c:	mov    DWORD PTR [rbp-0x48],0x1a05
  452593:	mov    eax,DWORD PTR [rbp-0x48]
  452596:	lea    rdx,[rbp-0x1a0]
  45259d:	mov    rsi,rdx
  4525a0:	mov    edi,eax
  4525a2:	call   0x451fe1
  4525a7:	lea    rax,[rbp-0x20]
  4525ab:	mov    rdi,rax
  4525ae:	call   0x45b94a
  4525b3:	mov    rdx,QWORD PTR [rax]
  4525b6:	add    rdx,0x48
  4525ba:	mov    rbx,QWORD PTR [rdx]
  4525bd:	mov    rdx,QWORD PTR [rbp-0x24c8]
  4525c4:	add    rdx,0x2c
  4525c8:	mov    r9d,0x10
  4525ce:	mov    r8,rdx
  4525d1:	mov    ecx,0x1356db5
  4525d6:	mov    edx,0x1356db6
  4525db:	mov    esi,0x1356db9 ; 0x1356db9 'Gateway'
  4525e0:	mov    rdi,rax
  4525e3:	call   rbx
  4525e5:	lea    rax,[rbp-0x20]
  4525e9:	mov    rdi,rax
  4525ec:	call   0x45b94a
  4525f1:	mov    rdx,QWORD PTR [rax]
  4525f4:	add    rdx,0x50
  4525f8:	mov    rbx,QWORD PTR [rdx]
  4525fb:	mov    rdx,QWORD PTR [rbp-0x24c8]
  452602:	add    rdx,0x14
  452606:	mov    r8,rdx
  452609:	mov    ecx,0x1600
  45260e:	mov    edx,0x1356db0 ; 0x1356db0 'Port'
  452613:	mov    esi,0x1356db9 ; 0x1356db9 'Gateway'
  452618:	mov    rdi,rax
  45261b:	call   rbx
  45261d:	lea    rax,[rbp-0x20]
  452621:	mov    rdi,rax
  452624:	call   0x45b94a
  452629:	mov    rdx,QWORD PTR [rax]
  45262c:	add    rdx,0x48
  452630:	mov    rbx,QWORD PTR [rdx]
  452633:	mov    rdx,QWORD PTR [rbp-0x24c8]
  45263a:	add    rdx,0x3c
  45263e:	mov    r9d,0x10
  452644:	mov    r8,rdx
  452647:	mov    ecx,0x1356db5
  45264c:	mov    edx,0x1356db6
  452651:	mov    esi,0x1356dc1 ; 0x1356dc1 'Database'
  452656:	mov    rdi,rax
  452659:	call   rbx
  45265b:	lea    rax,[rbp-0x20]
  45265f:	mov    rdi,rax
  452662:	call   0x45b94a
  452667:	mov    rdx,QWORD PTR [rax]
  45266a:	add    rdx,0x50
  45266e:	mov    rbx,QWORD PTR [rdx]
  452671:	mov    rdx,QWORD PTR [rbp-0x24c8]
  452678:	add    rdx,0x18
  45267c:	mov    r8,rdx
  45267f:	mov    ecx,0x1389
  452684:	mov    edx,0x1356db0 ; 0x1356db0 'Port'
  452689:	mov    esi,0x1356dc1 ; 0x1356dc1 'Database'
  45268e:	mov    rdi,rax
  452691:	call   rbx
  452693:	lea    rax,[rbp-0x20]
  452697:	mov    rdi,rax
  45269a:	call   0x45b94a
  45269f:	mov    rdx,QWORD PTR [rax]
  4526a2:	add    rdx,0x48
  4526a6:	mov    rbx,QWORD PTR [rdx]
  4526a9:	mov    rdx,QWORD PTR [rbp-0x24c8]
  4526b0:	add    rdx,0x4c
  4526b4:	mov    r9d,0x10
  4526ba:	mov    r8,rdx
  4526bd:	mov    ecx,0x1356db5
  4526c2:	mov    edx,0x1356db6
  4526c7:	mov    esi,0x1356dca ; 0x1356dca 'Transfer'
  4526cc:	mov    rdi,rax
  4526cf:	call   rbx
  4526d1:	lea    rax,[rbp-0x20]
  4526d5:	mov    rdi,rax
  4526d8:	call   0x45b94a
  4526dd:	mov    rdx,QWORD PTR [rax]
  4526e0:	add    rdx,0x50
  4526e4:	mov    rbx,QWORD PTR [rdx]
  4526e7:	mov    rdx,QWORD PTR [rbp-0x24c8]
  4526ee:	add    rdx,0x1c
  4526f2:	mov    r8,rdx
  4526f5:	mov    ecx,0x138b
  4526fa:	mov    edx,0x1356db0 ; 0x1356db0 'Port'
  4526ff:	mov    esi,0x1356dca ; 0x1356dca 'Transfer'
  452704:	mov    rdi,rax
  452707:	call   rbx
  452709:	lea    rax,[rbp-0x20]
  45270d:	mov    rdi,rax
  452710:	call   0x45b94a
  452715:	mov    rdx,QWORD PTR [rax]
  452718:	add    rdx,0x48
  45271c:	mov    rbx,QWORD PTR [rdx]
  45271f:	mov    rdx,QWORD PTR [rbp-0x24c8]
  452726:	add    rdx,0x5c
  45272a:	mov    r9d,0x10
  452730:	mov    r8,rdx
  452733:	mov    ecx,0x1356db5
  452738:	mov    edx,0x1356db6
  45273d:	mov    esi,0x1356dd3 ; 0x1356dd3 'Chat'
  452742:	mov    rdi,rax
  452745:	call   rbx
  452747:	lea    rax,[rbp-0x20]
  45274b:	mov    rdi,rax
  45274e:	call   0x45b94a
  452753:	mov    rdx,QWORD PTR [rax]
  452756:	add    rdx,0x50
  45275a:	mov    rbx,QWORD PTR [rdx]
  45275d:	mov    rdx,QWORD PTR [rbp-0x24c8]
  452764:	add    rdx,0x20
  452768:	mov    r8,rdx
  45276b:	mov    ecx,0x138c
  452770:	mov    edx,0x1356db0 ; 0x1356db0 'Port'
  452775:	mov    esi,0x1356dd3 ; 0x1356dd3 'Chat'
  45277a:	mov    rdi,rax
  45277d:	call   rbx
  45277f:	lea    rax,[rbp-0x20]
  452783:	mov    rdi,rax
  452786:	call   0x45b94a
  45278b:	mov    rdx,QWORD PTR [rax]
  45278e:	add    rdx,0x48
  452792:	mov    rbx,QWORD PTR [rdx]
  452795:	mov    rdx,QWORD PTR [rbp-0x24c8]
  45279c:	add    rdx,0x6c
  4527a0:	mov    r9d,0x10
  4527a6:	mov    r8,rdx
  4527a9:	mov    ecx,0x1356db5
  4527ae:	mov    edx,0x1356db6
  4527b3:	mov    esi,0x1356dd8 ; 0x1356dd8 'Tong'
  4527b8:	mov    rdi,rax
  4527bb:	call   rbx
  4527bd:	lea    rax,[rbp-0x20]
  4527c1:	mov    rdi,rax
  4527c4:	call   0x45b94a
  4527c9:	mov    rdx,QWORD PTR [rax]
  4527cc:	add    rdx,0x50
  4527d0:	mov    rbx,QWORD PTR [rdx]
  4527d3:	mov    rdx,QWORD PTR [rbp-0x24c8]
  4527da:	add    rdx,0x24
  4527de:	mov    r8,rdx
  4527e1:	mov    ecx,0x138d
  4527e6:	mov    edx,0x1356db0 ; 0x1356db0 'Port'
  4527eb:	mov    esi,0x1356dd8 ; 0x1356dd8 'Tong'
  4527f0:	mov    rdi,rax
  4527f3:	call   rbx
  4527f5:	mov    DWORD PTR [rbp-0x34],0x0
  4527fc:	lea    rax,[rbp-0x20]
  452800:	mov    rdi,rax
  452803:	call   0x45b94a
  452808:	mov    rdx,QWORD PTR [rax]
  45280b:	add    rdx,0x50
  45280f:	mov    rbx,QWORD PTR [rdx]
  452812:	lea    rdx,[rbp-0x34]
  452816:	mov    r8,rdx
  452819:	mov    ecx,0x1
  45281e:	mov    edx,0x1356ddd
  452823:	mov    esi,0x1356df2 ; 0x1356df2 'Server'
  452828:	mov    rdi,rax
  45282b:	call   rbx
  45282d:	lea    rax,[rbp-0x20]
  452831:	mov    rdi,rax
  452834:	call   0x45b94a
  452839:	mov    rdx,QWORD PTR [rax]
  45283c:	add    rdx,0x50
  452840:	mov    rbx,QWORD PTR [rdx]
  452843:	mov    rdx,QWORD PTR [rbp-0x24c8]
  45284a:	add    rdx,0x28
  45284e:	mov    r8,rdx
  452851:	mov    ecx,0x1
  452856:	mov    edx,0x1356df9
  45285b:	mov    esi,0x1356ba0 ; 0x1356ba0 'GameServer'
  452860:	mov    rdi,rax
  452863:	call   rbx
  452865:	mov    eax,DWORD PTR [rbp-0x34]
  452868:	cmp    eax,0x1
  45286b:	je     0x4528ae
  45286d:	mov    rax,QWORD PTR [rbp-0x24c8]
  452874:	mov    eax,DWORD PTR [rax+0x28]
  452877:	test   eax,eax
  452879:	je     0x4528ae
  45287b:	mov    rax,QWORD PTR [rbp-0x24c8]
  452882:	mov    edx,DWORD PTR [rax+0x28]
  452885:	mov    eax,DWORD PTR [rbp-0x34]
  452888:	mov    ecx,edx
  45288a:	mov    edx,eax
  45288c:	mov    esi,0x1356e00 ; 0x1356e00 'Server.IS_INTERNAL_TEST_SVR=%d but GameServer.GM=%d error, disable GM system'
  452891:	mov    edi,0x1000003
  452896:	mov    eax,0x0
  45289b:	call   0xf6029c
  4528a0:	mov    rax,QWORD PTR [rbp-0x24c8]
  4528a7:	mov    DWORD PTR [rax+0x28],0x1
  4528ae:	lea    rax,[rbp-0x20]
  4528b2:	mov    rdi,rax
  4528b5:	call   0x45b94a
  4528ba:	mov    rdx,QWORD PTR [rax]
  4528bd:	add    rdx,0x50
  4528c1:	mov    rbx,QWORD PTR [rdx]
  4528c4:	mov    rdx,QWORD PTR [rbp-0x24c8]
  4528cb:	add    rdx,0x8
  4528cf:	mov    r8,rdx
  4528d2:	mov    ecx,0xa
  4528d7:	mov    edx,0x1356e4d
  4528dc:	mov    esi,0x1356e57 ; 0x1356e57 'Overload'
  4528e1:	mov    rdi,rax
  4528e4:	call   rbx
  4528e6:	lea    rax,[rbp-0x20]
  4528ea:	mov    rdi,rax
  4528ed:	call   0x45b94a
  4528f2:	mov    rdx,QWORD PTR [rax]
  4528f5:	add    rdx,0x48
  4528f9:	mov    rbx,QWORD PTR [rdx]
  4528fc:	lea    rdx,[rbp-0x70]
  452900:	mov    r9d,0x20
  452906:	mov    r8,rdx
  452909:	mov    ecx,0x1356db5
  45290e:	mov    edx,0x1356e60 ; 0x1356e60 'LocalIP'
  452913:	mov    esi,0x1356e68 ; 0x1356e68 'Net'
  452918:	mov    rdi,rax
  45291b:	call   rbx
  45291d:	lea    rax,[rbp-0x20]
  452921:	mov    rdi,rax
  452924:	call   0x45b94a
  452929:	mov    rdx,QWORD PTR [rax]
  45292c:	add    rdx,0x48
  452930:	mov    rbx,QWORD PTR [rdx]
  452933:	lea    rdx,[rbp-0x90]
  45293a:	mov    r9d,0x20
  452940:	mov    r8,rdx
  452943:	mov    ecx,0x1356db5
  452948:	mov    edx,0x1356e6c ; 0x1356e6c 'ExternalIP'
  45294d:	mov    esi,0x1356e68 ; 0x1356e68 'Net'
  452952:	mov    rdi,rax
  452955:	call   rbx
  452957:	mov    rax,QWORD PTR [rbp-0x24c8]
  45295e:	mov    eax,DWORD PTR [rax+0x8]
  452961:	test   eax,eax
  452963:	jg     0x452979
  452965:	mov    edi,0x1356e78 ; 0x1356e78 'Maximal connection number <= 0!'
  45296a:	call   0x44bf68 ; 0x44bf68 puts@plt
  45296f:	mov    ebx,0x0
  452974:	jmp    0x452f93
  452979:	lea    rdx,[rbp-0x90]
  452980:	lea    rcx,[rbp-0x70]
  452984:	mov    rax,QWORD PTR [rbp-0x24c8]
  45298b:	mov    rsi,rcx
  45298e:	mov    rdi,rax
  452991:	call   0x455ab2
  452996:	mov    QWORD PTR [rbp-0x4b0],0x0
  4529a1:	lea    rbx,[rbp-0x4a8]
  4529a8:	mov    eax,0x0
  4529ad:	mov    edx,0x3f
  4529b2:	mov    rdi,rbx
  4529b5:	mov    rcx,rdx
  4529b8:	rep stos QWORD PTR es:[rdi],rax
  4529bb:	mov    rax,QWORD PTR [rbp-0x24c8]
  4529c2:	add    rax,0x4
  4529c6:	add    rax,0x3
  4529ca:	movzx  eax,BYTE PTR [rax]
  4529cd:	movzx  r8d,al
  4529d1:	mov    rax,QWORD PTR [rbp-0x24c8]
  4529d8:	add    rax,0x4
  4529dc:	add    rax,0x2
  4529e0:	movzx  eax,BYTE PTR [rax]
  4529e3:	movzx  edi,al
  4529e6:	mov    rax,QWORD PTR [rbp-0x24c8]
  4529ed:	add    rax,0x4
  4529f1:	add    rax,0x1
  4529f5:	movzx  eax,BYTE PTR [rax]
  4529f8:	movzx  esi,al
  4529fb:	mov    rax,QWORD PTR [rbp-0x24c8]
  452a02:	add    rax,0x4
  452a06:	movzx  eax,BYTE PTR [rax]
  452a09:	movzx  ebx,al
  452a0c:	mov    rax,QWORD PTR [rbp-0x24c8]
  452a13:	add    rax,0x3
  452a17:	movzx  eax,BYTE PTR [rax]
  452a1a:	movzx  r9d,al
  452a1e:	mov    rax,QWORD PTR [rbp-0x24c8]
  452a25:	add    rax,0x2
  452a29:	movzx  eax,BYTE PTR [rax]
  452a2c:	movzx  r10d,al
  452a30:	mov    rax,QWORD PTR [rbp-0x24c8]
  452a37:	add    rax,0x1
  452a3b:	movzx  eax,BYTE PTR [rax]
  452a3e:	movzx  ecx,al
  452a41:	mov    rax,QWORD PTR [rbp-0x24c8]
  452a48:	movzx  eax,BYTE PTR [rax]
  452a4b:	movzx  edx,al
  452a4e:	lea    rax,[rbp-0x4b0]
  452a55:	mov    DWORD PTR [rsp+0x18],r8d
  452a5a:	mov    DWORD PTR [rsp+0x10],edi
  452a5e:	mov    DWORD PTR [rsp+0x8],esi
  452a62:	mov    DWORD PTR [rsp],ebx
  452a65:	mov    r8d,r10d
  452a68:	mov    esi,0x1356e98 ; 0x1356e98 'This ServerIP : %d.%d.%d.%d : %d.%d.%d.%d\n'
  452a6d:	mov    rdi,rax
  452a70:	mov    eax,0x0
  452a75:	call   0x44bfb8 ; 0x44bfb8 sprintf@plt
  452a7a:	lea    rax,[rbp-0x4b0]
  452a81:	mov    rdi,rax
  452a84:	mov    eax,0x0
  452a89:	call   0x44ae68 ; 0x44ae68 printf@plt
  452a8e:	lea    rax,[rbp-0x4b0]
  452a95:	mov    rsi,rax
  452a98:	mov    edi,0x6
  452a9d:	mov    eax,0x0
  452aa2:	call   0xf6029c
  452aa7:	mov    rax,QWORD PTR [rbp-0x24c8]
  452aae:	mov    eax,DWORD PTR [rax+0x8]
  452ab1:	mov    esi,eax
  452ab3:	mov    edi,0x1f65800
  452ab8:	call   0x485fd8
  452abd:	xor    eax,0x1
  452ac0:	test   al,al
  452ac2:	je     0x452ace
  452ac4:	mov    ebx,0x0
  452ac9:	jmp    0x452f93
  452ace:	mov    QWORD PTR [rbp-0x1a0],0x0
  452ad9:	lea    rdx,[rbp-0x198]
  452ae0:	mov    eax,0x0
  452ae5:	mov    ecx,0x1f
  452aea:	mov    rdi,rdx
  452aed:	rep stos QWORD PTR es:[rdi],rax
  452af0:	mov    rdx,rdi
  452af3:	mov    DWORD PTR [rdx],eax
  452af5:	add    rdx,0x4
  452af9:	lea    rax,[rbp-0x20]
  452afd:	mov    rdi,rax
  452b00:	call   0x45b94a
  452b05:	mov    rdx,QWORD PTR [rax]
  452b08:	add    rdx,0x48
  452b0c:	mov    rbx,QWORD PTR [rdx]
  452b0f:	lea    rdx,[rbp-0x1a0]
  452b16:	mov    r9d,0x104
  452b1c:	mov    r8,rdx
  452b1f:	mov    ecx,0x1356ec8
  452b24:	mov    edx,0x1356ee8
  452b29:	mov    esi,0x1356eec
  452b2e:	mov    rdi,rax
  452b31:	call   rbx
  452b33:	lea    rax,[rbp-0x20]
  452b37:	mov    rdi,rax
  452b3a:	call   0x45b94a
  452b3f:	mov    rdx,QWORD PTR [rax]
  452b42:	add    rdx,0x50
  452b46:	mov    rbx,QWORD PTR [rdx]
  452b49:	lea    rdx,[rbp-0x4c]
  452b4d:	mov    r8,rdx
  452b50:	mov    ecx,0x708
  452b55:	mov    edx,0x1356ef4
  452b5a:	mov    esi,0x1356eec
  452b5f:	mov    rdi,rax
  452b62:	call   rbx
  452b64:	lea    rax,[rbp-0x20]
  452b68:	mov    rdi,rax
  452b6b:	call   0x45b94a
  452b70:	mov    rdx,QWORD PTR [rax]
  452b73:	add    rdx,0xa8
  452b7a:	mov    rbx,QWORD PTR [rdx]
  452b7d:	lea    rdx,[rbp-0x50]
  452b81:	mov    rcx,rdx
  452b84:	mov    edx,0x1356efd
  452b89:	mov    esi,0x1356eec
  452b8e:	mov    rdi,rax
  452b91:	call   rbx
  452b93:	mov    QWORD PTR [rbp-0x2b0],0x0
  452b9e:	lea    rdx,[rbp-0x2a8]
  452ba5:	mov    eax,0x0
  452baa:	mov    ecx,0x1f
  452baf:	mov    rdi,rdx
  452bb2:	rep stos QWORD PTR es:[rdi],rax
  452bb5:	mov    rdx,rdi
  452bb8:	mov    DWORD PTR [rdx],eax
  452bba:	add    rdx,0x4
  452bbe:	lea    rcx,[rbp-0x70]
  452bc2:	lea    rdx,[rbp-0x90]
  452bc9:	lea    rax,[rbp-0x2b0]
  452bd0:	mov    r8,rcx
  452bd3:	mov    rcx,rdx
  452bd6:	mov    edx,0x1356f01
  452bdb:	mov    esi,0x104
  452be0:	mov    rdi,rax
  452be3:	mov    eax,0x0
  452be8:	call   0x44b588 ; 0x44b588 snprintf@plt
  452bed:	mov    eax,DWORD PTR [rbp-0x50]
  452bf0:	movzx  ecx,al
  452bf3:	mov    eax,DWORD PTR [rbp-0x4c]
  452bf6:	movzx  edx,ax
  452bf9:	lea    rbx,[rbp-0x2b0]
  452c00:	lea    rax,[rbp-0x1a0]
  452c07:	mov    rsi,rbx
  452c0a:	mov    rdi,rax
  452c0d:	call   0x10c8290
  452c12:	call   0x4b3d02
  452c17:	test   eax,eax
  452c19:	sete   al
  452c1c:	test   al,al
  452c1e:	je     0x452c48
  452c20:	mov    esi,0x1356f0d ; 0x1356f0d '[Init] CoreInitialize fail.'
  452c25:	mov    edi,0x3
  452c2a:	mov    eax,0x0
  452c2f:	call   0xf6029c
  452c34:	mov    edi,0x1356f29 ; 0x1356f29 'CoreInitialize fail.'
  452c39:	call   0x44bf68 ; 0x44bf68 puts@plt
  452c3e:	mov    ebx,0x0
  452c43:	jmp    0x452f93
  452c48:	mov    rax,QWORD PTR [rbp-0x24c8]
  452c4f:	mov    rax,QWORD PTR [rax+0x80]
  452c56:	test   rax,rax
  452c59:	jne    0x452c6e
  452c5b:	call   0x673c98
  452c60:	mov    rdx,QWORD PTR [rbp-0x24c8]
  452c67:	mov    QWORD PTR [rdx+0x80],rax
  452c6e:	mov    rax,QWORD PTR [rbp-0x24c8]
  452c75:	lea    rdx,[rax+0x6c]
  452c79:	mov    rax,QWORD PTR [rbp-0x24c8]
  452c80:	mov    rax,QWORD PTR [rax+0x80]
  452c87:	mov    rsi,rdx
  452c8a:	mov    rdi,rax
  452c8d:	call   0x673d52
  452c92:	call   0x45b7b6
  452c97:	mov    ebx,eax
  452c99:	mov    edi,0x1f5b900
  452c9e:	call   0x45b7e4
  452ca3:	mov    ecx,eax
  452ca5:	mov    rax,QWORD PTR [rbp-0x24c8]
  452cac:	mov    rax,QWORD PTR [rax+0x80]
  452cb3:	mov    edx,ebx
  452cb5:	mov    esi,ecx
  452cb7:	mov    rdi,rax
  452cba:	call   0x674f96
  452cbf:	mov    rax,QWORD PTR [rbp-0x24c8]
  452cc6:	mov    rax,QWORD PTR [rax+0x80]
  452ccd:	test   rax,rax
  452cd0:	jne    0x452cfa
  452cd2:	mov    esi,0x1356f40 ; 0x1356f40 '[Init] Failed to Create CoreShell.'
  452cd7:	mov    edi,0x3
  452cdc:	mov    eax,0x0
  452ce1:	call   0xf6029c
  452ce6:	mov    edi,0x1356f63 ; 0x1356f63 'Failed to Create CoreShell.'
  452ceb:	call   0x44bf68 ; 0x44bf68 puts@plt
  452cf0:	mov    ebx,0x0
  452cf5:	jmp    0x452f93
  452cfa:	mov    rax,QWORD PTR [rbp-0x24c8]
  452d01:	mov    edx,DWORD PTR [rax+0x18]
  452d04:	mov    rax,QWORD PTR [rbp-0x24c8]
  452d0b:	add    rax,0x3c
  452d0f:	lea    rcx,[rbp-0x70]
  452d13:	mov    r9,rcx
  452d16:	mov    r8d,edx
  452d19:	mov    rcx,rax
  452d1c:	mov    edx,0x1
  452d21:	mov    esi,0x1356dc1 ; 0x1356dc1 'Database'
  452d26:	mov    edi,0x1f66120
  452d2b:	call   0x495370
  452d30:	xor    eax,0x1
  452d33:	test   al,al
  452d35:	je     0x452d41
  452d37:	mov    ebx,0x0
  452d3c:	jmp    0x452f93
  452d41:	mov    rax,QWORD PTR [rbp-0x24c8]
  452d48:	mov    edx,DWORD PTR [rax+0x1c]
  452d4b:	mov    rax,QWORD PTR [rbp-0x24c8]
  452d52:	add    rax,0x4c
  452d56:	lea    rcx,[rbp-0x70]
  452d5a:	mov    r9,rcx
  452d5d:	mov    r8d,edx
  452d60:	mov    rcx,rax
  452d63:	mov    edx,0x0
  452d68:	mov    esi,0x1356f7f ; 0x1356f7f 'RelayHost'
  452d6d:	mov    edi,0x1f5de20
  452d72:	call   0x46c1bc
  452d77:	xor    eax,0x1
  452d7a:	test   al,al
  452d7c:	je     0x452d88
  452d7e:	mov    ebx,0x0
  452d83:	jmp    0x452f93
  452d88:	mov    rax,QWORD PTR [rbp-0x24c8]
  452d8f:	mov    edx,DWORD PTR [rax+0x20]
  452d92:	mov    rax,QWORD PTR [rbp-0x24c8]
  452d99:	add    rax,0x5c
  452d9d:	lea    rcx,[rbp-0x70]
  452da1:	mov    r9,rcx
  452da4:	mov    r8d,edx
  452da7:	mov    rcx,rax
  452daa:	mov    edx,0x0
  452daf:	mov    esi,0x1356f89 ; 0x1356f89 'RelayChat'
  452db4:	mov    edi,0x1f5d5a0
  452db9:	call   0x495370
  452dbe:	mov    rax,QWORD PTR [rbp-0x24c8]
  452dc5:	mov    edx,DWORD PTR [rax+0x24]
  452dc8:	mov    rax,QWORD PTR [rbp-0x24c8]
  452dcf:	add    rax,0x6c
  452dd3:	lea    rcx,[rbp-0x70]
  452dd7:	mov    r9,rcx
  452dda:	mov    r8d,edx
  452ddd:	mov    rcx,rax
  452de0:	mov    edx,0x0
  452de5:	mov    esi,0x1356f93 ; 0x1356f93 'RelayTong'
  452dea:	mov    edi,0x1f64700
  452def:	call   0x495370
  452df4:	mov    rax,QWORD PTR [rbp-0x24c8]
  452dfb:	mov    edx,DWORD PTR [rax+0x14]
  452dfe:	mov    rax,QWORD PTR [rbp-0x24c8]
  452e05:	add    rax,0x2c
  452e09:	lea    rcx,[rbp-0x70]
  452e0d:	mov    r9,rcx
  452e10:	mov    r8d,edx
  452e13:	mov    rcx,rax
  452e16:	mov    edx,0x1
  452e1b:	mov    esi,0x1356db9 ; 0x1356db9 'Gateway'
  452e20:	mov    edi,0x1f64f80
  452e25:	call   0x495370
  452e2a:	xor    eax,0x1
  452e2d:	test   al,al
  452e2f:	je     0x452e3b
  452e31:	mov    ebx,0x0
  452e36:	jmp    0x452f93
  452e3b:	mov    rax,QWORD PTR [rbp-0x24c8]
  452e42:	add    rax,0x88
  452e48:	mov    rdi,rax
  452e4b:	call   0xf6295a
  452e50:	mov    rax,QWORD PTR [rbp-0x24c8]
  452e57:	mov    DWORD PTR [rax+0x10],0x0
  452e5e:	mov    edx,0x47f2d8
  452e63:	mov    rax,QWORD PTR [rbp-0x24c8]
  452e6a:	mov    rax,QWORD PTR [rax+0x80]
  452e71:	mov    ecx,0x0
  452e76:	mov    esi,0x9
  452e7b:	mov    rdi,rax
  452e7e:	call   0x676a16
  452e83:	mov    ecx,0x485e1e
  452e88:	mov    edx,0x485df4
  452e8d:	mov    rax,QWORD PTR [rbp-0x24c8]
  452e94:	mov    rax,QWORD PTR [rax+0x80]
  452e9b:	mov    esi,0x1
  452ea0:	mov    rdi,rax
  452ea3:	call   0x676a16
  452ea8:	mov    edx,0x48ec68
  452ead:	mov    rax,QWORD PTR [rbp-0x24c8]
  452eb4:	mov    rax,QWORD PTR [rax+0x80]
  452ebb:	mov    ecx,0x0
  452ec0:	mov    esi,0x12
  452ec5:	mov    rdi,rax
  452ec8:	call   0x676a16
  452ecd:	mov    rax,QWORD PTR [rbp-0x24c8]
  452ed4:	mov    rax,QWORD PTR [rax+0x80]
  452edb:	mov    ecx,0x0
  452ee0:	mov    edx,0x0
  452ee5:	mov    esi,0x3
  452eea:	mov    rdi,rax
  452eed:	call   0x676a16
  452ef2:	mov    esi,0x1356fa0 ; 0x1356fa0 '[verify_up2date] send Goddess|Relay|Router version request...'
  452ef7:	mov    edi,0x1000006
  452efc:	mov    eax,0x0
  452f01:	call   0xf6029c
  452f06:	lea    rax,[rbp-0x40]
  452f0a:	mov    edx,0xb
  452f0f:	mov    esi,0x0
  452f14:	mov    rdi,rax
  452f17:	call   0x44b268 ; 0x44b268 memset@plt
  452f1c:	mov    BYTE PTR [rbp-0x40],0xc8
  452f20:	mov    BYTE PTR [rbp-0x3e],0x0
  452f24:	mov    DWORD PTR [rbp-0x3d],0x0
  452f2b:	lea    rax,[rbp-0x40]
  452f2f:	mov    edx,0xb
  452f34:	mov    rsi,rax
  452f37:	mov    edi,0x1f66120
  452f3c:	call   0x48edfe
  452f41:	mov    BYTE PTR [rbp-0x40],0x0
  452f45:	mov    BYTE PTR [rbp-0x3f],0xc8
  452f49:	lea    rax,[rbp-0x40]
  452f4d:	mov    edx,0xb
  452f52:	mov    rsi,rax
  452f55:	mov    edi,0x1f5de20
  452f5a:	call   0x4956a8
  452f5f:	mov    esi,0x1356fe0 ; 0x1356fe0 '[GameSvr] start up OK----------.'
  452f64:	mov    edi,0x6
  452f69:	mov    eax,0x0
  452f6e:	call   0xf6029c
  452f73:	mov    ebx,0x1
  452f78:	jmp    0x452f93
  452f7a:	mov    ebx,edx
  452f7c:	mov    r12,rax
  452f7f:	lea    rax,[rbp-0x30]
  452f83:	mov    rdi,rax
  452f86:	call   0x45b8e8
  452f8b:	mov    rax,r12
  452f8e:	movsxd rdx,ebx
  452f91:	jmp    0x452fa1
  452f93:	lea    rax,[rbp-0x30]
  452f97:	mov    rdi,rax
  452f9a:	call   0x45b8e8
  452f9f:	jmp    0x452fc0
  452fa1:	mov    ebx,edx
  452fa3:	mov    r12,rax
  452fa6:	lea    rax,[rbp-0x20]
  452faa:	mov    rdi,rax
  452fad:	call   0x45b8e8
  452fb2:	mov    rax,r12
  452fb5:	movsxd rdx,ebx
  452fb8:	mov    rdi,rax
  452fbb:	call   0x44b828 ; 0x44b828 _Unwind_Resume@plt
  452fc0:	lea    rax,[rbp-0x20]
  452fc4:	mov    rdi,rax
  452fc7:	call   0x45b8e8
  452fcc:	mov    eax,ebx
  452fce:	add    rsp,0x24e0
  452fd5:	pop    rbx
  452fd6:	pop    r12
  452fd8:	leave
  452fd9:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-452fda.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000452fda <.data+0x52fda>:
  452fda:	push   rbp
  452fdb:	mov    rbp,rsp
  452fde:	sub    rsp,0x70
  452fe2:	mov    QWORD PTR [rbp-0x68],rdi
  452fe6:	mov    edi,0x1f65800
  452feb:	call   0x4862f2
  452ff0:	mov    edi,0x1f5b8c0
  452ff5:	call   0x45b726
  452ffa:	mov    rax,QWORD PTR [rbp-0x68]
  452ffe:	mov    rdi,rax
  453001:	call   0x4551da
  453006:	mov    rax,QWORD PTR [rbp-0x68]
  45300a:	mov    rax,QWORD PTR [rax+0x80]
  453011:	test   rax,rax
  453014:	je     0x453038
  453016:	mov    rax,QWORD PTR [rbp-0x68]
  45301a:	mov    rax,QWORD PTR [rax+0x80]
  453021:	mov    rdi,rax
  453024:	call   0x673d80
  453029:	mov    rax,QWORD PTR [rbp-0x68]
  45302d:	mov    QWORD PTR [rax+0x80],0x0
  453038:	call   0x4b3d1a
  45303d:	mov    edi,0x1f65800
  453042:	call   0x4862fc
  453047:	mov    edi,0x1f64f80
  45304c:	call   0x49563c
  453051:	mov    edi,0x1f64700
  453056:	call   0x49563c
  45305b:	mov    edi,0x1f5d5a0
  453060:	call   0x49563c
  453065:	mov    edi,0x1f5de20
  45306a:	call   0x49563c
  45306f:	mov    edi,0x1f66120
  453074:	call   0x49563c
  453079:	lea    rax,[rbp-0x20]
  45307d:	mov    rdi,rax
  453080:	call   0x45b95c
  453085:	mov    rax,QWORD PTR [rbp-0x68]
  453089:	add    rax,0xb0
  45308f:	mov    rdi,rax
  453092:	call   0x45b972
  453097:	mov    QWORD PTR [rbp-0x20],rax
  45309b:	jmp    0x4530ef
  45309d:	lea    rax,[rbp-0x20]
  4530a1:	mov    rdi,rax
  4530a4:	call   0x45b9fe
  4530a9:	mov    rax,QWORD PTR [rax+0x8]
  4530ad:	mov    QWORD PTR [rbp-0x8],rax
  4530b1:	cmp    QWORD PTR [rbp-0x8],0x0
  4530b6:	je     0x4530de
  4530b8:	cmp    QWORD PTR [rbp-0x8],0x0
  4530bd:	je     0x4530d6
  4530bf:	mov    rax,QWORD PTR [rbp-0x8]
  4530c3:	mov    rax,QWORD PTR [rax]
  4530c6:	add    rax,0x8
  4530ca:	mov    rax,QWORD PTR [rax]
  4530cd:	mov    rdx,QWORD PTR [rbp-0x8]
  4530d1:	mov    rdi,rdx
  4530d4:	call   rax
  4530d6:	mov    QWORD PTR [rbp-0x8],0x0
  4530de:	lea    rax,[rbp-0x20]
  4530e2:	mov    esi,0x0
  4530e7:	mov    rdi,rax
  4530ea:	call   0x45b9c8
  4530ef:	mov    rax,QWORD PTR [rbp-0x68]
  4530f3:	add    rax,0xb0
  4530f9:	mov    rdi,rax
  4530fc:	call   0x45b98c
  453101:	mov    QWORD PTR [rbp-0x10],rax
  453105:	lea    rdx,[rbp-0x10]
  453109:	lea    rax,[rbp-0x20]
  45310d:	mov    rsi,rdx
  453110:	mov    rdi,rax
  453113:	call   0x45b9a6
  453118:	test   al,al
  45311a:	jne    0x45309d
  45311c:	mov    rax,QWORD PTR [rbp-0x68]
  453120:	add    rax,0xb0
  453126:	mov    rdi,rax
  453129:	call   0x45ba14
  45312e:	lea    rax,[rbp-0x28]
  453132:	mov    rdi,rax
  453135:	call   0x44b9d8 ; 0x44b9d8 time@plt
  45313a:	lea    rax,[rbp-0x28]
  45313e:	mov    rdi,rax
  453141:	call   0x44b868 ; 0x44b868 localtime@plt
  453146:	mov    rdx,QWORD PTR [rax]
  453149:	mov    QWORD PTR [rbp-0x60],rdx
  45314d:	mov    rdx,QWORD PTR [rax+0x8]
  453151:	mov    QWORD PTR [rbp-0x58],rdx
  453155:	mov    rdx,QWORD PTR [rax+0x10]
  453159:	mov    QWORD PTR [rbp-0x50],rdx
  45315d:	mov    rdx,QWORD PTR [rax+0x18]
  453161:	mov    QWORD PTR [rbp-0x48],rdx
  453165:	mov    rdx,QWORD PTR [rax+0x20]
  453169:	mov    QWORD PTR [rbp-0x40],rdx
  45316d:	mov    rdx,QWORD PTR [rax+0x28]
  453171:	mov    QWORD PTR [rbp-0x38],rdx
  453175:	mov    rax,QWORD PTR [rax+0x30]
  453179:	mov    QWORD PTR [rbp-0x30],rax
  45317d:	mov    edi,0x1f5b8c0
  453182:	call   0x45b74e
  453187:	leave
  453188:	ret
  453189:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-45318a.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000045318a <.data+0x5318a>:
  45318a:	push   rbp
  45318b:	mov    rbp,rsp
  45318e:	push   rbx
  45318f:	sub    rsp,0x158
  453196:	mov    QWORD PTR [rbp-0x148],rdi
  45319d:	call   0x44add8 ; 0x44add8 clock@plt
  4531a2:	mov    DWORD PTR [rbp-0x38],eax
  4531a5:	mov    eax,DWORD PTR [rip+0x1b098f5]        # 0x1f5caa0
  4531ab:	add    eax,0x1
  4531ae:	mov    DWORD PTR [rip+0x1b098ec],eax        # 0x1f5caa0
  4531b4:	mov    rax,QWORD PTR [rbp-0x148]
  4531bb:	mov    rax,QWORD PTR [rax+0x80]
  4531c2:	test   rax,rax
  4531c5:	je     0x4536bc
  4531cb:	mov    rax,QWORD PTR [rbp-0x148]
  4531d2:	mov    eax,DWORD PTR [rax+0x7c]
  4531d5:	test   eax,eax
  4531d7:	je     0x4536bc
  4531dd:	mov    rax,QWORD PTR [rbp-0x148]
  4531e4:	add    rax,0x88
  4531ea:	mov    rdi,rax
  4531ed:	call   0xf6299e
  4531f2:	mov    DWORD PTR [rbp-0x34],eax
  4531f5:	mov    rax,QWORD PTR [rbp-0x148]
  4531fc:	mov    rdi,rax
  4531ff:	call   0x4536e0
  453204:	mov    rax,QWORD PTR [rbp-0x148]
  45320b:	add    rax,0x88
  453211:	mov    rdi,rax
  453214:	call   0xf6299e
  453219:	mov    DWORD PTR [rbp-0x30],eax
  45321c:	mov    eax,DWORD PTR [rbp-0x34]
  45321f:	mov    edx,DWORD PTR [rbp-0x30]
  453222:	sub    edx,eax
  453224:	mov    eax,DWORD PTR [rip+0x1b0987a]        # 0x1f5caa4
  45322a:	lea    eax,[rdx+rax*1]
  45322d:	mov    DWORD PTR [rip+0x1b09871],eax        # 0x1f5caa4
  453233:	mov    rax,QWORD PTR [rbp-0x148]
  45323a:	mov    rdi,rax
  45323d:	call   0x453868
  453242:	test   eax,eax
  453244:	setne  al
  453247:	test   al,al
  453249:	je     0x453669
  45324f:	movzx  eax,BYTE PTR [rip+0x1b09852]        # 0x1f5caa8
  453256:	test   al,al
  453258:	je     0x453269
  45325a:	mov    esi,0xffffffff
  45325f:	mov    edi,0x1f65800
  453264:	call   0x48643c
  453269:	movzx  eax,BYTE PTR [rip+0x1b09838]        # 0x1f5caa8
  453270:	xor    eax,0x1
  453273:	mov    BYTE PTR [rip+0x1b0982f],al        # 0x1f5caa8
  453279:	mov    rax,QWORD PTR [rbp-0x148]
  453280:	add    rax,0x88
  453286:	mov    rdi,rax
  453289:	call   0xf6299e
  45328e:	mov    DWORD PTR [rbp-0x28],eax
  453291:	mov    eax,DWORD PTR [rbp-0x34]
  453294:	mov    edx,DWORD PTR [rbp-0x28]
  453297:	mov    ecx,edx
  453299:	sub    ecx,eax
  45329b:	mov    eax,ecx
  45329d:	mov    DWORD PTR [rbp-0x24],eax
  4532a0:	mov    rax,QWORD PTR [rbp-0x148]
  4532a7:	mov    rax,QWORD PTR [rax+0x80]
  4532ae:	mov    ecx,0x0
  4532b3:	mov    edx,0x0
  4532b8:	mov    esi,0x36
  4532bd:	mov    rdi,rax
  4532c0:	call   0x675556
  4532c5:	test   eax,eax
  4532c7:	jne    0x4532d2
  4532c9:	cmp    DWORD PTR [rbp-0x24],0xf4240
  4532d0:	jbe    0x4532d9
  4532d2:	mov    eax,0x1
  4532d7:	jmp    0x4532de
  4532d9:	mov    eax,0x0
  4532de:	test   al,al
  4532e0:	je     0x453333
  4532e2:	mov    eax,DWORD PTR [rip+0x1b097b8]        # 0x1f5caa0
  4532e8:	mov    ebx,DWORD PTR [rip+0x1b097b6]        # 0x1f5caa4
  4532ee:	mov    edx,DWORD PTR [rbp-0x30]
  4532f1:	mov    ecx,DWORD PTR [rbp-0x28]
  4532f4:	sub    ecx,edx
  4532f6:	mov    edx,DWORD PTR [rbp-0x34]
  4532f9:	mov    esi,DWORD PTR [rbp-0x30]
  4532fc:	mov    edi,esi
  4532fe:	sub    edi,edx
  453300:	mov    edx,edi
  453302:	mov    esi,DWORD PTR [rbp-0x28]
  453305:	mov    DWORD PTR [rsp+0x8],eax
  453309:	mov    eax,DWORD PTR [rbp-0x24]
  45330c:	mov    DWORD PTR [rsp],eax
  45330f:	mov    r9d,esi
  453312:	mov    r8d,ebx
  453315:	mov    esi,0x1357008 ; 0x1357008 '[SOSever::Breathe] MsgLoop:%d ,MainLoop:%d, TotalMsgLoop:%d, Elapse:%d CurBreathCost:%u BreathCount:%u'
  45331a:	mov    edi,0x6
  45331f:	mov    eax,0x0
  453324:	call   0xf6029c
  453329:	mov    DWORD PTR [rip+0x1b09771],0x0        # 0x1f5caa4
  453333:	mov    edi,0x0
  453338:	call   0x44c048 ; 0x44c048 usleep@plt
  45333d:	mov    rax,QWORD PTR [rbp-0x148]
  453344:	mov    ecx,DWORD PTR [rax+0x10]
  453347:	mov    edx,0xb60b60b7
  45334c:	mov    eax,ecx
  45334e:	imul   edx
  453350:	lea    eax,[rdx+rcx*1]
  453353:	mov    edx,eax
  453355:	sar    edx,0x7
  453358:	mov    eax,ecx
  45335a:	sar    eax,0x1f
  45335d:	mov    ebx,edx
  45335f:	sub    ebx,eax
  453361:	mov    eax,ebx
  453363:	imul   eax,eax,0xb4
  453369:	mov    edi,ecx
  45336b:	sub    edi,eax
  45336d:	mov    eax,edi
  45336f:	test   eax,eax
  453371:	jne    0x4535c2
  453377:	mov    BYTE PTR [rbp-0x140],0x0
  45337e:	lea    rax,[rbp-0x140]
  453385:	mov    edx,0x16
  45338a:	mov    esi,0x135706f ; 0x135706f '# NetFluxClient2Svr :'
  45338f:	mov    rdi,rax
  453392:	call   0x44bfc8 ; 0x44bfc8 memcpy@plt
  453397:	mov    DWORD PTR [rbp-0x20],0x15
  45339e:	mov    DWORD PTR [rbp-0x18],0x0
  4533a5:	mov    DWORD PTR [rbp-0x1c],0x0
  4533ac:	jmp    0x453454
  4533b1:	mov    eax,DWORD PTR [rbp-0x1c]
  4533b4:	cdqe
  4533b6:	add    rax,0x100
  4533bc:	mov    eax,DWORD PTR [rax*4+0x1f5ba20]
  4533c3:	test   eax,eax
  4533c5:	je     0x453432
  4533c7:	mov    eax,DWORD PTR [rbp-0x1c]
  4533ca:	cdqe
  4533cc:	add    rax,0x100
  4533d2:	mov    ecx,DWORD PTR [rax*4+0x1f5ba20]
  4533d9:	mov    eax,DWORD PTR [rbp-0x20]
  4533dc:	movsxd rdx,eax
  4533df:	lea    rax,[rbp-0x140]
  4533e6:	add    rax,rdx
  4533e9:	mov    edx,DWORD PTR [rbp-0x1c]
  4533ec:	mov    esi,0x1357085 ; 0x1357085 ' %d-%d'
  4533f1:	mov    rdi,rax
  4533f4:	mov    eax,0x0
  4533f9:	call   0x44bfb8 ; 0x44bfb8 sprintf@plt
  4533fe:	add    DWORD PTR [rbp-0x20],eax
  453401:	mov    eax,DWORD PTR [rbp-0x1c]
  453404:	cdqe
  453406:	add    rax,0x100
  45340c:	mov    edx,DWORD PTR [rax*4+0x1f5ba20]
  453413:	mov    eax,DWORD PTR [rbp-0x18]
  453416:	lea    eax,[rdx+rax*1]
  453419:	mov    DWORD PTR [rbp-0x18],eax
  45341c:	mov    eax,DWORD PTR [rbp-0x1c]
  45341f:	cdqe
  453421:	add    rax,0x100
  453427:	mov    DWORD PTR [rax*4+0x1f5ba20],0x0
  453432:	mov    eax,DWORD PTR [rbp-0x1c]
  453435:	and    eax,0xf
  453438:	cmp    eax,0xf
  45343b:	jne    0x453450
  45343d:	cmp    DWORD PTR [rbp-0x20],0x0
  453441:	je     0x453450
  453443:	cmp    DWORD PTR [rbp-0x18],0x0
  453447:	jle    0x453450
  453449:	mov    DWORD PTR [rbp-0x20],0x0
  453450:	add    DWORD PTR [rbp-0x1c],0x1
  453454:	cmp    DWORD PTR [rbp-0x1c],0xff
  45345b:	setle  al
  45345e:	test   al,al
  453460:	jne    0x4533b1
  453466:	mov    edx,DWORD PTR [rbp-0x18]
  453469:	lea    rax,[rbp-0x140]
  453470:	mov    esi,0x1357090 ; 0x1357090 '# NetFluxClient2Svr TotalSize in 180 Loop : %d'
  453475:	mov    rdi,rax
  453478:	mov    eax,0x0
  45347d:	call   0x44bfb8 ; 0x44bfb8 sprintf@plt
  453482:	mov    DWORD PTR [rbp-0x20],eax
  453485:	mov    rax,QWORD PTR [rbp-0x148]
  45348c:	mov    rax,QWORD PTR [rax+0x80]
  453493:	lea    rdx,[rbp-0x140]
  45349a:	mov    esi,0x0
  45349f:	mov    rdi,rax
  4534a2:	mov    eax,0x0
  4534a7:	call   0x67d8dc
  4534ac:	mov    DWORD PTR [rbp-0x18],0x0
  4534b3:	lea    rax,[rbp-0x140]
  4534ba:	mov    edx,0x16
  4534bf:	mov    esi,0x13570bf ; 0x13570bf '# NetFluxSvr2Client :'
  4534c4:	mov    rdi,rax
  4534c7:	call   0x44bfc8 ; 0x44bfc8 memcpy@plt
  4534cc:	mov    DWORD PTR [rbp-0x20],0x15
  4534d3:	mov    DWORD PTR [rbp-0x1c],0x0
  4534da:	jmp    0x45356a
  4534df:	mov    eax,DWORD PTR [rbp-0x1c]
  4534e2:	cdqe
  4534e4:	mov    eax,DWORD PTR [rax*4+0x1f5ba20]
  4534eb:	test   eax,eax
  4534ed:	je     0x453548
  4534ef:	mov    eax,DWORD PTR [rbp-0x1c]
  4534f2:	cdqe
  4534f4:	mov    ecx,DWORD PTR [rax*4+0x1f5ba20]
  4534fb:	mov    eax,DWORD PTR [rbp-0x20]
  4534fe:	movsxd rdx,eax
  453501:	lea    rax,[rbp-0x140]
  453508:	add    rax,rdx
  45350b:	mov    edx,DWORD PTR [rbp-0x1c]
  45350e:	mov    esi,0x1357085 ; 0x1357085 ' %d-%d'
  453513:	mov    rdi,rax
  453516:	mov    eax,0x0
  45351b:	call   0x44bfb8 ; 0x44bfb8 sprintf@plt
  453520:	add    DWORD PTR [rbp-0x20],eax
  453523:	mov    eax,DWORD PTR [rbp-0x1c]
  453526:	cdqe
  453528:	mov    edx,DWORD PTR [rax*4+0x1f5ba20]
  45352f:	mov    eax,DWORD PTR [rbp-0x18]
  453532:	lea    eax,[rdx+rax*1]
  453535:	mov    DWORD PTR [rbp-0x18],eax
  453538:	mov    eax,DWORD PTR [rbp-0x1c]
  45353b:	cdqe
  45353d:	mov    DWORD PTR [rax*4+0x1f5ba20],0x0
  453548:	mov    eax,DWORD PTR [rbp-0x1c]
  45354b:	and    eax,0xf
  45354e:	cmp    eax,0xf
  453551:	jne    0x453566
  453553:	cmp    DWORD PTR [rbp-0x20],0x0
  453557:	je     0x453566
  453559:	cmp    DWORD PTR [rbp-0x18],0x0
  45355d:	jle    0x453566
  45355f:	mov    DWORD PTR [rbp-0x20],0x0
  453566:	add    DWORD PTR [rbp-0x1c],0x1
  45356a:	cmp    DWORD PTR [rbp-0x1c],0xff
  453571:	setle  al
  453574:	test   al,al
  453576:	jne    0x4534df
  45357c:	mov    edx,DWORD PTR [rbp-0x18]
  45357f:	lea    rax,[rbp-0x140]
  453586:	mov    esi,0x13570d8 ; 0x13570d8 '# NetFluxSvr2Client TotalSize in 180 Loop : %d'
  45358b:	mov    rdi,rax
  45358e:	mov    eax,0x0
  453593:	call   0x44bfb8 ; 0x44bfb8 sprintf@plt
  453598:	mov    DWORD PTR [rbp-0x20],eax
  45359b:	mov    rax,QWORD PTR [rbp-0x148]
  4535a2:	mov    rax,QWORD PTR [rax+0x80]
  4535a9:	lea    rdx,[rbp-0x140]
  4535b0:	mov    esi,0x0
  4535b5:	mov    rdi,rax
  4535b8:	mov    eax,0x0
  4535bd:	call   0x67d8dc
  4535c2:	mov    rax,QWORD PTR [rbp-0x148]
  4535c9:	mov    eax,DWORD PTR [rax+0x10]
  4535cc:	and    eax,0xff
  4535d1:	test   eax,eax
  4535d3:	jne    0x453673
  4535d9:	mov    rax,QWORD PTR [rbp-0x148]
  4535e0:	mov    rax,QWORD PTR [rax+0x80]
  4535e7:	mov    rdi,rax
  4535ea:	call   0x673e60
  4535ef:	mov    DWORD PTR [rbp-0x14],eax
  4535f2:	cmp    DWORD PTR [rbp-0x14],0x12
  4535f6:	jne    0x453624
  4535f8:	mov    rax,QWORD PTR [rbp-0x148]
  4535ff:	mov    rax,QWORD PTR [rax+0x80]
  453606:	mov    edx,DWORD PTR [rbp-0x14]
  453609:	mov    ecx,edx
  45360b:	mov    edx,0x1357107 ; 0x1357107 '# GameLogicSpeed : %d fps.'
  453610:	mov    esi,0x0
  453615:	mov    rdi,rax
  453618:	mov    eax,0x0
  45361d:	call   0x67d8dc
  453622:	jmp    0x453673
  453624:	mov    rax,QWORD PTR [rbp-0x148]
  45362b:	mov    rax,QWORD PTR [rax+0x80]
  453632:	mov    edx,DWORD PTR [rbp-0x14]
  453635:	mov    ecx,edx
  453637:	mov    edx,0x1357128 ; 0x1357128 '# GameLogicSpeed : %d fps.(abnormal!!!)'
  45363c:	mov    esi,0x1
  453641:	mov    rdi,rax
  453644:	mov    eax,0x0
  453649:	call   0x67d8dc
  45364e:	mov    eax,DWORD PTR [rbp-0x14]
  453651:	mov    edx,eax
  453653:	mov    esi,0x1357150 ; 0x1357150 '# GameLogicSpeed : %d fps.(abnormal!!!)\n'
  453658:	mov    edi,0x4
  45365d:	mov    eax,0x0
  453662:	call   0xf6029c
  453667:	jmp    0x453673
  453669:	mov    edi,0x3e8
  45366e:	call   0x44c048 ; 0x44c048 usleep@plt
  453673:	call   0x44add8 ; 0x44add8 clock@plt
  453678:	mov    DWORD PTR [rbp-0x2c],eax
  45367b:	mov    eax,DWORD PTR [rbp-0x38]
  45367e:	mov    edx,DWORD PTR [rbp-0x2c]
  453681:	mov    ecx,edx
  453683:	sub    ecx,eax
  453685:	mov    eax,ecx
  453687:	cmp    eax,0xf4240
  45368c:	jbe    0x4536b5
  45368e:	mov    eax,DWORD PTR [rbp-0x38]
  453691:	mov    edx,DWORD PTR [rbp-0x2c]
  453694:	mov    ebx,edx
  453696:	sub    ebx,eax
  453698:	mov    eax,ebx
  45369a:	mov    ecx,eax
  45369c:	mov    edx,0x1357179 ; 0x1357179 'KSwordOnLineSever::Breathe'
  4536a1:	mov    esi,0x1357194 ; 0x1357194 '[%s] cost too much time[%u]'
  4536a6:	mov    edi,0x4
  4536ab:	mov    eax,0x0
  4536b0:	call   0xf6029c
  4536b5:	mov    eax,0x1
  4536ba:	jmp    0x4536d5
  4536bc:	mov    esi,0x13571b0 ; 0x13571b0 'main thread exit'
  4536c1:	mov    edi,0x1000006
  4536c6:	mov    eax,0x0
  4536cb:	call   0xf6029c
  4536d0:	mov    eax,0x0
  4536d5:	add    rsp,0x158
  4536dc:	pop    rbx
  4536dd:	leave
  4536de:	ret
  4536df:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4536e0.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004536e0 <.data+0x536e0>:
  4536e0:	push   rbp
  4536e1:	mov    rbp,rsp
  4536e4:	push   rbx
  4536e5:	sub    rsp,0x78
  4536e9:	mov    QWORD PTR [rbp-0x58],rdi
  4536ed:	mov    QWORD PTR [rbp-0x28],0x0
  4536f5:	mov    DWORD PTR [rbp-0x20],0x0
  4536fc:	mov    edi,0x1f5b8c0
  453701:	call   0x45b726
  453706:	mov    QWORD PTR [rbp-0x50],0x0
  45370e:	mov    QWORD PTR [rbp-0x48],0x0
  453716:	mov    QWORD PTR [rbp-0x40],0x0
  45371e:	mov    DWORD PTR [rbp-0x38],0x0
  453725:	call   0x44add8 ; 0x44add8 clock@plt
  45372a:	mov    DWORD PTR [rbp-0x1c],eax
  45372d:	mov    edi,0x1f64f80
  453732:	call   0x47f38e
  453737:	call   0x44add8 ; 0x44add8 clock@plt
  45373c:	sub    eax,DWORD PTR [rbp-0x1c]
  45373f:	mov    DWORD PTR [rbp-0x4c],eax
  453742:	mov    edi,0x1f66120
  453747:	call   0x48ed1e
  45374c:	call   0x44add8 ; 0x44add8 clock@plt
  453751:	sub    eax,DWORD PTR [rbp-0x1c]
  453754:	mov    DWORD PTR [rbp-0x48],eax
  453757:	mov    edi,0x1f5de20
  45375c:	call   0x46c2d6
  453761:	call   0x44add8 ; 0x44add8 clock@plt
  453766:	sub    eax,DWORD PTR [rbp-0x1c]
  453769:	mov    DWORD PTR [rbp-0x44],eax
  45376c:	mov    edi,0x1f5d5a0
  453771:	call   0x465bbc
  453776:	call   0x44add8 ; 0x44add8 clock@plt
  45377b:	sub    eax,DWORD PTR [rbp-0x1c]
  45377e:	mov    DWORD PTR [rbp-0x40],eax
  453781:	mov    edi,0x1f64700
  453786:	call   0x4789cc
  45378b:	call   0x44add8 ; 0x44add8 clock@plt
  453790:	sub    eax,DWORD PTR [rbp-0x1c]
  453793:	mov    DWORD PTR [rbp-0x3c],eax
  453796:	mov    edi,0x1f65800
  45379b:	call   0x48645e
  4537a0:	call   0x44add8 ; 0x44add8 clock@plt
  4537a5:	sub    eax,DWORD PTR [rbp-0x1c]
  4537a8:	mov    DWORD PTR [rbp-0x38],eax
  4537ab:	call   0x44add8 ; 0x44add8 clock@plt
  4537b0:	mov    DWORD PTR [rbp-0x18],eax
  4537b3:	mov    eax,DWORD PTR [rbp-0x1c]
  4537b6:	mov    edx,DWORD PTR [rbp-0x18]
  4537b9:	mov    ecx,edx
  4537bb:	sub    ecx,eax
  4537bd:	mov    eax,ecx
  4537bf:	cmp    eax,0xf4240
  4537c4:	jbe    0x453856
  4537ca:	mov    DWORD PTR [rbp-0x14],0x6
  4537d1:	jmp    0x4537f8
  4537d3:	mov    ecx,DWORD PTR [rbp-0x14]
  4537d6:	mov    eax,DWORD PTR [rbp-0x14]
  4537d9:	cdqe
  4537db:	mov    edx,DWORD PTR [rbp+rax*4-0x50]
  4537df:	mov    eax,DWORD PTR [rbp-0x14]
  4537e2:	sub    eax,0x1
  4537e5:	cdqe
  4537e7:	mov    eax,DWORD PTR [rbp+rax*4-0x50]
  4537eb:	sub    edx,eax
  4537ed:	movsxd rax,ecx
  4537f0:	mov    DWORD PTR [rbp+rax*4-0x50],edx
  4537f4:	sub    DWORD PTR [rbp-0x14],0x1
  4537f8:	cmp    DWORD PTR [rbp-0x14],0x0
  4537fc:	setg   al
  4537ff:	test   al,al
  453801:	jne    0x4537d3
  453803:	mov    ebx,DWORD PTR [rbp-0x38]
  453806:	mov    ecx,DWORD PTR [rbp-0x3c]
  453809:	mov    edx,DWORD PTR [rbp-0x40]
  45380c:	mov    eax,DWORD PTR [rbp-0x44]
  45380f:	mov    r8d,DWORD PTR [rbp-0x48]
  453813:	mov    edi,DWORD PTR [rbp-0x4c]
  453816:	mov    esi,DWORD PTR [rbp-0x1c]
  453819:	mov    r9d,DWORD PTR [rbp-0x18]
  45381d:	mov    r10d,r9d
  453820:	sub    r10d,esi
  453823:	mov    esi,r10d
  453826:	mov    DWORD PTR [rsp+0x18],ebx
  45382a:	mov    DWORD PTR [rsp+0x10],ecx
  45382e:	mov    DWORD PTR [rsp+0x8],edx
  453832:	mov    DWORD PTR [rsp],eax
  453835:	mov    r9d,r8d
  453838:	mov    r8d,edi
  45383b:	mov    ecx,esi
  45383d:	mov    edx,0x1357c9c ; 0x1357c9c 'MessageLoop'
  453842:	mov    esi,0x13571c8 ; 0x13571c8 '[%s] cost too much time[%u] Step cost[%u %u %u   %u %u %u]'
  453847:	mov    edi,0x4
  45384c:	mov    eax,0x0
  453851:	call   0xf6029c
  453856:	mov    edi,0x1f5b8c0
  45385b:	call   0x45b74e
  453860:	add    rsp,0x78
  453864:	pop    rbx
  453865:	leave
  453866:	ret
  453867:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-453868.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000453868 <.data+0x53868>:
  453868:	push   rbp
  453869:	mov    rbp,rsp
  45386c:	push   r14
  45386e:	push   r13
  453870:	push   r12
  453872:	push   rbx
  453873:	sub    rsp,0x100
  45387a:	mov    QWORD PTR [rbp-0xd8],rdi
  453881:	mov    edi,0x1f5b8c0
  453886:	call   0x45b726
  45388b:	lea    rdx,[rbp-0x80]
  45388f:	mov    eax,0x0
  453894:	mov    ecx,0x5
  453899:	mov    rdi,rdx
  45389c:	rep stos QWORD PTR es:[rdi],rax
  45389f:	mov    rdx,rdi
  4538a2:	mov    DWORD PTR [rdx],eax
  4538a4:	add    rdx,0x4
  4538a8:	call   0x44add8 ; 0x44add8 clock@plt
  4538ad:	mov    DWORD PTR [rbp-0x48],eax
  4538b0:	mov    rax,QWORD PTR [rbp-0xd8]
  4538b7:	mov    rax,QWORD PTR [rax+0x80]
  4538be:	lea    rdx,[rbp-0x4c]
  4538c2:	mov    rsi,rdx
  4538c5:	mov    rdi,rax
  4538c8:	call   0x67b442
  4538cd:	mov    rdx,QWORD PTR [rbp-0xd8]
  4538d4:	mov    DWORD PTR [rdx+0x10],eax
  4538d7:	mov    eax,DWORD PTR [rbp-0x4c]
  4538da:	test   eax,eax
  4538dc:	je     0x4538f2
  4538de:	mov    edi,0x1f5b8c0
  4538e3:	call   0x45b74e
  4538e8:	mov    eax,0x0
  4538ed:	jmp    0x453f18
  4538f2:	call   0x44add8 ; 0x44add8 clock@plt
  4538f7:	sub    eax,DWORD PTR [rbp-0x48]
  4538fa:	mov    DWORD PTR [rbp-0x7c],eax
  4538fd:	mov    rax,QWORD PTR [rbp-0xd8]
  453904:	mov    rdi,rax
  453907:	call   0x45414a
  45390c:	call   0x44add8 ; 0x44add8 clock@plt
  453911:	sub    eax,DWORD PTR [rbp-0x48]
  453914:	mov    DWORD PTR [rbp-0x78],eax
  453917:	mov    rax,QWORD PTR [rbp-0xd8]
  45391e:	mov    rdi,rax
  453921:	call   0x4548a4
  453926:	call   0x44add8 ; 0x44add8 clock@plt
  45392b:	sub    eax,DWORD PTR [rbp-0x48]
  45392e:	mov    DWORD PTR [rbp-0x74],eax
  453931:	mov    rax,QWORD PTR [rbp-0xd8]
  453938:	mov    rdi,rax
  45393b:	call   0x454428
  453940:	call   0x44add8 ; 0x44add8 clock@plt
  453945:	sub    eax,DWORD PTR [rbp-0x48]
  453948:	mov    DWORD PTR [rbp-0x70],eax
  45394b:	mov    rax,QWORD PTR [rbp-0xd8]
  453952:	mov    rdi,rax
  453955:	call   0x454666
  45395a:	call   0x44add8 ; 0x44add8 clock@plt
  45395f:	sub    eax,DWORD PTR [rbp-0x48]
  453962:	mov    DWORD PTR [rbp-0x6c],eax
  453965:	mov    rax,QWORD PTR [rbp-0xd8]
  45396c:	mov    eax,DWORD PTR [rax+0x10]
  45396f:	mov    esi,eax
  453971:	mov    edi,0x1f66120
  453976:	call   0x48ee6e
  45397b:	call   0x44add8 ; 0x44add8 clock@plt
  453980:	sub    eax,DWORD PTR [rbp-0x48]
  453983:	mov    DWORD PTR [rbp-0x68],eax
  453986:	mov    rax,QWORD PTR [rbp-0xd8]
  45398d:	mov    eax,DWORD PTR [rax+0x10]
  453990:	mov    esi,eax
  453992:	mov    edi,0x1f64f80
  453997:	call   0x47f4c0
  45399c:	call   0x44add8 ; 0x44add8 clock@plt
  4539a1:	sub    eax,DWORD PTR [rbp-0x48]
  4539a4:	mov    DWORD PTR [rbp-0x64],eax
  4539a7:	mov    edi,0x1f5de20
  4539ac:	call   0x45b776
  4539b1:	test   rax,rax
  4539b4:	setne  al
  4539b7:	test   al,al
  4539b9:	je     0x453a86
  4539bf:	mov    rax,QWORD PTR [rbp-0xd8]
  4539c6:	mov    ecx,DWORD PTR [rax+0x10]
  4539c9:	mov    edx,0x38e38e39
  4539ce:	mov    eax,ecx
  4539d0:	imul   edx
  4539d2:	sar    edx,0x2
  4539d5:	mov    eax,ecx
  4539d7:	sar    eax,0x1f
  4539da:	sub    edx,eax
  4539dc:	mov    eax,edx
  4539de:	shl    eax,0x3
  4539e1:	add    eax,edx
  4539e3:	add    eax,eax
  4539e5:	mov    edx,ecx
  4539e7:	sub    edx,eax
  4539e9:	imul   eax,edx,0xb4
  4539ef:	test   eax,eax
  4539f1:	jne    0x453a86
  4539f7:	mov    eax,DWORD PTR [rip+0x1b09063]        # 0x1f5ca60
  4539fd:	test   eax,eax
  4539ff:	jne    0x453a26
  453a01:	mov    edx,0x1f5ca60
  453a06:	mov    rax,QWORD PTR [rbp-0xd8]
  453a0d:	mov    rax,QWORD PTR [rax+0x80]
  453a14:	mov    ecx,0x0
  453a19:	mov    esi,0x14
  453a1e:	mov    rdi,rax
  453a21:	call   0x676a16
  453a26:	mov    BYTE PTR [rbp-0xd0],0x0
  453a2d:	mov    BYTE PTR [rbp-0xcf],0x31
  453a34:	lea    rax,[rbp-0xd0]
  453a3b:	add    rax,0x2
  453a3f:	mov    edx,0x40
  453a44:	mov    esi,0x1f5ca60
  453a49:	mov    rdi,rax
  453a4c:	call   0x44bfc8 ; 0x44bfc8 memcpy@plt
  453a51:	mov    rax,QWORD PTR [rbp-0xd8]
  453a58:	mov    rax,QWORD PTR [rax+0x80]
  453a5f:	mov    rdi,rax
  453a62:	call   0x673e60
  453a67:	mov    DWORD PTR [rbp-0x8e],eax
  453a6d:	lea    rax,[rbp-0xd0]
  453a74:	mov    edx,0x46
  453a79:	mov    rsi,rax
  453a7c:	mov    edi,0x1f5de20
  453a81:	call   0x4956a8
  453a86:	call   0x44add8 ; 0x44add8 clock@plt
  453a8b:	sub    eax,DWORD PTR [rbp-0x48]
  453a8e:	mov    DWORD PTR [rbp-0x60],eax
  453a91:	mov    rax,QWORD PTR [rbp-0xd8]
  453a98:	mov    rdi,rax
  453a9b:	call   0x453f28
  453aa0:	call   0x44add8 ; 0x44add8 clock@plt
  453aa5:	sub    eax,DWORD PTR [rbp-0x48]
  453aa8:	mov    DWORD PTR [rbp-0x5c],eax
  453aab:	mov    rax,QWORD PTR [rbp-0xd8]
  453ab2:	mov    eax,DWORD PTR [rax+0x10]
  453ab5:	and    eax,0xf
  453ab8:	test   eax,eax
  453aba:	sete   al
  453abd:	movzx  eax,al
  453ac0:	mov    DWORD PTR [rbp-0x44],eax
  453ac3:	mov    DWORD PTR [rbp-0x3c],0x0
  453aca:	jmp    0x453df8
  453acf:	mov    eax,DWORD PTR [rbp-0x3c]
  453ad2:	mov    esi,eax
  453ad4:	mov    edi,0x1f65800
  453ad9:	call   0x49bae4
  453ade:	mov    DWORD PTR [rbp-0x38],eax
  453ae1:	cmp    DWORD PTR [rbp-0x38],0x0
  453ae5:	jle    0x453c7b
  453aeb:	mov    eax,DWORD PTR [rbp-0x3c]
  453aee:	mov    esi,eax
  453af0:	mov    edi,0x1f65800
  453af5:	call   0x49bae4
  453afa:	mov    rdx,QWORD PTR [rbp-0xd8]
  453b01:	mov    edx,DWORD PTR [rdx+0x10]
  453b04:	cmp    eax,edx
  453b06:	setl   al
  453b09:	test   al,al
  453b0b:	je     0x453c7b
  453b11:	mov    eax,DWORD PTR [rbp-0x3c]
  453b14:	mov    esi,eax
  453b16:	mov    edi,0x1f65800
  453b1b:	call   0x49bb9c
  453b20:	mov    DWORD PTR [rbp-0x34],eax
  453b23:	mov    eax,DWORD PTR [rbp-0x3c]
  453b26:	mov    esi,eax
  453b28:	mov    edi,0x1f65800
  453b2d:	call   0x49bbca
  453b32:	mov    DWORD PTR [rbp-0x30],eax
  453b35:	cmp    DWORD PTR [rbp-0x34],0x0
  453b39:	jne    0x453b63
  453b3b:	mov    eax,DWORD PTR [rbp-0x3c]
  453b3e:	mov    esi,eax
  453b40:	mov    edi,0x1f65800
  453b45:	call   0x48637e
  453b4a:	mov    rdx,rax
  453b4d:	mov    esi,0x1357208 ; 0x1357208 '[Timeout] ip:%s Login timeout before AttachPlayer.'
  453b52:	mov    edi,0x6
  453b57:	mov    eax,0x0
  453b5c:	call   0xf6029c
  453b61:	jmp    0x453bb7
  453b63:	cmp    DWORD PTR [rbp-0x34],0x1
  453b67:	jne    0x453b91
  453b69:	mov    eax,DWORD PTR [rbp-0x3c]
  453b6c:	mov    esi,eax
  453b6e:	mov    edi,0x1f65800
  453b73:	call   0x48637e
  453b78:	mov    rdx,rax
  453b7b:	mov    esi,0x1357240 ; 0x1357240 '[Timeout] ip:%s Login timeout before Input Dynamic Password.'
  453b80:	mov    edi,0x6
  453b85:	mov    eax,0x0
  453b8a:	call   0xf6029c
  453b8f:	jmp    0x453bb7
  453b91:	mov    eax,DWORD PTR [rbp-0x3c]
  453b94:	mov    esi,eax
  453b96:	mov    edi,0x1f65800
  453b9b:	call   0x48637e
  453ba0:	mov    rdx,rax
  453ba3:	mov    esi,0x1357280 ; 0x1357280 '[Timeout] ip:%s exit timeout after exchange server.'
  453ba8:	mov    edi,0x6
  453bad:	mov    eax,0x0
  453bb2:	call   0xf6029c
  453bb7:	mov    eax,DWORD PTR [rbp-0x3c]
  453bba:	mov    esi,eax
  453bbc:	mov    edi,0x1f65800
  453bc1:	call   0x45b788
  453bc6:	mov    DWORD PTR [rbp-0x2c],eax
  453bc9:	cmp    DWORD PTR [rbp-0x2c],0x0
  453bcd:	jle    0x453c3a
  453bcf:	mov    BYTE PTR [rbp-0xd0],0x0
  453bd6:	mov    eax,DWORD PTR [rbp-0x2c]
  453bd9:	movsxd rcx,eax
  453bdc:	lea    rdx,[rbp-0xd0]
  453be3:	mov    rax,QWORD PTR [rbp-0xd8]
  453bea:	mov    rax,QWORD PTR [rax+0x80]
  453bf1:	mov    esi,0x0
  453bf6:	mov    rdi,rax
  453bf9:	call   0x675556
  453bfe:	mov    eax,DWORD PTR [rbp-0x3c]
  453c01:	mov    esi,eax
  453c03:	mov    edi,0x1f65800
  453c08:	call   0x49bbca
  453c0d:	mov    ebx,eax
  453c0f:	lea    rcx,[rbp-0xd0]
  453c16:	mov    edx,DWORD PTR [rbp-0x3c]
  453c19:	mov    eax,DWORD PTR [rbp-0x2c]
  453c1c:	mov    r9d,ebx
  453c1f:	mov    r8,rcx
  453c22:	mov    ecx,edx
  453c24:	mov    edx,eax
  453c26:	mov    esi,0x13572b8 ; 0x13572b8 '[LOGIN/OUT] ROLE_LOGINED_TIMEOUT idx:%d, ln=%d, role=%s Status=%d'
  453c2b:	mov    edi,0x6
  453c30:	mov    eax,0x0
  453c35:	call   0xf6029c
  453c3a:	mov    eax,DWORD PTR [rbp-0x3c]
  453c3d:	mov    edx,0x1
  453c42:	mov    esi,eax
  453c44:	mov    edi,0x1f65800
  453c49:	call   0x49bce0
  453c4e:	mov    eax,DWORD PTR [rbp-0x3c]
  453c51:	mov    ecx,eax
  453c53:	mov    edx,0x1357c93 ; 0x1357c93 'MainLoop'
  453c58:	mov    esi,0x1357300 ; 0x1357300 '[%s] shut down client(LinkID=%d)'
  453c5d:	mov    edi,0x7
  453c62:	mov    eax,0x0
  453c67:	call   0xf6029c
  453c6c:	mov    eax,DWORD PTR [rbp-0x3c]
  453c6f:	mov    esi,eax
  453c71:	mov    edi,0x1f65800
  453c76:	call   0x4863e4
  453c7b:	mov    eax,DWORD PTR [rbp-0x3c]
  453c7e:	mov    esi,eax
  453c80:	mov    edi,0x1f65800
  453c85:	call   0x45b788
  453c8a:	test   eax,eax
  453c8c:	setg   al
  453c8f:	test   al,al
  453c91:	je     0x453df4
  453c97:	mov    rax,QWORD PTR [rbp-0xd8]
  453c9e:	mov    rax,QWORD PTR [rax+0x80]
  453ca5:	test   rax,rax
  453ca8:	je     0x453ddf
  453cae:	mov    eax,DWORD PTR [rbp-0x3c]
  453cb1:	mov    esi,eax
  453cb3:	mov    edi,0x1f65800
  453cb8:	call   0x45b788
  453cbd:	movsxd rdx,eax
  453cc0:	mov    rax,QWORD PTR [rbp-0xd8]
  453cc7:	mov    rax,QWORD PTR [rax+0x80]
  453cce:	mov    ecx,0x0
  453cd3:	mov    esi,0x4
  453cd8:	mov    rdi,rax
  453cdb:	call   0x675556
  453ce0:	mov    DWORD PTR [rbp-0x28],eax
  453ce3:	cmp    DWORD PTR [rbp-0x28],0xffffffff
  453ce7:	je     0x453cf5
  453ce9:	mov    eax,DWORD PTR [rbp-0x28]
  453cec:	cmp    eax,DWORD PTR [rbp-0x3c]
  453cef:	je     0x453ddf
  453cf5:	mov    eax,DWORD PTR [rbp-0x3c]
  453cf8:	mov    esi,eax
  453cfa:	mov    edi,0x1f65800
  453cff:	call   0x49bb6e
  453d04:	test   eax,eax
  453d06:	setg   al
  453d09:	test   al,al
  453d0b:	je     0x453d21
  453d0d:	mov    eax,DWORD PTR [rbp-0x3c]
  453d10:	mov    esi,eax
  453d12:	mov    edi,0x1f65800
  453d17:	call   0x49be4e
  453d1c:	jmp    0x453ddf
  453d21:	mov    eax,DWORD PTR [rbp-0x3c]
  453d24:	mov    edx,0x1
  453d29:	mov    esi,eax
  453d2b:	mov    edi,0x1f65800
  453d30:	call   0x49bce0
  453d35:	mov    QWORD PTR [rbp-0xd0],0x0
  453d40:	mov    QWORD PTR [rbp-0xc8],0x0
  453d4b:	mov    QWORD PTR [rbp-0xc0],0x0
  453d56:	mov    QWORD PTR [rbp-0xb8],0x0
  453d61:	mov    eax,DWORD PTR [rbp-0x3c]
  453d64:	mov    esi,eax
  453d66:	mov    edi,0x1f65800
  453d6b:	call   0x45b788
  453d70:	test   eax,eax
  453d72:	setg   al
  453d75:	test   al,al
  453d77:	je     0x453dad
  453d79:	mov    eax,DWORD PTR [rbp-0x3c]
  453d7c:	mov    esi,eax
  453d7e:	mov    edi,0x1f65800
  453d83:	call   0x45b788
  453d88:	movsxd rcx,eax
  453d8b:	lea    rdx,[rbp-0xd0]
  453d92:	mov    rax,QWORD PTR [rbp-0xd8]
  453d99:	mov    rax,QWORD PTR [rax+0x80]
  453da0:	mov    esi,0x0
  453da5:	mov    rdi,rax
  453da8:	call   0x675556
  453dad:	mov    edx,DWORD PTR [rbp-0x3c]
  453db0:	lea    rax,[rbp-0xd0]
  453db7:	mov    ecx,edx
  453db9:	mov    rdx,rax
  453dbc:	mov    esi,0x1357328 ; 0x1357328 '[LOGIN/OUT] shutdown client of invalid linkid (role:%s ln:%d)'
  453dc1:	mov    edi,0x3
  453dc6:	mov    eax,0x0
  453dcb:	call   0xf6029c
  453dd0:	mov    eax,DWORD PTR [rbp-0x3c]
  453dd3:	mov    esi,eax
  453dd5:	mov    edi,0x1f65800
  453dda:	call   0x4863e4
  453ddf:	cmp    DWORD PTR [rbp-0x44],0x0
  453de3:	je     0x453df4
  453de5:	mov    eax,DWORD PTR [rbp-0x3c]
  453de8:	mov    esi,eax
  453dea:	mov    edi,0x1f65800
  453def:	call   0x49bd48
  453df4:	add    DWORD PTR [rbp-0x3c],0x1
  453df8:	mov    rax,QWORD PTR [rbp-0xd8]
  453dff:	mov    eax,DWORD PTR [rax+0x8]
  453e02:	cmp    eax,DWORD PTR [rbp-0x3c]
  453e05:	setg   al
  453e08:	test   al,al
  453e0a:	jne    0x453acf
  453e10:	mov    rax,QWORD PTR [rbp-0xd8]
  453e17:	mov    eax,DWORD PTR [rax+0x10]
  453e1a:	and    eax,0x1
  453e1d:	test   al,al
  453e1f:	je     0x453e30
  453e21:	mov    esi,0xffffffff
  453e26:	mov    edi,0x1f65800
  453e2b:	call   0x48643c
  453e30:	call   0x44add8 ; 0x44add8 clock@plt
  453e35:	sub    eax,DWORD PTR [rbp-0x48]
  453e38:	mov    DWORD PTR [rbp-0x58],eax
  453e3b:	call   0x44add8 ; 0x44add8 clock@plt
  453e40:	mov    DWORD PTR [rbp-0x40],eax
  453e43:	mov    eax,DWORD PTR [rbp-0x48]
  453e46:	mov    edx,DWORD PTR [rbp-0x40]
  453e49:	mov    ecx,edx
  453e4b:	sub    ecx,eax
  453e4d:	mov    eax,ecx
  453e4f:	cmp    eax,0xf4240
  453e54:	jbe    0x453f09
  453e5a:	mov    DWORD PTR [rbp-0x24],0xa
  453e61:	jmp    0x453e88
  453e63:	mov    ecx,DWORD PTR [rbp-0x24]
  453e66:	mov    eax,DWORD PTR [rbp-0x24]
  453e69:	cdqe
  453e6b:	mov    edx,DWORD PTR [rbp+rax*4-0x80]
  453e6f:	mov    eax,DWORD PTR [rbp-0x24]
  453e72:	sub    eax,0x1
  453e75:	cdqe
  453e77:	mov    eax,DWORD PTR [rbp+rax*4-0x80]
  453e7b:	sub    edx,eax
  453e7d:	movsxd rax,ecx
  453e80:	mov    DWORD PTR [rbp+rax*4-0x80],edx
  453e84:	sub    DWORD PTR [rbp-0x24],0x1
  453e88:	cmp    DWORD PTR [rbp-0x24],0x0
  453e8c:	setg   al
  453e8f:	test   al,al
  453e91:	jne    0x453e63
  453e93:	mov    r9d,DWORD PTR [rbp-0x58]
  453e97:	mov    r8d,DWORD PTR [rbp-0x5c]
  453e9b:	mov    edi,DWORD PTR [rbp-0x60]
  453e9e:	mov    esi,DWORD PTR [rbp-0x64]
  453ea1:	mov    ebx,DWORD PTR [rbp-0x68]
  453ea4:	mov    ecx,DWORD PTR [rbp-0x6c]
  453ea7:	mov    edx,DWORD PTR [rbp-0x70]
  453eaa:	mov    eax,DWORD PTR [rbp-0x74]
  453ead:	mov    r12d,DWORD PTR [rbp-0x78]
  453eb1:	mov    r11d,DWORD PTR [rbp-0x7c]
  453eb5:	mov    r10d,DWORD PTR [rbp-0x48]
  453eb9:	mov    r13d,DWORD PTR [rbp-0x40]
  453ebd:	mov    r14d,r13d
  453ec0:	sub    r14d,r10d
  453ec3:	mov    r10d,r14d
  453ec6:	mov    DWORD PTR [rsp+0x38],r9d
  453ecb:	mov    DWORD PTR [rsp+0x30],r8d
  453ed0:	mov    DWORD PTR [rsp+0x28],edi
  453ed4:	mov    DWORD PTR [rsp+0x20],esi
  453ed8:	mov    DWORD PTR [rsp+0x18],ebx
  453edc:	mov    DWORD PTR [rsp+0x10],ecx
  453ee0:	mov    DWORD PTR [rsp+0x8],edx
  453ee4:	mov    DWORD PTR [rsp],eax
  453ee7:	mov    r9d,r12d
  453eea:	mov    r8d,r11d
  453eed:	mov    ecx,r10d
  453ef0:	mov    edx,0x1357366 ; 0x1357366 'KSwordOnLineSever::MainLoop'
  453ef5:	mov    esi,0x1357388 ; 0x1357388 '[%s] cost too much time[%u] Step cost[%u %u %u %u %u   %u %u %u %u %u]'
  453efa:	mov    edi,0x4
  453eff:	mov    eax,0x0
  453f04:	call   0xf6029c
  453f09:	mov    edi,0x1f5b8c0
  453f0e:	call   0x45b74e
  453f13:	mov    eax,0x1
  453f18:	add    rsp,0x100
  453f1f:	pop    rbx
  453f20:	pop    r12
  453f22:	pop    r13
  453f24:	pop    r14
  453f26:	leave
  453f27:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-453f28.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000453f28 <.data+0x53f28>:
  453f28:	push   rbp
  453f29:	mov    rbp,rsp
  453f2c:	push   rbx
  453f2d:	sub    rsp,0x68
  453f31:	mov    QWORD PTR [rbp-0x68],rdi
  453f35:	mov    rax,QWORD PTR [rbp-0x68]
  453f39:	mov    eax,DWORD PTR [rax+0x10]
  453f3c:	mov    rdx,QWORD PTR [rbp-0x68]
  453f40:	mov    ecx,DWORD PTR [rdx+0x8]
  453f43:	mov    edx,eax
  453f45:	sar    edx,0x1f
  453f48:	idiv   ecx
  453f4a:	mov    DWORD PTR [rbp-0x18],edx
  453f4d:	mov    eax,DWORD PTR [rbp-0x18]
  453f50:	mov    esi,eax
  453f52:	mov    edi,0x1f65800
  453f57:	call   0x45b788
  453f5c:	mov    DWORD PTR [rbp-0x14],eax
  453f5f:	cmp    DWORD PTR [rbp-0x14],0x0
  453f63:	jle    0x453f89
  453f65:	cmp    DWORD PTR [rbp-0x14],0x707
  453f6c:	jg     0x453f89
  453f6e:	mov    eax,DWORD PTR [rbp-0x18]
  453f71:	mov    esi,eax
  453f73:	mov    edi,0x1f65800
  453f78:	call   0x49bb9c
  453f7d:	cmp    eax,0x3
  453f80:	jne    0x453f89
  453f82:	mov    eax,0x1
  453f87:	jmp    0x453f8e
  453f89:	mov    eax,0x0
  453f8e:	test   al,al
  453f90:	je     0x454126
  453f96:	mov    rax,QWORD PTR [rbp-0x68]
  453f9a:	mov    ebx,DWORD PTR [rax+0x10]
  453f9d:	mov    eax,DWORD PTR [rbp-0x18]
  453fa0:	mov    esi,eax
  453fa2:	mov    edi,0x1f65800
  453fa7:	call   0x49bb12
  453fac:	mov    edx,ebx
  453fae:	sub    edx,eax
  453fb0:	mov    eax,edx
  453fb2:	cmp    eax,0x870
  453fb7:	setg   al
  453fba:	test   al,al
  453fbc:	je     0x454126
  453fc2:	mov    eax,DWORD PTR [rbp-0x18]
  453fc5:	mov    esi,eax
  453fc7:	mov    edi,0x1f65800
  453fcc:	call   0x49bb12
  453fd1:	mov    ecx,eax
  453fd3:	mov    rax,QWORD PTR [rbp-0x68]
  453fd7:	mov    edx,DWORD PTR [rax+0x10]
  453fda:	mov    rax,QWORD PTR [rbp-0x68]
  453fde:	mov    rax,QWORD PTR [rax+0x80]
  453fe5:	mov    r8d,ecx
  453fe8:	mov    ecx,edx
  453fea:	mov    edx,0x13573d0 ; 0x13573d0 '-- no response from client(%d, %d), kill it...'
  453fef:	mov    esi,0x0
  453ff4:	mov    rdi,rax
  453ff7:	mov    eax,0x0
  453ffc:	call   0x67d8dc
  454001:	mov    BYTE PTR [rbp-0x40],0x0
  454005:	mov    BYTE PTR [rbp-0x60],0x0
  454009:	mov    eax,DWORD PTR [rbp-0x14]
  45400c:	movsxd rcx,eax
  45400f:	lea    rdx,[rbp-0x40]
  454013:	mov    rax,QWORD PTR [rbp-0x68]
  454017:	mov    rax,QWORD PTR [rax+0x80]
  45401e:	mov    esi,0x2
  454023:	mov    rdi,rax
  454026:	call   0x675556
  45402b:	mov    eax,DWORD PTR [rbp-0x14]
  45402e:	movsxd rcx,eax
  454031:	lea    rdx,[rbp-0x60]
  454035:	mov    rax,QWORD PTR [rbp-0x68]
  454039:	mov    rax,QWORD PTR [rax+0x80]
  454040:	mov    esi,0x0
  454045:	mov    rdi,rax
  454048:	call   0x675556
  45404d:	mov    BYTE PTR [rbp-0x21],0x0
  454051:	mov    BYTE PTR [rbp-0x41],0x0
  454055:	mov    eax,DWORD PTR [rbp-0x18]
  454058:	mov    esi,eax
  45405a:	mov    edi,0x1f65800
  45405f:	call   0x49bb40
  454064:	test   eax,eax
  454066:	setle  al
  454069:	test   al,al
  45406b:	je     0x4540eb
  45406d:	lea    rbx,[rbp-0x60]
  454071:	lea    rcx,[rbp-0x40]
  454075:	mov    edx,DWORD PTR [rbp-0x18]
  454078:	mov    eax,DWORD PTR [rbp-0x14]
  45407b:	mov    r9,rbx
  45407e:	mov    r8,rcx
  454081:	mov    ecx,edx
  454083:	mov    edx,eax
  454085:	mov    esi,0x1357400 ; 0x1357400 '[LOGIN/OUT] ROLE_KICK_TIMEOUT idx:%d, ln:%d, acc:%s, role:%s'
  45408a:	mov    edi,0x3
  45408f:	mov    eax,0x0
  454094:	call   0xf6029c
  454099:	mov    eax,DWORD PTR [rbp-0x18]
  45409c:	mov    edx,0x1
  4540a1:	mov    esi,eax
  4540a3:	mov    edi,0x1f65800
  4540a8:	call   0x49bce0
  4540ad:	mov    eax,DWORD PTR [rbp-0x18]
  4540b0:	mov    esi,eax
  4540b2:	mov    edi,0x1f65800
  4540b7:	call   0x49be82
  4540bc:	mov    eax,DWORD PTR [rbp-0x18]
  4540bf:	mov    ecx,eax
  4540c1:	mov    edx,0x1357c80 ; 0x1357c80 'KickTimeoutPlayers'
  4540c6:	mov    esi,0x1357300 ; 0x1357300 '[%s] shut down client(LinkID=%d)'
  4540cb:	mov    edi,0x7
  4540d0:	mov    eax,0x0
  4540d5:	call   0xf6029c
  4540da:	mov    eax,DWORD PTR [rbp-0x18]
  4540dd:	mov    esi,eax
  4540df:	mov    edi,0x1f65800
  4540e4:	call   0x4863e4
  4540e9:	jmp    0x454126
  4540eb:	lea    rbx,[rbp-0x60]
  4540ef:	lea    rcx,[rbp-0x40]
  4540f3:	mov    edx,DWORD PTR [rbp-0x18]
  4540f6:	mov    eax,DWORD PTR [rbp-0x14]
  4540f9:	mov    r9,rbx
  4540fc:	mov    r8,rcx
  4540ff:	mov    ecx,edx
  454101:	mov    edx,eax
  454103:	mov    esi,0x1357440 ; 0x1357440 '[LOGIN/OUT] ROLE_MISS_DISCONNECTION idx:%d, ln:%d, acc:%s, role:%s'
  454108:	mov    edi,0x6
  45410d:	mov    eax,0x0
  454112:	call   0xf6029c
  454117:	mov    eax,DWORD PTR [rbp-0x18]
  45411a:	mov    esi,eax
  45411c:	mov    edi,0x1f65800
  454121:	call   0x49beb6
  454126:	mov    rax,QWORD PTR [rbp-0x68]
  45412a:	mov    edx,DWORD PTR [rax+0x10]
  45412d:	mov    rax,QWORD PTR [rbp-0x68]
  454131:	mov    rax,QWORD PTR [rax+0x80]
  454138:	mov    esi,edx
  45413a:	mov    rdi,rax
  45413d:	call   0x67dc92
  454142:	add    rsp,0x68
  454146:	pop    rbx
  454147:	leave
  454148:	ret
  454149:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-45414a.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000045414a <.data+0x5414a>:
  45414a:	push   rbp
  45414b:	mov    rbp,rsp
  45414e:	sub    rsp,0x20
  454152:	mov    QWORD PTR [rbp-0x18],rdi
  454156:	mov    edi,0x1f66120
  45415b:	call   0x45b776
  454160:	test   rax,rax
  454163:	sete   al
  454166:	test   al,al
  454168:	jne    0x45420c
  45416e:	mov    DWORD PTR [rbp-0x8],0x0
  454175:	mov    DWORD PTR [rbp-0x4],0x0
  45417c:	mov    rax,QWORD PTR [rbp-0x18]
  454180:	mov    rax,QWORD PTR [rax+0x80]
  454187:	mov    rdi,rax
  45418a:	call   0x67bab8
  45418f:	mov    DWORD PTR [rbp-0x8],eax
  454192:	cmp    DWORD PTR [rbp-0x8],0x0
  454196:	jle    0x4541cf
  454198:	cmp    DWORD PTR [rbp-0x8],0x707
  45419f:	jg     0x4541cf
  4541a1:	mov    ecx,DWORD PTR [rbp-0x8]
  4541a4:	mov    rax,QWORD PTR [rbp-0x18]
  4541a8:	mov    edx,0x0
  4541ad:	mov    esi,ecx
  4541af:	mov    rdi,rax
  4541b2:	call   0x454210
  4541b7:	jmp    0x4541cf
  4541b9:	mov    ecx,DWORD PTR [rbp-0x8]
  4541bc:	mov    rax,QWORD PTR [rbp-0x18]
  4541c0:	mov    edx,0x0
  4541c5:	mov    esi,ecx
  4541c7:	mov    rdi,rax
  4541ca:	call   0x454210
  4541cf:	mov    rax,QWORD PTR [rbp-0x18]
  4541d3:	mov    rax,QWORD PTR [rax+0x80]
  4541da:	mov    rdi,rax
  4541dd:	call   0x67bb04
  4541e2:	mov    DWORD PTR [rbp-0x8],eax
  4541e5:	cmp    DWORD PTR [rbp-0x8],0xffffffff
  4541e9:	je     0x454201
  4541eb:	cmp    DWORD PTR [rbp-0x4],0x5
  4541ef:	setle  al
  4541f2:	add    DWORD PTR [rbp-0x4],0x1
  4541f6:	test   al,al
  4541f8:	je     0x454201
  4541fa:	mov    eax,0x1
  4541ff:	jmp    0x454206
  454201:	mov    eax,0x0
  454206:	test   al,al
  454208:	jne    0x4541b9
  45420a:	jmp    0x45420d
  45420c:	nop
  45420d:	leave
  45420e:	ret
  45420f:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-454428.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000454428 <.data+0x54428>:
  454428:	push   rbp
  454429:	mov    rbp,rsp
  45442c:	sub    rsp,0x30
  454430:	mov    QWORD PTR [rbp-0x28],rdi
  454434:	mov    rax,QWORD PTR [rbp-0x28]
  454438:	mov    rax,QWORD PTR [rax+0x80]
  45443f:	test   rax,rax
  454442:	jne    0x45463f
  454448:	jmp    0x454664
  45444d:	mov    rax,QWORD PTR [rbp-0x28]
  454451:	mov    rax,QWORD PTR [rax+0x80]
  454458:	mov    edx,DWORD PTR [rbp-0x4]
  45445b:	mov    esi,edx
  45445d:	mov    rdi,rax
  454460:	call   0x67d66e
  454465:	mov    DWORD PTR [rbp-0x8],eax
  454468:	cmp    DWORD PTR [rbp-0x8],0x0
  45446c:	jns    0x45448b
  45446e:	mov    rax,QWORD PTR [rbp-0x28]
  454472:	mov    rax,QWORD PTR [rax+0x80]
  454479:	mov    edx,DWORD PTR [rbp-0x4]
  45447c:	mov    esi,edx
  45447e:	mov    rdi,rax
  454481:	call   0x67c138
  454486:	jmp    0x45463f
  45448b:	mov    edi,0x1f5de20
  454490:	call   0x45b776
  454495:	test   rax,rax
  454498:	sete   al
  45449b:	test   al,al
  45449d:	je     0x454556
  4544a3:	mov    BYTE PTR [rbp-0x20],0x3c
  4544a7:	lea    rax,[rbp-0x20]
  4544ab:	add    rax,0x1
  4544af:	mov    edx,0x10
  4544b4:	mov    esi,0x0
  4544b9:	mov    rdi,rax
  4544bc:	call   0x44b268 ; 0x44b268 memset@plt
  4544c1:	mov    DWORD PTR [rbp-0xf],0x0
  4544c8:	mov    WORD PTR [rbp-0xb],0x0
  4544ce:	mov    eax,DWORD PTR [rbp-0x8]
  4544d1:	mov    esi,eax
  4544d3:	mov    edi,0x1f65800
  4544d8:	call   0x48643c
  4544dd:	lea    rcx,[rbp-0x20]
  4544e1:	mov    eax,DWORD PTR [rbp-0x8]
  4544e4:	mov    edx,0x17
  4544e9:	mov    rsi,rcx
  4544ec:	mov    edi,eax
  4544ee:	call   0x485df4
  4544f3:	mov    rax,QWORD PTR [rbp-0x28]
  4544f7:	mov    rax,QWORD PTR [rax+0x80]
  4544fe:	mov    edx,DWORD PTR [rbp-0x4]
  454501:	mov    esi,edx
  454503:	mov    rdi,rax
  454506:	call   0x67c138
  45450b:	mov    eax,DWORD PTR [rbp-0x8]
  45450e:	mov    esi,eax
  454510:	mov    edi,0x1f65800
  454515:	call   0x49c78c
  45451a:	mov    eax,DWORD PTR [rbp-0x8]
  45451d:	mov    edx,0x3
  454522:	mov    esi,eax
  454524:	mov    edi,0x1f65800
  454529:	call   0x49bc2c
  45452e:	mov    eax,DWORD PTR [rbp-0x8]
  454531:	mov    edx,0x0
  454536:	mov    esi,eax
  454538:	mov    edi,0x1f65800
  45453d:	call   0x49bc60
  454542:	mov    eax,DWORD PTR [rbp-0x8]
  454545:	mov    esi,eax
  454547:	mov    edi,0x1f65800
  45454c:	call   0x49be1c
  454551:	jmp    0x45463f
  454556:	mov    eax,DWORD PTR [rbp-0x8]
  454559:	mov    edx,0x4
  45455e:	mov    esi,eax
  454560:	mov    edi,0x1f65800
  454565:	call   0x49bc2c
  45456a:	mov    eax,DWORD PTR [rbp-0x8]
  45456d:	mov    esi,eax
  45456f:	mov    edi,0x1f65800
  454574:	call   0x49ca7a
  454579:	mov    eax,DWORD PTR [rbp-0x8]
  45457c:	mov    esi,eax
  45457e:	mov    edi,0x1f65800
  454583:	call   0x49bbca
  454588:	test   eax,eax
  45458a:	jne    0x45463f
  454590:	mov    ecx,DWORD PTR [rbp-0x4]
  454593:	mov    rax,QWORD PTR [rbp-0x28]
  454597:	mov    edx,0x1
  45459c:	mov    esi,ecx
  45459e:	mov    rdi,rax
  4545a1:	call   0x454210
  4545a6:	test   eax,eax
  4545a8:	sete   al
  4545ab:	test   al,al
  4545ad:	je     0x45460f
  4545af:	mov    rax,QWORD PTR [rbp-0x28]
  4545b3:	mov    rax,QWORD PTR [rax+0x80]
  4545ba:	mov    edx,DWORD PTR [rbp-0x4]
  4545bd:	mov    esi,edx
  4545bf:	mov    rdi,rax
  4545c2:	call   0x67c138
  4545c7:	mov    eax,DWORD PTR [rbp-0x8]
  4545ca:	mov    esi,eax
  4545cc:	mov    edi,0x1f65800
  4545d1:	call   0x49c78c
  4545d6:	mov    eax,DWORD PTR [rbp-0x8]
  4545d9:	mov    edx,0x3
  4545de:	mov    esi,eax
  4545e0:	mov    edi,0x1f65800
  4545e5:	call   0x49bc2c
  4545ea:	mov    eax,DWORD PTR [rbp-0x8]
  4545ed:	mov    edx,0x0
  4545f2:	mov    esi,eax
  4545f4:	mov    edi,0x1f65800
  4545f9:	call   0x49bc60
  4545fe:	mov    eax,DWORD PTR [rbp-0x8]
  454601:	mov    esi,eax
  454603:	mov    edi,0x1f65800
  454608:	call   0x49be1c
  45460d:	jmp    0x45463f
  45460f:	mov    eax,DWORD PTR [rbp-0x8]
  454612:	mov    edx,0x1
  454617:	mov    esi,eax
  454619:	mov    edi,0x1f65800
  45461e:	call   0x49bc60
  454623:	mov    rax,QWORD PTR [rbp-0x28]
  454627:	mov    eax,DWORD PTR [rax+0x10]
  45462a:	lea    edx,[rax+0xb4]
  454630:	mov    eax,DWORD PTR [rbp-0x8]
  454633:	mov    esi,eax
  454635:	mov    edi,0x1f65800
  45463a:	call   0x49bde8
  45463f:	mov    rax,QWORD PTR [rbp-0x28]
  454643:	mov    rax,QWORD PTR [rax+0x80]
  45464a:	mov    rdi,rax
  45464d:	call   0x67bb62
  454652:	mov    DWORD PTR [rbp-0x4],eax
  454655:	cmp    DWORD PTR [rbp-0x4],0x0
  454659:	setne  al
  45465c:	test   al,al
  45465e:	jne    0x45444d
  454664:	leave
  454665:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-454666.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000454666 <.data+0x54666>:
  454666:	push   rbp
  454667:	mov    rbp,rsp
  45466a:	sub    rsp,0x30
  45466e:	mov    QWORD PTR [rbp-0x28],rdi
  454672:	mov    rax,QWORD PTR [rbp-0x28]
  454676:	mov    rax,QWORD PTR [rax+0x80]
  45467d:	test   rax,rax
  454680:	jne    0x45487d
  454686:	jmp    0x4548a2
  45468b:	mov    rax,QWORD PTR [rbp-0x28]
  45468f:	mov    rax,QWORD PTR [rax+0x80]
  454696:	mov    edx,DWORD PTR [rbp-0x4]
  454699:	mov    esi,edx
  45469b:	mov    rdi,rax
  45469e:	call   0x67d66e
  4546a3:	mov    DWORD PTR [rbp-0x8],eax
  4546a6:	cmp    DWORD PTR [rbp-0x8],0x0
  4546aa:	jns    0x4546c9
  4546ac:	mov    rax,QWORD PTR [rbp-0x28]
  4546b0:	mov    rax,QWORD PTR [rax+0x80]
  4546b7:	mov    edx,DWORD PTR [rbp-0x4]
  4546ba:	mov    esi,edx
  4546bc:	mov    rdi,rax
  4546bf:	call   0x67c5b4
  4546c4:	jmp    0x45487d
  4546c9:	mov    edi,0x1f5de20
  4546ce:	call   0x45b776
  4546d3:	test   rax,rax
  4546d6:	sete   al
  4546d9:	test   al,al
  4546db:	je     0x454794
  4546e1:	mov    BYTE PTR [rbp-0x20],0x3c
  4546e5:	lea    rax,[rbp-0x20]
  4546e9:	add    rax,0x1
  4546ed:	mov    edx,0x10
  4546f2:	mov    esi,0x0
  4546f7:	mov    rdi,rax
  4546fa:	call   0x44b268 ; 0x44b268 memset@plt
  4546ff:	mov    DWORD PTR [rbp-0xf],0x0
  454706:	mov    WORD PTR [rbp-0xb],0x0
  45470c:	mov    eax,DWORD PTR [rbp-0x8]
  45470f:	mov    esi,eax
  454711:	mov    edi,0x1f65800
  454716:	call   0x48643c
  45471b:	lea    rcx,[rbp-0x20]
  45471f:	mov    eax,DWORD PTR [rbp-0x8]
  454722:	mov    edx,0x17
  454727:	mov    rsi,rcx
  45472a:	mov    edi,eax
  45472c:	call   0x485df4
  454731:	mov    rax,QWORD PTR [rbp-0x28]
  454735:	mov    rax,QWORD PTR [rax+0x80]
  45473c:	mov    edx,DWORD PTR [rbp-0x4]
  45473f:	mov    esi,edx
  454741:	mov    rdi,rax
  454744:	call   0x67c5b4
  454749:	mov    eax,DWORD PTR [rbp-0x8]
  45474c:	mov    esi,eax
  45474e:	mov    edi,0x1f65800
  454753:	call   0x49c78c
  454758:	mov    eax,DWORD PTR [rbp-0x8]
  45475b:	mov    edx,0x3
  454760:	mov    esi,eax
  454762:	mov    edi,0x1f65800
  454767:	call   0x49bc2c
  45476c:	mov    eax,DWORD PTR [rbp-0x8]
  45476f:	mov    edx,0x0
  454774:	mov    esi,eax
  454776:	mov    edi,0x1f65800
  45477b:	call   0x49bc60
  454780:	mov    eax,DWORD PTR [rbp-0x8]
  454783:	mov    esi,eax
  454785:	mov    edi,0x1f65800
  45478a:	call   0x49be1c
  45478f:	jmp    0x45487d
  454794:	mov    eax,DWORD PTR [rbp-0x8]
  454797:	mov    edx,0x4
  45479c:	mov    esi,eax
  45479e:	mov    edi,0x1f65800
  4547a3:	call   0x49bc2c
  4547a8:	mov    eax,DWORD PTR [rbp-0x8]
  4547ab:	mov    esi,eax
  4547ad:	mov    edi,0x1f65800
  4547b2:	call   0x49ca7a
  4547b7:	mov    eax,DWORD PTR [rbp-0x8]
  4547ba:	mov    esi,eax
  4547bc:	mov    edi,0x1f65800
  4547c1:	call   0x49bbca
  4547c6:	test   eax,eax
  4547c8:	jne    0x45487d
  4547ce:	mov    ecx,DWORD PTR [rbp-0x4]
  4547d1:	mov    rax,QWORD PTR [rbp-0x28]
  4547d5:	mov    edx,0x1
  4547da:	mov    esi,ecx
  4547dc:	mov    rdi,rax
  4547df:	call   0x454210
  4547e4:	test   eax,eax
  4547e6:	sete   al
  4547e9:	test   al,al
  4547eb:	je     0x45484d
  4547ed:	mov    rax,QWORD PTR [rbp-0x28]
  4547f1:	mov    rax,QWORD PTR [rax+0x80]
  4547f8:	mov    edx,DWORD PTR [rbp-0x4]
  4547fb:	mov    esi,edx
  4547fd:	mov    rdi,rax
  454800:	call   0x67c5b4
  454805:	mov    eax,DWORD PTR [rbp-0x8]
  454808:	mov    esi,eax
  45480a:	mov    edi,0x1f65800
  45480f:	call   0x49c78c
  454814:	mov    eax,DWORD PTR [rbp-0x8]
  454817:	mov    edx,0x3
  45481c:	mov    esi,eax
  45481e:	mov    edi,0x1f65800
  454823:	call   0x49bc2c
  454828:	mov    eax,DWORD PTR [rbp-0x8]
  45482b:	mov    edx,0x0
  454830:	mov    esi,eax
  454832:	mov    edi,0x1f65800
  454837:	call   0x49bc60
  45483c:	mov    eax,DWORD PTR [rbp-0x8]
  45483f:	mov    esi,eax
  454841:	mov    edi,0x1f65800
  454846:	call   0x49be1c
  45484b:	jmp    0x45487d
  45484d:	mov    eax,DWORD PTR [rbp-0x8]
  454850:	mov    edx,0x2
  454855:	mov    esi,eax
  454857:	mov    edi,0x1f65800
  45485c:	call   0x49bc60
  454861:	mov    rax,QWORD PTR [rbp-0x28]
  454865:	mov    eax,DWORD PTR [rax+0x10]
  454868:	lea    edx,[rax+0xb4]
  45486e:	mov    eax,DWORD PTR [rbp-0x8]
  454871:	mov    esi,eax
  454873:	mov    edi,0x1f65800
  454878:	call   0x49bde8
  45487d:	mov    rax,QWORD PTR [rbp-0x28]
  454881:	mov    rax,QWORD PTR [rax+0x80]
  454888:	mov    rdi,rax
  45488b:	call   0x67bbae
  454890:	mov    DWORD PTR [rbp-0x4],eax
  454893:	cmp    DWORD PTR [rbp-0x4],0x0
  454897:	setne  al
  45489a:	test   al,al
  45489c:	jne    0x45468b
  4548a2:	leave
  4548a3:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4548a4.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004548a4 <.data+0x548a4>:
  4548a4:	push   rbp
  4548a5:	mov    rbp,rsp
  4548a8:	push   r12
  4548aa:	push   rbx
  4548ab:	sub    rsp,0x190
  4548b2:	mov    QWORD PTR [rbp-0x198],rdi
  4548b9:	mov    rax,QWORD PTR [rbp-0x198]
  4548c0:	mov    rax,QWORD PTR [rax+0x80]
  4548c7:	test   rax,rax
  4548ca:	je     0x4551cd
  4548d0:	mov    DWORD PTR [rbp-0x28],0x0
  4548d7:	mov    BYTE PTR [rbp-0x110],0x24
  4548de:	mov    BYTE PTR [rbp-0x10f],0x0
  4548e5:	mov    BYTE PTR [rbp-0xe0],0x0
  4548ec:	mov    BYTE PTR [rbp-0xdf],0x23
  4548f3:	mov    BYTE PTR [rbp-0xde],0x0
  4548fa:	mov    BYTE PTR [rbp-0x190],0x2a
  454901:	mov    WORD PTR [rbp-0x14f],0x0
  45490a:	mov    BYTE PTR [rbp-0x140],0x2b
  454911:	mov    BYTE PTR [rbp-0x11b],0x1
  454918:	mov    WORD PTR [rbp-0x11a],0x0
  454921:	jmp    0x454e9b
  454926:	mov    eax,DWORD PTR [rbp-0x24]
  454929:	movsxd rdx,eax
  45492c:	mov    rax,QWORD PTR [rbp-0x198]
  454933:	mov    rax,QWORD PTR [rax+0x80]
  45493a:	mov    ecx,0x0
  45493f:	mov    esi,0x16
  454944:	mov    rdi,rax
  454947:	call   0x676a16
  45494c:	mov    ecx,DWORD PTR [rbp-0x24]
  45494f:	mov    rax,QWORD PTR [rbp-0x198]
  454956:	mov    edx,0x1
  45495b:	mov    esi,ecx
  45495d:	mov    rdi,rax
  454960:	call   0x454210
  454965:	mov    eax,DWORD PTR [rbp-0x24]
  454968:	movsxd rcx,eax
  45496b:	lea    rdx,[rbp-0xb0]
  454972:	mov    rax,QWORD PTR [rbp-0x198]
  454979:	mov    rax,QWORD PTR [rax+0x80]
  454980:	mov    esi,0x2
  454985:	mov    rdi,rax
  454988:	call   0x675556
  45498d:	mov    eax,DWORD PTR [rbp-0x24]
  454990:	movsxd rcx,eax
  454993:	lea    rdx,[rbp-0x90]
  45499a:	mov    rax,QWORD PTR [rbp-0x198]
  4549a1:	mov    rax,QWORD PTR [rax+0x80]
  4549a8:	mov    esi,0x0
  4549ad:	mov    rdi,rax
  4549b0:	call   0x675556
  4549b5:	lea    rax,[rbp-0xb0]
  4549bc:	lea    rdx,[rbp-0x110]
  4549c3:	add    rdx,0x4
  4549c7:	mov    rsi,rax
  4549ca:	mov    rdi,rdx
  4549cd:	call   0x44b3e8 ; 0x44b3e8 strcpy@plt
  4549d2:	lea    rax,[rbp-0xb0]
  4549d9:	lea    rdx,[rbp-0xe0]
  4549e0:	add    rdx,0x3
  4549e4:	mov    rsi,rax
  4549e7:	mov    rdi,rdx
  4549ea:	call   0x44b3e8 ; 0x44b3e8 strcpy@plt
  4549ef:	lea    rax,[rbp-0xb0]
  4549f6:	lea    rdx,[rbp-0x190]
  4549fd:	add    rdx,0x1
  454a01:	mov    rsi,rax
  454a04:	mov    rdi,rdx
  454a07:	call   0x44b3e8 ; 0x44b3e8 strcpy@plt
  454a0c:	lea    rax,[rbp-0xb0]
  454a13:	lea    rdx,[rbp-0x140]
  454a1a:	add    rdx,0x5
  454a1e:	mov    rsi,rax
  454a21:	mov    rdi,rdx
  454a24:	call   0x44b3e8 ; 0x44b3e8 strcpy@plt
  454a29:	lea    rax,[rbp-0x90]
  454a30:	lea    rdx,[rbp-0x190]
  454a37:	add    rdx,0x21
  454a3b:	mov    rsi,rax
  454a3e:	mov    rdi,rdx
  454a41:	call   0x44b3e8 ; 0x44b3e8 strcpy@plt
  454a46:	mov    eax,DWORD PTR [rbp-0x24]
  454a49:	movsxd rdx,eax
  454a4c:	lea    rax,[rbp-0x140]
  454a53:	lea    rbx,[rax+0x1]
  454a57:	mov    rax,QWORD PTR [rbp-0x198]
  454a5e:	mov    rax,QWORD PTR [rax+0x80]
  454a65:	mov    rcx,rdx
  454a68:	mov    rdx,rbx
  454a6b:	mov    esi,0x3a
  454a70:	mov    rdi,rax
  454a73:	call   0x675556
  454a78:	mov    DWORD PTR [rbp-0x1c],eax
  454a7b:	mov    eax,DWORD PTR [rbp-0x24]
  454a7e:	movsxd rdx,eax
  454a81:	mov    rax,QWORD PTR [rbp-0x198]
  454a88:	mov    rax,QWORD PTR [rax+0x80]
  454a8f:	mov    ecx,0x0
  454a94:	mov    esi,0x13
  454a99:	mov    rdi,rax
  454a9c:	call   0x676a16
  454aa1:	mov    eax,DWORD PTR [rbp-0x24]
  454aa4:	movsxd rdx,eax
  454aa7:	mov    rax,QWORD PTR [rbp-0x198]
  454aae:	mov    rax,QWORD PTR [rax+0x80]
  454ab5:	mov    ecx,0x0
  454aba:	mov    esi,0x7
  454abf:	mov    rdi,rax
  454ac2:	call   0x675556
  454ac7:	mov    WORD PTR [rbp-0x10e],ax
  454ace:	mov    eax,DWORD PTR [rbp-0x24]
  454ad1:	movsxd rdx,eax
  454ad4:	mov    rax,QWORD PTR [rbp-0x198]
  454adb:	mov    rax,QWORD PTR [rax+0x80]
  454ae2:	mov    rcx,rdx
  454ae5:	mov    edx,0x0
  454aea:	mov    esi,0x3d
  454aef:	mov    rdi,rax
  454af2:	call   0x675556
  454af7:	mov    DWORD PTR [rbp-0x18],eax
  454afa:	mov    eax,DWORD PTR [rbp-0x24]
  454afd:	movsxd rcx,eax
  454b00:	lea    rdx,[rbp-0x54]
  454b04:	mov    rax,QWORD PTR [rbp-0x198]
  454b0b:	mov    rax,QWORD PTR [rax+0x80]
  454b12:	mov    esi,0x3e
  454b17:	mov    rdi,rax
  454b1a:	call   0x675556
  454b1f:	mov    DWORD PTR [rbp-0x14],eax
  454b22:	mov    eax,DWORD PTR [rbp-0x24]
  454b25:	movsxd rdx,eax
  454b28:	mov    rax,QWORD PTR [rbp-0x198]
  454b2f:	mov    rax,QWORD PTR [rax+0x80]
  454b36:	mov    rcx,rdx
  454b39:	mov    edx,0x0
  454b3e:	mov    esi,0x39
  454b43:	mov    rdi,rax
  454b46:	call   0x675556
  454b4b:	test   eax,eax
  454b4d:	setne  al
  454b50:	test   al,al
  454b52:	je     0x454c93
  454b58:	cmp    DWORD PTR [rbp-0x14],0x0
  454b5c:	je     0x454bb6
  454b5e:	mov    BYTE PTR [rbp-0x60],0x2f
  454b62:	mov    eax,DWORD PTR [rbp-0x54]
  454b65:	mov    DWORD PTR [rbp-0x5f],eax
  454b68:	lea    rax,[rbp-0x60]
  454b6c:	mov    edx,0x9
  454b71:	mov    rsi,rax
  454b74:	mov    edi,0x1f64f80
  454b79:	call   0x47f46e
  454b7e:	mov    ebx,DWORD PTR [rbp-0x54]
  454b81:	lea    rcx,[rbp-0x90]
  454b88:	lea    rdx,[rbp-0xb0]
  454b8f:	mov    eax,DWORD PTR [rbp-0x24]
  454b92:	mov    r9d,ebx
  454b95:	mov    r8,rcx
  454b98:	mov    rcx,rdx
  454b9b:	mov    edx,eax
  454b9d:	mov    esi,0x1357528 ; 0x1357528 '[LOGIN/OUT] G2B_CONFIRM_ACCOUNT_OFFLINE_RESPOND idx:%d, acc:%s, role:%s uIdentify=%d'
  454ba2:	mov    edi,0x6
  454ba7:	mov    eax,0x0
  454bac:	call   0xf6029c
  454bb1:	jmp    0x454d3a
  454bb6:	cmp    DWORD PTR [rbp-0x1c],0x0
  454bba:	jle    0x454c10
  454bbc:	lea    rax,[rbp-0x140]
  454bc3:	mov    edx,0x28
  454bc8:	mov    rsi,rax
  454bcb:	mov    edi,0x1f64f80
  454bd0:	call   0x47f46e
  454bd5:	mov    ebx,DWORD PTR [rbp-0x13f]
  454bdb:	lea    rcx,[rbp-0x90]
  454be2:	lea    rdx,[rbp-0xb0]
  454be9:	mov    eax,DWORD PTR [rbp-0x24]
  454bec:	mov    r9d,ebx
  454bef:	mov    r8,rcx
  454bf2:	mov    rcx,rdx
  454bf5:	mov    edx,eax
  454bf7:	mov    esi,0x1357580 ; 0x1357580 '[LOGIN/OUT] G2B_ROLE_OFFLINELIVE_KICKOUT idx:%d, acc:%s, role:%s uIdentify=%d'
  454bfc:	mov    edi,0x6
  454c01:	mov    eax,0x0
  454c06:	call   0xf6029c
  454c0b:	jmp    0x454d3a
  454c10:	cmp    DWORD PTR [rbp-0x18],0x0
  454c14:	jne    0x454c61
  454c16:	lea    rax,[rbp-0x190]
  454c1d:	mov    edx,0x43
  454c22:	mov    rsi,rax
  454c25:	mov    edi,0x1f64f80
  454c2a:	call   0x47f46e
  454c2f:	lea    rcx,[rbp-0x90]
  454c36:	lea    rdx,[rbp-0xb0]
  454c3d:	mov    eax,DWORD PTR [rbp-0x24]
  454c40:	mov    r8,rcx
  454c43:	mov    rcx,rdx
  454c46:	mov    edx,eax
  454c48:	mov    esi,0x13575d0 ; 0x13575d0 '[LOGIN/OUT] G2B_ROLE_OFFLINELIVE_TIMEOUT idx:%d, acc:%s, role:%s'
  454c4d:	mov    edi,0x6
  454c52:	mov    eax,0x0
  454c57:	call   0xf6029c
  454c5c:	jmp    0x454d3a
  454c61:	lea    rcx,[rbp-0x90]
  454c68:	lea    rdx,[rbp-0xb0]
  454c6f:	mov    eax,DWORD PTR [rbp-0x24]
  454c72:	mov    r8,rcx
  454c75:	mov    rcx,rdx
  454c78:	mov    edx,eax
  454c7a:	mov    esi,0x1357618 ; 0x1357618 '[LOGIN/OUT] Shennong Offline timeout idx:%d, acc:%s, role:%s'
  454c7f:	mov    edi,0x6
  454c84:	mov    eax,0x0
  454c89:	call   0xf6029c
  454c8e:	jmp    0x454d3a
  454c93:	cmp    DWORD PTR [rbp-0x14],0x0
  454c97:	je     0x454cee
  454c99:	mov    BYTE PTR [rbp-0x70],0x2f
  454c9d:	mov    eax,DWORD PTR [rbp-0x54]
  454ca0:	mov    DWORD PTR [rbp-0x6f],eax
  454ca3:	lea    rax,[rbp-0x70]
  454ca7:	mov    edx,0x9
  454cac:	mov    rsi,rax
  454caf:	mov    edi,0x1f64f80
  454cb4:	call   0x47f46e
  454cb9:	mov    ebx,DWORD PTR [rbp-0x54]
  454cbc:	lea    rcx,[rbp-0x90]
  454cc3:	lea    rdx,[rbp-0xb0]
  454cca:	mov    eax,DWORD PTR [rbp-0x24]
  454ccd:	mov    r9d,ebx
  454cd0:	mov    r8,rcx
  454cd3:	mov    rcx,rdx
  454cd6:	mov    edx,eax
  454cd8:	mov    esi,0x1357528 ; 0x1357528 '[LOGIN/OUT] G2B_CONFIRM_ACCOUNT_OFFLINE_RESPOND idx:%d, acc:%s, role:%s uIdentify=%d'
  454cdd:	mov    edi,0x6
  454ce2:	mov    eax,0x0
  454ce7:	call   0xf6029c
  454cec:	jmp    0x454d3a
  454cee:	cmp    DWORD PTR [rbp-0x18],0x0
  454cf2:	jne    0x454d3a
  454cf4:	lea    rax,[rbp-0x110]
  454cfb:	mov    edx,0x24
  454d00:	mov    rsi,rax
  454d03:	mov    edi,0x1f64f80
  454d08:	call   0x47f46e
  454d0d:	lea    rcx,[rbp-0x90]
  454d14:	lea    rdx,[rbp-0xb0]
  454d1b:	mov    eax,DWORD PTR [rbp-0x24]
  454d1e:	mov    r8,rcx
  454d21:	mov    rcx,rdx
  454d24:	mov    edx,eax
  454d26:	mov    esi,0x1357658 ; 0x1357658 '[LOGIN/OUT] G2B_ROLE_LOGOUT idx:%d, acc:%s, role:%s'
  454d2b:	mov    edi,0x6
  454d30:	mov    eax,0x0
  454d35:	call   0xf6029c
  454d3a:	lea    rax,[rbp-0x41]
  454d3e:	mov    rdi,rax
  454d41:	call   0x44be68 ; 0x44be68 _ZNSaIcEC1Ev@plt
  454d46:	lea    rdx,[rbp-0x41]
  454d4a:	lea    rax,[rbp-0xe0]
  454d51:	lea    rcx,[rax+0x3]
  454d55:	lea    rax,[rbp-0x50]
  454d59:	mov    rsi,rcx
  454d5c:	mov    rdi,rax
  454d5f:	call   0x44c1c8 ; 0x44c1c8 _ZNSsC1EPKcRKSaIcE@plt
  454d64:	lea    rax,[rbp-0x50]
  454d68:	mov    rsi,rax
  454d6b:	mov    edi,0x1f5de20
  454d70:	call   0x471654
  454d75:	jmp    0x454d90
  454d77:	mov    ebx,edx
  454d79:	mov    r12,rax
  454d7c:	lea    rax,[rbp-0x50]
  454d80:	mov    rdi,rax
  454d83:	call   0x44c1a8 ; 0x44c1a8 _ZNSsD1Ev@plt
  454d88:	mov    rax,r12
  454d8b:	movsxd rdx,ebx
  454d8e:	jmp    0x454d9e
  454d90:	lea    rax,[rbp-0x50]
  454d94:	mov    rdi,rax
  454d97:	call   0x44c1a8 ; 0x44c1a8 _ZNSsD1Ev@plt
  454d9c:	jmp    0x454dbd
  454d9e:	mov    ebx,edx
  454da0:	mov    r12,rax
  454da3:	lea    rax,[rbp-0x41]
  454da7:	mov    rdi,rax
  454daa:	call   0x44c2d8 ; 0x44c2d8 _ZNSaIcED1Ev@plt
  454daf:	mov    rax,r12
  454db2:	movsxd rdx,ebx
  454db5:	mov    rdi,rax
  454db8:	call   0x44b828 ; 0x44b828 _Unwind_Resume@plt
  454dbd:	lea    rax,[rbp-0x41]
  454dc1:	mov    rdi,rax
  454dc4:	call   0x44c2d8 ; 0x44c2d8 _ZNSaIcED1Ev@plt
  454dc9:	lea    rax,[rbp-0xe0]
  454dd0:	mov    edx,0x23
  454dd5:	mov    rsi,rax
  454dd8:	mov    edi,0x1f5de20
  454ddd:	call   0x4956a8
  454de2:	lea    rax,[rbp-0x110]
  454de9:	add    rax,0x4
  454ded:	mov    rdx,rax
  454df0:	mov    esi,0x135768c ; 0x135768c 'acc:%s leave game!\n'
  454df5:	mov    edi,0x6
  454dfa:	mov    eax,0x0
  454dff:	call   0xf6029c
  454e04:	lea    rdx,[rbp-0x90]
  454e0b:	mov    rax,QWORD PTR [rbp-0x198]
  454e12:	mov    rax,QWORD PTR [rax+0x80]
  454e19:	mov    ecx,0x1
  454e1e:	mov    esi,0x37
  454e23:	mov    rdi,rax
  454e26:	call   0x676a16
  454e2b:	mov    rax,QWORD PTR [rbp-0x198]
  454e32:	mov    rax,QWORD PTR [rax+0x80]
  454e39:	mov    edx,DWORD PTR [rbp-0x24]
  454e3c:	mov    esi,edx
  454e3e:	mov    rdi,rax
  454e41:	call   0x67cd82
  454e46:	mov    rax,QWORD PTR [rbp-0x198]
  454e4d:	mov    rax,QWORD PTR [rax+0x80]
  454e54:	mov    edx,DWORD PTR [rbp-0x24]
  454e57:	mov    esi,edx
  454e59:	mov    rdi,rax
  454e5c:	call   0x67bc62
  454e61:	mov    DWORD PTR [rbp-0x28],0x1
  454e68:	mov    rax,QWORD PTR [rip+0x1b10aa1]        # 0x1f65910
  454e6f:	test   rax,rax
  454e72:	je     0x454e9b
  454e74:	mov    rax,QWORD PTR [rip+0x1b10a95]        # 0x1f65910
  454e7b:	mov    rax,QWORD PTR [rax]
  454e7e:	add    rax,0x30
  454e82:	mov    rax,QWORD PTR [rax]
  454e85:	mov    rdx,QWORD PTR [rip+0x1b10a84]        # 0x1f65910
  454e8c:	lea    rcx,[rbp-0xb0]
  454e93:	mov    rsi,rcx
  454e96:	mov    rdi,rdx
  454e99:	call   rax
  454e9b:	mov    rax,QWORD PTR [rbp-0x198]
  454ea2:	mov    rax,QWORD PTR [rax+0x80]
  454ea9:	mov    rdi,rax
  454eac:	call   0x67ba6c
  454eb1:	mov    DWORD PTR [rbp-0x24],eax
  454eb4:	cmp    DWORD PTR [rbp-0x24],0x0
  454eb8:	setg   al
  454ebb:	test   al,al
  454ebd:	jne    0x454926
  454ec3:	mov    rax,QWORD PTR [rbp-0x198]
  454eca:	mov    rax,QWORD PTR [rax+0x80]
  454ed1:	mov    esi,0x1
  454ed6:	mov    rdi,rax
  454ed9:	call   0x67bbfa
  454ede:	mov    DWORD PTR [rbp-0x20],eax
  454ee1:	jmp    0x4551a7
  454ee6:	mov    BYTE PTR [rbp-0x90],0x0
  454eed:	mov    BYTE PTR [rbp-0xb0],0x0
  454ef4:	mov    eax,DWORD PTR [rbp-0x20]
  454ef7:	movsxd rcx,eax
  454efa:	lea    rdx,[rbp-0x90]
  454f01:	mov    rax,QWORD PTR [rbp-0x198]
  454f08:	mov    rax,QWORD PTR [rax+0x80]
  454f0f:	mov    esi,0x2
  454f14:	mov    rdi,rax
  454f17:	call   0x675556
  454f1c:	mov    eax,DWORD PTR [rbp-0x20]
  454f1f:	movsxd rcx,eax
  454f22:	lea    rdx,[rbp-0xb0]
  454f29:	mov    rax,QWORD PTR [rbp-0x198]
  454f30:	mov    rax,QWORD PTR [rax+0x80]
  454f37:	mov    esi,0x0
  454f3c:	mov    rdi,rax
  454f3f:	call   0x675556
  454f44:	mov    eax,DWORD PTR [rbp-0x20]
  454f47:	movsxd rdx,eax
  454f4a:	mov    rax,QWORD PTR [rbp-0x198]
  454f51:	mov    rax,QWORD PTR [rax+0x80]
  454f58:	mov    ecx,0x0
  454f5d:	mov    esi,0x7
  454f62:	mov    rdi,rax
  454f65:	call   0x675556
  454f6a:	mov    WORD PTR [rbp-0x10e],ax
  454f71:	lea    rax,[rbp-0x90]
  454f78:	lea    rdx,[rbp-0x110]
  454f7f:	add    rdx,0x4
  454f83:	mov    rsi,rax
  454f86:	mov    rdi,rdx
  454f89:	call   0x44b3e8 ; 0x44b3e8 strcpy@plt
  454f8e:	mov    eax,DWORD PTR [rbp-0x20]
  454f91:	movsxd rdx,eax
  454f94:	mov    rax,QWORD PTR [rbp-0x198]
  454f9b:	mov    rax,QWORD PTR [rax+0x80]
  454fa2:	mov    ecx,0x0
  454fa7:	mov    esi,0x13
  454fac:	mov    rdi,rax
  454faf:	call   0x676a16
  454fb4:	lea    rax,[rbp-0x110]
  454fbb:	mov    edx,0x24
  454fc0:	mov    rsi,rax
  454fc3:	mov    edi,0x1f64f80
  454fc8:	call   0x47f46e
  454fcd:	lea    rax,[rbp-0x90]
  454fd4:	lea    rdx,[rbp-0xe0]
  454fdb:	add    rdx,0x3
  454fdf:	mov    rsi,rax
  454fe2:	mov    rdi,rdx
  454fe5:	call   0x44b3e8 ; 0x44b3e8 strcpy@plt
  454fea:	lea    rax,[rbp-0xe0]
  454ff1:	mov    edx,0x23
  454ff6:	mov    rsi,rax
  454ff9:	mov    edi,0x1f5de20
  454ffe:	call   0x4956a8
  455003:	mov    rax,QWORD PTR [rbp-0x198]
  45500a:	mov    rax,QWORD PTR [rax+0x80]
  455011:	lea    rdx,[rbp-0x110]
  455018:	add    rdx,0x4
  45501c:	mov    rcx,rdx
  45501f:	mov    edx,0x13576a0 ; 0x13576a0 '!- %s Login Timeout leave game!'
  455024:	mov    esi,0x1
  455029:	mov    rdi,rax
  45502c:	mov    eax,0x0
  455031:	call   0x67d8dc
  455036:	mov    rax,QWORD PTR [rbp-0x198]
  45503d:	mov    rax,QWORD PTR [rax+0x80]
  455044:	mov    edx,DWORD PTR [rbp-0x20]
  455047:	mov    esi,edx
  455049:	mov    rdi,rax
  45504c:	call   0x67cd82
  455051:	lea    rax,[rbp-0x29]
  455055:	mov    rdi,rax
  455058:	call   0x44be68 ; 0x44be68 _ZNSaIcEC1Ev@plt
  45505d:	lea    rdx,[rbp-0x29]
  455061:	lea    rax,[rbp-0xe0]
  455068:	lea    rcx,[rax+0x3]
  45506c:	lea    rax,[rbp-0x40]
  455070:	mov    rsi,rcx
  455073:	mov    rdi,rax
  455076:	call   0x44c1c8 ; 0x44c1c8 _ZNSsC1EPKcRKSaIcE@plt
  45507b:	lea    rax,[rbp-0x40]
  45507f:	mov    rsi,rax
  455082:	mov    edi,0x1f5de20
  455087:	call   0x471654
  45508c:	jmp    0x4550a7
  45508e:	mov    ebx,edx
  455090:	mov    r12,rax
  455093:	lea    rax,[rbp-0x40]
  455097:	mov    rdi,rax
  45509a:	call   0x44c1a8 ; 0x44c1a8 _ZNSsD1Ev@plt
  45509f:	mov    rax,r12
  4550a2:	movsxd rdx,ebx
  4550a5:	jmp    0x4550b5
  4550a7:	lea    rax,[rbp-0x40]
  4550ab:	mov    rdi,rax
  4550ae:	call   0x44c1a8 ; 0x44c1a8 _ZNSsD1Ev@plt
  4550b3:	jmp    0x4550d4
  4550b5:	mov    ebx,edx
  4550b7:	mov    r12,rax
  4550ba:	lea    rax,[rbp-0x29]
  4550be:	mov    rdi,rax
  4550c1:	call   0x44c2d8 ; 0x44c2d8 _ZNSaIcED1Ev@plt
  4550c6:	mov    rax,r12
  4550c9:	movsxd rdx,ebx
  4550cc:	mov    rdi,rax
  4550cf:	call   0x44b828 ; 0x44b828 _Unwind_Resume@plt
  4550d4:	lea    rax,[rbp-0x29]
  4550d8:	mov    rdi,rax
  4550db:	call   0x44c2d8 ; 0x44c2d8 _ZNSaIcED1Ev@plt
  4550e0:	lea    rdx,[rbp-0xb0]
  4550e7:	mov    rax,QWORD PTR [rbp-0x198]
  4550ee:	mov    rax,QWORD PTR [rax+0x80]
  4550f5:	mov    ecx,0x1
  4550fa:	mov    esi,0x37
  4550ff:	mov    rdi,rax
  455102:	call   0x676a16
  455107:	mov    rax,QWORD PTR [rbp-0x198]
  45510e:	mov    rax,QWORD PTR [rax+0x80]
  455115:	mov    edx,DWORD PTR [rbp-0x20]
  455118:	mov    esi,edx
  45511a:	mov    rdi,rax
  45511d:	call   0x67bc62
  455122:	lea    rcx,[rbp-0xb0]
  455129:	lea    rdx,[rbp-0x90]
  455130:	mov    eax,DWORD PTR [rbp-0x20]
  455133:	mov    r8,rcx
  455136:	mov    rcx,rdx
  455139:	mov    edx,eax
  45513b:	mov    esi,0x13576c0 ; 0x13576c0 '[LOGIN/OUT] G2R_ROLEDATA_TIMEOUT idx:%d, acc:%s, role:%s'
  455140:	mov    edi,0x6
  455145:	mov    eax,0x0
  45514a:	call   0xf6029c
  45514f:	mov    DWORD PTR [rbp-0x28],0x1
  455156:	mov    rax,QWORD PTR [rip+0x1b107b3]        # 0x1f65910
  45515d:	test   rax,rax
  455160:	je     0x455189
  455162:	mov    rax,QWORD PTR [rip+0x1b107a7]        # 0x1f65910
  455169:	mov    rax,QWORD PTR [rax]
  45516c:	add    rax,0x30
  455170:	mov    rax,QWORD PTR [rax]
  455173:	mov    rdx,QWORD PTR [rip+0x1b10796]        # 0x1f65910
  45517a:	lea    rcx,[rbp-0x90]
  455181:	mov    rsi,rcx
  455184:	mov    rdi,rdx
  455187:	call   rax
  455189:	mov    rax,QWORD PTR [rbp-0x198]
  455190:	mov    rax,QWORD PTR [rax+0x80]
  455197:	mov    esi,0x0
  45519c:	mov    rdi,rax
  45519f:	call   0x67bbfa
  4551a4:	mov    DWORD PTR [rbp-0x20],eax
  4551a7:	cmp    DWORD PTR [rbp-0x20],0x0
  4551ab:	setne  al
  4551ae:	test   al,al
  4551b0:	jne    0x454ee6
  4551b6:	cmp    DWORD PTR [rbp-0x28],0x0
  4551ba:	je     0x4551ce
  4551bc:	mov    rax,QWORD PTR [rbp-0x198]
  4551c3:	mov    rdi,rax
  4551c6:	call   0x4559c0
  4551cb:	jmp    0x4551ce
  4551cd:	nop
  4551ce:	add    rsp,0x190
  4551d5:	pop    rbx
  4551d6:	pop    r12
  4551d8:	leave
  4551d9:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-45b726.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000045b726 <.data+0x5b726>:
  45b726:	push   rbp
  45b727:	mov    rbp,rsp
  45b72a:	sub    rsp,0x20
  45b72e:	mov    QWORD PTR [rbp-0x18],rdi
  45b732:	mov    rax,QWORD PTR [rbp-0x18]
  45b736:	mov    rdi,rax
  45b739:	call   0x44b1f8 ; 0x44b1f8 pthread_mutex_lock@plt
  45b73e:	mov    DWORD PTR [rbp-0x4],eax
  45b741:	cmp    DWORD PTR [rbp-0x4],0x0
  45b745:	sete   al
  45b748:	movzx  eax,al
  45b74b:	leave
  45b74c:	ret
  45b74d:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-45b74e.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000045b74e <.data+0x5b74e>:
  45b74e:	push   rbp
  45b74f:	mov    rbp,rsp
  45b752:	sub    rsp,0x20
  45b756:	mov    QWORD PTR [rbp-0x18],rdi
  45b75a:	mov    rax,QWORD PTR [rbp-0x18]
  45b75e:	mov    rdi,rax
  45b761:	call   0x44b158 ; 0x44b158 pthread_mutex_unlock@plt
  45b766:	mov    DWORD PTR [rbp-0x4],eax
  45b769:	cmp    DWORD PTR [rbp-0x4],0x0
  45b76d:	sete   al
  45b770:	movzx  eax,al
  45b773:	leave
  45b774:	ret
  45b775:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4affe1.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004affe1 <.data+0xaffe1>:
  4affe1:	push   rbp
  4affe2:	mov    rbp,rsp
  4affe5:	push   r13
  4affe7:	push   r12
  4affe9:	push   rbx
  4affea:	sub    rsp,0xc8
  4afff1:	call   0xf6d736
  4afff6:	mov    rax,QWORD PTR [rip+0x19dc9eb]        # 0x1e8c9e8 ; 0x1e8c9e8 GOT g_GlobalFunction => 0x210aec0
  4afffd:	mov    rdi,rax
  4b0000:	call   0x4b3cc6
  4b0005:	mov    rax,QWORD PTR [rip+0x19de4bc]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b000c:	mov    DWORD PTR [rax+0x12ef08],0x12
  4b0016:	mov    rax,QWORD PTR [rip+0x19de4ab]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b001d:	mov    DWORD PTR [rax+0x8],0x0
  4b0024:	lea    rsi,[rip+0xead74e]        # 0x135d779
  4b002b:	mov    edi,0x6
  4b0030:	call   0x44ba98 ; 0x44ba98 setlocale@plt
  4b0035:	mov    ecx,0x100000
  4b003a:	lea    rdx,[rip+0xeada23]        # 0x135da64 ; 0x135da64 'ScriptLog'
  4b0041:	lea    rsi,[rip+0xeada26]        # 0x135da6e ; 0x135da6e '\\_GAMESVR_LOG_'
  4b0048:	mov    rax,QWORD PTR [rip+0x19dd8a9]        # 0x1e8d8f8 ; 0x1e8d8f8 GOT g_ScriptLogFile => 0x21110a0
  4b004f:	mov    rdi,rax
  4b0052:	call   0xf5f208
  4b0057:	mov    ecx,0x100000
  4b005c:	lea    rdx,[rip+0xeada1a]        # 0x135da7d ; 0x135da7d 'ExpLog'
  4b0063:	lea    rsi,[rip+0xeada04]        # 0x135da6e ; 0x135da6e '\\_GAMESVR_LOG_'
  4b006a:	mov    rax,QWORD PTR [rip+0x19de0cf]        # 0x1e8e140 ; 0x1e8e140 GOT g_ModifyExpLogFile => 0x21112a0
  4b0071:	mov    rdi,rax
  4b0074:	call   0xf5f208
  4b0079:	mov    rax,QWORD PTR [rip+0x19de448]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0080:	mov    DWORD PTR [rax+0x172bbc],0x0
  4b008a:	mov    edx,0x80
  4b008f:	mov    esi,0x0
  4b0094:	mov    rax,QWORD PTR [rip+0x19de42d]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b009b:	lea    rdi,[rax+0x172bc0]
  4b00a2:	call   0x44b268 ; 0x44b268 memset@plt
  4b00a7:	mov    ecx,0x100000
  4b00ac:	lea    rdx,[rip+0xead9d1]        # 0x135da84 ; 0x135da84 '\\Kick'
  4b00b3:	lea    rsi,[rip+0xead9d0]        # 0x135da8a ; 0x135da8a '\\logs\\Kick'
  4b00ba:	mov    rax,QWORD PTR [rip+0x19dc8a7]        # 0x1e8c968 ; 0x1e8c968 GOT g_KickLog => 0x1f67ca0
  4b00c1:	mov    rdi,rax
  4b00c4:	call   0xf5f208
  4b00c9:	lea    rax,[rbp-0x40]
  4b00cd:	mov    rdi,rax
  4b00d0:	call   0x45b8d2
  4b00d5:	mov    DWORD PTR [rbp-0x34],0x0
  4b00dc:	mov    edx,0x1
  4b00e1:	mov    esi,0x0
  4b00e6:	lea    rdi,[rip+0xead9a8]        # 0x135da95 ; 0x135da95 '\\servercfg.ini'
  4b00ed:	call   0xf56b28
  4b00f2:	mov    rdx,rax
  4b00f5:	lea    rax,[rbp-0x40]
  4b00f9:	mov    rsi,rdx
  4b00fc:	mov    rdi,rax
  4b00ff:	call   0x45b902
  4b0104:	lea    rax,[rbp-0x40]
  4b0108:	mov    rdi,rax
  4b010b:	call   0x45b94a
  4b0110:	mov    rdx,QWORD PTR [rax]
  4b0113:	add    rdx,0x50
  4b0117:	mov    rbx,QWORD PTR [rdx]
  4b011a:	mov    rdx,QWORD PTR [rip+0x19de3a7]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0121:	mov    r8,rdx
  4b0124:	mov    ecx,0x0
  4b0129:	lea    rdx,[rip+0xead974]        # 0x135daa4 ; 0x135daa4 'RealmType'
  4b0130:	lea    rsi,[rip+0xead977]        # 0x135daae ; 0x135daae 'Server'
  4b0137:	mov    rdi,rax
  4b013a:	call   rbx
  4b013c:	mov    rax,QWORD PTR [rip+0x19de385]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0143:	mov    DWORD PTR [rax+0x4],0x0
  4b014a:	lea    rax,[rbp-0x40]
  4b014e:	mov    rdi,rax
  4b0151:	call   0x45b94a
  4b0156:	mov    rdx,QWORD PTR [rax]
  4b0159:	add    rdx,0xa8
  4b0160:	mov    rbx,QWORD PTR [rdx]
  4b0163:	mov    rdx,QWORD PTR [rip+0x19de35e]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b016a:	lea    rcx,[rdx+0x4]
  4b016e:	lea    rdx,[rip+0xead940]        # 0x135dab5 ; 0x135dab5 'IsMatchRealm'
  4b0175:	lea    rsi,[rip+0xead932]        # 0x135daae ; 0x135daae 'Server'
  4b017c:	mov    rdi,rax
  4b017f:	call   rbx
  4b0181:	mov    DWORD PTR [rbp-0x30],eax
  4b0184:	mov    rax,QWORD PTR [rip+0x19de33d]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b018b:	mov    edx,DWORD PTR [rax+0x4]
  4b018e:	mov    rax,QWORD PTR [rip+0x19de333]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0195:	mov    eax,DWORD PTR [rax]
  4b0197:	mov    ecx,edx
  4b0199:	mov    edx,eax
  4b019b:	lea    rsi,[rip+0xead926]        # 0x135dac8 ; 0x135dac8 '[GameServer Type] RealmType=%d, IsMatchRealm=%d'
  4b01a2:	mov    edi,0x1000006
  4b01a7:	mov    eax,0x0
  4b01ac:	call   0xf6029c
  4b01b1:	mov    rax,QWORD PTR [rip+0x19de310]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b01b8:	mov    DWORD PTR [rax+0xc],0x0
  4b01bf:	lea    rax,[rbp-0x40]
  4b01c3:	mov    rdi,rax
  4b01c6:	call   0x45b94a
  4b01cb:	mov    rdx,QWORD PTR [rax]
  4b01ce:	add    rdx,0x50
  4b01d2:	mov    rbx,QWORD PTR [rdx]
  4b01d5:	mov    rdx,QWORD PTR [rip+0x19de2ec]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b01dc:	lea    r8,[rdx+0x10]
  4b01e0:	mov    ecx,0x1
  4b01e5:	lea    rdx,[rip+0xead90c]        # 0x135daf8 ; 0x135daf8 'LiangShanNpcDebug'
  4b01ec:	lea    rsi,[rip+0xead917]        # 0x135db0a ; 0x135db0a 'BugFix'
  4b01f3:	mov    rdi,rax
  4b01f6:	call   rbx
  4b01f8:	mov    rax,QWORD PTR [rip+0x19de2c9]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b01ff:	mov    eax,DWORD PTR [rax+0x10]
  4b0202:	mov    edx,eax
  4b0204:	lea    rsi,[rip+0xead906]        # 0x135db11 ; 0x135db11 'BugFix.LiangShanNpcDebug = %d'
  4b020b:	mov    edi,0x6
  4b0210:	mov    eax,0x0
  4b0215:	call   0xf6029c
  4b021a:	mov    rax,QWORD PTR [rip+0x19de2a7]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0221:	mov    eax,DWORD PTR [rax+0x10]
  4b0224:	test   eax,eax
  4b0226:	jle    0x4b0281
  4b0228:	lea    rax,[rbp-0x40]
  4b022c:	mov    rdi,rax
  4b022f:	call   0x45b94a
  4b0234:	mov    rdx,QWORD PTR [rax]
  4b0237:	add    rdx,0xb8
  4b023e:	mov    rbx,QWORD PTR [rdx]
  4b0241:	mov    rdx,QWORD PTR [rip+0x19de280]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0248:	mov    edx,DWORD PTR [rdx+0x10]
  4b024b:	sub    edx,0x1
  4b024e:	mov    ecx,edx
  4b0250:	lea    rdx,[rip+0xead8a1]        # 0x135daf8 ; 0x135daf8 'LiangShanNpcDebug'
  4b0257:	lea    rsi,[rip+0xead8ac]        # 0x135db0a ; 0x135db0a 'BugFix'
  4b025e:	mov    rdi,rax
  4b0261:	call   rbx
  4b0263:	lea    rax,[rbp-0x40]
  4b0267:	mov    rdi,rax
  4b026a:	call   0x45b94a
  4b026f:	mov    rdx,QWORD PTR [rax]
  4b0272:	mov    rdx,QWORD PTR [rdx]
  4b0275:	lea    rsi,[rip+0xead819]        # 0x135da95 ; 0x135da95 '\\servercfg.ini'
  4b027c:	mov    rdi,rax
  4b027f:	call   rdx
  4b0281:	mov    DWORD PTR [rbp-0x44],0x0
  4b0288:	lea    rax,[rbp-0x40]
  4b028c:	mov    rdi,rax
  4b028f:	call   0x45b94a
  4b0294:	mov    rdx,QWORD PTR [rax]
  4b0297:	add    rdx,0x50
  4b029b:	mov    rbx,QWORD PTR [rdx]
  4b029e:	lea    rdx,[rbp-0x44]
  4b02a2:	mov    r8,rdx
  4b02a5:	mov    ecx,0x0
  4b02aa:	lea    rdx,[rip+0xead87f]        # 0x135db30 ; 0x135db30 'IS_KINGSOFT_INNER_VERSION_acc_jh34ji84r347e8T56'
  4b02b1:	lea    rsi,[rip+0xead7f6]        # 0x135daae ; 0x135daae 'Server'
  4b02b8:	mov    rdi,rax
  4b02bb:	call   rbx
  4b02bd:	mov    eax,DWORD PTR [rbp-0x44]
  4b02c0:	mov    ecx,0x0
  4b02c5:	mov    edx,eax
  4b02c7:	lea    rsi,[rip+0xead892]        # 0x135db60 ; 0x135db60 'IS_KINGSOFT_INNER_VERSION=%d|%d'
  4b02ce:	mov    edi,0x6
  4b02d3:	mov    eax,0x0
  4b02d8:	call   0xf6029c
  4b02dd:	mov    DWORD PTR [rbp-0x2c],0x0
  4b02e4:	mov    eax,DWORD PTR [rbp-0x44]
  4b02e7:	cmp    DWORD PTR [rbp-0x2c],eax
  4b02ea:	je     0x4b0311
  4b02ec:	mov    eax,DWORD PTR [rbp-0x44]
  4b02ef:	mov    edx,0x0
  4b02f4:	mov    esi,eax
  4b02f6:	lea    rdi,[rip+0xead883]        # 0x135db80 ; 0x135db80 'IS_KINGSOFT_INNER_VERSION=%d|%d, error\n'
  4b02fd:	mov    eax,0x0
  4b0302:	call   0x44ae68 ; 0x44ae68 printf@plt
  4b0307:	mov    ebx,0x0
  4b030c:	jmp    0x4b0edf
  4b0311:	mov    DWORD PTR [rbp-0x48],0x0
  4b0318:	lea    rax,[rbp-0x40]
  4b031c:	mov    rdi,rax
  4b031f:	call   0x45b94a
  4b0324:	mov    rdx,QWORD PTR [rax]
  4b0327:	add    rdx,0x50
  4b032b:	mov    rbx,QWORD PTR [rdx]
  4b032e:	lea    rdx,[rbp-0x48]
  4b0332:	mov    r8,rdx
  4b0335:	mov    ecx,0x0
  4b033a:	lea    rdx,[rip+0xead867]        # 0x135dba8 ; 0x135dba8 'IS_EXP_SVR'
  4b0341:	lea    rsi,[rip+0xead766]        # 0x135daae ; 0x135daae 'Server'
  4b0348:	mov    rdi,rax
  4b034b:	call   rbx
  4b034d:	mov    eax,DWORD PTR [rbp-0x48]
  4b0350:	mov    ecx,0x0
  4b0355:	mov    edx,eax
  4b0357:	lea    rsi,[rip+0xead855]        # 0x135dbb3 ; 0x135dbb3 'IS_EXP_SVR=%d|%d'
  4b035e:	mov    edi,0x6
  4b0363:	mov    eax,0x0
  4b0368:	call   0xf6029c
  4b036d:	mov    DWORD PTR [rbp-0x28],0x0
  4b0374:	mov    eax,DWORD PTR [rbp-0x48]
  4b0377:	cmp    DWORD PTR [rbp-0x28],eax
  4b037a:	je     0x4b03a1
  4b037c:	mov    eax,DWORD PTR [rbp-0x48]
  4b037f:	mov    edx,0x0
  4b0384:	mov    esi,eax
  4b0386:	lea    rdi,[rip+0xead837]        # 0x135dbc4 ; 0x135dbc4 'IS_EXP_SVR=%d|%d, error\n'
  4b038d:	mov    eax,0x0
  4b0392:	call   0x44ae68 ; 0x44ae68 printf@plt
  4b0397:	mov    ebx,0x0
  4b039c:	jmp    0x4b0edf
  4b03a1:	mov    DWORD PTR [rbp-0x4c],0x0
  4b03a8:	lea    rax,[rbp-0x40]
  4b03ac:	mov    rdi,rax
  4b03af:	call   0x45b94a
  4b03b4:	mov    rdx,QWORD PTR [rax]
  4b03b7:	add    rdx,0x50
  4b03bb:	mov    rbx,QWORD PTR [rdx]
  4b03be:	lea    rdx,[rbp-0x4c]
  4b03c2:	mov    r8,rdx
  4b03c5:	mov    ecx,0x1
  4b03ca:	lea    rdx,[rip+0xead80c]        # 0x135dbdd ; 0x135dbdd 'ISoINTERNALoTESToSVR'
  4b03d1:	lea    rsi,[rip+0xead6d6]        # 0x135daae ; 0x135daae 'Server'
  4b03d8:	mov    rdi,rax
  4b03db:	call   rbx
  4b03dd:	call   0xbabc2c
  4b03e2:	mov    esi,0x3
  4b03e7:	mov    rdi,rax
  4b03ea:	call   0xbac114
  4b03ef:	mov    r12d,eax
  4b03f2:	mov    eax,DWORD PTR [rbp-0x4c]
  4b03f5:	cmp    eax,0x1
  4b03f8:	sete   al
  4b03fb:	movzx  ebx,al
  4b03fe:	call   0xbabc2c
  4b0403:	mov    ecx,r12d
  4b0406:	mov    edx,ebx
  4b0408:	mov    esi,0x3
  4b040d:	mov    rdi,rax
  4b0410:	call   0xbac140
  4b0415:	mov    DWORD PTR [rbp-0x50],0x0
  4b041c:	mov    QWORD PTR [rbp-0xe0],0x0
  4b0427:	lea    rbx,[rbp-0xd8]
  4b042e:	mov    eax,0x0
  4b0433:	mov    edx,0xf
  4b0438:	mov    rdi,rbx
  4b043b:	mov    rcx,rdx
  4b043e:	rep stos QWORD PTR es:[rdi],rax
  4b0441:	lea    rax,[rbp-0x40]
  4b0445:	mov    rdi,rax
  4b0448:	call   0x45b94a
  4b044d:	mov    rdx,QWORD PTR [rax]
  4b0450:	add    rdx,0x50
  4b0454:	mov    rbx,QWORD PTR [rdx]
  4b0457:	mov    edx,DWORD PTR [rbp-0x50]
  4b045a:	lea    rcx,[rbp-0x50]
  4b045e:	mov    r8,rcx
  4b0461:	mov    ecx,edx
  4b0463:	lea    rdx,[rip+0xead788]        # 0x135dbf2 ; 0x135dbf2 'ServerCount'
  4b046a:	lea    rsi,[rip+0xead63d]        # 0x135daae ; 0x135daae 'Server'
  4b0471:	mov    rdi,rax
  4b0474:	call   rbx
  4b0476:	lea    rax,[rbp-0x40]
  4b047a:	mov    rdi,rax
  4b047d:	call   0x45b94a
  4b0482:	mov    rdx,QWORD PTR [rax]
  4b0485:	add    rdx,0x48
  4b0489:	mov    rbx,QWORD PTR [rdx]
  4b048c:	lea    rdx,[rbp-0xe0]
  4b0493:	mov    r9d,0x80
  4b0499:	mov    r8,rdx
  4b049c:	lea    rcx,[rip+0xead2d6]        # 0x135d779
  4b04a3:	lea    rdx,[rip+0xead754]        # 0x135dbfe ; 0x135dbfe 'ServerIndex'
  4b04aa:	lea    rsi,[rip+0xead5fd]        # 0x135daae ; 0x135daae 'Server'
  4b04b1:	mov    rdi,rax
  4b04b4:	call   rbx
  4b04b6:	mov    eax,DWORD PTR [rbp-0x50]
  4b04b9:	lea    rdx,[rbp-0xe0]
  4b04c0:	mov    rcx,rdx
  4b04c3:	mov    edx,eax
  4b04c5:	lea    rsi,[rip+0xead744]        # 0x135dc10 ; 0x135dc10 '[GameServer] ServerCount=%d, ServerIndex=%s'
  4b04cc:	mov    edi,0x1000006
  4b04d1:	mov    eax,0x0
  4b04d6:	call   0xf6029c
  4b04db:	lea    rdi,[rip+0xead75a]        # 0x135dc3c ; 0x135dc3c '\\settings\\game_setting.ini'
  4b04e2:	call   0x4b1327
  4b04e7:	lea    rax,[rbp-0x58]
  4b04eb:	mov    rdi,rax
  4b04ee:	call   0x44b9d8 ; 0x44b9d8 time@plt
  4b04f3:	mov    edi,eax
  4b04f5:	call   0x44c198 ; 0x44c198 srand@plt
  4b04fa:	mov    rax,QWORD PTR [rbp-0x58]
  4b04fe:	mov    edi,eax
  4b0500:	call   0xf628b4
  4b0505:	mov    rax,QWORD PTR [rip+0x19ddfbc]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b050c:	mov    DWORD PTR [rax+0x12ef00],0x0
  4b0516:	mov    rax,QWORD PTR [rip+0x19ddfab]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b051d:	mov    DWORD PTR [rax+0x1c],0x0
  4b0524:	mov    rax,QWORD PTR [rip+0x19ddf9d]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b052b:	mov    DWORD PTR [rax+0x20],0x0
  4b0532:	mov    rax,QWORD PTR [rip+0x19ddf8f]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0539:	mov    DWORD PTR [rax+0x12ef04],0x0
  4b0543:	mov    rax,QWORD PTR [rip+0x19ddf7e]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b054a:	mov    QWORD PTR [rax+0x12a9e0],0x0
  4b0555:	mov    rax,QWORD PTR [rip+0x19ddf6c]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b055c:	mov    QWORD PTR [rax+0x12a9e8],0x0
  4b0567:	mov    rax,QWORD PTR [rip+0x19ddf5a]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b056e:	mov    QWORD PTR [rax+0x12a9f0],0x0
  4b0579:	mov    rax,QWORD PTR [rip+0x19ddf48]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0580:	mov    QWORD PTR [rax+0x12a9f8],0x0
  4b058b:	mov    rax,QWORD PTR [rip+0x19ddf36]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0592:	mov    QWORD PTR [rax+0x1307a8],0x0
  4b059d:	mov    rax,QWORD PTR [rip+0x19ddf24]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b05a4:	mov    QWORD PTR [rax+0x1309b8],0x0
  4b05af:	mov    rax,QWORD PTR [rip+0x19ddf12]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b05b6:	mov    QWORD PTR [rax+0x1309b0],0x0
  4b05c1:	mov    rax,QWORD PTR [rip+0x19ddf00]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b05c8:	mov    DWORD PTR [rax+0x172bb8],0x0
  4b05d2:	mov    rax,QWORD PTR [rip+0x19ddeef]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b05d9:	mov    WORD PTR [rax+0x172c40],0x0
  4b05e2:	mov    rax,QWORD PTR [rip+0x19ddedf]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b05e9:	mov    WORD PTR [rax+0x172c42],0x0
  4b05f2:	mov    rax,QWORD PTR [rip+0x19ddecf]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b05f9:	mov    WORD PTR [rax+0x172c44],0x0
  4b0602:	mov    rax,QWORD PTR [rip+0x19ddebf]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0609:	mov    DWORD PTR [rax+0x172c48],0x0
  4b0613:	mov    rax,QWORD PTR [rip+0x19ddeae]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b061a:	mov    DWORD PTR [rax+0x172c4c],0x0
  4b0624:	mov    rax,QWORD PTR [rip+0x19dde9d]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b062b:	mov    DWORD PTR [rax+0x172ce0],0x0
  4b0635:	mov    rax,QWORD PTR [rip+0x19dde8c]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b063c:	mov    DWORD PTR [rax+0x172ce4],0x0
  4b0646:	mov    rax,QWORD PTR [rip+0x19dde7b]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b064d:	mov    DWORD PTR [rax+0x172ce8],0x0
  4b0657:	mov    rax,QWORD PTR [rip+0x19dde6a]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b065e:	mov    BYTE PTR [rax+0x172cec],0x1
  4b0665:	call   0xd28628
  4b066a:	mov    rdi,rax
  4b066d:	call   0xd286ca
  4b0672:	call   0xd51cdc
  4b0677:	mov    rdi,rax
  4b067a:	call   0xd51f56
  4b067f:	call   0x4af36f
  4b0684:	test   eax,eax
  4b0686:	sete   al
  4b0689:	test   al,al
  4b068b:	je     0x4b0697
  4b068d:	mov    ebx,0x0
  4b0692:	jmp    0x4b0edf
  4b0697:	mov    rax,QWORD PTR [rip+0x19d8f7a]        # 0x1e89618 ; 0x1e89618 GOT g_clsTongProcess => 0x2cb2180
  4b069e:	mov    rdi,rax
  4b06a1:	call   0x82f5e0
  4b06a6:	test   eax,eax
  4b06a8:	sete   al
  4b06ab:	test   al,al
  4b06ad:	je     0x4b06bb
  4b06af:	lea    rdi,[rip+0xead5a2]        # 0x135dc58 ; 0x135dc58 'Init new tong system error! Tong function disabled!'
  4b06b6:	call   0x44bf68 ; 0x44bf68 puts@plt
  4b06bb:	mov    rax,QWORD PTR [rip+0x19da38e]        # 0x1e8aa50 ; 0x1e8aa50 GOT g_CharacterConfig => 0x2565120
  4b06c2:	mov    rdi,rax
  4b06c5:	call   0x61d8a6
  4b06ca:	xor    eax,0x1
  4b06cd:	test   al,al
  4b06cf:	je     0x4b06db
  4b06d1:	mov    ebx,0x0
  4b06d6:	jmp    0x4b0edf
  4b06db:	mov    rax,QWORD PTR [rip+0x19dd886]        # 0x1e8df68 ; 0x1e8df68 GOT g_SubWorldSet => 0x210e300
  4b06e2:	mov    rdi,rax
  4b06e5:	call   0x6e6eb2
  4b06ea:	mov    edi,0x28
  4b06ef:	call   0x1355000 ; 0x1355000 operator new(unsigned long)
  4b06f4:	mov    rbx,rax
  4b06f7:	mov    rax,rbx
  4b06fa:	mov    rdi,rax
  4b06fd:	call   0x4bab58
  4b0702:	jmp    0x4b071d
  4b0704:	mov    r12d,edx
  4b0707:	mov    r13,rax
  4b070a:	mov    rdi,rbx
  4b070d:	call   0x13543c0 ; 0x13543c0 free
  4b0712:	mov    rax,r13
  4b0715:	movsxd rdx,r12d
  4b0718:	jmp    0x4b0ec0
  4b071d:	mov    rdx,rbx
  4b0720:	mov    rax,QWORD PTR [rip+0x19ddda1]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0727:	mov    QWORD PTR [rax+0x12a9e0],rdx
  4b072e:	mov    rax,QWORD PTR [rip+0x19ddd93]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0735:	mov    rax,QWORD PTR [rax+0x12a9e0]
  4b073c:	mov    edx,0x12c
  4b0741:	mov    esi,0x708
  4b0746:	mov    rdi,rax
  4b0749:	call   0x4babb0
  4b074e:	mov    edi,0x28
  4b0753:	call   0x1355000 ; 0x1355000 operator new(unsigned long)
  4b0758:	mov    rbx,rax
  4b075b:	mov    rax,rbx
  4b075e:	mov    rdi,rax
  4b0761:	call   0x4bac56
  4b0766:	jmp    0x4b0781
  4b0768:	mov    r12d,edx
  4b076b:	mov    r13,rax
  4b076e:	mov    rdi,rbx
  4b0771:	call   0x13543c0 ; 0x13543c0 free
  4b0776:	mov    rax,r13
  4b0779:	movsxd rdx,r12d
  4b077c:	jmp    0x4b0ec0
  4b0781:	mov    rdx,rbx
  4b0784:	mov    rax,QWORD PTR [rip+0x19ddd3d]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b078b:	mov    QWORD PTR [rax+0x12a9f0],rdx
  4b0792:	mov    rax,QWORD PTR [rip+0x19ddd2f]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0799:	mov    rax,QWORD PTR [rax+0x12a9f0]
  4b07a0:	mov    edx,0x12c
  4b07a5:	mov    esi,0x708
  4b07aa:	mov    rdi,rax
  4b07ad:	call   0x4bacae
  4b07b2:	mov    edi,0x28
  4b07b7:	call   0x1355000 ; 0x1355000 operator new(unsigned long)
  4b07bc:	mov    rbx,rax
  4b07bf:	mov    rax,rbx
  4b07c2:	mov    rdi,rax
  4b07c5:	call   0x4bad54
  4b07ca:	jmp    0x4b07e5
  4b07cc:	mov    r12d,edx
  4b07cf:	mov    r13,rax
  4b07d2:	mov    rdi,rbx
  4b07d5:	call   0x13543c0 ; 0x13543c0 free
  4b07da:	mov    rax,r13
  4b07dd:	movsxd rdx,r12d
  4b07e0:	jmp    0x4b0ec0
  4b07e5:	mov    rdx,rbx
  4b07e8:	mov    rax,QWORD PTR [rip+0x19ddcd9]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b07ef:	mov    QWORD PTR [rax+0x12a9f8],rdx
  4b07f6:	mov    rax,QWORD PTR [rip+0x19daa53]        # 0x1e8b250 ; 0x1e8b250 GOT g_GlobalValue => 0x2e595a0
  4b07fd:	mov    ecx,DWORD PTR [rax+0xc]
  4b0800:	mov    edx,0x66666667
  4b0805:	mov    eax,ecx
  4b0807:	imul   edx
  4b0809:	sar    edx,0x3
  4b080c:	mov    eax,ecx
  4b080e:	sar    eax,0x1f
  4b0811:	sub    edx,eax
  4b0813:	mov    rax,QWORD PTR [rip+0x19daa36]        # 0x1e8b250 ; 0x1e8b250 GOT g_GlobalValue => 0x2e595a0
  4b081a:	mov    ecx,DWORD PTR [rax+0xc]
  4b081d:	mov    rax,QWORD PTR [rip+0x19ddca4]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0824:	mov    rax,QWORD PTR [rax+0x12a9f8]
  4b082b:	mov    esi,ecx
  4b082d:	mov    rdi,rax
  4b0830:	call   0x4badac
  4b0835:	call   0x4aea0c
  4b083a:	call   0x4af08d
  4b083f:	call   0x4aed84
  4b0844:	call   0x4aeeec
  4b0849:	mov    edi,0x28
  4b084e:	call   0x1355000 ; 0x1355000 operator new(unsigned long)
  4b0853:	mov    rbx,rax
  4b0856:	mov    rax,rbx
  4b0859:	mov    rdi,rax
  4b085c:	call   0x4bae52
  4b0861:	jmp    0x4b087c
  4b0863:	mov    r12d,edx
  4b0866:	mov    r13,rax
  4b0869:	mov    rdi,rbx
  4b086c:	call   0x13543c0 ; 0x13543c0 free
  4b0871:	mov    rax,r13
  4b0874:	movsxd rdx,r12d
  4b0877:	jmp    0x4b0ec0
  4b087c:	mov    rdx,rbx
  4b087f:	mov    rax,QWORD PTR [rip+0x19ddc42]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0886:	mov    QWORD PTR [rax+0x12a9e8],rdx
  4b088d:	mov    rax,QWORD PTR [rip+0x19da9bc]        # 0x1e8b250 ; 0x1e8b250 GOT g_GlobalValue => 0x2e595a0
  4b0894:	mov    ecx,DWORD PTR [rax+0x8]
  4b0897:	mov    edx,0x66666667
  4b089c:	mov    eax,ecx
  4b089e:	imul   edx
  4b08a0:	sar    edx,0x2
  4b08a3:	mov    eax,ecx
  4b08a5:	sar    eax,0x1f
  4b08a8:	sub    edx,eax
  4b08aa:	mov    rax,QWORD PTR [rip+0x19da99f]        # 0x1e8b250 ; 0x1e8b250 GOT g_GlobalValue => 0x2e595a0
  4b08b1:	mov    ecx,DWORD PTR [rax+0x8]
  4b08b4:	mov    rax,QWORD PTR [rip+0x19ddc0d]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b08bb:	mov    rax,QWORD PTR [rax+0x12a9e8]
  4b08c2:	mov    esi,ecx
  4b08c4:	mov    rdi,rax
  4b08c7:	call   0x4baeaa
  4b08cc:	mov    rax,QWORD PTR [rip+0x19ddbf5]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b08d3:	lea    rdi,[rax+0x170c40]
  4b08da:	call   0x8617fa
  4b08df:	mov    rax,QWORD PTR [rip+0x19ddbe2]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b08e6:	lea    rdi,[rax+0x170c60]
  4b08ed:	call   0xaaa1c0
  4b08f2:	mov    rax,QWORD PTR [rip+0x19ddbcf]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b08f9:	lea    rdi,[rax+0x172e18]
  4b0900:	call   0x4e7e32
  4b0905:	mov    rax,QWORD PTR [rip+0x19ddbbc]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b090c:	lea    rdi,[rax+0x1a2ea8]
  4b0913:	call   0xb03758
  4b0918:	mov    rax,QWORD PTR [rip+0x19ddba9]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b091f:	lea    rdi,[rax+0x1307b0]
  4b0926:	call   0x8076d4
  4b092b:	mov    rax,QWORD PTR [rip+0x19ddb96]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0932:	lea    rdi,[rax+0x1307b0]
  4b0939:	call   0x807724
  4b093e:	mov    rax,QWORD PTR [rip+0x19ddb83]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0945:	mov    DWORD PTR [rax+0x12ef0c],0x2710
  4b094f:	mov    edi,0x28
  4b0954:	call   0x1355000 ; 0x1355000 operator new(unsigned long)
  4b0959:	mov    rbx,rax
  4b095c:	mov    rax,rbx
  4b095f:	mov    rdi,rax
  4b0962:	call   0x4baf50
  4b0967:	jmp    0x4b0982
  4b0969:	mov    r12d,edx
  4b096c:	mov    r13,rax
  4b096f:	mov    rdi,rbx
  4b0972:	call   0x13543c0 ; 0x13543c0 free
  4b0977:	mov    rax,r13
  4b097a:	movsxd rdx,r12d
  4b097d:	jmp    0x4b0ec0
  4b0982:	mov    rdx,rbx
  4b0985:	mov    rax,QWORD PTR [rip+0x19ddb3c]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b098c:	mov    QWORD PTR [rax+0x1307a8],rdx
  4b0993:	mov    rax,QWORD PTR [rip+0x19da8b6]        # 0x1e8b250 ; 0x1e8b250 GOT g_GlobalValue => 0x2e595a0
  4b099a:	mov    ecx,DWORD PTR [rax+0x4]
  4b099d:	mov    edx,0x2aaaaaab
  4b09a2:	mov    eax,ecx
  4b09a4:	imul   edx
  4b09a6:	mov    eax,ecx
  4b09a8:	sar    eax,0x1f
  4b09ab:	sub    edx,eax
  4b09ad:	mov    rax,QWORD PTR [rip+0x19da89c]        # 0x1e8b250 ; 0x1e8b250 GOT g_GlobalValue => 0x2e595a0
  4b09b4:	mov    ecx,DWORD PTR [rax+0x4]
  4b09b7:	mov    rax,QWORD PTR [rip+0x19ddb0a]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b09be:	mov    rax,QWORD PTR [rax+0x1307a8]
  4b09c5:	mov    esi,ecx
  4b09c7:	mov    rdi,rax
  4b09ca:	call   0x4bafa8
  4b09cf:	lea    rdi,[rip+0xead2ba]        # 0x135dc90 ; 0x135dc90 '=============================================================='
  4b09d6:	call   0x44bf68 ; 0x44bf68 puts@plt
  4b09db:	mov    rax,QWORD PTR [rip+0x19da86e]        # 0x1e8b250 ; 0x1e8b250 GOT g_GlobalValue => 0x2e595a0
  4b09e2:	mov    edx,DWORD PTR [rax+0x8]
  4b09e5:	mov    rax,QWORD PTR [rip+0x19da864]        # 0x1e8b250 ; 0x1e8b250 GOT g_GlobalValue => 0x2e595a0
  4b09ec:	mov    eax,DWORD PTR [rax]
  4b09ee:	mov    ecx,edx
  4b09f0:	mov    edx,0x708
  4b09f5:	mov    esi,eax
  4b09f7:	lea    rdi,[rip+0xead2d2]        # 0x135dcd0 ; 0x135dcd0 'MaxSubWorldCount = %d\tMaxPlayerCount = %d\tMaxNpcCount = %d\n'
  4b09fe:	mov    eax,0x0
  4b0a03:	call   0x44ae68 ; 0x44ae68 printf@plt
  4b0a08:	mov    rax,QWORD PTR [rip+0x19da841]        # 0x1e8b250 ; 0x1e8b250 GOT g_GlobalValue => 0x2e595a0
  4b0a0f:	mov    edx,DWORD PTR [rax+0x10]
  4b0a12:	mov    rax,QWORD PTR [rip+0x19da837]        # 0x1e8b250 ; 0x1e8b250 GOT g_GlobalValue => 0x2e595a0
  4b0a19:	mov    eax,DWORD PTR [rax+0xc]
  4b0a1c:	mov    esi,eax
  4b0a1e:	lea    rdi,[rip+0xead2eb]        # 0x135dd10 ; 0x135dd10 'MaxItemCount = %d\tMaxObjCount = %d\n'
  4b0a25:	mov    eax,0x0
  4b0a2a:	call   0x44ae68 ; 0x44ae68 printf@plt
  4b0a2f:	mov    rax,QWORD PTR [rip+0x19da81a]        # 0x1e8b250 ; 0x1e8b250 GOT g_GlobalValue => 0x2e595a0
  4b0a36:	mov    eax,DWORD PTR [rax+0x14]
  4b0a39:	mov    esi,eax
  4b0a3b:	lea    rdi,[rip+0xead2f2]        # 0x135dd34 ; 0x135dd34 'MaxMissileCount = %d\n'
  4b0a42:	mov    eax,0x0
  4b0a47:	call   0x44ae68 ; 0x44ae68 printf@plt
  4b0a4c:	lea    rdi,[rip+0xead23d]        # 0x135dc90 ; 0x135dc90 '=============================================================='
  4b0a53:	call   0x44bf68 ; 0x44bf68 puts@plt
  4b0a58:	call   0x4aff4f
  4b0a5d:	call   0x8a35c3
  4b0a62:	mov    rax,QWORD PTR [rip+0x19da7cf]        # 0x1e8b238 ; 0x1e8b238 GOT g_ChainTaskSet => 0x2a7c5a0
  4b0a69:	mov    rdi,rax
  4b0a6c:	call   0x7d4c6c
  4b0a71:	mov    rax,QWORD PTR [rip+0x19da7a0]        # 0x1e8b218 ; 0x1e8b218 GOT g_PlayerEventMan => 0x21b66c0
  4b0a78:	mov    rdi,rax
  4b0a7b:	call   0x507222
  4b0a80:	call   0x4ae998
  4b0a85:	lea    rsi,[rip+0xead2c4]        # 0x135dd50 ; 0x135dd50 '\\script\\online_activites\\online_activites.txt'
  4b0a8c:	mov    rax,QWORD PTR [rip+0x19dd925]        # 0x1e8e3b8 ; 0x1e8e3b8 GOT g_EventManager => 0x3d5c8e0
  4b0a93:	mov    rdi,rax
  4b0a96:	call   0xc3fb6e
  4b0a9b:	test   eax,eax
  4b0a9d:	sete   al
  4b0aa0:	test   al,al
  4b0aa2:	je     0x4b0ab0
  4b0aa4:	lea    rdi,[rip+0xead2d3]        # 0x135dd7e ; 0x135dd7e 'init eventmanager failed!'
  4b0aab:	call   0x44bf68 ; 0x44bf68 puts@plt
  4b0ab0:	mov    rax,QWORD PTR [rip+0x19dce69]        # 0x1e8d920 ; 0x1e8d920 GOT g_SkillManager => 0x274d3e0
  4b0ab7:	mov    rdi,rax
  4b0aba:	call   0x6bed0e
  4b0abf:	test   eax,eax
  4b0ac1:	sete   al
  4b0ac4:	test   al,al
  4b0ac6:	je     0x4b0ad2
  4b0ac8:	mov    ebx,0x0
  4b0acd:	jmp    0x4b0edf
  4b0ad2:	call   0x4bb04d
  4b0ad7:	mov    rdi,rax
  4b0ada:	call   0xcd308a
  4b0adf:	mov    rax,QWORD PTR [rip+0x19d8b1a]        # 0x1e89600 ; 0x1e89600 GOT g_MissleManager => 0x26cb300
  4b0ae6:	mov    rdi,rax
  4b0ae9:	call   0x68ed54
  4b0aee:	mov    rax,QWORD PTR [rip+0x19dd50b]        # 0x1e8e000 ; 0x1e8e000 GOT g_MissleSet => 0x26ebb60
  4b0af5:	mov    rdi,rax
  4b0af8:	call   0x69540a
  4b0afd:	mov    rax,QWORD PTR [rip+0x19da7c4]        # 0x1e8b2c8 ; 0x1e8b2c8 GOT g_AntiPlugConfig => 0x3000460
  4b0b04:	mov    rdi,rax
  4b0b07:	call   0x8fda50
  4b0b0c:	mov    rax,QWORD PTR [rip+0x19dac75]        # 0x1e8b788 ; 0x1e8b788 GOT g_AntiBotSignConfig => 0x2fbf3e0
  4b0b13:	mov    rdi,rax
  4b0b16:	call   0x8e91a8
  4b0b1b:	mov    DWORD PTR [rbp-0x24],0x0
  4b0b22:	mov    rax,QWORD PTR [rip+0x19dd99f]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0b29:	lea    rdi,[rax+0x1308e8]
  4b0b30:	call   0x554718
  4b0b35:	mov    edx,0x0
  4b0b3a:	mov    esi,0x0
  4b0b3f:	lea    rdi,[rip+0xead252]        # 0x135dd98 ; 0x135dd98 '\\settings\\npcs.txt'
  4b0b46:	call   0xf5a0d4
  4b0b4b:	mov    rdx,QWORD PTR [rip+0x19dd976]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0b52:	mov    QWORD PTR [rdx+0x1309a8],rax
  4b0b59:	mov    rax,QWORD PTR [rip+0x19dc7d0]        # 0x1e8d330 ; 0x1e8d330 GOT g_ResListSvr => 0x25a6180
  4b0b60:	mov    rdi,rax
  4b0b63:	call   0x62a2d0
  4b0b68:	mov    rax,QWORD PTR [rip+0x19db7b1]        # 0x1e8c320 ; 0x1e8c320 GOT g_ObjSet => 0x29d9d60
  4b0b6f:	mov    rdi,rax
  4b0b72:	call   0x7b1d26
  4b0b77:	mov    rax,QWORD PTR [rip+0x19dd94a]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0b7e:	lea    rdi,[rax+0x28]
  4b0b82:	call   0x4c77e8
  4b0b87:	mov    rax,QWORD PTR [rip+0x19dd93a]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0b8e:	lea    rdi,[rax+0x12aa00]
  4b0b95:	call   0x777596
  4b0b9a:	mov    rax,QWORD PTR [rip+0x19dcabf]        # 0x1e8d660 ; 0x1e8d660 GOT g_ItemTemplate => 0x29373a0
  4b0ba1:	mov    rdi,rax
  4b0ba4:	call   0x78a040
  4b0ba9:	mov    rax,QWORD PTR [rip+0x19dd918]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0bb0:	lea    rdi,[rax+0x12aa00]
  4b0bb7:	call   0x7788b0
  4b0bbc:	call   0xc52276
  4b0bc1:	mov    rdi,rax
  4b0bc4:	call   0xc526d4
  4b0bc9:	call   0xd3943c
  4b0bce:	mov    rdi,rax
  4b0bd1:	call   0xd3a2e4
  4b0bd6:	mov    rax,QWORD PTR [rip+0x19d8ad3]        # 0x1e896b0 ; 0x1e896b0 GOT g_BuySell => 0x2812b40
  4b0bdd:	mov    rdi,rax
  4b0be0:	call   0x6fc4fa
  4b0be5:	test   eax,eax
  4b0be7:	sete   al
  4b0bea:	test   al,al
  4b0bec:	je     0x4b0bff
  4b0bee:	lea    rdi,[rip+0xead1b6]        # 0x135ddab ; 0x135ddab 'Buysell init failed!'
  4b0bf5:	mov    eax,0x0
  4b0bfa:	call   0xf5ef64
  4b0bff:	mov    rax,QWORD PTR [rip+0x19dd362]        # 0x1e8df68 ; 0x1e8df68 GOT g_SubWorldSet => 0x210e300
  4b0c06:	mov    rdi,rax
  4b0c09:	call   0x6e7430
  4b0c0e:	mov    edx,0x12c
  4b0c13:	mov    esi,0x708
  4b0c18:	mov    rax,QWORD PTR [rip+0x19dd8a9]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0c1f:	lea    rdi,[rax+0x130a98]
  4b0c26:	call   0x4bb0c2
  4b0c2b:	call   0x957000
  4b0c30:	lea    rax,[rbp-0x58]
  4b0c34:	mov    rdi,rax
  4b0c37:	call   0x44bf78 ; 0x44bf78 ctime@plt
  4b0c3c:	mov    rsi,rax
  4b0c3f:	lea    rdi,[rip+0xead17a]        # 0x135ddc0 ; 0x135ddc0 'Starting Core......%s'
  4b0c46:	mov    eax,0x0
  4b0c4b:	call   0xf5ef64
  4b0c50:	call   0x4c1766
  4b0c55:	call   0x4c1750
  4b0c5a:	test   eax,eax
  4b0c5c:	sete   al
  4b0c5f:	test   al,al
  4b0c61:	je     0x4b0c7e
  4b0c63:	mov    rax,QWORD PTR [rip+0x19dc556]        # 0x1e8d1c0 ; 0x1e8d1c0 GOT g_strTable => 0x49043e0
  4b0c6a:	lea    rax,[rax+0x34400]
  4b0c71:	mov    rdi,rax
  4b0c74:	mov    eax,0x0
  4b0c79:	call   0xf5ef64
  4b0c7e:	call   0xbabc2c
  4b0c83:	mov    rdi,rax
  4b0c86:	call   0xbabd3e
  4b0c8b:	call   0xd5f486
  4b0c90:	mov    rdi,rax
  4b0c93:	call   0xd5f528
  4b0c98:	mov    rax,QWORD PTR [rip+0x19dd719]        # 0x1e8e3b8 ; 0x1e8e3b8 GOT g_EventManager => 0x3d5c8e0
  4b0c9f:	mov    rdi,rax
  4b0ca2:	call   0xc40026
  4b0ca7:	lea    rdi,[rip+0xead128]        # 0x135ddd6 ; 0x135ddd6 'End of Init ,Game Started!'
  4b0cae:	mov    eax,0x0
  4b0cb3:	call   0xf5ef64
  4b0cb8:	mov    esi,0x0
  4b0cbd:	mov    rax,QWORD PTR [rip+0x19d89d4]        # 0x1e89698 ; 0x1e89698 GOT g_KSG_ExtPoint => 0x2f7dfa0
  4b0cc4:	mov    rdi,rax
  4b0cc7:	call   0x8dbce4
  4b0ccc:	mov    rax,QWORD PTR [rip+0x19dd7f5]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0cd3:	lea    rdi,[rax+0x1309e8]
  4b0cda:	call   0x976eb8
  4b0cdf:	call   0xab6458
  4b0ce4:	call   0xb2ec50
  4b0ce9:	mov    rax,QWORD PTR [rip+0x19dd7d8]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0cf0:	lea    rdi,[rax+0x1a2f38]
  4b0cf7:	call   0xb70302
  4b0cfc:	mov    esi,0x0
  4b0d01:	mov    rax,QWORD PTR [rip+0x19dd7c0]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0d08:	lea    rdi,[rax+0x130a28]
  4b0d0f:	call   0xc301e4
  4b0d14:	call   0xb76e24
  4b0d19:	mov    rdi,rax
  4b0d1c:	call   0xb76ec6
  4b0d21:	call   0xb82232
  4b0d26:	mov    rdi,rax
  4b0d29:	call   0xb82386
  4b0d2e:	call   0xb9f028
  4b0d33:	mov    rdi,rax
  4b0d36:	call   0xb9f308
  4b0d3b:	call   0x7e6cd4
  4b0d40:	mov    rdi,rax
  4b0d43:	call   0x7e6da4
  4b0d48:	call   0xbb209c
  4b0d4d:	mov    rdi,rax
  4b0d50:	call   0xbb217c
  4b0d55:	call   0xbb8782
  4b0d5a:	mov    rdi,rax
  4b0d5d:	call   0xbb8824
  4b0d62:	call   0x4bb167
  4b0d67:	mov    rax,QWORD PTR [rip+0x19dc13a]        # 0x1e8cea8 ; 0x1e8cea8 GOT g_EnergySystem => 0x3e1fa40
  4b0d6e:	mov    rdi,rax
  4b0d71:	call   0xc71150
  4b0d76:	call   0xd030c4
  4b0d7b:	mov    rdi,rax
  4b0d7e:	call   0xd03166
  4b0d83:	call   0xd1b050
  4b0d88:	mov    rdi,rax
  4b0d8b:	call   0xd1b0f2
  4b0d90:	call   0xd221f8
  4b0d95:	mov    rdi,rax
  4b0d98:	call   0xd2229a
  4b0d9d:	call   0xd136c8
  4b0da2:	mov    rdi,rax
  4b0da5:	call   0xd1376a
  4b0daa:	call   0xc7fc4e
  4b0daf:	mov    rdi,rax
  4b0db2:	call   0xc7f382
  4b0db7:	call   0xc8d948
  4b0dbc:	mov    rdi,rax
  4b0dbf:	call   0xc8d9ea
  4b0dc4:	call   0xcf19bc
  4b0dc9:	mov    rdi,rax
  4b0dcc:	call   0xcf1a5e
  4b0dd1:	call   0x4ba3d4
  4b0dd6:	mov    rdi,rax
  4b0dd9:	call   0xc9e434
  4b0dde:	call   0xd2efb2
  4b0de3:	mov    rdi,rax
  4b0de6:	call   0xd30258
  4b0deb:	mov    edx,0x20
  4b0df0:	mov    esi,0x0
  4b0df5:	mov    rax,QWORD PTR [rip+0x19dd6cc]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  4b0dfc:	lea    rdi,[rax+0x1a2fe9]
  4b0e03:	call   0x44b268 ; 0x44b268 memset@plt
  4b0e08:	call   0xcf7d2a
  4b0e0d:	mov    rdi,rax
  4b0e10:	call   0xcf7dcc
  4b0e15:	call   0x4bb1db
  4b0e1a:	mov    rdi,rax
  4b0e1d:	call   0xd8e9fa
  4b0e22:	call   0xd6d65a
  4b0e27:	lea    rcx,[rip+0xeacfc3]        # 0x135ddf1 ; 0x135ddf1 'event_server_start'
  4b0e2e:	lea    rdx,[rip+0xeacfcf]        # 0x135de04
  4b0e35:	mov    esi,0x0
  4b0e3a:	mov    rdi,rax
  4b0e3d:	mov    eax,0x0
  4b0e42:	call   0xd6d774
  4b0e47:	mov    rax,QWORD PTR [rip+0x19da83a]        # 0x1e8b688 ; 0x1e8b688 GOT tMisEventType => 0x1e98480
  4b0e4e:	mov    rbx,QWORD PTR [rax+0x28]
  4b0e52:	call   0xd78b34
  4b0e57:	lea    r8,[rip+0xeac91b]        # 0x135d779
  4b0e5e:	mov    ecx,0x0
  4b0e63:	mov    rdx,rbx
  4b0e66:	mov    esi,0x0
  4b0e6b:	mov    rdi,rax
  4b0e6e:	mov    eax,0x0
  4b0e73:	call   0xd79f30
  4b0e78:	call   0x4ba489
  4b0e7d:	mov    rdi,rax
  4b0e80:	call   0xd96e6e
  4b0e85:	call   0x4ba494
  4b0e8a:	mov    rdi,rax
  4b0e8d:	call   0xda60aa
  4b0e92:	call   0x4bb24f
  4b0e97:	mov    rdi,rax
  4b0e9a:	call   0xdd67b2
  4b0e9f:	call   0x4bb2c3
  4b0ea4:	mov    rdi,rax
  4b0ea7:	call   0xde07ca
  4b0eac:	call   0x4bb337
  4b0eb1:	mov    rdi,rax
  4b0eb4:	call   0xdbf3b4
  4b0eb9:	mov    ebx,0x1
  4b0ebe:	jmp    0x4b0edf
  4b0ec0:	mov    ebx,edx
  4b0ec2:	mov    r12,rax
  4b0ec5:	lea    rax,[rbp-0x40]
  4b0ec9:	mov    rdi,rax
  4b0ecc:	call   0x45b8e8
  4b0ed1:	mov    rax,r12
  4b0ed4:	movsxd rdx,ebx
  4b0ed7:	mov    rdi,rax
  4b0eda:	call   0x44b828 ; 0x44b828 _Unwind_Resume@plt
  4b0edf:	lea    rax,[rbp-0x40]
  4b0ee3:	mov    rdi,rax
  4b0ee6:	call   0x45b8e8
  4b0eeb:	mov    eax,ebx
  4b0eed:	add    rsp,0xc8
  4b0ef4:	pop    rbx
  4b0ef5:	pop    r12
  4b0ef7:	pop    r13
  4b0ef9:	leave
  4b0efa:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4b3d02.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004b3d02 <.data+0xb3d02>:
  4b3d02:	push   rbp
  4b3d03:	mov    rbp,rsp
  4b3d06:	call   0x4ba3c7
  4b3d0b:	mov    rdi,rax
  4b3d0e:	call   0x9e67e6
  4b3d13:	call   0x4affe1
  4b3d18:	leave
  4b3d19:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4b9eca.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004b9eca <.data+0xb9eca>:
  4b9eca:	push   rbp
  4b9ecb:	mov    rbp,rsp
  4b9ece:	mov    QWORD PTR [rbp-0x8],rdi
  4b9ed2:	mov    rax,QWORD PTR [rbp-0x8]
  4b9ed6:	mov    eax,DWORD PTR [rax+0x8]
  4b9ed9:	leave
  4b9eda:	ret
  4b9edb:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4bab58.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004bab58 <.data+0xbab58>:
  4bab58:	push   rbp
  4bab59:	mov    rbp,rsp
  4bab5c:	mov    QWORD PTR [rbp-0x8],rdi
  4bab60:	mov    rax,QWORD PTR [rbp-0x8]
  4bab64:	mov    QWORD PTR [rax],0x0
  4bab6b:	mov    rax,QWORD PTR [rbp-0x8]
  4bab6f:	mov    DWORD PTR [rax+0x8],0x0
  4bab76:	mov    rax,QWORD PTR [rbp-0x8]
  4bab7a:	mov    DWORD PTR [rax+0xc],0x0
  4bab81:	mov    rax,QWORD PTR [rbp-0x8]
  4bab85:	mov    DWORD PTR [rax+0x10],0x0
  4bab8c:	mov    rax,QWORD PTR [rbp-0x8]
  4bab90:	mov    DWORD PTR [rax+0x14],0x0
  4bab97:	mov    rax,QWORD PTR [rbp-0x8]
  4bab9b:	mov    QWORD PTR [rax+0x18],0x0
  4baba3:	mov    rax,QWORD PTR [rbp-0x8]
  4baba7:	mov    DWORD PTR [rax+0x20],0x0
  4babae:	leave
  4babaf:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4babb0.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004babb0 <.data+0xbabb0>:
  4babb0:	push   rbp
  4babb1:	mov    rbp,rsp
  4babb4:	sub    rsp,0x10
  4babb8:	mov    QWORD PTR [rbp-0x8],rdi
  4babbc:	mov    DWORD PTR [rbp-0xc],esi
  4babbf:	mov    DWORD PTR [rbp-0x10],edx
  4babc2:	mov    rax,QWORD PTR [rbp-0x8]
  4babc6:	mov    rdi,rax
  4babc9:	call   0x4bba96
  4babce:	mov    rax,QWORD PTR [rbp-0x8]
  4babd2:	mov    edx,DWORD PTR [rbp-0xc]
  4babd5:	mov    DWORD PTR [rax+0x8],edx
  4babd8:	mov    rax,QWORD PTR [rbp-0x8]
  4babdc:	mov    edx,DWORD PTR [rbp-0x10]
  4babdf:	mov    DWORD PTR [rax+0xc],edx
  4babe2:	mov    eax,DWORD PTR [rbp-0xc]
  4babe5:	mov    edx,eax
  4babe7:	sar    edx,0x1f
  4babea:	idiv   DWORD PTR [rbp-0x10]
  4babed:	mov    edx,eax
  4babef:	mov    rax,QWORD PTR [rbp-0x8]
  4babf3:	mov    DWORD PTR [rax+0x10],edx
  4babf6:	mov    rax,QWORD PTR [rbp-0x8]
  4babfa:	mov    rdi,rax
  4babfd:	call   0x4bbe18
  4bac02:	test   eax,eax
  4bac04:	je     0x4bac32
  4bac06:	mov    rax,QWORD PTR [rbp-0x8]
  4bac0a:	mov    rdi,rax
  4bac0d:	call   0x4bbd36
  4bac12:	test   eax,eax
  4bac14:	je     0x4bac32
  4bac16:	mov    rax,QWORD PTR [rbp-0x8]
  4bac1a:	mov    esi,0x0
  4bac1f:	mov    rdi,rax
  4bac22:	call   0x4bbbaa
  4bac27:	test   eax,eax
  4bac29:	je     0x4bac32
  4bac2b:	mov    eax,0x1
  4bac30:	jmp    0x4bac37
  4bac32:	mov    eax,0x0
  4bac37:	test   al,al
  4bac39:	je     0x4bac42
  4bac3b:	mov    eax,0x1
  4bac40:	jmp    0x4bac53
  4bac42:	mov    rax,QWORD PTR [rbp-0x8]
  4bac46:	mov    rdi,rax
  4bac49:	call   0x4bba96
  4bac4e:	mov    eax,0x0
  4bac53:	leave
  4bac54:	ret
  4bac55:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4bac56.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004bac56 <.data+0xbac56>:
  4bac56:	push   rbp
  4bac57:	mov    rbp,rsp
  4bac5a:	mov    QWORD PTR [rbp-0x8],rdi
  4bac5e:	mov    rax,QWORD PTR [rbp-0x8]
  4bac62:	mov    QWORD PTR [rax],0x0
  4bac69:	mov    rax,QWORD PTR [rbp-0x8]
  4bac6d:	mov    DWORD PTR [rax+0x8],0x0
  4bac74:	mov    rax,QWORD PTR [rbp-0x8]
  4bac78:	mov    DWORD PTR [rax+0xc],0x0
  4bac7f:	mov    rax,QWORD PTR [rbp-0x8]
  4bac83:	mov    DWORD PTR [rax+0x10],0x0
  4bac8a:	mov    rax,QWORD PTR [rbp-0x8]
  4bac8e:	mov    DWORD PTR [rax+0x14],0x0
  4bac95:	mov    rax,QWORD PTR [rbp-0x8]
  4bac99:	mov    QWORD PTR [rax+0x18],0x0
  4baca1:	mov    rax,QWORD PTR [rbp-0x8]
  4baca5:	mov    DWORD PTR [rax+0x20],0x0
  4bacac:	leave
  4bacad:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4bacae.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004bacae <.data+0xbacae>:
  4bacae:	push   rbp
  4bacaf:	mov    rbp,rsp
  4bacb2:	sub    rsp,0x10
  4bacb6:	mov    QWORD PTR [rbp-0x8],rdi
  4bacba:	mov    DWORD PTR [rbp-0xc],esi
  4bacbd:	mov    DWORD PTR [rbp-0x10],edx
  4bacc0:	mov    rax,QWORD PTR [rbp-0x8]
  4bacc4:	mov    rdi,rax
  4bacc7:	call   0x4bbe82
  4baccc:	mov    rax,QWORD PTR [rbp-0x8]
  4bacd0:	mov    edx,DWORD PTR [rbp-0xc]
  4bacd3:	mov    DWORD PTR [rax+0x8],edx
  4bacd6:	mov    rax,QWORD PTR [rbp-0x8]
  4bacda:	mov    edx,DWORD PTR [rbp-0x10]
  4bacdd:	mov    DWORD PTR [rax+0xc],edx
  4bace0:	mov    eax,DWORD PTR [rbp-0xc]
  4bace3:	mov    edx,eax
  4bace5:	sar    edx,0x1f
  4bace8:	idiv   DWORD PTR [rbp-0x10]
  4baceb:	mov    edx,eax
  4baced:	mov    rax,QWORD PTR [rbp-0x8]
  4bacf1:	mov    DWORD PTR [rax+0x10],edx
  4bacf4:	mov    rax,QWORD PTR [rbp-0x8]
  4bacf8:	mov    rdi,rax
  4bacfb:	call   0x4bc25e
  4bad00:	test   eax,eax
  4bad02:	je     0x4bad30
  4bad04:	mov    rax,QWORD PTR [rbp-0x8]
  4bad08:	mov    rdi,rax
  4bad0b:	call   0x4bc17c
  4bad10:	test   eax,eax
  4bad12:	je     0x4bad30
  4bad14:	mov    rax,QWORD PTR [rbp-0x8]
  4bad18:	mov    esi,0x0
  4bad1d:	mov    rdi,rax
  4bad20:	call   0x4bbff2
  4bad25:	test   eax,eax
  4bad27:	je     0x4bad30
  4bad29:	mov    eax,0x1
  4bad2e:	jmp    0x4bad35
  4bad30:	mov    eax,0x0
  4bad35:	test   al,al
  4bad37:	je     0x4bad40
  4bad39:	mov    eax,0x1
  4bad3e:	jmp    0x4bad51
  4bad40:	mov    rax,QWORD PTR [rbp-0x8]
  4bad44:	mov    rdi,rax
  4bad47:	call   0x4bbe82
  4bad4c:	mov    eax,0x0
  4bad51:	leave
  4bad52:	ret
  4bad53:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4bad54.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004bad54 <.data+0xbad54>:
  4bad54:	push   rbp
  4bad55:	mov    rbp,rsp
  4bad58:	mov    QWORD PTR [rbp-0x8],rdi
  4bad5c:	mov    rax,QWORD PTR [rbp-0x8]
  4bad60:	mov    QWORD PTR [rax],0x0
  4bad67:	mov    rax,QWORD PTR [rbp-0x8]
  4bad6b:	mov    DWORD PTR [rax+0x8],0x0
  4bad72:	mov    rax,QWORD PTR [rbp-0x8]
  4bad76:	mov    DWORD PTR [rax+0xc],0x0
  4bad7d:	mov    rax,QWORD PTR [rbp-0x8]
  4bad81:	mov    DWORD PTR [rax+0x10],0x0
  4bad88:	mov    rax,QWORD PTR [rbp-0x8]
  4bad8c:	mov    DWORD PTR [rax+0x14],0x0
  4bad93:	mov    rax,QWORD PTR [rbp-0x8]
  4bad97:	mov    QWORD PTR [rax+0x18],0x0
  4bad9f:	mov    rax,QWORD PTR [rbp-0x8]
  4bada3:	mov    DWORD PTR [rax+0x20],0x0
  4badaa:	leave
  4badab:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4badac.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004badac <.data+0xbadac>:
  4badac:	push   rbp
  4badad:	mov    rbp,rsp
  4badb0:	sub    rsp,0x10
  4badb4:	mov    QWORD PTR [rbp-0x8],rdi
  4badb8:	mov    DWORD PTR [rbp-0xc],esi
  4badbb:	mov    DWORD PTR [rbp-0x10],edx
  4badbe:	mov    rax,QWORD PTR [rbp-0x8]
  4badc2:	mov    rdi,rax
  4badc5:	call   0x4bc2c8
  4badca:	mov    rax,QWORD PTR [rbp-0x8]
  4badce:	mov    edx,DWORD PTR [rbp-0xc]
  4badd1:	mov    DWORD PTR [rax+0x8],edx
  4badd4:	mov    rax,QWORD PTR [rbp-0x8]
  4badd8:	mov    edx,DWORD PTR [rbp-0x10]
  4baddb:	mov    DWORD PTR [rax+0xc],edx
  4badde:	mov    eax,DWORD PTR [rbp-0xc]
  4bade1:	mov    edx,eax
  4bade3:	sar    edx,0x1f
  4bade6:	idiv   DWORD PTR [rbp-0x10]
  4bade9:	mov    edx,eax
  4badeb:	mov    rax,QWORD PTR [rbp-0x8]
  4badef:	mov    DWORD PTR [rax+0x10],edx
  4badf2:	mov    rax,QWORD PTR [rbp-0x8]
  4badf6:	mov    rdi,rax
  4badf9:	call   0x4bc64a
  4badfe:	test   eax,eax
  4bae00:	je     0x4bae2e
  4bae02:	mov    rax,QWORD PTR [rbp-0x8]
  4bae06:	mov    rdi,rax
  4bae09:	call   0x4bc568
  4bae0e:	test   eax,eax
  4bae10:	je     0x4bae2e
  4bae12:	mov    rax,QWORD PTR [rbp-0x8]
  4bae16:	mov    esi,0x0
  4bae1b:	mov    rdi,rax
  4bae1e:	call   0x4bc3dc
  4bae23:	test   eax,eax
  4bae25:	je     0x4bae2e
  4bae27:	mov    eax,0x1
  4bae2c:	jmp    0x4bae33
  4bae2e:	mov    eax,0x0
  4bae33:	test   al,al
  4bae35:	je     0x4bae3e
  4bae37:	mov    eax,0x1
  4bae3c:	jmp    0x4bae4f
  4bae3e:	mov    rax,QWORD PTR [rbp-0x8]
  4bae42:	mov    rdi,rax
  4bae45:	call   0x4bc2c8
  4bae4a:	mov    eax,0x0
  4bae4f:	leave
  4bae50:	ret
  4bae51:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4bae52.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004bae52 <.data+0xbae52>:
  4bae52:	push   rbp
  4bae53:	mov    rbp,rsp
  4bae56:	mov    QWORD PTR [rbp-0x8],rdi
  4bae5a:	mov    rax,QWORD PTR [rbp-0x8]
  4bae5e:	mov    QWORD PTR [rax],0x0
  4bae65:	mov    rax,QWORD PTR [rbp-0x8]
  4bae69:	mov    DWORD PTR [rax+0x8],0x0
  4bae70:	mov    rax,QWORD PTR [rbp-0x8]
  4bae74:	mov    DWORD PTR [rax+0xc],0x0
  4bae7b:	mov    rax,QWORD PTR [rbp-0x8]
  4bae7f:	mov    DWORD PTR [rax+0x10],0x0
  4bae86:	mov    rax,QWORD PTR [rbp-0x8]
  4bae8a:	mov    DWORD PTR [rax+0x14],0x0
  4bae91:	mov    rax,QWORD PTR [rbp-0x8]
  4bae95:	mov    QWORD PTR [rax+0x18],0x0
  4bae9d:	mov    rax,QWORD PTR [rbp-0x8]
  4baea1:	mov    DWORD PTR [rax+0x20],0x0
  4baea8:	leave
  4baea9:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4baeaa.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004baeaa <.data+0xbaeaa>:
  4baeaa:	push   rbp
  4baeab:	mov    rbp,rsp
  4baeae:	sub    rsp,0x10
  4baeb2:	mov    QWORD PTR [rbp-0x8],rdi
  4baeb6:	mov    DWORD PTR [rbp-0xc],esi
  4baeb9:	mov    DWORD PTR [rbp-0x10],edx
  4baebc:	mov    rax,QWORD PTR [rbp-0x8]
  4baec0:	mov    rdi,rax
  4baec3:	call   0x4bc6b4
  4baec8:	mov    rax,QWORD PTR [rbp-0x8]
  4baecc:	mov    edx,DWORD PTR [rbp-0xc]
  4baecf:	mov    DWORD PTR [rax+0x8],edx
  4baed2:	mov    rax,QWORD PTR [rbp-0x8]
  4baed6:	mov    edx,DWORD PTR [rbp-0x10]
  4baed9:	mov    DWORD PTR [rax+0xc],edx
  4baedc:	mov    eax,DWORD PTR [rbp-0xc]
  4baedf:	mov    edx,eax
  4baee1:	sar    edx,0x1f
  4baee4:	idiv   DWORD PTR [rbp-0x10]
  4baee7:	mov    edx,eax
  4baee9:	mov    rax,QWORD PTR [rbp-0x8]
  4baeed:	mov    DWORD PTR [rax+0x10],edx
  4baef0:	mov    rax,QWORD PTR [rbp-0x8]
  4baef4:	mov    rdi,rax
  4baef7:	call   0x4bca36
  4baefc:	test   eax,eax
  4baefe:	je     0x4baf2c
  4baf00:	mov    rax,QWORD PTR [rbp-0x8]
  4baf04:	mov    rdi,rax
  4baf07:	call   0x4bc954
  4baf0c:	test   eax,eax
  4baf0e:	je     0x4baf2c
  4baf10:	mov    rax,QWORD PTR [rbp-0x8]
  4baf14:	mov    esi,0x0
  4baf19:	mov    rdi,rax
  4baf1c:	call   0x4bc7c8
  4baf21:	test   eax,eax
  4baf23:	je     0x4baf2c
  4baf25:	mov    eax,0x1
  4baf2a:	jmp    0x4baf31
  4baf2c:	mov    eax,0x0
  4baf31:	test   al,al
  4baf33:	je     0x4baf3c
  4baf35:	mov    eax,0x1
  4baf3a:	jmp    0x4baf4d
  4baf3c:	mov    rax,QWORD PTR [rbp-0x8]
  4baf40:	mov    rdi,rax
  4baf43:	call   0x4bc6b4
  4baf48:	mov    eax,0x0
  4baf4d:	leave
  4baf4e:	ret
  4baf4f:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4bb42e.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004bb42e <.data+0xbb42e>:
  4bb42e:	push   rbp
  4bb42f:	mov    rbp,rsp
  4bb432:	mov    QWORD PTR [rbp-0x8],rdi
  4bb436:	mov    DWORD PTR [rbp-0xc],esi
  4bb439:	cmp    DWORD PTR [rbp-0xc],0x0
  4bb43d:	js     0x4bb464
  4bb43f:	mov    rax,QWORD PTR [rbp-0x8]
  4bb443:	mov    eax,DWORD PTR [rax+0x8]
  4bb446:	cmp    eax,DWORD PTR [rbp-0xc]
  4bb449:	jle    0x4bb464
  4bb44b:	mov    rax,QWORD PTR [rbp-0x8]
  4bb44f:	mov    rax,QWORD PTR [rax]
  4bb452:	mov    edx,DWORD PTR [rbp-0xc]
  4bb455:	movsxd rdx,edx
  4bb458:	shl    rdx,0x3
  4bb45c:	add    rax,rdx
  4bb45f:	mov    rax,QWORD PTR [rax]
  4bb462:	jmp    0x4bb469
  4bb464:	mov    eax,0x0
  4bb469:	leave
  4bb46a:	ret
  4bb46b:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4bbbaa.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004bbbaa <.data+0xbbbaa>:
  4bbbaa:	push   rbp
  4bbbab:	mov    rbp,rsp
  4bbbae:	push   r15
  4bbbb0:	push   r14
  4bbbb2:	push   r13
  4bbbb4:	push   r12
  4bbbb6:	push   rbx
  4bbbb7:	sub    rsp,0x48
  4bbbbb:	mov    QWORD PTR [rbp-0x58],rdi
  4bbbbf:	mov    DWORD PTR [rbp-0x5c],esi
  4bbbc2:	mov    rax,QWORD PTR [rbp-0x58]
  4bbbc6:	mov    eax,DWORD PTR [rax+0xc]
  4bbbc9:	imul   eax,DWORD PTR [rbp-0x5c]
  4bbbcd:	add    eax,0x1
  4bbbd0:	mov    DWORD PTR [rbp-0x4c],eax
  4bbbd3:	mov    rax,QWORD PTR [rbp-0x58]
  4bbbd7:	mov    rax,QWORD PTR [rax]
  4bbbda:	mov    edx,DWORD PTR [rbp-0x4c]
  4bbbdd:	movsxd rdx,edx
  4bbbe0:	shl    rdx,0x3
  4bbbe4:	add    rax,rdx
  4bbbe7:	mov    rax,QWORD PTR [rax]
  4bbbea:	test   rax,rax
  4bbbed:	jne    0x4bbd22
  4bbbf3:	mov    rax,QWORD PTR [rbp-0x58]
  4bbbf7:	mov    eax,DWORD PTR [rax+0xc]
  4bbbfa:	sub    eax,0x1
  4bbbfd:	movsxd rbx,eax
  4bbc00:	imul   rax,rbx,0x125d2
  4bbc07:	add    rax,0x1
  4bbc0b:	shl    rax,0x3
  4bbc0f:	mov    rdi,rax
  4bbc12:	call   0x1355000 ; 0x1355000 operator new(unsigned long)
  4bbc17:	mov    r12,rax
  4bbc1a:	mov    rax,r12
  4bbc1d:	mov    QWORD PTR [rax],rbx
  4bbc20:	mov    rax,r12
  4bbc23:	lea    r13,[rax+0x8]
  4bbc27:	mov    r15,r13
  4bbc2a:	lea    rax,[rbx-0x1]
  4bbc2e:	mov    r14,rax
  4bbc31:	jmp    0x4bbc46
  4bbc33:	mov    rdi,r15
  4bbc36:	call   0x4d9010
  4bbc3b:	add    r15,0x92e90
  4bbc42:	sub    r14,0x1
  4bbc46:	cmp    r14,0xffffffffffffffff
  4bbc4a:	setne  al
  4bbc4d:	test   al,al
  4bbc4f:	jne    0x4bbc33
  4bbc51:	jmp    0x4bbcaa
  4bbc53:	mov    r15d,edx
  4bbc56:	mov    QWORD PTR [rbp-0x68],rax
  4bbc5a:	test   r13,r13
  4bbc5d:	je     0x4bbc88
  4bbc5f:	lea    rax,[rbx-0x1]
  4bbc63:	sub    rax,r14
  4bbc66:	imul   rax,rax,0x92e90
  4bbc6d:	lea    rbx,[r13+rax*1+0x0]
  4bbc72:	cmp    rbx,r13
  4bbc75:	je     0x4bbc88
  4bbc77:	sub    rbx,0x92e90
  4bbc7e:	mov    rdi,rbx
  4bbc81:	call   0x4da29c
  4bbc86:	jmp    0x4bbc72
  4bbc88:	mov    rax,QWORD PTR [rbp-0x68]
  4bbc8c:	movsxd rdx,r15d
  4bbc8f:	mov    ebx,edx
  4bbc91:	mov    r13,rax
  4bbc94:	mov    rdi,r12
  4bbc97:	call   0x13543c0 ; 0x13543c0 free
  4bbc9c:	mov    rax,r13
  4bbc9f:	movsxd rdx,ebx
  4bbca2:	mov    rdi,rax
  4bbca5:	call   0x44b828 ; 0x44b828 _Unwind_Resume@plt
  4bbcaa:	mov    rax,r12
  4bbcad:	add    rax,0x8
  4bbcb1:	mov    QWORD PTR [rbp-0x48],rax
  4bbcb5:	cmp    QWORD PTR [rbp-0x48],0x0
  4bbcba:	je     0x4bbd22
  4bbcbc:	mov    rax,QWORD PTR [rbp-0x58]
  4bbcc0:	mov    rax,QWORD PTR [rax]
  4bbcc3:	mov    edx,DWORD PTR [rbp-0x4c]
  4bbcc6:	movsxd rdx,edx
  4bbcc9:	shl    rdx,0x3
  4bbccd:	add    rax,rdx
  4bbcd0:	mov    QWORD PTR [rbp-0x40],rax
  4bbcd4:	mov    DWORD PTR [rbp-0x34],0x1
  4bbcdb:	jmp    0x4bbcf9
  4bbcdd:	mov    rax,QWORD PTR [rbp-0x40]
  4bbce1:	mov    rdx,QWORD PTR [rbp-0x48]
  4bbce5:	mov    QWORD PTR [rax],rdx
  4bbce8:	add    QWORD PTR [rbp-0x40],0x8
  4bbced:	add    QWORD PTR [rbp-0x48],0x92e90
  4bbcf5:	add    DWORD PTR [rbp-0x34],0x1
  4bbcf9:	mov    rax,QWORD PTR [rbp-0x58]
  4bbcfd:	mov    eax,DWORD PTR [rax+0xc]
  4bbd00:	cmp    eax,DWORD PTR [rbp-0x34]
  4bbd03:	setg   al
  4bbd06:	test   al,al
  4bbd08:	jne    0x4bbcdd
  4bbd0a:	mov    rax,QWORD PTR [rbp-0x58]
  4bbd0e:	mov    eax,DWORD PTR [rax+0x14]
  4bbd11:	lea    edx,[rax+0x1]
  4bbd14:	mov    rax,QWORD PTR [rbp-0x58]
  4bbd18:	mov    DWORD PTR [rax+0x14],edx
  4bbd1b:	mov    eax,0x1
  4bbd20:	jmp    0x4bbd27
  4bbd22:	mov    eax,0x0
  4bbd27:	add    rsp,0x48
  4bbd2b:	pop    rbx
  4bbd2c:	pop    r12
  4bbd2e:	pop    r13
  4bbd30:	pop    r14
  4bbd32:	pop    r15
  4bbd34:	leave
  4bbd35:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4bbff2.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004bbff2 <.data+0xbbff2>:
  4bbff2:	push   rbp
  4bbff3:	mov    rbp,rsp
  4bbff6:	push   r15
  4bbff8:	push   r14
  4bbffa:	push   r13
  4bbffc:	push   r12
  4bbffe:	push   rbx
  4bbfff:	sub    rsp,0x48
  4bc003:	mov    QWORD PTR [rbp-0x58],rdi
  4bc007:	mov    DWORD PTR [rbp-0x5c],esi
  4bc00a:	mov    rax,QWORD PTR [rbp-0x58]
  4bc00e:	mov    eax,DWORD PTR [rax+0xc]
  4bc011:	imul   eax,DWORD PTR [rbp-0x5c]
  4bc015:	add    eax,0x1
  4bc018:	mov    DWORD PTR [rbp-0x4c],eax
  4bc01b:	mov    rax,QWORD PTR [rbp-0x58]
  4bc01f:	mov    rax,QWORD PTR [rax]
  4bc022:	mov    edx,DWORD PTR [rbp-0x4c]
  4bc025:	movsxd rdx,edx
  4bc028:	shl    rdx,0x3
  4bc02c:	add    rax,rdx
  4bc02f:	mov    rax,QWORD PTR [rax]
  4bc032:	test   rax,rax
  4bc035:	jne    0x4bc167
  4bc03b:	mov    rax,QWORD PTR [rbp-0x58]
  4bc03f:	mov    eax,DWORD PTR [rax+0xc]
  4bc042:	sub    eax,0x1
  4bc045:	movsxd rbx,eax
  4bc048:	imul   rax,rbx,0x56
  4bc04c:	add    rax,0x1
  4bc050:	shl    rax,0x3
  4bc054:	mov    rdi,rax
  4bc057:	call   0x1355000 ; 0x1355000 operator new(unsigned long)
  4bc05c:	mov    r12,rax
  4bc05f:	mov    rax,r12
  4bc062:	mov    QWORD PTR [rax],rbx
  4bc065:	mov    rax,r12
  4bc068:	lea    r13,[rax+0x8]
  4bc06c:	mov    r15,r13
  4bc06f:	lea    rax,[rbx-0x1]
  4bc073:	mov    r14,rax
  4bc076:	jmp    0x4bc08b
  4bc078:	mov    rdi,r15
  4bc07b:	call   0x54b218
  4bc080:	add    r15,0x2b0
  4bc087:	sub    r14,0x1
  4bc08b:	cmp    r14,0xffffffffffffffff
  4bc08f:	setne  al
  4bc092:	test   al,al
  4bc094:	jne    0x4bc078
  4bc096:	jmp    0x4bc0ef
  4bc098:	mov    r15d,edx
  4bc09b:	mov    QWORD PTR [rbp-0x68],rax
  4bc09f:	test   r13,r13
  4bc0a2:	je     0x4bc0cd
  4bc0a4:	lea    rax,[rbx-0x1]
  4bc0a8:	sub    rax,r14
  4bc0ab:	imul   rax,rax,0x2b0
  4bc0b2:	lea    rbx,[r13+rax*1+0x0]
  4bc0b7:	cmp    rbx,r13
  4bc0ba:	je     0x4bc0cd
  4bc0bc:	sub    rbx,0x2b0
  4bc0c3:	mov    rdi,rbx
  4bc0c6:	call   0x4bbfc6
  4bc0cb:	jmp    0x4bc0b7
  4bc0cd:	mov    rax,QWORD PTR [rbp-0x68]
  4bc0d1:	movsxd rdx,r15d
  4bc0d4:	mov    ebx,edx
  4bc0d6:	mov    r13,rax
  4bc0d9:	mov    rdi,r12
  4bc0dc:	call   0x13543c0 ; 0x13543c0 free
  4bc0e1:	mov    rax,r13
  4bc0e4:	movsxd rdx,ebx
  4bc0e7:	mov    rdi,rax
  4bc0ea:	call   0x44b828 ; 0x44b828 _Unwind_Resume@plt
  4bc0ef:	mov    rax,r12
  4bc0f2:	add    rax,0x8
  4bc0f6:	mov    QWORD PTR [rbp-0x48],rax
  4bc0fa:	cmp    QWORD PTR [rbp-0x48],0x0
  4bc0ff:	je     0x4bc167
  4bc101:	mov    rax,QWORD PTR [rbp-0x58]
  4bc105:	mov    rax,QWORD PTR [rax]
  4bc108:	mov    edx,DWORD PTR [rbp-0x4c]
  4bc10b:	movsxd rdx,edx
  4bc10e:	shl    rdx,0x3
  4bc112:	add    rax,rdx
  4bc115:	mov    QWORD PTR [rbp-0x40],rax
  4bc119:	mov    DWORD PTR [rbp-0x34],0x1
  4bc120:	jmp    0x4bc13e
  4bc122:	mov    rax,QWORD PTR [rbp-0x40]
  4bc126:	mov    rdx,QWORD PTR [rbp-0x48]
  4bc12a:	mov    QWORD PTR [rax],rdx
  4bc12d:	add    QWORD PTR [rbp-0x40],0x8
  4bc132:	add    QWORD PTR [rbp-0x48],0x2b0
  4bc13a:	add    DWORD PTR [rbp-0x34],0x1
  4bc13e:	mov    rax,QWORD PTR [rbp-0x58]
  4bc142:	mov    eax,DWORD PTR [rax+0xc]
  4bc145:	cmp    eax,DWORD PTR [rbp-0x34]
  4bc148:	setg   al
  4bc14b:	test   al,al
  4bc14d:	jne    0x4bc122
  4bc14f:	mov    rax,QWORD PTR [rbp-0x58]
  4bc153:	mov    eax,DWORD PTR [rax+0x14]
  4bc156:	lea    edx,[rax+0x1]
  4bc159:	mov    rax,QWORD PTR [rbp-0x58]
  4bc15d:	mov    DWORD PTR [rax+0x14],edx
  4bc160:	mov    eax,0x1
  4bc165:	jmp    0x4bc16c
  4bc167:	mov    eax,0x0
  4bc16c:	add    rsp,0x48
  4bc170:	pop    rbx
  4bc171:	pop    r12
  4bc173:	pop    r13
  4bc175:	pop    r14
  4bc177:	pop    r15
  4bc179:	leave
  4bc17a:	ret
  4bc17b:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4bc3dc.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004bc3dc <.data+0xbc3dc>:
  4bc3dc:	push   rbp
  4bc3dd:	mov    rbp,rsp
  4bc3e0:	push   r15
  4bc3e2:	push   r14
  4bc3e4:	push   r13
  4bc3e6:	push   r12
  4bc3e8:	push   rbx
  4bc3e9:	sub    rsp,0x48
  4bc3ed:	mov    QWORD PTR [rbp-0x58],rdi
  4bc3f1:	mov    DWORD PTR [rbp-0x5c],esi
  4bc3f4:	mov    rax,QWORD PTR [rbp-0x58]
  4bc3f8:	mov    eax,DWORD PTR [rax+0xc]
  4bc3fb:	imul   eax,DWORD PTR [rbp-0x5c]
  4bc3ff:	add    eax,0x1
  4bc402:	mov    DWORD PTR [rbp-0x4c],eax
  4bc405:	mov    rax,QWORD PTR [rbp-0x58]
  4bc409:	mov    rax,QWORD PTR [rax]
  4bc40c:	mov    edx,DWORD PTR [rbp-0x4c]
  4bc40f:	movsxd rdx,edx
  4bc412:	shl    rdx,0x3
  4bc416:	add    rax,rdx
  4bc419:	mov    rax,QWORD PTR [rax]
  4bc41c:	test   rax,rax
  4bc41f:	jne    0x4bc554
  4bc425:	mov    rax,QWORD PTR [rbp-0x58]
  4bc429:	mov    eax,DWORD PTR [rax+0xc]
  4bc42c:	sub    eax,0x1
  4bc42f:	movsxd rbx,eax
  4bc432:	imul   rax,rbx,0xdd
  4bc439:	add    rax,0x1
  4bc43d:	shl    rax,0x3
  4bc441:	mov    rdi,rax
  4bc444:	call   0x1355000 ; 0x1355000 operator new(unsigned long)
  4bc449:	mov    r12,rax
  4bc44c:	mov    rax,r12
  4bc44f:	mov    QWORD PTR [rax],rbx
  4bc452:	mov    rax,r12
  4bc455:	lea    r13,[rax+0x8]
  4bc459:	mov    r15,r13
  4bc45c:	lea    rax,[rbx-0x1]
  4bc460:	mov    r14,rax
  4bc463:	jmp    0x4bc478
  4bc465:	mov    rdi,r15
  4bc468:	call   0x74ab04
  4bc46d:	add    r15,0x6e8
  4bc474:	sub    r14,0x1
  4bc478:	cmp    r14,0xffffffffffffffff
  4bc47c:	setne  al
  4bc47f:	test   al,al
  4bc481:	jne    0x4bc465
  4bc483:	jmp    0x4bc4dc
  4bc485:	mov    r15d,edx
  4bc488:	mov    QWORD PTR [rbp-0x68],rax
  4bc48c:	test   r13,r13
  4bc48f:	je     0x4bc4ba
  4bc491:	lea    rax,[rbx-0x1]
  4bc495:	sub    rax,r14
  4bc498:	imul   rax,rax,0x6e8
  4bc49f:	lea    rbx,[r13+rax*1+0x0]
  4bc4a4:	cmp    rbx,r13
  4bc4a7:	je     0x4bc4ba
  4bc4a9:	sub    rbx,0x6e8
  4bc4b0:	mov    rdi,rbx
  4bc4b3:	call   0x74ace6
  4bc4b8:	jmp    0x4bc4a4
  4bc4ba:	mov    rax,QWORD PTR [rbp-0x68]
  4bc4be:	movsxd rdx,r15d
  4bc4c1:	mov    ebx,edx
  4bc4c3:	mov    r13,rax
  4bc4c6:	mov    rdi,r12
  4bc4c9:	call   0x13543c0 ; 0x13543c0 free
  4bc4ce:	mov    rax,r13
  4bc4d1:	movsxd rdx,ebx
  4bc4d4:	mov    rdi,rax
  4bc4d7:	call   0x44b828 ; 0x44b828 _Unwind_Resume@plt
  4bc4dc:	mov    rax,r12
  4bc4df:	add    rax,0x8
  4bc4e3:	mov    QWORD PTR [rbp-0x48],rax
  4bc4e7:	cmp    QWORD PTR [rbp-0x48],0x0
  4bc4ec:	je     0x4bc554
  4bc4ee:	mov    rax,QWORD PTR [rbp-0x58]
  4bc4f2:	mov    rax,QWORD PTR [rax]
  4bc4f5:	mov    edx,DWORD PTR [rbp-0x4c]
  4bc4f8:	movsxd rdx,edx
  4bc4fb:	shl    rdx,0x3
  4bc4ff:	add    rax,rdx
  4bc502:	mov    QWORD PTR [rbp-0x40],rax
  4bc506:	mov    DWORD PTR [rbp-0x34],0x1
  4bc50d:	jmp    0x4bc52b
  4bc50f:	mov    rax,QWORD PTR [rbp-0x40]
  4bc513:	mov    rdx,QWORD PTR [rbp-0x48]
  4bc517:	mov    QWORD PTR [rax],rdx
  4bc51a:	add    QWORD PTR [rbp-0x40],0x8
  4bc51f:	add    QWORD PTR [rbp-0x48],0x6e8
  4bc527:	add    DWORD PTR [rbp-0x34],0x1
  4bc52b:	mov    rax,QWORD PTR [rbp-0x58]
  4bc52f:	mov    eax,DWORD PTR [rax+0xc]
  4bc532:	cmp    eax,DWORD PTR [rbp-0x34]
  4bc535:	setg   al
  4bc538:	test   al,al
  4bc53a:	jne    0x4bc50f
  4bc53c:	mov    rax,QWORD PTR [rbp-0x58]
  4bc540:	mov    eax,DWORD PTR [rax+0x14]
  4bc543:	lea    edx,[rax+0x1]
  4bc546:	mov    rax,QWORD PTR [rbp-0x58]
  4bc54a:	mov    DWORD PTR [rax+0x14],edx
  4bc54d:	mov    eax,0x1
  4bc552:	jmp    0x4bc559
  4bc554:	mov    eax,0x0
  4bc559:	add    rsp,0x48
  4bc55d:	pop    rbx
  4bc55e:	pop    r12
  4bc560:	pop    r13
  4bc562:	pop    r14
  4bc564:	pop    r15
  4bc566:	leave
  4bc567:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4bc7c8.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004bc7c8 <.data+0xbc7c8>:
  4bc7c8:	push   rbp
  4bc7c9:	mov    rbp,rsp
  4bc7cc:	push   r15
  4bc7ce:	push   r14
  4bc7d0:	push   r13
  4bc7d2:	push   r12
  4bc7d4:	push   rbx
  4bc7d5:	sub    rsp,0x48
  4bc7d9:	mov    QWORD PTR [rbp-0x58],rdi
  4bc7dd:	mov    DWORD PTR [rbp-0x5c],esi
  4bc7e0:	mov    rax,QWORD PTR [rbp-0x58]
  4bc7e4:	mov    eax,DWORD PTR [rax+0xc]
  4bc7e7:	imul   eax,DWORD PTR [rbp-0x5c]
  4bc7eb:	add    eax,0x1
  4bc7ee:	mov    DWORD PTR [rbp-0x4c],eax
  4bc7f1:	mov    rax,QWORD PTR [rbp-0x58]
  4bc7f5:	mov    rax,QWORD PTR [rax]
  4bc7f8:	mov    edx,DWORD PTR [rbp-0x4c]
  4bc7fb:	movsxd rdx,edx
  4bc7fe:	shl    rdx,0x3
  4bc802:	add    rax,rdx
  4bc805:	mov    rax,QWORD PTR [rax]
  4bc808:	test   rax,rax
  4bc80b:	jne    0x4bc940
  4bc811:	mov    rax,QWORD PTR [rbp-0x58]
  4bc815:	mov    eax,DWORD PTR [rax+0xc]
  4bc818:	sub    eax,0x1
  4bc81b:	movsxd rbx,eax
  4bc81e:	imul   rax,rbx,0x346
  4bc825:	add    rax,0x1
  4bc829:	shl    rax,0x3
  4bc82d:	mov    rdi,rax
  4bc830:	call   0x1355000 ; 0x1355000 operator new(unsigned long)
  4bc835:	mov    r12,rax
  4bc838:	mov    rax,r12
  4bc83b:	mov    QWORD PTR [rax],rbx
  4bc83e:	mov    rax,r12
  4bc841:	lea    r13,[rax+0x8]
  4bc845:	mov    r15,r13
  4bc848:	lea    rax,[rbx-0x1]
  4bc84c:	mov    r14,rax
  4bc84f:	jmp    0x4bc864
  4bc851:	mov    rdi,r15
  4bc854:	call   0x5a8f9c
  4bc859:	add    r15,0x1a30
  4bc860:	sub    r14,0x1
  4bc864:	cmp    r14,0xffffffffffffffff
  4bc868:	setne  al
  4bc86b:	test   al,al
  4bc86d:	jne    0x4bc851
  4bc86f:	jmp    0x4bc8c8
  4bc871:	mov    r15d,edx
  4bc874:	mov    QWORD PTR [rbp-0x68],rax
  4bc878:	test   r13,r13
  4bc87b:	je     0x4bc8a6
  4bc87d:	lea    rax,[rbx-0x1]
  4bc881:	sub    rax,r14
  4bc884:	imul   rax,rax,0x1a30
  4bc88b:	lea    rbx,[r13+rax*1+0x0]
  4bc890:	cmp    rbx,r13
  4bc893:	je     0x4bc8a6
  4bc895:	sub    rbx,0x1a30
  4bc89c:	mov    rdi,rbx
  4bc89f:	call   0x5a91fc
  4bc8a4:	jmp    0x4bc890
  4bc8a6:	mov    rax,QWORD PTR [rbp-0x68]
  4bc8aa:	movsxd rdx,r15d
  4bc8ad:	mov    ebx,edx
  4bc8af:	mov    r13,rax
  4bc8b2:	mov    rdi,r12
  4bc8b5:	call   0x13543c0 ; 0x13543c0 free
  4bc8ba:	mov    rax,r13
  4bc8bd:	movsxd rdx,ebx
  4bc8c0:	mov    rdi,rax
  4bc8c3:	call   0x44b828 ; 0x44b828 _Unwind_Resume@plt
  4bc8c8:	mov    rax,r12
  4bc8cb:	add    rax,0x8
  4bc8cf:	mov    QWORD PTR [rbp-0x48],rax
  4bc8d3:	cmp    QWORD PTR [rbp-0x48],0x0
  4bc8d8:	je     0x4bc940
  4bc8da:	mov    rax,QWORD PTR [rbp-0x58]
  4bc8de:	mov    rax,QWORD PTR [rax]
  4bc8e1:	mov    edx,DWORD PTR [rbp-0x4c]
  4bc8e4:	movsxd rdx,edx
  4bc8e7:	shl    rdx,0x3
  4bc8eb:	add    rax,rdx
  4bc8ee:	mov    QWORD PTR [rbp-0x40],rax
  4bc8f2:	mov    DWORD PTR [rbp-0x34],0x1
  4bc8f9:	jmp    0x4bc917
  4bc8fb:	mov    rax,QWORD PTR [rbp-0x40]
  4bc8ff:	mov    rdx,QWORD PTR [rbp-0x48]
  4bc903:	mov    QWORD PTR [rax],rdx
  4bc906:	add    QWORD PTR [rbp-0x40],0x8
  4bc90b:	add    QWORD PTR [rbp-0x48],0x1a30
  4bc913:	add    DWORD PTR [rbp-0x34],0x1
  4bc917:	mov    rax,QWORD PTR [rbp-0x58]
  4bc91b:	mov    eax,DWORD PTR [rax+0xc]
  4bc91e:	cmp    eax,DWORD PTR [rbp-0x34]
  4bc921:	setg   al
  4bc924:	test   al,al
  4bc926:	jne    0x4bc8fb
  4bc928:	mov    rax,QWORD PTR [rbp-0x58]
  4bc92c:	mov    eax,DWORD PTR [rax+0x14]
  4bc92f:	lea    edx,[rax+0x1]
  4bc932:	mov    rax,QWORD PTR [rbp-0x58]
  4bc936:	mov    DWORD PTR [rax+0x14],edx
  4bc939:	mov    eax,0x1
  4bc93e:	jmp    0x4bc945
  4bc940:	mov    eax,0x0
  4bc945:	add    rsp,0x48
  4bc949:	pop    rbx
  4bc94a:	pop    r12
  4bc94c:	pop    r13
  4bc94e:	pop    r14
  4bc950:	pop    r15
  4bc952:	leave
  4bc953:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4d4f3c.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004d4f3c <.data+0xd4f3c>:
  4d4f3c:	push   rbp
  4d4f3d:	mov    rbp,rsp
  4d4f40:	mov    QWORD PTR [rbp-0x8],rdi
  4d4f44:	mov    DWORD PTR [rbp-0xc],esi
  4d4f47:	cmp    DWORD PTR [rbp-0xc],0x0
  4d4f4b:	js     0x4d4f72
  4d4f4d:	mov    rax,QWORD PTR [rbp-0x8]
  4d4f51:	mov    eax,DWORD PTR [rax+0x8]
  4d4f54:	cmp    eax,DWORD PTR [rbp-0xc]
  4d4f57:	jle    0x4d4f72
  4d4f59:	mov    rax,QWORD PTR [rbp-0x8]
  4d4f5d:	mov    rax,QWORD PTR [rax]
  4d4f60:	mov    edx,DWORD PTR [rbp-0xc]
  4d4f63:	movsxd rdx,edx
  4d4f66:	shl    rdx,0x3
  4d4f6a:	add    rax,rdx
  4d4f6d:	mov    rax,QWORD PTR [rax]
  4d4f70:	jmp    0x4d4f77
  4d4f72:	mov    eax,0x0
  4d4f77:	leave
  4d4f78:	ret
  4d4f79:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4f230c.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004f230c <.data+0xf230c>:
  4f230c:	push   rbp
  4f230d:	mov    rbp,rsp
  4f2310:	mov    QWORD PTR [rbp-0x8],rdi
  4f2314:	mov    rax,QWORD PTR [rbp-0x8]
  4f2318:	mov    rax,QWORD PTR [rax+0x8]
  4f231c:	test   rax,rax
  4f231f:	je     0x4f233c
  4f2321:	mov    rax,QWORD PTR [rbp-0x8]
  4f2325:	mov    rax,QWORD PTR [rax+0x8]
  4f2329:	mov    rax,QWORD PTR [rax+0x8]
  4f232d:	test   rax,rax
  4f2330:	je     0x4f233c
  4f2332:	mov    rax,QWORD PTR [rbp-0x8]
  4f2336:	mov    rax,QWORD PTR [rax+0x8]
  4f233a:	jmp    0x4f2341
  4f233c:	mov    eax,0x0
  4f2341:	leave
  4f2342:	ret
  4f2343:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4f23a8.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004f23a8 <.data+0xf23a8>:
  4f23a8:	push   rbp
  4f23a9:	mov    rbp,rsp
  4f23ac:	sub    rsp,0x10
  4f23b0:	mov    QWORD PTR [rbp-0x8],rdi
  4f23b4:	mov    rax,QWORD PTR [rbp-0x8]
  4f23b8:	mov    rdi,rax
  4f23bb:	call   0x4f230c
  4f23c0:	leave
  4f23c1:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4f4a00.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004f4a00 <.data+0xf4a00>:
  4f4a00:	push   rbp
  4f4a01:	mov    rbp,rsp
  4f4a04:	sub    rsp,0x20
  4f4a08:	mov    QWORD PTR [rbp-0x18],rdi
  4f4a0c:	mov    rax,QWORD PTR [rbp-0x18]
  4f4a10:	mov    rdx,QWORD PTR [rax]
  4f4a13:	lea    rax,[rbp-0x10]
  4f4a17:	mov    rsi,rdx
  4f4a1a:	mov    rdi,rax
  4f4a1d:	call   0x4f743e
  4f4a22:	mov    rax,QWORD PTR [rbp-0x10]
  4f4a26:	leave
  4f4a27:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-4f4a9e.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004f4a9e <.data+0xf4a9e>:
  4f4a9e:	push   rbp
  4f4a9f:	mov    rbp,rsp
  4f4aa2:	mov    QWORD PTR [rbp-0x8],rdi
  4f4aa6:	mov    rax,QWORD PTR [rbp-0x8]
  4f4aaa:	mov    rax,QWORD PTR [rax]
  4f4aad:	add    rax,0x10
  4f4ab1:	leave
  4f4ab2:	ret
  4f4ab3:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-5aa094.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000005aa094 <.data+0x1aa094>:
  5aa094:	push   rbp
  5aa095:	mov    rbp,rsp
  5aa098:	push   rbx
  5aa099:	sub    rsp,0x88
  5aa0a0:	mov    QWORD PTR [rbp-0x58],rdi
  5aa0a4:	mov    rax,QWORD PTR [rbp-0x58]
  5aa0a8:	mov    edx,DWORD PTR [rax+0x18e8]
  5aa0ae:	mov    rax,QWORD PTR [rip+0x18e4413]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  5aa0b5:	mov    eax,DWORD PTR [rax+0x1c]
  5aa0b8:	cmp    edx,eax
  5aa0ba:	je     0x5aae9f
  5aa0c0:	mov    rax,QWORD PTR [rip+0x18e4401]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  5aa0c7:	mov    edx,DWORD PTR [rax+0x1c]
  5aa0ca:	mov    rax,QWORD PTR [rbp-0x58]
  5aa0ce:	mov    DWORD PTR [rax+0x18e8],edx
  5aa0d4:	mov    rax,QWORD PTR [rbp-0x58]
  5aa0d8:	mov    eax,DWORD PTR [rax+0x15c]
  5aa0de:	cmp    eax,0xb
  5aa0e1:	je     0x5aaea2
  5aa0e7:	mov    rax,QWORD PTR [rbp-0x58]
  5aa0eb:	mov    eax,DWORD PTR [rax+0x15c]
  5aa0f1:	cmp    eax,0x4
  5aa0f4:	jne    0x5aa78e
  5aa0fa:	mov    rax,QWORD PTR [rbp-0x58]
  5aa0fe:	mov    edx,DWORD PTR [rax+0x1348]
  5aa104:	mov    rax,QWORD PTR [rip+0x18e43bd]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  5aa10b:	mov    rax,QWORD PTR [rax+0x12a9e8]
  5aa112:	mov    esi,edx
  5aa114:	mov    rdi,rax
  5aa117:	call   0x4bb42e
  5aa11c:	mov    QWORD PTR [rbp-0x50],rax
  5aa120:	cmp    QWORD PTR [rbp-0x50],0x0
  5aa125:	je     0x5aa153
  5aa127:	mov    rax,QWORD PTR [rbp-0x50]
  5aa12b:	mov    rdi,rax
  5aa12e:	call   0x4b9eca
  5aa133:	mov    rdx,QWORD PTR [rbp-0x58]
  5aa137:	mov    edx,DWORD PTR [rdx+0x1344]
  5aa13d:	cmp    eax,edx
  5aa13f:	jne    0x5aa153
  5aa141:	mov    rax,QWORD PTR [rbp-0x50]
  5aa145:	mov    edx,DWORD PTR [rax+0x74]
  5aa148:	mov    rax,QWORD PTR [rbp-0x58]
  5aa14c:	mov    eax,DWORD PTR [rax+0x74]
  5aa14f:	cmp    edx,eax
  5aa151:	je     0x5aa15a
  5aa153:	mov    eax,0x1
  5aa158:	jmp    0x5aa15f
  5aa15a:	mov    eax,0x0
  5aa15f:	test   al,al
  5aa161:	je     0x5aa176
  5aa163:	mov    rax,QWORD PTR [rbp-0x58]
  5aa167:	mov    DWORD PTR [rax+0x1840],0x0
  5aa171:	jmp    0x5aaebb
  5aa176:	mov    rax,QWORD PTR [rbp-0x58]
  5aa17a:	add    rax,0x1c0
  5aa180:	mov    esi,0x2
  5aa185:	mov    rdi,rax
  5aa188:	call   0x4d483a
  5aa18d:	test   eax,eax
  5aa18f:	setle  al
  5aa192:	test   al,al
  5aa194:	je     0x5aa1a9
  5aa196:	mov    rax,QWORD PTR [rbp-0x58]
  5aa19a:	mov    DWORD PTR [rax+0x1840],0x0
  5aa1a4:	jmp    0x5aaebb
  5aa1a9:	mov    rax,QWORD PTR [rbp-0x58]
  5aa1ad:	mov    eax,DWORD PTR [rax+0x7c]
  5aa1b0:	test   eax,eax
  5aa1b2:	js     0x5aaea5
  5aa1b8:	mov    rax,QWORD PTR [rbp-0x58]
  5aa1bc:	mov    eax,DWORD PTR [rax+0x1354]
  5aa1c2:	test   eax,eax
  5aa1c4:	je     0x5aaea8
  5aa1ca:	mov    rax,QWORD PTR [rbp-0x58]
  5aa1ce:	mov    edx,DWORD PTR [rax+0x84]
  5aa1d4:	mov    rax,QWORD PTR [rbp-0x58]
  5aa1d8:	mov    eax,DWORD PTR [rax+0x80]
  5aa1de:	mov    rcx,QWORD PTR [rip+0x18e3d83]        # 0x1e8df68 ; 0x1e8df68 GOT g_SubWorldSet => 0x210e300
  5aa1e5:	mov    rbx,QWORD PTR [rcx]
  5aa1e8:	mov    rcx,QWORD PTR [rbp-0x58]
  5aa1ec:	mov    ecx,DWORD PTR [rcx+0x74]
  5aa1ef:	movsxd rcx,ecx
  5aa1f2:	imul   rcx,rcx,0xc70
  5aa1f9:	lea    rcx,[rbx+rcx*1]
  5aa1fd:	mov    rbx,QWORD PTR [rcx+0x18]
  5aa201:	mov    rcx,QWORD PTR [rbp-0x58]
  5aa205:	mov    ecx,DWORD PTR [rcx+0x7c]
  5aa208:	movsxd rcx,ecx
  5aa20b:	imul   rcx,rcx,0x1f88
  5aa212:	add    rbx,rcx
  5aa215:	mov    QWORD PTR [rsp+0x10],0x0
  5aa21e:	mov    DWORD PTR [rsp+0x8],0x0
  5aa226:	mov    DWORD PTR [rsp],0x0
  5aa22d:	mov    r9d,0x0
  5aa233:	mov    r8d,0x0
  5aa239:	mov    ecx,0xffffffff
  5aa23e:	mov    esi,eax
  5aa240:	mov    rdi,rbx
  5aa243:	call   0x6d22aa
  5aa248:	test   rax,rax
  5aa24b:	jne    0x5aa6b4
  5aa251:	mov    rax,QWORD PTR [rbp-0x58]
  5aa255:	mov    eax,DWORD PTR [rax+0x84]
  5aa25b:	lea    esi,[rax-0x1]
  5aa25e:	mov    rax,QWORD PTR [rbp-0x58]
  5aa262:	mov    eax,DWORD PTR [rax+0x80]
  5aa268:	mov    rdx,QWORD PTR [rip+0x18e3cf9]        # 0x1e8df68 ; 0x1e8df68 GOT g_SubWorldSet => 0x210e300
  5aa26f:	mov    rcx,QWORD PTR [rdx]
  5aa272:	mov    rdx,QWORD PTR [rbp-0x58]
  5aa276:	mov    edx,DWORD PTR [rdx+0x74]
  5aa279:	movsxd rdx,edx
  5aa27c:	imul   rdx,rdx,0xc70
  5aa283:	lea    rdx,[rcx+rdx*1]
  5aa287:	mov    rcx,QWORD PTR [rdx+0x18]
  5aa28b:	mov    rdx,QWORD PTR [rbp-0x58]
  5aa28f:	mov    edx,DWORD PTR [rdx+0x7c]
  5aa292:	movsxd rdx,edx
  5aa295:	imul   rdx,rdx,0x1f88
  5aa29c:	lea    rbx,[rcx+rdx*1]
  5aa2a0:	mov    QWORD PTR [rsp+0x10],0x0
  5aa2a9:	mov    DWORD PTR [rsp+0x8],0x0
  5aa2b1:	mov    DWORD PTR [rsp],0x0
  5aa2b8:	mov    r9d,0x0
  5aa2be:	mov    r8d,0x0
  5aa2c4:	mov    ecx,0xffffffff
  5aa2c9:	mov    edx,esi
  5aa2cb:	mov    esi,eax
  5aa2cd:	mov    rdi,rbx
  5aa2d0:	call   0x6d22aa
  5aa2d5:	test   rax,rax
  5aa2d8:	jne    0x5aa6b4
  5aa2de:	mov    rax,QWORD PTR [rbp-0x58]
  5aa2e2:	mov    eax,DWORD PTR [rax+0x84]
  5aa2e8:	lea    esi,[rax+0x1]
  5aa2eb:	mov    rax,QWORD PTR [rbp-0x58]
  5aa2ef:	mov    eax,DWORD PTR [rax+0x80]
  5aa2f5:	mov    rdx,QWORD PTR [rip+0x18e3c6c]        # 0x1e8df68 ; 0x1e8df68 GOT g_SubWorldSet => 0x210e300
  5aa2fc:	mov    rcx,QWORD PTR [rdx]
  5aa2ff:	mov    rdx,QWORD PTR [rbp-0x58]
  5aa303:	mov    edx,DWORD PTR [rdx+0x74]
  5aa306:	movsxd rdx,edx
  5aa309:	imul   rdx,rdx,0xc70
  5aa310:	lea    rdx,[rcx+rdx*1]
  5aa314:	mov    rcx,QWORD PTR [rdx+0x18]
  5aa318:	mov    rdx,QWORD PTR [rbp-0x58]
  5aa31c:	mov    edx,DWORD PTR [rdx+0x7c]
  5aa31f:	movsxd rdx,edx
  5aa322:	imul   rdx,rdx,0x1f88
  5aa329:	lea    rbx,[rcx+rdx*1]
  5aa32d:	mov    QWORD PTR [rsp+0x10],0x0
  5aa336:	mov    DWORD PTR [rsp+0x8],0x0
  5aa33e:	mov    DWORD PTR [rsp],0x0
  5aa345:	mov    r9d,0x0
  5aa34b:	mov    r8d,0x0
  5aa351:	mov    ecx,0xffffffff
  5aa356:	mov    edx,esi
  5aa358:	mov    esi,eax
  5aa35a:	mov    rdi,rbx
  5aa35d:	call   0x6d22aa
  5aa362:	test   rax,rax
  5aa365:	jne    0x5aa6b4
  5aa36b:	mov    rax,QWORD PTR [rbp-0x58]
  5aa36f:	mov    eax,DWORD PTR [rax+0x84]
  5aa375:	mov    rdx,QWORD PTR [rbp-0x58]
  5aa379:	mov    edx,DWORD PTR [rdx+0x80]
  5aa37f:	lea    esi,[rdx-0x1]
  5aa382:	mov    rdx,QWORD PTR [rip+0x18e3bdf]        # 0x1e8df68 ; 0x1e8df68 GOT g_SubWorldSet => 0x210e300
  5aa389:	mov    rcx,QWORD PTR [rdx]
  5aa38c:	mov    rdx,QWORD PTR [rbp-0x58]
  5aa390:	mov    edx,DWORD PTR [rdx+0x74]
  5aa393:	movsxd rdx,edx
  5aa396:	imul   rdx,rdx,0xc70
  5aa39d:	lea    rdx,[rcx+rdx*1]
  5aa3a1:	mov    rcx,QWORD PTR [rdx+0x18]
  5aa3a5:	mov    rdx,QWORD PTR [rbp-0x58]
  5aa3a9:	mov    edx,DWORD PTR [rdx+0x7c]
  5aa3ac:	movsxd rdx,edx
  5aa3af:	imul   rdx,rdx,0x1f88
  5aa3b6:	lea    rbx,[rcx+rdx*1]
  5aa3ba:	mov    QWORD PTR [rsp+0x10],0x0
  5aa3c3:	mov    DWORD PTR [rsp+0x8],0x0
  5aa3cb:	mov    DWORD PTR [rsp],0x0
  5aa3d2:	mov    r9d,0x0
  5aa3d8:	mov    r8d,0x0
  5aa3de:	mov    ecx,0xffffffff
  5aa3e3:	mov    edx,eax
  5aa3e5:	mov    rdi,rbx
  5aa3e8:	call   0x6d22aa
  5aa3ed:	test   rax,rax
  5aa3f0:	jne    0x5aa6b4
  5aa3f6:	mov    rax,QWORD PTR [rbp-0x58]
  5aa3fa:	mov    eax,DWORD PTR [rax+0x84]
  5aa400:	lea    edx,[rax-0x1]
  5aa403:	mov    rax,QWORD PTR [rbp-0x58]
  5aa407:	mov    eax,DWORD PTR [rax+0x80]
  5aa40d:	lea    ebx,[rax-0x1]
  5aa410:	mov    rax,QWORD PTR [rip+0x18e3b51]        # 0x1e8df68 ; 0x1e8df68 GOT g_SubWorldSet => 0x210e300
  5aa417:	mov    rcx,QWORD PTR [rax]
  5aa41a:	mov    rax,QWORD PTR [rbp-0x58]
  5aa41e:	mov    eax,DWORD PTR [rax+0x74]
  5aa421:	cdqe
  5aa423:	imul   rax,rax,0xc70
  5aa42a:	lea    rax,[rcx+rax*1]
  5aa42e:	mov    rcx,QWORD PTR [rax+0x18]
  5aa432:	mov    rax,QWORD PTR [rbp-0x58]
  5aa436:	mov    eax,DWORD PTR [rax+0x7c]
  5aa439:	cdqe
  5aa43b:	imul   rax,rax,0x1f88
  5aa442:	lea    rax,[rcx+rax*1]
  5aa446:	mov    QWORD PTR [rsp+0x10],0x0
  5aa44f:	mov    DWORD PTR [rsp+0x8],0x0
  5aa457:	mov    DWORD PTR [rsp],0x0
  5aa45e:	mov    r9d,0x0
  5aa464:	mov    r8d,0x0
  5aa46a:	mov    ecx,0xffffffff
  5aa46f:	mov    esi,ebx
  5aa471:	mov    rdi,rax
  5aa474:	call   0x6d22aa
  5aa479:	test   rax,rax
  5aa47c:	jne    0x5aa6b4
  5aa482:	mov    rax,QWORD PTR [rbp-0x58]
  5aa486:	mov    eax,DWORD PTR [rax+0x84]
  5aa48c:	lea    edx,[rax+0x1]
  5aa48f:	mov    rax,QWORD PTR [rbp-0x58]
  5aa493:	mov    eax,DWORD PTR [rax+0x80]
  5aa499:	lea    ebx,[rax-0x1]
  5aa49c:	mov    rax,QWORD PTR [rip+0x18e3ac5]        # 0x1e8df68 ; 0x1e8df68 GOT g_SubWorldSet => 0x210e300
  5aa4a3:	mov    rcx,QWORD PTR [rax]
  5aa4a6:	mov    rax,QWORD PTR [rbp-0x58]
  5aa4aa:	mov    eax,DWORD PTR [rax+0x74]
  5aa4ad:	cdqe
  5aa4af:	imul   rax,rax,0xc70
  5aa4b6:	lea    rax,[rcx+rax*1]
  5aa4ba:	mov    rcx,QWORD PTR [rax+0x18]
  5aa4be:	mov    rax,QWORD PTR [rbp-0x58]
  5aa4c2:	mov    eax,DWORD PTR [rax+0x7c]
  5aa4c5:	cdqe
  5aa4c7:	imul   rax,rax,0x1f88
  5aa4ce:	lea    rax,[rcx+rax*1]
  5aa4d2:	mov    QWORD PTR [rsp+0x10],0x0
  5aa4db:	mov    DWORD PTR [rsp+0x8],0x0
  5aa4e3:	mov    DWORD PTR [rsp],0x0
  5aa4ea:	mov    r9d,0x0
  5aa4f0:	mov    r8d,0x0
  5aa4f6:	mov    ecx,0xffffffff
  5aa4fb:	mov    esi,ebx
  5aa4fd:	mov    rdi,rax
  5aa500:	call   0x6d22aa
  5aa505:	test   rax,rax
  5aa508:	jne    0x5aa6b4
  5aa50e:	mov    rax,QWORD PTR [rbp-0x58]
  5aa512:	mov    eax,DWORD PTR [rax+0x84]
  5aa518:	mov    rdx,QWORD PTR [rbp-0x58]
  5aa51c:	mov    edx,DWORD PTR [rdx+0x80]
  5aa522:	lea    esi,[rdx+0x1]
  5aa525:	mov    rdx,QWORD PTR [rip+0x18e3a3c]        # 0x1e8df68 ; 0x1e8df68 GOT g_SubWorldSet => 0x210e300
  5aa52c:	mov    rcx,QWORD PTR [rdx]
  5aa52f:	mov    rdx,QWORD PTR [rbp-0x58]
  5aa533:	mov    edx,DWORD PTR [rdx+0x74]
  5aa536:	movsxd rdx,edx
  5aa539:	imul   rdx,rdx,0xc70
  5aa540:	lea    rdx,[rcx+rdx*1]
  5aa544:	mov    rcx,QWORD PTR [rdx+0x18]
  5aa548:	mov    rdx,QWORD PTR [rbp-0x58]
  5aa54c:	mov    edx,DWORD PTR [rdx+0x7c]
  5aa54f:	movsxd rdx,edx
  5aa552:	imul   rdx,rdx,0x1f88
  5aa559:	lea    rbx,[rcx+rdx*1]
  5aa55d:	mov    QWORD PTR [rsp+0x10],0x0
  5aa566:	mov    DWORD PTR [rsp+0x8],0x0
  5aa56e:	mov    DWORD PTR [rsp],0x0
  5aa575:	mov    r9d,0x0
  5aa57b:	mov    r8d,0x0
  5aa581:	mov    ecx,0xffffffff
  5aa586:	mov    edx,eax
  5aa588:	mov    rdi,rbx
  5aa58b:	call   0x6d22aa
  5aa590:	test   rax,rax
  5aa593:	jne    0x5aa6b4
  5aa599:	mov    rax,QWORD PTR [rbp-0x58]
  5aa59d:	mov    eax,DWORD PTR [rax+0x84]
  5aa5a3:	lea    edx,[rax-0x1]
  5aa5a6:	mov    rax,QWORD PTR [rbp-0x58]
  5aa5aa:	mov    eax,DWORD PTR [rax+0x80]
  5aa5b0:	lea    ebx,[rax+0x1]
  5aa5b3:	mov    rax,QWORD PTR [rip+0x18e39ae]        # 0x1e8df68 ; 0x1e8df68 GOT g_SubWorldSet => 0x210e300
  5aa5ba:	mov    rcx,QWORD PTR [rax]
  5aa5bd:	mov    rax,QWORD PTR [rbp-0x58]
  5aa5c1:	mov    eax,DWORD PTR [rax+0x74]
  5aa5c4:	cdqe
  5aa5c6:	imul   rax,rax,0xc70
  5aa5cd:	lea    rax,[rcx+rax*1]
  5aa5d1:	mov    rcx,QWORD PTR [rax+0x18]
  5aa5d5:	mov    rax,QWORD PTR [rbp-0x58]
  5aa5d9:	mov    eax,DWORD PTR [rax+0x7c]
  5aa5dc:	cdqe
  5aa5de:	imul   rax,rax,0x1f88
  5aa5e5:	lea    rax,[rcx+rax*1]
  5aa5e9:	mov    QWORD PTR [rsp+0x10],0x0
  5aa5f2:	mov    DWORD PTR [rsp+0x8],0x0
  5aa5fa:	mov    DWORD PTR [rsp],0x0
  5aa601:	mov    r9d,0x0
  5aa607:	mov    r8d,0x0
  5aa60d:	mov    ecx,0xffffffff
  5aa612:	mov    esi,ebx
  5aa614:	mov    rdi,rax
  5aa617:	call   0x6d22aa
  5aa61c:	test   rax,rax
  5aa61f:	jne    0x5aa6b4
  5aa625:	mov    rax,QWORD PTR [rbp-0x58]
  5aa629:	mov    eax,DWORD PTR [rax+0x84]
  5aa62f:	lea    edx,[rax+0x1]
  5aa632:	mov    rax,QWORD PTR [rbp-0x58]
  5aa636:	mov    eax,DWORD PTR [rax+0x80]
  5aa63c:	lea    ebx,[rax+0x1]
  5aa63f:	mov    rax,QWORD PTR [rip+0x18e3922]        # 0x1e8df68 ; 0x1e8df68 GOT g_SubWorldSet => 0x210e300
  5aa646:	mov    rcx,QWORD PTR [rax]
  5aa649:	mov    rax,QWORD PTR [rbp-0x58]
  5aa64d:	mov    eax,DWORD PTR [rax+0x74]
  5aa650:	cdqe
  5aa652:	imul   rax,rax,0xc70
  5aa659:	lea    rax,[rcx+rax*1]
  5aa65d:	mov    rcx,QWORD PTR [rax+0x18]
  5aa661:	mov    rax,QWORD PTR [rbp-0x58]
  5aa665:	mov    eax,DWORD PTR [rax+0x7c]
  5aa668:	cdqe
  5aa66a:	imul   rax,rax,0x1f88
  5aa671:	lea    rax,[rcx+rax*1]
  5aa675:	mov    QWORD PTR [rsp+0x10],0x0
  5aa67e:	mov    DWORD PTR [rsp+0x8],0x0
  5aa686:	mov    DWORD PTR [rsp],0x0
  5aa68d:	mov    r9d,0x0
  5aa693:	mov    r8d,0x0
  5aa699:	mov    ecx,0xffffffff
  5aa69e:	mov    esi,ebx
  5aa6a0:	mov    rdi,rax
  5aa6a3:	call   0x6d22aa
  5aa6a8:	test   rax,rax
  5aa6ab:	jne    0x5aa6b4
  5aa6ad:	mov    eax,0x1
  5aa6b2:	jmp    0x5aa6b9
  5aa6b4:	mov    eax,0x0
  5aa6b9:	test   al,al
  5aa6bb:	je     0x5aaeab
  5aa6c1:	mov    rax,QWORD PTR [rbp-0x58]
  5aa6c5:	mov    edx,DWORD PTR [rax+0x84]
  5aa6cb:	mov    rax,QWORD PTR [rbp-0x58]
  5aa6cf:	mov    eax,DWORD PTR [rax+0x80]
  5aa6d5:	mov    rcx,QWORD PTR [rip+0x18e388c]        # 0x1e8df68 ; 0x1e8df68 GOT g_SubWorldSet => 0x210e300
  5aa6dc:	mov    rbx,QWORD PTR [rcx]
  5aa6df:	mov    rcx,QWORD PTR [rbp-0x58]
  5aa6e3:	mov    ecx,DWORD PTR [rcx+0x74]
  5aa6e6:	movsxd rcx,ecx
  5aa6e9:	imul   rcx,rcx,0xc70
  5aa6f0:	lea    rcx,[rbx+rcx*1]
  5aa6f4:	mov    rbx,QWORD PTR [rcx+0x18]
  5aa6f8:	mov    rcx,QWORD PTR [rbp-0x58]
  5aa6fc:	mov    ecx,DWORD PTR [rcx+0x7c]
  5aa6ff:	movsxd rcx,ecx
  5aa702:	imul   rcx,rcx,0x1f88
  5aa709:	add    rbx,rcx
  5aa70c:	mov    ecx,0x0
  5aa711:	mov    esi,eax
  5aa713:	mov    rdi,rbx
  5aa716:	call   0x6d048c
  5aa71b:	mov    rax,QWORD PTR [rbp-0x58]
  5aa71f:	mov    edx,DWORD PTR [rax+0x84]
  5aa725:	mov    rax,QWORD PTR [rbp-0x58]
  5aa729:	mov    eax,DWORD PTR [rax+0x80]
  5aa72f:	mov    rcx,QWORD PTR [rip+0x18e3832]        # 0x1e8df68 ; 0x1e8df68 GOT g_SubWorldSet => 0x210e300
  5aa736:	mov    rbx,QWORD PTR [rcx]
  5aa739:	mov    rcx,QWORD PTR [rbp-0x58]
  5aa73d:	mov    ecx,DWORD PTR [rcx+0x74]
  5aa740:	movsxd rcx,ecx
  5aa743:	imul   rcx,rcx,0xc70
  5aa74a:	lea    rcx,[rbx+rcx*1]
  5aa74e:	mov    rbx,QWORD PTR [rcx+0x18]
  5aa752:	mov    rcx,QWORD PTR [rbp-0x58]
  5aa756:	mov    ecx,DWORD PTR [rcx+0x7c]
  5aa759:	movsxd rcx,ecx
  5aa75c:	imul   rcx,rcx,0x1f88
  5aa763:	add    rbx,rcx
  5aa766:	mov    r8d,0x0
  5aa76c:	mov    ecx,0x2
  5aa771:	mov    esi,eax
  5aa773:	mov    rdi,rbx
  5aa776:	call   0x6cfab6
  5aa77b:	mov    rax,QWORD PTR [rbp-0x58]
  5aa77f:	mov    DWORD PTR [rax+0x1354],0x0
  5aa789:	jmp    0x5aaebb
  5aa78e:	mov    rax,QWORD PTR [rbp-0x58]
  5aa792:	mov    eax,DWORD PTR [rax+0x15c]
  5aa798:	cmp    eax,0xe
  5aa79b:	jne    0x5aa8af
  5aa7a1:	mov    rax,QWORD PTR [rbp-0x58]
  5aa7a5:	mov    edx,DWORD PTR [rax+0x1348]
  5aa7ab:	mov    rax,QWORD PTR [rip+0x18e3d16]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  5aa7b2:	mov    rax,QWORD PTR [rax+0x12a9e8]
  5aa7b9:	mov    esi,edx
  5aa7bb:	mov    rdi,rax
  5aa7be:	call   0x4bb42e
  5aa7c3:	mov    QWORD PTR [rbp-0x48],rax
  5aa7c7:	cmp    QWORD PTR [rbp-0x48],0x0
  5aa7cc:	je     0x5aa7fa
  5aa7ce:	mov    rax,QWORD PTR [rbp-0x48]
  5aa7d2:	mov    rdi,rax
  5aa7d5:	call   0x4b9eca
  5aa7da:	mov    rdx,QWORD PTR [rbp-0x58]
  5aa7de:	mov    edx,DWORD PTR [rdx+0x1344]
  5aa7e4:	cmp    eax,edx
  5aa7e6:	jne    0x5aa7fa
  5aa7e8:	mov    rax,QWORD PTR [rbp-0x48]
  5aa7ec:	mov    edx,DWORD PTR [rax+0x74]
  5aa7ef:	mov    rax,QWORD PTR [rbp-0x58]
  5aa7f3:	mov    eax,DWORD PTR [rax+0x74]
  5aa7f6:	cmp    edx,eax
  5aa7f8:	je     0x5aa801
  5aa7fa:	mov    eax,0x1
  5aa7ff:	jmp    0x5aa806
  5aa801:	mov    eax,0x0
  5aa806:	test   al,al
  5aa808:	je     0x5aa81d
  5aa80a:	mov    rax,QWORD PTR [rbp-0x58]
  5aa80e:	mov    DWORD PTR [rax+0x1840],0x0
  5aa818:	jmp    0x5aaebb
  5aa81d:	mov    rax,QWORD PTR [rip+0x18e37dc]        # 0x1e8e000 ; 0x1e8e000 GOT g_MissleSet => 0x26ebb60
  5aa824:	mov    rdi,rax
  5aa827:	call   0x5d78d2
  5aa82c:	mov    rcx,rax
  5aa82f:	mov    rax,QWORD PTR [rbp-0x58]
  5aa833:	mov    eax,DWORD PTR [rax+0x1354]
  5aa839:	movsxd rdx,eax
  5aa83c:	mov    rax,rdx
  5aa83f:	shl    rax,0x3
  5aa843:	add    rax,rdx
  5aa846:	shl    rax,0x5
  5aa84a:	lea    rax,[rcx+rax*1]
  5aa84e:	mov    QWORD PTR [rbp-0x40],rax
  5aa852:	cmp    QWORD PTR [rbp-0x40],0x0
  5aa857:	je     0x5aa865
  5aa859:	mov    rax,QWORD PTR [rbp-0x40]
  5aa85d:	mov    eax,DWORD PTR [rax+0x2c]
  5aa860:	cmp    eax,0xffffffff
  5aa863:	jne    0x5aa878
  5aa865:	mov    rax,QWORD PTR [rbp-0x58]
  5aa869:	mov    DWORD PTR [rax+0x1840],0x0
  5aa873:	jmp    0x5aaebb
  5aa878:	mov    rax,QWORD PTR [rbp-0x58]
  5aa87c:	add    rax,0x1c0
  5aa882:	mov    esi,0x2
  5aa887:	mov    rdi,rax
  5aa88a:	call   0x4d483a
  5aa88f:	test   eax,eax
  5aa891:	setle  al
  5aa894:	test   al,al
  5aa896:	je     0x5aaeae
  5aa89c:	mov    rax,QWORD PTR [rbp-0x58]
  5aa8a0:	mov    DWORD PTR [rax+0x1840],0x0
  5aa8aa:	jmp    0x5aaebb
  5aa8af:	mov    rax,QWORD PTR [rbp-0x58]
  5aa8b3:	mov    eax,DWORD PTR [rax+0xc]
  5aa8b6:	test   eax,eax
  5aa8b8:	jle    0x5aaeb1
  5aa8be:	mov    rax,QWORD PTR [rbp-0x58]
  5aa8c2:	mov    eax,DWORD PTR [rax+0x1448]
  5aa8c8:	and    eax,0x200
  5aa8cd:	test   eax,eax
  5aa8cf:	jne    0x5aaeb4
  5aa8d5:	mov    rax,QWORD PTR [rbp-0x58]
  5aa8d9:	mov    eax,DWORD PTR [rax+0x1448]
  5aa8df:	and    eax,0x10000000
  5aa8e4:	test   eax,eax
  5aa8e6:	je     0x5aa957
  5aa8e8:	mov    rax,QWORD PTR [rbp-0x58]
  5aa8ec:	mov    eax,DWORD PTR [rax+0x140]
  5aa8f2:	cmp    eax,0x5
  5aa8f5:	je     0x5aaeb7
  5aa8fb:	mov    rax,QWORD PTR [rbp-0x58]
  5aa8ff:	mov    esi,0x5
  5aa904:	mov    rdi,rax
  5aa907:	call   0x5aaec6
  5aa90c:	mov    rax,QWORD PTR [rbp-0x58]
  5aa910:	mov    DWORD PTR [rax+0x12f4],0x0
  5aa91a:	mov    rax,QWORD PTR [rbp-0x58]
  5aa91e:	mov    DWORD PTR [rax+0x12f8],0x0
  5aa928:	mov    rax,QWORD PTR [rbp-0x58]
  5aa92c:	mov    DWORD PTR [rax+0x12fc],0x0
  5aa936:	mov    rax,QWORD PTR [rbp-0x58]
  5aa93a:	mov    DWORD PTR [rax+0x1300],0x0
  5aa944:	mov    rax,QWORD PTR [rbp-0x58]
  5aa948:	mov    DWORD PTR [rax+0x1304],0x0
  5aa952:	jmp    0x5aaebb
  5aa957:	mov    rax,QWORD PTR [rbp-0x58]
  5aa95b:	mov    eax,DWORD PTR [rax+0x18b0]
  5aa961:	lea    edx,[rax+0x1]
  5aa964:	mov    rax,QWORD PTR [rbp-0x58]
  5aa968:	mov    DWORD PTR [rax+0x18b0],edx
  5aa96e:	mov    rax,QWORD PTR [rbp-0x58]
  5aa972:	add    rax,0x1c0
  5aa978:	mov    esi,0x2
  5aa97d:	mov    rdi,rax
  5aa980:	call   0x4d483a
  5aa985:	test   eax,eax
  5aa987:	setle  al
  5aa98a:	test   al,al
  5aa98c:	je     0x5aaa37
  5aa992:	mov    rax,QWORD PTR [rbp-0x58]
  5aa996:	mov    eax,DWORD PTR [rax+0x1248]
  5aa99c:	imul   eax,eax,0x64
  5aa99f:	mov    rdx,QWORD PTR [rbp-0x58]
  5aa9a3:	mov    edx,DWORD PTR [rdx+0x1808]
  5aa9a9:	add    edx,0x1
  5aa9ac:	mov    DWORD PTR [rbp-0x64],edx
  5aa9af:	mov    edx,eax
  5aa9b1:	sar    edx,0x1f
  5aa9b4:	idiv   DWORD PTR [rbp-0x64]
  5aa9b7:	mov    DWORD PTR [rbp-0x34],eax
  5aa9ba:	cmp    DWORD PTR [rbp-0x34],0x64
  5aa9be:	jle    0x5aa9c9
  5aa9c0:	mov    DWORD PTR [rbp-0x34],0x64
  5aa9c7:	jmp    0x5aa9d6
  5aa9c9:	cmp    DWORD PTR [rbp-0x34],0x0
  5aa9cd:	jns    0x5aa9d6
  5aa9cf:	mov    DWORD PTR [rbp-0x34],0x0
  5aa9d6:	mov    eax,DWORD PTR [rbp-0x34]
  5aa9d9:	lea    ecx,[rax*8+0x0]
  5aa9e0:	mov    edx,0x51eb851f
  5aa9e5:	mov    eax,ecx
  5aa9e7:	imul   edx
  5aa9e9:	sar    edx,0x5
  5aa9ec:	mov    eax,ecx
  5aa9ee:	sar    eax,0x1f
  5aa9f1:	mov    ecx,edx
  5aa9f3:	sub    ecx,eax
  5aa9f5:	mov    rax,QWORD PTR [rbp-0x58]
  5aa9f9:	movzx  eax,BYTE PTR [rax+0x95]
  5aaa00:	movsx  edx,al
  5aaa03:	mov    rax,QWORD PTR [rbp-0x58]
  5aaa07:	mov    DWORD PTR [rsp+0x10],0x0
  5aaa0f:	mov    DWORD PTR [rsp+0x8],0x0
  5aaa17:	mov    DWORD PTR [rsp],0x0
  5aaa1e:	mov    r9d,0x0
  5aaa24:	mov    r8d,0x0
  5aaa2a:	mov    esi,0x8
  5aaa2f:	mov    rdi,rax
  5aaa32:	call   0x5aca52
  5aaa37:	mov    rax,QWORD PTR [rbp-0x58]
  5aaa3b:	mov    esi,0x2
  5aaa40:	mov    rdi,rax
  5aaa43:	call   0x5d6ebe
  5aaa48:	test   eax,eax
  5aaa4a:	sete   al
  5aaa4d:	test   al,al
  5aaa4f:	je     0x5aaa63
  5aaa51:	mov    rax,QWORD PTR [rbp-0x58]
  5aaa55:	add    rax,0xef8
  5aaa5b:	mov    rdi,rax
  5aaa5e:	call   0x58b392
  5aaa63:	mov    rax,QWORD PTR [rbp-0x58]
  5aaa67:	mov    rdi,rax
  5aaa6a:	call   0x5af3cc
  5aaa6f:	mov    rax,QWORD PTR [rbp-0x58]
  5aaa73:	mov    rax,QWORD PTR [rax+0x148]
  5aaa7a:	test   rax,rax
  5aaa7d:	je     0x5aaada
  5aaa7f:	mov    rax,QWORD PTR [rbp-0x58]
  5aaa83:	mov    rax,QWORD PTR [rax+0x148]
  5aaa8a:	and    eax,0x1
  5aaa8d:	test   al,al
  5aaa8f:	je     0x5aaabb
  5aaa91:	mov    rax,QWORD PTR [rbp-0x58]
  5aaa95:	mov    rax,QWORD PTR [rax+0x150]
  5aaa9c:	add    rax,QWORD PTR [rbp-0x58]
  5aaaa0:	mov    rdx,QWORD PTR [rax]
  5aaaa3:	mov    rax,QWORD PTR [rbp-0x58]
  5aaaa7:	mov    rax,QWORD PTR [rax+0x148]
  5aaaae:	sub    rax,0x1
  5aaab2:	lea    rax,[rdx+rax*1]
  5aaab6:	mov    rax,QWORD PTR [rax]
  5aaab9:	jmp    0x5aaac6
  5aaabb:	mov    rax,QWORD PTR [rbp-0x58]
  5aaabf:	mov    rax,QWORD PTR [rax+0x148]
  5aaac6:	mov    rdx,QWORD PTR [rbp-0x58]
  5aaaca:	mov    rdx,QWORD PTR [rdx+0x150]
  5aaad1:	add    rdx,QWORD PTR [rbp-0x58]
  5aaad5:	mov    rdi,rdx
  5aaad8:	call   rax
  5aaada:	mov    rax,QWORD PTR [rbp-0x58]
  5aaade:	mov    eax,DWORD PTR [rax+0x1448]
  5aaae4:	and    eax,0x80
  5aaae9:	test   eax,eax
  5aaaeb:	jne    0x5aaaf9
  5aaaed:	mov    rax,QWORD PTR [rbp-0x58]
  5aaaf1:	mov    rdi,rax
  5aaaf4:	call   0x5afb1a
  5aaaf9:	mov    rax,QWORD PTR [rbp-0x58]
  5aaafd:	mov    rdi,rax
  5aab00:	call   0x4b9eee
  5aab05:	test   eax,eax
  5aab07:	setne  al
  5aab0a:	test   al,al
  5aab0c:	je     0x5aab7a
  5aab0e:	mov    rax,QWORD PTR [rbp-0x58]
  5aab12:	mov    rdi,rax
  5aab15:	call   0x4b9f08
  5aab1a:	mov    edx,eax
  5aab1c:	mov    rax,QWORD PTR [rip+0x18e39a5]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  5aab23:	mov    rax,QWORD PTR [rax+0x12a9e0]
  5aab2a:	mov    esi,edx
  5aab2c:	mov    rdi,rax
  5aab2f:	call   0x4d4f3c
  5aab34:	mov    QWORD PTR [rbp-0x30],rax
  5aab38:	cmp    QWORD PTR [rbp-0x30],0x0
  5aab3d:	je     0x5aab5b
  5aab3f:	mov    rax,QWORD PTR [rbp-0x30]
  5aab43:	mov    esi,0x40000
  5aab48:	mov    rdi,rax
  5aab4b:	call   0x4d49b8
  5aab50:	test   eax,eax
  5aab52:	je     0x5aab5b
  5aab54:	mov    eax,0x1
  5aab59:	jmp    0x5aab60
  5aab5b:	mov    eax,0x0
  5aab60:	test   al,al
  5aab62:	jne    0x5aaeba
  5aab68:	mov    rax,QWORD PTR [rbp-0x58]
  5aab6c:	add    rax,0x14d8
  5aab72:	mov    rdi,rax
  5aab75:	call   0x6b4afe
  5aab7a:	mov    rax,QWORD PTR [rbp-0x58]
  5aab7e:	mov    esi,0x1000
  5aab83:	mov    rdi,rax
  5aab86:	call   0x4d48e2
  5aab8b:	test   eax,eax
  5aab8d:	setne  al
  5aab90:	test   al,al
  5aab92:	je     0x5aabd9
  5aab94:	mov    rax,QWORD PTR [rbp-0x58]
  5aab98:	mov    rdi,rax
  5aab9b:	call   0x5c3696
  5aaba0:	test   eax,eax
  5aaba2:	sete   al
  5aaba5:	test   al,al
  5aaba7:	je     0x5aabd9
  5aaba9:	mov    rax,QWORD PTR [rbp-0x58]
  5aabad:	mov    WORD PTR [rax+0x18b8],0x0
  5aabb6:	mov    rax,QWORD PTR [rbp-0x58]
  5aabba:	mov    WORD PTR [rax+0x18b6],0x0
  5aabc3:	mov    rax,QWORD PTR [rbp-0x58]
  5aabc7:	mov    edx,0x0
  5aabcc:	mov    esi,0x1000
  5aabd1:	mov    rdi,rax
  5aabd4:	call   0x5a9398
  5aabd9:	mov    rax,QWORD PTR [rbp-0x58]
  5aabdd:	mov    esi,0x400000
  5aabe2:	mov    rdi,rax
  5aabe5:	call   0x4d48e2
  5aabea:	test   eax,eax
  5aabec:	setne  al
  5aabef:	test   al,al
  5aabf1:	je     0x5aacf3
  5aabf7:	mov    rax,QWORD PTR [rbp-0x58]
  5aabfb:	mov    edx,DWORD PTR [rax+0x70]
  5aabfe:	mov    rax,QWORD PTR [rbp-0x58]
  5aac02:	mov    eax,DWORD PTR [rax+0x13a8]
  5aac08:	cmp    edx,eax
  5aac0a:	je     0x5aac27
  5aac0c:	mov    rax,QWORD PTR [rbp-0x58]
  5aac10:	mov    edx,0x0
  5aac15:	mov    esi,0x400000
  5aac1a:	mov    rdi,rax
  5aac1d:	call   0x5a9398
  5aac22:	jmp    0x5aacf3
  5aac27:	mov    rax,QWORD PTR [rip+0x18e389a]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  5aac2e:	mov    edx,DWORD PTR [rax+0x1c]
  5aac31:	mov    rax,QWORD PTR [rbp-0x58]
  5aac35:	mov    eax,DWORD PTR [rax+0x13bc]
  5aac3b:	cmp    edx,eax
  5aac3d:	jne    0x5aacc5
  5aac43:	mov    rax,QWORD PTR [rbp-0x58]
  5aac47:	mov    ecx,DWORD PTR [rax+0x13b0]
  5aac4d:	mov    rax,QWORD PTR [rbp-0x58]
  5aac51:	mov    edx,DWORD PTR [rax+0x13ac]
  5aac57:	mov    rax,QWORD PTR [rbp-0x58]
  5aac5b:	mov    r9d,0x0
  5aac61:	mov    r8d,0x0
  5aac67:	mov    rsi,rax
  5aac6a:	mov    rax,QWORD PTR [rip+0x18e1d77]        # 0x1e8c9e8 ; 0x1e8c9e8 GOT g_GlobalFunction => 0x210aec0
  5aac71:	lea    rdi,[rax+0x3420]
  5aac78:	call   0x6401f0
  5aac7d:	mov    rax,QWORD PTR [rbp-0x58]
  5aac81:	mov    esi,0x4
  5aac86:	mov    rdi,rax
  5aac89:	call   0x4d48e2
  5aac8e:	test   eax,eax
  5aac90:	sete   al
  5aac93:	test   al,al
  5aac95:	je     0x5aacf3
  5aac97:	mov    rax,QWORD PTR [rbp-0x58]
  5aac9b:	mov    edx,0x1
  5aaca0:	mov    esi,0x4
  5aaca5:	mov    rdi,rax
  5aaca8:	call   0x5a9398
  5aacad:	mov    rax,QWORD PTR [rbp-0x58]
  5aacb1:	mov    edx,0x0
  5aacb6:	mov    esi,0x8
  5aacbb:	mov    rdi,rax
  5aacbe:	call   0x5a9398
  5aacc3:	jmp    0x5aacf3
  5aacc5:	mov    rax,QWORD PTR [rip+0x18e37fc]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  5aaccc:	mov    edx,DWORD PTR [rax+0x1c]
  5aaccf:	mov    rax,QWORD PTR [rbp-0x58]
  5aacd3:	mov    eax,DWORD PTR [rax+0x13bc]
  5aacd9:	cmp    edx,eax
  5aacdb:	jle    0x5aacf3
  5aacdd:	mov    rax,QWORD PTR [rbp-0x58]
  5aace1:	mov    edx,0x0
  5aace6:	mov    esi,0x400000
  5aaceb:	mov    rdi,rax
  5aacee:	call   0x5a9398
  5aacf3:	mov    rax,QWORD PTR [rbp-0x58]
  5aacf7:	add    rax,0x1c0
  5aacfd:	mov    esi,0xc1
  5aad02:	mov    rdi,rax
  5aad05:	call   0x4d483a
  5aad0a:	mov    DWORD PTR [rbp-0x28],eax
  5aad0d:	mov    rax,QWORD PTR [rbp-0x58]
  5aad11:	mov    rdi,rax
  5aad14:	call   0x5d0d24
  5aad19:	test   eax,eax
  5aad1b:	setne  al
  5aad1e:	test   al,al
  5aad20:	je     0x5aad48
  5aad22:	mov    eax,DWORD PTR [rbp-0x28]
  5aad25:	mov    edx,eax
  5aad27:	or     dh,0x40
  5aad2a:	mov    rax,QWORD PTR [rbp-0x58]
  5aad2e:	add    rax,0x1c0
  5aad34:	mov    ecx,0x0
  5aad39:	mov    esi,0xc1
  5aad3e:	mov    rdi,rax
  5aad41:	call   0x60abe0
  5aad46:	jmp    0x5aad6c
  5aad48:	mov    eax,DWORD PTR [rbp-0x28]
  5aad4b:	mov    edx,eax
  5aad4d:	and    dh,0xbf
  5aad50:	mov    rax,QWORD PTR [rbp-0x58]
  5aad54:	add    rax,0x1c0
  5aad5a:	mov    ecx,0x0
  5aad5f:	mov    esi,0xc1
  5aad64:	mov    rdi,rax
  5aad67:	call   0x60abe0
  5aad6c:	mov    rax,QWORD PTR [rbp-0x58]
  5aad70:	mov    eax,DWORD PTR [rax+0x1920]
  5aad76:	test   eax,eax
  5aad78:	jle    0x5aad86
  5aad7a:	mov    rax,QWORD PTR [rbp-0x58]
  5aad7e:	mov    rdi,rax
  5aad81:	call   0x5ce470
  5aad86:	mov    rax,QWORD PTR [rbp-0x58]
  5aad8a:	mov    eax,DWORD PTR [rax+0x15c]
  5aad90:	cmp    eax,0x7
  5aad93:	jne    0x5aaebb
  5aad99:	mov    rax,QWORD PTR [rbp-0x58]
  5aad9d:	mov    eax,DWORD PTR [rax+0x1348]
  5aada3:	test   eax,eax
  5aada5:	jle    0x5aaebb
  5aadab:	mov    rax,QWORD PTR [rbp-0x58]
  5aadaf:	mov    eax,DWORD PTR [rax+0xe8]
  5aadb5:	test   eax,eax
  5aadb7:	jle    0x5aaebb
  5aadbd:	call   0x5d7835
  5aadc2:	mov    DWORD PTR [rbp-0x24],eax
  5aadc5:	cmp    DWORD PTR [rbp-0x24],0x0
  5aadc9:	jle    0x5aaebb
  5aadcf:	mov    rax,QWORD PTR [rbp-0x58]
  5aadd3:	mov    eax,DWORD PTR [rax+0x18e0]
  5aadd9:	lea    edx,[rax+0x1]
  5aaddc:	mov    rax,QWORD PTR [rbp-0x58]
  5aade0:	mov    DWORD PTR [rax+0x18e0],edx
  5aade6:	mov    rax,QWORD PTR [rbp-0x58]
  5aadea:	mov    eax,DWORD PTR [rax+0x18e0]
  5aadf0:	cmp    eax,DWORD PTR [rbp-0x24]
  5aadf3:	jl     0x5aaebb
  5aadf9:	mov    rax,QWORD PTR [rbp-0x58]
  5aadfd:	mov    edx,DWORD PTR [rax+0xe8]
  5aae03:	mov    rax,QWORD PTR [rip+0x18e36be]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  5aae0a:	mov    rax,QWORD PTR [rax+0x12a9e8]
  5aae11:	mov    esi,edx
  5aae13:	mov    rdi,rax
  5aae16:	call   0x4bb42e
  5aae1b:	mov    QWORD PTR [rbp-0x20],rax
  5aae1f:	cmp    QWORD PTR [rbp-0x20],0x0
  5aae24:	je     0x5aae57
  5aae26:	mov    rax,QWORD PTR [rbp-0x20]
  5aae2a:	mov    rdi,rax
  5aae2d:	call   0x4b9eca
  5aae32:	mov    rdx,QWORD PTR [rbp-0x58]
  5aae36:	mov    edx,DWORD PTR [rdx+0xec]
  5aae3c:	cmp    eax,edx
  5aae3e:	jne    0x5aae57
  5aae40:	mov    rax,QWORD PTR [rbp-0x20]
  5aae44:	mov    rdi,rax
  5aae47:	call   0x4b9eee
  5aae4c:	test   eax,eax
  5aae4e:	je     0x5aae57
  5aae50:	mov    eax,0x1
  5aae55:	jmp    0x5aae5c
  5aae57:	mov    eax,0x0
  5aae5c:	test   al,al
  5aae5e:	je     0x5aae8f
  5aae60:	mov    rax,QWORD PTR [rbp-0x20]
  5aae64:	mov    rdi,rax
  5aae67:	call   0x5ffb94
  5aae6c:	mov    QWORD PTR [rbp-0x18],rax
  5aae70:	cmp    QWORD PTR [rbp-0x18],0x0
  5aae75:	je     0x5aae8f
  5aae77:	mov    rax,QWORD PTR [rbp-0x58]
  5aae7b:	mov    edx,DWORD PTR [rax+0x1348]
  5aae81:	mov    rax,QWORD PTR [rbp-0x18]
  5aae85:	mov    esi,edx
  5aae87:	mov    rdi,rax
  5aae8a:	call   0xb2f7ac
  5aae8f:	mov    rax,QWORD PTR [rbp-0x58]
  5aae93:	mov    DWORD PTR [rax+0x18e0],0x0
  5aae9d:	jmp    0x5aaebb
  5aae9f:	nop
  5aaea0:	jmp    0x5aaebb
  5aaea2:	nop
  5aaea3:	jmp    0x5aaebb
  5aaea5:	nop
  5aaea6:	jmp    0x5aaebb
  5aaea8:	nop
  5aaea9:	jmp    0x5aaebb
  5aaeab:	nop
  5aaeac:	jmp    0x5aaebb
  5aaeae:	nop
  5aaeaf:	jmp    0x5aaebb
  5aaeb1:	nop
  5aaeb2:	jmp    0x5aaebb
  5aaeb4:	nop
  5aaeb5:	jmp    0x5aaebb
  5aaeb7:	nop
  5aaeb8:	jmp    0x5aaebb
  5aaeba:	nop
  5aaebb:	add    rsp,0x88
  5aaec2:	pop    rbx
  5aaec3:	leave
  5aaec4:	ret
  5aaec5:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-673c98.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000673c98 <.data+0x273c98>:
  673c98:	push   rbp
  673c99:	mov    rbp,rsp
  673c9c:	mov    rax,QWORD PTR [rip+0x181a825]        # 0x1e8e4c8
  673ca3:	lea    rdi,[rax+0x12a9b8]
  673caa:	call   0xf6295a
  673caf:	lea    rax,[rip+0x2036e0a]        # 0x26aaac0
  673cb6:	leave
  673cb7:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-673e60.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000673e60 <.data+0x273e60>:
  673e60:	push   rbp
  673e61:	mov    rbp,rsp
  673e64:	sub    rsp,0x10
  673e68:	mov    QWORD PTR [rbp-0x8],rdi
  673e6c:	mov    rax,QWORD PTR [rip+0x1818b75]        # 0x1e8c9e8
  673e73:	mov    rdi,rax
  673e76:	call   0x4b1400
  673e7b:	leave
  673e7c:	ret
  673e7d:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-67b2e5.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000067b2e5 <.data+0x27b2e5>:
  67b2e5:	push   rbp
  67b2e6:	mov    rbp,rsp
  67b2e9:	push   rbx
  67b2ea:	sub    rsp,0x58
  67b2ee:	mov    DWORD PTR [rbp-0x24],edi
  67b2f1:	mov    DWORD PTR [rbp-0x20],0x0
  67b2f8:	mov    rax,QWORD PTR [rip+0x18131c9]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b2ff:	mov    edx,DWORD PTR [rax+0x1c]
  67b302:	mov    rax,QWORD PTR [rip+0x18131bf]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b309:	mov    eax,DWORD PTR [rax+0x20]
  67b30c:	mov    ecx,edx
  67b30e:	sub    ecx,eax
  67b310:	mov    eax,ecx
  67b312:	imul   edx,eax,0x3e8
  67b318:	mov    rax,QWORD PTR [rip+0x18131a9]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b31f:	mov    eax,DWORD PTR [rax+0x12ef08]
  67b325:	imul   eax,DWORD PTR [rbp-0x24]
  67b329:	mov    ecx,edx
  67b32b:	sub    ecx,eax
  67b32d:	mov    eax,ecx
  67b32f:	test   eax,eax
  67b331:	jg     0x67b33d
  67b333:	mov    eax,0x1
  67b338:	jmp    0x67b43a
  67b33d:	call   0x44add8 ; 0x44add8 clock@plt
  67b342:	mov    DWORD PTR [rbp-0x1c],eax
  67b345:	mov    eax,DWORD PTR [rip+0x202f7a5]        # 0x26aaaf0
  67b34b:	mov    edx,DWORD PTR [rbp-0x1c]
  67b34e:	mov    ecx,edx
  67b350:	sub    ecx,eax
  67b352:	mov    eax,ecx
  67b354:	mov    DWORD PTR [rbp-0x18],eax
  67b357:	mov    eax,DWORD PTR [rip+0x202f797]        # 0x26aaaf4
  67b35d:	mov    edx,DWORD PTR [rbp-0x24]
  67b360:	mov    ecx,edx
  67b362:	sub    ecx,eax
  67b364:	mov    eax,ecx
  67b366:	mov    DWORD PTR [rbp-0x14],eax
  67b369:	cmp    DWORD PTR [rbp-0x18],0xf423f
  67b370:	jbe    0x67b425
  67b376:	mov    eax,DWORD PTR [rip+0x202f774]        # 0x26aaaf0
  67b37c:	test   eax,eax
  67b37e:	je     0x67b425
  67b384:	mov    rax,QWORD PTR [rip+0x181313d]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b38b:	mov    edx,DWORD PTR [rax+0x1c]
  67b38e:	mov    rax,QWORD PTR [rip+0x1813133]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b395:	mov    eax,DWORD PTR [rax+0x20]
  67b398:	mov    ecx,edx
  67b39a:	sub    ecx,eax
  67b39c:	mov    eax,ecx
  67b39e:	imul   edx,eax,0x3e8
  67b3a4:	mov    rax,QWORD PTR [rip+0x181311d]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b3ab:	mov    eax,DWORD PTR [rax+0x12ef08]
  67b3b1:	imul   eax,DWORD PTR [rbp-0x24]
  67b3b5:	mov    edi,edx
  67b3b7:	sub    edi,eax
  67b3b9:	mov    rax,QWORD PTR [rip+0x1813108]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b3c0:	mov    edx,DWORD PTR [rax+0x12ef08]
  67b3c6:	mov    rax,QWORD PTR [rip+0x18130fb]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b3cd:	mov    esi,DWORD PTR [rax+0x20]
  67b3d0:	mov    rax,QWORD PTR [rip+0x18130f1]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b3d7:	mov    ebx,DWORD PTR [rax+0x1c]
  67b3da:	mov    eax,DWORD PTR [rbp-0x24]
  67b3dd:	mov    ecx,DWORD PTR [rbp-0x14]
  67b3e0:	mov    DWORD PTR [rsp+0x20],ecx
  67b3e4:	mov    ecx,DWORD PTR [rbp-0x18]
  67b3e7:	mov    DWORD PTR [rsp+0x18],ecx
  67b3eb:	mov    ecx,DWORD PTR [rbp-0x1c]
  67b3ee:	mov    DWORD PTR [rsp+0x10],ecx
  67b3f2:	mov    DWORD PTR [rsp+0x8],edi
  67b3f6:	mov    DWORD PTR [rsp],edx
  67b3f9:	mov    r9d,esi
  67b3fc:	mov    r8d,ebx
  67b3ff:	mov    ecx,eax
  67b401:	lea    rdx,[rip+0xd341d8]        # 0x13af5e0 ; 0x13af5e0 '_IsFrameNew'
  67b408:	lea    rsi,[rip+0xd325f9]        # 0x13ada08 ; 0x13ada08 '[%s] force new frame from clock() uTimeElapse=%u GameLogicFrameTime=%u GameLogicFrameTimeBeforeChangeSpeed=%u GameLogicFps=%u r=%u c_cur=%u c_diff=%ums e_diff=%u ms'
  67b40f:	mov    edi,0x4
  67b414:	mov    eax,0x0
  67b419:	call   0xf6029c
  67b41e:	mov    DWORD PTR [rbp-0x20],0x1
  67b425:	mov    eax,DWORD PTR [rbp-0x1c]
  67b428:	mov    DWORD PTR [rip+0x202f6c2],eax        # 0x26aaaf0
  67b42e:	mov    eax,DWORD PTR [rbp-0x24]
  67b431:	mov    DWORD PTR [rip+0x202f6bd],eax        # 0x26aaaf4
  67b437:	mov    eax,DWORD PTR [rbp-0x20]
  67b43a:	add    rsp,0x58
  67b43e:	pop    rbx
  67b43f:	leave
  67b440:	ret
  67b441:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-67b442.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000067b442 <.data+0x27b442>:
  67b442:	push   rbp
  67b443:	mov    rbp,rsp
  67b446:	push   rbx
  67b447:	sub    rsp,0x98
  67b44e:	mov    QWORD PTR [rbp-0x68],rdi
  67b452:	mov    QWORD PTR [rbp-0x70],rsi
  67b456:	mov    rax,QWORD PTR [rip+0x181306b]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b45d:	lea    rdi,[rax+0x12a9b8]
  67b464:	call   0xf6299e
  67b469:	mov    DWORD PTR [rbp-0x3c],eax
  67b46c:	mov    eax,DWORD PTR [rbp-0x3c]
  67b46f:	mov    edi,eax
  67b471:	call   0x67b2e5
  67b476:	test   eax,eax
  67b478:	setne  al
  67b47b:	test   al,al
  67b47d:	je     0x67b815
  67b483:	mov    DWORD PTR [rbp-0x60],0x0
  67b48a:	mov    DWORD PTR [rbp-0x5c],0x0
  67b491:	mov    DWORD PTR [rbp-0x58],0x0
  67b498:	mov    DWORD PTR [rbp-0x54],0x0
  67b49f:	mov    DWORD PTR [rbp-0x50],0x0
  67b4a6:	mov    DWORD PTR [rbp-0x4c],0x0
  67b4ad:	call   0x44add8 ; 0x44add8 clock@plt
  67b4b2:	mov    DWORD PTR [rbp-0x38],eax
  67b4b5:	mov    rax,QWORD PTR [rbp-0x70]
  67b4b9:	mov    DWORD PTR [rax],0x0
  67b4bf:	mov    rax,QWORD PTR [rip+0x1813002]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b4c6:	mov    eax,DWORD PTR [rax+0x1c]
  67b4c9:	lea    edx,[rax+0x1]
  67b4cc:	mov    rax,QWORD PTR [rip+0x1812ff5]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b4d3:	mov    DWORD PTR [rax+0x1c],edx
  67b4d6:	mov    rax,QWORD PTR [rip+0x1812feb]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b4dd:	mov    ecx,DWORD PTR [rax+0x1c]
  67b4e0:	mov    edx,0x50e89cc3
  67b4e5:	mov    eax,ecx
  67b4e7:	imul   edx
  67b4e9:	sar    edx,0xa
  67b4ec:	mov    eax,ecx
  67b4ee:	sar    eax,0x1f
  67b4f1:	mov    ebx,edx
  67b4f3:	sub    ebx,eax
  67b4f5:	mov    eax,ebx
  67b4f7:	imul   eax,eax,0xca8
  67b4fd:	mov    edx,ecx
  67b4ff:	sub    edx,eax
  67b501:	mov    eax,edx
  67b503:	test   eax,eax
  67b505:	jne    0x67b529
  67b507:	mov    rax,QWORD PTR [rip+0x1812fba]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b50e:	mov    eax,DWORD PTR [rax+0x1c]
  67b511:	mov    edx,eax
  67b513:	lea    rsi,[rip+0xd32593]        # 0x13adaad ; 0x13adaad '[Frame debug] Frame %u'
  67b51a:	mov    edi,0x6
  67b51f:	mov    eax,0x0
  67b524:	call   0xf6029c
  67b529:	mov    eax,DWORD PTR [rbp-0x3c]
  67b52c:	mov    DWORD PTR [rbp-0x34],eax
  67b52f:	call   0x44add8 ; 0x44add8 clock@plt
  67b534:	mov    DWORD PTR [rbp-0x30],eax
  67b537:	mov    eax,DWORD PTR [rip+0x202f5a3]        # 0x26aaae0
  67b53d:	mov    edx,DWORD PTR [rbp-0x34]
  67b540:	mov    ecx,edx
  67b542:	sub    ecx,eax
  67b544:	mov    eax,ecx
  67b546:	mov    DWORD PTR [rbp-0x2c],eax
  67b549:	mov    eax,DWORD PTR [rip+0x202f595]        # 0x26aaae4
  67b54f:	mov    edx,DWORD PTR [rbp-0x30]
  67b552:	mov    ebx,edx
  67b554:	sub    ebx,eax
  67b556:	mov    eax,ebx
  67b558:	mov    DWORD PTR [rbp-0x28],eax
  67b55b:	mov    eax,DWORD PTR [rbp-0x34]
  67b55e:	mov    DWORD PTR [rip+0x202f57c],eax        # 0x26aaae0
  67b564:	mov    eax,DWORD PTR [rbp-0x30]
  67b567:	mov    DWORD PTR [rip+0x202f577],eax        # 0x26aaae4
  67b56d:	mov    rax,QWORD PTR [rip+0x1812f54]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b574:	mov    edx,DWORD PTR [rax+0x1c]
  67b577:	mov    rax,QWORD PTR [rip+0x1812f4a]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b57e:	mov    eax,DWORD PTR [rax+0x18]
  67b581:	mov    ecx,edx
  67b583:	sub    ecx,eax
  67b585:	mov    eax,ecx
  67b587:	cmp    eax,0xb3
  67b58c:	jle    0x67b62d
  67b592:	mov    rax,QWORD PTR [rip+0x1812f2f]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b599:	mov    edx,DWORD PTR [rax+0x1c]
  67b59c:	mov    rax,QWORD PTR [rip+0x1812f25]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b5a3:	mov    eax,DWORD PTR [rax+0x18]
  67b5a6:	mov    ebx,edx
  67b5a8:	sub    ebx,eax
  67b5aa:	mov    eax,ebx
  67b5ac:	imul   eax,eax,0x3e8
  67b5b2:	mov    rdx,QWORD PTR [rip+0x1812f0f]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b5b9:	mov    edx,DWORD PTR [rdx+0x14]
  67b5bc:	mov    ecx,DWORD PTR [rbp-0x3c]
  67b5bf:	mov    ebx,ecx
  67b5c1:	sub    ebx,edx
  67b5c3:	mov    edx,ebx
  67b5c5:	mov    DWORD PTR [rbp-0x74],edx
  67b5c8:	mov    edx,eax
  67b5ca:	sar    edx,0x1f
  67b5cd:	idiv   DWORD PTR [rbp-0x74]
  67b5d0:	mov    edx,eax
  67b5d2:	mov    rax,QWORD PTR [rip+0x1812eef]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b5d9:	mov    DWORD PTR [rax+0x12ef04],edx
  67b5df:	mov    rax,QWORD PTR [rip+0x1812ee2]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b5e6:	mov    edx,DWORD PTR [rax+0x1c]
  67b5e9:	mov    rax,QWORD PTR [rip+0x1812ed8]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b5f0:	mov    DWORD PTR [rax+0x18],edx
  67b5f3:	mov    edx,DWORD PTR [rbp-0x3c]
  67b5f6:	mov    rax,QWORD PTR [rip+0x1812ecb]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b5fd:	mov    DWORD PTR [rax+0x14],edx
  67b600:	mov    rax,QWORD PTR [rip+0x1812ec1]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b607:	mov    edx,DWORD PTR [rax+0x1c]
  67b60a:	mov    rax,QWORD PTR [rip+0x1812eb7]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b611:	mov    eax,DWORD PTR [rax+0x20]
  67b614:	mov    ecx,edx
  67b616:	sub    ecx,eax
  67b618:	mov    eax,ecx
  67b61a:	cmp    eax,0xfd1f
  67b61f:	jle    0x67b62d
  67b621:	mov    rax,QWORD PTR [rbp-0x68]
  67b625:	mov    rdi,rax
  67b628:	call   0x67df64
  67b62d:	call   0x44add8 ; 0x44add8 clock@plt
  67b632:	sub    eax,DWORD PTR [rbp-0x38]
  67b635:	mov    DWORD PTR [rbp-0x5c],eax
  67b638:	call   0x8d5ce0
  67b63d:	call   0x44add8 ; 0x44add8 clock@plt
  67b642:	sub    eax,DWORD PTR [rbp-0x38]
  67b645:	mov    DWORD PTR [rbp-0x58],eax
  67b648:	mov    rax,QWORD PTR [rip+0x1812e79]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b64f:	lea    rdi,[rax+0x12a9b8]
  67b656:	call   0xf6299e
  67b65b:	mov    DWORD PTR [rbp-0x24],eax
  67b65e:	mov    rax,QWORD PTR [rip+0x1812903]        # 0x1e8df68 ; 0x1e8df68 GOT g_SubWorldSet => 0x210e300
  67b665:	mov    rdi,rax
  67b668:	call   0x6e8744
  67b66d:	call   0x44add8 ; 0x44add8 clock@plt
  67b672:	sub    eax,DWORD PTR [rbp-0x38]
  67b675:	mov    DWORD PTR [rbp-0x54],eax
  67b678:	mov    rax,QWORD PTR [rip+0x1812e49]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b67f:	lea    rdi,[rax+0x12a9b8]
  67b686:	call   0xf6299e
  67b68b:	mov    DWORD PTR [rbp-0x20],eax
  67b68e:	mov    rax,QWORD PTR [rip+0x18128d3]        # 0x1e8df68 ; 0x1e8df68 GOT g_SubWorldSet => 0x210e300
  67b695:	mov    rdi,rax
  67b698:	call   0x6e7f4e
  67b69d:	call   0x44add8 ; 0x44add8 clock@plt
  67b6a2:	sub    eax,DWORD PTR [rbp-0x38]
  67b6a5:	mov    DWORD PTR [rbp-0x50],eax
  67b6a8:	mov    edi,0x4
  67b6ad:	call   0x683df4
  67b6b2:	test   eax,eax
  67b6b4:	setne  al
  67b6b7:	test   al,al
  67b6b9:	je     0x67b6ff
  67b6bb:	mov    rax,QWORD PTR [rip+0x1812e06]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b6c2:	lea    rdi,[rax+0x12a9b8]
  67b6c9:	call   0xf6299e
  67b6ce:	mov    DWORD PTR [rbp-0x18],eax
  67b6d1:	mov    eax,DWORD PTR [rbp-0x20]
  67b6d4:	mov    edx,DWORD PTR [rbp-0x18]
  67b6d7:	sub    edx,eax
  67b6d9:	mov    eax,DWORD PTR [rbp-0x24]
  67b6dc:	mov    ecx,DWORD PTR [rbp-0x20]
  67b6df:	mov    ebx,ecx
  67b6e1:	sub    ebx,eax
  67b6e3:	mov    eax,ebx
  67b6e5:	mov    ecx,edx
  67b6e7:	mov    edx,eax
  67b6e9:	lea    rsi,[rip+0xd323d8]        # 0x13adac8 ; 0x13adac8 '[SubWorld] MsgLoop:%d MainLoop:%d.'
  67b6f0:	mov    edi,0x6
  67b6f5:	mov    eax,0x0
  67b6fa:	call   0xf6029c
  67b6ff:	call   0xce0a56
  67b704:	mov    rdx,QWORD PTR [rax]
  67b707:	add    rdx,0x10
  67b70b:	mov    rdx,QWORD PTR [rdx]
  67b70e:	mov    rdi,rax
  67b711:	call   rdx
  67b713:	mov    rax,QWORD PTR [rip+0x1812dae]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b71a:	lea    rdi,[rax+0x1a2f38]
  67b721:	call   0xb70360
  67b726:	mov    rax,QWORD PTR [rip+0x1812d9b]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b72d:	mov    eax,DWORD PTR [rax+0x1c]
  67b730:	mov    ebx,eax
  67b732:	call   0xcf7d2a
  67b737:	mov    esi,ebx
  67b739:	mov    rdi,rax
  67b73c:	call   0xcf96fe
  67b741:	mov    rax,QWORD PTR [rip+0x1812d80]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b748:	mov    eax,DWORD PTR [rax+0x1c]
  67b74b:	mov    ebx,eax
  67b74d:	call   0xc8d948
  67b752:	mov    esi,ebx
  67b754:	mov    rdi,rax
  67b757:	call   0xc8d8ee
  67b75c:	call   0x44add8 ; 0x44add8 clock@plt
  67b761:	sub    eax,DWORD PTR [rbp-0x38]
  67b764:	mov    DWORD PTR [rbp-0x4c],eax
  67b767:	call   0x44add8 ; 0x44add8 clock@plt
  67b76c:	mov    DWORD PTR [rbp-0x1c],eax
  67b76f:	mov    eax,DWORD PTR [rbp-0x38]
  67b772:	mov    edx,DWORD PTR [rbp-0x1c]
  67b775:	mov    ecx,edx
  67b777:	sub    ecx,eax
  67b779:	mov    eax,ecx
  67b77b:	cmp    eax,0xf4240
  67b780:	jbe    0x67b81f
  67b786:	mov    DWORD PTR [rbp-0x14],0x5
  67b78d:	jmp    0x67b7b4
  67b78f:	mov    ecx,DWORD PTR [rbp-0x14]
  67b792:	mov    eax,DWORD PTR [rbp-0x14]
  67b795:	cdqe
  67b797:	mov    edx,DWORD PTR [rbp+rax*4-0x60]
  67b79b:	mov    eax,DWORD PTR [rbp-0x14]
  67b79e:	sub    eax,0x1
  67b7a1:	cdqe
  67b7a3:	mov    eax,DWORD PTR [rbp+rax*4-0x60]
  67b7a7:	sub    edx,eax
  67b7a9:	movsxd rax,ecx
  67b7ac:	mov    DWORD PTR [rbp+rax*4-0x60],edx
  67b7b0:	sub    DWORD PTR [rbp-0x14],0x1
  67b7b4:	cmp    DWORD PTR [rbp-0x14],0x0
  67b7b8:	setg   al
  67b7bb:	test   al,al
  67b7bd:	jne    0x67b78f
  67b7bf:	mov    esi,DWORD PTR [rbp-0x4c]
  67b7c2:	mov    ebx,DWORD PTR [rbp-0x50]
  67b7c5:	mov    ecx,DWORD PTR [rbp-0x54]
  67b7c8:	mov    edx,DWORD PTR [rbp-0x58]
  67b7cb:	mov    edi,DWORD PTR [rbp-0x5c]
  67b7ce:	mov    eax,DWORD PTR [rbp-0x38]
  67b7d1:	mov    r8d,DWORD PTR [rbp-0x1c]
  67b7d5:	sub    r8d,eax
  67b7d8:	mov    rax,QWORD PTR [rip+0x1812ce9]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b7df:	mov    eax,DWORD PTR [rax+0x1c]
  67b7e2:	mov    DWORD PTR [rsp+0x18],esi
  67b7e6:	mov    DWORD PTR [rsp+0x10],ebx
  67b7ea:	mov    DWORD PTR [rsp+0x8],ecx
  67b7ee:	mov    DWORD PTR [rsp],edx
  67b7f1:	mov    r9d,edi
  67b7f4:	lea    rcx,[rip+0xd322f0]        # 0x13adaeb ; 0x13adaeb 'KCoreServerShell::Breathe'
  67b7fb:	mov    edx,eax
  67b7fd:	lea    rsi,[rip+0xd32304]        # 0x13adb08 ; 0x13adb08 '[Frame %u][%s]  cost too much time[%u] Step cost[%u %u %u %u %u]'
  67b804:	mov    edi,0x4
  67b809:	mov    eax,0x0
  67b80e:	call   0xf6029c
  67b813:	jmp    0x67b81f
  67b815:	mov    rax,QWORD PTR [rbp-0x70]
  67b819:	mov    DWORD PTR [rax],0x1
  67b81f:	mov    rax,QWORD PTR [rip+0x1812ca2]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67b826:	mov    eax,DWORD PTR [rax+0x1c]
  67b829:	add    rsp,0x98
  67b830:	pop    rbx
  67b831:	leave
  67b832:	ret
  67b833:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-67bab8.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000067bab8 <.data+0x27bab8>:
  67bab8:	push   rbp
  67bab9:	mov    rbp,rsp
  67babc:	sub    rsp,0x20
  67bac0:	mov    QWORD PTR [rbp-0x18],rdi
  67bac4:	mov    rax,QWORD PTR [rip+0x18129fd]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67bacb:	lea    rdi,[rax+0x130a38]
  67bad2:	call   0x4f23a8
  67bad7:	mov    QWORD PTR [rbp-0x8],rax
  67badb:	cmp    QWORD PTR [rbp-0x8],0x0
  67bae0:	je     0x67bafd
  67bae2:	mov    rax,QWORD PTR [rbp-0x8]
  67bae6:	mov    eax,DWORD PTR [rax+0x18]
  67bae9:	mov    DWORD PTR [rbp-0xc],eax
  67baec:	mov    rax,QWORD PTR [rbp-0x8]
  67baf0:	mov    rdi,rax
  67baf3:	call   0x4f2344
  67baf8:	mov    eax,DWORD PTR [rbp-0xc]
  67bafb:	jmp    0x67bb02
  67bafd:	mov    eax,0x0
  67bb02:	leave
  67bb03:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-67bb04.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000067bb04 <.data+0x27bb04>:
  67bb04:	push   rbp
  67bb05:	mov    rbp,rsp
  67bb08:	sub    rsp,0x20
  67bb0c:	mov    QWORD PTR [rbp-0x18],rdi
  67bb10:	mov    DWORD PTR [rbp-0x4],0xffffffff
  67bb17:	mov    rax,QWORD PTR [rip+0x18129aa]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67bb1e:	lea    rdi,[rax+0x1a2f28]
  67bb25:	call   0x5d7f3c
  67bb2a:	xor    eax,0x1
  67bb2d:	test   al,al
  67bb2f:	je     0x67bb5c
  67bb31:	mov    rax,QWORD PTR [rip+0x1812990]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67bb38:	lea    rdi,[rax+0x1a2f28]
  67bb3f:	call   0x68413c
  67bb44:	mov    eax,DWORD PTR [rax]
  67bb46:	mov    DWORD PTR [rbp-0x4],eax
  67bb49:	mov    rax,QWORD PTR [rip+0x1812978]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67bb50:	lea    rdi,[rax+0x1a2f28]
  67bb57:	call   0x684166
  67bb5c:	mov    eax,DWORD PTR [rbp-0x4]
  67bb5f:	leave
  67bb60:	ret
  67bb61:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-67df64.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000067df64 <.data+0x27df64>:
  67df64:	push   rbp
  67df65:	mov    rbp,rsp
  67df68:	sub    rsp,0x10
  67df6c:	mov    QWORD PTR [rbp-0x8],rdi
  67df70:	mov    rax,QWORD PTR [rip+0x1810551]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67df77:	mov    edx,DWORD PTR [rax+0x1c]
  67df7a:	mov    rax,QWORD PTR [rip+0x1810547]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67df81:	mov    DWORD PTR [rax+0x20],edx
  67df84:	mov    rax,QWORD PTR [rip+0x181053d]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67df8b:	mov    DWORD PTR [rax+0x14],0x0
  67df92:	mov    rax,QWORD PTR [rip+0x181052f]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67df99:	lea    rdi,[rax+0x12a9b8]
  67dfa0:	call   0xf6297a
  67dfa5:	mov    rax,QWORD PTR [rip+0x181051c]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  67dfac:	lea    rdi,[rax+0x12a9b8]
  67dfb3:	call   0xf6295a
  67dfb8:	leave
  67dfb9:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-68413c.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000068413c <.data+0x28413c>:
  68413c:	push   rbp
  68413d:	mov    rbp,rsp
  684140:	sub    rsp,0x20
  684144:	mov    QWORD PTR [rbp-0x18],rdi
  684148:	mov    rax,QWORD PTR [rbp-0x18]
  68414c:	mov    rdi,rax
  68414f:	call   0x4f4a00
  684154:	mov    QWORD PTR [rbp-0x10],rax
  684158:	lea    rax,[rbp-0x10]
  68415c:	mov    rdi,rax
  68415f:	call   0x4f4a9e
  684164:	leave
  684165:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-684166.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000684166 <.data+0x284166>:
  684166:	push   rbp
  684167:	mov    rbp,rsp
  68416a:	sub    rsp,0x10
  68416e:	mov    QWORD PTR [rbp-0x8],rdi
  684172:	mov    rax,QWORD PTR [rbp-0x8]
  684176:	mov    rdi,rax
  684179:	call   0x4f4a00
  68417e:	mov    rdx,rax
  684181:	mov    rax,QWORD PTR [rbp-0x8]
  684185:	mov    rsi,rdx
  684188:	mov    rdi,rax
  68418b:	call   0x6843ae
  684190:	leave
  684191:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-6843ae.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006843ae <.data+0x2843ae>:
  6843ae:	push   rbp
  6843af:	mov    rbp,rsp
  6843b2:	push   r12
  6843b4:	push   rbx
  6843b5:	sub    rsp,0x20
  6843b9:	mov    QWORD PTR [rbp-0x28],rdi
  6843bd:	mov    QWORD PTR [rbp-0x30],rsi
  6843c1:	mov    rax,QWORD PTR [rbp-0x30]
  6843c5:	mov    rdi,rax
  6843c8:	call   0x44b368 ; 0x44b368 _ZNSt15_List_node_base6unhookEv@plt
  6843cd:	mov    rax,QWORD PTR [rbp-0x30]
  6843d1:	mov    QWORD PTR [rbp-0x18],rax
  6843d5:	mov    rax,QWORD PTR [rbp-0x18]
  6843d9:	lea    rbx,[rax+0x10]
  6843dd:	mov    rdx,QWORD PTR [rbp-0x28]
  6843e1:	lea    rax,[rbp-0x19]
  6843e5:	mov    rsi,rdx
  6843e8:	mov    rdi,rax
  6843eb:	call   0x4c09da
  6843f0:	lea    rax,[rbp-0x19]
  6843f4:	mov    rsi,rbx
  6843f7:	mov    rdi,rax
  6843fa:	call   0x4c0a16
  6843ff:	jmp    0x684420
  684401:	mov    ebx,edx
  684403:	mov    r12,rax
  684406:	lea    rax,[rbp-0x19]
  68440a:	mov    rdi,rax
  68440d:	call   0x4be118
  684412:	mov    rax,r12
  684415:	movsxd rdx,ebx
  684418:	mov    rdi,rax
  68441b:	call   0x44b828 ; 0x44b828 _Unwind_Resume@plt
  684420:	lea    rax,[rbp-0x19]
  684424:	mov    rdi,rax
  684427:	call   0x4be118
  68442c:	mov    rax,QWORD PTR [rbp-0x28]
  684430:	mov    rdx,QWORD PTR [rbp-0x18]
  684434:	mov    rsi,rdx
  684437:	mov    rdi,rax
  68443a:	call   0x4c0a24
  68443f:	add    rsp,0x20
  684443:	pop    rbx
  684444:	pop    r12
  684446:	leave
  684447:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-69b9ec.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000069b9ec <.data+0x29b9ec>:
  69b9ec:	push   rbp
  69b9ed:	mov    rbp,rsp
  69b9f0:	mov    QWORD PTR [rbp-0x8],rdi
  69b9f4:	mov    rax,QWORD PTR [rbp-0x8]
  69b9f8:	mov    eax,DWORD PTR [rax+0x1f80]
  69b9fe:	leave
  69b9ff:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-6ce6a4.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006ce6a4 <.data+0x2ce6a4>:
  6ce6a4:	push   rbp
  6ce6a5:	mov    rbp,rsp
  6ce6a8:	push   rbx
  6ce6a9:	sub    rsp,0x78
  6ce6ad:	mov    QWORD PTR [rbp-0x78],rdi
  6ce6b1:	mov    DWORD PTR [rbp-0x7c],esi
  6ce6b4:	mov    QWORD PTR [rbp-0x70],0x0
  6ce6bc:	mov    QWORD PTR [rbp-0x68],0x0
  6ce6c4:	mov    DWORD PTR [rbp-0x5c],0x0
  6ce6cb:	mov    QWORD PTR [rbp-0x58],0x0
  6ce6d3:	mov    rax,QWORD PTR [rbp-0x78]
  6ce6d7:	add    rax,0x8
  6ce6db:	mov    rdi,rax
  6ce6de:	call   0x4f23a8
  6ce6e3:	mov    QWORD PTR [rbp-0x70],rax
  6ce6e7:	jmp    0x6ce9a3
  6ce6ec:	mov    rax,QWORD PTR [rbp-0x70]
  6ce6f0:	mov    rdi,rax
  6ce6f3:	call   0x4f230c
  6ce6f8:	mov    QWORD PTR [rbp-0x68],rax
  6ce6fc:	mov    rax,QWORD PTR [rbp-0x70]
  6ce700:	mov    eax,DWORD PTR [rax+0x18]
  6ce703:	mov    DWORD PTR [rbp-0x3c],eax
  6ce706:	mov    rax,QWORD PTR [rip+0x17bfdbb]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6ce70d:	mov    rax,QWORD PTR [rax+0x12a9e8]
  6ce714:	mov    edx,DWORD PTR [rbp-0x3c]
  6ce717:	mov    esi,edx
  6ce719:	mov    rdi,rax
  6ce71c:	call   0x4bb42e
  6ce721:	mov    QWORD PTR [rbp-0x58],rax
  6ce725:	mov    rax,QWORD PTR [rbp-0x58]
  6ce729:	mov    rdi,rax
  6ce72c:	call   0x4b9eee
  6ce731:	test   eax,eax
  6ce733:	jne    0x6ce763
  6ce735:	mov    rax,QWORD PTR [rbp-0x58]
  6ce739:	mov    eax,DWORD PTR [rax+0x1840]
  6ce73f:	cmp    eax,0xffffffff
  6ce742:	je     0x6ce763
  6ce744:	mov    rax,QWORD PTR [rbp-0x58]
  6ce748:	mov    edx,DWORD PTR [rax+0x1840]
  6ce74e:	mov    rax,QWORD PTR [rip+0x17bfd73]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6ce755:	mov    eax,DWORD PTR [rax+0x1c]
  6ce758:	cmp    edx,eax
  6ce75a:	jge    0x6ce763
  6ce75c:	mov    eax,0x1
  6ce761:	jmp    0x6ce768
  6ce763:	mov    eax,0x0
  6ce768:	test   al,al
  6ce76a:	je     0x6ce88b
  6ce770:	mov    rax,QWORD PTR [rbp-0x58]
  6ce774:	mov    eax,DWORD PTR [rax+0x15c]
  6ce77a:	cmp    eax,0xd
  6ce77d:	jne    0x6ce793
  6ce77f:	mov    eax,DWORD PTR [rbp-0x3c]
  6ce782:	mov    esi,eax
  6ce784:	mov    rax,QWORD PTR [rip+0x17bf195]        # 0x1e8d920 ; 0x1e8d920 GOT g_SkillManager => 0x274d3e0
  6ce78b:	mov    rdi,rax
  6ce78e:	call   0x94f796
  6ce793:	mov    rax,QWORD PTR [rbp-0x58]
  6ce797:	mov    rdi,rax
  6ce79a:	call   0x5cf376
  6ce79f:	mov    rax,QWORD PTR [rbp-0x58]
  6ce7a3:	mov    eax,DWORD PTR [rax+0x15c]
  6ce7a9:	cmp    eax,0x7
  6ce7ac:	jne    0x6ce86c
  6ce7b2:	mov    rax,QWORD PTR [rbp-0x58]
  6ce7b6:	mov    eax,DWORD PTR [rax+0xe8]
  6ce7bc:	test   eax,eax
  6ce7be:	jle    0x6ce86c
  6ce7c4:	mov    rax,QWORD PTR [rbp-0x58]
  6ce7c8:	mov    eax,DWORD PTR [rax+0x1348]
  6ce7ce:	test   eax,eax
  6ce7d0:	je     0x6ce86c
  6ce7d6:	mov    rax,QWORD PTR [rbp-0x58]
  6ce7da:	mov    edx,DWORD PTR [rax+0xe8]
  6ce7e0:	mov    rax,QWORD PTR [rip+0x17bfce1]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6ce7e7:	mov    rax,QWORD PTR [rax+0x12a9e8]
  6ce7ee:	mov    esi,edx
  6ce7f0:	mov    rdi,rax
  6ce7f3:	call   0x4bb42e
  6ce7f8:	mov    QWORD PTR [rbp-0x38],rax
  6ce7fc:	cmp    QWORD PTR [rbp-0x38],0x0
  6ce801:	je     0x6ce834
  6ce803:	mov    rax,QWORD PTR [rbp-0x38]
  6ce807:	mov    ebx,DWORD PTR [rax+0xec]
  6ce80d:	mov    rax,QWORD PTR [rbp-0x38]
  6ce811:	mov    rdi,rax
  6ce814:	call   0x4b9eca
  6ce819:	cmp    ebx,eax
  6ce81b:	jne    0x6ce834
  6ce81d:	mov    rax,QWORD PTR [rbp-0x38]
  6ce821:	mov    rdi,rax
  6ce824:	call   0x4b9eee
  6ce829:	test   eax,eax
  6ce82b:	je     0x6ce834
  6ce82d:	mov    eax,0x1
  6ce832:	jmp    0x6ce839
  6ce834:	mov    eax,0x0
  6ce839:	test   al,al
  6ce83b:	je     0x6ce86c
  6ce83d:	mov    rax,QWORD PTR [rbp-0x38]
  6ce841:	mov    rdi,rax
  6ce844:	call   0x5ffb94
  6ce849:	mov    QWORD PTR [rbp-0x30],rax
  6ce84d:	cmp    QWORD PTR [rbp-0x30],0x0
  6ce852:	je     0x6ce86c
  6ce854:	mov    rax,QWORD PTR [rbp-0x58]
  6ce858:	mov    edx,DWORD PTR [rax+0x1348]
  6ce85e:	mov    rax,QWORD PTR [rbp-0x30]
  6ce862:	mov    esi,edx
  6ce864:	mov    rdi,rax
  6ce867:	call   0xb2f8de
  6ce86c:	mov    eax,DWORD PTR [rbp-0x3c]
  6ce86f:	mov    edx,0x1
  6ce874:	mov    esi,eax
  6ce876:	mov    rax,QWORD PTR [rip+0x17bfc4b]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6ce87d:	lea    rdi,[rax+0x28]
  6ce881:	call   0x4ca324
  6ce886:	jmp    0x6ce99b
  6ce88b:	mov    rax,QWORD PTR [rbp-0x78]
  6ce88f:	mov    eax,DWORD PTR [rax+0x1f70]
  6ce895:	mov    edx,eax
  6ce897:	shr    edx,0x1f
  6ce89a:	lea    eax,[rdx+rax*1]
  6ce89d:	sar    eax,1
  6ce89f:	cmp    eax,DWORD PTR [rbp-0x5c]
  6ce8a2:	jne    0x6ce98b
  6ce8a8:	mov    rax,QWORD PTR [rbp-0x78]
  6ce8ac:	mov    eax,DWORD PTR [rax+0x1f70]
  6ce8b2:	and    eax,0x1
  6ce8b5:	test   al,al
  6ce8b7:	je     0x6ce98b
  6ce8bd:	mov    rax,QWORD PTR [rbp-0x58]
  6ce8c1:	add    rax,0x1c0
  6ce8c7:	mov    esi,0xc1
  6ce8cc:	mov    rdi,rax
  6ce8cf:	call   0x4d483a
  6ce8d4:	and    eax,0x2
  6ce8d7:	test   eax,eax
  6ce8d9:	jne    0x6ce938
  6ce8db:	mov    rax,QWORD PTR [rbp-0x58]
  6ce8df:	mov    rdi,rax
  6ce8e2:	call   0x4b9eee
  6ce8e7:	test   eax,eax
  6ce8e9:	jne    0x6ce931
  6ce8eb:	mov    rax,QWORD PTR [rbp-0x58]
  6ce8ef:	mov    esi,0x5
  6ce8f4:	mov    rdi,rax
  6ce8f7:	call   0x4d4906
  6ce8fc:	test   eax,eax
  6ce8fe:	jne    0x6ce915
  6ce900:	mov    rax,QWORD PTR [rbp-0x58]
  6ce904:	mov    esi,0x6
  6ce909:	mov    rdi,rax
  6ce90c:	call   0x4d4906
  6ce911:	test   eax,eax
  6ce913:	je     0x6ce931
  6ce915:	mov    rax,QWORD PTR [rbp-0x58]
  6ce919:	mov    eax,DWORD PTR [rax+0x1358]
  6ce91f:	test   eax,eax
  6ce921:	jg     0x6ce938
  6ce923:	mov    rax,QWORD PTR [rbp-0x58]
  6ce927:	mov    eax,DWORD PTR [rax+0x135c]
  6ce92d:	test   eax,eax
  6ce92f:	jg     0x6ce938
  6ce931:	mov    eax,0x1
  6ce936:	jmp    0x6ce93d
  6ce938:	mov    eax,0x0
  6ce93d:	test   al,al
  6ce93f:	je     0x6ce98b
  6ce941:	mov    rax,QWORD PTR [rbp-0x58]
  6ce945:	mov    eax,DWORD PTR [rax+0x15c]
  6ce94b:	cmp    eax,0xe
  6ce94e:	jne    0x6ce96c
  6ce950:	mov    rax,QWORD PTR [rbp-0x58]
  6ce954:	mov    rsi,rax
  6ce957:	mov    rax,QWORD PTR [rip+0x17be08a]        # 0x1e8c9e8 ; 0x1e8c9e8 GOT g_GlobalFunction => 0x210aec0
  6ce95e:	lea    rdi,[rax+0x2950]
  6ce965:	call   0x64acea
  6ce96a:	jmp    0x6ce98b
  6ce96c:	mov    rax,QWORD PTR [rbp-0x58]
  6ce970:	mov    edx,0xffffffff
  6ce975:	mov    rsi,rax
  6ce978:	mov    rax,QWORD PTR [rip+0x17be069]        # 0x1e8c9e8 ; 0x1e8c9e8 GOT g_GlobalFunction => 0x210aec0
  6ce97f:	lea    rdi,[rax+0x2950]
  6ce986:	call   0x64a1ae
  6ce98b:	mov    rax,QWORD PTR [rbp-0x58]
  6ce98f:	mov    rdi,rax
  6ce992:	call   0x5aa094
  6ce997:	add    DWORD PTR [rbp-0x5c],0x1
  6ce99b:	mov    rax,QWORD PTR [rbp-0x68]
  6ce99f:	mov    QWORD PTR [rbp-0x70],rax
  6ce9a3:	cmp    QWORD PTR [rbp-0x70],0x0
  6ce9a8:	setne  al
  6ce9ab:	test   al,al
  6ce9ad:	jne    0x6ce6ec
  6ce9b3:	mov    rax,QWORD PTR [rbp-0x78]
  6ce9b7:	mov    eax,DWORD PTR [rax+0x1f70]
  6ce9bd:	lea    edx,[rax+0x1]
  6ce9c0:	mov    rax,QWORD PTR [rbp-0x78]
  6ce9c4:	mov    DWORD PTR [rax+0x1f70],edx
  6ce9ca:	mov    rax,QWORD PTR [rbp-0x78]
  6ce9ce:	mov    ebx,DWORD PTR [rax+0x1f70]
  6ce9d4:	mov    rax,QWORD PTR [rbp-0x78]
  6ce9d8:	add    rax,0x8
  6ce9dc:	mov    rdi,rax
  6ce9df:	call   0x52c52c
  6ce9e4:	add    eax,eax
  6ce9e6:	cmp    ebx,eax
  6ce9e8:	setge  al
  6ce9eb:	test   al,al
  6ce9ed:	je     0x6ce9fd
  6ce9ef:	mov    rax,QWORD PTR [rbp-0x78]
  6ce9f3:	mov    DWORD PTR [rax+0x1f70],0x0
  6ce9fd:	mov    DWORD PTR [rbp-0x5c],0x0
  6cea04:	mov    DWORD PTR [rbp-0x50],0x0
  6cea0b:	mov    rax,QWORD PTR [rbp-0x78]
  6cea0f:	add    rax,0x38
  6cea13:	mov    rdi,rax
  6cea16:	call   0x4f23a8
  6cea1b:	mov    QWORD PTR [rbp-0x70],rax
  6cea1f:	jmp    0x6ceb2a
  6cea24:	mov    rax,QWORD PTR [rbp-0x70]
  6cea28:	mov    rdi,rax
  6cea2b:	call   0x4f230c
  6cea30:	mov    QWORD PTR [rbp-0x68],rax
  6cea34:	mov    rax,QWORD PTR [rbp-0x70]
  6cea38:	mov    eax,DWORD PTR [rax+0x18]
  6cea3b:	mov    DWORD PTR [rbp-0x24],eax
  6cea3e:	mov    rax,QWORD PTR [rip+0x17bfa83]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6cea45:	mov    rax,QWORD PTR [rax+0x12a9e8]
  6cea4c:	mov    edx,DWORD PTR [rbp-0x24]
  6cea4f:	mov    esi,edx
  6cea51:	mov    rdi,rax
  6cea54:	call   0x4bb42e
  6cea59:	mov    QWORD PTR [rbp-0x58],rax
  6cea5d:	mov    rax,QWORD PTR [rbp-0x58]
  6cea61:	mov    eax,DWORD PTR [rax+0x1840]
  6cea67:	cmp    eax,0xffffffff
  6cea6a:	je     0x6ceaac
  6cea6c:	mov    rax,QWORD PTR [rbp-0x58]
  6cea70:	mov    edx,DWORD PTR [rax+0x1840]
  6cea76:	mov    rax,QWORD PTR [rip+0x17bfa4b]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6cea7d:	mov    eax,DWORD PTR [rax+0x1c]
  6cea80:	cmp    edx,eax
  6cea82:	jge    0x6ceaac
  6cea84:	mov    rax,QWORD PTR [rbp-0x58]
  6cea88:	mov    rdi,rax
  6cea8b:	call   0x5cf376
  6cea90:	mov    eax,DWORD PTR [rbp-0x24]
  6cea93:	mov    edx,0x1
  6cea98:	mov    esi,eax
  6cea9a:	mov    rax,QWORD PTR [rip+0x17bfa27]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6ceaa1:	lea    rdi,[rax+0x28]
  6ceaa5:	call   0x4ca324
  6ceaaa:	jmp    0x6ceb22
  6ceaac:	mov    rax,QWORD PTR [rbp-0x78]
  6ceab0:	mov    eax,DWORD PTR [rax+0x1f74]
  6ceab6:	cmp    eax,DWORD PTR [rbp-0x5c]
  6ceab9:	jne    0x6cead5
  6ceabb:	mov    rax,QWORD PTR [rbp-0x58]
  6ceabf:	mov    rsi,rax
  6ceac2:	mov    rax,QWORD PTR [rip+0x17bdf1f]        # 0x1e8c9e8 ; 0x1e8c9e8 GOT g_GlobalFunction => 0x210aec0
  6ceac9:	lea    rdi,[rax+0x2950]
  6cead0:	call   0x64abac
  6cead5:	cmp    DWORD PTR [rbp-0x50],0x63
  6cead9:	jg     0x6ceb07
  6ceadb:	mov    rax,QWORD PTR [rbp-0x58]
  6ceadf:	mov    eax,DWORD PTR [rax+0x1340]
  6ceae5:	test   eax,eax
  6ceae7:	jg     0x6ceb07
  6ceae9:	mov    rax,QWORD PTR [rbp-0x58]
  6ceaed:	mov    rdi,rax
  6ceaf0:	call   0x5aa094
  6ceaf5:	mov    rax,QWORD PTR [rbp-0x58]
  6ceaf9:	mov    DWORD PTR [rax+0x1340],0x12
  6ceb03:	add    DWORD PTR [rbp-0x50],0x1
  6ceb07:	mov    rax,QWORD PTR [rbp-0x58]
  6ceb0b:	mov    eax,DWORD PTR [rax+0x1340]
  6ceb11:	lea    edx,[rax-0x1]
  6ceb14:	mov    rax,QWORD PTR [rbp-0x58]
  6ceb18:	mov    DWORD PTR [rax+0x1340],edx
  6ceb1e:	add    DWORD PTR [rbp-0x5c],0x1
  6ceb22:	mov    rax,QWORD PTR [rbp-0x68]
  6ceb26:	mov    QWORD PTR [rbp-0x70],rax
  6ceb2a:	cmp    QWORD PTR [rbp-0x70],0x0
  6ceb2f:	setne  al
  6ceb32:	test   al,al
  6ceb34:	jne    0x6cea24
  6ceb3a:	mov    DWORD PTR [rbp-0x50],0x0
  6ceb41:	mov    rax,QWORD PTR [rbp-0x78]
  6ceb45:	mov    eax,DWORD PTR [rax+0x1f74]
  6ceb4b:	lea    edx,[rax+0x1]
  6ceb4e:	mov    rax,QWORD PTR [rbp-0x78]
  6ceb52:	mov    DWORD PTR [rax+0x1f74],edx
  6ceb58:	mov    rax,QWORD PTR [rbp-0x78]
  6ceb5c:	mov    ebx,DWORD PTR [rax+0x1f74]
  6ceb62:	mov    rax,QWORD PTR [rbp-0x78]
  6ceb66:	add    rax,0x38
  6ceb6a:	mov    rdi,rax
  6ceb6d:	call   0x52c52c
  6ceb72:	cmp    ebx,eax
  6ceb74:	setge  al
  6ceb77:	test   al,al
  6ceb79:	je     0x6ceb89
  6ceb7b:	mov    rax,QWORD PTR [rbp-0x78]
  6ceb7f:	mov    DWORD PTR [rax+0x1f74],0x0
  6ceb89:	mov    DWORD PTR [rbp-0x5c],0x0
  6ceb90:	mov    rax,QWORD PTR [rip+0x17bf931]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6ceb97:	lea    rdi,[rax+0x12a9b8]
  6ceb9e:	call   0xf6299e
  6ceba3:	mov    DWORD PTR [rbp-0x4c],eax
  6ceba6:	mov    rax,QWORD PTR [rbp-0x78]
  6cebaa:	add    rax,0x68
  6cebae:	mov    rdi,rax
  6cebb1:	call   0x4f23a8
  6cebb6:	mov    QWORD PTR [rbp-0x70],rax
  6cebba:	jmp    0x6cec5b
  6cebbf:	mov    rax,QWORD PTR [rbp-0x70]
  6cebc3:	mov    rdi,rax
  6cebc6:	call   0x4f230c
  6cebcb:	mov    QWORD PTR [rbp-0x68],rax
  6cebcf:	mov    rax,QWORD PTR [rbp-0x78]
  6cebd3:	mov    eax,DWORD PTR [rax+0x1f78]
  6cebd9:	mov    edx,eax
  6cebdb:	shr    edx,0x1f
  6cebde:	lea    eax,[rdx+rax*1]
  6cebe1:	sar    eax,1
  6cebe3:	cmp    eax,DWORD PTR [rbp-0x5c]
  6cebe6:	jne    0x6cec24
  6cebe8:	mov    rax,QWORD PTR [rbp-0x78]
  6cebec:	mov    eax,DWORD PTR [rax+0x1f78]
  6cebf2:	and    eax,0x1
  6cebf5:	test   al,al
  6cebf7:	je     0x6cec24
  6cebf9:	mov    rax,QWORD PTR [rip+0x17bd720]        # 0x1e8c320 ; 0x1e8c320 GOT g_ObjSet => 0x29d9d60
  6cec00:	mov    rdi,rax
  6cec03:	call   0x4f2412
  6cec08:	mov    rdx,QWORD PTR [rbp-0x70]
  6cec0c:	mov    edx,DWORD PTR [rdx+0x18]
  6cec0f:	movsxd rdx,edx
  6cec12:	imul   rdx,rdx,0xf4
  6cec19:	add    rax,rdx
  6cec1c:	mov    rdi,rax
  6cec1f:	call   0x7ab584
  6cec24:	add    DWORD PTR [rbp-0x5c],0x1
  6cec28:	mov    rax,QWORD PTR [rip+0x17bd6f1]        # 0x1e8c320 ; 0x1e8c320 GOT g_ObjSet => 0x29d9d60
  6cec2f:	mov    rdi,rax
  6cec32:	call   0x4f2412
  6cec37:	mov    rdx,QWORD PTR [rbp-0x70]
  6cec3b:	mov    edx,DWORD PTR [rdx+0x18]
  6cec3e:	movsxd rdx,edx
  6cec41:	imul   rdx,rdx,0xf4
  6cec48:	add    rax,rdx
  6cec4b:	mov    rdi,rax
  6cec4e:	call   0x7aae08
  6cec53:	mov    rax,QWORD PTR [rbp-0x68]
  6cec57:	mov    QWORD PTR [rbp-0x70],rax
  6cec5b:	cmp    QWORD PTR [rbp-0x70],0x0
  6cec60:	setne  al
  6cec63:	test   al,al
  6cec65:	jne    0x6cebbf
  6cec6b:	mov    rax,QWORD PTR [rbp-0x78]
  6cec6f:	mov    eax,DWORD PTR [rax+0x1f78]
  6cec75:	lea    edx,[rax+0x1]
  6cec78:	mov    rax,QWORD PTR [rbp-0x78]
  6cec7c:	mov    DWORD PTR [rax+0x1f78],edx
  6cec82:	mov    rax,QWORD PTR [rbp-0x78]
  6cec86:	mov    ebx,DWORD PTR [rax+0x1f78]
  6cec8c:	mov    rax,QWORD PTR [rbp-0x78]
  6cec90:	add    rax,0x68
  6cec94:	mov    rdi,rax
  6cec97:	call   0x52c52c
  6cec9c:	add    eax,eax
  6cec9e:	cmp    ebx,eax
  6ceca0:	setg   al
  6ceca3:	test   al,al
  6ceca5:	je     0x6cecb5
  6ceca7:	mov    rax,QWORD PTR [rbp-0x78]
  6cecab:	mov    DWORD PTR [rax+0x1f78],0x0
  6cecb5:	mov    rax,QWORD PTR [rbp-0x78]
  6cecb9:	add    rax,0x98
  6cecbf:	mov    rdi,rax
  6cecc2:	call   0x4f23a8
  6cecc7:	mov    QWORD PTR [rbp-0x70],rax
  6ceccb:	jmp    0x6ced89
  6cecd0:	mov    rax,QWORD PTR [rbp-0x70]
  6cecd4:	mov    rdi,rax
  6cecd7:	call   0x4f230c
  6cecdc:	mov    QWORD PTR [rbp-0x68],rax
  6cece0:	mov    rax,QWORD PTR [rip+0x17bf319]        # 0x1e8e000 ; 0x1e8e000 GOT g_MissleSet => 0x26ebb60
  6cece7:	mov    rdi,rax
  6cecea:	call   0x5d78d2
  6cecef:	mov    rcx,rax
  6cecf2:	mov    rax,QWORD PTR [rbp-0x70]
  6cecf6:	mov    eax,DWORD PTR [rax+0x18]
  6cecf9:	movsxd rdx,eax
  6cecfc:	mov    rax,rdx
  6cecff:	shl    rax,0x3
  6ced03:	add    rax,rdx
  6ced06:	shl    rax,0x5
  6ced0a:	lea    rax,[rcx+rax*1]
  6ced0e:	mov    eax,DWORD PTR [rax+0x28]
  6ced11:	mov    esi,eax
  6ced13:	mov    rax,QWORD PTR [rip+0x17ba8e6]        # 0x1e89600 ; 0x1e89600 GOT g_MissleManager => 0x26cb300
  6ced1a:	mov    rdi,rax
  6ced1d:	call   0x69ba20
  6ced22:	mov    eax,DWORD PTR [rax+0x20]
  6ced25:	cmp    eax,0x1
  6ced28:	sete   al
  6ced2b:	test   al,al
  6ced2d:	je     0x6ced4b
  6ced2f:	mov    rax,QWORD PTR [rbp-0x70]
  6ced33:	mov    eax,DWORD PTR [rax+0x18]
  6ced36:	mov    esi,eax
  6ced38:	mov    rax,QWORD PTR [rip+0x17bdca9]        # 0x1e8c9e8 ; 0x1e8c9e8 GOT g_GlobalFunction => 0x210aec0
  6ced3f:	lea    rdi,[rax+0x2950]
  6ced46:	call   0x64ae3e
  6ced4b:	mov    rax,QWORD PTR [rip+0x17bf2ae]        # 0x1e8e000 ; 0x1e8e000 GOT g_MissleSet => 0x26ebb60
  6ced52:	mov    rdi,rax
  6ced55:	call   0x5d78d2
  6ced5a:	mov    rcx,rax
  6ced5d:	mov    rax,QWORD PTR [rbp-0x70]
  6ced61:	mov    eax,DWORD PTR [rax+0x18]
  6ced64:	movsxd rdx,eax
  6ced67:	mov    rax,rdx
  6ced6a:	shl    rax,0x3
  6ced6e:	add    rax,rdx
  6ced71:	shl    rax,0x5
  6ced75:	lea    rax,[rcx+rax*1]
  6ced79:	mov    rdi,rax
  6ced7c:	call   0xe236ae
  6ced81:	mov    rax,QWORD PTR [rbp-0x68]
  6ced85:	mov    QWORD PTR [rbp-0x70],rax
  6ced89:	cmp    QWORD PTR [rbp-0x70],0x0
  6ced8e:	setne  al
  6ced91:	test   al,al
  6ced93:	jne    0x6cecd0
  6ced99:	mov    edi,0x0
  6ced9e:	call   0x44b9d8 ; 0x44b9d8 time@plt
  6ceda3:	mov    QWORD PTR [rbp-0x48],rax
  6ceda7:	mov    rax,QWORD PTR [rbp-0x78]
  6cedab:	add    rax,0xc8
  6cedb1:	mov    rdi,rax
  6cedb4:	call   0x4f23a8
  6cedb9:	mov    QWORD PTR [rbp-0x70],rax
  6cedbd:	jmp    0x6cee05
  6cedbf:	mov    rax,QWORD PTR [rbp-0x70]
  6cedc3:	mov    rdi,rax
  6cedc6:	call   0x4f230c
  6cedcb:	mov    QWORD PTR [rbp-0x68],rax
  6cedcf:	mov    rax,QWORD PTR [rbp-0x70]
  6cedd3:	mov    edx,DWORD PTR [rax+0x18]
  6cedd6:	mov    rax,QWORD PTR [rip+0x17bf6eb]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6ceddd:	mov    rax,QWORD PTR [rax+0x12a9e0]
  6cede4:	mov    esi,edx
  6cede6:	mov    rdi,rax
  6cede9:	call   0x4d4f3c
  6cedee:	mov    rdx,QWORD PTR [rbp-0x48]
  6cedf2:	mov    rsi,rdx
  6cedf5:	mov    rdi,rax
  6cedf8:	call   0x4dc0c2
  6cedfd:	mov    rax,QWORD PTR [rbp-0x68]
  6cee01:	mov    QWORD PTR [rbp-0x70],rax
  6cee05:	cmp    QWORD PTR [rbp-0x70],0x0
  6cee0a:	setne  al
  6cee0d:	test   al,al
  6cee0f:	jne    0x6cedbf
  6cee11:	mov    rax,QWORD PTR [rbp-0x78]
  6cee15:	add    rax,0xf8
  6cee1b:	mov    rdi,rax
  6cee1e:	call   0x4f23a8
  6cee23:	mov    QWORD PTR [rbp-0x70],rax
  6cee27:	jmp    0x6cee68
  6cee29:	mov    rax,QWORD PTR [rbp-0x70]
  6cee2d:	mov    rdi,rax
  6cee30:	call   0x4f230c
  6cee35:	mov    QWORD PTR [rbp-0x68],rax
  6cee39:	mov    rax,QWORD PTR [rbp-0x70]
  6cee3d:	mov    edx,DWORD PTR [rax+0x18]
  6cee40:	mov    rax,QWORD PTR [rip+0x17bf681]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6cee47:	mov    rax,QWORD PTR [rax+0x1307a8]
  6cee4e:	mov    esi,edx
  6cee50:	mov    rdi,rax
  6cee53:	call   0x4d53e0
  6cee58:	mov    rdi,rax
  6cee5b:	call   0xdef9fc
  6cee60:	mov    rax,QWORD PTR [rbp-0x68]
  6cee64:	mov    QWORD PTR [rbp-0x70],rax
  6cee68:	cmp    QWORD PTR [rbp-0x70],0x0
  6cee6d:	setne  al
  6cee70:	test   al,al
  6cee72:	jne    0x6cee29
  6cee74:	mov    rax,QWORD PTR [rbp-0x78]
  6cee78:	mov    eax,DWORD PTR [rax+0x1f80]
  6cee7e:	test   eax,eax
  6cee80:	jle    0x6ceff4
  6cee86:	mov    rax,QWORD PTR [rbp-0x78]
  6cee8a:	mov    eax,DWORD PTR [rax+0x1f80]
  6cee90:	cmp    eax,0x12
  6cee93:	jg     0x6ceff4
  6cee99:	mov    rax,QWORD PTR [rbp-0x78]
  6cee9d:	mov    eax,DWORD PTR [rax+0x1f80]
  6ceea3:	lea    edx,[rax-0x1]
  6ceea6:	mov    rax,QWORD PTR [rbp-0x78]
  6ceeaa:	mov    DWORD PTR [rax+0x1f80],edx
  6ceeb0:	mov    rax,QWORD PTR [rbp-0x78]
  6ceeb4:	mov    eax,DWORD PTR [rax+0x1f80]
  6ceeba:	test   eax,eax
  6ceebc:	jne    0x6ceff4
  6ceec2:	mov    QWORD PTR [rbp-0x20],0x0
  6ceeca:	mov    rax,QWORD PTR [rbp-0x78]
  6ceece:	add    rax,0x98
  6ceed4:	mov    rdi,rax
  6ceed7:	call   0x4f23a8
  6ceedc:	mov    QWORD PTR [rbp-0x20],rax
  6ceee0:	jmp    0x6cefe4
  6ceee5:	mov    rax,QWORD PTR [rbp-0x20]
  6ceee9:	mov    eax,DWORD PTR [rax+0x18]
  6ceeec:	mov    DWORD PTR [rbp-0x18],eax
  6ceeef:	cmp    DWORD PTR [rbp-0x18],0x0
  6ceef3:	jle    0x6cef66
  6ceef5:	mov    rax,QWORD PTR [rip+0x17bc354]        # 0x1e8b250 ; 0x1e8b250 GOT g_GlobalValue => 0x2e595a0
  6ceefc:	mov    eax,DWORD PTR [rax+0x14]
  6ceeff:	cmp    eax,DWORD PTR [rbp-0x18]
  6cef02:	jle    0x6cef66
  6cef04:	mov    rax,QWORD PTR [rip+0x17bf0f5]        # 0x1e8e000 ; 0x1e8e000 GOT g_MissleSet => 0x26ebb60
  6cef0b:	mov    rdi,rax
  6cef0e:	call   0x5d78d2
  6cef13:	mov    rcx,rax
  6cef16:	mov    eax,DWORD PTR [rbp-0x18]
  6cef19:	movsxd rdx,eax
  6cef1c:	mov    rax,rdx
  6cef1f:	shl    rax,0x3
  6cef23:	add    rax,rdx
  6cef26:	shl    rax,0x5
  6cef2a:	lea    rax,[rcx+rax*1]
  6cef2e:	mov    eax,DWORD PTR [rax+0x28]
  6cef31:	mov    DWORD PTR [rbp-0x14],eax
  6cef34:	cmp    DWORD PTR [rbp-0x14],0x0
  6cef38:	jle    0x6cef66
  6cef3a:	cmp    DWORD PTR [rbp-0x14],0xffff
  6cef41:	jg     0x6cef66
  6cef43:	mov    eax,DWORD PTR [rbp-0x14]
  6cef46:	mov    esi,eax
  6cef48:	mov    rax,QWORD PTR [rip+0x17ba6b1]        # 0x1e89600 ; 0x1e89600 GOT g_MissleManager => 0x26cb300
  6cef4f:	mov    rdi,rax
  6cef52:	call   0x69ba20
  6cef57:	mov    eax,DWORD PTR [rax+0x20]
  6cef5a:	cmp    eax,0x1
  6cef5d:	je     0x6cef66
  6cef5f:	mov    eax,0x1
  6cef64:	jmp    0x6cef6b
  6cef66:	mov    eax,0x0
  6cef6b:	test   al,al
  6cef6d:	je     0x6cefd4
  6cef6f:	mov    rax,QWORD PTR [rip+0x17beff2]        # 0x1e8df68 ; 0x1e8df68 GOT g_SubWorldSet => 0x210e300
  6cef76:	mov    rbx,QWORD PTR [rax]
  6cef79:	mov    rax,QWORD PTR [rip+0x17bf080]        # 0x1e8e000 ; 0x1e8e000 GOT g_MissleSet => 0x26ebb60
  6cef80:	mov    rdi,rax
  6cef83:	call   0x5d78d2
  6cef88:	mov    rcx,rax
  6cef8b:	mov    eax,DWORD PTR [rbp-0x18]
  6cef8e:	movsxd rdx,eax
  6cef91:	mov    rax,rdx
  6cef94:	shl    rax,0x3
  6cef98:	add    rax,rdx
  6cef9b:	shl    rax,0x5
  6cef9f:	lea    rax,[rcx+rax*1]
  6cefa3:	mov    eax,DWORD PTR [rax+0x3c]
  6cefa6:	cdqe
  6cefa8:	imul   rax,rax,0xc70
  6cefaf:	lea    rax,[rbx+rax*1]
  6cefb3:	lea    rbx,[rax+0x38]
  6cefb7:	mov    eax,DWORD PTR [rbp-0x18]
  6cefba:	mov    r8d,0x0
  6cefc0:	mov    ecx,0x0
  6cefc5:	mov    edx,eax
  6cefc7:	mov    esi,0xfa1
  6cefcc:	mov    rdi,rbx
  6cefcf:	call   0x6d85f4
  6cefd4:	mov    rax,QWORD PTR [rbp-0x20]
  6cefd8:	mov    rdi,rax
  6cefdb:	call   0x4f230c
  6cefe0:	mov    QWORD PTR [rbp-0x20],rax
  6cefe4:	cmp    QWORD PTR [rbp-0x20],0x0
  6cefe9:	setne  al
  6cefec:	test   al,al
  6cefee:	jne    0x6ceee5
  6ceff4:	add    rsp,0x78
  6ceff8:	pop    rbx
  6ceff9:	leave
  6ceffa:	ret
  6ceffb:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-6d85c8.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006d85c8 <.data+0x2d85c8>:
  6d85c8:	push   rbp
  6d85c9:	mov    rbp,rsp
  6d85cc:	sub    rsp,0x10
  6d85d0:	mov    QWORD PTR [rbp-0x8],rdi
  6d85d4:	mov    rax,QWORD PTR [rbp-0x8]
  6d85d8:	mov    rdi,rax
  6d85db:	call   0x4b9cc6
  6d85e0:	mov    rax,QWORD PTR [rbp-0x8]
  6d85e4:	mov    rdx,QWORD PTR [rip+0x17b544d]        # 0x1e8da38 ; 0x1e8da38 GOT _ZTV13KWorldMsgNode => 0x1c22a00
  6d85eb:	lea    rdx,[rdx+0x10]
  6d85ef:	mov    QWORD PTR [rax],rdx
  6d85f2:	leave
  6d85f3:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-6d85f4.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006d85f4 <.data+0x2d85f4>:
  6d85f4:	push   rbp
  6d85f5:	mov    rbp,rsp
  6d85f8:	push   rbx
  6d85f9:	sub    rsp,0x38
  6d85fd:	mov    QWORD PTR [rbp-0x28],rdi
  6d8601:	mov    DWORD PTR [rbp-0x2c],esi
  6d8604:	mov    DWORD PTR [rbp-0x30],edx
  6d8607:	mov    DWORD PTR [rbp-0x34],ecx
  6d860a:	mov    DWORD PTR [rbp-0x38],r8d
  6d860e:	mov    QWORD PTR [rbp-0x18],0x0
  6d8616:	mov    edi,0x28
  6d861b:	call   0x1355000 ; 0x1355000 operator new(unsigned long)
  6d8620:	mov    rbx,rax
  6d8623:	mov    rax,rbx
  6d8626:	mov    rdi,rax
  6d8629:	call   0x6d85c8
  6d862e:	mov    QWORD PTR [rbp-0x18],rbx
  6d8632:	cmp    QWORD PTR [rbp-0x18],0x0
  6d8637:	jne    0x6d8640
  6d8639:	mov    eax,0x0
  6d863e:	jmp    0x6d8680
  6d8640:	mov    rax,QWORD PTR [rbp-0x18]
  6d8644:	mov    edx,DWORD PTR [rbp-0x2c]
  6d8647:	mov    DWORD PTR [rax+0x18],edx
  6d864a:	mov    rax,QWORD PTR [rbp-0x18]
  6d864e:	mov    edx,DWORD PTR [rbp-0x30]
  6d8651:	mov    DWORD PTR [rax+0x1c],edx
  6d8654:	mov    rax,QWORD PTR [rbp-0x18]
  6d8658:	mov    edx,DWORD PTR [rbp-0x34]
  6d865b:	mov    DWORD PTR [rax+0x20],edx
  6d865e:	mov    rax,QWORD PTR [rbp-0x18]
  6d8662:	mov    edx,DWORD PTR [rbp-0x38]
  6d8665:	mov    DWORD PTR [rax+0x24],edx
  6d8668:	mov    rdx,QWORD PTR [rbp-0x18]
  6d866c:	mov    rax,QWORD PTR [rbp-0x28]
  6d8670:	mov    rsi,rdx
  6d8673:	mov    rdi,rax
  6d8676:	call   0x4d4810
  6d867b:	mov    eax,0x1
  6d8680:	add    rsp,0x38
  6d8684:	pop    rbx
  6d8685:	leave
  6d8686:	ret
  6d8687:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-6d8bac.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006d8bac <.data+0x2d8bac>:
  6d8bac:	push   rbp
  6d8bad:	mov    rbp,rsp
  6d8bb0:	push   rbx
  6d8bb1:	sub    rsp,0x28
  6d8bb5:	mov    QWORD PTR [rbp-0x28],rdi
  6d8bb9:	mov    rax,QWORD PTR [rbp-0x28]
  6d8bbd:	mov    rax,QWORD PTR [rax+0x18]
  6d8bc1:	test   rax,rax
  6d8bc4:	je     0x6d8c33
  6d8bc6:	mov    rax,QWORD PTR [rbp-0x28]
  6d8bca:	mov    rax,QWORD PTR [rax+0x18]
  6d8bce:	test   rax,rax
  6d8bd1:	je     0x6d8c27
  6d8bd3:	mov    rax,QWORD PTR [rbp-0x28]
  6d8bd7:	mov    rdx,QWORD PTR [rax+0x18]
  6d8bdb:	mov    rax,QWORD PTR [rbp-0x28]
  6d8bdf:	mov    rax,QWORD PTR [rax+0x18]
  6d8be3:	sub    rax,0x8
  6d8be7:	mov    rax,QWORD PTR [rax]
  6d8bea:	imul   rax,rax,0x1f88
  6d8bf1:	lea    rbx,[rdx+rax*1]
  6d8bf5:	mov    rax,QWORD PTR [rbp-0x28]
  6d8bf9:	mov    rax,QWORD PTR [rax+0x18]
  6d8bfd:	cmp    rbx,rax
  6d8c00:	je     0x6d8c13
  6d8c02:	sub    rbx,0x1f88
  6d8c09:	mov    rdi,rbx
  6d8c0c:	call   0x6e4574
  6d8c11:	jmp    0x6d8bf5
  6d8c13:	mov    rax,QWORD PTR [rbp-0x28]
  6d8c17:	mov    rax,QWORD PTR [rax+0x18]
  6d8c1b:	sub    rax,0x8
  6d8c1f:	mov    rdi,rax
  6d8c22:	call   0x13543c0 ; 0x13543c0 free
  6d8c27:	mov    rax,QWORD PTR [rbp-0x28]
  6d8c2b:	mov    QWORD PTR [rax+0x18],0x0
  6d8c33:	mov    rax,QWORD PTR [rbp-0x28]
  6d8c37:	mov    rax,QWORD PTR [rax+0xac8]
  6d8c3e:	test   rax,rax
  6d8c41:	je     0x6d8c65
  6d8c43:	mov    rax,QWORD PTR [rbp-0x28]
  6d8c47:	mov    rax,QWORD PTR [rax+0xac8]
  6d8c4e:	mov    rdi,rax
  6d8c51:	call   0x13543c0 ; 0x13543c0 free
  6d8c56:	mov    rax,QWORD PTR [rbp-0x28]
  6d8c5a:	mov    QWORD PTR [rax+0xac8],0x0
  6d8c65:	mov    rax,QWORD PTR [rbp-0x28]
  6d8c69:	mov    rax,QWORD PTR [rax+0xae0]
  6d8c70:	test   rax,rax
  6d8c73:	je     0x6d8ca7
  6d8c75:	mov    rax,QWORD PTR [rbp-0x28]
  6d8c79:	mov    rax,QWORD PTR [rax+0xae0]
  6d8c80:	test   rax,rax
  6d8c83:	je     0x6d8c98
  6d8c85:	mov    rax,QWORD PTR [rbp-0x28]
  6d8c89:	mov    rax,QWORD PTR [rax+0xae0]
  6d8c90:	mov    rdi,rax
  6d8c93:	call   0x13543c0 ; 0x13543c0 free
  6d8c98:	mov    rax,QWORD PTR [rbp-0x28]
  6d8c9c:	mov    QWORD PTR [rax+0xae0],0x0
  6d8ca7:	mov    rax,QWORD PTR [rbp-0x28]
  6d8cab:	mov    rax,QWORD PTR [rax+0xae8]
  6d8cb2:	test   rax,rax
  6d8cb5:	je     0x6d8ce9
  6d8cb7:	mov    rax,QWORD PTR [rbp-0x28]
  6d8cbb:	mov    rax,QWORD PTR [rax+0xae8]
  6d8cc2:	test   rax,rax
  6d8cc5:	je     0x6d8cda
  6d8cc7:	mov    rax,QWORD PTR [rbp-0x28]
  6d8ccb:	mov    rax,QWORD PTR [rax+0xae8]
  6d8cd2:	mov    rdi,rax
  6d8cd5:	call   0x13543c0 ; 0x13543c0 free
  6d8cda:	mov    rax,QWORD PTR [rbp-0x28]
  6d8cde:	mov    QWORD PTR [rax+0xae8],0x0
  6d8ce9:	mov    rax,QWORD PTR [rbp-0x28]
  6d8ced:	mov    rax,QWORD PTR [rax+0xaf0]
  6d8cf4:	test   rax,rax
  6d8cf7:	je     0x6d8dd9
  6d8cfd:	mov    DWORD PTR [rbp-0x18],0x0
  6d8d04:	jmp    0x6d8d8f
  6d8d09:	mov    rax,QWORD PTR [rbp-0x28]
  6d8d0d:	mov    rax,QWORD PTR [rax+0xaf0]
  6d8d14:	mov    edx,DWORD PTR [rbp-0x18]
  6d8d17:	movsxd rdx,edx
  6d8d1a:	shl    rdx,0x3
  6d8d1e:	add    rax,rdx
  6d8d21:	mov    rax,QWORD PTR [rax]
  6d8d24:	test   rax,rax
  6d8d27:	je     0x6d8d8b
  6d8d29:	mov    rax,QWORD PTR [rbp-0x28]
  6d8d2d:	mov    rax,QWORD PTR [rax+0xaf0]
  6d8d34:	mov    edx,DWORD PTR [rbp-0x18]
  6d8d37:	movsxd rdx,edx
  6d8d3a:	shl    rdx,0x3
  6d8d3e:	add    rax,rdx
  6d8d41:	mov    rax,QWORD PTR [rax]
  6d8d44:	test   rax,rax
  6d8d47:	je     0x6d8d6c
  6d8d49:	mov    rax,QWORD PTR [rbp-0x28]
  6d8d4d:	mov    rax,QWORD PTR [rax+0xaf0]
  6d8d54:	mov    edx,DWORD PTR [rbp-0x18]
  6d8d57:	movsxd rdx,edx
  6d8d5a:	shl    rdx,0x3
  6d8d5e:	add    rax,rdx
  6d8d61:	mov    rax,QWORD PTR [rax]
  6d8d64:	mov    rdi,rax
  6d8d67:	call   0x13543c0 ; 0x13543c0 free
  6d8d6c:	mov    rax,QWORD PTR [rbp-0x28]
  6d8d70:	mov    rax,QWORD PTR [rax+0xaf0]
  6d8d77:	mov    edx,DWORD PTR [rbp-0x18]
  6d8d7a:	movsxd rdx,edx
  6d8d7d:	shl    rdx,0x3
  6d8d81:	add    rax,rdx
  6d8d84:	mov    QWORD PTR [rax],0x0
  6d8d8b:	add    DWORD PTR [rbp-0x18],0x1
  6d8d8f:	mov    rax,QWORD PTR [rbp-0x28]
  6d8d93:	mov    eax,DWORD PTR [rax+0xad8]
  6d8d99:	cmp    eax,DWORD PTR [rbp-0x18]
  6d8d9c:	setg   al
  6d8d9f:	test   al,al
  6d8da1:	jne    0x6d8d09
  6d8da7:	mov    rax,QWORD PTR [rbp-0x28]
  6d8dab:	mov    rax,QWORD PTR [rax+0xaf0]
  6d8db2:	test   rax,rax
  6d8db5:	je     0x6d8dca
  6d8db7:	mov    rax,QWORD PTR [rbp-0x28]
  6d8dbb:	mov    rax,QWORD PTR [rax+0xaf0]
  6d8dc2:	mov    rdi,rax
  6d8dc5:	call   0x13543c0 ; 0x13543c0 free
  6d8dca:	mov    rax,QWORD PTR [rbp-0x28]
  6d8dce:	mov    QWORD PTR [rax+0xaf0],0x0
  6d8dd9:	mov    rax,QWORD PTR [rbp-0x28]
  6d8ddd:	mov    rax,QWORD PTR [rax+0xaf8]
  6d8de4:	test   rax,rax
  6d8de7:	je     0x6d8ec9
  6d8ded:	mov    DWORD PTR [rbp-0x14],0x0
  6d8df4:	jmp    0x6d8e7f
  6d8df9:	mov    rax,QWORD PTR [rbp-0x28]
  6d8dfd:	mov    rax,QWORD PTR [rax+0xaf8]
  6d8e04:	mov    edx,DWORD PTR [rbp-0x14]
  6d8e07:	movsxd rdx,edx
  6d8e0a:	shl    rdx,0x3
  6d8e0e:	add    rax,rdx
  6d8e11:	mov    rax,QWORD PTR [rax]
  6d8e14:	test   rax,rax
  6d8e17:	je     0x6d8e7b
  6d8e19:	mov    rax,QWORD PTR [rbp-0x28]
  6d8e1d:	mov    rax,QWORD PTR [rax+0xaf8]
  6d8e24:	mov    edx,DWORD PTR [rbp-0x14]
  6d8e27:	movsxd rdx,edx
  6d8e2a:	shl    rdx,0x3
  6d8e2e:	add    rax,rdx
  6d8e31:	mov    rax,QWORD PTR [rax]
  6d8e34:	test   rax,rax
  6d8e37:	je     0x6d8e5c
  6d8e39:	mov    rax,QWORD PTR [rbp-0x28]
  6d8e3d:	mov    rax,QWORD PTR [rax+0xaf8]
  6d8e44:	mov    edx,DWORD PTR [rbp-0x14]
  6d8e47:	movsxd rdx,edx
  6d8e4a:	shl    rdx,0x3
  6d8e4e:	add    rax,rdx
  6d8e51:	mov    rax,QWORD PTR [rax]
  6d8e54:	mov    rdi,rax
  6d8e57:	call   0x13543c0 ; 0x13543c0 free
  6d8e5c:	mov    rax,QWORD PTR [rbp-0x28]
  6d8e60:	mov    rax,QWORD PTR [rax+0xaf8]
  6d8e67:	mov    edx,DWORD PTR [rbp-0x14]
  6d8e6a:	movsxd rdx,edx
  6d8e6d:	shl    rdx,0x3
  6d8e71:	add    rax,rdx
  6d8e74:	mov    QWORD PTR [rax],0x0
  6d8e7b:	add    DWORD PTR [rbp-0x14],0x1
  6d8e7f:	mov    rax,QWORD PTR [rbp-0x28]
  6d8e83:	mov    eax,DWORD PTR [rax+0xad8]
  6d8e89:	cmp    eax,DWORD PTR [rbp-0x14]
  6d8e8c:	setg   al
  6d8e8f:	test   al,al
  6d8e91:	jne    0x6d8df9
  6d8e97:	mov    rax,QWORD PTR [rbp-0x28]
  6d8e9b:	mov    rax,QWORD PTR [rax+0xaf8]
  6d8ea2:	test   rax,rax
  6d8ea5:	je     0x6d8eba
  6d8ea7:	mov    rax,QWORD PTR [rbp-0x28]
  6d8eab:	mov    rax,QWORD PTR [rax+0xaf8]
  6d8eb2:	mov    rdi,rax
  6d8eb5:	call   0x13543c0 ; 0x13543c0 free
  6d8eba:	mov    rax,QWORD PTR [rbp-0x28]
  6d8ebe:	mov    QWORD PTR [rax+0xaf8],0x0
  6d8ec9:	mov    rax,QWORD PTR [rbp-0x28]
  6d8ecd:	mov    DWORD PTR [rax+0xc],0xffffffff
  6d8ed4:	mov    rax,QWORD PTR [rbp-0x28]
  6d8ed8:	mov    DWORD PTR [rax+0x10],0xffffffff
  6d8edf:	mov    rax,QWORD PTR [rbp-0x28]
  6d8ee3:	mov    DWORD PTR [rax+0xabc],0x0
  6d8eed:	mov    rax,QWORD PTR [rbp-0x28]
  6d8ef1:	mov    DWORD PTR [rax+0xac0],0x258
  6d8efb:	add    rsp,0x28
  6d8eff:	pop    rbx
  6d8f00:	leave
  6d8f01:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-6d8f02.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006d8f02 <.data+0x2d8f02>:
  6d8f02:	push   rbp
  6d8f03:	mov    rbp,rsp
  6d8f06:	sub    rsp,0x20
  6d8f0a:	mov    QWORD PTR [rbp-0x18],rdi
  6d8f0e:	mov    DWORD PTR [rbp-0x4],0x0
  6d8f15:	jmp    0x6d8f64
  6d8f17:	mov    rax,QWORD PTR [rbp-0x18]
  6d8f1b:	mov    rdx,QWORD PTR [rax+0x18]
  6d8f1f:	mov    eax,DWORD PTR [rbp-0x4]
  6d8f22:	cdqe
  6d8f24:	imul   rax,rax,0x1f88
  6d8f2b:	lea    rax,[rdx+rax*1]
  6d8f2f:	mov    rdi,rax
  6d8f32:	call   0x69b9ec
  6d8f37:	test   eax,eax
  6d8f39:	setne  al
  6d8f3c:	test   al,al
  6d8f3e:	je     0x6d8f60
  6d8f40:	mov    rax,QWORD PTR [rbp-0x18]
  6d8f44:	mov    rdx,QWORD PTR [rax+0x18]
  6d8f48:	mov    eax,DWORD PTR [rbp-0x4]
  6d8f4b:	cdqe
  6d8f4d:	imul   rax,rax,0x1f88
  6d8f54:	lea    rax,[rdx+rax*1]
  6d8f58:	mov    rdi,rax
  6d8f5b:	call   0x6e444c
  6d8f60:	add    DWORD PTR [rbp-0x4],0x1
  6d8f64:	mov    rax,QWORD PTR [rbp-0x18]
  6d8f68:	mov    eax,DWORD PTR [rax+0x28]
  6d8f6b:	cmp    eax,DWORD PTR [rbp-0x4]
  6d8f6e:	setg   al
  6d8f71:	test   al,al
  6d8f73:	jne    0x6d8f17
  6d8f75:	leave
  6d8f76:	ret
  6d8f77:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-6d9762.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006d9762 <.data+0x2d9762>:
  6d9762:	push   rbp
  6d9763:	mov    rbp,rsp
  6d9766:	sub    rsp,0x30
  6d976a:	mov    QWORD PTR [rbp-0x28],rdi
  6d976e:	mov    rax,QWORD PTR [rbp-0x28]
  6d9772:	mov    eax,DWORD PTR [rax+0xc]
  6d9775:	cmp    eax,0xffffffff
  6d9778:	jne    0x6d9784
  6d977a:	mov    eax,0x1
  6d977f:	jmp    0x6d9962
  6d9784:	mov    rax,QWORD PTR [rbp-0x28]
  6d9788:	mov    eax,DWORD PTR [rax+0x10]
  6d978b:	cmp    eax,0xffffffff
  6d978e:	jne    0x6d979a
  6d9790:	mov    eax,0x1
  6d9795:	jmp    0x6d9962
  6d979a:	mov    rax,QWORD PTR [rbp-0x28]
  6d979e:	mov    rdi,rax
  6d97a1:	call   0x6d8f02
  6d97a6:	mov    DWORD PTR [rbp-0x8],0x0
  6d97ad:	jmp    0x6d981b
  6d97af:	mov    rax,QWORD PTR [rbp-0x28]
  6d97b3:	mov    rdx,QWORD PTR [rax+0x18]
  6d97b7:	mov    eax,DWORD PTR [rbp-0x8]
  6d97ba:	cdqe
  6d97bc:	imul   rax,rax,0x1f88
  6d97c3:	lea    rax,[rdx+rax*1]
  6d97c7:	mov    rdi,rax
  6d97ca:	call   0x69b9ec
  6d97cf:	test   eax,eax
  6d97d1:	setne  al
  6d97d4:	test   al,al
  6d97d6:	je     0x6d9817
  6d97d8:	mov    rax,QWORD PTR [rbp-0x28]
  6d97dc:	mov    eax,DWORD PTR [rax+0x8]
  6d97df:	mov    rdx,QWORD PTR [rbp-0x28]
  6d97e3:	mov    rcx,QWORD PTR [rdx+0x18]
  6d97e7:	mov    edx,DWORD PTR [rbp-0x8]
  6d97ea:	movsxd rdx,edx
  6d97ed:	imul   rdx,rdx,0x1f88
  6d97f4:	lea    rdx,[rcx+rdx*1]
  6d97f8:	mov    esi,eax
  6d97fa:	mov    rdi,rdx
  6d97fd:	call   0x6ce6a4
  6d9802:	mov    rax,QWORD PTR [rip+0x17b3a37]        # 0x1e8d240 ; 0x1e8d240 GOT nActiveRegionCount => 0x27b12a0
  6d9809:	mov    eax,DWORD PTR [rax]
  6d980b:	lea    edx,[rax+0x1]
  6d980e:	mov    rax,QWORD PTR [rip+0x17b3a2b]        # 0x1e8d240 ; 0x1e8d240 GOT nActiveRegionCount => 0x27b12a0
  6d9815:	mov    DWORD PTR [rax],edx
  6d9817:	add    DWORD PTR [rbp-0x8],0x1
  6d981b:	mov    rax,QWORD PTR [rbp-0x28]
  6d981f:	mov    eax,DWORD PTR [rax+0x28]
  6d9822:	cmp    eax,DWORD PTR [rbp-0x8]
  6d9825:	setg   al
  6d9828:	test   al,al
  6d982a:	jne    0x6d97af
  6d982c:	mov    rax,QWORD PTR [rbp-0x28]
  6d9830:	add    rax,0x68
  6d9834:	mov    rdi,rax
  6d9837:	call   0x4f23a8
  6d983c:	mov    QWORD PTR [rbp-0x10],rax
  6d9840:	jmp    0x6d9879
  6d9842:	mov    rax,QWORD PTR [rbp-0x10]
  6d9846:	mov    edx,DWORD PTR [rax+0x18]
  6d9849:	mov    rax,QWORD PTR [rip+0x17b4c78]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6d9850:	mov    rax,QWORD PTR [rax+0x12a9e8]
  6d9857:	mov    esi,edx
  6d9859:	mov    rdi,rax
  6d985c:	call   0x4bb42e
  6d9861:	mov    rdi,rax
  6d9864:	call   0x5aa094
  6d9869:	mov    rax,QWORD PTR [rbp-0x10]
  6d986d:	mov    rdi,rax
  6d9870:	call   0x4f230c
  6d9875:	mov    QWORD PTR [rbp-0x10],rax
  6d9879:	cmp    QWORD PTR [rbp-0x10],0x0
  6d987e:	setne  al
  6d9881:	test   al,al
  6d9883:	jne    0x6d9842
  6d9885:	mov    rax,QWORD PTR [rbp-0x28]
  6d9889:	mov    rax,QWORD PTR [rax+0xac8]
  6d9890:	test   rax,rax
  6d9893:	je     0x6d98e7
  6d9895:	mov    rax,QWORD PTR [rbp-0x28]
  6d9899:	mov    rax,QWORD PTR [rax+0xac8]
  6d98a0:	mov    rdi,rax
  6d98a3:	call   0x8c9e10
  6d98a8:	mov    DWORD PTR [rbp-0x4],eax
  6d98ab:	mov    rax,QWORD PTR [rbp-0x28]
  6d98af:	mov    eax,DWORD PTR [rax+0x34]
  6d98b2:	cmp    eax,DWORD PTR [rbp-0x4]
  6d98b5:	je     0x6d98e7
  6d98b7:	mov    rax,QWORD PTR [rbp-0x28]
  6d98bb:	mov    edx,DWORD PTR [rbp-0x4]
  6d98be:	mov    DWORD PTR [rax+0x34],edx
  6d98c1:	mov    BYTE PTR [rbp-0x20],0x68
  6d98c5:	mov    rax,QWORD PTR [rbp-0x28]
  6d98c9:	mov    eax,DWORD PTR [rax+0x34]
  6d98cc:	mov    BYTE PTR [rbp-0x1f],al
  6d98cf:	lea    rcx,[rbp-0x20]
  6d98d3:	mov    rax,QWORD PTR [rbp-0x28]
  6d98d7:	mov    edx,0x2
  6d98dc:	mov    rsi,rcx
  6d98df:	mov    rdi,rax
  6d98e2:	call   0x6dde8e
  6d98e7:	mov    rax,QWORD PTR [rbp-0x28]
  6d98eb:	add    rax,0xc0
  6d98f1:	mov    rdi,rax
  6d98f4:	call   0x6e4a36
  6d98f9:	mov    rax,QWORD PTR [rbp-0x28]
  6d98fd:	mov    eax,DWORD PTR [rax+0xabc]
  6d9903:	test   eax,eax
  6d9905:	jle    0x6d995d
  6d9907:	mov    rax,QWORD PTR [rip+0x17b4bba]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6d990e:	mov    edx,DWORD PTR [rax+0x24]
  6d9911:	mov    rax,QWORD PTR [rbp-0x28]
  6d9915:	mov    eax,DWORD PTR [rax+0xabc]
  6d991b:	sub    edx,eax
  6d991d:	mov    rax,QWORD PTR [rbp-0x28]
  6d9921:	mov    eax,DWORD PTR [rax+0xac0]
  6d9927:	cmp    edx,eax
  6d9929:	jle    0x6d995d
  6d992b:	mov    rax,QWORD PTR [rbp-0x28]
  6d992f:	mov    rdi,rax
  6d9932:	call   0x6d9106
  6d9937:	test   eax,eax
  6d9939:	setg   al
  6d993c:	test   al,al
  6d993e:	je     0x6d9956
  6d9940:	mov    rax,QWORD PTR [rip+0x17b4b81]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6d9947:	mov    edx,DWORD PTR [rax+0x24]
  6d994a:	mov    rax,QWORD PTR [rbp-0x28]
  6d994e:	mov    DWORD PTR [rax+0xabc],edx
  6d9954:	jmp    0x6d995d
  6d9956:	mov    eax,0x0
  6d995b:	jmp    0x6d9962
  6d995d:	mov    eax,0x1
  6d9962:	leave
  6d9963:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-6dced2.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006dced2 <.data+0x2dced2>:
  6dced2:	push   rbp
  6dced3:	mov    rbp,rsp
  6dced6:	push   r12
  6dced8:	push   rbx
  6dced9:	sub    rsp,0x40
  6dcedd:	mov    QWORD PTR [rbp-0x48],rdi
  6dcee1:	lea    rax,[rbp-0x40]
  6dcee5:	mov    rdi,rax
  6dcee8:	call   0x6d85c8
  6dceed:	jmp    0x6dcf02
  6dceef:	lea    rdx,[rbp-0x40]
  6dcef3:	mov    rax,QWORD PTR [rbp-0x48]
  6dcef7:	mov    rsi,rdx
  6dcefa:	mov    rdi,rax
  6dcefd:	call   0x6dcf58
  6dcf02:	mov    rax,QWORD PTR [rbp-0x48]
  6dcf06:	lea    rdx,[rax+0x38]
  6dcf0a:	lea    rax,[rbp-0x40]
  6dcf0e:	mov    rsi,rax
  6dcf11:	mov    rdi,rdx
  6dcf14:	call   0x6ef994
  6dcf19:	test   eax,eax
  6dcf1b:	setne  al
  6dcf1e:	test   al,al
  6dcf20:	jne    0x6dceef
  6dcf22:	jmp    0x6dcf43
  6dcf24:	mov    ebx,edx
  6dcf26:	mov    r12,rax
  6dcf29:	lea    rax,[rbp-0x40]
  6dcf2d:	mov    rdi,rax
  6dcf30:	call   0x6d8764
  6dcf35:	mov    rax,r12
  6dcf38:	movsxd rdx,ebx
  6dcf3b:	mov    rdi,rax
  6dcf3e:	call   0x44b828 ; 0x44b828 _Unwind_Resume@plt
  6dcf43:	lea    rax,[rbp-0x40]
  6dcf47:	mov    rdi,rax
  6dcf4a:	call   0x6d8764
  6dcf4f:	add    rsp,0x40
  6dcf53:	pop    rbx
  6dcf54:	pop    r12
  6dcf56:	leave
  6dcf57:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-6dcf58.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006dcf58 <.data+0x2dcf58>:
  6dcf58:	push   rbp
  6dcf59:	mov    rbp,rsp
  6dcf5c:	push   rbx
  6dcf5d:	sub    rsp,0x38
  6dcf61:	mov    QWORD PTR [rbp-0x38],rdi
  6dcf65:	mov    QWORD PTR [rbp-0x40],rsi
  6dcf69:	mov    rax,QWORD PTR [rbp-0x40]
  6dcf6d:	mov    eax,DWORD PTR [rax+0x18]
  6dcf70:	cmp    eax,0x7d1
  6dcf75:	je     0x6dd046
  6dcf7b:	cmp    eax,0x7d1
  6dcf80:	ja     0x6dcf8e
  6dcf82:	cmp    eax,0x3e9
  6dcf87:	je     0x6dcfa9
  6dcf89:	jmp    0x6dd0d7
  6dcf8e:	cmp    eax,0x7d2
  6dcf93:	je     0x6dd097
  6dcf99:	cmp    eax,0xfa1
  6dcf9e:	je     0x6dd0bc
  6dcfa4:	jmp    0x6dd0d7
  6dcfa9:	mov    rax,QWORD PTR [rbp-0x40]
  6dcfad:	mov    edx,DWORD PTR [rax+0x1c]
  6dcfb0:	mov    rax,QWORD PTR [rip+0x17b1511]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6dcfb7:	mov    rax,QWORD PTR [rax+0x12a9e8]
  6dcfbe:	mov    esi,edx
  6dcfc0:	mov    rdi,rax
  6dcfc3:	call   0x4bb42e
  6dcfc8:	mov    QWORD PTR [rbp-0x28],rax
  6dcfcc:	mov    rax,QWORD PTR [rbp-0x40]
  6dcfd0:	mov    eax,DWORD PTR [rax+0x1c]
  6dcfd3:	mov    DWORD PTR [rbp-0x20],eax
  6dcfd6:	mov    rax,QWORD PTR [rbp-0x40]
  6dcfda:	mov    eax,DWORD PTR [rax+0x20]
  6dcfdd:	mov    DWORD PTR [rbp-0x1c],eax
  6dcfe0:	mov    rax,QWORD PTR [rbp-0x28]
  6dcfe4:	mov    rdi,rax
  6dcfe7:	call   0x4b9eca
  6dcfec:	cmp    eax,DWORD PTR [rbp-0x1c]
  6dcfef:	sete   al
  6dcff2:	test   al,al
  6dcff4:	je     0x6dd015
  6dcff6:	mov    eax,DWORD PTR [rbp-0x20]
  6dcff9:	mov    edx,0x1
  6dcffe:	mov    esi,eax
  6dd000:	mov    rax,QWORD PTR [rip+0x17b14c1]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6dd007:	lea    rdi,[rax+0x28]
  6dd00b:	call   0x4ca324
  6dd010:	jmp    0x6dd0d7
  6dd015:	mov    rax,QWORD PTR [rip+0x17b0f4c]        # 0x1e8df68 ; 0x1e8df68 GOT g_SubWorldSet => 0x210e300
  6dd01c:	mov    rdi,rax
  6dd01f:	call   0x4d4a8a
  6dd024:	mov    edx,DWORD PTR [rbp-0x20]
  6dd027:	mov    ecx,edx
  6dd029:	mov    edx,eax
  6dd02b:	lea    rsi,[rip+0xcf2bf6]        # 0x13cfc28 ; 0x13cfc28 '[KSubWorld] in %d: NpcIndex(%d) remove twice\n'
  6dd032:	mov    edi,0x7
  6dd037:	mov    eax,0x0
  6dd03c:	call   0xf6029c
  6dd041:	jmp    0x6dd0d7
  6dd046:	mov    rax,QWORD PTR [rip+0x17af2d3]        # 0x1e8c320 ; 0x1e8c320 GOT g_ObjSet => 0x29d9d60
  6dd04d:	mov    rdi,rax
  6dd050:	call   0x4f2412
  6dd055:	mov    rdx,QWORD PTR [rbp-0x40]
  6dd059:	mov    edx,DWORD PTR [rdx+0x1c]
  6dd05c:	movsxd rdx,edx
  6dd05f:	imul   rdx,rdx,0xf4
  6dd066:	add    rax,rdx
  6dd069:	mov    QWORD PTR [rbp-0x18],rax
  6dd06d:	mov    rax,QWORD PTR [rbp-0x18]
  6dd071:	mov    eax,DWORD PTR [rax]
  6dd073:	cmp    eax,0xffffffff
  6dd076:	je     0x6dd0d6
  6dd078:	mov    rax,QWORD PTR [rbp-0x40]
  6dd07c:	mov    eax,DWORD PTR [rax+0x1c]
  6dd07f:	mov    edx,0x1
  6dd084:	mov    esi,eax
  6dd086:	mov    rax,QWORD PTR [rip+0x17af293]        # 0x1e8c320 ; 0x1e8c320 GOT g_ObjSet => 0x29d9d60
  6dd08d:	mov    rdi,rax
  6dd090:	call   0x7b3520
  6dd095:	jmp    0x6dd0d7
  6dd097:	mov    rax,QWORD PTR [rbp-0x40]
  6dd09b:	mov    ecx,DWORD PTR [rax+0x24]
  6dd09e:	mov    rax,QWORD PTR [rbp-0x40]
  6dd0a2:	mov    edx,DWORD PTR [rax+0x20]
  6dd0a5:	mov    rax,QWORD PTR [rbp-0x40]
  6dd0a9:	mov    ebx,DWORD PTR [rax+0x1c]
  6dd0ac:	mov    rax,QWORD PTR [rbp-0x38]
  6dd0b0:	mov    esi,ebx
  6dd0b2:	mov    rdi,rax
  6dd0b5:	call   0x6dd280
  6dd0ba:	jmp    0x6dd0d7
  6dd0bc:	mov    rax,QWORD PTR [rbp-0x40]
  6dd0c0:	mov    eax,DWORD PTR [rax+0x1c]
  6dd0c3:	mov    esi,eax
  6dd0c5:	mov    rax,QWORD PTR [rip+0x17b0f34]        # 0x1e8e000 ; 0x1e8e000 GOT g_MissleSet => 0x26ebb60
  6dd0cc:	mov    rdi,rax
  6dd0cf:	call   0x695770
  6dd0d4:	jmp    0x6dd0d7
  6dd0d6:	nop
  6dd0d7:	add    rsp,0x38
  6dd0db:	pop    rbx
  6dd0dc:	leave
  6dd0dd:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-6dd280.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006dd280 <.data+0x2dd280>:
  6dd280:	push   rbp
  6dd281:	mov    rbp,rsp
  6dd284:	push   rbx
  6dd285:	sub    rsp,0x38
  6dd289:	mov    QWORD PTR [rbp-0x28],rdi
  6dd28d:	mov    DWORD PTR [rbp-0x2c],esi
  6dd290:	mov    DWORD PTR [rbp-0x30],edx
  6dd293:	mov    DWORD PTR [rbp-0x34],ecx
  6dd296:	cmp    DWORD PTR [rbp-0x30],0xffffffff
  6dd29a:	jne    0x6dd2fa
  6dd29c:	mov    rax,QWORD PTR [rip+0x17b0cc5]        # 0x1e8df68 ; 0x1e8df68 GOT g_SubWorldSet => 0x210e300
  6dd2a3:	mov    rbx,QWORD PTR [rax]
  6dd2a6:	mov    rax,QWORD PTR [rip+0x17af073]        # 0x1e8c320 ; 0x1e8c320 GOT g_ObjSet => 0x29d9d60
  6dd2ad:	mov    rdi,rax
  6dd2b0:	call   0x4f2412
  6dd2b5:	mov    edx,DWORD PTR [rbp-0x34]
  6dd2b8:	movsxd rdx,edx
  6dd2bb:	imul   rdx,rdx,0xf4
  6dd2c2:	add    rax,rdx
  6dd2c5:	mov    eax,DWORD PTR [rax+0x14]
  6dd2c8:	cdqe
  6dd2ca:	imul   rax,rax,0xc70
  6dd2d1:	lea    rax,[rbx+rax*1]
  6dd2d5:	mov    rdx,QWORD PTR [rax+0x18]
  6dd2d9:	mov    eax,DWORD PTR [rbp-0x2c]
  6dd2dc:	cdqe
  6dd2de:	imul   rax,rax,0x1f88
  6dd2e5:	add    rdx,rax
  6dd2e8:	mov    eax,DWORD PTR [rbp-0x34]
  6dd2eb:	mov    esi,eax
  6dd2ed:	mov    rdi,rdx
  6dd2f0:	call   0x6cf4fc
  6dd2f5:	jmp    0x6dd38d
  6dd2fa:	cmp    DWORD PTR [rbp-0x2c],0xffffffff
  6dd2fe:	jne    0x6dd326
  6dd300:	mov    rax,QWORD PTR [rbp-0x28]
  6dd304:	mov    rdx,QWORD PTR [rax+0x18]
  6dd308:	mov    eax,DWORD PTR [rbp-0x30]
  6dd30b:	cdqe
  6dd30d:	imul   rax,rax,0x1f88
  6dd314:	add    rdx,rax
  6dd317:	mov    eax,DWORD PTR [rbp-0x34]
  6dd31a:	mov    esi,eax
  6dd31c:	mov    rdi,rdx
  6dd31f:	call   0x6cf32a
  6dd324:	jmp    0x6dd38d
  6dd326:	mov    rax,QWORD PTR [rbp-0x28]
  6dd32a:	mov    rdx,QWORD PTR [rax+0x18]
  6dd32e:	mov    eax,DWORD PTR [rbp-0x2c]
  6dd331:	cdqe
  6dd333:	imul   rax,rax,0x1f88
  6dd33a:	add    rdx,rax
  6dd33d:	mov    eax,DWORD PTR [rbp-0x34]
  6dd340:	mov    esi,eax
  6dd342:	mov    rdi,rdx
  6dd345:	call   0x6d1bc0
  6dd34a:	mov    QWORD PTR [rbp-0x18],rax
  6dd34e:	cmp    QWORD PTR [rbp-0x18],0x0
  6dd353:	je     0x6dd38d
  6dd355:	mov    rax,QWORD PTR [rbp-0x18]
  6dd359:	mov    rdi,rax
  6dd35c:	call   0x4f2344
  6dd361:	mov    rax,QWORD PTR [rbp-0x18]
  6dd365:	mov    rdx,QWORD PTR [rbp-0x28]
  6dd369:	mov    rcx,QWORD PTR [rdx+0x18]
  6dd36d:	mov    edx,DWORD PTR [rbp-0x30]
  6dd370:	movsxd rdx,edx
  6dd373:	imul   rdx,rdx,0x1f88
  6dd37a:	lea    rdx,[rcx+rdx*1]
  6dd37e:	add    rdx,0x68
  6dd382:	mov    rsi,rax
  6dd385:	mov    rdi,rdx
  6dd388:	call   0x4d4810
  6dd38d:	add    rsp,0x38
  6dd391:	pop    rbx
  6dd392:	leave
  6dd393:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-6dd7ac.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006dd7ac <.data+0x2dd7ac>:
  6dd7ac:	push   rbp
  6dd7ad:	mov    rbp,rsp
  6dd7b0:	push   r12
  6dd7b2:	push   rbx
  6dd7b3:	sub    rsp,0x140
  6dd7ba:	mov    QWORD PTR [rbp-0x148],rdi
  6dd7c1:	mov    rax,QWORD PTR [rbp-0x148]
  6dd7c8:	mov    eax,DWORD PTR [rax+0xc]
  6dd7cb:	cmp    eax,0xffffffff
  6dd7ce:	je     0x6dd9b4
  6dd7d4:	mov    rax,QWORD PTR [rbp-0x148]
  6dd7db:	mov    eax,DWORD PTR [rax+0x10]
  6dd7de:	cmp    eax,0xffffffff
  6dd7e1:	je     0x6dd9b7
  6dd7e7:	mov    DWORD PTR [rbp-0x34],0x0
  6dd7ee:	jmp    0x6dd8fb
  6dd7f3:	mov    rax,QWORD PTR [rbp-0x148]
  6dd7fa:	add    rax,0xc0
  6dd800:	mov    esi,0x1
  6dd805:	mov    rdi,rax
  6dd808:	call   0x6e4ade
  6dd80d:	mov    QWORD PTR [rbp-0x30],rax
  6dd811:	mov    rax,QWORD PTR [rbp-0x30]
  6dd815:	mov    rdi,rax
  6dd818:	call   0x7df53c
  6dd81d:	mov    DWORD PTR [rbp-0x24],eax
  6dd820:	cmp    QWORD PTR [rbp-0x30],0x0
  6dd825:	je     0x6dd8fb
  6dd82b:	mov    rax,QWORD PTR [rip+0x17ac766]        # 0x1e89f98 ; 0x1e89f98 GOT g_MissionTabFile => 0x2b6d0f0
  6dd832:	mov    rdi,rax
  6dd835:	call   0x4bab46
  6dd83a:	mov    rbx,rax
  6dd83d:	mov    rax,QWORD PTR [rbx]
  6dd840:	add    rax,0x38
  6dd844:	mov    r12,QWORD PTR [rax]
  6dd847:	mov    rax,QWORD PTR [rbp-0x30]
  6dd84b:	mov    rdi,rax
  6dd84e:	call   0x7df53c
  6dd853:	add    eax,0x1
  6dd856:	lea    rdx,[rbp-0x140]
  6dd85d:	mov    r9d,0x104
  6dd863:	mov    r8,rdx
  6dd866:	lea    rcx,[rip+0xcf21c3]        # 0x13cfa30
  6dd86d:	mov    edx,0x2
  6dd872:	mov    esi,eax
  6dd874:	mov    rdi,rbx
  6dd877:	call   r12
  6dd87a:	movzx  eax,BYTE PTR [rbp-0x140]
  6dd881:	test   al,al
  6dd883:	je     0x6dd8cf
  6dd885:	lea    rbx,[rbp-0x140]
  6dd88c:	mov    rax,QWORD PTR [rbp-0x30]
  6dd890:	mov    ecx,0x0
  6dd895:	lea    rdx,[rip+0xcf23ea]        # 0x13cfc86 ; 0x13cfc86 'EndMission'
  6dd89c:	mov    rsi,rbx
  6dd89f:	mov    rdi,rax
  6dd8a2:	call   0x7de764
  6dd8a7:	mov    rax,QWORD PTR [rbp-0x148]
  6dd8ae:	add    rax,0xc0
  6dd8b4:	mov    esi,0x1
  6dd8b9:	mov    rdi,rax
  6dd8bc:	call   0x6e4ade
  6dd8c1:	mov    QWORD PTR [rbp-0x20],rax
  6dd8c5:	mov    rax,QWORD PTR [rbp-0x20]
  6dd8c9:	cmp    rax,QWORD PTR [rbp-0x30]
  6dd8cd:	jne    0x6dd8fa
  6dd8cf:	mov    rax,QWORD PTR [rbp-0x30]
  6dd8d3:	mov    rdi,rax
  6dd8d6:	call   0x7df9fe
  6dd8db:	mov    rax,QWORD PTR [rbp-0x148]
  6dd8e2:	lea    rdx,[rax+0xc0]
  6dd8e9:	mov    rax,QWORD PTR [rbp-0x30]
  6dd8ed:	mov    rsi,rax
  6dd8f0:	mov    rdi,rdx
  6dd8f3:	call   0x6e4b1a
  6dd8f8:	jmp    0x6dd8fb
  6dd8fa:	nop
  6dd8fb:	mov    ebx,DWORD PTR [rbp-0x34]
  6dd8fe:	mov    rax,QWORD PTR [rbp-0x148]
  6dd905:	add    rax,0xc0
  6dd90b:	mov    rdi,rax
  6dd90e:	call   0x4f6fd8
  6dd913:	cmp    ebx,eax
  6dd915:	setb   al
  6dd918:	test   al,al
  6dd91a:	jne    0x6dd7f3
  6dd920:	mov    DWORD PTR [rbp-0x14],0x0
  6dd927:	jmp    0x6dd950
  6dd929:	mov    rax,QWORD PTR [rbp-0x148]
  6dd930:	mov    rdx,QWORD PTR [rax+0x18]
  6dd934:	mov    eax,DWORD PTR [rbp-0x14]
  6dd937:	cdqe
  6dd939:	imul   rax,rax,0x1f88
  6dd940:	lea    rax,[rdx+rax*1]
  6dd944:	mov    rdi,rax
  6dd947:	call   0x6d1c1e
  6dd94c:	add    DWORD PTR [rbp-0x14],0x1
  6dd950:	mov    rax,QWORD PTR [rbp-0x148]
  6dd957:	mov    eax,DWORD PTR [rax+0x28]
  6dd95a:	cmp    eax,DWORD PTR [rbp-0x14]
  6dd95d:	setg   al
  6dd960:	test   al,al
  6dd962:	jne    0x6dd929
  6dd964:	mov    rax,QWORD PTR [rbp-0x148]
  6dd96b:	add    rax,0x38
  6dd96f:	mov    rdi,rax
  6dd972:	call   0x6efad4
  6dd977:	mov    rax,QWORD PTR [rbp-0x148]
  6dd97e:	mov    DWORD PTR [rax+0x8],0xffffffff
  6dd985:	mov    rax,QWORD PTR [rbp-0x148]
  6dd98c:	mov    DWORD PTR [rax+0xc],0xffffffff
  6dd993:	mov    rax,QWORD PTR [rbp-0x148]
  6dd99a:	mov    DWORD PTR [rax+0x10],0xffffffff
  6dd9a1:	mov    rax,QWORD PTR [rbp-0x148]
  6dd9a8:	mov    DWORD PTR [rax+0xab8],0x0
  6dd9b2:	jmp    0x6dd9b8
  6dd9b4:	nop
  6dd9b5:	jmp    0x6dd9b8
  6dd9b7:	nop
  6dd9b8:	add    rsp,0x140
  6dd9bf:	pop    rbx
  6dd9c0:	pop    r12
  6dd9c2:	leave
  6dd9c3:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-6e6eb2.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006e6eb2 <.data+0x2e6eb2>:
  6e6eb2:	push   rbp
  6e6eb3:	mov    rbp,rsp
  6e6eb6:	push   r15
  6e6eb8:	push   r14
  6e6eba:	push   r13
  6e6ebc:	push   r12
  6e6ebe:	push   rbx
  6e6ebf:	sub    rsp,0x28
  6e6ec3:	mov    QWORD PTR [rbp-0x48],rdi
  6e6ec7:	mov    rax,QWORD PTR [rip+0x17a4382]        # 0x1e8b250 ; 0x1e8b250 GOT g_GlobalValue => 0x2e595a0
  6e6ece:	mov    eax,DWORD PTR [rax]
  6e6ed0:	mov    DWORD PTR [rbp-0x34],eax
  6e6ed3:	mov    eax,DWORD PTR [rbp-0x34]
  6e6ed6:	movsxd rbx,eax
  6e6ed9:	imul   rax,rbx,0x18e
  6e6ee0:	add    rax,0x1
  6e6ee4:	shl    rax,0x3
  6e6ee8:	mov    rdi,rax
  6e6eeb:	call   0x1355000 ; 0x1355000 operator new(unsigned long)
  6e6ef0:	mov    r12,rax
  6e6ef3:	mov    rax,r12
  6e6ef6:	mov    QWORD PTR [rax],rbx
  6e6ef9:	mov    rax,r12
  6e6efc:	lea    r13,[rax+0x8]
  6e6f00:	mov    r15,r13
  6e6f03:	lea    rax,[rbx-0x1]
  6e6f07:	mov    r14,rax
  6e6f0a:	jmp    0x6e6f1f
  6e6f0c:	mov    rdi,r15
  6e6f0f:	call   0x6d87cc
  6e6f14:	add    r15,0xc70
  6e6f1b:	sub    r14,0x1
  6e6f1f:	cmp    r14,0xffffffffffffffff
  6e6f23:	setne  al
  6e6f26:	test   al,al
  6e6f28:	jne    0x6e6f0c
  6e6f2a:	jmp    0x6e6f83
  6e6f2c:	mov    r15d,edx
  6e6f2f:	mov    QWORD PTR [rbp-0x50],rax
  6e6f33:	test   r13,r13
  6e6f36:	je     0x6e6f61
  6e6f38:	lea    rax,[rbx-0x1]
  6e6f3c:	sub    rax,r14
  6e6f3f:	imul   rax,rax,0xc70
  6e6f46:	lea    rbx,[r13+rax*1+0x0]
  6e6f4b:	cmp    rbx,r13
  6e6f4e:	je     0x6e6f61
  6e6f50:	sub    rbx,0xc70
  6e6f57:	mov    rdi,rbx
  6e6f5a:	call   0x6d8a6c
  6e6f5f:	jmp    0x6e6f4b
  6e6f61:	mov    rax,QWORD PTR [rbp-0x50]
  6e6f65:	movsxd rdx,r15d
  6e6f68:	mov    ebx,edx
  6e6f6a:	mov    r13,rax
  6e6f6d:	mov    rdi,r12
  6e6f70:	call   0x13543c0 ; 0x13543c0 free
  6e6f75:	mov    rax,r13
  6e6f78:	movsxd rdx,ebx
  6e6f7b:	mov    rdi,rax
  6e6f7e:	call   0x44b828 ; 0x44b828 _Unwind_Resume@plt
  6e6f83:	mov    rax,r12
  6e6f86:	lea    rdx,[rax+0x8]
  6e6f8a:	mov    rax,QWORD PTR [rbp-0x48]
  6e6f8e:	mov    QWORD PTR [rax],rdx
  6e6f91:	mov    rax,QWORD PTR [rbp-0x48]
  6e6f95:	lea    rdx,[rax+0x2d10]
  6e6f9c:	mov    eax,DWORD PTR [rbp-0x34]
  6e6f9f:	mov    esi,eax
  6e6fa1:	mov    rdi,rdx
  6e6fa4:	call   0xf60fc2
  6e6fa9:	add    rsp,0x28
  6e6fad:	pop    rbx
  6e6fae:	pop    r12
  6e6fb0:	pop    r13
  6e6fb2:	pop    r14
  6e6fb4:	pop    r15
  6e6fb6:	leave
  6e6fb7:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-6e7f4e.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006e7f4e <.data+0x2e7f4e>:
  6e7f4e:	push   rbp
  6e7f4f:	mov    rbp,rsp
  6e7f52:	push   r12
  6e7f54:	push   rbx
  6e7f55:	sub    rsp,0x2c0
  6e7f5c:	mov    QWORD PTR [rbp-0x288],rdi
  6e7f63:	mov    QWORD PTR [rbp-0x80],0x0
  6e7f6b:	mov    QWORD PTR [rbp-0x78],0x0
  6e7f73:	mov    QWORD PTR [rbp-0x70],0x0
  6e7f7b:	mov    QWORD PTR [rbp-0x68],0x0
  6e7f83:	mov    DWORD PTR [rbp-0x60],0x0
  6e7f8a:	call   0x44add8 ; 0x44add8 clock@plt
  6e7f8f:	mov    DWORD PTR [rbp-0x4c],eax
  6e7f92:	mov    DWORD PTR [rbp-0x48],0x0
  6e7f99:	jmp    0x6e7ffa
  6e7f9b:	mov    rax,QWORD PTR [rip+0x17a6526]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e7fa2:	mov    rax,QWORD PTR [rax+0x12a9e0]
  6e7fa9:	mov    edx,DWORD PTR [rbp-0x48]
  6e7fac:	mov    esi,edx
  6e7fae:	mov    rdi,rax
  6e7fb1:	call   0x4d4f3c
  6e7fb6:	mov    QWORD PTR [rbp-0x40],rax
  6e7fba:	cmp    QWORD PTR [rbp-0x40],0x0
  6e7fbf:	je     0x6e7ffa
  6e7fc1:	mov    rax,QWORD PTR [rbp-0x40]
  6e7fc5:	mov    eax,DWORD PTR [rax+0x178]
  6e7fcb:	test   eax,eax
  6e7fcd:	jle    0x6e7ffa
  6e7fcf:	mov    rax,QWORD PTR [rip+0x17a64f2]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e7fd6:	mov    eax,DWORD PTR [rax+0x1c]
  6e7fd9:	mov    edx,eax
  6e7fdb:	mov    rax,QWORD PTR [rbp-0x40]
  6e7fdf:	mov    eax,DWORD PTR [rax+0x2fc]
  6e7fe5:	mov    esi,eax
  6e7fe7:	mov    rax,QWORD PTR [rip+0x17a49fa]        # 0x1e8c9e8 ; 0x1e8c9e8 GOT g_GlobalFunction => 0x210aec0
  6e7fee:	lea    rdi,[rax+0x2950]
  6e7ff5:	call   0x64e55c
  6e7ffa:	mov    rax,QWORD PTR [rip+0x17a64c7]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e8001:	mov    rax,QWORD PTR [rax+0x12a9e0]
  6e8008:	mov    edx,DWORD PTR [rbp-0x48]
  6e800b:	mov    esi,edx
  6e800d:	mov    rdi,rax
  6e8010:	call   0x4d56b8
  6e8015:	mov    DWORD PTR [rbp-0x48],eax
  6e8018:	cmp    DWORD PTR [rbp-0x48],0x0
  6e801c:	setne  al
  6e801f:	test   al,al
  6e8021:	jne    0x6e7f9b
  6e8027:	call   0x44add8 ; 0x44add8 clock@plt
  6e802c:	sub    eax,DWORD PTR [rbp-0x4c]
  6e802f:	mov    DWORD PTR [rbp-0x80],eax
  6e8032:	call   0x4f2fdc
  6e8037:	mov    edi,eax
  6e8039:	call   0xc3aa84
  6e803e:	call   0x44add8 ; 0x44add8 clock@plt
  6e8043:	sub    eax,DWORD PTR [rbp-0x4c]
  6e8046:	mov    DWORD PTR [rbp-0x7c],eax
  6e8049:	mov    rax,QWORD PTR [rip+0x17a6478]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e8050:	mov    eax,DWORD PTR [rax+0x172c4c]
  6e8056:	test   eax,eax
  6e8058:	jle    0x6e8099
  6e805a:	mov    rax,QWORD PTR [rip+0x17a6467]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e8061:	mov    eax,DWORD PTR [rax+0x172c4c]
  6e8067:	lea    edx,[rax-0x1]
  6e806a:	mov    rax,QWORD PTR [rip+0x17a6457]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e8071:	mov    DWORD PTR [rax+0x172c4c],edx
  6e8077:	mov    rax,QWORD PTR [rip+0x17a644a]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e807e:	mov    eax,DWORD PTR [rax+0x172c4c]
  6e8084:	test   eax,eax
  6e8086:	jne    0x6e8099
  6e8088:	mov    rax,QWORD PTR [rip+0x17a6439]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e808f:	mov    DWORD PTR [rax+0x172c48],0x0
  6e8099:	mov    rax,QWORD PTR [rip+0x17a3228]        # 0x1e8b2c8 ; 0x1e8b2c8 GOT g_AntiPlugConfig => 0x3000460
  6e80a0:	mov    rdi,rax
  6e80a3:	call   0x8fe8dc
  6e80a8:	test   eax,eax
  6e80aa:	je     0x6e80ce
  6e80ac:	mov    rax,QWORD PTR [rip+0x17a6415]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e80b3:	mov    edx,DWORD PTR [rax+0x1c]
  6e80b6:	mov    rax,QWORD PTR [rbp-0x288]
  6e80bd:	mov    eax,DWORD PTR [rax+0x2d0c]
  6e80c3:	cmp    edx,eax
  6e80c5:	jl     0x6e80ce
  6e80c7:	mov    eax,0x1
  6e80cc:	jmp    0x6e80d3
  6e80ce:	mov    eax,0x0
  6e80d3:	test   al,al
  6e80d5:	je     0x6e8237
  6e80db:	mov    rax,QWORD PTR [rip+0x17a31e6]        # 0x1e8b2c8 ; 0x1e8b2c8 GOT g_AntiPlugConfig => 0x3000460
  6e80e2:	mov    rdi,rax
  6e80e5:	call   0x8feb6e
  6e80ea:	mov    DWORD PTR [rbp-0x34],eax
  6e80ed:	mov    rax,QWORD PTR [rbp-0x288]
  6e80f4:	mov    eax,DWORD PTR [rax+0x2d0c]
  6e80fa:	test   eax,eax
  6e80fc:	jle    0x6e8215
  6e8102:	mov    rax,QWORD PTR [rip+0x17a63bf]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e8109:	mov    eax,DWORD PTR [rax+0x172bb8]
  6e810f:	lea    edx,[rax+0x1]
  6e8112:	mov    rax,QWORD PTR [rip+0x17a63af]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e8119:	mov    DWORD PTR [rax+0x172bb8],edx
  6e811f:	mov    rax,QWORD PTR [rip+0x17a63a2]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e8126:	mov    ebx,DWORD PTR [rax+0x172bb8]
  6e812c:	mov    rax,QWORD PTR [rip+0x17a3195]        # 0x1e8b2c8 ; 0x1e8b2c8 GOT g_AntiPlugConfig => 0x3000460
  6e8133:	mov    rdi,rax
  6e8136:	call   0x8fe8be
  6e813b:	cmp    ebx,eax
  6e813d:	sete   al
  6e8140:	test   al,al
  6e8142:	je     0x6e8160
  6e8144:	mov    rax,QWORD PTR [rip+0x17a317d]        # 0x1e8b2c8 ; 0x1e8b2c8 GOT g_AntiPlugConfig => 0x3000460
  6e814b:	mov    rdi,rax
  6e814e:	call   0x8fede0
  6e8153:	mov    rdx,QWORD PTR [rip+0x17a636e]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e815a:	mov    DWORD PTR [rdx+0x172bb8],eax
  6e8160:	lea    rax,[rbp-0x280]
  6e8167:	mov    rdi,rax
  6e816a:	call   0x44b0f8 ; 0x44b0f8 _ZNSt14basic_ofstreamIcSt11char_traitsIcEEC1Ev@plt
  6e816f:	mov    esi,0x20
  6e8174:	mov    edi,0x10
  6e8179:	call   0x6ee8d1
  6e817e:	mov    edx,eax
  6e8180:	lea    rax,[rbp-0x280]
  6e8187:	lea    rsi,[rip+0xce96e4]        # 0x13d1872 ; 0x13d1872 'AntiPlugPicIdx.txt'
  6e818e:	mov    rdi,rax
  6e8191:	call   0x44bfe8 ; 0x44bfe8 _ZNSt14basic_ofstreamIcSt11char_traitsIcEE4openEPKcSt13_Ios_Openmode@plt
  6e8196:	lea    rax,[rbp-0x280]
  6e819d:	add    rax,0xf8
  6e81a3:	mov    rdi,rax
  6e81a6:	call   0x44aed8 ; 0x44aed8 _ZNKSt9basic_iosIcSt11char_traitsIcEEcvPvEv@plt
  6e81ab:	test   rax,rax
  6e81ae:	setne  al
  6e81b1:	test   al,al
  6e81b3:	je     0x6e8206
  6e81b5:	mov    rax,QWORD PTR [rip+0x17a630c]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e81bc:	mov    edx,DWORD PTR [rax+0x172bb8]
  6e81c2:	lea    rax,[rbp-0x280]
  6e81c9:	mov    esi,edx
  6e81cb:	mov    rdi,rax
  6e81ce:	call   0x44b278 ; 0x44b278 _ZNSolsEi@plt
  6e81d3:	lea    rax,[rbp-0x280]
  6e81da:	mov    rdi,rax
  6e81dd:	call   0x44bd98 ; 0x44bd98 _ZNSt14basic_ofstreamIcSt11char_traitsIcEE5closeEv@plt
  6e81e2:	jmp    0x6e8206
  6e81e4:	mov    ebx,edx
  6e81e6:	mov    r12,rax
  6e81e9:	lea    rax,[rbp-0x280]
  6e81f0:	mov    rdi,rax
  6e81f3:	call   0x44bac8 ; 0x44bac8 _ZNSt14basic_ofstreamIcSt11char_traitsIcEED1Ev@plt
  6e81f8:	mov    rax,r12
  6e81fb:	movsxd rdx,ebx
  6e81fe:	mov    rdi,rax
  6e8201:	call   0x44b828 ; 0x44b828 _Unwind_Resume@plt
  6e8206:	lea    rax,[rbp-0x280]
  6e820d:	mov    rdi,rax
  6e8210:	call   0x44bac8 ; 0x44bac8 _ZNSt14basic_ofstreamIcSt11char_traitsIcEED1Ev@plt
  6e8215:	mov    rax,QWORD PTR [rip+0x17a62ac]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e821c:	mov    edx,DWORD PTR [rax+0x1c]
  6e821f:	mov    eax,DWORD PTR [rbp-0x34]
  6e8222:	imul   eax,eax,0x438
  6e8228:	add    edx,eax
  6e822a:	mov    rax,QWORD PTR [rbp-0x288]
  6e8231:	mov    DWORD PTR [rax+0x2d0c],edx
  6e8237:	mov    rax,QWORD PTR [rip+0x17a36aa]        # 0x1e8b8e8 ; 0x1e8b8e8 GOT g_GlobalMissionArray => 0x278ff60
  6e823e:	mov    rdi,rax
  6e8241:	call   0x6eeb1e
  6e8246:	call   0x44add8 ; 0x44add8 clock@plt
  6e824b:	sub    eax,DWORD PTR [rbp-0x4c]
  6e824e:	mov    DWORD PTR [rbp-0x78],eax
  6e8251:	mov    rax,QWORD PTR [rip+0x17a6270]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e8258:	mov    eax,DWORD PTR [rax+0x1c]
  6e825b:	and    eax,0xf
  6e825e:	test   eax,eax
  6e8260:	jne    0x6e82c5
  6e8262:	mov    edi,0x0
  6e8267:	call   0x44b9d8 ; 0x44b9d8 time@plt
  6e826c:	mov    QWORD PTR [rbp-0x58],rax
  6e8270:	mov    rax,QWORD PTR [rbp-0x58]
  6e8274:	mov    edx,eax
  6e8276:	mov    rax,QWORD PTR [rip+0x17a624b]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e827d:	mov    DWORD PTR [rax+0x24],edx
  6e8280:	lea    rax,[rbp-0x58]
  6e8284:	mov    rdi,rax
  6e8287:	call   0x44b868 ; 0x44b868 localtime@plt
  6e828c:	mov    QWORD PTR [rbp-0x30],rax
  6e8290:	mov    rax,QWORD PTR [rbp-0x30]
  6e8294:	mov    r12d,DWORD PTR [rax+0x4]
  6e8298:	mov    rax,QWORD PTR [rbp-0x30]
  6e829c:	mov    ebx,DWORD PTR [rax+0x8]
  6e829f:	call   0xd5f486
  6e82a4:	mov    edx,r12d
  6e82a7:	mov    esi,ebx
  6e82a9:	mov    rdi,rax
  6e82ac:	call   0xd5f93a
  6e82b1:	call   0xd6d65a
  6e82b6:	mov    rdx,QWORD PTR [rbp-0x30]
  6e82ba:	mov    rsi,rdx
  6e82bd:	mov    rdi,rax
  6e82c0:	call   0xd6ec8a
  6e82c5:	call   0x44add8 ; 0x44add8 clock@plt
  6e82ca:	sub    eax,DWORD PTR [rbp-0x4c]
  6e82cd:	mov    DWORD PTR [rbp-0x74],eax
  6e82d0:	mov    rax,QWORD PTR [rip+0x17a4f69]        # 0x1e8d240 ; 0x1e8d240 GOT nActiveRegionCount => 0x27b12a0
  6e82d7:	mov    DWORD PTR [rax],0x0
  6e82dd:	mov    DWORD PTR [rbp-0x24],0x0
  6e82e4:	jmp    0x6e8396
  6e82e9:	mov    rax,QWORD PTR [rbp-0x288]
  6e82f0:	mov    rdx,QWORD PTR [rax]
  6e82f3:	mov    eax,DWORD PTR [rbp-0x24]
  6e82f6:	cdqe
  6e82f8:	imul   rax,rax,0xc70
  6e82ff:	lea    rax,[rdx+rax*1]
  6e8303:	mov    rdi,rax
  6e8306:	call   0x6d9762
  6e830b:	test   eax,eax
  6e830d:	sete   al
  6e8310:	test   al,al
  6e8312:	je     0x6e8392
  6e8314:	mov    rax,QWORD PTR [rbp-0x288]
  6e831b:	mov    rdx,QWORD PTR [rax]
  6e831e:	mov    eax,DWORD PTR [rbp-0x24]
  6e8321:	cdqe
  6e8323:	imul   rax,rax,0xc70
  6e832a:	lea    rax,[rdx+rax*1]
  6e832e:	mov    eax,DWORD PTR [rax+0xc]
  6e8331:	lea    edx,[rax-0x10000]
  6e8337:	mov    rax,QWORD PTR [rbp-0x288]
  6e833e:	add    rax,0x2d10
  6e8344:	mov    esi,edx
  6e8346:	mov    rdi,rax
  6e8349:	call   0xf6108e
  6e834e:	mov    rax,QWORD PTR [rbp-0x288]
  6e8355:	mov    rdx,QWORD PTR [rax]
  6e8358:	mov    eax,DWORD PTR [rbp-0x24]
  6e835b:	cdqe
  6e835d:	imul   rax,rax,0xc70
  6e8364:	lea    rax,[rdx+rax*1]
  6e8368:	mov    rdi,rax
  6e836b:	call   0x6dd7ac
  6e8370:	mov    rax,QWORD PTR [rbp-0x288]
  6e8377:	mov    rdx,QWORD PTR [rax]
  6e837a:	mov    eax,DWORD PTR [rbp-0x24]
  6e837d:	cdqe
  6e837f:	imul   rax,rax,0xc70
  6e8386:	lea    rax,[rdx+rax*1]
  6e838a:	mov    rdi,rax
  6e838d:	call   0x6d8bac
  6e8392:	add    DWORD PTR [rbp-0x24],0x1
  6e8396:	mov    rax,QWORD PTR [rip+0x17a2eb3]        # 0x1e8b250 ; 0x1e8b250 GOT g_GlobalValue => 0x2e595a0
  6e839d:	mov    eax,DWORD PTR [rax]
  6e839f:	cmp    eax,DWORD PTR [rbp-0x24]
  6e83a2:	setg   al
  6e83a5:	test   al,al
  6e83a7:	jne    0x6e82e9
  6e83ad:	mov    rax,QWORD PTR [rip+0x17a6114]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e83b4:	mov    eax,DWORD PTR [rax+0x1c]
  6e83b7:	mov    esi,eax
  6e83b9:	mov    rax,QWORD PTR [rip+0x17a12d8]        # 0x1e89698 ; 0x1e89698 GOT g_KSG_ExtPoint => 0x2f7dfa0
  6e83c0:	mov    rdi,rax
  6e83c3:	call   0x8dc32e
  6e83c8:	mov    rax,QWORD PTR [rip+0x17a60f9]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e83cf:	mov    eax,DWORD PTR [rax+0x24]
  6e83d2:	mov    esi,eax
  6e83d4:	mov    rax,QWORD PTR [rip+0x17a460d]        # 0x1e8c9e8 ; 0x1e8c9e8 GOT g_GlobalFunction => 0x210aec0
  6e83db:	mov    rdi,rax
  6e83de:	call   0xa4a504
  6e83e3:	mov    rax,QWORD PTR [rbp-0x288]
  6e83ea:	mov    rdi,rax
  6e83ed:	call   0x6e8a42
  6e83f2:	call   0x44add8 ; 0x44add8 clock@plt
  6e83f7:	sub    eax,DWORD PTR [rbp-0x4c]
  6e83fa:	mov    DWORD PTR [rbp-0x70],eax
  6e83fd:	mov    rax,QWORD PTR [rip+0x17a60c4]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e8404:	mov    eax,DWORD PTR [rax+0x1c]
  6e8407:	and    eax,0xf
  6e840a:	test   eax,eax
  6e840c:	jne    0x6e8421
  6e840e:	mov    rax,QWORD PTR [rbp-0x288]
  6e8415:	add    rax,0x18
  6e8419:	mov    rdi,rax
  6e841c:	call   0x81c3da
  6e8421:	mov    rax,QWORD PTR [rip+0x17a60a0]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e8428:	mov    eax,DWORD PTR [rax+0x1c]
  6e842b:	and    eax,0x3fff
  6e8430:	test   eax,eax
  6e8432:	jne    0x6e85de
  6e8438:	lea    rsi,[rip+0xce9449]        # 0x13d1888 ; 0x13d1888 '# PlayerCount in every subworld:\n'
  6e843f:	mov    edi,0x6
  6e8444:	mov    eax,0x0
  6e8449:	call   0xf6029c
  6e844e:	mov    DWORD PTR [rbp-0x20],0x0
  6e8455:	mov    DWORD PTR [rbp-0x1c],0x0
  6e845c:	jmp    0x6e8522
  6e8461:	mov    rax,QWORD PTR [rbp-0x288]
  6e8468:	mov    rdx,QWORD PTR [rax]
  6e846b:	mov    eax,DWORD PTR [rbp-0x1c]
  6e846e:	cdqe
  6e8470:	imul   rax,rax,0xc70
  6e8477:	lea    rax,[rdx+rax*1]
  6e847b:	mov    eax,DWORD PTR [rax+0xc]
  6e847e:	cmp    eax,0xffffffff
  6e8481:	je     0x6e851d
  6e8487:	mov    rax,QWORD PTR [rbp-0x288]
  6e848e:	mov    rdx,QWORD PTR [rax]
  6e8491:	mov    eax,DWORD PTR [rbp-0x1c]
  6e8494:	cdqe
  6e8496:	imul   rax,rax,0xc70
  6e849d:	lea    rax,[rdx+rax*1]
  6e84a1:	mov    rdi,rax
  6e84a4:	call   0x6d9106
  6e84a9:	mov    DWORD PTR [rbp-0x18],eax
  6e84ac:	cmp    DWORD PTR [rbp-0x18],0x0
  6e84b0:	je     0x6e851e
  6e84b2:	mov    eax,DWORD PTR [rbp-0x18]
  6e84b5:	add    DWORD PTR [rbp-0x20],eax
  6e84b8:	mov    rax,QWORD PTR [rbp-0x288]
  6e84bf:	mov    rdx,QWORD PTR [rax]
  6e84c2:	mov    eax,DWORD PTR [rbp-0x1c]
  6e84c5:	cdqe
  6e84c7:	imul   rax,rax,0xc70
  6e84ce:	lea    rax,[rdx+rax*1]
  6e84d2:	mov    rdi,rax
  6e84d5:	call   0x44c0f8 ; 0x44c0f8 _ZNKSs5c_strEv@plt
  6e84da:	mov    rdx,rax
  6e84dd:	mov    rax,QWORD PTR [rbp-0x288]
  6e84e4:	mov    rcx,QWORD PTR [rax]
  6e84e7:	mov    eax,DWORD PTR [rbp-0x1c]
  6e84ea:	cdqe
  6e84ec:	imul   rax,rax,0xc70
  6e84f3:	lea    rax,[rcx+rax*1]
  6e84f7:	mov    eax,DWORD PTR [rax+0xc]
  6e84fa:	mov    ecx,DWORD PTR [rbp-0x18]
  6e84fd:	mov    r8d,ecx
  6e8500:	mov    rcx,rdx
  6e8503:	mov    edx,eax
  6e8505:	lea    rsi,[rip+0xce939e]        # 0x13d18aa ; 0x13d18aa ' %d-%s : %d\n'
  6e850c:	mov    edi,0x6
  6e8511:	mov    eax,0x0
  6e8516:	call   0xf6029c
  6e851b:	jmp    0x6e851e
  6e851d:	nop
  6e851e:	add    DWORD PTR [rbp-0x1c],0x1
  6e8522:	mov    rax,QWORD PTR [rip+0x17a2d27]        # 0x1e8b250 ; 0x1e8b250 GOT g_GlobalValue => 0x2e595a0
  6e8529:	mov    eax,DWORD PTR [rax]
  6e852b:	cmp    eax,DWORD PTR [rbp-0x1c]
  6e852e:	setg   al
  6e8531:	test   al,al
  6e8533:	jne    0x6e8461
  6e8539:	mov    eax,DWORD PTR [rbp-0x20]
  6e853c:	mov    edx,eax
  6e853e:	lea    rsi,[rip+0xce9373]        # 0x13d18b8 ; 0x13d18b8 '# TotalPlayerCount in this GameSvr : %d.\n'
  6e8545:	mov    edi,0x6
  6e854a:	mov    eax,0x0
  6e854f:	call   0xf6029c
  6e8554:	mov    rax,QWORD PTR [rip+0x17a5f6d]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e855b:	mov    rax,QWORD PTR [rax+0x12a9e0]
  6e8562:	mov    rdi,rax
  6e8565:	call   0x4d532e
  6e856a:	mov    edx,eax
  6e856c:	lea    rsi,[rip+0xce9375]        # 0x13d18e8 ; 0x13d18e8 '# TotalPlayerCount in player list : %d.\n'
  6e8573:	mov    edi,0x6
  6e8578:	mov    eax,0x0
  6e857d:	call   0xf6029c
  6e8582:	mov    rax,QWORD PTR [rip+0x17a5f3f]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e8589:	mov    rax,QWORD PTR [rax+0x12a9e8]
  6e8590:	mov    rdi,rax
  6e8593:	call   0x4d527c
  6e8598:	mov    edx,eax
  6e859a:	lea    rsi,[rip+0xce9377]        # 0x13d1918 ; 0x13d1918 '# TotalNpcCount in npc list : %d.\n'
  6e85a1:	mov    edi,0x6
  6e85a6:	mov    eax,0x0
  6e85ab:	call   0xf6029c
  6e85b0:	mov    rax,QWORD PTR [rip+0x17a5f11]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e85b7:	mov    rax,QWORD PTR [rax+0x12a9f8]
  6e85be:	mov    rdi,rax
  6e85c1:	call   0x6eebae
  6e85c6:	mov    edx,eax
  6e85c8:	lea    rsi,[rip+0xce9371]        # 0x13d1940 ; 0x13d1940 '# TotalItemCount in item list : %d.\n'
  6e85cf:	mov    edi,0x6
  6e85d4:	mov    eax,0x0
  6e85d9:	call   0xf6029c
  6e85de:	call   0x44add8 ; 0x44add8 clock@plt
  6e85e3:	sub    eax,DWORD PTR [rbp-0x4c]
  6e85e6:	mov    DWORD PTR [rbp-0x6c],eax
  6e85e9:	mov    rax,QWORD PTR [rip+0x17a5ed8]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e85f0:	lea    rdi,[rax+0x12aa00]
  6e85f7:	call   0x77dc06
  6e85fc:	call   0x44add8 ; 0x44add8 clock@plt
  6e8601:	sub    eax,DWORD PTR [rbp-0x4c]
  6e8604:	mov    DWORD PTR [rbp-0x68],eax
  6e8607:	mov    rax,QWORD PTR [rip+0x17a5eba]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e860e:	lea    rdi,[rax+0x172d48]
  6e8615:	call   0xa1a6c0
  6e861a:	mov    rax,QWORD PTR [rip+0x17a5ea7]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e8621:	lea    rdi,[rax+0x172db0]
  6e8628:	call   0xa2d3f0
  6e862d:	mov    rax,QWORD PTR [rip+0x17a5e94]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e8634:	lea    rdi,[rax+0x172de8]
  6e863b:	call   0xa78d2a
  6e8640:	call   0x44add8 ; 0x44add8 clock@plt
  6e8645:	sub    eax,DWORD PTR [rbp-0x4c]
  6e8648:	mov    DWORD PTR [rbp-0x64],eax
  6e864b:	mov    rax,QWORD PTR [rip+0x17a377e]        # 0x1e8bdd0 ; 0x1e8bdd0 GOT g_GestConventionRank => 0x3827200
  6e8652:	mov    rdi,rax
  6e8655:	call   0xaf176e
  6e865a:	call   0x44add8 ; 0x44add8 clock@plt
  6e865f:	sub    eax,DWORD PTR [rbp-0x4c]
  6e8662:	mov    DWORD PTR [rbp-0x60],eax
  6e8665:	call   0x44add8 ; 0x44add8 clock@plt
  6e866a:	mov    DWORD PTR [rbp-0x44],eax
  6e866d:	mov    eax,DWORD PTR [rbp-0x4c]
  6e8670:	mov    edx,DWORD PTR [rbp-0x44]
  6e8673:	mov    ecx,edx
  6e8675:	sub    ecx,eax
  6e8677:	mov    eax,ecx
  6e8679:	cmp    eax,0xf4240
  6e867e:	jbe    0x6e8737
  6e8684:	mov    DWORD PTR [rbp-0x14],0x8
  6e868b:	jmp    0x6e86b2
  6e868d:	mov    ecx,DWORD PTR [rbp-0x14]
  6e8690:	mov    eax,DWORD PTR [rbp-0x14]
  6e8693:	cdqe
  6e8695:	mov    edx,DWORD PTR [rbp+rax*4-0x80]
  6e8699:	mov    eax,DWORD PTR [rbp-0x14]
  6e869c:	sub    eax,0x1
  6e869f:	cdqe
  6e86a1:	mov    eax,DWORD PTR [rbp+rax*4-0x80]
  6e86a5:	sub    edx,eax
  6e86a7:	movsxd rax,ecx
  6e86aa:	mov    DWORD PTR [rbp+rax*4-0x80],edx
  6e86ae:	sub    DWORD PTR [rbp-0x14],0x1
  6e86b2:	cmp    DWORD PTR [rbp-0x14],0x0
  6e86b6:	setg   al
  6e86b9:	test   al,al
  6e86bb:	jne    0x6e868d
  6e86bd:	mov    r10d,DWORD PTR [rbp-0x60]
  6e86c1:	mov    r9d,DWORD PTR [rbp-0x64]
  6e86c5:	mov    r8d,DWORD PTR [rbp-0x68]
  6e86c9:	mov    edi,DWORD PTR [rbp-0x6c]
  6e86cc:	mov    esi,DWORD PTR [rbp-0x70]
  6e86cf:	mov    ebx,DWORD PTR [rbp-0x74]
  6e86d2:	mov    ecx,DWORD PTR [rbp-0x78]
  6e86d5:	mov    edx,DWORD PTR [rbp-0x7c]
  6e86d8:	mov    r11d,DWORD PTR [rbp-0x80]
  6e86dc:	mov    eax,DWORD PTR [rbp-0x4c]
  6e86df:	mov    r12d,DWORD PTR [rbp-0x44]
  6e86e3:	sub    r12d,eax
  6e86e6:	mov    rax,QWORD PTR [rip+0x17a5ddb]        # 0x1e8e4c8 ; 0x1e8e4c8 GOT g_GlobalVariable => 0x1f67ea0
  6e86ed:	mov    eax,DWORD PTR [rax+0x1c]
  6e86f0:	mov    DWORD PTR [rsp+0x38],r10d
  6e86f5:	mov    DWORD PTR [rsp+0x30],r9d
  6e86fa:	mov    DWORD PTR [rsp+0x28],r8d
  6e86ff:	mov    DWORD PTR [rsp+0x20],edi
  6e8703:	mov    DWORD PTR [rsp+0x18],esi
  6e8707:	mov    DWORD PTR [rsp+0x10],ebx
  6e870b:	mov    DWORD PTR [rsp+0x8],ecx
  6e870f:	mov    DWORD PTR [rsp],edx
  6e8712:	mov    r9d,r11d
  6e8715:	mov    r8d,r12d
  6e8718:	lea    rcx,[rip+0xce9246]        # 0x13d1965 ; 0x13d1965 'KSubWorldSet::MainLoop'
  6e871f:	mov    edx,eax
  6e8721:	lea    rsi,[rip+0xce9258]        # 0x13d1980 ; 0x13d1980 '[Frame %u][%s] cost too much time[%u] Step cost[%u %u %u %u %u %u %u %u %u]'
  6e8728:	mov    edi,0x4
  6e872d:	mov    eax,0x0
  6e8732:	call   0xf6029c
  6e8737:	add    rsp,0x2c0
  6e873e:	pop    rbx
  6e873f:	pop    r12
  6e8741:	leave
  6e8742:	ret
  6e8743:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-6e8744.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006e8744 <.data+0x2e8744>:
  6e8744:	push   rbp
  6e8745:	mov    rbp,rsp
  6e8748:	sub    rsp,0x20
  6e874c:	mov    QWORD PTR [rbp-0x18],rdi
  6e8750:	mov    DWORD PTR [rbp-0x4],0x0
  6e8757:	jmp    0x6e877c
  6e8759:	mov    rax,QWORD PTR [rbp-0x18]
  6e875d:	mov    rdx,QWORD PTR [rax]
  6e8760:	mov    eax,DWORD PTR [rbp-0x4]
  6e8763:	cdqe
  6e8765:	imul   rax,rax,0xc70
  6e876c:	lea    rax,[rdx+rax*1]
  6e8770:	mov    rdi,rax
  6e8773:	call   0x6dced2
  6e8778:	add    DWORD PTR [rbp-0x4],0x1
  6e877c:	mov    rax,QWORD PTR [rip+0x17a2acd]        # 0x1e8b250 ; 0x1e8b250 GOT g_GlobalValue => 0x2e595a0
  6e8783:	mov    eax,DWORD PTR [rax]
  6e8785:	cmp    eax,DWORD PTR [rbp-0x4]
  6e8788:	setg   al
  6e878b:	test   al,al
  6e878d:	jne    0x6e8759
  6e878f:	leave
  6e8790:	ret
  6e8791:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-6ef994.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006ef994 <.data+0x2ef994>:
  6ef994:	push   rbp
  6ef995:	mov    rbp,rsp
  6ef998:	sub    rsp,0x20
  6ef99c:	mov    QWORD PTR [rbp-0x18],rdi
  6ef9a0:	mov    QWORD PTR [rbp-0x20],rsi
  6ef9a4:	mov    QWORD PTR [rbp-0x8],0x0
  6ef9ac:	mov    rax,QWORD PTR [rbp-0x18]
  6ef9b0:	mov    rdi,rax
  6ef9b3:	call   0x4f23a8
  6ef9b8:	mov    QWORD PTR [rbp-0x8],rax
  6ef9bc:	cmp    QWORD PTR [rbp-0x8],0x0
  6ef9c1:	je     0x6efa2a
  6ef9c3:	mov    rax,QWORD PTR [rbp-0x8]
  6ef9c7:	mov    edx,DWORD PTR [rax+0x18]
  6ef9ca:	mov    rax,QWORD PTR [rbp-0x20]
  6ef9ce:	mov    DWORD PTR [rax+0x18],edx
  6ef9d1:	mov    rax,QWORD PTR [rbp-0x8]
  6ef9d5:	lea    rcx,[rax+0x1c]
  6ef9d9:	mov    rax,QWORD PTR [rbp-0x20]
  6ef9dd:	add    rax,0x1c
  6ef9e1:	mov    edx,0xc
  6ef9e6:	mov    rsi,rcx
  6ef9e9:	mov    rdi,rax
  6ef9ec:	call   0x44bfc8 ; 0x44bfc8 memcpy@plt
  6ef9f1:	mov    rax,QWORD PTR [rbp-0x8]
  6ef9f5:	mov    rdi,rax
  6ef9f8:	call   0x4f2344
  6ef9fd:	cmp    QWORD PTR [rbp-0x8],0x0
  6efa02:	je     0x6efa1b
  6efa04:	mov    rax,QWORD PTR [rbp-0x8]
  6efa08:	mov    rax,QWORD PTR [rax]
  6efa0b:	add    rax,0x8
  6efa0f:	mov    rax,QWORD PTR [rax]
  6efa12:	mov    rdx,QWORD PTR [rbp-0x8]
  6efa16:	mov    rdi,rdx
  6efa19:	call   rax
  6efa1b:	mov    QWORD PTR [rbp-0x8],0x0
  6efa23:	mov    eax,0x1
  6efa28:	jmp    0x6efa2f
  6efa2a:	mov    eax,0x0
  6efa2f:	leave
  6efa30:	ret
  6efa31:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-f6295a.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000f6295a <.data+0xb6295a>:
  f6295a:	push   rbp
  f6295b:	mov    rbp,rsp
  f6295e:	sub    rsp,0x10
  f62962:	mov    QWORD PTR [rbp-0x8],rdi
  f62966:	mov    rax,QWORD PTR [rbp-0x8]
  f6296a:	mov    esi,0x0
  f6296f:	mov    rdi,rax
  f62972:	call   0x44b548 ; 0x44b548 gettimeofday@plt
  f62977:	leave
  f62978:	ret
  f62979:	nop


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/lifecycle-function-f6299e.asm

/workspace/scratch/82170c2f696a/gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000f6299e <.data+0xb6299e>:
  f6299e:	push   rbp
  f6299f:	mov    rbp,rsp
  f629a2:	push   rbx
  f629a3:	sub    rsp,0x28
  f629a7:	mov    QWORD PTR [rbp-0x28],rdi
  f629ab:	lea    rax,[rbp-0x20]
  f629af:	mov    esi,0x0
  f629b4:	mov    rdi,rax
  f629b7:	call   0x44b548 ; 0x44b548 gettimeofday@plt
  f629bc:	mov    rdx,QWORD PTR [rbp-0x20]
  f629c0:	mov    rax,QWORD PTR [rbp-0x28]
  f629c4:	mov    rax,QWORD PTR [rax]
  f629c7:	mov    rcx,rdx
  f629ca:	sub    rcx,rax
  f629cd:	mov    rax,rcx
  f629d0:	imul   ebx,eax,0x3e8
  f629d6:	mov    rcx,QWORD PTR [rbp-0x18]
  f629da:	movabs rdx,0x20c49ba5e353f7cf
  f629e4:	mov    rax,rcx
  f629e7:	imul   rdx
  f629ea:	sar    rdx,0x7
  f629ee:	mov    rax,rcx
  f629f1:	sar    rax,0x3f
  f629f5:	mov    rcx,rdx
  f629f8:	sub    rcx,rax
  f629fb:	mov    rax,rcx
  f629fe:	lea    eax,[rbx+rax*1]
  f62a01:	add    rsp,0x28
  f62a05:	pop    rbx
  f62a06:	leave
  f62a07:	ret

