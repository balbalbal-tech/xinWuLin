
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000cb5912 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x15a24>:
  cb5912:	55                   	push   %rbp
  cb5913:	48 89 e5             	mov    %rsp,%rbp
  cb5916:	48 83 ec 30          	sub    $0x30,%rsp
  cb591a:	48 89 7d d8          	mov    %rdi,-0x28(%rbp)
  cb591e:	89 75 d4             	mov    %esi,-0x2c(%rbp)
  cb5921:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  cb5925:	48 8d 50 30          	lea    0x30(%rax),%rdx
  cb5929:	48 8d 45 d4          	lea    -0x2c(%rbp),%rax
  cb592d:	48 89 c6             	mov    %rax,%rsi
  cb5930:	48 89 d7             	mov    %rdx,%rdi
  cb5933:	e8 de 3a ed ff       	call   b89416 <KPetCfg::~KPetCfg()@@Base+0x72c6>
  cb5938:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  cb593c:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  cb5940:	48 83 c0 30          	add    $0x30,%rax
  cb5944:	48 89 c7             	mov    %rax,%rdi
  cb5947:	e8 f0 3a ed ff       	call   b8943c <KPetCfg::~KPetCfg()@@Base+0x72ec>
  cb594c:	48 89 45 f0          	mov    %rax,-0x10(%rbp)
  cb5950:	48 8d 55 f0          	lea    -0x10(%rbp),%rdx
  cb5954:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  cb5958:	48 89 d6             	mov    %rdx,%rsi
  cb595b:	48 89 c7             	mov    %rax,%rdi
  cb595e:	e8 65 f6 83 ff       	call   4f4fc8 <std::map<int, int, std::less<int>, std::allocator<std::pair<int const, int> > >::~map()@@Base+0x1c22>
  cb5963:	84 c0                	test   %al,%al
  cb5965:	74 07                	je     cb596e <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x15a80>
  cb5967:	b8 00 00 00 00       	mov    $0x0,%eax
  cb596c:	eb 0f                	jmp    cb597d <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x15a8f>
  cb596e:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  cb5972:	48 89 c7             	mov    %rax,%rdi
  cb5975:	e8 70 f6 83 ff       	call   4f4fea <std::map<int, int, std::less<int>, std::allocator<std::pair<int const, int> > >::~map()@@Base+0x1c44>
  cb597a:	8b 40 04             	mov    0x4(%rax),%eax
  cb597d:	c9                   	leave
  cb597e:	c3                   	ret
