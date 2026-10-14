  4dc368:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc36c:	8b 80 30 68 00 00	mov    eax,DWORD PTR [rax+0x6830]
  4dc372:	83 f8 01	cmp    eax,0x1
  4dc375:	75 1d	jne    4dc394
  4dc377:	48 8b 45 a8	mov    rax,QWORD PTR [rbp-0x58]
  4dc37b:	0f b7 80 d6 00 00 00	movzx  eax,WORD PTR [rax+0xd6]
  4dc382:	66 83 f8 36	cmp    ax,0x36
  4dc386:	7e 0c	jle    4dc394
  4dc388:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc38c:	48 89 c7	mov    rdi,rax
  4dc38f:	e8 ee a8 00 00	call   4e6c82
  4dc394:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc398:	48 89 c7	mov    rdi,rax
  4dc39b:	e8 0e 5f 00 00	call   4e22ae
  4dc3a0:	48 8b 05 21 21 9b 01	mov    rax,QWORD PTR [rip+0x19b2121]        # 1e8e4c8
  4dc3a7:	8b 48 1c	mov    ecx,DWORD PTR [rax+0x1c]
  4dc3aa:	ba 07 45 2e c2	mov    edx,0xc22e4507
  4dc3af:	89 c8	mov    eax,ecx
  4dc3b1:	f7 ea	imul   edx
  4dc3b3:	8d 04 0a	lea    eax,[rdx+rcx*1]
  4dc3b6:	89 c2	mov    edx,eax
  4dc3b8:	c1 fa 0d	sar    edx,0xd
  4dc3bb:	89 c8	mov    eax,ecx
  4dc3bd:	c1 f8 1f	sar    eax,0x1f
  4dc3c0:	89 d3	mov    ebx,edx
  4dc3c2:	29 c3	sub    ebx,eax
  4dc3c4:	89 d8	mov    eax,ebx
  4dc3c6:	69 c0 30 2a 00 00	imul   eax,eax,0x2a30
  4dc3cc:	89 ca	mov    edx,ecx
  4dc3ce:	29 c2	sub    edx,eax
  4dc3d0:	89 d0	mov    eax,edx
  4dc3d2:	85 c0	test   eax,eax
  4dc3d4:	0f 85 91 00 00 00	jne    4dc46b
  4dc3da:	48 8b 45 a8	mov    rax,QWORD PTR [rbp-0x58]
  4dc3de:	0f b7 80 d6 00 00 00	movzx  eax,WORD PTR [rax+0xd6]
  4dc3e5:	98	cwde
  4dc3e6:	89 c6	mov    esi,eax
  4dc3e8:	48 8b 05 d9 20 9b 01	mov    rax,QWORD PTR [rip+0x19b20d9]        # 1e8e4c8
  4dc3ef:	48 8d 78 28	lea    rdi,[rax+0x28]
  4dc3f3:	e8 fe 19 ff ff	call   4cddf6
  4dc3f8:	89 45 bc	mov    DWORD PTR [rbp-0x44],eax
  4dc3fb:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc3ff:	48 89 c7	mov    rdi,rax
  4dc402:	e8 5d 84 00 00	call   4e4864
  4dc407:	48 8b 55 88	mov    rdx,QWORD PTR [rbp-0x78]
  4dc40b:	8b 92 98 2a 09 00	mov    edx,DWORD PTR [rdx+0x92a98]
  4dc411:	83 c2 01	add    edx,0x1
  4dc414:	6b d2 64	imul   edx,edx,0x64
  4dc417:	89 c1	mov    ecx,eax
  4dc419:	0f af ca	imul   ecx,edx
  4dc41c:	ba 1f 85 eb 51	mov    edx,0x51eb851f
  4dc421:	89 c8	mov    eax,ecx
  4dc423:	f7 ea	imul   edx
  4dc425:	c1 fa 05	sar    edx,0x5
  4dc428:	89 c8	mov    eax,ecx
  4dc42a:	c1 f8 1f	sar    eax,0x1f
  4dc42d:	89 d1	mov    ecx,edx
  4dc42f:	29 c1	sub    ecx,eax
  4dc431:	89 c8	mov    eax,ecx
  4dc433:	89 45 c0	mov    DWORD PTR [rbp-0x40],eax
  4dc436:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc43a:	8b 80 90 2a 09 00	mov    eax,DWORD PTR [rax+0x92a90]
  4dc440:	89 c2	mov    edx,eax
  4dc442:	03 55 c0	add    edx,DWORD PTR [rbp-0x40]
  4dc445:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc449:	89 90 90 2a 09 00	mov    DWORD PTR [rax+0x92a90],edx
  4dc44f:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc453:	8b 80 90 2a 09 00	mov    eax,DWORD PTR [rax+0x92a90]
  4dc459:	3b 45 bc	cmp    eax,DWORD PTR [rbp-0x44]
  4dc45c:	7e 0d	jle    4dc46b
  4dc45e:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc462:	8b 55 bc	mov    edx,DWORD PTR [rbp-0x44]
  4dc465:	89 90 90 2a 09 00	mov    DWORD PTR [rax+0x92a90],edx
  4dc46b:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc46f:	be 00 80 00 00	mov    esi,0x8000
  4dc474:	48 89 c7	mov    rdi,rax
  4dc477:	e8 3c 85 ff ff	call   4d49b8
  4dc47c:	85 c0	test   eax,eax
  4dc47e:	0f 94 c0	sete   al
  4dc481:	84 c0	test   al,al
  4dc483:	0f 84 f9 00 00 00	je     4dc582
  4dc489:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc48d:	48 05 f8 68 00 00	add    rax,0x68f8
  4dc493:	be 26 0a 00 00	mov    esi,0xa26
  4dc498:	48 89 c7	mov    rdi,rax
  4dc49b:	e8 42 9d 30 00	call   7e61e2
  4dc4a0:	89 45 c4	mov    DWORD PTR [rbp-0x3c],eax
  4dc4a3:	48 8d 45 80	lea    rax,[rbp-0x80]
  4dc4a7:	48 89 c7	mov    rdi,rax
  4dc4aa:	e8 b9 f3 f6 ff	call   44b868
  4dc4af:	48 89 45 c8	mov    QWORD PTR [rbp-0x38],rax
  4dc4b3:	48 c7 45 90 00 00 00 00	mov    QWORD PTR [rbp-0x70],0x0
  4dc4bb:	c6 45 98 00	mov    BYTE PTR [rbp-0x68],0x0
  4dc4bf:	48 8b 45 c8	mov    rax,QWORD PTR [rbp-0x38]
  4dc4c3:	8b 48 0c	mov    ecx,DWORD PTR [rax+0xc]
  4dc4c6:	48 8b 45 c8	mov    rax,QWORD PTR [rbp-0x38]
  4dc4ca:	8b 40 10	mov    eax,DWORD PTR [rax+0x10]
  4dc4cd:	8d 58 01	lea    ebx,[rax+0x1]
  4dc4d0:	48 8b 45 c8	mov    rax,QWORD PTR [rbp-0x38]
  4dc4d4:	8b 40 14	mov    eax,DWORD PTR [rax+0x14]
  4dc4d7:	8d 90 6c 07 00 00	lea    edx,[rax+0x76c]
  4dc4dd:	48 8d 45 90	lea    rax,[rbp-0x70]
  4dc4e1:	41 89 c9	mov    r9d,ecx
  4dc4e4:	41 89 d8	mov    r8d,ebx
  4dc4e7:	89 d1	mov    ecx,edx
  4dc4e9:	48 8d 15 2d 70 e8 00	lea    rdx,[rip+0xe8702d]        # 136351d
  4dc4f0:	be 09 00 00 00	mov    esi,0x9
  4dc4f5:	48 89 c7	mov    rdi,rax
  4dc4f8:	b8 00 00 00 00	mov    eax,0x0
  4dc4fd:	e8 86 f0 f6 ff	call   44b588
  4dc502:	48 8d 45 90	lea    rax,[rbp-0x70]
  4dc506:	48 89 c7	mov    rdi,rax
  4dc509:	e8 8a ed f6 ff	call   44b298
  4dc50e:	89 45 d4	mov    DWORD PTR [rbp-0x2c],eax
  4dc511:	8b 45 d4	mov    eax,DWORD PTR [rbp-0x2c]
  4dc514:	3b 45 c4	cmp    eax,DWORD PTR [rbp-0x3c]
  4dc517:	7e 69	jle    4dc582
  4dc519:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc51d:	48 8d 98 f8 68 00 00	lea    rbx,[rax+0x68f8]
  4dc524:	8b 45 d4	mov    eax,DWORD PTR [rbp-0x2c]
  4dc527:	41 b8 00 00 00 00	mov    r8d,0x0
  4dc52d:	b9 01 00 00 00	mov    ecx,0x1
  4dc532:	89 c2	mov    edx,eax
  4dc534:	be 26 0a 00 00	mov    esi,0xa26
  4dc539:	48 89 df	mov    rdi,rbx
  4dc53c:	e8 d1 9c 30 00	call   7e6212
  4dc541:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc545:	48 05 f8 68 00 00	add    rax,0x68f8
  4dc54b:	41 b8 00 00 00 00	mov    r8d,0x0
  4dc551:	b9 01 00 00 00	mov    ecx,0x1
  4dc556:	ba 00 00 00 00	mov    edx,0x0
  4dc55b:	be 25 0a 00 00	mov    esi,0xa25
  4dc560:	48 89 c7	mov    rdi,rax
  4dc563:	e8 aa 9c 30 00	call   7e6212
  4dc568:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc56c:	48 89 c6	mov    rsi,rax
  4dc56f:	48 8b 05 72 04 9b 01	mov    rax,QWORD PTR [rip+0x19b0472]        # 1e8c9e8
  4dc576:	48 8d b8 50 29 00 00	lea    rdi,[rax+0x2950]
  4dc57d:	e8 ec cc 16 00	call   64926e
  4dc582:	48 8b 05 3f 1f 9b 01	mov    rax,QWORD PTR [rip+0x19b1f3f]        # 1e8e4c8
  4dc589:	8b 48 1c	mov    ecx,DWORD PTR [rax+0x1c]
  4dc58c:	ba b7 60 0b b6	mov    edx,0xb60b60b7
  4dc591:	89 c8	mov    eax,ecx
  4dc593:	f7 ea	imul   edx
  4dc595:	8d 04 0a	lea    eax,[rdx+rcx*1]
  4dc598:	89 c2	mov    edx,eax
  4dc59a:	c1 fa 06	sar    edx,0x6
  4dc59d:	89 c8	mov    eax,ecx
  4dc59f:	c1 f8 1f	sar    eax,0x1f
  4dc5a2:	89 d3	mov    ebx,edx
  4dc5a4:	29 c3	sub    ebx,eax
  4dc5a6:	89 d8	mov    eax,ebx
  4dc5a8:	6b c0 5a	imul   eax,eax,0x5a
  4dc5ab:	89 ca	mov    edx,ecx
  4dc5ad:	29 c2	sub    edx,eax
  4dc5af:	89 d0	mov    eax,edx
  4dc5b1:	85 c0	test   eax,eax
  4dc5b3:	0f 85 87 00 00 00	jne    4dc640
  4dc5b9:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc5bd:	be 00 80 00 00	mov    esi,0x8000
  4dc5c2:	48 89 c7	mov    rdi,rax
  4dc5c5:	e8 ee 83 ff ff	call   4d49b8
  4dc5ca:	85 c0	test   eax,eax
  4dc5cc:	0f 94 c0	sete   al
  4dc5cf:	84 c0	test   al,al
  4dc5d1:	74 6d	je     4dc640
  4dc5d3:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc5d7:	48 05 f8 68 00 00	add    rax,0x68f8
  4dc5dd:	be 25 0a 00 00	mov    esi,0xa25
  4dc5e2:	48 89 c7	mov    rdi,rax
  4dc5e5:	e8 f8 9b 30 00	call   7e61e2
  4dc5ea:	89 45 d8	mov    DWORD PTR [rbp-0x28],eax
  4dc5ed:	83 45 d8 05	add    DWORD PTR [rbp-0x28],0x5
  4dc5f1:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc5f5:	48 8d 98 f8 68 00 00	lea    rbx,[rax+0x68f8]
  4dc5fc:	8b 45 d8	mov    eax,DWORD PTR [rbp-0x28]
  4dc5ff:	41 b8 00 00 00 00	mov    r8d,0x0
  4dc605:	b9 01 00 00 00	mov    ecx,0x1
  4dc60a:	89 c2	mov    edx,eax
  4dc60c:	be 25 0a 00 00	mov    esi,0xa25
  4dc611:	48 89 df	mov    rdi,rbx
  4dc614:	e8 f9 9b 30 00	call   7e6212
  4dc619:	8b 55 d8	mov    edx,DWORD PTR [rbp-0x28]
  4dc61c:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc620:	89 90 3c 68 00 00	mov    DWORD PTR [rax+0x683c],edx
  4dc626:	48 8b 45 88	mov    rax,QWORD PTR [rbp-0x78]
  4dc62a:	48 89 c6	mov    rsi,rax
  4dc62d:	48 8b 05 b4 03 9b 01	mov    rax,QWORD PTR [rip+0x19b03b4]        # 1e8c9e8
  4dc634:	48 8d b8 50 29 00 00	lea    rdi,[rax+0x2950]
  4dc63b:	e8 2e cc 16 00	call   64926e
