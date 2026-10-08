
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000004f24e6 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9664>:
  4f24e6:	55                   	push   %rbp
  4f24e7:	48 89 e5             	mov    %rsp,%rbp
  4f24ea:	48 83 ec 20          	sub    $0x20,%rsp
  4f24ee:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  4f24f2:	89 75 e4             	mov    %esi,-0x1c(%rbp)
  4f24f5:	89 d0                	mov    %edx,%eax
  4f24f7:	88 45 e0             	mov    %al,-0x20(%rbp)
  4f24fa:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  4f24fd:	85 c0                	test   %eax,%eax
  4f24ff:	75 07                	jne    4f2508 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9686>
  4f2501:	b8 00 00 00 00       	mov    $0x0,%eax
  4f2506:	eb 60                	jmp    4f2568 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x96e6>
  4f2508:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  4f250c:	48 8d 90 48 02 00 00 	lea    0x248(%rax),%rdx
  4f2513:	48 8d 45 e4          	lea    -0x1c(%rbp),%rax
  4f2517:	48 89 c6             	mov    %rax,%rsi
  4f251a:	48 89 d7             	mov    %rdx,%rdi
  4f251d:	e8 4e 12 00 00       	call   4f3770 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x3ca>
  4f2522:	8b 00                	mov    (%rax),%eax
  4f2524:	89 45 fc             	mov    %eax,-0x4(%rbp)
  4f2527:	83 7d fc 00          	cmpl   $0x0,-0x4(%rbp)
  4f252b:	7f 07                	jg     4f2534 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x96b2>
  4f252d:	b8 00 00 00 00       	mov    $0x0,%eax
  4f2532:	eb 34                	jmp    4f2568 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x96e6>
  4f2534:	80 7d e0 00          	cmpb   $0x0,-0x20(%rbp)
  4f2538:	74 18                	je     4f2552 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x96d0>
  4f253a:	8b 55 fc             	mov    -0x4(%rbp),%edx
  4f253d:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  4f2541:	48 63 d2             	movslq %edx,%rdx
  4f2544:	48 83 c2 06          	add    $0x6,%rdx
  4f2548:	0f b6 44 d0 09       	movzbl 0x9(%rax,%rdx,8),%eax
  4f254d:	0f b6 c0             	movzbl %al,%eax
  4f2550:	eb 16                	jmp    4f2568 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x96e6>
  4f2552:	8b 55 fc             	mov    -0x4(%rbp),%edx
  4f2555:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  4f2559:	48 63 d2             	movslq %edx,%rdx
  4f255c:	48 83 c2 06          	add    $0x6,%rdx
  4f2560:	0f b6 44 d0 08       	movzbl 0x8(%rax,%rdx,8),%eax
  4f2565:	0f b6 c0             	movzbl %al,%eax
  4f2568:	c9                   	leave
  4f2569:	c3                   	ret
