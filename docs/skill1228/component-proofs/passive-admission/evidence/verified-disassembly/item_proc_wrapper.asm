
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
