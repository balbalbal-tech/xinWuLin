
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

000000000086959e <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x30364>:
  86959e:	55                   	push   %rbp
  86959f:	48 89 e5             	mov    %rsp,%rbp
  8695a2:	48 83 ec 40          	sub    $0x40,%rsp
  8695a6:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  8695aa:	48 89 75 e0          	mov    %rsi,-0x20(%rbp)
  8695ae:	48 89 55 d8          	mov    %rdx,-0x28(%rbp)
  8695b2:	89 4d d4             	mov    %ecx,-0x2c(%rbp)
  8695b5:	44 89 45 d0          	mov    %r8d,-0x30(%rbp)
  8695b9:	44 89 4d cc          	mov    %r9d,-0x34(%rbp)
  8695bd:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  8695c1:	48 83 c0 08          	add    $0x8,%rax
  8695c5:	48 89 c7             	mov    %rax,%rdi
  8695c8:	e8 2b 72 00 00       	call   8707f8 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x375be>
  8695cd:	c7 45 f8 00 00 00 00 	movl   $0x0,-0x8(%rbp)
  8695d4:	e9 ee 00 00 00       	jmp    8696c7 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x3048d>
  8695d9:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  8695dd:	48 8d 48 08          	lea    0x8(%rax),%rcx
  8695e1:	48 8d 45 f0          	lea    -0x10(%rbp),%rax
  8695e5:	ba ff ff ff ff       	mov    $0xffffffff,%edx
  8695ea:	48 89 c6             	mov    %rax,%rsi
  8695ed:	48 89 cf             	mov    %rcx,%rdi
  8695f0:	e8 53 72 00 00       	call   870848 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x3760e>
  8695f5:	89 45 fc             	mov    %eax,-0x4(%rbp)
  8695f8:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  8695fc:	48 85 c0             	test   %rax,%rax
  8695ff:	0f 84 d3 00 00 00    	je     8696d8 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x3049e>
  869605:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  869609:	0f b7 00             	movzwl (%rax),%eax
  86960c:	66 85 c0             	test   %ax,%ax
  86960f:	0f 8e ad 00 00 00    	jle    8696c2 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x30488>
  869615:	83 7d d4 00          	cmpl   $0x0,-0x2c(%rbp)
  869619:	75 2a                	jne    869645 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x3040b>
  86961b:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  86961f:	8b 40 10             	mov    0x10(%rax),%eax
  869622:	83 f8 fe             	cmp    $0xfffffffe,%eax
  869625:	74 1e                	je     869645 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x3040b>
  869627:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  86962b:	8b 40 14             	mov    0x14(%rax),%eax
  86962e:	3b 45 d0             	cmp    -0x30(%rbp),%eax
  869631:	0f 85 8c 00 00 00    	jne    8696c3 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x30489>
  869637:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  86963b:	8b 50 08             	mov    0x8(%rax),%edx
  86963e:	8b 45 cc             	mov    -0x34(%rbp),%eax
  869641:	39 c2                	cmp    %eax,%edx
  869643:	75 7e                	jne    8696c3 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x30489>
  869645:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  869649:	8b 40 18             	mov    0x18(%rax),%eax
  86964c:	85 c0                	test   %eax,%eax
  86964e:	75 39                	jne    869689 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x3044f>
  869650:	48 83 7d e0 00       	cmpq   $0x0,-0x20(%rbp)
  869655:	74 6c                	je     8696c3 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x30489>
  869657:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  86965b:	8b 40 14             	mov    0x14(%rax),%eax
  86965e:	c1 e0 0a             	shl    $0xa,%eax
  869661:	8d 90 ff ff 00 00    	lea    0xffff(%rax),%edx
  869667:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  86966b:	8b 40 08             	mov    0x8(%rax),%eax
  86966e:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  869671:	48 8b 55 e0          	mov    -0x20(%rbp),%rdx
  869675:	89 c6                	mov    %eax,%esi
  869677:	48 8b 05 6a 33 62 01 	mov    0x162336a(%rip),%rax        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  86967e:	48 8d 78 38          	lea    0x38(%rax),%rdi
  869682:	e8 fb 74 ea ff       	call   710b82 <KBuySell::~KBuySell()@@Base+0x14838>
  869687:	eb 3a                	jmp    8696c3 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x30489>
  869689:	48 83 7d d8 00       	cmpq   $0x0,-0x28(%rbp)
  86968e:	74 33                	je     8696c3 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x30489>
  869690:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  869694:	8b 40 14             	mov    0x14(%rax),%eax
  869697:	c1 e0 0a             	shl    $0xa,%eax
  86969a:	8d 90 ff ff 00 00    	lea    0xffff(%rax),%edx
  8696a0:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  8696a4:	8b 40 08             	mov    0x8(%rax),%eax
  8696a7:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  8696aa:	48 8b 55 d8          	mov    -0x28(%rbp),%rdx
  8696ae:	89 c6                	mov    %eax,%esi
  8696b0:	48 8b 05 31 33 62 01 	mov    0x1623331(%rip),%rax        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  8696b7:	48 8d 78 38          	lea    0x38(%rax),%rdi
  8696bb:	e8 c2 74 ea ff       	call   710b82 <KBuySell::~KBuySell()@@Base+0x14838>
  8696c0:	eb 01                	jmp    8696c3 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x30489>
  8696c2:	90                   	nop
  8696c3:	83 45 f8 01          	addl   $0x1,-0x8(%rbp)
  8696c7:	83 7d f8 27          	cmpl   $0x27,-0x8(%rbp)
  8696cb:	0f 9e c0             	setle  %al
  8696ce:	84 c0                	test   %al,%al
  8696d0:	0f 85 03 ff ff ff    	jne    8695d9 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x3039f>
  8696d6:	eb 01                	jmp    8696d9 <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x3049f>
  8696d8:	90                   	nop
  8696d9:	c9                   	leave
  8696da:	c3                   	ret
