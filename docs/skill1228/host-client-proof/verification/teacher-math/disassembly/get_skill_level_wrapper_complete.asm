
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000e63469 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57be5>:
  e63469:	55                   	push   %rbp
  e6346a:	48 89 e5             	mov    %rsp,%rbp
  e6346d:	48 83 ec 50          	sub    $0x50,%rsp
  e63471:	48 89 7d b8          	mov    %rdi,-0x48(%rbp)
  e63475:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e63479:	48 89 c7             	mov    %rax,%rdi
  e6347c:	e8 e9 1d fd ff       	call   e3526a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x299e6>
  e63481:	89 45 cc             	mov    %eax,-0x34(%rbp)
  e63484:	83 7d cc 00          	cmpl   $0x0,-0x34(%rbp)
  e63488:	7f 16                	jg     e634a0 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57c1c>
  e6348a:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e6348e:	48 89 c7             	mov    %rax,%rdi
  e63491:	e8 1c 25 12 00       	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e63496:	b8 01 00 00 00       	mov    $0x1,%eax
  e6349b:	e9 3e 02 00 00       	jmp    e636de <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57e5a>
  e634a0:	48 8b 05 21 b0 02 01 	mov    0x102b021(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e634a7:	48 8b 80 e0 a9 12 00 	mov    0x12a9e0(%rax),%rax
  e634ae:	8b 55 cc             	mov    -0x34(%rbp),%edx
  e634b1:	89 d6                	mov    %edx,%esi
  e634b3:	48 89 c7             	mov    %rax,%rdi
  e634b6:	e8 81 1a 67 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  e634bb:	48 89 45 d0          	mov    %rax,-0x30(%rbp)
  e634bf:	48 83 7d d0 00       	cmpq   $0x0,-0x30(%rbp)
  e634c4:	75 16                	jne    e634dc <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57c58>
  e634c6:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e634ca:	48 89 c7             	mov    %rax,%rdi
  e634cd:	e8 e0 24 12 00       	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e634d2:	b8 01 00 00 00       	mov    $0x1,%eax
  e634d7:	e9 02 02 00 00       	jmp    e636de <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57e5a>
  e634dc:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  e634e0:	8b 90 78 01 00 00    	mov    0x178(%rax),%edx
  e634e6:	48 8b 05 db af 02 01 	mov    0x102afdb(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e634ed:	48 8b 80 e8 a9 12 00 	mov    0x12a9e8(%rax),%rax
  e634f4:	89 d6                	mov    %edx,%esi
  e634f6:	48 89 c7             	mov    %rax,%rdi
  e634f9:	e8 30 7f 65 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  e634fe:	48 89 45 d8          	mov    %rax,-0x28(%rbp)
  e63502:	48 83 7d d8 00       	cmpq   $0x0,-0x28(%rbp)
  e63507:	75 16                	jne    e6351f <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57c9b>
  e63509:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e6350d:	48 89 c7             	mov    %rax,%rdi
  e63510:	e8 9d 24 12 00       	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e63515:	b8 01 00 00 00       	mov    $0x1,%eax
  e6351a:	e9 bf 01 00 00       	jmp    e636de <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57e5a>
  e6351f:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e63523:	48 89 c7             	mov    %rax,%rdi
  e63526:	e8 cc 17 12 00       	call   f84cf7 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x33b3>
  e6352b:	83 e8 01             	sub    $0x1,%eax
  e6352e:	89 45 e0             	mov    %eax,-0x20(%rbp)
  e63531:	83 7d e0 01          	cmpl   $0x1,-0x20(%rbp)
  e63535:	74 16                	je     e6354d <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57cc9>
  e63537:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e6353b:	48 89 c7             	mov    %rax,%rdi
  e6353e:	e8 6f 24 12 00       	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e63543:	b8 01 00 00 00       	mov    $0x1,%eax
  e63548:	e9 91 01 00 00       	jmp    e636de <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57e5a>
  e6354d:	c7 45 e4 00 00 00 00 	movl   $0x0,-0x1c(%rbp)
  e63554:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e63558:	be 01 00 00 00       	mov    $0x1,%esi
  e6355d:	48 89 c7             	mov    %rax,%rdi
  e63560:	e8 30 1f 12 00       	call   f85495 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3b51>
  e63565:	85 c0                	test   %eax,%eax
  e63567:	0f 95 c0             	setne  %al
  e6356a:	84 c0                	test   %al,%al
  e6356c:	74 1d                	je     e6358b <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57d07>
  e6356e:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e63572:	be 01 00 00 00       	mov    $0x1,%esi
  e63577:	48 89 c7             	mov    %rax,%rdi
  e6357a:	e8 1b 21 12 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e6357f:	f2 0f 2c c0          	cvttsd2si %xmm0,%eax
  e63583:	89 45 e4             	mov    %eax,-0x1c(%rbp)
  e63586:	e9 ff 00 00 00       	jmp    e6368a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57e06>
  e6358b:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e6358f:	be 01 00 00 00       	mov    $0x1,%esi
  e63594:	48 89 c7             	mov    %rax,%rdi
  e63597:	e8 5e 21 12 00       	call   f856fa <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3db6>
  e6359c:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  e635a0:	48 83 7d e8 00       	cmpq   $0x0,-0x18(%rbp)
  e635a5:	74 1e                	je     e635c5 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57d41>
  e635a7:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  e635ab:	48 89 c6             	mov    %rax,%rsi
  e635ae:	48 8b 05 6b a3 02 01 	mov    0x102a36b(%rip),%rax        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  e635b5:	48 89 c7             	mov    %rax,%rdi
  e635b8:	e8 9f 1c b8 ff       	call   9e525c <_ZN11KAffairDataD1Ev@@Base+0x2ab1e>
  e635bd:	89 45 e4             	mov    %eax,-0x1c(%rbp)
  e635c0:	e9 c5 00 00 00       	jmp    e6368a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57e06>
  e635c5:	0f b6 05 44 71 6e 00 	movzbl 0x6e7144(%rip),%eax        # 154a710 <__lzo_copyright@@Base+0x1fbcd>
  e635cc:	88 45 cb             	mov    %al,-0x35(%rbp)
  e635cf:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e635d3:	48 8d 35 2f 73 6e 00 	lea    0x6e732f(%rip),%rsi        # 154a909 <__lzo_copyright@@Base+0x1fdc6>
  e635da:	48 89 c7             	mov    %rax,%rdi
  e635dd:	e8 be 27 12 00       	call   f85da0 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x445c>
  e635e2:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e635e6:	48 89 c7             	mov    %rax,%rdi
  e635e9:	e8 09 17 12 00       	call   f84cf7 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x33b3>
  e635ee:	89 c2                	mov    %eax,%edx
  e635f0:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e635f4:	89 d6                	mov    %edx,%esi
  e635f6:	48 89 c7             	mov    %rax,%rdi
  e635f9:	e8 fc 20 12 00       	call   f856fa <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3db6>
  e635fe:	48 89 45 f0          	mov    %rax,-0x10(%rbp)
  e63602:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e63606:	48 8d 35 0d 73 6e 00 	lea    0x6e730d(%rip),%rsi        # 154a91a <__lzo_copyright@@Base+0x1fdd7>
  e6360d:	48 89 c7             	mov    %rax,%rdi
  e63610:	e8 8b 27 12 00       	call   f85da0 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x445c>
  e63615:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e63619:	48 89 c7             	mov    %rax,%rdi
  e6361c:	e8 d6 16 12 00       	call   f84cf7 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x33b3>
  e63621:	89 c2                	mov    %eax,%edx
  e63623:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e63627:	89 d6                	mov    %edx,%esi
  e63629:	48 89 c7             	mov    %rax,%rdi
  e6362c:	e8 c9 20 12 00       	call   f856fa <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3db6>
  e63631:	48 89 45 f8          	mov    %rax,-0x8(%rbp)
  e63635:	48 83 7d f0 00       	cmpq   $0x0,-0x10(%rbp)
  e6363a:	75 06                	jne    e63642 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57dbe>
  e6363c:	48 8d 45 cb          	lea    -0x35(%rbp),%rax
  e63640:	eb 04                	jmp    e63646 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57dc2>
  e63642:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  e63646:	48 89 45 f0          	mov    %rax,-0x10(%rbp)
  e6364a:	48 83 7d f8 00       	cmpq   $0x0,-0x8(%rbp)
  e6364f:	75 06                	jne    e63657 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57dd3>
  e63651:	48 8d 45 cb          	lea    -0x35(%rbp),%rax
  e63655:	eb 04                	jmp    e6365b <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57dd7>
  e63657:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  e6365b:	48 89 45 f8          	mov    %rax,-0x8(%rbp)
  e6365f:	48 8b 55 f8          	mov    -0x8(%rbp),%rdx
  e63663:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  e63667:	49 89 d0             	mov    %rdx,%r8
  e6366a:	48 89 c1             	mov    %rax,%rcx
  e6366d:	48 8d 15 ec d6 6e 00 	lea    0x6ed6ec(%rip),%rdx        # 1550d60 <__lzo_copyright@@Base+0x2621d>
  e63674:	48 8d 35 85 7d 6e 00 	lea    0x6e7d85(%rip),%rsi        # 154b400 <__lzo_copyright@@Base+0x208bd>
  e6367b:	bf 04 00 00 00       	mov    $0x4,%edi
  e63680:	b8 00 00 00 00       	mov    $0x0,%eax
  e63685:	e8 12 cc 0f 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  e6368a:	83 7d e4 00          	cmpl   $0x0,-0x1c(%rbp)
  e6368e:	7e 09                	jle    e63699 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57e15>
  e63690:	81 7d e4 ff ff 00 00 	cmpl   $0xffff,-0x1c(%rbp)
  e63697:	7e 13                	jle    e636ac <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57e28>
  e63699:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e6369d:	48 89 c7             	mov    %rax,%rdi
  e636a0:	e8 0d 23 12 00       	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e636a5:	b8 01 00 00 00       	mov    $0x1,%eax
  e636aa:	eb 32                	jmp    e636de <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57e5a>
  e636ac:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  e636b0:	48 8d 88 d8 14 00 00 	lea    0x14d8(%rax),%rcx
  e636b7:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  e636ba:	ba 01 00 00 00       	mov    $0x1,%edx
  e636bf:	89 c6                	mov    %eax,%esi
  e636c1:	48 89 cf             	mov    %rcx,%rdi
  e636c4:	e8 1d ee 68 ff       	call   4f24e6 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9664>
  e636c9:	f2 0f 2a c0          	cvtsi2sd %eax,%xmm0
  e636cd:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e636d1:	48 89 c7             	mov    %rax,%rdi
  e636d4:	e8 2b 23 12 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e636d9:	b8 01 00 00 00       	mov    $0x1,%eax
  e636de:	c9                   	leave
  e636df:	c3                   	ret
