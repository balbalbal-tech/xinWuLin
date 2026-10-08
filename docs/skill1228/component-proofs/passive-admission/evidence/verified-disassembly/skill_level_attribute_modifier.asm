
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000006ab57e <KSkill::SprintEffectCallback(int, int, bool, int, int, int)@@Base+0x179c>:
  6ab57e:	55                   	push   %rbp
  6ab57f:	48 89 e5             	mov    %rsp,%rbp
  6ab582:	53                   	push   %rbx
  6ab583:	48 83 ec 38          	sub    $0x38,%rsp
  6ab587:	48 89 7d d8          	mov    %rdi,-0x28(%rbp)
  6ab58b:	89 75 d4             	mov    %esi,-0x2c(%rbp)
  6ab58e:	89 55 d0             	mov    %edx,-0x30(%rbp)
  6ab591:	48 89 4d c8          	mov    %rcx,-0x38(%rbp)
  6ab595:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  6ab599:	48 8b 00             	mov    (%rax),%rax
  6ab59c:	48 83 c0 18          	add    $0x18,%rax
  6ab5a0:	48 8b 00             	mov    (%rax),%rax
  6ab5a3:	8b 55 d0             	mov    -0x30(%rbp),%edx
  6ab5a6:	8b 5d d4             	mov    -0x2c(%rbp),%ebx
  6ab5a9:	48 8b 4d d8          	mov    -0x28(%rbp),%rcx
  6ab5ad:	89 de                	mov    %ebx,%esi
  6ab5af:	48 89 cf             	mov    %rcx,%rdi
  6ab5b2:	ff d0                	call   *%rax
  6ab5b4:	89 45 ec             	mov    %eax,-0x14(%rbp)
  6ab5b7:	48 83 7d c8 00       	cmpq   $0x0,-0x38(%rbp)
  6ab5bc:	74 2f                	je     6ab5ed <KSkill::SprintEffectCallback(int, int, bool, int, int, int)@@Base+0x180b>
  6ab5be:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  6ab5c2:	8b 40 08             	mov    0x8(%rax),%eax
  6ab5c5:	48 8b 55 c8          	mov    -0x38(%rbp),%rdx
  6ab5c9:	48 8d 9a 28 19 00 00 	lea    0x1928(%rdx),%rbx
  6ab5d0:	8b 4d ec             	mov    -0x14(%rbp),%ecx
  6ab5d3:	8b 55 d4             	mov    -0x2c(%rbp),%edx
  6ab5d6:	41 89 c8             	mov    %ecx,%r8d
  6ab5d9:	89 d1                	mov    %edx,%ecx
  6ab5db:	ba 01 00 00 00       	mov    $0x1,%edx
  6ab5e0:	89 c6                	mov    %eax,%esi
  6ab5e2:	48 89 df             	mov    %rbx,%rdi
  6ab5e5:	e8 64 6b 61 00       	call   cc214e <KFightTeamManager::On_eTEAM_OPER_SYNC_SCORE(unsigned long long, unsigned char*, unsigned int)@@Base+0x22260>
  6ab5ea:	89 45 ec             	mov    %eax,-0x14(%rbp)
  6ab5ed:	8b 45 ec             	mov    -0x14(%rbp),%eax
  6ab5f0:	48 83 c4 38          	add    $0x38,%rsp
  6ab5f4:	5b                   	pop    %rbx
  6ab5f5:	c9                   	leave
  6ab5f6:	c3                   	ret
