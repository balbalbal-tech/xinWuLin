
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000cd336a <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x3347c>:
  cd336a:	55                   	push   %rbp
  cd336b:	48 89 e5             	mov    %rsp,%rbp
  cd336e:	48 83 ec 60          	sub    $0x60,%rsp
  cd3372:	48 89 7d b8          	mov    %rdi,-0x48(%rbp)
  cd3376:	48 89 75 b0          	mov    %rsi,-0x50(%rbp)
  cd337a:	48 89 55 a8          	mov    %rdx,-0x58(%rbp)
  cd337e:	48 8b 45 b0          	mov    -0x50(%rbp),%rax
  cd3382:	48 8b 00             	mov    (%rax),%rax
  cd3385:	48 83 c0 10          	add    $0x10,%rax
  cd3389:	48 8b 00             	mov    (%rax),%rax
  cd338c:	48 8b 55 b0          	mov    -0x50(%rbp),%rdx
  cd3390:	be 00 00 00 00       	mov    $0x0,%esi
  cd3395:	48 89 d7             	mov    %rdx,%rdi
  cd3398:	ff d0                	call   *%rax
  cd339a:	89 45 ec             	mov    %eax,-0x14(%rbp)
  cd339d:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  cd33a1:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  cd33a7:	be e6 01 00 00       	mov    $0x1e6,%esi
  cd33ac:	48 89 c7             	mov    %rax,%rdi
  cd33af:	e8 86 14 80 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  cd33b4:	89 45 e8             	mov    %eax,-0x18(%rbp)
  cd33b7:	8b 45 e8             	mov    -0x18(%rbp),%eax
  cd33ba:	85 c0                	test   %eax,%eax
  cd33bc:	0f 8e 84 00 00 00    	jle    cd3446 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x33558>
  cd33c2:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  cd33c6:	48 8d 50 38          	lea    0x38(%rax),%rdx
  cd33ca:	48 8d 45 e8          	lea    -0x18(%rbp),%rax
  cd33ce:	48 89 c6             	mov    %rax,%rsi
  cd33d1:	48 89 d7             	mov    %rdx,%rdi
  cd33d4:	e8 7d 5f 00 00       	call   cd9356 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x39468>
  cd33d9:	89 45 f0             	mov    %eax,-0x10(%rbp)
  cd33dc:	83 7d f0 00          	cmpl   $0x0,-0x10(%rbp)
  cd33e0:	7e 64                	jle    cd3446 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x33558>
  cd33e2:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  cd33e6:	48 8d 50 38          	lea    0x38(%rax),%rdx
  cd33ea:	48 8d 45 e8          	lea    -0x18(%rbp),%rax
  cd33ee:	48 89 c6             	mov    %rax,%rsi
  cd33f1:	48 89 d7             	mov    %rdx,%rdi
  cd33f4:	e8 83 5f 00 00       	call   cd937c <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x3948e>
  cd33f9:	48 89 45 d0          	mov    %rax,-0x30(%rbp)
  cd33fd:	c7 45 f4 00 00 00 00 	movl   $0x0,-0xc(%rbp)
  cd3404:	eb 33                	jmp    cd3439 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x3354b>
  cd3406:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  cd340a:	48 89 c7             	mov    %rax,%rdi
  cd340d:	e8 ce 7b 87 ff       	call   54afe0 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x19712>
  cd3412:	8b 40 04             	mov    0x4(%rax),%eax
  cd3415:	3b 45 ec             	cmp    -0x14(%rbp),%eax
  cd3418:	0f 94 c0             	sete   %al
  cd341b:	84 c0                	test   %al,%al
  cd341d:	74 0a                	je     cd3429 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x3353b>
  cd341f:	b8 00 00 00 00       	mov    $0x0,%eax
  cd3424:	e9 cf 00 00 00       	jmp    cd34f8 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x3360a>
  cd3429:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  cd342d:	48 89 c7             	mov    %rax,%rdi
  cd3430:	e8 65 3d e0 ff       	call   ad719a <std::map<int, std::vector<tagAttributeElem, std::allocator<tagAttributeElem> >, std::less<int>, std::allocator<std::pair<int const, std::vector<tagAttributeElem, std::allocator<tagAttributeElem> > > > >::~map()@@Base+0x640a>
  cd3435:	83 45 f4 01          	addl   $0x1,-0xc(%rbp)
  cd3439:	8b 45 f4             	mov    -0xc(%rbp),%eax
  cd343c:	3b 45 f0             	cmp    -0x10(%rbp),%eax
  cd343f:	0f 9c c0             	setl   %al
  cd3442:	84 c0                	test   %al,%al
  cd3444:	75 c0                	jne    cd3406 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x33518>
  cd3446:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  cd344a:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  cd3450:	be e7 01 00 00       	mov    $0x1e7,%esi
  cd3455:	48 89 c7             	mov    %rax,%rdi
  cd3458:	e8 dd 13 80 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  cd345d:	89 45 e4             	mov    %eax,-0x1c(%rbp)
  cd3460:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  cd3463:	85 c0                	test   %eax,%eax
  cd3465:	0f 8e 88 00 00 00    	jle    cd34f3 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x33605>
  cd346b:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  cd346f:	48 8d 50 08          	lea    0x8(%rax),%rdx
  cd3473:	48 8d 45 e4          	lea    -0x1c(%rbp),%rax
  cd3477:	48 89 c6             	mov    %rax,%rsi
  cd347a:	48 89 d7             	mov    %rdx,%rdi
  cd347d:	e8 d4 5e 00 00       	call   cd9356 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x39468>
  cd3482:	89 45 f8             	mov    %eax,-0x8(%rbp)
  cd3485:	83 7d f8 00          	cmpl   $0x0,-0x8(%rbp)
  cd3489:	7e 61                	jle    cd34ec <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x335fe>
  cd348b:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  cd348f:	48 8d 50 08          	lea    0x8(%rax),%rdx
  cd3493:	48 8d 45 e4          	lea    -0x1c(%rbp),%rax
  cd3497:	48 89 c6             	mov    %rax,%rsi
  cd349a:	48 89 d7             	mov    %rdx,%rdi
  cd349d:	e8 da 5e 00 00       	call   cd937c <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x3948e>
  cd34a2:	48 89 45 c0          	mov    %rax,-0x40(%rbp)
  cd34a6:	c7 45 fc 00 00 00 00 	movl   $0x0,-0x4(%rbp)
  cd34ad:	eb 30                	jmp    cd34df <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x335f1>
  cd34af:	48 8d 45 c0          	lea    -0x40(%rbp),%rax
  cd34b3:	48 89 c7             	mov    %rax,%rdi
  cd34b6:	e8 25 7b 87 ff       	call   54afe0 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x19712>
  cd34bb:	8b 40 04             	mov    0x4(%rax),%eax
  cd34be:	3b 45 ec             	cmp    -0x14(%rbp),%eax
  cd34c1:	0f 94 c0             	sete   %al
  cd34c4:	84 c0                	test   %al,%al
  cd34c6:	74 07                	je     cd34cf <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x335e1>
  cd34c8:	b8 01 00 00 00       	mov    $0x1,%eax
  cd34cd:	eb 29                	jmp    cd34f8 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x3360a>
  cd34cf:	48 8d 45 c0          	lea    -0x40(%rbp),%rax
  cd34d3:	48 89 c7             	mov    %rax,%rdi
  cd34d6:	e8 bf 3c e0 ff       	call   ad719a <std::map<int, std::vector<tagAttributeElem, std::allocator<tagAttributeElem> >, std::less<int>, std::allocator<std::pair<int const, std::vector<tagAttributeElem, std::allocator<tagAttributeElem> > > > >::~map()@@Base+0x640a>
  cd34db:	83 45 fc 01          	addl   $0x1,-0x4(%rbp)
  cd34df:	8b 45 fc             	mov    -0x4(%rbp),%eax
  cd34e2:	3b 45 f8             	cmp    -0x8(%rbp),%eax
  cd34e5:	0f 9c c0             	setl   %al
  cd34e8:	84 c0                	test   %al,%al
  cd34ea:	75 c3                	jne    cd34af <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x335c1>
  cd34ec:	b8 00 00 00 00       	mov    $0x0,%eax
  cd34f1:	eb 05                	jmp    cd34f8 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x3360a>
  cd34f3:	b8 01 00 00 00       	mov    $0x1,%eax
  cd34f8:	c9                   	leave
  cd34f9:	c3                   	ret
