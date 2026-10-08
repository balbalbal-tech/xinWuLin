
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000006c3fbc <KSkillManager::~KSkillManager()@@Base+0x5cc0>:
  6c3fbc:	55                   	push   %rbp
  6c3fbd:	48 89 e5             	mov    %rsp,%rbp
  6c3fc0:	48 83 ec 30          	sub    $0x30,%rsp
  6c3fc4:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  6c3fc8:	89 75 e4             	mov    %esi,-0x1c(%rbp)
  6c3fcb:	48 89 55 d8          	mov    %rdx,-0x28(%rbp)
  6c3fcf:	c7 45 f0 00 00 00 00 	movl   $0x0,-0x10(%rbp)
  6c3fd6:	c7 45 f4 ff ff ff ff 	movl   $0xffffffff,-0xc(%rbp)
  6c3fdd:	48 83 7d d8 00       	cmpq   $0x0,-0x28(%rbp)
  6c3fe2:	75 0a                	jne    6c3fee <KSkillManager::~KSkillManager()@@Base+0x5cf2>
  6c3fe4:	b8 ff ff ff ff       	mov    $0xffffffff,%eax
  6c3fe9:	e9 d3 00 00 00       	jmp    6c40c1 <KSkillManager::~KSkillManager()@@Base+0x5dc5>
  6c3fee:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  6c3ff1:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6c3ff5:	89 d6                	mov    %edx,%esi
  6c3ff7:	48 89 c7             	mov    %rax,%rdi
  6c3ffa:	e8 77 34 f1 ff       	call   5d7476 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa5ba8>
  6c3fff:	89 45 f8             	mov    %eax,-0x8(%rbp)
  6c4002:	83 7d f8 00          	cmpl   $0x0,-0x8(%rbp)
  6c4006:	79 0a                	jns    6c4012 <KSkillManager::~KSkillManager()@@Base+0x5d16>
  6c4008:	b8 ff ff ff ff       	mov    $0xffffffff,%eax
  6c400d:	e9 af 00 00 00       	jmp    6c40c1 <KSkillManager::~KSkillManager()@@Base+0x5dc5>
  6c4012:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  6c4016:	0f b6 80 68 02 00 00 	movzbl 0x268(%rax),%eax
  6c401d:	0f b6 c0             	movzbl %al,%eax
  6c4020:	89 45 fc             	mov    %eax,-0x4(%rbp)
  6c4023:	83 7d fc 00          	cmpl   $0x0,-0x4(%rbp)
  6c4027:	7e 45                	jle    6c406e <KSkillManager::~KSkillManager()@@Base+0x5d72>
  6c4029:	83 7d fc 05          	cmpl   $0x5,-0x4(%rbp)
  6c402d:	7f 3f                	jg     6c406e <KSkillManager::~KSkillManager()@@Base+0x5d72>
  6c402f:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6c4033:	48 8b 88 c8 00 00 00 	mov    0xc8(%rax),%rcx
  6c403a:	8b 45 f8             	mov    -0x8(%rbp),%eax
  6c403d:	48 63 d0             	movslq %eax,%rdx
  6c4040:	48 89 d0             	mov    %rdx,%rax
  6c4043:	48 c1 e0 03          	shl    $0x3,%rax
  6c4047:	48 01 d0             	add    %rdx,%rax
  6c404a:	48 01 c0             	add    %rax,%rax
  6c404d:	48 01 d0             	add    %rdx,%rax
  6c4050:	48 c1 e0 02          	shl    $0x2,%rax
  6c4054:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  6c4058:	8b 55 fc             	mov    -0x4(%rbp),%edx
  6c405b:	83 ea 01             	sub    $0x1,%edx
  6c405e:	48 63 d2             	movslq %edx,%rdx
  6c4061:	48 83 c2 0c          	add    $0xc,%rdx
  6c4065:	8b 44 90 08          	mov    0x8(%rax,%rdx,4),%eax
  6c4069:	89 45 f4             	mov    %eax,-0xc(%rbp)
  6c406c:	eb 2f                	jmp    6c409d <KSkillManager::~KSkillManager()@@Base+0x5da1>
  6c406e:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6c4072:	48 8b 88 c8 00 00 00 	mov    0xc8(%rax),%rcx
  6c4079:	8b 45 f8             	mov    -0x8(%rbp),%eax
  6c407c:	48 63 d0             	movslq %eax,%rdx
  6c407f:	48 89 d0             	mov    %rdx,%rax
  6c4082:	48 c1 e0 03          	shl    $0x3,%rax
  6c4086:	48 01 d0             	add    %rdx,%rax
  6c4089:	48 01 c0             	add    %rax,%rax
  6c408c:	48 01 d0             	add    %rdx,%rax
  6c408f:	48 c1 e0 02          	shl    $0x2,%rax
  6c4093:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  6c4097:	8b 40 34             	mov    0x34(%rax),%eax
  6c409a:	89 45 f4             	mov    %eax,-0xc(%rbp)
  6c409d:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  6c40a1:	48 8d 90 b0 29 09 00 	lea    0x929b0(%rax),%rdx
  6c40a8:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  6c40ab:	89 c6                	mov    %eax,%esi
  6c40ad:	48 89 d7             	mov    %rdx,%rdi
  6c40b0:	e8 5d 18 5f 00       	call   cb5912 <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x15a24>
  6c40b5:	89 45 f0             	mov    %eax,-0x10(%rbp)
  6c40b8:	8b 45 f0             	mov    -0x10(%rbp),%eax
  6c40bb:	01 45 f4             	add    %eax,-0xc(%rbp)
  6c40be:	8b 45 f4             	mov    -0xc(%rbp),%eax
  6c40c1:	c9                   	leave
  6c40c2:	c3                   	ret
