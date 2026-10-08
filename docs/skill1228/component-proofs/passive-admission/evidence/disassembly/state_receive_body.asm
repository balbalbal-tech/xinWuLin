
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000005c4904 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93036>:
  5c4904:	55                   	push   %rbp
  5c4905:	48 89 e5             	mov    %rsp,%rbp
  5c4908:	41 55                	push   %r13
  5c490a:	41 54                	push   %r12
  5c490c:	53                   	push   %rbx
  5c490d:	48 81 ec 08 02 00 00 	sub    $0x208,%rsp
  5c4914:	48 89 bd 58 fe ff ff 	mov    %rdi,-0x1a8(%rbp)
  5c491b:	89 b5 54 fe ff ff    	mov    %esi,-0x1ac(%rbp)
  5c4921:	48 89 95 48 fe ff ff 	mov    %rdx,-0x1b8(%rbp)
  5c4928:	48 89 8d 40 fe ff ff 	mov    %rcx,-0x1c0(%rbp)
  5c492f:	44 89 85 3c fe ff ff 	mov    %r8d,-0x1c4(%rbp)
  5c4936:	44 89 8d 38 fe ff ff 	mov    %r9d,-0x1c8(%rbp)
  5c493d:	48 8b 85 48 fe ff ff 	mov    -0x1b8(%rbp),%rax
  5c4944:	48 8b 00             	mov    (%rax),%rax
  5c4947:	48 83 c0 10          	add    $0x10,%rax
  5c494b:	48 8b 00             	mov    (%rax),%rax
  5c494e:	48 8b 95 48 fe ff ff 	mov    -0x1b8(%rbp),%rdx
  5c4955:	be 06 00 00 00       	mov    $0x6,%esi
  5c495a:	48 89 d7             	mov    %rdx,%rdi
  5c495d:	ff d0                	call   *%rax
  5c495f:	89 85 48 ff ff ff    	mov    %eax,-0xb8(%rbp)
  5c4965:	48 8b 45 20          	mov    0x20(%rbp),%rax
  5c4969:	0f b6 00             	movzbl (%rax),%eax
  5c496c:	83 f0 01             	xor    $0x1,%eax
  5c496f:	84 c0                	test   %al,%al
  5c4971:	0f 84 cb 13 00 00    	je     5c5d42 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94474>
  5c4977:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c497e:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c4984:	be 5f 01 00 00       	mov    $0x15f,%esi
  5c4989:	48 89 c7             	mov    %rax,%rdi
  5c498c:	e8 a9 fe f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c4991:	85 c0                	test   %eax,%eax
  5c4993:	7e 2b                	jle    5c49c0 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x930f2>
  5c4995:	83 bd 48 ff ff ff 00 	cmpl   $0x0,-0xb8(%rbp)
  5c499c:	78 22                	js     5c49c0 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x930f2>
  5c499e:	83 bd 48 ff ff ff 07 	cmpl   $0x7,-0xb8(%rbp)
  5c49a5:	7f 19                	jg     5c49c0 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x930f2>
  5c49a7:	83 bd 48 ff ff ff 03 	cmpl   $0x3,-0xb8(%rbp)
  5c49ae:	74 10                	je     5c49c0 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x930f2>
  5c49b0:	83 bd 48 ff ff ff 07 	cmpl   $0x7,-0xb8(%rbp)
  5c49b7:	74 07                	je     5c49c0 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x930f2>
  5c49b9:	b8 01 00 00 00       	mov    $0x1,%eax
  5c49be:	eb 05                	jmp    5c49c5 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x930f7>
  5c49c0:	b8 00 00 00 00       	mov    $0x0,%eax
  5c49c5:	84 c0                	test   %al,%al
  5c49c7:	74 6d                	je     5c4a36 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93168>
  5c49c9:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c49d0:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c49d6:	b9 01 00 00 00       	mov    $0x1,%ecx
  5c49db:	ba ff ff ff ff       	mov    $0xffffffff,%edx
  5c49e0:	be 5f 01 00 00       	mov    $0x15f,%esi
  5c49e5:	48 89 c7             	mov    %rax,%rdi
  5c49e8:	e8 f3 61 04 00       	call   60abe0 <BinSTree<KItemDropRateNode>::~BinSTree()@@Base+0xb64c>
  5c49ed:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c49f4:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c49fa:	be 5f 01 00 00       	mov    $0x15f,%esi
  5c49ff:	48 89 c7             	mov    %rax,%rdi
  5c4a02:	e8 33 fe f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c4a07:	85 c0                	test   %eax,%eax
  5c4a09:	0f 9e c0             	setle  %al
  5c4a0c:	84 c0                	test   %al,%al
  5c4a0e:	74 1a                	je     5c4a2a <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x9315c>
  5c4a10:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c4a17:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c4a1d:	be 57 01 00 00       	mov    $0x157,%esi
  5c4a22:	48 89 c7             	mov    %rax,%rdi
  5c4a25:	e8 6a 9d 04 00       	call   60e794 <BinSTree<KItemDropRateNode>::~BinSTree()@@Base+0xf200>
  5c4a2a:	48 8b 45 20          	mov    0x20(%rbp),%rax
  5c4a2e:	c6 00 01             	movb   $0x1,(%rax)
  5c4a31:	e9 0d 13 00 00       	jmp    5c5d43 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94475>
  5c4a36:	48 8b 85 48 fe ff ff 	mov    -0x1b8(%rbp),%rax
  5c4a3d:	48 8b 00             	mov    (%rax),%rax
  5c4a40:	48 83 c0 10          	add    $0x10,%rax
  5c4a44:	48 8b 00             	mov    (%rax),%rax
  5c4a47:	48 8b 95 48 fe ff ff 	mov    -0x1b8(%rbp),%rdx
  5c4a4e:	be 00 00 00 00       	mov    $0x0,%esi
  5c4a53:	48 89 d7             	mov    %rdx,%rdi
  5c4a56:	ff d0                	call   *%rax
  5c4a58:	89 85 4c ff ff ff    	mov    %eax,-0xb4(%rbp)
  5c4a5e:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c4a65:	48 89 c7             	mov    %rax,%rdi
  5c4a68:	e8 4f fe f0 ff       	call   4d48bc <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x15842>
  5c4a6d:	89 85 50 ff ff ff    	mov    %eax,-0xb0(%rbp)
  5c4a73:	48 8b 85 48 fe ff ff 	mov    -0x1b8(%rbp),%rax
  5c4a7a:	48 8b 00             	mov    (%rax),%rax
  5c4a7d:	48 83 c0 10          	add    $0x10,%rax
  5c4a81:	48 8b 00             	mov    (%rax),%rax
  5c4a84:	48 8b 95 48 fe ff ff 	mov    -0x1b8(%rbp),%rdx
  5c4a8b:	be 04 00 00 00       	mov    $0x4,%esi
  5c4a90:	48 89 d7             	mov    %rdx,%rdi
  5c4a93:	ff d0                	call   *%rax
  5c4a95:	89 85 54 ff ff ff    	mov    %eax,-0xac(%rbp)
  5c4a9b:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c4aa2:	48 89 c7             	mov    %rax,%rdi
  5c4aa5:	e8 ea b0 03 00       	call   5ffb94 <BinSTree<KItemDropRateNode>::~BinSTree()@@Base+0x600>
  5c4aaa:	48 89 85 58 ff ff ff 	mov    %rax,-0xa8(%rbp)
  5c4ab1:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c4ab8:	48 89 c7             	mov    %rax,%rdi
  5c4abb:	e8 d4 b0 03 00       	call   5ffb94 <BinSTree<KItemDropRateNode>::~BinSTree()@@Base+0x600>
  5c4ac0:	48 89 85 60 ff ff ff 	mov    %rax,-0xa0(%rbp)
  5c4ac7:	c7 85 6c ff ff ff 00 	movl   $0x0,-0x94(%rbp)
  5c4ace:	00 00 00 
  5c4ad1:	48 83 bd 58 ff ff ff 	cmpq   $0x0,-0xa8(%rbp)
  5c4ad8:	00 
  5c4ad9:	0f 84 f5 00 00 00    	je     5c4bd4 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93306>
  5c4adf:	c7 45 80 ff ff ff ff 	movl   $0xffffffff,-0x80(%rbp)
  5c4ae6:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5c4aed:	48 05 a8 03 00 00    	add    $0x3a8,%rax
  5c4af3:	be 02 00 00 00       	mov    $0x2,%esi
  5c4af8:	48 89 c7             	mov    %rax,%rdi
  5c4afb:	e8 7c 4e 1a 00       	call   76997c <KSpecialAttribute::FUNC_COST_LINGLI_PER_SECOND(int, KNpc*, int)@@Base+0x39da8>
  5c4b00:	89 45 84             	mov    %eax,-0x7c(%rbp)
  5c4b03:	83 7d 84 00          	cmpl   $0x0,-0x7c(%rbp)
  5c4b07:	7e 35                	jle    5c4b3e <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93270>
  5c4b09:	48 8b 05 b8 99 8c 01 	mov    0x18c99b8(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5c4b10:	48 8b 80 f8 a9 12 00 	mov    0x12a9f8(%rax),%rax
  5c4b17:	8b 55 84             	mov    -0x7c(%rbp),%edx
  5c4b1a:	89 d6                	mov    %edx,%esi
  5c4b1c:	48 89 c7             	mov    %rax,%rdi
  5c4b1f:	e8 5c f3 f2 ff       	call   4f3e80 <std::map<int, int, std::less<int>, std::allocator<std::pair<int const, int> > >::~map()@@Base+0xada>
  5c4b24:	48 89 45 88          	mov    %rax,-0x78(%rbp)
  5c4b28:	48 83 7d 88 00       	cmpq   $0x0,-0x78(%rbp)
  5c4b2d:	74 0f                	je     5c4b3e <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93270>
  5c4b2f:	48 8b 45 88          	mov    -0x78(%rbp),%rax
  5c4b33:	48 89 c7             	mov    %rax,%rdi
  5c4b36:	e8 4b 84 18 00       	call   74cf86 <KSpecialAttribute::FUNC_COST_LINGLI_PER_SECOND(int, KNpc*, int)@@Base+0x1d3b2>
  5c4b3b:	89 45 80             	mov    %eax,-0x80(%rbp)
  5c4b3e:	83 7d 80 ff          	cmpl   $0xffffffff,-0x80(%rbp)
  5c4b42:	0f 84 8c 00 00 00    	je     5c4bd4 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93306>
  5c4b48:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c4b4f:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c4b55:	be 49 00 00 00       	mov    $0x49,%esi
  5c4b5a:	48 89 c7             	mov    %rax,%rdi
  5c4b5d:	e8 d8 fc f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c4b62:	89 45 90             	mov    %eax,-0x70(%rbp)
  5c4b65:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c4b6c:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c4b72:	be 4a 00 00 00       	mov    $0x4a,%esi
  5c4b77:	48 89 c7             	mov    %rax,%rdi
  5c4b7a:	e8 bb fc f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c4b7f:	89 45 94             	mov    %eax,-0x6c(%rbp)
  5c4b82:	83 7d 94 00          	cmpl   $0x0,-0x6c(%rbp)
  5c4b86:	7e 4c                	jle    5c4bd4 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93306>
  5c4b88:	83 bd 48 ff ff ff 07 	cmpl   $0x7,-0xb8(%rbp)
  5c4b8f:	7e 43                	jle    5c4bd4 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93306>
  5c4b91:	83 bd 48 ff ff ff 0f 	cmpl   $0xf,-0xb8(%rbp)
  5c4b98:	7f 3a                	jg     5c4bd4 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93306>
  5c4b9a:	8b 45 80             	mov    -0x80(%rbp),%eax
  5c4b9d:	8b 55 90             	mov    -0x70(%rbp),%edx
  5c4ba0:	89 d3                	mov    %edx,%ebx
  5c4ba2:	89 c1                	mov    %eax,%ecx
  5c4ba4:	d3 fb                	sar    %cl,%ebx
  5c4ba6:	89 d8                	mov    %ebx,%eax
  5c4ba8:	83 e0 01             	and    $0x1,%eax
  5c4bab:	84 c0                	test   %al,%al
  5c4bad:	74 25                	je     5c4bd4 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93306>
  5c4baf:	8b 85 48 ff ff ff    	mov    -0xb8(%rbp),%eax
  5c4bb5:	83 e8 08             	sub    $0x8,%eax
  5c4bb8:	8b 55 94             	mov    -0x6c(%rbp),%edx
  5c4bbb:	89 d3                	mov    %edx,%ebx
  5c4bbd:	89 c1                	mov    %eax,%ecx
  5c4bbf:	d3 fb                	sar    %cl,%ebx
  5c4bc1:	89 d8                	mov    %ebx,%eax
  5c4bc3:	83 e0 01             	and    $0x1,%eax
  5c4bc6:	84 c0                	test   %al,%al
  5c4bc8:	74 0a                	je     5c4bd4 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93306>
  5c4bca:	c7 85 6c ff ff ff 01 	movl   $0x1,-0x94(%rbp)
  5c4bd1:	00 00 00 
  5c4bd4:	48 8b 85 48 fe ff ff 	mov    -0x1b8(%rbp),%rax
  5c4bdb:	b9 00 00 00 00       	mov    $0x0,%ecx
  5c4be0:	8b 55 10             	mov    0x10(%rbp),%edx
  5c4be3:	be 01 00 00 00       	mov    $0x1,%esi
  5c4be8:	48 89 c7             	mov    %rax,%rdi
  5c4beb:	e8 bc 23 01 00       	call   5d6fac <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa56de>
  5c4bf0:	48 89 85 70 ff ff ff 	mov    %rax,-0x90(%rbp)
  5c4bf7:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c4bfe:	8b 80 5c 01 00 00    	mov    0x15c(%rax),%eax
  5c4c04:	83 f8 05             	cmp    $0x5,%eax
  5c4c07:	75 07                	jne    5c4c10 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93342>
  5c4c09:	bb 14 00 00 00       	mov    $0x14,%ebx
  5c4c0e:	eb 05                	jmp    5c4c15 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93347>
  5c4c10:	bb 05 00 00 00       	mov    $0x5,%ebx
  5c4c15:	48 8b 85 48 fe ff ff 	mov    -0x1b8(%rbp),%rax
  5c4c1c:	48 8b 00             	mov    (%rax),%rax
  5c4c1f:	48 83 c0 10          	add    $0x10,%rax
  5c4c23:	48 8b 00             	mov    (%rax),%rax
  5c4c26:	48 8b 95 48 fe ff ff 	mov    -0x1b8(%rbp),%rdx
  5c4c2d:	be 00 00 00 00       	mov    $0x0,%esi
  5c4c32:	48 89 d7             	mov    %rdx,%rdi
  5c4c35:	ff d0                	call   *%rax
  5c4c37:	48 8b 95 58 fe ff ff 	mov    -0x1a8(%rbp),%rdx
  5c4c3e:	0f b7 92 d6 00 00 00 	movzwl 0xd6(%rdx),%edx
  5c4c45:	44 0f bf ca          	movswl %dx,%r9d
  5c4c49:	44 8b 85 38 fe ff ff 	mov    -0x1c8(%rbp),%r8d
  5c4c50:	8b 8d 3c fe ff ff    	mov    -0x1c4(%rbp),%ecx
  5c4c56:	8b 95 54 fe ff ff    	mov    -0x1ac(%rbp),%edx
  5c4c5c:	48 8b b5 70 ff ff ff 	mov    -0x90(%rbp),%rsi
  5c4c63:	48 8b bd 40 fe ff ff 	mov    -0x1c0(%rbp),%rdi
  5c4c6a:	c7 44 24 18 01 00 00 	movl   $0x1,0x18(%rsp)
  5c4c71:	00 
  5c4c72:	89 5c 24 10          	mov    %ebx,0x10(%rsp)
  5c4c76:	8b 5d 10             	mov    0x10(%rbp),%ebx
  5c4c79:	89 5c 24 08          	mov    %ebx,0x8(%rsp)
  5c4c7d:	89 04 24             	mov    %eax,(%rsp)
  5c4c80:	e8 eb 09 ff ff       	call   5b5670 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83da2>
  5c4c85:	83 bd 54 ff ff ff 10 	cmpl   $0x10,-0xac(%rbp)
  5c4c8c:	74 07                	je     5c4c95 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x933c7>
  5c4c8e:	c7 45 18 00 00 00 00 	movl   $0x0,0x18(%rbp)
  5c4c95:	48 8b 85 48 fe ff ff 	mov    -0x1b8(%rbp),%rax
  5c4c9c:	48 8b 00             	mov    (%rax),%rax
  5c4c9f:	48 83 c0 20          	add    $0x20,%rax
  5c4ca3:	48 8b 00             	mov    (%rax),%rax
  5c4ca6:	48 8b 95 40 fe ff ff 	mov    -0x1c0(%rbp),%rdx
  5c4cad:	48 8b 9d 48 fe ff ff 	mov    -0x1b8(%rbp),%rbx
  5c4cb4:	48 89 d1             	mov    %rdx,%rcx
  5c4cb7:	8b 55 10             	mov    0x10(%rbp),%edx
  5c4cba:	be 14 00 00 00       	mov    $0x14,%esi
  5c4cbf:	48 89 df             	mov    %rbx,%rdi
  5c4cc2:	ff d0                	call   *%rax
  5c4cc4:	89 c2                	mov    %eax,%edx
  5c4cc6:	89 d0                	mov    %edx,%eax
  5c4cc8:	c1 e0 03             	shl    $0x3,%eax
  5c4ccb:	01 d0                	add    %edx,%eax
  5c4ccd:	01 c0                	add    %eax,%eax
  5c4ccf:	89 85 2c ff ff ff    	mov    %eax,-0xd4(%rbp)
  5c4cd5:	c6 85 7b ff ff ff 00 	movb   $0x0,-0x85(%rbp)
  5c4cdc:	c7 85 7c ff ff ff 00 	movl   $0x0,-0x84(%rbp)
  5c4ce3:	00 00 00 
  5c4ce6:	c7 45 98 00 00 00 00 	movl   $0x0,-0x68(%rbp)
  5c4ced:	e9 c6 0b 00 00       	jmp    5c58b8 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93fea>
  5c4cf2:	8b 45 98             	mov    -0x68(%rbp),%eax
  5c4cf5:	48 63 d0             	movslq %eax,%rdx
  5c4cf8:	48 89 d0             	mov    %rdx,%rax
  5c4cfb:	48 c1 e0 03          	shl    $0x3,%rax
  5c4cff:	48 01 d0             	add    %rdx,%rax
  5c4d02:	48 c1 e0 03          	shl    $0x3,%rax
  5c4d06:	48 03 85 70 ff ff ff 	add    -0x90(%rbp),%rax
  5c4d0d:	8b 40 40             	mov    0x40(%rax),%eax
  5c4d10:	89 45 9c             	mov    %eax,-0x64(%rbp)
  5c4d13:	83 bd 6c ff ff ff 00 	cmpl   $0x0,-0x94(%rbp)
  5c4d1a:	74 3d                	je     5c4d59 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x9348b>
  5c4d1c:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c4d23:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c4d29:	be 4c 00 00 00       	mov    $0x4c,%esi
  5c4d2e:	48                   	rex.W
  5c4d2f:	89                   	.byte 0x89
