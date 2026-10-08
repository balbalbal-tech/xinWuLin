
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000e5657e <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4acfa>:
  e5657e:	55                   	push   %rbp
  e5657f:	48 89 e5             	mov    %rsp,%rbp
  e56582:	53                   	push   %rbx
  e56583:	48 83 ec 38          	sub    $0x38,%rsp
  e56587:	48 89 7d c8          	mov    %rdi,-0x38(%rbp)
  e5658b:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e5658f:	48 89 c7             	mov    %rax,%rdi
  e56592:	e8 60 e7 12 00       	call   f84cf7 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x33b3>
  e56597:	89 45 d0             	mov    %eax,-0x30(%rbp)
  e5659a:	83 7d d0 04          	cmpl   $0x4,-0x30(%rbp)
  e5659e:	74 16                	je     e565b6 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4ad32>
  e565a0:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e565a4:	48 89 c7             	mov    %rax,%rdi
  e565a7:	e8 06 f4 12 00       	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e565ac:	b8 01 00 00 00       	mov    $0x1,%eax
  e565b1:	e9 e1 03 00 00       	jmp    e56997 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4b113>
  e565b6:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e565ba:	be ff ff ff ff       	mov    $0xffffffff,%esi
  e565bf:	48 89 c7             	mov    %rax,%rdi
  e565c2:	e8 12 ee 12 00       	call   f853d9 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3a95>
  e565c7:	83 f8 04             	cmp    $0x4,%eax
  e565ca:	0f 95 c0             	setne  %al
  e565cd:	84 c0                	test   %al,%al
  e565cf:	74 16                	je     e565e7 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4ad63>
  e565d1:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e565d5:	48 89 c7             	mov    %rax,%rdi
  e565d8:	e8 d5 f3 12 00       	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e565dd:	b8 01 00 00 00       	mov    $0x1,%eax
  e565e2:	e9 b0 03 00 00       	jmp    e56997 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4b113>
  e565e7:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e565eb:	be fc ff ff ff       	mov    $0xfffffffc,%esi
  e565f0:	48 89 c7             	mov    %rax,%rdi
  e565f3:	e8 a2 f0 12 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e565f8:	66 0f 14 c0          	unpcklpd %xmm0,%xmm0
  e565fc:	66 0f 5a c0          	cvtpd2ps %xmm0,%xmm0
  e56600:	f3 0f 11 45 d4       	movss  %xmm0,-0x2c(%rbp)
  e56605:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e56609:	be fd ff ff ff       	mov    $0xfffffffd,%esi
  e5660e:	48 89 c7             	mov    %rax,%rdi
  e56611:	e8 84 f0 12 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e56616:	f2 0f 2c c0          	cvttsd2si %xmm0,%eax
  e5661a:	89 45 d8             	mov    %eax,-0x28(%rbp)
  e5661d:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e56621:	be fe ff ff ff       	mov    $0xfffffffe,%esi
  e56626:	48 89 c7             	mov    %rax,%rdi
  e56629:	e8 6c f0 12 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e5662e:	f2 0f 2c c0          	cvttsd2si %xmm0,%eax
  e56632:	89 45 dc             	mov    %eax,-0x24(%rbp)
  e56635:	8b 45 dc             	mov    -0x24(%rbp),%eax
  e56638:	48 98                	cltq
  e5663a:	48 c1 e0 03          	shl    $0x3,%rax
  e5663e:	48 89 c7             	mov    %rax,%rdi
  e56641:	e8 ba e9 4f 00       	call   1355000 <_Znam@@Base>
  e56646:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  e5664a:	c7 45 e8 00 00 00 00 	movl   $0x0,-0x18(%rbp)
  e56651:	e9 1b 01 00 00       	jmp    e56771 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4aeed>
  e56656:	8b 45 e8             	mov    -0x18(%rbp),%eax
  e56659:	83 c0 01             	add    $0x1,%eax
  e5665c:	f2 0f 2a c0          	cvtsi2sd %eax,%xmm0
  e56660:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e56664:	48 89 c7             	mov    %rax,%rdi
  e56667:	e8 98 f3 12 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e5666c:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e56670:	be fe ff ff ff       	mov    $0xfffffffe,%esi
  e56675:	48 89 c7             	mov    %rax,%rdi
  e56678:	e8 b9 f7 12 00       	call   f85e36 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x44f2>
  e5667d:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e56681:	be ff ff ff ff       	mov    $0xffffffff,%esi
  e56686:	48 89 c7             	mov    %rax,%rdi
  e56689:	e8 4b ed 12 00       	call   f853d9 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3a95>
  e5668e:	83 f8 04             	cmp    $0x4,%eax
  e56691:	0f 95 c0             	setne  %al
  e56694:	84 c0                	test   %al,%al
  e56696:	74 11                	je     e566a9 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4ae25>
  e56698:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e5669c:	48 89 c7             	mov    %rax,%rdi
  e5669f:	e8 0e f3 12 00       	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e566a4:	e9 d6 02 00 00       	jmp    e5697f <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4b0fb>
  e566a9:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e566ad:	f2 0f 10 05 93 a9 6f 	movsd  0x6fa993(%rip),%xmm0        # 1551048 <__lzo_copyright@@Base+0x26505>
  e566b4:	00 
  e566b5:	48 89 c7             	mov    %rax,%rdi
  e566b8:	e8 47 f3 12 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e566bd:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e566c1:	be fe ff ff ff       	mov    $0xfffffffe,%esi
  e566c6:	48 89 c7             	mov    %rax,%rdi
  e566c9:	e8 68 f7 12 00       	call   f85e36 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x44f2>
  e566ce:	8b 45 e8             	mov    -0x18(%rbp),%eax
  e566d1:	48 98                	cltq
  e566d3:	48 c1 e0 03          	shl    $0x3,%rax
  e566d7:	48 89 c3             	mov    %rax,%rbx
  e566da:	48 03 5d e0          	add    -0x20(%rbp),%rbx
  e566de:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e566e2:	be ff ff ff ff       	mov    $0xffffffff,%esi
  e566e7:	48 89 c7             	mov    %rax,%rdi
  e566ea:	e8 ab ef 12 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e566ef:	66 0f 14 c0          	unpcklpd %xmm0,%xmm0
  e566f3:	66 0f 5a c0          	cvtpd2ps %xmm0,%xmm0
  e566f7:	f3 0f 11 03          	movss  %xmm0,(%rbx)
  e566fb:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e566ff:	be fe ff ff ff       	mov    $0xfffffffe,%esi
  e56704:	48 89 c7             	mov    %rax,%rdi
  e56707:	e8 2b eb 12 00       	call   f85237 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x38f3>
  e5670c:	f2 0f 2a 45 d8       	cvtsi2sdl -0x28(%rbp),%xmm0
  e56711:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e56715:	48 89 c7             	mov    %rax,%rdi
  e56718:	e8 e7 f2 12 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e5671d:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e56721:	be fe ff ff ff       	mov    $0xfffffffe,%esi
  e56726:	48 89 c7             	mov    %rax,%rdi
  e56729:	e8 08 f7 12 00       	call   f85e36 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x44f2>
  e5672e:	8b 45 e8             	mov    -0x18(%rbp),%eax
  e56731:	48 98                	cltq
  e56733:	48 c1 e0 03          	shl    $0x3,%rax
  e56737:	48 89 c3             	mov    %rax,%rbx
  e5673a:	48 03 5d e0          	add    -0x20(%rbp),%rbx
  e5673e:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e56742:	be ff ff ff ff       	mov    $0xffffffff,%esi
  e56747:	48 89 c7             	mov    %rax,%rdi
  e5674a:	e8 4b ef 12 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e5674f:	66 0f 14 c0          	unpcklpd %xmm0,%xmm0
  e56753:	66 0f 5a c0          	cvtpd2ps %xmm0,%xmm0
  e56757:	f3 0f 11 43 04       	movss  %xmm0,0x4(%rbx)
  e5675c:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e56760:	be fd ff ff ff       	mov    $0xfffffffd,%esi
  e56765:	48 89 c7             	mov    %rax,%rdi
  e56768:	e8 ca ea 12 00       	call   f85237 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x38f3>
  e5676d:	83 45 e8 01          	addl   $0x1,-0x18(%rbp)
  e56771:	8b 45 e8             	mov    -0x18(%rbp),%eax
  e56774:	3b 45 dc             	cmp    -0x24(%rbp),%eax
  e56777:	0f 9c c0             	setl   %al
  e5677a:	84 c0                	test   %al,%al
  e5677c:	0f 85 d4 fe ff ff    	jne    e56656 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4add2>
  e56782:	c7 45 e8 00 00 00 00 	movl   $0x0,-0x18(%rbp)
  e56789:	e9 d1 01 00 00       	jmp    e5695f <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4b0db>
  e5678e:	8b 45 e8             	mov    -0x18(%rbp),%eax
  e56791:	48 98                	cltq
  e56793:	48 c1 e0 03          	shl    $0x3,%rax
  e56797:	48 03 45 e0          	add    -0x20(%rbp),%rax
  e5679b:	f3 0f 10 00          	movss  (%rax),%xmm0
  e5679f:	0f 2e 45 d4          	ucomiss -0x2c(%rbp),%xmm0
  e567a3:	0f 93 c0             	setae  %al
  e567a6:	84 c0                	test   %al,%al
  e567a8:	74 49                	je     e567f3 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4af6f>
  e567aa:	8b 45 e8             	mov    -0x18(%rbp),%eax
  e567ad:	48 98                	cltq
  e567af:	48 c1 e0 03          	shl    $0x3,%rax
  e567b3:	48 03 45 e0          	add    -0x20(%rbp),%rax
  e567b7:	f3 0f 10 08          	movss  (%rax),%xmm1
  e567bb:	f3 0f 10 45 d4       	movss  -0x2c(%rbp),%xmm0
  e567c0:	0f 2e c1             	ucomiss %xmm1,%xmm0
  e567c3:	0f 93 c0             	setae  %al
  e567c6:	84 c0                	test   %al,%al
  e567c8:	74 29                	je     e567f3 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4af6f>
  e567ca:	8b 45 e8             	mov    -0x18(%rbp),%eax
  e567cd:	48 98                	cltq
  e567cf:	48 c1 e0 03          	shl    $0x3,%rax
  e567d3:	48 03 45 e0          	add    -0x20(%rbp),%rax
  e567d7:	f3 0f 10 40 04       	movss  0x4(%rax),%xmm0
  e567dc:	0f 14 c0             	unpcklps %xmm0,%xmm0
  e567df:	0f 5a c0             	cvtps2pd %xmm0,%xmm0
  e567e2:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e567e6:	48 89 c7             	mov    %rax,%rdi
  e567e9:	e8 16 f2 12 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e567ee:	e9 8c 01 00 00       	jmp    e5697f <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4b0fb>
  e567f3:	8b 45 e8             	mov    -0x18(%rbp),%eax
  e567f6:	48 98                	cltq
  e567f8:	48 83 c0 01          	add    $0x1,%rax
  e567fc:	48 c1 e0 03          	shl    $0x3,%rax
  e56800:	48 03 45 e0          	add    -0x20(%rbp),%rax
  e56804:	f3 0f 10 00          	movss  (%rax),%xmm0
  e56808:	0f 2e 45 d4          	ucomiss -0x2c(%rbp),%xmm0
  e5680c:	0f 93 c0             	setae  %al
  e5680f:	84 c0                	test   %al,%al
  e56811:	74 51                	je     e56864 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4afe0>
  e56813:	8b 45 e8             	mov    -0x18(%rbp),%eax
  e56816:	48 98                	cltq
  e56818:	48 83 c0 01          	add    $0x1,%rax
  e5681c:	48 c1 e0 03          	shl    $0x3,%rax
  e56820:	48 03 45 e0          	add    -0x20(%rbp),%rax
  e56824:	f3 0f 10 08          	movss  (%rax),%xmm1
  e56828:	f3 0f 10 45 d4       	movss  -0x2c(%rbp),%xmm0
  e5682d:	0f 2e c1             	ucomiss %xmm1,%xmm0
  e56830:	0f 93 c0             	setae  %al
  e56833:	84 c0                	test   %al,%al
  e56835:	74 2d                	je     e56864 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4afe0>
  e56837:	8b 45 e8             	mov    -0x18(%rbp),%eax
  e5683a:	48 98                	cltq
  e5683c:	48 83 c0 01          	add    $0x1,%rax
  e56840:	48 c1 e0 03          	shl    $0x3,%rax
  e56844:	48 03 45 e0          	add    -0x20(%rbp),%rax
  e56848:	f3 0f 10 40 04       	movss  0x4(%rax),%xmm0
  e5684d:	0f 14 c0             	unpcklps %xmm0,%xmm0
  e56850:	0f 5a c0             	cvtps2pd %xmm0,%xmm0
  e56853:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e56857:	48 89 c7             	mov    %rax,%rdi
  e5685a:	e8 a5 f1 12 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e5685f:	e9 1b 01 00 00       	jmp    e5697f <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4b0fb>
  e56864:	8b 45 e8             	mov    -0x18(%rbp),%eax
  e56867:	48 98                	cltq
  e56869:	48 c1 e0 03          	shl    $0x3,%rax
  e5686d:	48 03 45 e0          	add    -0x20(%rbp),%rax
  e56871:	f3 0f 10 08          	movss  (%rax),%xmm1
  e56875:	f3 0f 10 45 d4       	movss  -0x2c(%rbp),%xmm0
  e5687a:	0f 2e c1             	ucomiss %xmm1,%xmm0
  e5687d:	0f 97 c0             	seta   %al
  e56880:	84 c0                	test   %al,%al
  e56882:	0f 84 d3 00 00 00    	je     e5695b <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4b0d7>
  e56888:	8b 45 e8             	mov    -0x18(%rbp),%eax
  e5688b:	48 98                	cltq
  e5688d:	48 83 c0 01          	add    $0x1,%rax
  e56891:	48 c1 e0 03          	shl    $0x3,%rax
  e56895:	48 03 45 e0          	add    -0x20(%rbp),%rax
  e56899:	f3 0f 10 00          	movss  (%rax),%xmm0
  e5689d:	0f 2e 45 d4          	ucomiss -0x2c(%rbp),%xmm0
  e568a1:	0f 97 c0             	seta   %al
  e568a4:	84 c0                	test   %al,%al
  e568a6:	0f 84 af 00 00 00    	je     e5695b <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4b0d7>
  e568ac:	8b 45 e8             	mov    -0x18(%rbp),%eax
  e568af:	48 98                	cltq
  e568b1:	48 c1 e0 03          	shl    $0x3,%rax
  e568b5:	48 03 45 e0          	add    -0x20(%rbp),%rax
  e568b9:	f3 0f 10 50 04       	movss  0x4(%rax),%xmm2
  e568be:	8b 45 e8             	mov    -0x18(%rbp),%eax
  e568c1:	48 98                	cltq
  e568c3:	48 83 c0 01          	add    $0x1,%rax
  e568c7:	48 c1 e0 03          	shl    $0x3,%rax
  e568cb:	48 03 45 e0          	add    -0x20(%rbp),%rax
  e568cf:	f3 0f 10 40 04       	movss  0x4(%rax),%xmm0
  e568d4:	8b 45 e8             	mov    -0x18(%rbp),%eax
  e568d7:	48 98                	cltq
  e568d9:	48 c1 e0 03          	shl    $0x3,%rax
  e568dd:	48 03 45 e0          	add    -0x20(%rbp),%rax
  e568e1:	f3 0f 10 48 04       	movss  0x4(%rax),%xmm1
  e568e6:	f3 0f 5c c1          	subss  %xmm1,%xmm0
  e568ea:	8b 45 e8             	mov    -0x18(%rbp),%eax
  e568ed:	48 98                	cltq
  e568ef:	48 83 c0 01          	add    $0x1,%rax
  e568f3:	48 c1 e0 03          	shl    $0x3,%rax
  e568f7:	48 03 45 e0          	add    -0x20(%rbp),%rax
  e568fb:	f3 0f 10 08          	movss  (%rax),%xmm1
  e568ff:	8b 45 e8             	mov    -0x18(%rbp),%eax
  e56902:	48 98                	cltq
  e56904:	48 c1 e0 03          	shl    $0x3,%rax
  e56908:	48 03 45 e0          	add    -0x20(%rbp),%rax
  e5690c:	f3 0f 10 18          	movss  (%rax),%xmm3
  e56910:	f3 0f 5c cb          	subss  %xmm3,%xmm1
  e56914:	0f 28 d8             	movaps %xmm0,%xmm3
  e56917:	f3 0f 5e d9          	divss  %xmm1,%xmm3
  e5691b:	0f 28 cb             	movaps %xmm3,%xmm1
  e5691e:	8b 45 e8             	mov    -0x18(%rbp),%eax
  e56921:	48 98                	cltq
  e56923:	48 c1 e0 03          	shl    $0x3,%rax
  e56927:	48 03 45 e0          	add    -0x20(%rbp),%rax
  e5692b:	f3 0f 10 18          	movss  (%rax),%xmm3
  e5692f:	f3 0f 10 45 d4       	movss  -0x2c(%rbp),%xmm0
  e56934:	f3 0f 5c c3          	subss  %xmm3,%xmm0
  e56938:	f3 0f 59 c1          	mulss  %xmm1,%xmm0
  e5693c:	f3 0f 58 c2          	addss  %xmm2,%xmm0
  e56940:	f3 0f 11 45 ec       	movss  %xmm0,-0x14(%rbp)
  e56945:	f3 0f 10 45 ec       	movss  -0x14(%rbp),%xmm0
  e5694a:	0f 5a c0             	cvtps2pd %xmm0,%xmm0
  e5694d:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e56951:	48 89 c7             	mov    %rax,%rdi
  e56954:	e8 ab f0 12 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e56959:	eb 24                	jmp    e5697f <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4b0fb>
  e5695b:	83 45 e8 01          	addl   $0x1,-0x18(%rbp)
  e5695f:	8b 45 dc             	mov    -0x24(%rbp),%eax
  e56962:	83 e8 01             	sub    $0x1,%eax
  e56965:	3b 45 e8             	cmp    -0x18(%rbp),%eax
  e56968:	0f 9f c0             	setg   %al
  e5696b:	84 c0                	test   %al,%al
  e5696d:	0f 85 1b fe ff ff    	jne    e5678e <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4af0a>
  e56973:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e56977:	48 89 c7             	mov    %rax,%rdi
  e5697a:	e8 33 f0 12 00       	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e5697f:	48 83 7d e0 00       	cmpq   $0x0,-0x20(%rbp)
  e56984:	74 0c                	je     e56992 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4b10e>
  e56986:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  e5698a:	48 89 c7             	mov    %rax,%rdi
  e5698d:	e8 2e da 4f 00       	call   13543c0 <_ZdaPv@@Base>
  e56992:	b8 01 00 00 00       	mov    $0x1,%eax
  e56997:	48 83 c4 38          	add    $0x38,%rsp
  e5699b:	5b                   	pop    %rbx
  e5699c:	c9                   	leave
  e5699d:	c3                   	ret
