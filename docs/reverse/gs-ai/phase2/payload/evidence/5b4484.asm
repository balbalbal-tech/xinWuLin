
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005b4484:
  5b4484:	55                   	push   rbp
  5b4485:	48 89 e5             	mov    rbp,rsp
  5b4488:	53                   	push   rbx
  5b4489:	48 81 ec d8 00 00 00 	sub    rsp,0xd8
  5b4490:	48 89 bd 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rdi
  5b4497:	89 b5 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],esi
  5b449d:	89 95 50 ff ff ff    	mov    DWORD PTR [rbp-0xb0],edx
  5b44a3:	89 8d 4c ff ff ff    	mov    DWORD PTR [rbp-0xb4],ecx
  5b44a9:	44 89 85 48 ff ff ff 	mov    DWORD PTR [rbp-0xb8],r8d
  5b44b0:	44 89 8d 44 ff ff ff 	mov    DWORD PTR [rbp-0xbc],r9d
  5b44b7:	8b 45 10             	mov    eax,DWORD PTR [rbp+0x10]
  5b44ba:	88 85 40 ff ff ff    	mov    BYTE PTR [rbp-0xc0],al
  5b44c0:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b44c7:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b44cd:	83 f8 0b             	cmp    eax,0xb
  5b44d0:	75 0a                	jne    5b44dc
  5b44d2:	b8 00 00 00 00       	mov    eax,0x0
  5b44d7:	e9 d0 10 00 00       	jmp    5b55ac
  5b44dc:	8b 95 4c ff ff ff    	mov    edx,DWORD PTR [rbp-0xb4]
  5b44e2:	8b 85 50 ff ff ff    	mov    eax,DWORD PTR [rbp-0xb0]
  5b44e8:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5b44ee:	b9 00 00 00 00       	mov    ecx,0x0
  5b44f3:	89 c6                	mov    esi,eax
  5b44f5:	48 8b 05 24 94 8d 01 	mov    rax,QWORD PTR [rip+0x18d9424]        # 1e8d920
  5b44fc:	48 89 c7             	mov    rdi,rax
  5b44ff:	e8 3c bc 10 00       	call   6c0140
  5b4504:	48 89 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rax
  5b450b:	48 83 bd 68 ff ff ff 	cmp    QWORD PTR [rbp-0x98],0x0
  5b4512:	00 
  5b4513:	75 0a                	jne    5b451f
  5b4515:	b8 00 00 00 00       	mov    eax,0x0
  5b451a:	e9 8d 10 00 00       	jmp    5b55ac
  5b451f:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b4526:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4529:	48 83 c0 10          	add    rax,0x10
  5b452d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4530:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  5b4537:	be 04 00 00 00       	mov    esi,0x4
  5b453c:	48 89 d7             	mov    rdi,rdx
  5b453f:	ff d0                	call   rax
  5b4541:	89 85 74 ff ff ff    	mov    DWORD PTR [rbp-0x8c],eax
  5b4547:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b454e:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5b4554:	83 f8 05             	cmp    eax,0x5
  5b4557:	74 12                	je     5b456b
  5b4559:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4560:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5b4566:	83 f8 06             	cmp    eax,0x6
  5b4569:	75 49                	jne    5b45b4
  5b456b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b4572:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4575:	48 83 c0 18          	add    rax,0x18
  5b4579:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b457c:	8b 95 4c ff ff ff    	mov    edx,DWORD PTR [rbp-0xb4]
  5b4582:	48 8b 8d 68 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x98]
  5b4589:	be 01 00 00 00       	mov    esi,0x1
  5b458e:	48 89 cf             	mov    rdi,rcx
  5b4591:	ff d0                	call   rax
  5b4593:	89 45 8c             	mov    DWORD PTR [rbp-0x74],eax
  5b4596:	8b 45 8c             	mov    eax,DWORD PTR [rbp-0x74]
  5b4599:	83 e0 20             	and    eax,0x20
  5b459c:	85 c0                	test   eax,eax
  5b459e:	75 14                	jne    5b45b4
  5b45a0:	8b 45 8c             	mov    eax,DWORD PTR [rbp-0x74]
  5b45a3:	83 e0 10             	and    eax,0x10
  5b45a6:	85 c0                	test   eax,eax
  5b45a8:	75 0a                	jne    5b45b4
  5b45aa:	b8 00 00 00 00       	mov    eax,0x0
  5b45af:	e9 f8 0f 00 00       	jmp    5b55ac
  5b45b4:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b45bb:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5b45c1:	25 00 02 00 00       	and    eax,0x200
  5b45c6:	85 c0                	test   eax,eax
  5b45c8:	74 0a                	je     5b45d4
  5b45ca:	b8 00 00 00 00       	mov    eax,0x0
  5b45cf:	e9 d8 0f 00 00       	jmp    5b55ac
  5b45d4:	83 bd 74 ff ff ff 03 	cmp    DWORD PTR [rbp-0x8c],0x3
  5b45db:	74 47                	je     5b4624
  5b45dd:	83 bd 74 ff ff ff 19 	cmp    DWORD PTR [rbp-0x8c],0x19
  5b45e4:	74 3e                	je     5b4624
  5b45e6:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b45ed:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5b45f3:	25 00 00 08 00       	and    eax,0x80000
  5b45f8:	85 c0                	test   eax,eax
  5b45fa:	75 21                	jne    5b461d
  5b45fc:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4603:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b4609:	be c1 00 00 00       	mov    esi,0xc1
  5b460e:	48 89 c7             	mov    rdi,rax
  5b4611:	e8 24 02 f2 ff       	call   4d483a
  5b4616:	83 e0 04             	and    eax,0x4
  5b4619:	85 c0                	test   eax,eax
  5b461b:	74 07                	je     5b4624
  5b461d:	b8 01 00 00 00       	mov    eax,0x1
  5b4622:	eb 05                	jmp    5b4629
  5b4624:	b8 00 00 00 00       	mov    eax,0x0
  5b4629:	84 c0                	test   al,al
  5b462b:	74 0a                	je     5b4637
  5b462d:	b8 00 00 00 00       	mov    eax,0x0
  5b4632:	e9 75 0f 00 00       	jmp    5b55ac
  5b4637:	e8 11 6a f0 ff       	call   4bb04d
  5b463c:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  5b4643:	48 8b 8d 68 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x98]
  5b464a:	48 89 ce             	mov    rsi,rcx
  5b464d:	48 89 c7             	mov    rdi,rax
  5b4650:	e8 15 ed 71 00       	call   cd336a
  5b4655:	83 f0 01             	xor    eax,0x1
  5b4658:	84 c0                	test   al,al
  5b465a:	74 0a                	je     5b4666
  5b465c:	b8 00 00 00 00       	mov    eax,0x0
  5b4661:	e9 46 0f 00 00       	jmp    5b55ac
  5b4666:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b466d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b4673:	be 1d 01 00 00       	mov    esi,0x11d
  5b4678:	48 89 c7             	mov    rdi,rax
  5b467b:	e8 ba 01 f2 ff       	call   4d483a
  5b4680:	89 c7                	mov    edi,eax
  5b4682:	e8 79 03 f2 ff       	call   4d4a00
  5b4687:	85 c0                	test   eax,eax
  5b4689:	74 4d                	je     5b46d8
  5b468b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b4692:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4695:	48 83 c0 10          	add    rax,0x10
  5b4699:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b469c:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  5b46a3:	be 0b 00 00 00       	mov    esi,0xb
  5b46a8:	48 89 d7             	mov    rdi,rdx
  5b46ab:	ff d0                	call   rax
  5b46ad:	25 00 04 00 00       	and    eax,0x400
  5b46b2:	85 c0                	test   eax,eax
  5b46b4:	74 22                	je     5b46d8
  5b46b6:	83 bd 74 ff ff ff 03 	cmp    DWORD PTR [rbp-0x8c],0x3
  5b46bd:	74 19                	je     5b46d8
  5b46bf:	83 bd 74 ff ff ff 19 	cmp    DWORD PTR [rbp-0x8c],0x19
  5b46c6:	74 10                	je     5b46d8
  5b46c8:	83 bd 74 ff ff ff 00 	cmp    DWORD PTR [rbp-0x8c],0x0
  5b46cf:	74 07                	je     5b46d8
  5b46d1:	b8 01 00 00 00       	mov    eax,0x1
  5b46d6:	eb 05                	jmp    5b46dd
  5b46d8:	b8 00 00 00 00       	mov    eax,0x0
  5b46dd:	84 c0                	test   al,al
  5b46df:	74 0a                	je     5b46eb
  5b46e1:	b8 00 00 00 00       	mov    eax,0x0
  5b46e6:	e9 c1 0e 00 00       	jmp    5b55ac
  5b46eb:	48 8b 05 d6 9d 8d 01 	mov    rax,QWORD PTR [rip+0x18d9dd6]        # 1e8e4c8
  5b46f2:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b46f9:	8b 95 54 ff ff ff    	mov    edx,DWORD PTR [rbp-0xac]
  5b46ff:	89 d6                	mov    esi,edx
  5b4701:	48 89 c7             	mov    rdi,rax
  5b4704:	e8 25 6d f0 ff       	call   4bb42e
  5b4709:	48 89 85 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rax
  5b4710:	48 83 bd 78 ff ff ff 	cmp    QWORD PTR [rbp-0x88],0x0
  5b4717:	00 
  5b4718:	74 13                	je     5b472d
  5b471a:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b4721:	48 89 c7             	mov    rdi,rax
  5b4724:	e8 93 01 f2 ff       	call   4d48bc
  5b4729:	85 c0                	test   eax,eax
  5b472b:	75 07                	jne    5b4734
  5b472d:	b8 01 00 00 00       	mov    eax,0x1
  5b4732:	eb 05                	jmp    5b4739
  5b4734:	b8 00 00 00 00       	mov    eax,0x0
  5b4739:	84 c0                	test   al,al
  5b473b:	74 0a                	je     5b4747
  5b473d:	b8 00 00 00 00       	mov    eax,0x0
  5b4742:	e9 65 0e 00 00       	jmp    5b55ac
  5b4747:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b474e:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b4754:	83 f8 04             	cmp    eax,0x4
  5b4757:	74 12                	je     5b476b
  5b4759:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b4760:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b4766:	83 f8 0e             	cmp    eax,0xe
  5b4769:	75 57                	jne    5b47c2
  5b476b:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b4772:	8b 90 48 13 00 00    	mov    edx,DWORD PTR [rax+0x1348]
  5b4778:	48 8b 05 49 9d 8d 01 	mov    rax,QWORD PTR [rip+0x18d9d49]        # 1e8e4c8
  5b477f:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b4786:	89 d6                	mov    esi,edx
  5b4788:	48 89 c7             	mov    rdi,rax
  5b478b:	e8 9e 6c f0 ff       	call   4bb42e
  5b4790:	48 89 85 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rax
  5b4797:	48 83 bd 78 ff ff ff 	cmp    QWORD PTR [rbp-0x88],0x0
  5b479e:	00 
  5b479f:	75 0a                	jne    5b47ab
  5b47a1:	b8 00 00 00 00       	mov    eax,0x0
  5b47a6:	e9 01 0e 00 00       	jmp    5b55ac
  5b47ab:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b47b2:	48 89 c7             	mov    rdi,rax
  5b47b5:	e8 02 01 f2 ff       	call   4d48bc
  5b47ba:	89 85 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],eax
  5b47c0:	eb 67                	jmp    5b4829
  5b47c2:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b47c9:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b47cf:	83 f8 07             	cmp    eax,0x7
  5b47d2:	75 55                	jne    5b4829
  5b47d4:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b47db:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5b47e1:	48 8b 05 e0 9c 8d 01 	mov    rax,QWORD PTR [rip+0x18d9ce0]        # 1e8e4c8
  5b47e8:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b47ef:	89 d6                	mov    esi,edx
  5b47f1:	48 89 c7             	mov    rdi,rax
  5b47f4:	e8 35 6c f0 ff       	call   4bb42e
  5b47f9:	48 89 85 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rax
  5b4800:	48 83 bd 78 ff ff ff 	cmp    QWORD PTR [rbp-0x88],0x0
  5b4807:	00 
  5b4808:	75 0a                	jne    5b4814
  5b480a:	b8 00 00 00 00       	mov    eax,0x0
  5b480f:	e9 98 0d 00 00       	jmp    5b55ac
  5b4814:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b481b:	48 89 c7             	mov    rdi,rax
  5b481e:	e8 99 00 f2 ff       	call   4d48bc
  5b4823:	89 85 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],eax
  5b4829:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4830:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b4836:	83 f8 06             	cmp    eax,0x6
  5b4839:	74 12                	je     5b484d
  5b483b:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4842:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b4848:	83 f8 08             	cmp    eax,0x8
  5b484b:	75 0a                	jne    5b4857
  5b484d:	b8 00 00 00 00       	mov    eax,0x0
  5b4852:	e9 55 0d 00 00       	jmp    5b55ac
  5b4857:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b485e:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b4864:	83 f8 07             	cmp    eax,0x7
  5b4867:	75 3f                	jne    5b48a8
  5b4869:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4870:	48 89 c7             	mov    rdi,rax
  5b4873:	e8 84 9e 01 00       	call   5ce6fc
  5b4878:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  5b487c:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5b4880:	8b 98 78 01 00 00    	mov    ebx,DWORD PTR [rax+0x178]
  5b4886:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b488d:	48 89 c7             	mov    rdi,rax
  5b4890:	e8 27 00 f2 ff       	call   4d48bc
  5b4895:	39 c3                	cmp    ebx,eax
  5b4897:	0f 95 c0             	setne  al
  5b489a:	84 c0                	test   al,al
  5b489c:	74 0a                	je     5b48a8
  5b489e:	b8 00 00 00 00       	mov    eax,0x0
  5b48a3:	e9 04 0d 00 00       	jmp    5b55ac
  5b48a8:	83 bd 74 ff ff ff 03 	cmp    DWORD PTR [rbp-0x8c],0x3
  5b48af:	0f 84 f4 09 00 00    	je     5b52a9
  5b48b5:	83 bd 74 ff ff ff 19 	cmp    DWORD PTR [rbp-0x8c],0x19
  5b48bc:	0f 84 e7 09 00 00    	je     5b52a9
  5b48c2:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b48c9:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b48cf:	83 f8 05             	cmp    eax,0x5
  5b48d2:	74 3a                	je     5b490e
  5b48d4:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b48db:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b48e1:	83 f8 0d             	cmp    eax,0xd
  5b48e4:	74 28                	je     5b490e
  5b48e6:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b48ed:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b48f3:	83 f8 0e             	cmp    eax,0xe
  5b48f6:	74 16                	je     5b490e
  5b48f8:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b48ff:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b4905:	83 f8 07             	cmp    eax,0x7
  5b4908:	0f 85 7c 02 00 00    	jne    5b4b8a
  5b490e:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b4915:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b491b:	83 f8 05             	cmp    eax,0x5
  5b491e:	74 3a                	je     5b495a
  5b4920:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b4927:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b492d:	83 f8 0d             	cmp    eax,0xd
  5b4930:	74 28                	je     5b495a
  5b4932:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b4939:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b493f:	83 f8 0e             	cmp    eax,0xe
  5b4942:	74 16                	je     5b495a
  5b4944:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b494b:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b4951:	83 f8 07             	cmp    eax,0x7
  5b4954:	0f 85 30 02 00 00    	jne    5b4b8a
  5b495a:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b4961:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  5b4965:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b4969:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b496f:	83 f8 05             	cmp    eax,0x5
  5b4972:	0f 84 8f 00 00 00    	je     5b4a07
  5b4978:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b497c:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  5b4982:	85 c0                	test   eax,eax
  5b4984:	7e 79                	jle    5b49ff
  5b4986:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b498a:	8b 80 ec 00 00 00    	mov    eax,DWORD PTR [rax+0xec]
  5b4990:	85 c0                	test   eax,eax
  5b4992:	74 6b                	je     5b49ff
  5b4994:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b4998:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5b499e:	48 8b 05 23 9b 8d 01 	mov    rax,QWORD PTR [rip+0x18d9b23]        # 1e8e4c8
  5b49a5:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b49ac:	89 d6                	mov    esi,edx
  5b49ae:	48 89 c7             	mov    rdi,rax
  5b49b1:	e8 78 6a f0 ff       	call   4bb42e
  5b49b6:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  5b49ba:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  5b49bf:	74 21                	je     5b49e2
  5b49c1:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b49c5:	48 89 c7             	mov    rdi,rax
  5b49c8:	e8 fd 54 f0 ff       	call   4b9eca
  5b49cd:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5b49d1:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  5b49d7:	39 d0                	cmp    eax,edx
  5b49d9:	75 07                	jne    5b49e2
  5b49db:	b8 01 00 00 00       	mov    eax,0x1
  5b49e0:	eb 05                	jmp    5b49e7
  5b49e2:	b8 00 00 00 00       	mov    eax,0x0
  5b49e7:	84 c0                	test   al,al
  5b49e9:	74 0a                	je     5b49f5
  5b49eb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b49ef:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  5b49f3:	eb 12                	jmp    5b4a07
  5b49f5:	48 c7 45 98 00 00 00 	mov    QWORD PTR [rbp-0x68],0x0
  5b49fc:	00 
  5b49fd:	eb 08                	jmp    5b4a07
  5b49ff:	48 c7 45 98 00 00 00 	mov    QWORD PTR [rbp-0x68],0x0
  5b4a06:	00 
  5b4a07:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4a0e:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  5b4a12:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  5b4a16:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b4a1c:	83 f8 05             	cmp    eax,0x5
  5b4a1f:	0f 84 8f 00 00 00    	je     5b4ab4
  5b4a25:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  5b4a29:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  5b4a2f:	85 c0                	test   eax,eax
  5b4a31:	7e 79                	jle    5b4aac
  5b4a33:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  5b4a37:	8b 80 ec 00 00 00    	mov    eax,DWORD PTR [rax+0xec]
  5b4a3d:	85 c0                	test   eax,eax
  5b4a3f:	74 6b                	je     5b4aac
  5b4a41:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  5b4a45:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5b4a4b:	48 8b 05 76 9a 8d 01 	mov    rax,QWORD PTR [rip+0x18d9a76]        # 1e8e4c8
  5b4a52:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b4a59:	89 d6                	mov    esi,edx
  5b4a5b:	48 89 c7             	mov    rdi,rax
  5b4a5e:	e8 cb 69 f0 ff       	call   4bb42e
  5b4a63:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  5b4a67:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  5b4a6c:	74 21                	je     5b4a8f
  5b4a6e:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5b4a72:	48 89 c7             	mov    rdi,rax
  5b4a75:	e8 50 54 f0 ff       	call   4b9eca
  5b4a7a:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  5b4a7e:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  5b4a84:	39 d0                	cmp    eax,edx
  5b4a86:	75 07                	jne    5b4a8f
  5b4a88:	b8 01 00 00 00       	mov    eax,0x1
  5b4a8d:	eb 05                	jmp    5b4a94
  5b4a8f:	b8 00 00 00 00       	mov    eax,0x0
  5b4a94:	84 c0                	test   al,al
  5b4a96:	74 0a                	je     5b4aa2
  5b4a98:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5b4a9c:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  5b4aa0:	eb 12                	jmp    5b4ab4
  5b4aa2:	48 c7 45 a0 00 00 00 	mov    QWORD PTR [rbp-0x60],0x0
  5b4aa9:	00 
  5b4aaa:	eb 08                	jmp    5b4ab4
  5b4aac:	48 c7 45 a0 00 00 00 	mov    QWORD PTR [rbp-0x60],0x0
  5b4ab3:	00 
  5b4ab4:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  5b4ab9:	74 2e                	je     5b4ae9
  5b4abb:	48 83 7d a0 00       	cmp    QWORD PTR [rbp-0x60],0x0
  5b4ac0:	74 27                	je     5b4ae9
  5b4ac2:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b4ac6:	8b 90 48 14 00 00    	mov    edx,DWORD PTR [rax+0x1448]
  5b4acc:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  5b4ad0:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5b4ad6:	31 d0                	xor    eax,edx
  5b4ad8:	83 e0 08             	and    eax,0x8
  5b4adb:	85 c0                	test   eax,eax
  5b4add:	74 0a                	je     5b4ae9
  5b4adf:	b8 00 00 00 00       	mov    eax,0x0
  5b4ae4:	e9 c3 0a 00 00       	jmp    5b55ac
  5b4ae9:	48 83 7d a0 00       	cmp    QWORD PTR [rbp-0x60],0x0
  5b4aee:	74 44                	je     5b4b34
  5b4af0:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  5b4af4:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5b4afa:	83 e0 08             	and    eax,0x8
  5b4afd:	85 c0                	test   eax,eax
  5b4aff:	74 33                	je     5b4b34
  5b4b01:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b4b08:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4b0b:	48 83 c0 18          	add    rax,0x18
  5b4b0f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4b12:	8b 95 4c ff ff ff    	mov    edx,DWORD PTR [rbp-0xb4]
  5b4b18:	48 8b 8d 68 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x98]
  5b4b1f:	be 08 00 00 00       	mov    esi,0x8
  5b4b24:	48 89 cf             	mov    rdi,rcx
  5b4b27:	ff d0                	call   rax
  5b4b29:	85 c0                	test   eax,eax
  5b4b2b:	75 07                	jne    5b4b34
  5b4b2d:	b8 01 00 00 00       	mov    eax,0x1
  5b4b32:	eb 05                	jmp    5b4b39
  5b4b34:	b8 00 00 00 00       	mov    eax,0x0
  5b4b39:	84 c0                	test   al,al
  5b4b3b:	74 0a                	je     5b4b47
  5b4b3d:	b8 00 00 00 00       	mov    eax,0x0
  5b4b42:	e9 65 0a 00 00       	jmp    5b55ac
  5b4b47:	83 bd 74 ff ff ff 1a 	cmp    DWORD PTR [rbp-0x8c],0x1a
  5b4b4e:	75 3a                	jne    5b4b8a
  5b4b50:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  5b4b55:	74 11                	je     5b4b68
  5b4b57:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b4b5b:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5b4b61:	83 e0 08             	and    eax,0x8
  5b4b64:	85 c0                	test   eax,eax
  5b4b66:	75 18                	jne    5b4b80
  5b4b68:	48 83 7d a0 00       	cmp    QWORD PTR [rbp-0x60],0x0
  5b4b6d:	74 1b                	je     5b4b8a
  5b4b6f:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  5b4b73:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5b4b79:	83 e0 08             	and    eax,0x8
  5b4b7c:	85 c0                	test   eax,eax
  5b4b7e:	74 0a                	je     5b4b8a
  5b4b80:	b8 00 00 00 00       	mov    eax,0x0
  5b4b85:	e9 22 0a 00 00       	jmp    5b55ac
  5b4b8a:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4b91:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b4b97:	be c2 00 00 00       	mov    esi,0xc2
  5b4b9c:	48 89 c7             	mov    rdi,rax
  5b4b9f:	e8 96 fc f1 ff       	call   4d483a
  5b4ba4:	83 e0 01             	and    eax,0x1
  5b4ba7:	84 c0                	test   al,al
  5b4ba9:	0f 84 9d 00 00 00    	je     5b4c4c
  5b4baf:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4bb6:	48 89 c7             	mov    rdi,rax
  5b4bb9:	e8 3a 29 02 00       	call   5d74f8
  5b4bbe:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  5b4bc2:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  5b4bc7:	74 28                	je     5b4bf1
  5b4bc9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5b4bcd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4bd0:	48 83 c0 10          	add    rax,0x10
  5b4bd4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4bd7:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5b4bdb:	be 04 00 00 00       	mov    esi,0x4
  5b4be0:	48 89 d7             	mov    rdi,rdx
  5b4be3:	ff d0                	call   rax
  5b4be5:	83 f8 0d             	cmp    eax,0xd
  5b4be8:	75 07                	jne    5b4bf1
  5b4bea:	b8 01 00 00 00       	mov    eax,0x1
  5b4bef:	eb 05                	jmp    5b4bf6
  5b4bf1:	b8 00 00 00 00       	mov    eax,0x0
  5b4bf6:	84 c0                	test   al,al
  5b4bf8:	74 52                	je     5b4c4c
  5b4bfa:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5b4bfe:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4c01:	48 83 c0 18          	add    rax,0x18
  5b4c05:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4c08:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  5b4c0f:	0f b6 92 8a 13 00 00 	movzx  edx,BYTE PTR [rdx+0x138a]
  5b4c16:	0f be d2             	movsx  edx,dl
  5b4c19:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  5b4c1d:	be 42 00 00 00       	mov    esi,0x42
  5b4c22:	48 89 cf             	mov    rdi,rcx
  5b4c25:	ff d0                	call   rax
  5b4c27:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  5b4c2a:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  5b4c2e:	7e 12                	jle    5b4c42
  5b4c30:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4c37:	8b 80 b0 18 00 00    	mov    eax,DWORD PTR [rax+0x18b0]
  5b4c3d:	3b 45 c0             	cmp    eax,DWORD PTR [rbp-0x40]
  5b4c40:	7d 0a                	jge    5b4c4c
  5b4c42:	b8 00 00 00 00       	mov    eax,0x0
  5b4c47:	e9 60 09 00 00       	jmp    5b55ac
  5b4c4c:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4c53:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5b4c59:	83 f8 0a             	cmp    eax,0xa
  5b4c5c:	75 3a                	jne    5b4c98
  5b4c5e:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4c65:	8b 50 0c             	mov    edx,DWORD PTR [rax+0xc]
  5b4c68:	8b 85 54 ff ff ff    	mov    eax,DWORD PTR [rbp-0xac]
  5b4c6e:	b9 00 00 00 00       	mov    ecx,0x0
  5b4c73:	89 c6                	mov    esi,eax
  5b4c75:	48 8b 05 4c 98 8d 01 	mov    rax,QWORD PTR [rip+0x18d984c]        # 1e8e4c8
  5b4c7c:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5b4c80:	e8 85 42 f1 ff       	call   4c8f0a
  5b4c85:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  5b4c88:	83 7d c4 08          	cmp    DWORD PTR [rbp-0x3c],0x8
  5b4c8c:	75 0a                	jne    5b4c98
  5b4c8e:	b8 00 00 00 00       	mov    eax,0x0
  5b4c93:	e9 14 09 00 00       	jmp    5b55ac
  5b4c98:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4c9f:	8b 80 d0 18 00 00    	mov    eax,DWORD PTR [rax+0x18d0]
  5b4ca5:	85 c0                	test   eax,eax
  5b4ca7:	7e 25                	jle    5b4cce
  5b4ca9:	48 8b 05 18 98 8d 01 	mov    rax,QWORD PTR [rip+0x18d9818]        # 1e8e4c8
  5b4cb0:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5b4cb3:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4cba:	8b 80 d0 18 00 00    	mov    eax,DWORD PTR [rax+0x18d0]
  5b4cc0:	39 c2                	cmp    edx,eax
  5b4cc2:	7d 0a                	jge    5b4cce
  5b4cc4:	b8 00 00 00 00       	mov    eax,0x0
  5b4cc9:	e9 de 08 00 00       	jmp    5b55ac
  5b4cce:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4cd5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b4cdb:	be bb 00 00 00       	mov    esi,0xbb
  5b4ce0:	48 89 c7             	mov    rdi,rax
  5b4ce3:	e8 52 fb f1 ff       	call   4d483a
  5b4ce8:	85 c0                	test   eax,eax
  5b4cea:	74 1a                	je     5b4d06
  5b4cec:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4cf3:	48 89 c7             	mov    rdi,rax
  5b4cf6:	e8 f3 51 f0 ff       	call   4b9eee
  5b4cfb:	85 c0                	test   eax,eax
  5b4cfd:	74 07                	je     5b4d06
  5b4cff:	b8 01 00 00 00       	mov    eax,0x1
  5b4d04:	eb 05                	jmp    5b4d0b
  5b4d06:	b8 00 00 00 00       	mov    eax,0x0
  5b4d0b:	84 c0                	test   al,al
  5b4d0d:	0f 84 c3 02 00 00    	je     5b4fd6
  5b4d13:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b4d1a:	48 89 c7             	mov    rdi,rax
  5b4d1d:	e8 cc 51 f0 ff       	call   4b9eee
  5b4d22:	85 c0                	test   eax,eax
  5b4d24:	74 33                	je     5b4d59
  5b4d26:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4d2d:	8b 50 0c             	mov    edx,DWORD PTR [rax+0xc]
  5b4d30:	8b 85 54 ff ff ff    	mov    eax,DWORD PTR [rbp-0xac]
  5b4d36:	b9 00 00 00 00       	mov    ecx,0x0
  5b4d3b:	89 c6                	mov    esi,eax
  5b4d3d:	48 8b 05 84 97 8d 01 	mov    rax,QWORD PTR [rip+0x18d9784]        # 1e8e4c8
  5b4d44:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5b4d48:	e8 bd 41 f1 ff       	call   4c8f0a
  5b4d4d:	83 f8 08             	cmp    eax,0x8
  5b4d50:	75 07                	jne    5b4d59
  5b4d52:	b8 01 00 00 00       	mov    eax,0x1
  5b4d57:	eb 05                	jmp    5b4d5e
  5b4d59:	b8 00 00 00 00       	mov    eax,0x0
  5b4d5e:	84 c0                	test   al,al
  5b4d60:	0f 84 70 02 00 00    	je     5b4fd6
  5b4d66:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b4d6d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4d70:	48 83 c0 10          	add    rax,0x10
  5b4d74:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4d77:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  5b4d7e:	be 04 00 00 00       	mov    esi,0x4
  5b4d83:	48 89 d7             	mov    rdi,rdx
  5b4d86:	ff d0                	call   rax
  5b4d88:	85 c0                	test   eax,eax
  5b4d8a:	0f 84 cb 00 00 00    	je     5b4e5b
  5b4d90:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b4d97:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4d9a:	48 83 c0 10          	add    rax,0x10
  5b4d9e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4da1:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  5b4da8:	be 06 00 00 00       	mov    esi,0x6
  5b4dad:	48 89 d7             	mov    rdi,rdx
  5b4db0:	ff d0                	call   rax
  5b4db2:	83 f8 06             	cmp    eax,0x6
  5b4db5:	0f 8f a0 00 00 00    	jg     5b4e5b
  5b4dbb:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b4dc2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4dc5:	48 83 c0 10          	add    rax,0x10
  5b4dc9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4dcc:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  5b4dd3:	be 06 00 00 00       	mov    esi,0x6
  5b4dd8:	48 89 d7             	mov    rdi,rdx
  5b4ddb:	ff d0                	call   rax
  5b4ddd:	83 f8 03             	cmp    eax,0x3
  5b4de0:	74 79                	je     5b4e5b
  5b4de2:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b4de9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4dec:	48 83 c0 10          	add    rax,0x10
  5b4df0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4df3:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  5b4dfa:	be 06 00 00 00       	mov    esi,0x6
  5b4dff:	48 89 d7             	mov    rdi,rdx
  5b4e02:	ff d0                	call   rax
  5b4e04:	83 f8 07             	cmp    eax,0x7
  5b4e07:	74 52                	je     5b4e5b
  5b4e09:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b4e10:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4e13:	48 83 c0 10          	add    rax,0x10
  5b4e17:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b4e1a:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  5b4e21:	be 04 00 00 00       	mov    esi,0x4
  5b4e26:	48 89 d7             	mov    rdi,rdx
  5b4e29:	ff d0                	call   rax
  5b4e2b:	83 f8 0d             	cmp    eax,0xd
  5b4e2e:	74 2b                	je     5b4e5b
  5b4e30:	81 bd 50 ff ff ff 4a 	cmp    DWORD PTR [rbp-0xb0],0x14a
  5b4e37:	01 00 00 
  5b4e3a:	74 1f                	je     5b4e5b
  5b4e3c:	81 bd 50 ff ff ff 4b 	cmp    DWORD PTR [rbp-0xb0],0x14b
  5b4e43:	01 00 00 
  5b4e46:	74 13                	je     5b4e5b
  5b4e48:	81 bd 50 ff ff ff 4c 	cmp    DWORD PTR [rbp-0xb0],0x14c
  5b4e4f:	01 00 00 
  5b4e52:	74 07                	je     5b4e5b
  5b4e54:	b8 01 00 00 00       	mov    eax,0x1
  5b4e59:	eb 05                	jmp    5b4e60
  5b4e5b:	b8 00 00 00 00       	mov    eax,0x0
  5b4e60:	84 c0                	test   al,al
  5b4e62:	0f 84 6e 01 00 00    	je     5b4fd6
  5b4e68:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4e6f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b4e75:	be 7b 00 00 00       	mov    esi,0x7b
  5b4e7a:	48 89 c7             	mov    rdi,rax
  5b4e7d:	e8 5a 98 05 00       	call   60e6dc
  5b4e82:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  5b4e85:	83 7d c8 00          	cmp    DWORD PTR [rbp-0x38],0x0
  5b4e89:	0f 84 47 01 00 00    	je     5b4fd6
  5b4e8f:	48 8b 05 32 96 8d 01 	mov    rax,QWORD PTR [rip+0x18d9632]        # 1e8e4c8
  5b4e96:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5b4e99:	8d 50 12             	lea    edx,[rax+0x12]
  5b4e9c:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4ea3:	89 90 d0 18 00 00    	mov    DWORD PTR [rax+0x18d0],edx
  5b4ea9:	8b 85 50 ff ff ff    	mov    eax,DWORD PTR [rbp-0xb0]
  5b4eaf:	89 c6                	mov    esi,eax
  5b4eb1:	48 8b 05 68 8a 8d 01 	mov    rax,QWORD PTR [rip+0x18d8a68]        # 1e8d920
  5b4eb8:	48 89 c7             	mov    rdi,rax
  5b4ebb:	e8 dc 24 02 00       	call   5d739c
  5b4ec0:	89 85 50 ff ff ff    	mov    DWORD PTR [rbp-0xb0],eax
  5b4ec6:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  5b4ec9:	89 c6                	mov    esi,eax
  5b4ecb:	48 8b 05 4e 8a 8d 01 	mov    rax,QWORD PTR [rip+0x18d8a4e]        # 1e8d920
  5b4ed2:	48 89 c7             	mov    rdi,rax
  5b4ed5:	e8 c2 24 02 00       	call   5d739c
  5b4eda:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  5b4edd:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4ee4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b4eea:	be bb 00 00 00       	mov    esi,0xbb
  5b4eef:	48 89 c7             	mov    rdi,rax
  5b4ef2:	e8 43 f9 f1 ff       	call   4d483a
  5b4ef7:	0f b7 d0             	movzx  edx,ax
  5b4efa:	8b 85 4c ff ff ff    	mov    eax,DWORD PTR [rbp-0xb4]
  5b4f00:	29 d0                	sub    eax,edx
  5b4f02:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5b4f05:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  5b4f09:	7f 07                	jg     5b4f12
  5b4f0b:	c7 45 cc 01 00 00 00 	mov    DWORD PTR [rbp-0x34],0x1
  5b4f12:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  5b4f15:	0f b6 c8             	movzx  ecx,al
  5b4f18:	8b 85 50 ff ff ff    	mov    eax,DWORD PTR [rbp-0xb0]
  5b4f1e:	0f bf d0             	movsx  edx,ax
  5b4f21:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  5b4f24:	98                   	cwde
  5b4f25:	48 8b 9d 58 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xa8]
  5b4f2c:	48 81 c3 d8 14 00 00 	add    rbx,0x14d8
  5b4f33:	89 c6                	mov    esi,eax
  5b4f35:	48 89 df             	mov    rdi,rbx
  5b4f38:	e8 33 ef 0f 00       	call   6b3e70
  5b4f3d:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4f44:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b4f4a:	be 7b 00 00 00       	mov    esi,0x7b
  5b4f4f:	48 89 c7             	mov    rdi,rax
  5b4f52:	e8 3d 98 05 00       	call   60e794
  5b4f57:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4f5e:	48 89 c7             	mov    rdi,rax
  5b4f61:	e8 a2 4f f0 ff       	call   4b9f08
  5b4f66:	89 c2                	mov    edx,eax
  5b4f68:	48 8b 05 59 95 8d 01 	mov    rax,QWORD PTR [rip+0x18d9559]        # 1e8e4c8
  5b4f6f:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5b4f76:	89 d6                	mov    esi,edx
  5b4f78:	48 89 c7             	mov    rdi,rax
  5b4f7b:	e8 bc ff f1 ff       	call   4d4f3c
  5b4f80:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5b4f84:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  5b4f89:	75 0a                	jne    5b4f95
  5b4f8b:	b8 00 00 00 00       	mov    eax,0x0
  5b4f90:	e9 17 06 00 00       	jmp    5b55ac
  5b4f95:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  5b4f98:	0f be d8             	movsx  ebx,al
  5b4f9b:	8b 85 50 ff ff ff    	mov    eax,DWORD PTR [rbp-0xb0]
  5b4fa1:	0f bf c8             	movsx  ecx,ax
  5b4fa4:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  5b4fa7:	0f bf d0             	movsx  edx,ax
  5b4faa:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5b4fae:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5b4fb4:	41 89 d8             	mov    r8d,ebx
  5b4fb7:	89 c6                	mov    esi,eax
  5b4fb9:	48 8b 05 28 7a 8d 01 	mov    rax,QWORD PTR [rip+0x18d7a28]        # 1e8c9e8
  5b4fc0:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5b4fc7:	e8 70 7a 09 00       	call   64ca3c
  5b4fcc:	b8 01 00 00 00       	mov    eax,0x1
  5b4fd1:	e9 d6 05 00 00       	jmp    5b55ac
  5b4fd6:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b4fdd:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b4fe3:	be a8 00 00 00       	mov    esi,0xa8
  5b4fe8:	48 89 c7             	mov    rdi,rax
  5b4feb:	e8 4a f8 f1 ff       	call   4d483a
  5b4ff0:	83 e0 01             	and    eax,0x1
  5b4ff3:	84 c0                	test   al,al
  5b4ff5:	74 15                	je     5b500c
  5b4ff7:	bf 19 00 00 00       	mov    edi,0x19
  5b4ffc:	e8 ff f9 f1 ff       	call   4d4a00
  5b5001:	85 c0                	test   eax,eax
  5b5003:	74 07                	je     5b500c
  5b5005:	b8 01 00 00 00       	mov    eax,0x1
  5b500a:	eb 05                	jmp    5b5011
  5b500c:	b8 00 00 00 00       	mov    eax,0x0
  5b5011:	84 c0                	test   al,al
  5b5013:	74 0a                	je     5b501f
  5b5015:	b8 00 00 00 00       	mov    eax,0x0
  5b501a:	e9 8d 05 00 00       	jmp    5b55ac
  5b501f:	83 bd 48 ff ff ff 00 	cmp    DWORD PTR [rbp-0xb8],0x0
  5b5026:	75 22                	jne    5b504a
  5b5028:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b502f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b5035:	be a8 00 00 00       	mov    esi,0xa8
  5b503a:	48 89 c7             	mov    rdi,rax
  5b503d:	e8 f8 f7 f1 ff       	call   4d483a
  5b5042:	c1 f8 06             	sar    eax,0x6
  5b5045:	83 f8 03             	cmp    eax,0x3
  5b5048:	75 07                	jne    5b5051
  5b504a:	b8 01 00 00 00       	mov    eax,0x1
  5b504f:	eb 05                	jmp    5b5056
  5b5051:	b8 00 00 00 00       	mov    eax,0x0
  5b5056:	84 c0                	test   al,al
  5b5058:	0f 85 4a 02 00 00    	jne    5b52a8
  5b505e:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b5065:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b506b:	be d9 00 00 00       	mov    esi,0xd9
  5b5070:	48 89 c7             	mov    rdi,rax
  5b5073:	e8 c2 f7 f1 ff       	call   4d483a
  5b5078:	89 c7                	mov    edi,eax
  5b507a:	e8 81 f9 f1 ff       	call   4d4a00
  5b507f:	85 c0                	test   eax,eax
  5b5081:	75 2d                	jne    5b50b0
  5b5083:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b508a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b508d:	48 83 c0 10          	add    rax,0x10
  5b5091:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b5094:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  5b509b:	be 0e 00 00 00       	mov    esi,0xe
  5b50a0:	48 89 d7             	mov    rdi,rdx
  5b50a3:	ff d0                	call   rax
  5b50a5:	85 c0                	test   eax,eax
  5b50a7:	74 07                	je     5b50b0
  5b50a9:	b8 01 00 00 00       	mov    eax,0x1
  5b50ae:	eb 05                	jmp    5b50b5
  5b50b0:	b8 00 00 00 00       	mov    eax,0x0
  5b50b5:	84 c0                	test   al,al
  5b50b7:	0f 84 3e 01 00 00    	je     5b51fb
  5b50bd:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  5b50c4:	48 8b 8d 78 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x88]
  5b50cb:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b50d2:	48 89 ce             	mov    rsi,rcx
  5b50d5:	48 89 c7             	mov    rdi,rax
  5b50d8:	e8 03 ab 01 00       	call   5cfbe0
  5b50dd:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5b50e0:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5b50e3:	89 c7                	mov    edi,eax
  5b50e5:	e8 16 f9 f1 ff       	call   4d4a00
  5b50ea:	85 c0                	test   eax,eax
  5b50ec:	0f 94 c0             	sete   al
  5b50ef:	84 c0                	test   al,al
  5b50f1:	0f 84 04 01 00 00    	je     5b51fb
  5b50f7:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b50fe:	48 89 c7             	mov    rdi,rax
  5b5101:	e8 e8 4d f0 ff       	call   4b9eee
  5b5106:	85 c0                	test   eax,eax
  5b5108:	74 07                	je     5b5111
  5b510a:	b8 06 00 00 00       	mov    eax,0x6
  5b510f:	eb 05                	jmp    5b5116
  5b5111:	b8 07 00 00 00       	mov    eax,0x7
  5b5116:	48 8b 9d 58 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xa8]
  5b511d:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b5124:	41 b9 01 00 00 00    	mov    r9d,0x1
  5b512a:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b5130:	b9 00 00 00 00       	mov    ecx,0x0
  5b5135:	48 89 c2             	mov    rdx,rax
  5b5138:	be 0c 00 00 00       	mov    esi,0xc
  5b513d:	48 89 df             	mov    rdi,rbx
  5b5140:	e8 6b 60 ff ff       	call   5ab1b0
  5b5145:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b514c:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5b5152:	85 c0                	test   eax,eax
  5b5154:	0f 85 97 00 00 00    	jne    5b51f1
  5b515a:	bf 32 00 00 00       	mov    edi,0x32
  5b515f:	e8 9c f8 f1 ff       	call   4d4a00
  5b5164:	85 c0                	test   eax,eax
  5b5166:	0f 95 c0             	setne  al
  5b5169:	84 c0                	test   al,al
  5b516b:	74 43                	je     5b51b0
  5b516d:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b5174:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5b517b:	00 
  5b517c:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5b5183:	00 
  5b5184:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b518b:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b5191:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b5197:	b9 00 00 00 00       	mov    ecx,0x0
  5b519c:	ba 00 00 00 00       	mov    edx,0x0
  5b51a1:	be 07 00 00 00       	mov    esi,0x7
  5b51a6:	48 89 c7             	mov    rdi,rax
  5b51a9:	e8 a4 78 ff ff       	call   5aca52
  5b51ae:	eb 41                	jmp    5b51f1
  5b51b0:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b51b7:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5b51be:	00 
  5b51bf:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5b51c6:	00 
  5b51c7:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b51ce:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b51d4:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b51da:	b9 00 00 00 00       	mov    ecx,0x0
  5b51df:	ba 00 00 00 00       	mov    edx,0x0
  5b51e4:	be 06 00 00 00       	mov    esi,0x6
  5b51e9:	48 89 c7             	mov    rdi,rax
  5b51ec:	e8 61 78 ff ff       	call   5aca52
  5b51f1:	b8 00 00 00 00       	mov    eax,0x0
  5b51f6:	e9 b1 03 00 00       	jmp    5b55ac
  5b51fb:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b5202:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b5208:	be 81 01 00 00       	mov    esi,0x181
  5b520d:	48 89 c7             	mov    rdi,rax
  5b5210:	e8 25 f6 f1 ff       	call   4d483a
  5b5215:	89 c3                	mov    ebx,eax
  5b5217:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b521e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b5221:	48 83 c0 18          	add    rax,0x18
  5b5225:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b5228:	8b 95 4c ff ff ff    	mov    edx,DWORD PTR [rbp-0xb4]
  5b522e:	48 8b 8d 68 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x98]
  5b5235:	be 01 00 00 00       	mov    esi,0x1
  5b523a:	48 89 cf             	mov    rdi,rcx
  5b523d:	ff d0                	call   rax
  5b523f:	21 d8                	and    eax,ebx
  5b5241:	85 c0                	test   eax,eax
  5b5243:	0f 95 c0             	setne  al
  5b5246:	84 c0                	test   al,al
  5b5248:	74 5f                	je     5b52a9
  5b524a:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b5251:	48 89 c7             	mov    rdi,rax
  5b5254:	e8 95 4c f0 ff       	call   4b9eee
  5b5259:	85 c0                	test   eax,eax
  5b525b:	74 07                	je     5b5264
  5b525d:	b8 08 00 00 00       	mov    eax,0x8
  5b5262:	eb 05                	jmp    5b5269
  5b5264:	b8 09 00 00 00       	mov    eax,0x9
  5b5269:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5b526c:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5b526f:	48 89 c2             	mov    rdx,rax
  5b5272:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b5279:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b5280:	41 b9 01 00 00 00    	mov    r9d,0x1
  5b5286:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b528c:	b9 00 00 00 00       	mov    ecx,0x0
  5b5291:	be 0c 00 00 00       	mov    esi,0xc
  5b5296:	48 89 c7             	mov    rdi,rax
  5b5299:	e8 12 5f ff ff       	call   5ab1b0
  5b529e:	b8 00 00 00 00       	mov    eax,0x0
  5b52a3:	e9 04 03 00 00       	jmp    5b55ac
  5b52a8:	90                   	nop
  5b52a9:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b52b0:	48 89 c7             	mov    rdi,rax
  5b52b3:	e8 36 4c f0 ff       	call   4b9eee
  5b52b8:	85 c0                	test   eax,eax
  5b52ba:	74 11                	je     5b52cd
  5b52bc:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b52c3:	48 89 c7             	mov    rdi,rax
  5b52c6:	e8 c9 a8 04 00       	call   5ffb94
  5b52cb:	eb 0f                	jmp    5b52dc
  5b52cd:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b52d4:	48 89 c7             	mov    rdi,rax
  5b52d7:	e8 20 94 01 00       	call   5ce6fc
  5b52dc:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  5b52e0:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  5b52e5:	74 40                	je     5b5327
  5b52e7:	48 8b b5 58 ff ff ff 	mov    rsi,QWORD PTR [rbp-0xa8]
  5b52ee:	48 8b 8d 78 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x88]
  5b52f5:	8b 95 4c ff ff ff    	mov    edx,DWORD PTR [rbp-0xb4]
  5b52fb:	8b 9d 50 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xb0]
  5b5301:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b5305:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5b530c:	ff 
  5b530d:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5b5314:	41 b9 09 00 00 00    	mov    r9d,0x9
  5b531a:	49 89 f0             	mov    r8,rsi
  5b531d:	89 de                	mov    esi,ebx
  5b531f:	48 89 c7             	mov    rdi,rax
  5b5322:	e8 8b b0 f2 ff       	call   4e03b2
  5b5327:	44 0f b6 85 40 ff ff 	movzx  r8d,BYTE PTR [rbp-0xc0]
  5b532e:	ff 
  5b532f:	8b bd 44 ff ff ff    	mov    edi,DWORD PTR [rbp-0xbc]
  5b5335:	8b 8d 4c ff ff ff    	mov    ecx,DWORD PTR [rbp-0xb4]
  5b533b:	8b 95 50 ff ff ff    	mov    edx,DWORD PTR [rbp-0xb0]
  5b5341:	8b 9d 54 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xac]
  5b5347:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b534e:	8b 75 28             	mov    esi,DWORD PTR [rbp+0x28]
  5b5351:	89 34 24             	mov    DWORD PTR [rsp],esi
  5b5354:	45 89 c1             	mov    r9d,r8d
  5b5357:	41 89 f8             	mov    r8d,edi
  5b535a:	89 de                	mov    esi,ebx
  5b535c:	48 89 c7             	mov    rdi,rax
  5b535f:	e8 98 0a 00 00       	call   5b5dfc
  5b5364:	83 7d 18 00          	cmp    DWORD PTR [rbp+0x18],0x0
  5b5368:	7e 4c                	jle    5b53b6
  5b536a:	81 7d 18 ff ff 00 00 	cmp    DWORD PTR [rbp+0x18],0xffff
  5b5371:	7f 43                	jg     5b53b6
  5b5373:	83 7d 20 00          	cmp    DWORD PTR [rbp+0x20],0x0
  5b5377:	7e 3d                	jle    5b53b6
  5b5379:	83 7d 20 14          	cmp    DWORD PTR [rbp+0x20],0x14
  5b537d:	7f 37                	jg     5b53b6
  5b537f:	44 0f b6 85 40 ff ff 	movzx  r8d,BYTE PTR [rbp-0xc0]
  5b5386:	ff 
  5b5387:	8b bd 44 ff ff ff    	mov    edi,DWORD PTR [rbp-0xbc]
  5b538d:	8b 4d 20             	mov    ecx,DWORD PTR [rbp+0x20]
  5b5390:	8b 55 18             	mov    edx,DWORD PTR [rbp+0x18]
  5b5393:	8b 9d 54 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xac]
  5b5399:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b53a0:	8b 75 28             	mov    esi,DWORD PTR [rbp+0x28]
  5b53a3:	89 34 24             	mov    DWORD PTR [rsp],esi
  5b53a6:	45 89 c1             	mov    r9d,r8d
  5b53a9:	41 89 f8             	mov    r8d,edi
  5b53ac:	89 de                	mov    esi,ebx
  5b53ae:	48 89 c7             	mov    rdi,rax
  5b53b1:	e8 46 0a 00 00       	call   5b5dfc
  5b53b6:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  5b53bb:	74 40                	je     5b53fd
  5b53bd:	48 8b b5 58 ff ff ff 	mov    rsi,QWORD PTR [rbp-0xa8]
  5b53c4:	48 8b 8d 78 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x88]
  5b53cb:	8b 95 4c ff ff ff    	mov    edx,DWORD PTR [rbp-0xb4]
  5b53d1:	8b 9d 50 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xb0]
  5b53d7:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b53db:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5b53e2:	ff 
  5b53e3:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5b53ea:	41 b9 01 00 00 00    	mov    r9d,0x1
  5b53f0:	49 89 f0             	mov    r8,rsi
  5b53f3:	89 de                	mov    esi,ebx
  5b53f5:	48 89 c7             	mov    rdi,rax
  5b53f8:	e8 b5 af f2 ff       	call   4e03b2
  5b53fd:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b5404:	48 89 c7             	mov    rdi,rax
  5b5407:	e8 e2 4a f0 ff       	call   4b9eee
  5b540c:	85 c0                	test   eax,eax
  5b540e:	74 11                	je     5b5421
  5b5410:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b5417:	48 89 c7             	mov    rdi,rax
  5b541a:	e8 75 a7 04 00       	call   5ffb94
  5b541f:	eb 0f                	jmp    5b5430
  5b5421:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b5428:	48 89 c7             	mov    rdi,rax
  5b542b:	e8 cc 92 01 00       	call   5ce6fc
  5b5430:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  5b5434:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  5b5439:	0f 84 68 01 00 00    	je     5b55a7
  5b543f:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b5446:	be 07 00 00 00       	mov    esi,0x7
  5b544b:	48 89 c7             	mov    rdi,rax
  5b544e:	e8 b3 f4 f1 ff       	call   4d4906
  5b5453:	85 c0                	test   eax,eax
  5b5455:	74 17                	je     5b546e
  5b5457:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b545e:	48 3b 85 58 ff ff ff 	cmp    rax,QWORD PTR [rbp-0xa8]
  5b5465:	74 07                	je     5b546e
  5b5467:	b8 01 00 00 00       	mov    eax,0x1
  5b546c:	eb 05                	jmp    5b5473
  5b546e:	b8 00 00 00 00       	mov    eax,0x0
  5b5473:	84 c0                	test   al,al
  5b5475:	0f 84 dc 00 00 00    	je     5b5557
  5b547b:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b5482:	48 89 c7             	mov    rdi,rax
  5b5485:	e8 6e 20 02 00       	call   5d74f8
  5b548a:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5b548e:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5b5493:	0f 84 be 00 00 00    	je     5b5557
  5b5499:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b54a0:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b54a7:	98                   	cwde
  5b54a8:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5b54ab:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b54b2:	0f b6 80 a0 13 00 00 	movzx  eax,BYTE PTR [rax+0x13a0]
  5b54b9:	3c 01                	cmp    al,0x1
  5b54bb:	75 21                	jne    5b54de
  5b54bd:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5b54c1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b54c4:	48 83 c0 10          	add    rax,0x10
  5b54c8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b54cb:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  5b54cf:	be 16 00 00 00       	mov    esi,0x16
  5b54d4:	48 89 d7             	mov    rdi,rdx
  5b54d7:	ff d0                	call   rax
  5b54d9:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5b54dc:	eb 31                	jmp    5b550f
  5b54de:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b54e5:	0f b6 80 a0 13 00 00 	movzx  eax,BYTE PTR [rax+0x13a0]
  5b54ec:	3c 02                	cmp    al,0x2
  5b54ee:	75 1f                	jne    5b550f
  5b54f0:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5b54f4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b54f7:	48 83 c0 10          	add    rax,0x10
  5b54fb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b54fe:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  5b5502:	be 17 00 00 00       	mov    esi,0x17
  5b5507:	48 89 d7             	mov    rdi,rdx
  5b550a:	ff d0                	call   rax
  5b550c:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5b550f:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b5516:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5b551d:	0f be d0             	movsx  edx,al
  5b5520:	48 8b b5 78 ff ff ff 	mov    rsi,QWORD PTR [rbp-0x88]
  5b5527:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  5b552e:	8b 5d ec             	mov    ebx,DWORD PTR [rbp-0x14]
  5b5531:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b5535:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5b553c:	ff 
  5b553d:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5b5544:	41 b9 06 00 00 00    	mov    r9d,0x6
  5b554a:	49 89 f0             	mov    r8,rsi
  5b554d:	89 de                	mov    esi,ebx
  5b554f:	48 89 c7             	mov    rdi,rax
  5b5552:	e8 5b ae f2 ff       	call   4e03b2
  5b5557:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b555e:	48 3b 85 58 ff ff ff 	cmp    rax,QWORD PTR [rbp-0xa8]
  5b5565:	74 40                	je     5b55a7
  5b5567:	48 8b b5 78 ff ff ff 	mov    rsi,QWORD PTR [rbp-0x88]
  5b556e:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  5b5575:	8b 95 4c ff ff ff    	mov    edx,DWORD PTR [rbp-0xb4]
  5b557b:	8b 9d 50 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xb0]
  5b5581:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b5585:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5b558c:	ff 
  5b558d:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5b5594:	41 b9 07 00 00 00    	mov    r9d,0x7
  5b559a:	49 89 f0             	mov    r8,rsi
  5b559d:	89 de                	mov    esi,ebx
  5b559f:	48 89 c7             	mov    rdi,rax
  5b55a2:	e8 0b ae f2 ff       	call   4e03b2
  5b55a7:	b8 01 00 00 00       	mov    eax,0x1
  5b55ac:	48 81 c4 d8 00 00 00 	add    rsp,0xd8
  5b55b3:	5b                   	pop    rbx
  5b55b4:	c9                   	leave
  5b55b5:	c3                   	ret
