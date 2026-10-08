
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000006b57ee <KSkill::SprintEffectCallback(int, int, bool, int, int, int)@@Base+0xba0c>:
  6b57ee:	55                   	push   %rbp
  6b57ef:	48 89 e5             	mov    %rsp,%rbp
  6b57f2:	48 83 ec 40          	sub    $0x40,%rsp
  6b57f6:	48 89 7d c8          	mov    %rdi,-0x38(%rbp)
  6b57fa:	89 75 c4             	mov    %esi,-0x3c(%rbp)
  6b57fd:	8b 45 c4             	mov    -0x3c(%rbp),%eax
  6b5800:	85 c0                	test   %eax,%eax
  6b5802:	7f 0a                	jg     6b580e <KSkill::SprintEffectCallback(int, int, bool, int, int, int)@@Base+0xba2c>
  6b5804:	b8 00 00 00 00       	mov    $0x0,%eax
  6b5809:	e9 07 01 00 00       	jmp    6b5915 <KSkill::SprintEffectCallback(int, int, bool, int, int, int)@@Base+0xbb33>
  6b580e:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6b5812:	48 8d 90 48 02 00 00 	lea    0x248(%rax),%rdx
  6b5819:	48 8d 45 c4          	lea    -0x3c(%rbp),%rax
  6b581d:	48 89 c6             	mov    %rax,%rsi
  6b5820:	48 89 d7             	mov    %rdx,%rdi
  6b5823:	e8 48 df e3 ff       	call   4f3770 <std::map<int, int, std::less<int>, std::allocator<std::pair<int const, int> > >::~map()@@Base+0x3ca>
  6b5828:	8b 00                	mov    (%rax),%eax
  6b582a:	89 45 e4             	mov    %eax,-0x1c(%rbp)
  6b582d:	83 7d e4 00          	cmpl   $0x0,-0x1c(%rbp)
  6b5831:	7f 0a                	jg     6b583d <KSkill::SprintEffectCallback(int, int, bool, int, int, int)@@Base+0xba5b>
  6b5833:	b8 00 00 00 00       	mov    $0x0,%eax
  6b5838:	e9 d8 00 00 00       	jmp    6b5915 <KSkill::SprintEffectCallback(int, int, bool, int, int, int)@@Base+0xbb33>
  6b583d:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6b5841:	8b 10                	mov    (%rax),%edx
  6b5843:	48 8b 05 7e 8c 7d 01 	mov    0x17d8c7e(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6b584a:	48 8b 80 e8 a9 12 00 	mov    0x12a9e8(%rax),%rax
  6b5851:	89 d6                	mov    %edx,%esi
  6b5853:	48 89 c7             	mov    %rax,%rdi
  6b5856:	e8 d3 5b e0 ff       	call   4bb42e <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x91a>
  6b585b:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  6b585f:	48 83 7d e8 00       	cmpq   $0x0,-0x18(%rbp)
  6b5864:	74 0e                	je     6b5874 <KSkill::SprintEffectCallback(int, int, bool, int, int, int)@@Base+0xba92>
  6b5866:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6b586a:	48 89 c7             	mov    %rax,%rdi
  6b586d:	e8 22 a3 f4 ff       	call   5ffb94 <BinSTree<KItemDropRateNode>::~BinSTree()@@Base+0x600>
  6b5872:	eb 05                	jmp    6b5879 <KSkill::SprintEffectCallback(int, int, bool, int, int, int)@@Base+0xba97>
  6b5874:	b8 00 00 00 00       	mov    $0x0,%eax
  6b5879:	48 89 45 f0          	mov    %rax,-0x10(%rbp)
  6b587d:	48 83 7d f0 00       	cmpq   $0x0,-0x10(%rbp)
  6b5882:	74 1a                	je     6b589e <KSkill::SprintEffectCallback(int, int, bool, int, int, int)@@Base+0xbabc>
  6b5884:	8b 45 c4             	mov    -0x3c(%rbp),%eax
  6b5887:	48 8b 55 f0          	mov    -0x10(%rbp),%rdx
  6b588b:	48 81 c2 b0 29 09 00 	add    $0x929b0,%rdx
  6b5892:	89 c6                	mov    %eax,%esi
  6b5894:	48 89 d7             	mov    %rdx,%rdi
  6b5897:	e8 76 00 60 00       	call   cb5912 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x15a24>
  6b589c:	eb 05                	jmp    6b58a3 <KSkill::SprintEffectCallback(int, int, bool, int, int, int)@@Base+0xbac1>
  6b589e:	b8 00 00 00 00       	mov    $0x0,%eax
  6b58a3:	89 45 fc             	mov    %eax,-0x4(%rbp)
  6b58a6:	8b 45 c4             	mov    -0x3c(%rbp),%eax
  6b58a9:	48 8b 55 f0          	mov    -0x10(%rbp),%rdx
  6b58ad:	89 c6                	mov    %eax,%esi
  6b58af:	48 8b 05 6a 80 7d 01 	mov    0x17d806a(%rip),%rax        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  6b58b6:	48 89 c7             	mov    %rax,%rdi
  6b58b9:	e8 fe e6 00 00       	call   6c3fbc <KSkillManager::~KSkillManager()@@Base+0x5cc0>
  6b58be:	89 45 e0             	mov    %eax,-0x20(%rbp)
  6b58c1:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  6b58c4:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6b58c8:	48 63 d2             	movslq %edx,%rdx
  6b58cb:	48 83 c2 06          	add    $0x6,%rdx
  6b58cf:	0f b6 44 d0 08       	movzbl 0x8(%rax,%rdx,8),%eax
  6b58d4:	0f b6 c0             	movzbl %al,%eax
  6b58d7:	89 45 dc             	mov    %eax,-0x24(%rbp)
  6b58da:	8b 45 dc             	mov    -0x24(%rbp),%eax
  6b58dd:	03 45 fc             	add    -0x4(%rbp),%eax
  6b58e0:	89 45 dc             	mov    %eax,-0x24(%rbp)
  6b58e3:	48 8d 55 dc          	lea    -0x24(%rbp),%rdx
  6b58e7:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6b58eb:	48 89 d6             	mov    %rdx,%rsi
  6b58ee:	48 89 c7             	mov    %rax,%rdi
  6b58f1:	e8 75 28 f2 ff       	call   5d816b <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa689d>
  6b58f6:	8b 00                	mov    (%rax),%eax
  6b58f8:	89 45 dc             	mov    %eax,-0x24(%rbp)
  6b58fb:	8b 4d e4             	mov    -0x1c(%rbp),%ecx
  6b58fe:	8b 45 dc             	mov    -0x24(%rbp),%eax
  6b5901:	89 c2                	mov    %eax,%edx
  6b5903:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6b5907:	48 63 c9             	movslq %ecx,%rcx
  6b590a:	48 83 c1 06          	add    $0x6,%rcx
  6b590e:	88 54 c8 09          	mov    %dl,0x9(%rax,%rcx,8)
  6b5912:	8b 45 dc             	mov    -0x24(%rbp),%eax
  6b5915:	c9                   	leave
  6b5916:	c3                   	ret
