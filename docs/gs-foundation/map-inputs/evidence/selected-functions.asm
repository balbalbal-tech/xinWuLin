# server-config-path; nearest-symbol label is not function identity

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006e74e8 <KSubWorldSet::~KSubWorldSet()@@Base+0x7d2>:
  6e74e8:	ba 00 00 00 00       	mov    $0x0,%edx
  6e74ed:	be 00 00 00 00       	mov    $0x0,%esi
  6e74f2:	48 8d 3d c9 a1 ce 00 	lea    0xcea1c9(%rip),%rdi        # 13d16c2 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xfa62>
  6e74f9:	e8 2a f6 86 00       	call   f56b28 <KStateChessConfig::~KStateChessConfig()@@Base+0x2c62>
  6e74fe:	48 89 c2             	mov    %rax,%rdx
  6e7501:	48 8d 45 90          	lea    -0x70(%rbp),%rax
  6e7505:	48 89 d6             	mov    %rdx,%rsi
  6e7508:	48 89 c7             	mov    %rax,%rdi
  6e750b:	e8 f2 43 d7 ff       	call   45b902 <KMutex::~KMutex()@@Base+0x1f6>
  6e7510:	ba 00 00 00 00       	mov    $0x0,%edx
  6e7515:	be 00 00 00 00       	mov    $0x0,%esi
  6e751a:	48 8d 3d b7 a1 ce 00 	lea    0xcea1b7(%rip),%rdi        # 13d16d8 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xfa78>
  6e7521:	e8 02 f6 86 00       	call   f56b28 <KStateChessConfig::~KStateChessConfig()@@Base+0x2c62>
  6e7526:	48 8b 95 48 fd ff ff 	mov    -0x2b8(%rbp),%rdx
  6e752d:	48 81 c2 c0 2c 00 00 	add    $0x2cc0,%rdx
  6e7534:	48 89 c6             	mov    %rax,%rsi
  6e7537:	48 89 d7             	mov    %rdx,%rdi
  6e753a:	e8 c3 43 d7 ff       	call   45b902 <KMutex::~KMutex()@@Base+0x1f6>

# servercount-worldset-index-selection; nearest-symbol label is not function identity

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006e75dc <KSubWorldSet::~KSubWorldSet()@@Base+0x8c6>:
  6e75dc:	48 8d 45 90          	lea    -0x70(%rbp),%rax
  6e75e0:	48 89 c7             	mov    %rax,%rdi
  6e75e3:	e8 62 43 d7 ff       	call   45b94a <KMutex::~KMutex()@@Base+0x23e>
  6e75e8:	48 8b 10             	mov    (%rax),%rdx
  6e75eb:	48 83 c2 50          	add    $0x50,%rdx
  6e75ef:	48 8b 1a             	mov    (%rdx),%rbx
  6e75f2:	48 8b 95 48 fd ff ff 	mov    -0x2b8(%rbp),%rdx
  6e75f9:	48 81 c2 c8 2c 00 00 	add    $0x2cc8,%rdx
  6e7600:	49 89 d0             	mov    %rdx,%r8
  6e7603:	b9 01 00 00 00       	mov    $0x1,%ecx
  6e7608:	48 8d 15 4d a1 ce 00 	lea    0xcea14d(%rip),%rdx        # 13d175c <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xfafc>
  6e760f:	48 8d 35 52 a1 ce 00 	lea    0xcea152(%rip),%rsi        # 13d1768 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xfb08>
  6e7616:	48 89 c7             	mov    %rax,%rdi
  6e7619:	ff d3                	call   *%rbx
  6e761b:	48 8b 85 48 fd ff ff 	mov    -0x2b8(%rbp),%rax
  6e7622:	48 05 cc 2c 00 00    	add    $0x2ccc,%rax
  6e7628:	ba 40 00 00 00       	mov    $0x40,%edx
  6e762d:	be 00 00 00 00       	mov    $0x0,%esi
  6e7632:	48 89 c7             	mov    %rax,%rdi
  6e7635:	e8 2e 3c d6 ff       	call   44b268 <memset@plt>
  6e763a:	48 8d 45 90          	lea    -0x70(%rbp),%rax
  6e763e:	48 89 c7             	mov    %rax,%rdi
  6e7641:	e8 04 43 d7 ff       	call   45b94a <KMutex::~KMutex()@@Base+0x23e>
  6e7646:	48 8b 10             	mov    (%rax),%rdx
  6e7649:	48 83 c2 78          	add    $0x78,%rdx
  6e764d:	48 8b 1a             	mov    (%rdx),%rbx
  6e7650:	48 8b 95 48 fd ff ff 	mov    -0x2b8(%rbp),%rdx
  6e7657:	48 81 c2 cc 2c 00 00 	add    $0x2ccc,%rdx
  6e765e:	41 b8 10 00 00 00    	mov    $0x10,%r8d
  6e7664:	48 89 d1             	mov    %rdx,%rcx
  6e7667:	48 8d 15 01 a1 ce 00 	lea    0xcea101(%rip),%rdx        # 13d176f <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xfb0f>
  6e766e:	48 8d 35 f3 a0 ce 00 	lea    0xcea0f3(%rip),%rsi        # 13d1768 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xfb08>
  6e7675:	48 89 c7             	mov    %rax,%rdi
  6e7678:	ff d3                	call   *%rbx
  6e767a:	48 8b 85 48 fd ff ff 	mov    -0x2b8(%rbp),%rax
  6e7681:	8b 80 cc 2c 00 00    	mov    0x2ccc(%rax),%eax
  6e7687:	85 c0                	test   %eax,%eax
  6e7689:	7f 11                	jg     6e769c <KSubWorldSet::~KSubWorldSet()@@Base+0x986>
  6e768b:	48 8b 85 48 fd ff ff 	mov    -0x2b8(%rbp),%rax
  6e7692:	c7 80 cc 2c 00 00 01 	movl   $0x1,0x2ccc(%rax)
  6e7699:	00 00 00 
  6e769c:	48 8b 85 48 fd ff ff 	mov    -0x2b8(%rbp),%rax
  6e76a3:	8b 80 c8 2c 00 00    	mov    0x2cc8(%rax),%eax
  6e76a9:	85 c0                	test   %eax,%eax
  6e76ab:	7e 12                	jle    6e76bf <KSubWorldSet::~KSubWorldSet()@@Base+0x9a9>
  6e76ad:	48 8b 85 48 fd ff ff 	mov    -0x2b8(%rbp),%rax
  6e76b4:	8b 80 c8 2c 00 00    	mov    0x2cc8(%rax),%eax
  6e76ba:	83 f8 10             	cmp    $0x10,%eax
  6e76bd:	7e 0a                	jle    6e76c9 <KSubWorldSet::~KSubWorldSet()@@Base+0x9b3>
  6e76bf:	bb 00 00 00 00       	mov    $0x0,%ebx
  6e76c4:	e9 4a 05 00 00       	jmp    6e7c13 <KSubWorldSet::~KSubWorldSet()@@Base+0xefd>
  6e76c9:	48 8b 85 48 fd ff ff 	mov    -0x2b8(%rbp),%rax
  6e76d0:	8b 90 c8 2c 00 00    	mov    0x2cc8(%rax),%edx
  6e76d6:	48 8d 85 60 fe ff ff 	lea    -0x1a0(%rbp),%rax
  6e76dd:	48 8d 35 97 a0 ce 00 	lea    0xcea097(%rip),%rsi        # 13d177b <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xfb1b>
  6e76e4:	48 89 c7             	mov    %rax,%rdi
  6e76e7:	b8 00 00 00 00       	mov    $0x0,%eax
  6e76ec:	e8 c7 48 d6 ff       	call   44bfb8 <sprintf@plt>
  6e76f1:	48 8d 85 60 fe ff ff 	lea    -0x1a0(%rbp),%rax
  6e76f8:	ba 00 00 00 00       	mov    $0x0,%edx
  6e76fd:	be 00 00 00 00       	mov    $0x0,%esi
  6e7702:	48 89 c7             	mov    %rax,%rdi
  6e7705:	e8 1e f4 86 00       	call   f56b28 <KStateChessConfig::~KStateChessConfig()@@Base+0x2c62>
  6e770a:	48 89 c2             	mov    %rax,%rdx
  6e770d:	48 8d 45 90          	lea    -0x70(%rbp),%rax
  6e7711:	48 89 d6             	mov    %rdx,%rsi
  6e7714:	48 89 c7             	mov    %rax,%rdi
  6e7717:	e8 e6 41 d7 ff       	call   45b902 <KMutex::~KMutex()@@Base+0x1f6>
  6e771c:	48 8d 45 90          	lea    -0x70(%rbp),%rax
  6e7720:	48 89 c7             	mov    %rax,%rdi
  6e7723:	e8 0a 42 d7 ff       	call   45b932 <KMutex::~KMutex()@@Base+0x226>
  6e7728:	83 f0 01             	xor    $0x1,%eax
  6e772b:	84 c0                	test   %al,%al
  6e772d:	74 2a                	je     6e7759 <KSubWorldSet::~KSubWorldSet()@@Base+0xa43>
  6e772f:	48 8d 85 60 fe ff ff 	lea    -0x1a0(%rbp),%rax
  6e7736:	48 89 c2             	mov    %rax,%rdx
  6e7739:	48 8d 35 51 a0 ce 00 	lea    0xcea051(%rip),%rsi        # 13d1791 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xfb31>
  6e7740:	bf 04 00 00 01       	mov    $0x1000004,%edi
  6e7745:	b8 00 00 00 00       	mov    $0x0,%eax
  6e774a:	e8 4d 8b 87 00       	call   f6029c <KLogFile::~KLogFile()@@Base+0x10fc>
  6e774f:	bb 00 00 00 00       	mov    $0x0,%ebx
  6e7754:	e9 ba 04 00 00       	jmp    6e7c13 <KSubWorldSet::~KSubWorldSet()@@Base+0xefd>
  6e7759:	48 8b 85 48 fd ff ff 	mov    -0x2b8(%rbp),%rax
  6e7760:	48 05 50 2d 00 00    	add    $0x2d50,%rax
  6e7766:	ba 02 00 00 00       	mov    $0x2,%edx
  6e776b:	be 00 00 00 00       	mov    $0x0,%esi
  6e7770:	48 89 c7             	mov    %rax,%rdi
  6e7773:	e8 f0 3a d6 ff       	call   44b268 <memset@plt>
  6e7778:	c7 45 d8 06 00 00 00 	movl   $0x6,-0x28(%rbp)
  6e777f:	48 8d 85 60 fe ff ff 	lea    -0x1a0(%rbp),%rax
  6e7786:	ba 01 00 00 00       	mov    $0x1,%edx
  6e778b:	48 8d 35 11 9f ce 00 	lea    0xce9f11(%rip),%rsi        # 13d16a3 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xfa43>
  6e7792:	48 89 c7             	mov    %rax,%rdi
  6e7795:	e8 2e 48 d6 ff       	call   44bfc8 <memcpy@plt>
  6e779a:	e9 d8 03 00 00       	jmp    6e7b77 <KSubWorldSet::~KSubWorldSet()@@Base+0xe61>
  6e779f:	c7 45 d4 00 00 00 00 	movl   $0x0,-0x2c(%rbp)
  6e77a6:	eb 14                	jmp    6e77bc <KSubWorldSet::~KSubWorldSet()@@Base+0xaa6>
  6e77a8:	8b 45 d4             	mov    -0x2c(%rbp),%eax
  6e77ab:	48 98                	cltq
  6e77ad:	c7 84 85 e0 fe ff ff 	movl   $0xffffffff,-0x120(%rbp,%rax,4)
  6e77b4:	ff ff ff ff 
  6e77b8:	83 45 d4 01          	addl   $0x1,-0x2c(%rbp)
  6e77bc:	83 7d d4 0f          	cmpl   $0xf,-0x2c(%rbp)
  6e77c0:	0f 9e c0             	setle  %al
  6e77c3:	84 c0                	test   %al,%al
  6e77c5:	75 e1                	jne    6e77a8 <KSubWorldSet::~KSubWorldSet()@@Base+0xa92>
  6e77c7:	48 8d 45 90          	lea    -0x70(%rbp),%rax
  6e77cb:	48 89 c7             	mov    %rax,%rdi
  6e77ce:	e8 77 41 d7 ff       	call   45b94a <KMutex::~KMutex()@@Base+0x23e>
  6e77d3:	48 8b 10             	mov    (%rax),%rdx
  6e77d6:	48 83 c2 78          	add    $0x78,%rdx
  6e77da:	48 8b 1a             	mov    (%rdx),%rbx
  6e77dd:	48 8b 95 48 fd ff ff 	mov    -0x2b8(%rbp),%rdx
  6e77e4:	8b b2 c8 2c 00 00    	mov    0x2cc8(%rdx),%esi
  6e77ea:	48 8d 8d e0 fe ff ff 	lea    -0x120(%rbp),%rcx
  6e77f1:	48 8d 95 40 ff ff ff 	lea    -0xc0(%rbp),%rdx
  6e77f8:	41 89 f0             	mov    %esi,%r8d
  6e77fb:	48 8d 35 a2 9f ce 00 	lea    0xce9fa2(%rip),%rsi        # 13d17a4 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xfb44>
  6e7802:	48 89 c7             	mov    %rax,%rdi
  6e7805:	ff d3                	call   *%rbx
  6e7807:	89 45 e4             	mov    %eax,-0x1c(%rbp)
  6e780a:	c7 45 d4 00 00 00 00 	movl   $0x0,-0x2c(%rbp)
  6e7811:	e9 37 03 00 00       	jmp    6e7b4d <KSubWorldSet::~KSubWorldSet()@@Base+0xe37>
  6e7816:	c7 45 e0 00 00 00 00 	movl   $0x0,-0x20(%rbp)
  6e781d:	eb 2c                	jmp    6e784b <KSubWorldSet::~KSubWorldSet()@@Base+0xb35>
  6e781f:	8b 45 d4             	mov    -0x2c(%rbp),%eax
  6e7822:	48 98                	cltq
  6e7824:	8b 94 85 e0 fe ff ff 	mov    -0x120(%rbp,%rax,4),%edx
  6e782b:	8b 4d e0             	mov    -0x20(%rbp),%ecx
  6e782e:	48 8b 85 48 fd ff ff 	mov    -0x2b8(%rbp),%rax
  6e7835:	48 63 c9             	movslq %ecx,%rcx
  6e7838:	48 81 c1 30 0b 00 00 	add    $0xb30,%rcx
  6e783f:	8b 44 88 0c          	mov    0xc(%rax,%rcx,4),%eax
  6e7843:	39 c2                	cmp    %eax,%edx
  6e7845:	74 11                	je     6e7858 <KSubWorldSet::~KSubWorldSet()@@Base+0xb42>
  6e7847:	83 45 e0 01          	addl   $0x1,-0x20(%rbp)
  6e784b:	83 7d e0 0f          	cmpl   $0xf,-0x20(%rbp)
  6e784f:	0f 9e c0             	setle  %al
  6e7852:	84 c0                	test   %al,%al
  6e7854:	75 c9                	jne    6e781f <KSubWorldSet::~KSubWorldSet()@@Base+0xb09>
  6e7856:	eb 01                	jmp    6e7859 <KSubWorldSet::~KSubWorldSet()@@Base+0xb43>
  6e7858:	90                   	nop
  6e7859:	83 7d e0 0f          	cmpl   $0xf,-0x20(%rbp)
  6e785d:	0f 8f e5 02 00 00    	jg     6e7b48 <KSubWorldSet::~KSubWorldSet()@@Base+0xe32>
  6e7863:	48 8d 85 40 ff ff ff 	lea    -0xc0(%rbp),%rax
  6e786a:	48 8d 35 3d 9f ce 00 	lea    0xce9f3d(%rip),%rsi        # 13d17ae <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xfb4e>
  6e7871:	48 89 c7             	mov    %rax,%rdi
  6e7874:	e8 6f 3c d6 ff       	call   44b4e8 <strstr@plt>
  6e7879:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  6e787d:	48 8d 85 40 ff ff ff 	lea    -0xc0(%rbp),%rax
  6e7884:	48 39 45 e8          	cmp    %rax,-0x18(%rbp)
  6e7888:	74 2a                	je     6e78b4 <KSubWorldSet::~KSubWorldSet()@@Base+0xb9e>
  6e788a:	48 8b 85 48 fd ff ff 	mov    -0x2b8(%rbp),%rax
  6e7891:	8b 80 c8 2c 00 00    	mov    0x2cc8(%rax),%eax
  6e7897:	89 c2                	mov    %eax,%edx
  6e7899:	48 8d 35 18 9f ce 00 	lea    0xce9f18(%rip),%rsi        # 13d17b8 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xfb58>
  6e78a0:	bf 04 00 00 01       	mov    $0x1000004,%edi
  6e78a5:	b8 00 00 00 00       	mov    $0x0,%eax
  6e78aa:	e8 ed 89 87 00       	call   f6029c <KLogFile::~KLogFile()@@Base+0x10fc>
  6e78af:	e9 95 02 00 00       	jmp    6e7b49 <KSubWorldSet::~KSubWorldSet()@@Base+0xe33>
  6e78b4:	8b 45 d8             	mov    -0x28(%rbp),%eax
  6e78b7:	48 63 d0             	movslq %eax,%rdx
  6e78ba:	48 8d 85 40 ff ff ff 	lea    -0xc0(%rbp),%rax
  6e78c1:	48 01 d0             	add    %rdx,%rax
  6e78c4:	48 89 c7             	mov    %rax,%rdi
  6e78c7:	e8 cc 39 d6 ff       	call   44b298 <atoi@plt>
  6e78cc:	89 85 6c ff ff ff    	mov    %eax,-0x94(%rbp)
  6e78d2:	8b 95 6c ff ff ff    	mov    -0x94(%rbp),%edx
  6e78d8:	48 8d 85 20 ff ff ff 	lea    -0xe0(%rbp),%rax
  6e78df:	48 8d 35 fd 9e ce 00 	lea    0xce9efd(%rip),%rsi        # 13d17e3 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xfb83>
  6e78e6:	48 89 c7             	mov    %rax,%rdi
  6e78e9:	b8 00 00 00 00       	mov    $0x0,%eax
  6e78ee:	e8 c5 46 d6 ff       	call   44bfb8 <sprintf@plt>
  6e78f3:	48 8b 85 48 fd ff ff 	mov    -0x2b8(%rbp),%rax
  6e78fa:	48 83 c0 10          	add    $0x10,%rax
  6e78fe:	48 89 c7             	mov    %rax,%rdi
  6e7901:	e8 44 40 d7 ff       	call   45b94a <KMutex::~KMutex()@@Base+0x23e>
  6e7906:	48 8b 10             	mov    (%rax),%rdx
  6e7909:	48 83 c2 48          	add    $0x48,%rdx
  6e790d:	48 8b 1a             	mov    (%rdx),%rbx
  6e7910:	48 8d 8d 50 fd ff ff 	lea    -0x2b0(%rbp),%rcx
  6e7917:	48 8d 95 20 ff ff ff 	lea    -0xe0(%rbp),%rdx
  6e791e:	41 b9 03 01 00 00    	mov    $0x103,%r9d
  6e7924:	49 89 c8             	mov    %rcx,%r8
  6e7927:	48 8d 0d 75 9d ce 00 	lea    0xce9d75(%rip),%rcx        # 13d16a3 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xfa43>
  6e792e:	48 8d 35 6f 9d ce 00 	lea    0xce9d6f(%rip),%rsi        # 13d16a4 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xfa44>
  6e7935:	48 89 c7             	mov    %rax,%rdi
  6e7938:	ff d3                	call   *%rbx
  6e793a:	c6 85 53 fe ff ff 00 	movb   $0x0,-0x1ad(%rbp)

# map-name-and-wor-path; nearest-symbol label is not function identity

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006da5ee <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x102e4>:
  6da5ee:	8b 95 7c fd ff ff    	mov    -0x284(%rbp),%edx
  6da5f4:	48 8d 85 a0 fe ff ff 	lea    -0x160(%rbp),%rax
  6da5fb:	48 8d 35 69 54 cf 00 	lea    0xcf5469(%rip),%rsi        # 13cfa6b <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xde0b>
  6da602:	48 89 c7             	mov    %rax,%rdi
  6da605:	b8 00 00 00 00       	mov    $0x0,%eax
  6da60a:	e8 a9 19 d7 ff       	call   44bfb8 <sprintf@plt>
  6da60f:	48 8b 85 80 fd ff ff 	mov    -0x280(%rbp),%rax
  6da616:	48 8b 00             	mov    (%rax),%rax
  6da619:	48 83 c0 48          	add    $0x48,%rax
  6da61d:	48 8b 00             	mov    (%rax),%rax
  6da620:	48 8d 8d 40 ff ff ff 	lea    -0xc0(%rbp),%rcx
  6da627:	48 8d 95 a0 fe ff ff 	lea    -0x160(%rbp),%rdx
  6da62e:	48 8b 9d 80 fd ff ff 	mov    -0x280(%rbp),%rbx
  6da635:	41 b9 50 00 00 00    	mov    $0x50,%r9d
  6da63b:	49 89 c8             	mov    %rcx,%r8
  6da63e:	48 8d 0d eb 53 cf 00 	lea    0xcf53eb(%rip),%rcx        # 13cfa30 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xddd0>
  6da645:	48 8d 35 22 54 cf 00 	lea    0xcf5422(%rip),%rsi        # 13cfa6e <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xde0e>
  6da64c:	48 89 df             	mov    %rbx,%rdi
  6da64f:	ff d0                	call   *%rax
  6da651:	48 8d 85 a0 fe ff ff 	lea    -0x160(%rbp),%rax
  6da658:	48 8d 35 14 54 cf 00 	lea    0xcf5414(%rip),%rsi        # 13cfa73 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xde13>
  6da65f:	48 89 c7             	mov    %rax,%rdi
  6da662:	e8 a1 12 d7 ff       	call   44b908 <strcat@plt>
  6da667:	48 8b 85 80 fd ff ff 	mov    -0x280(%rbp),%rax
  6da66e:	48 8b 00             	mov    (%rax),%rax
  6da671:	48 83 c0 50          	add    $0x50,%rax
  6da675:	48 8b 00             	mov    (%rax),%rax
  6da678:	48 8b 95 88 fd ff ff 	mov    -0x278(%rbp),%rdx
  6da67f:	48 8d 8a d0 0a 00 00 	lea    0xad0(%rdx),%rcx
  6da686:	48 8d 95 a0 fe ff ff 	lea    -0x160(%rbp),%rdx
  6da68d:	48 8b 9d 80 fd ff ff 	mov    -0x280(%rbp),%rbx
  6da694:	49 89 c8             	mov    %rcx,%r8
  6da697:	b9 00 00 00 00       	mov    $0x0,%ecx
  6da69c:	48 8d 35 cb 53 cf 00 	lea    0xcf53cb(%rip),%rsi        # 13cfa6e <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xde0e>
  6da6a3:	48 89 df             	mov    %rbx,%rdi
  6da6a6:	ff d0                	call   *%rax
  6da6a8:	48 8d 95 40 ff ff ff 	lea    -0xc0(%rbp),%rdx
  6da6af:	48 8d 85 f0 fe ff ff 	lea    -0x110(%rbp),%rax
  6da6b6:	48 8d 35 bc 53 cf 00 	lea    0xcf53bc(%rip),%rsi        # 13cfa79 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xde19>
  6da6bd:	48 89 c7             	mov    %rax,%rdi
  6da6c0:	b8 00 00 00 00       	mov    $0x0,%eax
  6da6c5:	e8 ee 18 d7 ff       	call   44bfb8 <sprintf@plt>
  6da6ca:	48 8d 85 f0 fe ff ff 	lea    -0x110(%rbp),%rax
  6da6d1:	ba 00 00 00 00       	mov    $0x0,%edx
  6da6d6:	be 00 00 00 00       	mov    $0x0,%esi
  6da6db:	48 89 c7             	mov    %rax,%rdi
  6da6de:	e8 45 c4 87 00       	call   f56b28 <KStateChessConfig::~KStateChessConfig()@@Base+0x2c62>

# inclusive-rectangle; nearest-symbol label is not function identity

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006da825 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x1051b>:
  6da825:	48 8b 45 b0          	mov    -0x50(%rbp),%rax
  6da829:	48 8b 00             	mov    (%rax),%rax
  6da82c:	48 83 e8 80          	sub    $0xffffffffffffff80,%rax
  6da830:	48 8b 00             	mov    (%rax),%rax
  6da833:	48 8d 55 90          	lea    -0x70(%rbp),%rdx
  6da837:	48 8b 5d b0          	mov    -0x50(%rbp),%rbx
  6da83b:	41 b8 04 00 00 00    	mov    $0x4,%r8d
  6da841:	48 89 d1             	mov    %rdx,%rcx
  6da844:	48 8d 15 6d 52 cf 00 	lea    0xcf526d(%rip),%rdx        # 13cfab8 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xde58>
  6da84b:	48 8d 35 61 52 cf 00 	lea    0xcf5261(%rip),%rsi        # 13cfab3 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xde53>
  6da852:	48 89 df             	mov    %rbx,%rdi
  6da855:	ff d0                	call   *%rax
  6da857:	8b 55 90             	mov    -0x70(%rbp),%edx
  6da85a:	48 8b 85 88 fd ff ff 	mov    -0x278(%rbp),%rax
  6da861:	89 50 2c             	mov    %edx,0x2c(%rax)
  6da864:	8b 55 94             	mov    -0x6c(%rbp),%edx
  6da867:	48 8b 85 88 fd ff ff 	mov    -0x278(%rbp),%rax
  6da86e:	89 50 30             	mov    %edx,0x30(%rax)
  6da871:	8b 55 98             	mov    -0x68(%rbp),%edx
  6da874:	8b 45 90             	mov    -0x70(%rbp),%eax
  6da877:	89 d1                	mov    %edx,%ecx
  6da879:	29 c1                	sub    %eax,%ecx
  6da87b:	89 c8                	mov    %ecx,%eax
  6da87d:	8d 50 01             	lea    0x1(%rax),%edx
  6da880:	48 8b 85 88 fd ff ff 	mov    -0x278(%rbp),%rax
  6da887:	89 50 20             	mov    %edx,0x20(%rax)
  6da88a:	8b 55 9c             	mov    -0x64(%rbp),%edx
  6da88d:	8b 45 94             	mov    -0x6c(%rbp),%eax
  6da890:	89 d1                	mov    %edx,%ecx
  6da892:	29 c1                	sub    %eax,%ecx
  6da894:	89 c8                	mov    %ecx,%eax
  6da896:	8d 50 01             	lea    0x1(%rax),%edx
  6da899:	48 8b 85 88 fd ff ff 	mov    -0x278(%rbp),%rax
  6da8a0:	89 50 24             	mov    %edx,0x24(%rax)
  6da8a3:	48 8b 85 88 fd ff ff 	mov    -0x278(%rbp),%rax
  6da8aa:	8b 50 20             	mov    0x20(%rax),%edx
  6da8ad:	48 8b 85 88 fd ff ff 	mov    -0x278(%rbp),%rax
  6da8b4:	8b 40 24             	mov    0x24(%rax),%eax
  6da8b7:	0f af d0             	imul   %eax,%edx
  6da8ba:	48 8b 85 88 fd ff ff 	mov    -0x278(%rbp),%rax
  6da8c1:	89 50 28             	mov    %edx,0x28(%rax)
  6da8c4:	48 8b 85 88 fd ff ff 	mov    -0x278(%rbp),%rax
  6da8cb:	8b 40 28             	mov    0x28(%rax),%eax
  6da8ce:	85 c0                	test   %eax,%eax
  6da8d0:	7e 1c                	jle    6da8ee <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x105e4>
  6da8d2:	48 8b 85 88 fd ff ff 	mov    -0x278(%rbp),%rax
  6da8d9:	8b 40 20             	mov    0x20(%rax),%eax
  6da8dc:	85 c0                	test   %eax,%eax
  6da8de:	7e 0e                	jle    6da8ee <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x105e4>
  6da8e0:	48 8b 85 88 fd ff ff 	mov    -0x278(%rbp),%rax
  6da8e7:	8b 40 24             	mov    0x24(%rax),%eax
  6da8ea:	85 c0                	test   %eax,%eax
  6da8ec:	7f 0a                	jg     6da8f8 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x105ee>
  6da8ee:	b8 00 00 00 00       	mov    $0x0,%eax
  6da8f3:	e9 91 04 00 00       	jmp    6dad89 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x10a7f>

# region-enumeration; nearest-symbol label is not function identity

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006dac3f <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x10935>:
  6dac3f:	48 8d 95 40 ff ff ff 	lea    -0xc0(%rbp),%rdx
  6dac46:	48 8d 85 90 fd ff ff 	lea    -0x270(%rbp),%rax
  6dac4d:	48 8d 35 69 4e cf 00 	lea    0xcf4e69(%rip),%rsi        # 13cfabd <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xde5d>
  6dac54:	48 89 c7             	mov    %rax,%rdi
  6dac57:	b8 00 00 00 00       	mov    $0x0,%eax
  6dac5c:	e8 57 13 d7 ff       	call   44bfb8 <sprintf@plt>
  6dac61:	c7 45 bc 00 00 00 00 	movl   $0x0,-0x44(%rbp)
  6dac68:	e9 94 00 00 00       	jmp    6dad01 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x109f7>
  6dac6d:	c7 45 b8 00 00 00 00 	movl   $0x0,-0x48(%rbp)
  6dac74:	eb 6f                	jmp    6dace5 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x109db>
  6dac76:	48 8d 85 90 fd ff ff 	lea    -0x270(%rbp),%rax
  6dac7d:	48 89 c7             	mov    %rax,%rdi
  6dac80:	e8 1e b3 87 00       	call   f55fa3 <KStateChessConfig::~KStateChessConfig()@@Base+0x20dd>
  6dac85:	48 8b 85 88 fd ff ff 	mov    -0x278(%rbp),%rax
  6dac8c:	8b 40 30             	mov    0x30(%rax),%eax
  6dac8f:	89 c1                	mov    %eax,%ecx
  6dac91:	03 4d bc             	add    -0x44(%rbp),%ecx
  6dac94:	48 8b 85 88 fd ff ff 	mov    -0x278(%rbp),%rax
  6dac9b:	8b 40 2c             	mov    0x2c(%rax),%eax
  6dac9e:	89 c2                	mov    %eax,%edx
  6daca0:	03 55 b8             	add    -0x48(%rbp),%edx
  6daca3:	48 8b 85 88 fd ff ff 	mov    -0x278(%rbp),%rax
  6dacaa:	8b 40 08             	mov    0x8(%rax),%eax
  6dacad:	48 8b 9d 88 fd ff ff 	mov    -0x278(%rbp),%rbx
  6dacb4:	48 8b 73 18          	mov    0x18(%rbx),%rsi
  6dacb8:	48 8b 9d 88 fd ff ff 	mov    -0x278(%rbp),%rbx
  6dacbf:	8b 5b 20             	mov    0x20(%rbx),%ebx
  6dacc2:	0f af 5d bc          	imul   -0x44(%rbp),%ebx
  6dacc6:	03 5d b8             	add    -0x48(%rbp),%ebx
  6dacc9:	48 63 db             	movslq %ebx,%rbx
  6daccc:	48 69 db 88 1f 00 00 	imul   $0x1f88,%rbx,%rbx
  6dacd3:	48 8d 1c 1e          	lea    (%rsi,%rbx,1),%rbx
  6dacd7:	89 c6                	mov    %eax,%esi
  6dacd9:	48 89 df             	mov    %rbx,%rdi
  6dacdc:	e8 63 32 ff ff       	call   6cdf44 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x3c3a>
  6dace1:	83 45 b8 01          	addl   $0x1,-0x48(%rbp)
  6dace5:	48 8b 85 88 fd ff ff 	mov    -0x278(%rbp),%rax
  6dacec:	8b 40 20             	mov    0x20(%rax),%eax
  6dacef:	3b 45 b8             	cmp    -0x48(%rbp),%eax
  6dacf2:	0f 9f c0             	setg   %al
  6dacf5:	84 c0                	test   %al,%al
  6dacf7:	0f 85 79 ff ff ff    	jne    6dac76 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x1096c>
  6dacfd:	83 45 bc 01          	addl   $0x1,-0x44(%rbp)
  6dad01:	48 8b 85 88 fd ff ff 	mov    -0x278(%rbp),%rax
  6dad08:	8b 40 24             	mov    0x24(%rax),%eax
  6dad0b:	3b 45 bc             	cmp    -0x44(%rbp),%eax
  6dad0e:	0f 9f c0             	setg   %al
  6dad11:	84 c0                	test   %al,%al
  6dad13:	0f 85 54 ff ff ff    	jne    6dac6d <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x10963>

# region-coordinate-origin; nearest-symbol label is not function identity

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006cde00 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x3af6>:
  6cde00:	55                   	push   %rbp
  6cde01:	48 89 e5             	mov    %rsp,%rbp
  6cde04:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  6cde08:	89 75 f4             	mov    %esi,-0xc(%rbp)
  6cde0b:	89 55 f0             	mov    %edx,-0x10(%rbp)
  6cde0e:	8b 45 f4             	mov    -0xc(%rbp),%eax
  6cde11:	0f b7 d0             	movzwl %ax,%edx
  6cde14:	8b 45 f0             	mov    -0x10(%rbp),%eax
  6cde17:	c1 e0 10             	shl    $0x10,%eax
  6cde1a:	09 d0                	or     %edx,%eax
  6cde1c:	89 c2                	mov    %eax,%edx
  6cde1e:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  6cde22:	89 50 04             	mov    %edx,0x4(%rax)
  6cde25:	8b 45 f4             	mov    -0xc(%rbp),%eax
  6cde28:	89 c2                	mov    %eax,%edx
  6cde2a:	c1 e2 09             	shl    $0x9,%edx
  6cde2d:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  6cde31:	89 90 68 01 00 00    	mov    %edx,0x168(%rax)
  6cde37:	8b 45 f0             	mov    -0x10(%rbp),%eax
  6cde3a:	89 c2                	mov    %eax,%edx
  6cde3c:	c1 e2 0a             	shl    $0xa,%edx
  6cde3f:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  6cde43:	89 90 6c 01 00 00    	mov    %edx,0x16c(%rax)

# region-file-directory-and-absent-branch; nearest-symbol label is not function identity

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006cdf77 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x3c6d>:
  6cdf77:	48 8d 85 00 ff ff ff 	lea    -0x100(%rbp),%rax
  6cdf7e:	48 89 c7             	mov    %rax,%rdi
  6cdf81:	e8 38 81 88 00       	call   f560be <KStateChessConfig::~KStateChessConfig()@@Base+0x21f8>
  6cdf86:	8b 8d ec fe ff ff    	mov    -0x114(%rbp),%ecx
  6cdf8c:	48 8d 95 00 ff ff ff 	lea    -0x100(%rbp),%rdx
  6cdf93:	48 8d 85 50 ff ff ff 	lea    -0xb0(%rbp),%rax
  6cdf9a:	48 8d 35 a6 01 d0 00 	lea    0xd001a6(%rip),%rsi        # 13ce147 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xc4e7>
  6cdfa1:	48 89 c7             	mov    %rax,%rdi
  6cdfa4:	b8 00 00 00 00       	mov    $0x0,%eax
  6cdfa9:	e8 0a e0 d7 ff       	call   44bfb8 <sprintf@plt>
  6cdfae:	8b 8d f0 fe ff ff    	mov    -0x110(%rbp),%ecx
  6cdfb4:	48 8d 95 50 ff ff ff 	lea    -0xb0(%rbp),%rdx
  6cdfbb:	48 8d 85 00 ff ff ff 	lea    -0x100(%rbp),%rax
  6cdfc2:	4c 8d 05 88 01 d0 00 	lea    0xd00188(%rip),%r8        # 13ce151 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xc4f1>
  6cdfc9:	48 8d 35 8e 01 d0 00 	lea    0xd0018e(%rip),%rsi        # 13ce15e <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xc4fe>
  6cdfd0:	48 89 c7             	mov    %rax,%rdi
  6cdfd3:	b8 00 00 00 00       	mov    $0x0,%eax
  6cdfd8:	e8 db df d7 ff       	call   44bfb8 <sprintf@plt>
  6cdfdd:	48 8d 85 00 ff ff ff 	lea    -0x100(%rbp),%rax
  6cdfe4:	ba 00 00 00 00       	mov    $0x0,%edx
  6cdfe9:	be 00 00 00 00       	mov    $0x0,%esi
  6cdfee:	48 89 c7             	mov    %rax,%rdi
  6cdff1:	e8 91 7a 88 00       	call   f55a87 <KStateChessConfig::~KStateChessConfig()@@Base+0x1bc1>
  6cdff6:	48 89 c2             	mov    %rax,%rdx
  6cdff9:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6cdffd:	48 89 d6             	mov    %rdx,%rsi
  6ce000:	48 89 c7             	mov    %rax,%rdi
  6ce003:	e8 c6 a6 00 00       	call   6d86ce <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xe3c4>
  6ce008:	48 85 c0             	test   %rax,%rax
  6ce00b:	0f 95 c0             	setne  %al
  6ce00e:	84 c0                	test   %al,%al
  6ce010:	0f 84 61 02 00 00    	je     6ce277 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x3f6d>
  6ce016:	c7 45 dc 00 00 00 00 	movl   $0x0,-0x24(%rbp)
  6ce01d:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6ce021:	48 89 c7             	mov    %rax,%rdi
  6ce024:	e8 d5 a6 00 00       	call   6d86fe <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xe3f4>
  6ce029:	48 8b 10             	mov    (%rax),%rdx
  6ce02c:	48 83 c2 28          	add    $0x28,%rdx
  6ce030:	48 8b 12             	mov    (%rdx),%rdx
  6ce033:	48 89 c7             	mov    %rax,%rdi
  6ce036:	ff d2                	call   *%rdx
  6ce038:	83 f8 33             	cmp    $0x33,%eax
  6ce03b:	0f 96 c0             	setbe  %al
  6ce03e:	84 c0                	test   %al,%al
  6ce040:	74 24                	je     6ce066 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x3d5c>
  6ce042:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  6ce049:	48 05 70 01 00 00    	add    $0x170,%rax
  6ce04f:	ba 00 08 00 00       	mov    $0x800,%edx
  6ce054:	be 00 00 00 00       	mov    $0x0,%esi
  6ce059:	48 89 c7             	mov    %rax,%rdi
  6ce05c:	e8 07 d2 d7 ff       	call   44b268 <memset@plt>
  6ce061:	e9 03 02 00 00       	jmp    6ce269 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x3f5f>
  6ce066:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6ce06a:	48 89 c7             	mov    %rax,%rdi
  6ce06d:	e8 8c a6 00 00       	call   6d86fe <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xe3f4>
  6ce072:	48 8b 10             	mov    (%rax),%rdx
  6ce075:	48 8b 0a             	mov    (%rdx),%rcx
  6ce078:	48 8d 5d dc          	lea    -0x24(%rbp),%rbx
  6ce07c:	ba 04 00 00 00       	mov    $0x4,%edx
  6ce081:	48 89 de             	mov    %rbx,%rsi
  6ce084:	48 89 c7             	mov    %rax,%rdi
  6ce087:	ff d1                	call   *%rcx
  6ce089:	8b 45 dc             	mov    -0x24(%rbp),%eax
  6ce08c:	83 f8 06             	cmp    $0x6,%eax
  6ce08f:	76 55                	jbe    6ce0e6 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x3ddc>
  6ce091:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6ce095:	48 89 c7             	mov    %rax,%rdi
  6ce098:	e8 61 a6 00 00       	call   6d86fe <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xe3f4>
  6ce09d:	48 8b 10             	mov    (%rax),%rdx
  6ce0a0:	48 8b 0a             	mov    (%rdx),%rcx
  6ce0a3:	48 8d 5d a0          	lea    -0x60(%rbp),%rbx
  6ce0a7:	ba 30 00 00 00       	mov    $0x30,%edx
  6ce0ac:	48 89 de             	mov    %rbx,%rsi
  6ce0af:	48 89 c7             	mov    %rax,%rdi
  6ce0b2:	ff d1                	call   *%rcx
  6ce0b4:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6ce0b8:	48 89 c7             	mov    %rax,%rdi
  6ce0bb:	e8 3e a6 00 00       	call   6d86fe <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xe3f4>
  6ce0c0:	48 8b 10             	mov    (%rax),%rdx
  6ce0c3:	48 83 c2 18          	add    $0x18,%rdx
  6ce0c7:	48 8b 0a             	mov    (%rdx),%rcx
  6ce0ca:	8b 55 dc             	mov    -0x24(%rbp),%edx
  6ce0cd:	81 c2 fa ff ff 1f    	add    $0x1ffffffa,%edx
  6ce0d3:	c1 e2 03             	shl    $0x3,%edx
  6ce0d6:	89 d3                	mov    %edx,%ebx
  6ce0d8:	ba 01 00 00 00       	mov    $0x1,%edx
  6ce0dd:	89 de                	mov    %ebx,%esi
  6ce0df:	48 89 c7             	mov    %rax,%rdi
  6ce0e2:	ff d1                	call   *%rcx
  6ce0e4:	eb 23                	jmp    6ce109 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x3dff>
  6ce0e6:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6ce0ea:	48 89 c7             	mov    %rax,%rdi
  6ce0ed:	e8 0c a6 00 00       	call   6d86fe <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xe3f4>
  6ce0f2:	48 8b 10             	mov    (%rax),%rdx
  6ce0f5:	48 8b 0a             	mov    (%rdx),%rcx
  6ce0f8:	48 8d 5d a0          	lea    -0x60(%rbp),%rbx
  6ce0fc:	ba 30 00 00 00       	mov    $0x30,%edx
  6ce101:	48 89 de             	mov    %rbx,%rsi
  6ce104:	48 89 c7             	mov    %rax,%rdi
  6ce107:	ff d1                	call   *%rcx
  6ce109:	8b 45 dc             	mov    -0x24(%rbp),%eax
  6ce10c:	89 c0                	mov    %eax,%eax
  6ce10e:	48 01 c0             	add    %rax,%rax
  6ce111:	48 83 c0 01          	add    $0x1,%rax
  6ce115:	c1 e0 02             	shl    $0x2,%eax
  6ce118:	89 45 ec             	mov    %eax,-0x14(%rbp)
  6ce11b:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6ce11f:	48 89 c7             	mov    %rax,%rdi
  6ce122:	e8 d7 a5 00 00       	call   6d86fe <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xe3f4>
  6ce127:	48 8b 10             	mov    (%rax),%rdx
  6ce12a:	48 83 c2 18          	add    $0x18,%rdx
  6ce12e:	48 8b 0a             	mov    (%rdx),%rcx
  6ce131:	8b 55 a0             	mov    -0x60(%rbp),%edx
  6ce134:	03 55 ec             	add    -0x14(%rbp),%edx
  6ce137:	89 d3                	mov    %edx,%ebx
  6ce139:	ba 00 00 00 00       	mov    $0x0,%edx
  6ce13e:	89 de                	mov    %ebx,%esi
  6ce140:	48 89 c7             	mov    %rax,%rdi
  6ce143:	ff d1                	call   *%rcx
  6ce145:	8b 5d a4             	mov    -0x5c(%rbp),%ebx
  6ce148:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6ce14c:	48 89 c7             	mov    %rax,%rdi
  6ce14f:	e8 bc a5 00 00       	call   6d8710 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xe406>
  6ce154:	48 89 c1             	mov    %rax,%rcx
  6ce157:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  6ce15e:	89 da                	mov    %ebx,%edx
  6ce160:	48 89 ce             	mov    %rcx,%rsi
  6ce163:	48 89 c7             	mov    %rax,%rdi
  6ce166:	e8 7d 01 00 00       	call   6ce2e8 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x3fde>
  6ce16b:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6ce16f:	48 89 c7             	mov    %rax,%rdi
  6ce172:	e8 87 a5 00 00       	call   6d86fe <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xe3f4>
  6ce177:	48 8b 10             	mov    (%rax),%rdx
  6ce17a:	48 83 c2 18          	add    $0x18,%rdx
  6ce17e:	48 8b 0a             	mov    (%rdx),%rcx
  6ce181:	8b 55 a8             	mov    -0x58(%rbp),%edx
  6ce184:	03 55 ec             	add    -0x14(%rbp),%edx
  6ce187:	89 d3                	mov    %edx,%ebx
  6ce189:	ba 00 00 00 00       	mov    $0x0,%edx
  6ce18e:	89 de                	mov    %ebx,%esi
  6ce190:	48 89 c7             	mov    %rax,%rdi
  6ce193:	ff d1                	call   *%rcx
  6ce195:	8b 5d ac             	mov    -0x54(%rbp),%ebx
  6ce198:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6ce19c:	48 89 c7             	mov    %rax,%rdi
  6ce19f:	e8 6c a5 00 00       	call   6d8710 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xe406>
  6ce1a4:	48 89 c1             	mov    %rax,%rcx
  6ce1a7:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  6ce1ae:	89 da                	mov    %ebx,%edx
  6ce1b0:	48 89 ce             	mov    %rcx,%rsi
  6ce1b3:	48 89 c7             	mov    %rax,%rdi
  6ce1b6:	e8 a7 01 00 00       	call   6ce362 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x4058>
  6ce1bb:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6ce1bf:	48 89 c7             	mov    %rax,%rdi
  6ce1c2:	e8 37 a5 00 00       	call   6d86fe <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xe3f4>
  6ce1c7:	48 8b 10             	mov    (%rax),%rdx
  6ce1ca:	48 83 c2 18          	add    $0x18,%rdx
  6ce1ce:	48 8b 0a             	mov    (%rdx),%rcx
  6ce1d1:	8b 55 b0             	mov    -0x50(%rbp),%edx
  6ce1d4:	03 55 ec             	add    -0x14(%rbp),%edx
  6ce1d7:	89 d3                	mov    %edx,%ebx
  6ce1d9:	ba 00 00 00 00       	mov    $0x0,%edx
  6ce1de:	89 de                	mov    %ebx,%esi
  6ce1e0:	48 89 c7             	mov    %rax,%rdi
  6ce1e3:	ff d1                	call   *%rcx
  6ce1e5:	44 8b 65 b4          	mov    -0x4c(%rbp),%r12d
  6ce1e9:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6ce1ed:	48 89 c7             	mov    %rax,%rdi
  6ce1f0:	e8 1b a5 00 00       	call   6d8710 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xe406>
  6ce1f5:	48 89 c2             	mov    %rax,%rdx
  6ce1f8:	8b 9d f4 fe ff ff    	mov    -0x10c(%rbp),%ebx
  6ce1fe:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  6ce205:	44 89 e1             	mov    %r12d,%ecx
  6ce208:	89 de                	mov    %ebx,%esi
  6ce20a:	48 89 c7             	mov    %rax,%rdi
  6ce20d:	e8 98 02 00 00       	call   6ce4aa <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x41a0>
  6ce212:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6ce216:	48 89 c7             	mov    %rax,%rdi
  6ce219:	e8 e0 a4 00 00       	call   6d86fe <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xe3f4>
  6ce21e:	48 8b 10             	mov    (%rax),%rdx
  6ce221:	48 83 c2 18          	add    $0x18,%rdx
  6ce225:	48 8b 0a             	mov    (%rdx),%rcx
  6ce228:	8b 55 b8             	mov    -0x48(%rbp),%edx
  6ce22b:	03 55 ec             	add    -0x14(%rbp),%edx
  6ce22e:	89 d3                	mov    %edx,%ebx
  6ce230:	ba 00 00 00 00       	mov    $0x0,%edx
  6ce235:	89 de                	mov    %ebx,%esi
  6ce237:	48 89 c7             	mov    %rax,%rdi
  6ce23a:	ff d1                	call   *%rcx
  6ce23c:	44 8b 65 bc          	mov    -0x44(%rbp),%r12d
  6ce240:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6ce244:	48 89 c7             	mov    %rax,%rdi
  6ce247:	e8 c4 a4 00 00       	call   6d8710 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xe406>
  6ce24c:	48 89 c2             	mov    %rax,%rdx
  6ce24f:	8b 9d f4 fe ff ff    	mov    -0x10c(%rbp),%ebx
  6ce255:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  6ce25c:	44 89 e1             	mov    %r12d,%ecx
  6ce25f:	89 de                	mov    %ebx,%esi
  6ce261:	48 89 c7             	mov    %rax,%rdi
  6ce264:	e8 07 04 00 00       	call   6ce670 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x4366>
  6ce269:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6ce26d:	48 89 c7             	mov    %rax,%rdi
  6ce270:	e8 ad a4 00 00       	call   6d8722 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xe418>
  6ce275:	eb 32                	jmp    6ce2a9 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x3f9f>
  6ce277:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  6ce27e:	ba 00 00 00 00       	mov    $0x0,%edx
  6ce283:	be 00 00 00 00       	mov    $0x0,%esi
  6ce288:	48 89 c7             	mov    %rax,%rdi
  6ce28b:	e8 58 00 00 00       	call   6ce2e8 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x3fde>
  6ce290:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  6ce297:	ba 00 00 00 00       	mov    $0x0,%edx
  6ce29c:	be 00 00 00 00       	mov    $0x0,%esi
  6ce2a1:	48 89 c7             	mov    %rax,%rdi
  6ce2a4:	e8 b9 00 00 00       	call   6ce362 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x4058>
  6ce2a9:	bb 01 00 00 00       	mov    $0x1,%ebx
  6ce2ae:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6ce2b2:	48 89 c7             	mov    %rax,%rdi
  6ce2b5:	e8 fa a3 00 00       	call   6d86b4 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xe3aa>
  6ce2ba:	89 d8                	mov    %ebx,%eax
  6ce2bc:	48 81 c4 10 01 00 00 	add    $0x110,%rsp
  6ce2c3:	5b                   	pop    %rbx
  6ce2c4:	41 5c                	pop    %r12
  6ce2c6:	c9                   	leave
  6ce2c7:	c3                   	ret

# fixed-npc-records; nearest-symbol label is not function identity

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006ce4aa <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x41a0>:
  6ce4aa:	55                   	push   %rbp
  6ce4ab:	48 89 e5             	mov    %rsp,%rbp
  6ce4ae:	53                   	push   %rbx
  6ce4af:	48 81 ec 18 01 00 00 	sub    $0x118,%rsp
  6ce4b6:	48 89 bd f8 fe ff ff 	mov    %rdi,-0x108(%rbp)
  6ce4bd:	89 b5 f4 fe ff ff    	mov    %esi,-0x10c(%rbp)
  6ce4c3:	48 89 95 e8 fe ff ff 	mov    %rdx,-0x118(%rbp)
  6ce4ca:	89 8d e4 fe ff ff    	mov    %ecx,-0x11c(%rbp)
  6ce4d0:	48 83 bd e8 fe ff ff 	cmpq   $0x0,-0x118(%rbp)
  6ce4d7:	00 
  6ce4d8:	74 09                	je     6ce4e3 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x41d9>
  6ce4da:	83 bd e4 fe ff ff 0b 	cmpl   $0xb,-0x11c(%rbp)
  6ce4e1:	77 0a                	ja     6ce4ed <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x41e3>
  6ce4e3:	b8 00 00 00 00       	mov    $0x0,%eax
  6ce4e8:	e9 79 01 00 00       	jmp    6ce666 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x435c>
  6ce4ed:	48 8b 85 e8 fe ff ff 	mov    -0x118(%rbp),%rax
  6ce4f4:	48 8b 00             	mov    (%rax),%rax
  6ce4f7:	48 8b 00             	mov    (%rax),%rax
  6ce4fa:	48 8d 5d d0          	lea    -0x30(%rbp),%rbx
  6ce4fe:	48 8b 8d e8 fe ff ff 	mov    -0x118(%rbp),%rcx
  6ce505:	ba 0c 00 00 00       	mov    $0xc,%edx
  6ce50a:	48 89 de             	mov    %rbx,%rsi
  6ce50d:	48 89 cf             	mov    %rcx,%rdi
  6ce510:	ff d0                	call   *%rax
  6ce512:	c7 45 ec 00 00 00 00 	movl   $0x0,-0x14(%rbp)
  6ce519:	e9 32 01 00 00       	jmp    6ce650 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x4346>
  6ce51e:	48 8b 85 e8 fe ff ff 	mov    -0x118(%rbp),%rax
  6ce525:	48 8b 00             	mov    (%rax),%rax
  6ce528:	48 8b 00             	mov    (%rax),%rax
  6ce52b:	48 8d 9d 00 ff ff ff 	lea    -0x100(%rbp),%rbx
  6ce532:	48 8b 8d e8 fe ff ff 	mov    -0x118(%rbp),%rcx
  6ce539:	ba 50 00 00 00       	mov    $0x50,%edx
  6ce53e:	48 89 de             	mov    %rbx,%rsi
  6ce541:	48 89 cf             	mov    %rcx,%rdi
  6ce544:	ff d0                	call   *%rax
  6ce546:	0f b7 85 4e ff ff ff 	movzwl -0xb2(%rbp),%eax
  6ce54d:	66 83 f8 7f          	cmp    $0x7f,%ax
  6ce551:	77 74                	ja     6ce5c7 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x42bd>
  6ce553:	48 8b 85 e8 fe ff ff 	mov    -0x118(%rbp),%rax
  6ce55a:	48 8b 00             	mov    (%rax),%rax
  6ce55d:	48 8b 00             	mov    (%rax),%rax
  6ce560:	0f b7 95 4e ff ff ff 	movzwl -0xb2(%rbp),%edx
  6ce567:	0f b7 d2             	movzwl %dx,%edx
  6ce56a:	48 8d 8d 00 ff ff ff 	lea    -0x100(%rbp),%rcx
  6ce571:	48 8d 59 50          	lea    0x50(%rcx),%rbx
  6ce575:	48 8b 8d e8 fe ff ff 	mov    -0x118(%rbp),%rcx
  6ce57c:	48 89 de             	mov    %rbx,%rsi
  6ce57f:	48 89 cf             	mov    %rcx,%rdi
  6ce582:	ff d0                	call   *%rax
  6ce584:	0f b7 85 4e ff ff ff 	movzwl -0xb2(%rbp),%eax
  6ce58b:	0f b7 c0             	movzwl %ax,%eax
  6ce58e:	48 98                	cltq
  6ce590:	c6 84 05 50 ff ff ff 	movb   $0x0,-0xb0(%rbp,%rax,1)
  6ce597:	00 
  6ce598:	48 8d 85 00 ff ff ff 	lea    -0x100(%rbp),%rax
  6ce59f:	48 83 c0 50          	add    $0x50,%rax
  6ce5a3:	48 89 c6             	mov    %rax,%rsi
  6ce5a6:	48 8b 05 f3 ec 7b 01 	mov    0x17becf3(%rip),%rax        # 1e8d2a0 <g_LuaScript@@Base-0x283de0>
  6ce5ad:	48 89 c7             	mov    %rax,%rdi
  6ce5b0:	e8 97 7f 02 00       	call   6f654c <KSortScript::~KSortScript()@@Base+0xc60>
  6ce5b5:	85 c0                	test   %eax,%eax
  6ce5b7:	0f 94 c0             	sete   %al
  6ce5ba:	84 c0                	test   %al,%al
  6ce5bc:	74 10                	je     6ce5ce <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x42c4>
  6ce5be:	c6 85 50 ff ff ff 00 	movb   $0x0,-0xb0(%rbp)
  6ce5c5:	eb 07                	jmp    6ce5ce <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x42c4>
  6ce5c7:	c6 85 50 ff ff ff 00 	movb   $0x0,-0xb0(%rbp)
  6ce5ce:	48 8d 85 00 ff ff ff 	lea    -0x100(%rbp),%rax
  6ce5d5:	48 8d 95 00 ff ff ff 	lea    -0x100(%rbp),%rdx
  6ce5dc:	48 8d 5a 20          	lea    0x20(%rdx),%rbx
  6ce5e0:	41 b8 20 00 00 00    	mov    $0x20,%r8d
  6ce5e6:	b9 20 00 00 00       	mov    $0x20,%ecx
  6ce5eb:	48 89 c2             	mov    %rax,%rdx
  6ce5ee:	48 89 de             	mov    %rbx,%rsi
  6ce5f1:	48 8b 05 d0 fe 7b 01 	mov    0x17bfed0(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ce5f8:	48 8d 78 28          	lea    0x28(%rax),%rdi
  6ce5fc:	e8 55 fc df ff       	call   4ce256 <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0xf1dc>
  6ce601:	48 8d 95 00 ff ff ff 	lea    -0x100(%rbp),%rdx
  6ce608:	8b 85 f4 fe ff ff    	mov    -0x10c(%rbp),%eax
  6ce60e:	41 b8 ff ff ff ff    	mov    $0xffffffff,%r8d
  6ce614:	b9 01 00 00 00       	mov    $0x1,%ecx
  6ce619:	89 c6                	mov    %eax,%esi
  6ce61b:	48 8b 05 a6 fe 7b 01 	mov    0x17bfea6(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ce622:	48 8d 78 28          	lea    0x28(%rax),%rdi
  6ce626:	e8 33 c2 df ff       	call   4ca85e <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0xb7e4>
  6ce62b:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  6ce62f:	48 83 7d e0 00       	cmpq   $0x0,-0x20(%rbp)
  6ce634:	74 16                	je     6ce64c <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x4342>
  6ce636:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  6ce63a:	ba 01 00 00 00       	mov    $0x1,%edx
  6ce63f:	be 00 00 00 80       	mov    $0x80000000,%esi
  6ce644:	48 89 c7             	mov    %rax,%rdi
  6ce647:	e8 4c ad ed ff       	call   5a9398 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x77aca>
  6ce64c:	83 45 ec 01          	addl   $0x1,-0x14(%rbp)
  6ce650:	8b 45 d0             	mov    -0x30(%rbp),%eax
  6ce653:	3b 45 ec             	cmp    -0x14(%rbp),%eax
  6ce656:	0f 9f c0             	setg   %al
  6ce659:	84 c0                	test   %al,%al
  6ce65b:	0f 85 bd fe ff ff    	jne    6ce51e <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0x4214>
  6ce661:	b8 01 00 00 00       	mov    $0x1,%eax
  6ce666:	48 81 c4 18 01 00 00 	add    $0x118,%rsp
  6ce66d:	5b                   	pop    %rbx
  6ce66e:	c9                   	leave
  6ce66f:	c3                   	ret

# fixed-npc-consumer; nearest-symbol label is not function identity

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004ca85e <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0xb7e4>:
  4ca85e:	55                   	push   %rbp
  4ca85f:	48 89 e5             	mov    %rsp,%rbp
  4ca862:	41 55                	push   %r13
  4ca864:	41 54                	push   %r12
  4ca866:	53                   	push   %rbx
  4ca867:	48 83 ec 38          	sub    $0x38,%rsp
  4ca86b:	48 89 7d c8          	mov    %rdi,-0x38(%rbp)
  4ca86f:	89 75 c4             	mov    %esi,-0x3c(%rbp)
  4ca872:	48 89 55 b8          	mov    %rdx,-0x48(%rbp)
  4ca876:	89 4d b4             	mov    %ecx,-0x4c(%rbp)
  4ca879:	44 89 45 b0          	mov    %r8d,-0x50(%rbp)
  4ca87d:	48 c7 45 d0 00 00 00 	movq   $0x0,-0x30(%rbp)
  4ca884:	00 
  4ca885:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  4ca889:	48 89 45 d8          	mov    %rax,-0x28(%rbp)
  4ca88d:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  4ca891:	44 8b 68 44          	mov    0x44(%rax),%r13d
  4ca895:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  4ca899:	44 8b 60 40          	mov    0x40(%rax),%r12d
  4ca89d:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  4ca8a1:	ba 00 00 00 00       	mov    $0x0,%edx
  4ca8a6:	48 89 c6             	mov    %rax,%rsi
  4ca8a9:	48 8b 05 38 21 9c 01 	mov    0x19c2138(%rip),%rax        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4ca8b0:	48 89 c7             	mov    %rax,%rdi
  4ca8b3:	e8 b2 87 fe ff       	call   4b306a <Decrypt@@Base+0x589b>
  4ca8b8:	89 c3                	mov    %eax,%ebx
  4ca8ba:	8b 55 c4             	mov    -0x3c(%rbp),%edx
  4ca8bd:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  4ca8c1:	41 b9 10 00 00 00    	mov    $0x10,%r9d
  4ca8c7:	45 89 e8             	mov    %r13d,%r8d
  4ca8ca:	44 89 e1             	mov    %r12d,%ecx
  4ca8cd:	89 de                	mov    %ebx,%esi
  4ca8cf:	48 89 c7             	mov    %rax,%rdi
  4ca8d2:	e8 6b 09 00 00       	call   4cb242 <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0xc1c8>
  4ca8d7:	48 89 45 d0          	mov    %rax,-0x30(%rbp)
  4ca8db:	48 83 7d d0 00       	cmpq   $0x0,-0x30(%rbp)
  4ca8e0:	75 40                	jne    4ca922 <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0xb8a8>
  4ca8e2:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  4ca8e6:	48 85 c0             	test   %rax,%rax
  4ca8e9:	74 06                	je     4ca8f1 <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0xb877>
  4ca8eb:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  4ca8ef:	eb 07                	jmp    4ca8f8 <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0xb87e>
  4ca8f1:	48 8d 05 07 71 e9 00 	lea    0xe97107(%rip),%rax        # 13619ff <IID_IUnknown@@Base+0x43ff>
  4ca8f8:	48 89 c1             	mov    %rax,%rcx
  4ca8fb:	48 8d 15 de 8b e9 00 	lea    0xe98bde(%rip),%rdx        # 13634e0 <IID_IUnknown@@Base+0x5ee0>
  4ca902:	48 8d 35 fb 70 e9 00 	lea    0xe970fb(%rip),%rsi        # 1361a04 <IID_IUnknown@@Base+0x4404>
  4ca909:	bf 03 00 00 01       	mov    $0x1000003,%edi
  4ca90e:	b8 00 00 00 00       	mov    $0x0,%eax
  4ca913:	e8 84 59 a9 00       	call   f6029c <KLogFile::~KLogFile()@@Base+0x10fc>
  4ca918:	b8 00 00 00 00       	mov    $0x0,%eax
  4ca91d:	e9 c8 00 00 00       	jmp    4ca9ea <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0xb970>
  4ca922:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  4ca926:	8b 50 40             	mov    0x40(%rax),%edx
  4ca929:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  4ca92d:	89 90 98 00 00 00    	mov    %edx,0x98(%rax)
  4ca933:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  4ca937:	8b 50 44             	mov    0x44(%rax),%edx
  4ca93a:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  4ca93e:	89 90 9c 00 00 00    	mov    %edx,0x9c(%rax)
  4ca944:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  4ca948:	8b 55 b0             	mov    -0x50(%rbp),%edx
  4ca94b:	89 90 a0 00 00 00    	mov    %edx,0xa0(%rax)
  4ca951:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  4ca955:	48 8d 50 20          	lea    0x20(%rax),%rdx
  4ca959:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  4ca95d:	48 05 ac 00 00 00    	add    $0xac,%rax
  4ca963:	48 89 d6             	mov    %rdx,%rsi
  4ca966:	48 89 c7             	mov    %rax,%rdi
  4ca969:	e8 7a 0a f8 ff       	call   44b3e8 <strcpy@plt>
  4ca96e:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  4ca972:	48 05 ac 00 00 00    	add    $0xac,%rax
  4ca978:	ba 00 00 00 00       	mov    $0x0,%edx
  4ca97d:	48 89 c6             	mov    %rax,%rsi
  4ca980:	48 8b 05 61 20 9c 01 	mov    0x19c2061(%rip),%rax        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4ca987:	48 89 c7             	mov    %rax,%rdi
  4ca98a:	e8 db 86 fe ff       	call   4b306a <Decrypt@@Base+0x589b>
  4ca98f:	48 8b 55 d0          	mov    -0x30(%rbp),%rdx
  4ca993:	89 82 cc 00 00 00    	mov    %eax,0xcc(%rdx)
  4ca999:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  4ca99d:	48 05 58 10 00 00    	add    $0x1058,%rax
  4ca9a3:	48 89 c7             	mov    %rax,%rdi
  4ca9a6:	e8 c1 5e 12 00       	call   5f086c <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xbef9e>
  4ca9ab:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  4ca9af:	48 8d 48 50          	lea    0x50(%rax),%rcx
  4ca9b3:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  4ca9b7:	48 05 58 10 00 00    	add    $0x1058,%rax
  4ca9bd:	ba 4f 00 00 00       	mov    $0x4f,%edx
  4ca9c2:	48 89 ce             	mov    %rcx,%rsi
  4ca9c5:	48 89 c7             	mov    %rax,%rdi
  4ca9c8:	e8 3b 06 f8 ff       	call   44b008 <strncpy@plt>
  4ca9cd:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  4ca9d1:	0f b7 40 4e          	movzwl 0x4e(%rax),%eax
  4ca9d5:	0f b7 c0             	movzwl %ax,%eax
  4ca9d8:	48 8b 55 d0          	mov    -0x30(%rbp),%rdx
  4ca9dc:	48 98                	cltq
  4ca9de:	c6 84 02 58 10 00 00 	movb   $0x0,0x1058(%rdx,%rax,1)
  4ca9e5:	00 
  4ca9e6:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  4ca9ea:	48 83 c4 38          	add    $0x38,%rsp
  4ca9ee:	5b                   	pop    %rbx
  4ca9ef:	41 5c                	pop    %r12
  4ca9f1:	41 5d                	pop    %r13
  4ca9f3:	c9                   	leave
  4ca9f4:	c3                   	ret

# gs-position-to-region; nearest-symbol label is not function identity

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006d9ade <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xf7d4>:
  6d9ade:	55                   	push   %rbp
  6d9adf:	48 89 e5             	mov    %rsp,%rbp
  6d9ae2:	48 83 ec 40          	sub    $0x40,%rsp
  6d9ae6:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  6d9aea:	89 75 e4             	mov    %esi,-0x1c(%rbp)
  6d9aed:	89 55 e0             	mov    %edx,-0x20(%rbp)
  6d9af0:	48 89 4d d8          	mov    %rcx,-0x28(%rbp)
  6d9af4:	4c 89 45 d0          	mov    %r8,-0x30(%rbp)
  6d9af8:	4c 89 4d c8          	mov    %r9,-0x38(%rbp)
  6d9afc:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  6d9aff:	8d 90 ff 01 00 00    	lea    0x1ff(%rax),%edx
  6d9b05:	85 c0                	test   %eax,%eax
  6d9b07:	0f 48 c2             	cmovs  %edx,%eax
  6d9b0a:	c1 f8 09             	sar    $0x9,%eax
  6d9b0d:	89 45 f8             	mov    %eax,-0x8(%rbp)
  6d9b10:	8b 45 e0             	mov    -0x20(%rbp),%eax
  6d9b13:	8d 90 ff 03 00 00    	lea    0x3ff(%rax),%edx
  6d9b19:	85 c0                	test   %eax,%eax
  6d9b1b:	0f 48 c2             	cmovs  %edx,%eax
  6d9b1e:	c1 f8 0a             	sar    $0xa,%eax
  6d9b21:	89 45 fc             	mov    %eax,-0x4(%rbp)
  6d9b24:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  6d9b28:	c7 00 00 00 00 00    	movl   $0x0,(%rax)
  6d9b2e:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6d9b32:	c7 00 00 00 00 00    	movl   $0x0,(%rax)
  6d9b38:	48 8b 45 10          	mov    0x10(%rbp),%rax
  6d9b3c:	c7 00 00 00 00 00    	movl   $0x0,(%rax)
  6d9b42:	48 8b 45 18          	mov    0x18(%rbp),%rax
  6d9b46:	c7 00 00 00 00 00    	movl   $0x0,(%rax)
  6d9b4c:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6d9b50:	8b 50 20             	mov    0x20(%rax),%edx
  6d9b53:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6d9b57:	8b 40 2c             	mov    0x2c(%rax),%eax
  6d9b5a:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  6d9b5d:	3b 45 f8             	cmp    -0x8(%rbp),%eax
  6d9b60:	7e 2e                	jle    6d9b90 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xf886>
  6d9b62:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6d9b66:	8b 50 24             	mov    0x24(%rax),%edx
  6d9b69:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6d9b6d:	8b 40 30             	mov    0x30(%rax),%eax
  6d9b70:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  6d9b73:	3b 45 fc             	cmp    -0x4(%rbp),%eax
  6d9b76:	7e 18                	jle    6d9b90 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xf886>
  6d9b78:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6d9b7c:	8b 40 2c             	mov    0x2c(%rax),%eax
  6d9b7f:	3b 45 f8             	cmp    -0x8(%rbp),%eax
  6d9b82:	7f 0c                	jg     6d9b90 <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xf886>
  6d9b84:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6d9b88:	8b 40 30             	mov    0x30(%rax),%eax
  6d9b8b:	3b 45 fc             	cmp    -0x4(%rbp),%eax
  6d9b8e:	7e 0f                	jle    6d9b9f <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xf895>
  6d9b90:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  6d9b94:	c7 00 ff ff ff ff    	movl   $0xffffffff,(%rax)
  6d9b9a:	e9 fc 00 00 00       	jmp    6d9c9b <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xf991>
  6d9b9f:	8b                   	.byte 0x8b

# rect-integer-array-getter; nearest-symbol label is not function identity

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f58ba6 <KStateChessConfig::~KStateChessConfig()@@Base+0x4ce0>:
  f58ba6:	55                   	push   %rbp
  f58ba7:	48 89 e5             	mov    %rsp,%rbp
  f58baa:	53                   	push   %rbx
  f58bab:	48 81 ec d8 01 00 00 	sub    $0x1d8,%rsp
  f58bb2:	48 89 bd 48 fe ff ff 	mov    %rdi,-0x1b8(%rbp)
  f58bb9:	48 89 b5 40 fe ff ff 	mov    %rsi,-0x1c0(%rbp)
  f58bc0:	48 89 95 38 fe ff ff 	mov    %rdx,-0x1c8(%rbp)
  f58bc7:	48 89 8d 30 fe ff ff 	mov    %rcx,-0x1d0(%rbp)
  f58bce:	44 89 85 2c fe ff ff 	mov    %r8d,-0x1d4(%rbp)
  f58bd5:	c7 45 dc 00 00 00 00 	movl   $0x0,-0x24(%rbp)
  f58bdc:	83 bd 2c fe ff ff 00 	cmpl   $0x0,-0x1d4(%rbp)
  f58be3:	0f 8e da 00 00 00    	jle    f58cc3 <KStateChessConfig::~KStateChessConfig()@@Base+0x4dfd>
  f58be9:	83 bd 2c fe ff ff 10 	cmpl   $0x10,-0x1d4(%rbp)
  f58bf0:	0f 8f cd 00 00 00    	jg     f58cc3 <KStateChessConfig::~KStateChessConfig()@@Base+0x4dfd>
  f58bf6:	48 8d 8d 50 fe ff ff 	lea    -0x1b0(%rbp),%rcx
  f58bfd:	48 8b 95 38 fe ff ff 	mov    -0x1c8(%rbp),%rdx
  f58c04:	48 8b 9d 40 fe ff ff 	mov    -0x1c0(%rbp),%rbx
  f58c0b:	48 8b 85 48 fe ff ff 	mov    -0x1b8(%rbp),%rax
  f58c12:	41 b8 80 01 00 00    	mov    $0x180,%r8d
  f58c18:	48 89 de             	mov    %rbx,%rsi
  f58c1b:	48 89 c7             	mov    %rax,%rdi
  f58c1e:	e8 ef ef ff ff       	call   f57c12 <KStateChessConfig::~KStateChessConfig()@@Base+0x3d4c>
  f58c23:	85 c0                	test   %eax,%eax
  f58c25:	0f 95 c0             	setne  %al
  f58c28:	84 c0                	test   %al,%al
  f58c2a:	0f 84 93 00 00 00    	je     f58cc3 <KStateChessConfig::~KStateChessConfig()@@Base+0x4dfd>
  f58c30:	48 8d 85 50 fe ff ff 	lea    -0x1b0(%rbp),%rax
  f58c37:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  f58c3b:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  f58c3f:	be 2c 00 00 00       	mov    $0x2c,%esi
  f58c44:	48 89 c7             	mov    %rax,%rdi
  f58c47:	e8 7c 29 4f ff       	call   44b5c8 <strchr@plt>
  f58c4c:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  f58c50:	48 83 7d e8 00       	cmpq   $0x0,-0x18(%rbp)
  f58c55:	74 07                	je     f58c5e <KStateChessConfig::~KStateChessConfig()@@Base+0x4d98>
  f58c57:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f58c5b:	c6 00 00             	movb   $0x0,(%rax)
  f58c5e:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f58c61:	48 98                	cltq
  f58c63:	48 c1 e0 02          	shl    $0x2,%rax
  f58c67:	48 89 c3             	mov    %rax,%rbx
  f58c6a:	48 03 9d 30 fe ff ff 	add    -0x1d0(%rbp),%rbx
  f58c71:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  f58c75:	48 89 c7             	mov    %rax,%rdi
  f58c78:	e8 cb 2a 4f ff       	call   44b748 <atol@plt>
  f58c7d:	89 03                	mov    %eax,(%rbx)
  f58c7f:	83 45 dc 01          	addl   $0x1,-0x24(%rbp)
  f58c83:	48 83 7d e8 00       	cmpq   $0x0,-0x18(%rbp)
  f58c88:	74 0a                	je     f58c94 <KStateChessConfig::~KStateChessConfig()@@Base+0x4dce>
  f58c8a:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f58c8e:	48 83 c0 01          	add    $0x1,%rax
  f58c92:	eb 05                	jmp    f58c99 <KStateChessConfig::~KStateChessConfig()@@Base+0x4dd3>
  f58c94:	b8 00 00 00 00       	mov    $0x0,%eax
  f58c99:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  f58c9d:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f58ca0:	3b 85 2c fe ff ff    	cmp    -0x1d4(%rbp),%eax
  f58ca6:	7d 0e                	jge    f58cb6 <KStateChessConfig::~KStateChessConfig()@@Base+0x4df0>
  f58ca8:	48 83 7d e0 00       	cmpq   $0x0,-0x20(%rbp)
  f58cad:	74 07                	je     f58cb6 <KStateChessConfig::~KStateChessConfig()@@Base+0x4df0>
  f58caf:	b8 01 00 00 00       	mov    $0x1,%eax
  f58cb4:	eb 05                	jmp    f58cbb <KStateChessConfig::~KStateChessConfig()@@Base+0x4df5>
  f58cb6:	b8 00 00 00 00       	mov    $0x0,%eax
  f58cbb:	84 c0                	test   %al,%al
  f58cbd:	0f 85 78 ff ff ff    	jne    f58c3b <KStateChessConfig::~KStateChessConfig()@@Base+0x4d75>
  f58cc3:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f58cc6:	48 81 c4 d8 01 00 00 	add    $0x1d8,%rsp
  f58ccd:	5b                   	pop    %rbx
  f58cce:	c9                   	leave
  f58ccf:	c3                   	ret

# world-integer-array-getter; nearest-symbol label is not function identity

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f58aae <KStateChessConfig::~KStateChessConfig()@@Base+0x4be8>:
  f58aae:	55                   	push   %rbp
  f58aaf:	48 89 e5             	mov    %rsp,%rbp
  f58ab2:	53                   	push   %rbx
  f58ab3:	48 81 ec 48 01 00 00 	sub    $0x148,%rsp
  f58aba:	48 89 bd d8 fe ff ff 	mov    %rdi,-0x128(%rbp)
  f58ac1:	48 89 b5 d0 fe ff ff 	mov    %rsi,-0x130(%rbp)
  f58ac8:	48 89 95 c8 fe ff ff 	mov    %rdx,-0x138(%rbp)
  f58acf:	48 89 8d c0 fe ff ff 	mov    %rcx,-0x140(%rbp)
  f58ad6:	44 89 85 bc fe ff ff 	mov    %r8d,-0x144(%rbp)
  f58add:	c7 45 ec 00 00 00 00 	movl   $0x0,-0x14(%rbp)
  f58ae4:	83 bd bc fe ff ff 00 	cmpl   $0x0,-0x144(%rbp)
  f58aeb:	0f 8e a8 00 00 00    	jle    f58b99 <KStateChessConfig::~KStateChessConfig()@@Base+0x4cd3>
  f58af1:	83 bd bc fe ff ff 10 	cmpl   $0x10,-0x144(%rbp)
  f58af8:	0f 8f 9b 00 00 00    	jg     f58b99 <KStateChessConfig::~KStateChessConfig()@@Base+0x4cd3>
  f58afe:	48 8d 8d e0 fe ff ff 	lea    -0x120(%rbp),%rcx
  f58b05:	48 8b 95 c8 fe ff ff 	mov    -0x138(%rbp),%rdx
  f58b0c:	48 8b 9d d0 fe ff ff 	mov    -0x130(%rbp),%rbx
  f58b13:	48 8b 85 d8 fe ff ff 	mov    -0x128(%rbp),%rax
  f58b1a:	41 b8 00 01 00 00    	mov    $0x100,%r8d
  f58b20:	48 89 de             	mov    %rbx,%rsi
  f58b23:	48 89 c7             	mov    %rax,%rdi
  f58b26:	e8 e7 f0 ff ff       	call   f57c12 <KStateChessConfig::~KStateChessConfig()@@Base+0x3d4c>
  f58b2b:	85 c0                	test   %eax,%eax
  f58b2d:	0f 95 c0             	setne  %al
  f58b30:	84 c0                	test   %al,%al
  f58b32:	74 65                	je     f58b99 <KStateChessConfig::~KStateChessConfig()@@Base+0x4cd3>
  f58b34:	48 8d 85 e0 fe ff ff 	lea    -0x120(%rbp),%rax
  f58b3b:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  f58b3f:	8b 45 ec             	mov    -0x14(%rbp),%eax
  f58b42:	48 98                	cltq
  f58b44:	48 c1 e0 02          	shl    $0x2,%rax
  f58b48:	48 89 c3             	mov    %rax,%rbx
  f58b4b:	48 03 9d c0 fe ff ff 	add    -0x140(%rbp),%rbx
  f58b52:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  f58b56:	be 00 00 00 00       	mov    $0x0,%esi
  f58b5b:	48 89 c7             	mov    %rax,%rdi
  f58b5e:	e8 e5 93 00 00       	call   f61f48 <KMemList::~KMemList()@@Base+0x1306>
  f58b63:	89 03                	mov    %eax,(%rbx)
  f58b65:	83 45 ec 01          	addl   $0x1,-0x14(%rbp)
  f58b69:	8b 45 ec             	mov    -0x14(%rbp),%eax
  f58b6c:	3b 85 bc fe ff ff    	cmp    -0x144(%rbp),%eax
  f58b72:	7d 1c                	jge    f58b90 <KStateChessConfig::~KStateChessConfig()@@Base+0x4cca>
  f58b74:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  f58b78:	be 2c 00 00 00       	mov    $0x2c,%esi
  f58b7d:	48 89 c7             	mov    %rax,%rdi
  f58b80:	e8 15 95 00 00       	call   f6209a <KMemList::~KMemList()@@Base+0x1458>
  f58b85:	84 c0                	test   %al,%al
  f58b87:	74 07                	je     f58b90 <KStateChessConfig::~KStateChessConfig()@@Base+0x4cca>
  f58b89:	b8 01 00 00 00       	mov    $0x1,%eax
  f58b8e:	eb 05                	jmp    f58b95 <KStateChessConfig::~KStateChessConfig()@@Base+0x4ccf>
  f58b90:	b8 00 00 00 00       	mov    $0x0,%eax
  f58b95:	84 c0                	test   %al,%al
  f58b97:	75 a6                	jne    f58b3f <KStateChessConfig::~KStateChessConfig()@@Base+0x4c79>
  f58b99:	8b 45 ec             	mov    -0x14(%rbp),%eax
  f58b9c:	48 81 c4 48 01 00 00 	add    $0x148,%rsp
  f58ba3:	5b                   	pop    %rbx
  f58ba4:	c9                   	leave
  f58ba5:	c3                   	ret

# source-current-path-normalization; nearest-symbol label is not function identity

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f55fa3 <KStateChessConfig::~KStateChessConfig()@@Base+0x20dd>:
  f55fa3:	55                   	push   %rbp
  f55fa4:	48 89 e5             	mov    %rsp,%rbp
  f55fa7:	48 83 ec 20          	sub    $0x20,%rsp
  f55fab:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  f55faf:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f55fb3:	0f b6 00             	movzbl (%rax),%eax
  f55fb6:	3c 5c                	cmp    $0x5c,%al
  f55fb8:	74 0b                	je     f55fc5 <KStateChessConfig::~KStateChessConfig()@@Base+0x20ff>
  f55fba:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f55fbe:	0f b6 00             	movzbl (%rax),%eax
  f55fc1:	3c 2f                	cmp    $0x2f,%al
  f55fc3:	75 19                	jne    f55fde <KStateChessConfig::~KStateChessConfig()@@Base+0x2118>
  f55fc5:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f55fc9:	48 83 c0 01          	add    $0x1,%rax
  f55fcd:	48 89 c6             	mov    %rax,%rsi
  f55fd0:	48 8d 3d 69 6c f4 00 	lea    0xf46c69(%rip),%rdi        # 1e9cc40 <g_BitMaskTable@@Base+0x2e0>
  f55fd7:	e8 0c 54 4f ff       	call   44b3e8 <strcpy@plt>
  f55fdc:	eb 13                	jmp    f55ff1 <KStateChessConfig::~KStateChessConfig()@@Base+0x212b>
  f55fde:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f55fe2:	48 89 c6             	mov    %rax,%rsi
  f55fe5:	48 8d 3d 54 6c f4 00 	lea    0xf46c54(%rip),%rdi        # 1e9cc40 <g_BitMaskTable@@Base+0x2e0>
  f55fec:	e8 f7 53 4f ff       	call   44b3e8 <strcpy@plt>
  f55ff1:	48 8d 3d 48 6c f4 00 	lea    0xf46c48(%rip),%rdi        # 1e9cc40 <g_BitMaskTable@@Base+0x2e0>
  f55ff8:	e8 db 53 4f ff       	call   44b3d8 <strlen@plt>
  f55ffd:	89 45 fc             	mov    %eax,-0x4(%rbp)
  f56000:	83 7d fc 00          	cmpl   $0x0,-0x4(%rbp)
  f56004:	7e 55                	jle    f5605b <KStateChessConfig::~KStateChessConfig()@@Base+0x2195>
  f56006:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f56009:	83 e8 01             	sub    $0x1,%eax
  f5600c:	48 63 d0             	movslq %eax,%rdx
  f5600f:	48 8d 05 2a 6c f4 00 	lea    0xf46c2a(%rip),%rax        # 1e9cc40 <g_BitMaskTable@@Base+0x2e0>
  f56016:	0f b6 04 02          	movzbl (%rdx,%rax,1),%eax
  f5601a:	3c 5c                	cmp    $0x5c,%al
  f5601c:	74 3d                	je     f5605b <KStateChessConfig::~KStateChessConfig()@@Base+0x2195>
  f5601e:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f56021:	83 e8 01             	sub    $0x1,%eax
  f56024:	48 63 d0             	movslq %eax,%rdx
  f56027:	48 8d 05 12 6c f4 00 	lea    0xf46c12(%rip),%rax        # 1e9cc40 <g_BitMaskTable@@Base+0x2e0>
  f5602e:	0f b6 04 02          	movzbl (%rdx,%rax,1),%eax
  f56032:	3c 2f                	cmp    $0x2f,%al
  f56034:	74 25                	je     f5605b <KStateChessConfig::~KStateChessConfig()@@Base+0x2195>
  f56036:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f56039:	48 63 d0             	movslq %eax,%rdx
  f5603c:	48 8d 05 fd 6b f4 00 	lea    0xf46bfd(%rip),%rax        # 1e9cc40 <g_BitMaskTable@@Base+0x2e0>
  f56043:	c6 04 02 2f          	movb   $0x2f,(%rdx,%rax,1)
  f56047:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f5604a:	83 c0 01             	add    $0x1,%eax
  f5604d:	48 63 d0             	movslq %eax,%rdx
  f56050:	48 8d 05 e9 6b f4 00 	lea    0xf46be9(%rip),%rax        # 1e9cc40 <g_BitMaskTable@@Base+0x2e0>
  f56057:	c6 04 02 00          	movb   $0x0,(%rdx,%rax,1)
  f5605b:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f5605e:	83 c0 01             	add    $0x1,%eax
  f56061:	89 c6                	mov    %eax,%esi
  f56063:	48 8d 3d d6 6b f4 00 	lea    0xf46bd6(%rip),%rdi        # 1e9cc40 <g_BitMaskTable@@Base+0x2e0>
  f5606a:	e8 15 fe ff ff       	call   f55e84 <KStateChessConfig::~KStateChessConfig()@@Base+0x1fbe>
  f5606f:	c7 45 fc 00 00 00 00 	movl   $0x0,-0x4(%rbp)
  f56076:	eb 2a                	jmp    f560a2 <KStateChessConfig::~KStateChessConfig()@@Base+0x21dc>
  f56078:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f5607b:	48 63 d0             	movslq %eax,%rdx
  f5607e:	48 8d 05 bb 6b f4 00 	lea    0xf46bbb(%rip),%rax        # 1e9cc40 <g_BitMaskTable@@Base+0x2e0>
  f56085:	0f b6 04 02          	movzbl (%rdx,%rax,1),%eax
  f56089:	3c 5c                	cmp    $0x5c,%al
  f5608b:	75 11                	jne    f5609e <KStateChessConfig::~KStateChessConfig()@@Base+0x21d8>
  f5608d:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f56090:	48 63 d0             	movslq %eax,%rdx
  f56093:	48 8d 05 a6 6b f4 00 	lea    0xf46ba6(%rip),%rax        # 1e9cc40 <g_BitMaskTable@@Base+0x2e0>
  f5609a:	c6 04 02 2f          	movb   $0x2f,(%rdx,%rax,1)
  f5609e:	83 45 fc 01          	addl   $0x1,-0x4(%rbp)
  f560a2:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f560a5:	48 63 d0             	movslq %eax,%rdx
  f560a8:	48 8d 05 91 6b f4 00 	lea    0xf46b91(%rip),%rax        # 1e9cc40 <g_BitMaskTable@@Base+0x2e0>
  f560af:	0f b6 04 02          	movzbl (%rdx,%rax,1),%eax
  f560b3:	84 c0                	test   %al,%al
  f560b5:	0f 95 c0             	setne  %al
  f560b8:	84 c0                	test   %al,%al
  f560ba:	75 bc                	jne    f56078 <KStateChessConfig::~KStateChessConfig()@@Base+0x21b2>
  f560bc:	c9                   	leave
  f560bd:	c3                   	ret
  f560be:	55                   	push   %rbp
  f560bf:	48 89 e5             	mov    %rsp,%rbp
  f560c2:	48 83 ec 10          	sub    $0x10,%rsp
  f560c6:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  f560ca:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  f560ce:	48 8d 35 6b 6b f4 00 	lea    0xf46b6b(%rip),%rsi        # 1e9cc40 <g_BitMaskTable@@Base+0x2e0>
  f560d5:	48 89 c7             	mov    %rax,%rdi
  f560d8:	e8 0b 53 4f ff       	call   44b3e8 <strcpy@plt>
  f560dd:	c9                   	leave
  f560de:	c3                   	ret

# npc-coordinate-consumer; nearest-symbol label is not function identity

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004cb242 <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0xc1c8>:
  4cb242:	55                   	push   %rbp
  4cb243:	48 89 e5             	mov    %rsp,%rbp
  4cb246:	53                   	push   %rbx
  4cb247:	48 83 ec 68          	sub    $0x68,%rsp
  4cb24b:	48 89 7d c8          	mov    %rdi,-0x38(%rbp)
  4cb24f:	89 75 c4             	mov    %esi,-0x3c(%rbp)
  4cb252:	89 55 c0             	mov    %edx,-0x40(%rbp)
  4cb255:	89 4d bc             	mov    %ecx,-0x44(%rbp)
  4cb258:	44 89 45 b8          	mov    %r8d,-0x48(%rbp)
  4cb25c:	44 89 4d b4          	mov    %r9d,-0x4c(%rbp)
  4cb260:	48 8b 05 01 2d 9c 01 	mov    0x19c2d01(%rip),%rax        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  4cb267:	48 8b 10             	mov    (%rax),%rdx
  4cb26a:	8b 45 c0             	mov    -0x40(%rbp),%eax
  4cb26d:	48 98                	cltq
  4cb26f:	48 69 c0 70 0c 00 00 	imul   $0xc70,%rax,%rax
  4cb276:	48 8d 3c 02          	lea    (%rdx,%rax,1),%rdi
  4cb27a:	4c 8d 45 dc          	lea    -0x24(%rbp),%r8
  4cb27e:	48 8d 75 e0          	lea    -0x20(%rbp),%rsi
  4cb282:	48 8d 4d e4          	lea    -0x1c(%rbp),%rcx
  4cb286:	8b 55 b8             	mov    -0x48(%rbp),%edx
  4cb289:	8b 45 bc             	mov    -0x44(%rbp),%eax
  4cb28c:	48 8d 5d d4          	lea    -0x2c(%rbp),%rbx
  4cb290:	48 89 5c 24 08       	mov    %rbx,0x8(%rsp)
  4cb295:	48 8d 5d d8          	lea    -0x28(%rbp),%rbx
  4cb299:	48 89 1c 24          	mov    %rbx,(%rsp)
  4cb29d:	4d 89 c1             	mov    %r8,%r9
  4cb2a0:	49 89 f0             	mov    %rsi,%r8
  4cb2a3:	89 c6                	mov    %eax,%esi
  4cb2a5:	e8 34 e8 20 00       	call   6d9ade <std::map<std::string, int, std::less<std::string>, std::allocator<std::pair<std::string const, int> > >::~map()@@Base+0xf7d4>
  4cb2aa:	8b 7d d4             	mov    -0x2c(%rbp),%edi
  4cb2ad:	8b 75 d8             	mov    -0x28(%rbp),%esi
  4cb2b0:	44 8b 4d dc          	mov    -0x24(%rbp),%r9d
  4cb2b4:	44 8b 55 e0          	mov    -0x20(%rbp),%r10d
  4cb2b8:	8b 4d e4             	mov    -0x1c(%rbp),%ecx
  4cb2bb:	8b 55 c0             	mov    -0x40(%rbp),%edx
  4cb2be:	8b 5d c4             	mov    -0x3c(%rbp),%ebx
  4cb2c1:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  4cb2c5:	44 8b 45 b4          	mov    -0x4c(%rbp),%r8d
  4cb2c9:	44 89 44 24 10       	mov    %r8d,0x10(%rsp)
  4cb2ce:	89 7c 24 08          	mov    %edi,0x8(%rsp)
  4cb2d2:	89 34 24             	mov    %esi,(%rsp)
  4cb2d5:	45 89 d0             	mov    %r10d,%r8d
  4cb2d8:	89 de                	mov    %ebx,%esi
  4cb2da:	48 89 c7             	mov    %rax,%rdi
  4cb2dd:	e8 14 f7 ff ff       	call   4ca9f6 <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0xb97c>
  4cb2e2:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  4cb2e6:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  4cb2ea:	48 83 c4 68          	add    $0x68,%rsp
  4cb2ee:	5b                   	pop    %rbx
  4cb2ef:	c9                   	leave
  4cb2f0:	c3                   	ret
