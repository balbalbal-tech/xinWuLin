
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000004e03b2 <KNpcTemplate::~KNpcTemplate()@@Base+0x7c08>:
  4e03b2:	55                   	push   %rbp
  4e03b3:	48 89 e5             	mov    %rsp,%rbp
  4e03b6:	53                   	push   %rbx
  4e03b7:	48 83 ec 58          	sub    $0x58,%rsp
  4e03bb:	48 89 7d d8          	mov    %rdi,-0x28(%rbp)
  4e03bf:	89 75 d4             	mov    %esi,-0x2c(%rbp)
  4e03c2:	89 55 d0             	mov    %edx,-0x30(%rbp)
  4e03c5:	48 89 4d c8          	mov    %rcx,-0x38(%rbp)
  4e03c9:	4c 89 45 c0          	mov    %r8,-0x40(%rbp)
  4e03cd:	44 89 4d bc          	mov    %r9d,-0x44(%rbp)
  4e03d1:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  4e03d5:	48 05 a8 03 00 00    	add    $0x3a8,%rax
  4e03db:	be 0b 00 00 00       	mov    $0xb,%esi
  4e03e0:	48 89 c7             	mov    %rax,%rdi
  4e03e3:	e8 94 95 28 00       	call   76997c <KSpecialAttribute::FUNC_COST_LINGLI_PER_SECOND(int, KNpc*, int)@@Base+0x39da8>
  4e03e8:	89 45 e4             	mov    %eax,-0x1c(%rbp)
  4e03eb:	83 7d e4 00          	cmpl   $0x0,-0x1c(%rbp)
  4e03ef:	7e 5d                	jle    4e044e <KNpcTemplate::~KNpcTemplate()@@Base+0x7ca4>
  4e03f1:	48 8b 05 d0 e0 9a 01 	mov    0x19ae0d0(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4e03f8:	48 8b 80 f8 a9 12 00 	mov    0x12a9f8(%rax),%rax
  4e03ff:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  4e0402:	89 d6                	mov    %edx,%esi
  4e0404:	48 89 c7             	mov    %rax,%rdi
  4e0407:	e8 74 3a 01 00       	call   4f3e80 <std::map<int, int, std::less<int>, std::allocator<std::pair<int const, int> > >::~map()@@Base+0xada>
  4e040c:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  4e0410:	48 83 7d e8 00       	cmpq   $0x0,-0x18(%rbp)
  4e0415:	74 37                	je     4e044e <KNpcTemplate::~KNpcTemplate()@@Base+0x7ca4>
  4e0417:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  4e041b:	48 8d b8 d8 52 00 00 	lea    0x52d8(%rax),%rdi
  4e0422:	44 8b 45 bc          	mov    -0x44(%rbp),%r8d
  4e0426:	48 8b 75 c0          	mov    -0x40(%rbp),%rsi
  4e042a:	48 8b 4d c8          	mov    -0x38(%rbp),%rcx
  4e042e:	8b 55 d0             	mov    -0x30(%rbp),%edx
  4e0431:	8b 45 d4             	mov    -0x2c(%rbp),%eax
  4e0434:	8b 5d 18             	mov    0x18(%rbp),%ebx
  4e0437:	89 5c 24 08          	mov    %ebx,0x8(%rsp)
  4e043b:	8b 5d 10             	mov    0x10(%rbp),%ebx
  4e043e:	89 1c 24             	mov    %ebx,(%rsp)
  4e0441:	45 89 c1             	mov    %r8d,%r9d
  4e0444:	49 89 f0             	mov    %rsi,%r8
  4e0447:	89 c6                	mov    %eax,%esi
  4e0449:	e8 b2 86 38 00       	call   868b00 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x2f8c6>
  4e044e:	48 83 c4 58          	add    $0x58,%rsp
  4e0452:	5b                   	pop    %rbx
  4e0453:	c9                   	leave
  4e0454:	c3                   	ret
  4e0455:	90                   	nop
  4e0456:	55                   	push   %rbp
  4e0457:	48 89 e5             	mov    %rsp,%rbp
  4e045a:	53                   	push   %rbx
  4e045b:	48 83 ec 28          	sub    $0x28,%rsp
  4e045f:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  4e0463:	48 89 75 e0          	mov    %rsi,-0x20(%rbp)
  4e0467:	48 89 55 d8          	mov    %rdx,-0x28(%rbp)
  4e046b:	89 4d d4             	mov    %ecx,-0x2c(%rbp)
  4e046e:	44 89 45 d0          	mov    %r8d,-0x30(%rbp)
  4e0472:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  4e0476:	48 8d 98 d8 52 00 00 	lea    0x52d8(%rax),%rbx
  4e047d:	8b 75 d0             	mov    -0x30(%rbp),%esi
  4e0480:	8b 4d d4             	mov    -0x2c(%rbp),%ecx
  4e0483:	48 8b 55 d8          	mov    -0x28(%rbp),%rdx
  4e0487:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  4e048b:	41 89 f1             	mov    %esi,%r9d
  4e048e:	41 89 c8             	mov    %ecx,%r8d
  4e0491:	b9 00 00 00 00       	mov    $0x0,%ecx
  4e0496:	48 89 c6             	mov    %rax,%rsi
  4e0499:	48 89 df             	mov    %rbx,%rdi
  4e049c:	e8 fd 90 38 00       	call   86959e <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x30364>
  4e04a1:	48 83 c4 28          	add    $0x28,%rsp
  4e04a5:	5b                   	pop    %rbx
  4e04a6:	c9                   	leave
  4e04a7:	c3                   	ret
  4e04a8:	55                   	push   %rbp
  4e04a9:	48 89 e5             	mov    %rsp,%rbp
  4e04ac:	53                   	push   %rbx
  4e04ad:	48 83 ec 28          	sub    $0x28,%rsp
  4e04b1:	48 89 7d d8          	mov    %rdi,-0x28(%rbp)
  4e04b5:	c7 45 e8 ff ff ff ff 	movl   $0xffffffff,-0x18(%rbp)
  4e04bc:	c7 45 ec 00 00 00 00 	movl   $0x0,-0x14(%rbp)
  4e04c3:	e9 9c 00 00 00       	jmp    4e0564 <KNpcTemplate::~KNpcTemplate()@@Base+0x7dba>
  4e04c8:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  4e04cc:	48 8d 88 10 04 00 00 	lea    0x410(%rax),%rcx
  4e04d3:	8b 45 ec             	mov    -0x14(%rbp),%eax
  4e04d6:	89 c2                	mov    %eax,%edx
  4e04d8:	be 00 00 00 00       	mov    $0x0,%esi
  4e04dd:	48 89 cf             	mov    %rcx,%rdi
  4e04e0:	e8 35 3b 26 00       	call   74401a <KSpecialAttribute::FUNC_COST_LINGLI_PER_SECOND(int, KNpc*, int)@@Base+0x14446>
  4e04e5:	89 45 e8             	mov    %eax,-0x18(%rbp)
  4e04e8:	83 7d e8 00          	cmpl   $0x0,-0x18(%rbp)
  4e04ec:	7e 72                	jle    4e0560 <KNpcTemplate::~KNpcTemplate()@@Base+0x7db6>
  4e04ee:	8b 45 e8             	mov    -0x18(%rbp),%eax
  4e04f1:	48 8b 4d d8          	mov    -0x28(%rbp),%rcx
  4e04f5:	48 63 d0             	movslq %eax,%rdx
  4e04f8:	48 89 d0             	mov    %rdx,%rax
  4e04fb:	48 c1 e0 02          	shl    $0x2,%rax
  4e04ff:	48 01 d0             	add    %rdx,%rax
  4e0502:	48 c1 e0 02          	shl    $0x2,%rax
  4e0506:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  4e050a:	48 05 40 06 00 00    	add    $0x640,%rax
  4e0510:	8b 40 10             	mov    0x10(%rax),%eax
  4e0513:	85 c0                	test   %eax,%eax
  4e0515:	7e 49                	jle    4e0560 <KNpcTemplate::~KNpcTemplate()@@Base+0x7db6>
  4e0517:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  4e051b:	48 8d 98 a8 03 00 00 	lea    0x3a8(%rax),%rbx
  4e0522:	8b 55 ec             	mov    -0x14(%rbp),%edx
  4e0525:	8b 45 e8             	mov    -0x18(%rbp),%eax
  4e0528:	b9 00 00 00 00       	mov    $0x0,%ecx
  4e052d:	89 c6                	mov    %eax,%esi
  4e052f:	48 89 df             	mov    %rbx,%rdi
  4e0532:	e8 0f 48 28 00       	call   764d46 <KSpecialAttribute::FUNC_COST_LINGLI_PER_SECOND(int, KNpc*, int)@@Base+0x35172>
  4e0537:	85 c0                	test   %eax,%eax
  4e0539:	0f 9f c0             	setg   %al
  4e053c:	84 c0                	test   %al,%al
  4e053e:	74 20                	je     4e0560 <KNpcTemplate::~KNpcTemplate()@@Base+0x7db6>
  4e0540:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  4e0544:	48 8d 98 a8 03 00 00 	lea    0x3a8(%rax),%rbx
  4e054b:	8b 55 ec             	mov    -0x14(%rbp),%edx
  4e054e:	8b 45 e8             	mov    -0x18(%rbp),%eax
  4e0551:	b9 00 00 00 00       	mov    $0x0,%ecx
  4e0556:	89 c6                	mov    %eax,%esi
  4e0558:	48 89 df             	mov    %rbx,%rdi
  4e055b:	e8 f2 46 28 00       	call   764c52 <KSpecialAttribute::FUNC_COST_LINGLI_PER_SECOND(int, KNpc*, int)@@Base+0x3507e>
