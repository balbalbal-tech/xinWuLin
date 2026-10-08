
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000005b4484 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82bb6>:
  5b4484:	55                   	push   %rbp
  5b4485:	48 89 e5             	mov    %rsp,%rbp
  5b4488:	53                   	push   %rbx
  5b4489:	48 81 ec d8 00 00 00 	sub    $0xd8,%rsp
  5b4490:	48 89 bd 58 ff ff ff 	mov    %rdi,-0xa8(%rbp)
  5b4497:	89 b5 54 ff ff ff    	mov    %esi,-0xac(%rbp)
  5b449d:	89 95 50 ff ff ff    	mov    %edx,-0xb0(%rbp)
  5b44a3:	89 8d 4c ff ff ff    	mov    %ecx,-0xb4(%rbp)
  5b44a9:	44 89 85 48 ff ff ff 	mov    %r8d,-0xb8(%rbp)
  5b44b0:	44 89 8d 44 ff ff ff 	mov    %r9d,-0xbc(%rbp)
  5b44b7:	8b 45 10             	mov    0x10(%rbp),%eax
  5b44ba:	88 85 40 ff ff ff    	mov    %al,-0xc0(%rbp)
  5b44c0:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b44c7:	8b 80 5c 01 00 00    	mov    0x15c(%rax),%eax
  5b44cd:	83 f8 0b             	cmp    $0xb,%eax
  5b44d0:	75 0a                	jne    5b44dc <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82c0e>
  5b44d2:	b8 00 00 00 00       	mov    $0x0,%eax
  5b44d7:	e9 d0 10 00 00       	jmp    5b55ac <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83cde>
  5b44dc:	8b 95 4c ff ff ff    	mov    -0xb4(%rbp),%edx
  5b44e2:	8b 85 50 ff ff ff    	mov    -0xb0(%rbp),%eax
  5b44e8:	41 b8 ff ff ff ff    	mov    $0xffffffff,%r8d
  5b44ee:	b9 00 00 00 00       	mov    $0x0,%ecx
  5b44f3:	89 c6                	mov    %eax,%esi
  5b44f5:	48 8b 05 24 94 8d 01 	mov    0x18d9424(%rip),%rax        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5b44fc:	48 89 c7             	mov    %rax,%rdi
  5b44ff:	e8 3c bc 10 00       	call   6c0140 <KSkillManager::~KSkillManager()@@Base+0x1e44>
  5b4504:	48 89 85 68 ff ff ff 	mov    %rax,-0x98(%rbp)
  5b450b:	48 83 bd 68 ff ff ff 	cmpq   $0x0,-0x98(%rbp)
  5b4512:	00 
  5b4513:	75 0a                	jne    5b451f <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82c51>
  5b4515:	b8 00 00 00 00       	mov    $0x0,%eax
  5b451a:	e9 8d 10 00 00       	jmp    5b55ac <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83cde>
  5b451f:	48 8b 85 68 ff ff ff 	mov    -0x98(%rbp),%rax
  5b4526:	48 8b 00             	mov    (%rax),%rax
  5b4529:	48 83 c0 10          	add    $0x10,%rax
  5b452d:	48 8b 00             	mov    (%rax),%rax
  5b4530:	48 8b 95 68 ff ff ff 	mov    -0x98(%rbp),%rdx
  5b4537:	be 04 00 00 00       	mov    $0x4,%esi
  5b453c:	48 89 d7             	mov    %rdx,%rdi
  5b453f:	ff d0                	call   *%rax
  5b4541:	89 85 74 ff ff ff    	mov    %eax,-0x8c(%rbp)
  5b4547:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b454e:	8b 80 40 01 00 00    	mov    0x140(%rax),%eax
  5b4554:	83 f8 05             	cmp    $0x5,%eax
  5b4557:	74 12                	je     5b456b <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82c9d>
  5b4559:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b4560:	8b 80 40 01 00 00    	mov    0x140(%rax),%eax
  5b4566:	83 f8 06             	cmp    $0x6,%eax
  5b4569:	75 49                	jne    5b45b4 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82ce6>
  5b456b:	48 8b 85 68 ff ff ff 	mov    -0x98(%rbp),%rax
  5b4572:	48 8b 00             	mov    (%rax),%rax
  5b4575:	48 83 c0 18          	add    $0x18,%rax
  5b4579:	48 8b 00             	mov    (%rax),%rax
  5b457c:	8b 95 4c ff ff ff    	mov    -0xb4(%rbp),%edx
  5b4582:	48 8b 8d 68 ff ff ff 	mov    -0x98(%rbp),%rcx
  5b4589:	be 01 00 00 00       	mov    $0x1,%esi
  5b458e:	48 89 cf             	mov    %rcx,%rdi
  5b4591:	ff d0                	call   *%rax
  5b4593:	89 45 8c             	mov    %eax,-0x74(%rbp)
  5b4596:	8b 45 8c             	mov    -0x74(%rbp),%eax
  5b4599:	83 e0 20             	and    $0x20,%eax
  5b459c:	85 c0                	test   %eax,%eax
  5b459e:	75 14                	jne    5b45b4 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82ce6>
  5b45a0:	8b 45 8c             	mov    -0x74(%rbp),%eax
  5b45a3:	83 e0 10             	and    $0x10,%eax
  5b45a6:	85 c0                	test   %eax,%eax
  5b45a8:	75 0a                	jne    5b45b4 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82ce6>
  5b45aa:	b8 00 00 00 00       	mov    $0x0,%eax
  5b45af:	e9 f8 0f 00 00       	jmp    5b55ac <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83cde>
  5b45b4:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b45bb:	8b 80 48 14 00 00    	mov    0x1448(%rax),%eax
  5b45c1:	25 00 02 00 00       	and    $0x200,%eax
  5b45c6:	85 c0                	test   %eax,%eax
  5b45c8:	74 0a                	je     5b45d4 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82d06>
  5b45ca:	b8 00 00 00 00       	mov    $0x0,%eax
  5b45cf:	e9 d8 0f 00 00       	jmp    5b55ac <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83cde>
  5b45d4:	83 bd 74 ff ff ff 03 	cmpl   $0x3,-0x8c(%rbp)
  5b45db:	74 47                	je     5b4624 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82d56>
  5b45dd:	83 bd 74 ff ff ff 19 	cmpl   $0x19,-0x8c(%rbp)
  5b45e4:	74 3e                	je     5b4624 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82d56>
  5b45e6:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b45ed:	8b 80 48 14 00 00    	mov    0x1448(%rax),%eax
  5b45f3:	25 00 00 08 00       	and    $0x80000,%eax
  5b45f8:	85 c0                	test   %eax,%eax
  5b45fa:	75 21                	jne    5b461d <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82d4f>
  5b45fc:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b4603:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b4609:	be c1 00 00 00       	mov    $0xc1,%esi
  5b460e:	48 89 c7             	mov    %rax,%rdi
  5b4611:	e8 24 02 f2 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5b4616:	83 e0 04             	and    $0x4,%eax
  5b4619:	85 c0                	test   %eax,%eax
  5b461b:	74 07                	je     5b4624 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82d56>
  5b461d:	b8 01 00 00 00       	mov    $0x1,%eax
  5b4622:	eb 05                	jmp    5b4629 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82d5b>
  5b4624:	b8 00 00 00 00       	mov    $0x0,%eax
  5b4629:	84 c0                	test   %al,%al
  5b462b:	74 0a                	je     5b4637 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82d69>
  5b462d:	b8 00 00 00 00       	mov    $0x0,%eax
  5b4632:	e9 75 0f 00 00       	jmp    5b55ac <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83cde>
  5b4637:	e8 11 6a f0 ff       	call   4bb04d <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x539>
  5b463c:	48 8b 95 58 ff ff ff 	mov    -0xa8(%rbp),%rdx
  5b4643:	48 8b 8d 68 ff ff ff 	mov    -0x98(%rbp),%rcx
  5b464a:	48 89 ce             	mov    %rcx,%rsi
  5b464d:	48 89 c7             	mov    %rax,%rdi
  5b4650:	e8 15 ed 71 00       	call   cd336a <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x3347c>
  5b4655:	83 f0 01             	xor    $0x1,%eax
  5b4658:	84 c0                	test   %al,%al
  5b465a:	74 0a                	je     5b4666 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82d98>
  5b465c:	b8 00 00 00 00       	mov    $0x0,%eax
  5b4661:	e9 46 0f 00 00       	jmp    5b55ac <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83cde>
  5b4666:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b466d:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b4673:	be 1d 01 00 00       	mov    $0x11d,%esi
  5b4678:	48 89 c7             	mov    %rax,%rdi
  5b467b:	e8 ba 01 f2 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5b4680:	89 c7                	mov    %eax,%edi
  5b4682:	e8 79 03 f2 ff       	call   4d4a00 <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x15986>
  5b4687:	85 c0                	test   %eax,%eax
  5b4689:	74 4d                	je     5b46d8 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82e0a>
  5b468b:	48 8b 85 68 ff ff ff 	mov    -0x98(%rbp),%rax
  5b4692:	48 8b 00             	mov    (%rax),%rax
  5b4695:	48 83 c0 10          	add    $0x10,%rax
  5b4699:	48 8b 00             	mov    (%rax),%rax
  5b469c:	48 8b 95 68 ff ff ff 	mov    -0x98(%rbp),%rdx
  5b46a3:	be 0b 00 00 00       	mov    $0xb,%esi
  5b46a8:	48 89 d7             	mov    %rdx,%rdi
  5b46ab:	ff d0                	call   *%rax
  5b46ad:	25 00 04 00 00       	and    $0x400,%eax
  5b46b2:	85 c0                	test   %eax,%eax
  5b46b4:	74 22                	je     5b46d8 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82e0a>
  5b46b6:	83 bd 74 ff ff ff 03 	cmpl   $0x3,-0x8c(%rbp)
  5b46bd:	74 19                	je     5b46d8 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82e0a>
  5b46bf:	83 bd 74 ff ff ff 19 	cmpl   $0x19,-0x8c(%rbp)
  5b46c6:	74 10                	je     5b46d8 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82e0a>
  5b46c8:	83 bd 74 ff ff ff 00 	cmpl   $0x0,-0x8c(%rbp)
  5b46cf:	74 07                	je     5b46d8 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82e0a>
  5b46d1:	b8 01 00 00 00       	mov    $0x1,%eax
  5b46d6:	eb 05                	jmp    5b46dd <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82e0f>
  5b46d8:	b8 00 00 00 00       	mov    $0x0,%eax
  5b46dd:	84 c0                	test   %al,%al
  5b46df:	74 0a                	je     5b46eb <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82e1d>
  5b46e1:	b8 00 00 00 00       	mov    $0x0,%eax
  5b46e6:	e9 c1 0e 00 00       	jmp    5b55ac <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83cde>
  5b46eb:	48 8b 05 d6 9d 8d 01 	mov    0x18d9dd6(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b46f2:	48 8b 80 e8 a9 12 00 	mov    0x12a9e8(%rax),%rax
  5b46f9:	8b 95 54 ff ff ff    	mov    -0xac(%rbp),%edx
  5b46ff:	89 d6                	mov    %edx,%esi
  5b4701:	48 89 c7             	mov    %rax,%rdi
  5b4704:	e8 25 6d f0 ff       	call   4bb42e <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x91a>
  5b4709:	48 89 85 78 ff ff ff 	mov    %rax,-0x88(%rbp)
  5b4710:	48 83 bd 78 ff ff ff 	cmpq   $0x0,-0x88(%rbp)
  5b4717:	00 
  5b4718:	74 13                	je     5b472d <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82e5f>
  5b471a:	48 8b 85 78 ff ff ff 	mov    -0x88(%rbp),%rax
  5b4721:	48 89 c7             	mov    %rax,%rdi
  5b4724:	e8 93 01 f2 ff       	call   4d48bc <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x15842>
  5b4729:	85 c0                	test   %eax,%eax
  5b472b:	75 07                	jne    5b4734 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82e66>
  5b472d:	b8 01 00 00 00       	mov    $0x1,%eax
  5b4732:	eb 05                	jmp    5b4739 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82e6b>
  5b4734:	b8 00 00 00 00       	mov    $0x0,%eax
  5b4739:	84 c0                	test   %al,%al
  5b473b:	74 0a                	je     5b4747 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82e79>
  5b473d:	b8 00 00 00 00       	mov    $0x0,%eax
  5b4742:	e9 65 0e 00 00       	jmp    5b55ac <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83cde>
  5b4747:	48 8b 85 78 ff ff ff 	mov    -0x88(%rbp),%rax
  5b474e:	8b 80 5c 01 00 00    	mov    0x15c(%rax),%eax
  5b4754:	83 f8 04             	cmp    $0x4,%eax
  5b4757:	74 12                	je     5b476b <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82e9d>
  5b4759:	48 8b 85 78 ff ff ff 	mov    -0x88(%rbp),%rax
  5b4760:	8b 80 5c 01 00 00    	mov    0x15c(%rax),%eax
  5b4766:	83 f8 0e             	cmp    $0xe,%eax
  5b4769:	75 57                	jne    5b47c2 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82ef4>
  5b476b:	48 8b 85 78 ff ff ff 	mov    -0x88(%rbp),%rax
  5b4772:	8b 90 48 13 00 00    	mov    0x1348(%rax),%edx
  5b4778:	48 8b 05 49 9d 8d 01 	mov    0x18d9d49(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b477f:	48 8b 80 e8 a9 12 00 	mov    0x12a9e8(%rax),%rax
  5b4786:	89 d6                	mov    %edx,%esi
  5b4788:	48 89 c7             	mov    %rax,%rdi
  5b478b:	e8 9e 6c f0 ff       	call   4bb42e <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x91a>
  5b4790:	48 89 85 78 ff ff ff 	mov    %rax,-0x88(%rbp)
  5b4797:	48 83 bd 78 ff ff ff 	cmpq   $0x0,-0x88(%rbp)
  5b479e:	00 
  5b479f:	75 0a                	jne    5b47ab <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82edd>
  5b47a1:	b8 00 00 00 00       	mov    $0x0,%eax
  5b47a6:	e9 01 0e 00 00       	jmp    5b55ac <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83cde>
  5b47ab:	48 8b 85 78 ff ff ff 	mov    -0x88(%rbp),%rax
  5b47b2:	48 89 c7             	mov    %rax,%rdi
  5b47b5:	e8 02 01 f2 ff       	call   4d48bc <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x15842>
  5b47ba:	89 85 54 ff ff ff    	mov    %eax,-0xac(%rbp)
  5b47c0:	eb 67                	jmp    5b4829 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82f5b>
  5b47c2:	48 8b 85 78 ff ff ff 	mov    -0x88(%rbp),%rax
  5b47c9:	8b 80 5c 01 00 00    	mov    0x15c(%rax),%eax
  5b47cf:	83 f8 07             	cmp    $0x7,%eax
  5b47d2:	75 55                	jne    5b4829 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82f5b>
  5b47d4:	48 8b 85 78 ff ff ff 	mov    -0x88(%rbp),%rax
  5b47db:	8b 90 e8 00 00 00    	mov    0xe8(%rax),%edx
  5b47e1:	48 8b 05 e0 9c 8d 01 	mov    0x18d9ce0(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b47e8:	48 8b 80 e8 a9 12 00 	mov    0x12a9e8(%rax),%rax
  5b47ef:	89 d6                	mov    %edx,%esi
  5b47f1:	48 89 c7             	mov    %rax,%rdi
  5b47f4:	e8 35 6c f0 ff       	call   4bb42e <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x91a>
  5b47f9:	48 89 85 78 ff ff ff 	mov    %rax,-0x88(%rbp)
  5b4800:	48 83 bd 78 ff ff ff 	cmpq   $0x0,-0x88(%rbp)
  5b4807:	00 
  5b4808:	75 0a                	jne    5b4814 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82f46>
  5b480a:	b8 00 00 00 00       	mov    $0x0,%eax
  5b480f:	e9 98 0d 00 00       	jmp    5b55ac <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83cde>
  5b4814:	48 8b 85 78 ff ff ff 	mov    -0x88(%rbp),%rax
  5b481b:	48 89 c7             	mov    %rax,%rdi
  5b481e:	e8 99 00 f2 ff       	call   4d48bc <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x15842>
  5b4823:	89 85 54 ff ff ff    	mov    %eax,-0xac(%rbp)
  5b4829:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b4830:	8b 80 5c 01 00 00    	mov    0x15c(%rax),%eax
  5b4836:	83 f8 06             	cmp    $0x6,%eax
  5b4839:	74 12                	je     5b484d <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82f7f>
  5b483b:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b4842:	8b 80 5c 01 00 00    	mov    0x15c(%rax),%eax
  5b4848:	83 f8 08             	cmp    $0x8,%eax
  5b484b:	75 0a                	jne    5b4857 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82f89>
  5b484d:	b8 00 00 00 00       	mov    $0x0,%eax
  5b4852:	e9 55 0d 00 00       	jmp    5b55ac <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83cde>
  5b4857:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b485e:	8b 80 5c 01 00 00    	mov    0x15c(%rax),%eax
  5b4864:	83 f8 07             	cmp    $0x7,%eax
  5b4867:	75 3f                	jne    5b48a8 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82fda>
  5b4869:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b4870:	48 89 c7             	mov    %rax,%rdi
  5b4873:	e8 84 9e 01 00       	call   5ce6fc <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x9ce2e>
  5b4878:	48 89 45 90          	mov    %rax,-0x70(%rbp)
  5b487c:	48 8b 45 90          	mov    -0x70(%rbp),%rax
  5b4880:	8b 98 78 01 00 00    	mov    0x178(%rax),%ebx
  5b4886:	48 8b 85 78 ff ff ff 	mov    -0x88(%rbp),%rax
  5b488d:	48 89 c7             	mov    %rax,%rdi
  5b4890:	e8 27 00 f2 ff       	call   4d48bc <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x15842>
  5b4895:	39 c3                	cmp    %eax,%ebx
  5b4897:	0f 95 c0             	setne  %al
  5b489a:	84 c0                	test   %al,%al
  5b489c:	74 0a                	je     5b48a8 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x82fda>
  5b489e:	b8 00 00 00 00       	mov    $0x0,%eax
  5b48a3:	e9 04 0d 00 00       	jmp    5b55ac <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83cde>
  5b48a8:	83 bd 74 ff ff ff 03 	cmpl   $0x3,-0x8c(%rbp)
  5b48af:	0f 84 f4 09 00 00    	je     5b52a9 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x839db>
  5b48b5:	83 bd 74 ff ff ff 19 	cmpl   $0x19,-0x8c(%rbp)
  5b48bc:	0f 84 e7 09 00 00    	je     5b52a9 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x839db>
