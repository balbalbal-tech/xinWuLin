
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
  5c4d2e:	48 89 c7             	mov    %rax,%rdi
  5c4d31:	e8 04 fb f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c4d36:	83 c0 64             	add    $0x64,%eax
  5c4d39:	89 c1                	mov    %eax,%ecx
  5c4d3b:	0f af 4d 9c          	imul   -0x64(%rbp),%ecx
  5c4d3f:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  5c4d44:	89 c8                	mov    %ecx,%eax
  5c4d46:	f7 ea                	imul   %edx
  5c4d48:	c1 fa 05             	sar    $0x5,%edx
  5c4d4b:	89 c8                	mov    %ecx,%eax
  5c4d4d:	c1 f8 1f             	sar    $0x1f,%eax
  5c4d50:	89 d1                	mov    %edx,%ecx
  5c4d52:	29 c1                	sub    %eax,%ecx
  5c4d54:	89 c8                	mov    %ecx,%eax
  5c4d56:	89 45 9c             	mov    %eax,-0x64(%rbp)
  5c4d59:	48 8b 85 48 fe ff ff 	mov    -0x1b8(%rbp),%rax
  5c4d60:	48 8b 00             	mov    (%rax),%rax
  5c4d63:	48 83 c0 10          	add    $0x10,%rax
  5c4d67:	48 8b 00             	mov    (%rax),%rax
  5c4d6a:	48 8b 95 48 fe ff ff 	mov    -0x1b8(%rbp),%rdx
  5c4d71:	be 0b 00 00 00       	mov    $0xb,%esi
  5c4d76:	48 89 d7             	mov    %rdx,%rdi
  5c4d79:	ff d0                	call   *%rax
  5c4d7b:	25 00 01 00 00       	and    $0x100,%eax
  5c4d80:	85 c0                	test   %eax,%eax
  5c4d82:	74 55                	je     5c4dd9 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x9350b>
  5c4d84:	48 8b 85 48 fe ff ff 	mov    -0x1b8(%rbp),%rax
  5c4d8b:	48 8b 00             	mov    (%rax),%rax
  5c4d8e:	48 83 c0 10          	add    $0x10,%rax
  5c4d92:	48 8b 00             	mov    (%rax),%rax
  5c4d95:	48 8b 95 48 fe ff ff 	mov    -0x1b8(%rbp),%rdx
  5c4d9c:	be 06 00 00 00       	mov    $0x6,%esi
  5c4da1:	48 89 d7             	mov    %rdx,%rdi
  5c4da4:	ff d0                	call   *%rax
  5c4da6:	83 f8 08             	cmp    $0x8,%eax
  5c4da9:	7e 2e                	jle    5c4dd9 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x9350b>
  5c4dab:	48 8b 85 48 fe ff ff 	mov    -0x1b8(%rbp),%rax
  5c4db2:	48 8b 00             	mov    (%rax),%rax
  5c4db5:	48 83 c0 10          	add    $0x10,%rax
  5c4db9:	48 8b 00             	mov    (%rax),%rax
  5c4dbc:	48 8b 95 48 fe ff ff 	mov    -0x1b8(%rbp),%rdx
  5c4dc3:	be 06 00 00 00       	mov    $0x6,%esi
  5c4dc8:	48 89 d7             	mov    %rdx,%rdi
  5c4dcb:	ff d0                	call   *%rax
  5c4dcd:	83 f8 0d             	cmp    $0xd,%eax
  5c4dd0:	7f 07                	jg     5c4dd9 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x9350b>
  5c4dd2:	b8 01 00 00 00       	mov    $0x1,%eax
  5c4dd7:	eb 05                	jmp    5c4dde <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93510>
  5c4dd9:	b8 00 00 00 00       	mov    $0x0,%eax
  5c4dde:	84 c0                	test   %al,%al
  5c4de0:	74 1d                	je     5c4dff <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93531>
  5c4de2:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c4de9:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c4def:	be ec 00 00 00       	mov    $0xec,%esi
  5c4df4:	48 89 c7             	mov    %rax,%rdi
  5c4df7:	e8 3e fa f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c4dfc:	01 45 9c             	add    %eax,-0x64(%rbp)
  5c4dff:	8b 45 98             	mov    -0x68(%rbp),%eax
  5c4e02:	48 63 d0             	movslq %eax,%rdx
  5c4e05:	48 89 d0             	mov    %rdx,%rax
  5c4e08:	48 c1 e0 03          	shl    $0x3,%rax
  5c4e0c:	48 01 d0             	add    %rdx,%rax
  5c4e0f:	48 c1 e0 03          	shl    $0x3,%rax
  5c4e13:	48 03 85 70 ff ff ff 	add    -0x90(%rbp),%rax
  5c4e1a:	8b 40 3c             	mov    0x3c(%rax),%eax
  5c4e1d:	85 c0                	test   %eax,%eax
  5c4e1f:	75 23                	jne    5c4e44 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93576>
  5c4e21:	8b 45 9c             	mov    -0x64(%rbp),%eax
  5c4e24:	89 c7                	mov    %eax,%edi
  5c4e26:	e8 d5 fb f0 ff       	call   4d4a00 <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x15986>
  5c4e2b:	85 c0                	test   %eax,%eax
  5c4e2d:	0f 94 c0             	sete   %al
  5c4e30:	84 c0                	test   %al,%al
  5c4e32:	0f 85 96 0a 00 00    	jne    5c58ce <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94000>
  5c4e38:	c6 85 7b ff ff ff 01 	movb   $0x1,-0x85(%rbp)
  5c4e3f:	e9 70 0a 00 00       	jmp    5c58b4 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93fe6>
  5c4e44:	0f b6 85 7b ff ff ff 	movzbl -0x85(%rbp),%eax
  5c4e4b:	83 f0 01             	xor    $0x1,%eax
  5c4e4e:	84 c0                	test   %al,%al
  5c4e50:	74 17                	je     5c4e69 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x9359b>
  5c4e52:	8b 45 9c             	mov    -0x64(%rbp),%eax
  5c4e55:	89 c7                	mov    %eax,%edi
  5c4e57:	e8 a4 fb f0 ff       	call   4d4a00 <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x15986>
  5c4e5c:	85 c0                	test   %eax,%eax
  5c4e5e:	0f 94 c0             	sete   %al
  5c4e61:	84 c0                	test   %al,%al
  5c4e63:	0f 85 47 0a 00 00    	jne    5c58b0 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93fe2>
  5c4e69:	8b 45 98             	mov    -0x68(%rbp),%eax
  5c4e6c:	48 63 d0             	movslq %eax,%rdx
  5c4e6f:	48 89 d0             	mov    %rdx,%rax
  5c4e72:	48 c1 e0 03          	shl    $0x3,%rax
  5c4e76:	48 01 d0             	add    %rdx,%rax
  5c4e79:	48 c1 e0 03          	shl    $0x3,%rax
  5c4e7d:	48 03 85 70 ff ff ff 	add    -0x90(%rbp),%rax
  5c4e84:	8b 40 3c             	mov    0x3c(%rax),%eax
  5c4e87:	89 45 a0             	mov    %eax,-0x60(%rbp)
  5c4e8a:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c4e91:	8b 80 5c 01 00 00    	mov    0x15c(%rax),%eax
  5c4e97:	83 f8 03             	cmp    $0x3,%eax
  5c4e9a:	75 0d                	jne    5c4ea9 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x935db>
  5c4e9c:	81 7d a0 a0 00 00 00 	cmpl   $0xa0,-0x60(%rbp)
  5c4ea3:	0f 85 0a 0a 00 00    	jne    5c58b3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93fe5>
  5c4ea9:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c4eaf:	8b 55 a0             	mov    -0x60(%rbp),%edx
  5c4eb2:	48 98                	cltq
  5c4eb4:	66 89 94 c5 60 fe ff 	mov    %dx,-0x1a0(%rbp,%rax,8)
  5c4ebb:	ff 
  5c4ebc:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c4ec3:	48 05 20 0b 00 00    	add    $0xb20,%rax
  5c4ec9:	48 89 c7             	mov    %rax,%rdi
  5c4ecc:	e8 c3 32 01 00       	call   5d8194 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa68c6>
  5c4ed1:	83 f0 01             	xor    $0x1,%eax
  5c4ed4:	84 c0                	test   %al,%al
  5c4ed6:	0f 84 13 01 00 00    	je     5c4fef <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93721>
  5c4edc:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c4ee3:	48 89 c7             	mov    %rax,%rdi
  5c4ee6:	e8 df 4f ef ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5c4eeb:	89 85 10 ff ff ff    	mov    %eax,-0xf0(%rbp)
  5c4ef1:	8b 85 4c ff ff ff    	mov    -0xb4(%rbp),%eax
  5c4ef7:	89 85 14 ff ff ff    	mov    %eax,-0xec(%rbp)
  5c4efd:	8b 45 98             	mov    -0x68(%rbp),%eax
  5c4f00:	89 85 18 ff ff ff    	mov    %eax,-0xe8(%rbp)
  5c4f06:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c4f0d:	48 8d 90 20 0b 00 00 	lea    0xb20(%rax),%rdx
  5c4f14:	48 8d 85 10 ff ff ff 	lea    -0xf0(%rbp),%rax
  5c4f1b:	48 89 c6             	mov    %rax,%rsi
  5c4f1e:	48 89 d7             	mov    %rdx,%rdi
  5c4f21:	e8 88 32 01 00       	call   5d81ae <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa68e0>
  5c4f26:	48 89 85 00 ff ff ff 	mov    %rax,-0x100(%rbp)
  5c4f2d:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c4f34:	48 05 20 0b 00 00    	add    $0xb20,%rax
  5c4f3a:	48 89 c7             	mov    %rax,%rdi
  5c4f3d:	e8 92 32 01 00       	call   5d81d4 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa6906>
  5c4f42:	48 89 85 30 ff ff ff 	mov    %rax,-0xd0(%rbp)
  5c4f49:	48 8d 95 30 ff ff ff 	lea    -0xd0(%rbp),%rdx
  5c4f50:	48 8d 85 00 ff ff ff 	lea    -0x100(%rbp),%rax
  5c4f57:	48 89 d6             	mov    %rdx,%rsi
  5c4f5a:	48 89 c7             	mov    %rax,%rdi
  5c4f5d:	e8 8c 32 01 00       	call   5d81ee <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa6920>
  5c4f62:	84 c0                	test   %al,%al
  5c4f64:	0f 84 85 00 00 00    	je     5c4fef <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93721>
  5c4f6a:	8b 45 98             	mov    -0x68(%rbp),%eax
  5c4f6d:	48 63 d0             	movslq %eax,%rdx
  5c4f70:	48 89 d0             	mov    %rdx,%rax
  5c4f73:	48 c1 e0 03          	shl    $0x3,%rax
  5c4f77:	48 01 d0             	add    %rdx,%rax
  5c4f7a:	48 c1 e0 03          	shl    $0x3,%rax
  5c4f7e:	48 89 c3             	mov    %rax,%rbx
  5c4f81:	48 03 9d 70 ff ff ff 	add    -0x90(%rbp),%rbx
  5c4f88:	8b 45 98             	mov    -0x68(%rbp),%eax
  5c4f8b:	48 63 d0             	movslq %eax,%rdx
  5c4f8e:	48 89 d0             	mov    %rdx,%rax
  5c4f91:	48 c1 e0 03          	shl    $0x3,%rax
  5c4f95:	48 01 d0             	add    %rdx,%rax
  5c4f98:	48 c1 e0 03          	shl    $0x3,%rax
  5c4f9c:	48 03 85 70 ff ff ff 	add    -0x90(%rbp),%rax
  5c4fa3:	44 8b 60 44          	mov    0x44(%rax),%r12d
  5c4fa7:	48 8d 85 00 ff ff ff 	lea    -0x100(%rbp),%rax
  5c4fae:	48 89 c7             	mov    %rax,%rdi
  5c4fb1:	e8 5a 32 01 00       	call   5d8210 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa6942>
  5c4fb6:	44 8b 68 0c          	mov    0xc(%rax),%r13d
  5c4fba:	48 8d 85 00 ff ff ff 	lea    -0x100(%rbp),%rax
  5c4fc1:	48 89 c7             	mov    %rax,%rdi
  5c4fc4:	e8 47 32 01 00       	call   5d8210 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa6942>
  5c4fc9:	8b 40 10             	mov    0x10(%rax),%eax
  5c4fcc:	41 0f af c5          	imul   %r13d,%eax
  5c4fd0:	41 8d 04 04          	lea    (%r12,%rax,1),%eax
  5c4fd4:	89 43 44             	mov    %eax,0x44(%rbx)
  5c4fd7:	48 8d 85 00 ff ff ff 	lea    -0x100(%rbp),%rax
  5c4fde:	48 89 c7             	mov    %rax,%rdi
  5c4fe1:	e8 2a 32 01 00       	call   5d8210 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa6942>
  5c4fe6:	8b 50 10             	mov    0x10(%rax),%edx
  5c4fe9:	83 c2 01             	add    $0x1,%edx
  5c4fec:	89 50 10             	mov    %edx,0x10(%rax)
  5c4fef:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c4ff5:	48 98                	cltq
  5c4ff7:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c4ffe:	ff 
  5c4fff:	66 83 f8 63          	cmp    $0x63,%ax
  5c5003:	0f 84 9a 02 00 00    	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c5009:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c500f:	48 98                	cltq
  5c5011:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c5018:	ff 
  5c5019:	66 3d 54 01          	cmp    $0x154,%ax
  5c501d:	0f 84 80 02 00 00    	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c5023:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c5029:	48 98                	cltq
  5c502b:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c5032:	ff 
  5c5033:	66 3d 55 01          	cmp    $0x155,%ax
  5c5037:	0f 84 66 02 00 00    	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c503d:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c5043:	48 98                	cltq
  5c5045:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c504c:	ff 
  5c504d:	66 3d 2c 01          	cmp    $0x12c,%ax
  5c5051:	0f 84 4c 02 00 00    	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c5057:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c505d:	48 98                	cltq
  5c505f:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c5066:	ff 
  5c5067:	66 3d 58 01          	cmp    $0x158,%ax
  5c506b:	0f 84 32 02 00 00    	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c5071:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c5077:	48 98                	cltq
  5c5079:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c5080:	ff 
  5c5081:	66 3d 31 01          	cmp    $0x131,%ax
  5c5085:	0f 84 18 02 00 00    	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c508b:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c5091:	48 98                	cltq
  5c5093:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c509a:	ff 
  5c509b:	66 3d 62 01          	cmp    $0x162,%ax
  5c509f:	0f 84 fe 01 00 00    	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c50a5:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c50ab:	48 98                	cltq
  5c50ad:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c50b4:	ff 
  5c50b5:	66 3d 65 01          	cmp    $0x165,%ax
  5c50b9:	0f 84 e4 01 00 00    	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c50bf:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c50c5:	48 98                	cltq
  5c50c7:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c50ce:	ff 
  5c50cf:	66 3d 69 01          	cmp    $0x169,%ax
  5c50d3:	0f 84 ca 01 00 00    	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c50d9:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c50df:	48 98                	cltq
  5c50e1:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c50e8:	ff 
  5c50e9:	66 3d 70 01          	cmp    $0x170,%ax
  5c50ed:	0f 84 b0 01 00 00    	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c50f3:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c50f9:	48 98                	cltq
  5c50fb:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c5102:	ff 
  5c5103:	66 3d 71 01          	cmp    $0x171,%ax
  5c5107:	0f 84 96 01 00 00    	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c510d:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c5113:	48 98                	cltq
  5c5115:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c511c:	ff 
  5c511d:	66 3d 97 01          	cmp    $0x197,%ax
  5c5121:	0f 84 7c 01 00 00    	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c5127:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c512d:	48 98                	cltq
  5c512f:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c5136:	ff 
  5c5137:	66 3d a3 01          	cmp    $0x1a3,%ax
  5c513b:	0f 84 62 01 00 00    	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c5141:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c5147:	48 98                	cltq
  5c5149:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c5150:	ff 
  5c5151:	66 3d a4 01          	cmp    $0x1a4,%ax
  5c5155:	0f 84 48 01 00 00    	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c515b:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c5161:	48 98                	cltq
  5c5163:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c516a:	ff 
  5c516b:	66 3d 3d 01          	cmp    $0x13d,%ax
  5c516f:	7e 1a                	jle    5c518b <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x938bd>
  5c5171:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c5177:	48 98                	cltq
  5c5179:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c5180:	ff 
  5c5181:	66 3d 45 01          	cmp    $0x145,%ax
  5c5185:	0f 8e 18 01 00 00    	jle    5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c518b:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c5191:	48 98                	cltq
  5c5193:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c519a:	ff 
  5c519b:	66 3d 45 01          	cmp    $0x145,%ax
  5c519f:	7e 1a                	jle    5c51bb <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x938ed>
  5c51a1:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c51a7:	48 98                	cltq
  5c51a9:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c51b0:	ff 
  5c51b1:	66 3d 4a 01          	cmp    $0x14a,%ax
  5c51b5:	0f 8e e8 00 00 00    	jle    5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c51bb:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c51c1:	48 98                	cltq
  5c51c3:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c51ca:	ff 
  5c51cb:	66 3d 3c 02          	cmp    $0x23c,%ax
  5c51cf:	0f 84 ce 00 00 00    	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c51d5:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c51db:	48 98                	cltq
  5c51dd:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c51e4:	ff 
  5c51e5:	66 3d 4a 01          	cmp    $0x14a,%ax
  5c51e9:	7e 1a                	jle    5c5205 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93937>
  5c51eb:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c51f1:	48 98                	cltq
  5c51f3:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c51fa:	ff 
  5c51fb:	66 3d 4f 01          	cmp    $0x14f,%ax
  5c51ff:	0f 8e 9e 00 00 00    	jle    5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c5205:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c520b:	48 98                	cltq
  5c520d:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c5214:	ff 
  5c5215:	66 3d af 01          	cmp    $0x1af,%ax
  5c5219:	0f 84 84 00 00 00    	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c521f:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c5225:	48 98                	cltq
  5c5227:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c522e:	ff 
  5c522f:	66 3d b0 01          	cmp    $0x1b0,%ax
  5c5233:	74 6e                	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c5235:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c523b:	48 98                	cltq
  5c523d:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c5244:	ff 
  5c5245:	66 3d b3 01          	cmp    $0x1b3,%ax
  5c5249:	74 58                	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c524b:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c5251:	48 98                	cltq
  5c5253:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c525a:	ff 
  5c525b:	66 3d b7 01          	cmp    $0x1b7,%ax
  5c525f:	74 42                	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c5261:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c5267:	48 98                	cltq
  5c5269:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c5270:	ff 
  5c5271:	66 3d b8 01          	cmp    $0x1b8,%ax
  5c5275:	74 2c                	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c5277:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c527d:	48 98                	cltq
  5c527f:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c5286:	ff 
  5c5287:	66 3d b4 01          	cmp    $0x1b4,%ax
  5c528b:	74 16                	je     5c52a3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x939d5>
  5c528d:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c5293:	48 98                	cltq
  5c5295:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c529c:	ff 
  5c529d:	66 3d bf 01          	cmp    $0x1bf,%ax
  5c52a1:	75 33                	jne    5c52d6 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93a08>
  5c52a3:	8b 8d 7c ff ff ff    	mov    -0x84(%rbp),%ecx
  5c52a9:	8b 45 98             	mov    -0x68(%rbp),%eax
  5c52ac:	48 63 d0             	movslq %eax,%rdx
  5c52af:	48 89 d0             	mov    %rdx,%rax
  5c52b2:	48 c1 e0 03          	shl    $0x3,%rax
  5c52b6:	48 01 d0             	add    %rdx,%rax
  5c52b9:	48 c1 e0 03          	shl    $0x3,%rax
  5c52bd:	48 03 85 70 ff ff ff 	add    -0x90(%rbp),%rax
  5c52c4:	8b 50 44             	mov    0x44(%rax),%edx
  5c52c7:	48 63 c1             	movslq %ecx,%rax
  5c52ca:	89 94 c5 64 fe ff ff 	mov    %edx,-0x19c(%rbp,%rax,8)
  5c52d1:	e9 fc 01 00 00       	jmp    5c54d2 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93c04>
  5c52d6:	48 8b 85 48 fe ff ff 	mov    -0x1b8(%rbp),%rax
  5c52dd:	48 8b 00             	mov    (%rax),%rax
  5c52e0:	48 83 c0 10          	add    $0x10,%rax
  5c52e4:	48 8b 00             	mov    (%rax),%rax
  5c52e7:	48 8b 95 48 fe ff ff 	mov    -0x1b8(%rbp),%rdx
  5c52ee:	be 06 00 00 00       	mov    $0x6,%esi
  5c52f3:	48 89 d7             	mov    %rdx,%rdi
  5c52f6:	ff d0                	call   *%rax
  5c52f8:	89 45 a4             	mov    %eax,-0x5c(%rbp)
  5c52fb:	83 7d a4 08          	cmpl   $0x8,-0x5c(%rbp)
  5c52ff:	74 06                	je     5c5307 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93a39>
  5c5301:	83 7d a4 09          	cmpl   $0x9,-0x5c(%rbp)
  5c5305:	75 6d                	jne    5c5374 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93aa6>
  5c5307:	8b 9d 7c ff ff ff    	mov    -0x84(%rbp),%ebx
  5c530d:	8b 45 98             	mov    -0x68(%rbp),%eax
  5c5310:	48 63 d0             	movslq %eax,%rdx
  5c5313:	48 89 d0             	mov    %rdx,%rax
  5c5316:	48 c1 e0 03          	shl    $0x3,%rax
  5c531a:	48 01 d0             	add    %rdx,%rax
  5c531d:	48 c1 e0 03          	shl    $0x3,%rax
  5c5321:	48 03 85 70 ff ff ff 	add    -0x90(%rbp),%rax
  5c5328:	44 8b 60 44          	mov    0x44(%rax),%r12d
  5c532c:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c5333:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c5339:	be 4e 00 00 00       	mov    $0x4e,%esi
  5c533e:	48 89 c7             	mov    %rax,%rdi
  5c5341:	e8 f4 f4 f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c5346:	83 c0 64             	add    $0x64,%eax
  5c5349:	2b 45 18             	sub    0x18(%rbp),%eax
  5c534c:	44 89 e1             	mov    %r12d,%ecx
  5c534f:	0f af c8             	imul   %eax,%ecx
  5c5352:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  5c5357:	89 c8                	mov    %ecx,%eax
  5c5359:	f7 ea                	imul   %edx
  5c535b:	c1 fa 05             	sar    $0x5,%edx
  5c535e:	89 c8                	mov    %ecx,%eax
  5c5360:	c1 f8 1f             	sar    $0x1f,%eax
  5c5363:	29 c2                	sub    %eax,%edx
  5c5365:	48 63 c3             	movslq %ebx,%rax
  5c5368:	89 94 c5 64 fe ff ff 	mov    %edx,-0x19c(%rbp,%rax,8)
  5c536f:	e9 5e 01 00 00       	jmp    5c54d2 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93c04>
  5c5374:	83 7d a4 0a          	cmpl   $0xa,-0x5c(%rbp)
  5c5378:	74 06                	je     5c5380 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93ab2>
  5c537a:	83 7d a4 0b          	cmpl   $0xb,-0x5c(%rbp)
  5c537e:	75 6d                	jne    5c53ed <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93b1f>
  5c5380:	8b 9d 7c ff ff ff    	mov    -0x84(%rbp),%ebx
  5c5386:	8b 45 98             	mov    -0x68(%rbp),%eax
  5c5389:	48 63 d0             	movslq %eax,%rdx
  5c538c:	48 89 d0             	mov    %rdx,%rax
  5c538f:	48 c1 e0 03          	shl    $0x3,%rax
  5c5393:	48 01 d0             	add    %rdx,%rax
  5c5396:	48 c1 e0 03          	shl    $0x3,%rax
  5c539a:	48 03 85 70 ff ff ff 	add    -0x90(%rbp),%rax
  5c53a1:	44 8b 60 44          	mov    0x44(%rax),%r12d
  5c53a5:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c53ac:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c53b2:	be 4f 00 00 00       	mov    $0x4f,%esi
  5c53b7:	48 89 c7             	mov    %rax,%rdi
  5c53ba:	e8 7b f4 f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c53bf:	83 c0 64             	add    $0x64,%eax
  5c53c2:	2b 45 18             	sub    0x18(%rbp),%eax
  5c53c5:	44 89 e1             	mov    %r12d,%ecx
  5c53c8:	0f af c8             	imul   %eax,%ecx
  5c53cb:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  5c53d0:	89 c8                	mov    %ecx,%eax
  5c53d2:	f7 ea                	imul   %edx
  5c53d4:	c1 fa 05             	sar    $0x5,%edx
  5c53d7:	89 c8                	mov    %ecx,%eax
  5c53d9:	c1 f8 1f             	sar    $0x1f,%eax
  5c53dc:	29 c2                	sub    %eax,%edx
  5c53de:	48 63 c3             	movslq %ebx,%rax
  5c53e1:	89 94 c5 64 fe ff ff 	mov    %edx,-0x19c(%rbp,%rax,8)
  5c53e8:	e9 e5 00 00 00       	jmp    5c54d2 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93c04>
  5c53ed:	83 7d a4 0c          	cmpl   $0xc,-0x5c(%rbp)
  5c53f1:	74 06                	je     5c53f9 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93b2b>
  5c53f3:	83 7d a4 0d          	cmpl   $0xd,-0x5c(%rbp)
  5c53f7:	75 6a                	jne    5c5463 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93b95>
  5c53f9:	8b 9d 7c ff ff ff    	mov    -0x84(%rbp),%ebx
  5c53ff:	8b 45 98             	mov    -0x68(%rbp),%eax
  5c5402:	48 63 d0             	movslq %eax,%rdx
  5c5405:	48 89 d0             	mov    %rdx,%rax
  5c5408:	48 c1 e0 03          	shl    $0x3,%rax
  5c540c:	48 01 d0             	add    %rdx,%rax
  5c540f:	48 c1 e0 03          	shl    $0x3,%rax
  5c5413:	48 03 85 70 ff ff ff 	add    -0x90(%rbp),%rax
  5c541a:	44 8b 60 44          	mov    0x44(%rax),%r12d
  5c541e:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c5425:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c542b:	be 4b 00 00 00       	mov    $0x4b,%esi
  5c5430:	48 89 c7             	mov    %rax,%rdi
  5c5433:	e8 02 f4 f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c5438:	83 c0 64             	add    $0x64,%eax
  5c543b:	2b 45 18             	sub    0x18(%rbp),%eax
  5c543e:	44 89 e1             	mov    %r12d,%ecx
  5c5441:	0f af c8             	imul   %eax,%ecx
  5c5444:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  5c5449:	89 c8                	mov    %ecx,%eax
  5c544b:	f7 ea                	imul   %edx
  5c544d:	c1 fa 05             	sar    $0x5,%edx
  5c5450:	89 c8                	mov    %ecx,%eax
  5c5452:	c1 f8 1f             	sar    $0x1f,%eax
  5c5455:	29 c2                	sub    %eax,%edx
  5c5457:	48 63 c3             	movslq %ebx,%rax
  5c545a:	89 94 c5 64 fe ff ff 	mov    %edx,-0x19c(%rbp,%rax,8)
  5c5461:	eb 6f                	jmp    5c54d2 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93c04>
  5c5463:	8b 9d 7c ff ff ff    	mov    -0x84(%rbp),%ebx
  5c5469:	8b 45 98             	mov    -0x68(%rbp),%eax
  5c546c:	48 63 d0             	movslq %eax,%rdx
  5c546f:	48 89 d0             	mov    %rdx,%rax
  5c5472:	48 c1 e0 03          	shl    $0x3,%rax
  5c5476:	48 01 d0             	add    %rdx,%rax
  5c5479:	48 c1 e0 03          	shl    $0x3,%rax
  5c547d:	48 03 85 70 ff ff ff 	add    -0x90(%rbp),%rax
  5c5484:	8b 40 44             	mov    0x44(%rax),%eax
  5c5487:	48 63 d0             	movslq %eax,%rdx
  5c548a:	b8 64 00 00 00       	mov    $0x64,%eax
  5c548f:	2b 45 18             	sub    0x18(%rbp),%eax
  5c5492:	48 98                	cltq
  5c5494:	48 89 d1             	mov    %rdx,%rcx
  5c5497:	48 0f af c8          	imul   %rax,%rcx
  5c549b:	48 ba 0b d7 a3 70 3d 	movabs $0xa3d70a3d70a3d70b,%rdx
  5c54a2:	0a d7 a3 
  5c54a5:	48 89 c8             	mov    %rcx,%rax
  5c54a8:	48 f7 ea             	imul   %rdx
  5c54ab:	48 8d 04 0a          	lea    (%rdx,%rcx,1),%rax
  5c54af:	48 89 c2             	mov    %rax,%rdx
  5c54b2:	48 c1 fa 06          	sar    $0x6,%rdx
  5c54b6:	48 89 c8             	mov    %rcx,%rax
  5c54b9:	48 c1 f8 3f          	sar    $0x3f,%rax
  5c54bd:	48 89 d1             	mov    %rdx,%rcx
  5c54c0:	48 29 c1             	sub    %rax,%rcx
  5c54c3:	48 89 c8             	mov    %rcx,%rax
  5c54c6:	89 c2                	mov    %eax,%edx
  5c54c8:	48 63 c3             	movslq %ebx,%rax
  5c54cb:	89 94 c5 64 fe ff ff 	mov    %edx,-0x19c(%rbp,%rax,8)
  5c54d2:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c54d8:	48 98                	cltq
  5c54da:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c54e1:	ff 
  5c54e2:	66 3d a0 00          	cmp    $0xa0,%ax
  5c54e6:	75 76                	jne    5c555e <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93c90>
  5c54e8:	8b 9d 7c ff ff ff    	mov    -0x84(%rbp),%ebx
  5c54ee:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c54f4:	48 98                	cltq
  5c54f6:	44 8b a4 c5 64 fe ff 	mov    -0x19c(%rbp,%rax,8),%r12d
  5c54fd:	ff 
  5c54fe:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c5505:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c550b:	be 13 01 00 00       	mov    $0x113,%esi
  5c5510:	48 89 c7             	mov    %rax,%rdi
  5c5513:	e8 22 f3 f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c5518:	44 8d 68 64          	lea    0x64(%rax),%r13d
  5c551c:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c5523:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c5529:	be 14 01 00 00       	mov    $0x114,%esi
  5c552e:	48 89 c7             	mov    %rax,%rdi
  5c5531:	e8 04 f3 f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c5536:	41 8d 44 05 00       	lea    0x0(%r13,%rax,1),%eax
  5c553b:	44 89 e1             	mov    %r12d,%ecx
  5c553e:	0f af c8             	imul   %eax,%ecx
  5c5541:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  5c5546:	89 c8                	mov    %ecx,%eax
  5c5548:	f7 ea                	imul   %edx
  5c554a:	c1 fa 05             	sar    $0x5,%edx
  5c554d:	89 c8                	mov    %ecx,%eax
  5c554f:	c1 f8 1f             	sar    $0x1f,%eax
  5c5552:	29 c2                	sub    %eax,%edx
  5c5554:	48 63 c3             	movslq %ebx,%rax
  5c5557:	89 94 c5 64 fe ff ff 	mov    %edx,-0x19c(%rbp,%rax,8)
  5c555e:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c5564:	48 98                	cltq
  5c5566:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c556d:	ff 
  5c556e:	66 83 f8 0b          	cmp    $0xb,%ax
  5c5572:	74 5c                	je     5c55d0 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93d02>
  5c5574:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c557a:	48 98                	cltq
  5c557c:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c5583:	ff 
  5c5584:	66 3d 52 01          	cmp    $0x152,%ax
  5c5588:	74 46                	je     5c55d0 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93d02>
  5c558a:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c5590:	48 98                	cltq
  5c5592:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c5599:	ff 
  5c559a:	66 3d a0 00          	cmp    $0xa0,%ax
  5c559e:	74 30                	je     5c55d0 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93d02>
  5c55a0:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c55a6:	48 98                	cltq
  5c55a8:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c55af:	ff 
  5c55b0:	66 3d 6f 01          	cmp    $0x16f,%ax
  5c55b4:	74 1a                	je     5c55d0 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93d02>
  5c55b6:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c55bc:	48 98                	cltq
  5c55be:	0f b7 84 c5 60 fe ff 	movzwl -0x1a0(%rbp,%rax,8),%eax
  5c55c5:	ff 
  5c55c6:	66 3d 76 01          	cmp    $0x176,%ax
  5c55ca:	0f 85 5d 02 00 00    	jne    5c582d <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93f5f>
  5c55d0:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c55d7:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c55dd:	be 91 01 00 00       	mov    $0x191,%esi
  5c55e2:	48 89 c7             	mov    %rax,%rdi
  5c55e5:	e8 50 f2 f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c55ea:	89 c3                	mov    %eax,%ebx
  5c55ec:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c55f3:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c55f9:	be 92 01 00 00       	mov    $0x192,%esi
  5c55fe:	48 89 c7             	mov    %rax,%rdi
  5c5601:	e8 34 f2 f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c5606:	89 da                	mov    %ebx,%edx
  5c5608:	29 c2                	sub    %eax,%edx
  5c560a:	89 d0                	mov    %edx,%eax
  5c560c:	89 45 a8             	mov    %eax,-0x58(%rbp)
  5c560f:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c5616:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c561c:	be 93 01 00 00       	mov    $0x193,%esi
  5c5621:	48 89 c7             	mov    %rax,%rdi
  5c5624:	e8 11 f2 f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c5629:	89 c3                	mov    %eax,%ebx
  5c562b:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c5632:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c5638:	be 94 01 00 00       	mov    $0x194,%esi
  5c563d:	48 89 c7             	mov    %rax,%rdi
  5c5640:	e8 f5 f1 f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c5645:	89 d9                	mov    %ebx,%ecx
  5c5647:	29 c1                	sub    %eax,%ecx
  5c5649:	89 c8                	mov    %ecx,%eax
  5c564b:	89 45 ac             	mov    %eax,-0x54(%rbp)
  5c564e:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c5655:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c565b:	be 95 01 00 00       	mov    $0x195,%esi
  5c5660:	48 89 c7             	mov    %rax,%rdi
  5c5663:	e8 d2 f1 f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c5668:	89 c3                	mov    %eax,%ebx
  5c566a:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c5671:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c5677:	be 96 01 00 00       	mov    $0x196,%esi
  5c567c:	48 89 c7             	mov    %rax,%rdi
  5c567f:	e8 b6 f1 f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c5684:	89 da                	mov    %ebx,%edx
  5c5686:	29 c2                	sub    %eax,%edx
  5c5688:	89 d0                	mov    %edx,%eax
  5c568a:	89 45 b0             	mov    %eax,-0x50(%rbp)
  5c568d:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c5694:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c569a:	be 97 01 00 00       	mov    $0x197,%esi
  5c569f:	48 89 c7             	mov    %rax,%rdi
  5c56a2:	e8 93 f1 f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c56a7:	89 c3                	mov    %eax,%ebx
  5c56a9:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c56b0:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c56b6:	be 98 01 00 00       	mov    $0x198,%esi
  5c56bb:	48 89 c7             	mov    %rax,%rdi
  5c56be:	e8 77 f1 f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c56c3:	89 d9                	mov    %ebx,%ecx
  5c56c5:	29 c1                	sub    %eax,%ecx
  5c56c7:	89 c8                	mov    %ecx,%eax
  5c56c9:	89 45 b4             	mov    %eax,-0x4c(%rbp)
  5c56cc:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c56d3:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c56d9:	be 99 01 00 00       	mov    $0x199,%esi
  5c56de:	48 89 c7             	mov    %rax,%rdi
  5c56e1:	e8 54 f1 f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c56e6:	89 c3                	mov    %eax,%ebx
  5c56e8:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c56ef:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c56f5:	be 9a 01 00 00       	mov    $0x19a,%esi
  5c56fa:	48 89 c7             	mov    %rax,%rdi
  5c56fd:	e8 38 f1 f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c5702:	89 da                	mov    %ebx,%edx
  5c5704:	29 c2                	sub    %eax,%edx
  5c5706:	89 d0                	mov    %edx,%eax
  5c5708:	89 45 b8             	mov    %eax,-0x48(%rbp)
  5c570b:	b8 00 00 00 00       	mov    $0x0,%eax
  5c5710:	83 7d a8 00          	cmpl   $0x0,-0x58(%rbp)
  5c5714:	0f 49 45 a8          	cmovns -0x58(%rbp),%eax
  5c5718:	89 45 a8             	mov    %eax,-0x58(%rbp)
  5c571b:	b8 00 00 00 00       	mov    $0x0,%eax
  5c5720:	83 7d ac 00          	cmpl   $0x0,-0x54(%rbp)
  5c5724:	0f 49 45 ac          	cmovns -0x54(%rbp),%eax
  5c5728:	89 45 ac             	mov    %eax,-0x54(%rbp)
  5c572b:	b8 00 00 00 00       	mov    $0x0,%eax
  5c5730:	83 7d b0 00          	cmpl   $0x0,-0x50(%rbp)
  5c5734:	0f 49 45 b0          	cmovns -0x50(%rbp),%eax
  5c5738:	89 45 b0             	mov    %eax,-0x50(%rbp)
  5c573b:	b8 00 00 00 00       	mov    $0x0,%eax
  5c5740:	83 7d b4 00          	cmpl   $0x0,-0x4c(%rbp)
  5c5744:	0f 49 45 b4          	cmovns -0x4c(%rbp),%eax
  5c5748:	89 45 b4             	mov    %eax,-0x4c(%rbp)
  5c574b:	b8 00 00 00 00       	mov    $0x0,%eax
  5c5750:	83 7d b8 00          	cmpl   $0x0,-0x48(%rbp)
  5c5754:	0f 49 45 b8          	cmovns -0x48(%rbp),%eax
  5c5758:	89 45 b8             	mov    %eax,-0x48(%rbp)
  5c575b:	8b 45 ac             	mov    -0x54(%rbp),%eax
  5c575e:	8b 55 a8             	mov    -0x58(%rbp),%edx
  5c5761:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  5c5764:	03 45 b0             	add    -0x50(%rbp),%eax
  5c5767:	03 45 b4             	add    -0x4c(%rbp),%eax
  5c576a:	03 45 b8             	add    -0x48(%rbp),%eax
  5c576d:	89 45 bc             	mov    %eax,-0x44(%rbp)
  5c5770:	48 83 bd 58 ff ff ff 	cmpq   $0x0,-0xa8(%rbp)
  5c5777:	00 
  5c5778:	74 50                	je     5c57ca <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93efc>
  5c577a:	48 83 bd 60 ff ff ff 	cmpq   $0x0,-0xa0(%rbp)
  5c5781:	00 
  5c5782:	74 46                	je     5c57ca <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93efc>
  5c5784:	8b 9d 7c ff ff ff    	mov    -0x84(%rbp),%ebx
  5c578a:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c5790:	48 98                	cltq
  5c5792:	8b 8c c5 64 fe ff ff 	mov    -0x19c(%rbp,%rax,8),%ecx
  5c5799:	8b 55 bc             	mov    -0x44(%rbp),%edx
  5c579c:	89 d0                	mov    %edx,%eax
  5c579e:	c1 e0 03             	shl    $0x3,%eax
  5c57a1:	01 d0                	add    %edx,%eax
  5c57a3:	05 88 13 00 00       	add    $0x1388,%eax
  5c57a8:	0f af c8             	imul   %eax,%ecx
  5c57ab:	ba ad 8b db 68       	mov    $0x68db8bad,%edx
  5c57b0:	89 c8                	mov    %ecx,%eax
  5c57b2:	f7 ea                	imul   %edx
  5c57b4:	c1 fa 0b             	sar    $0xb,%edx
  5c57b7:	89 c8                	mov    %ecx,%eax
  5c57b9:	c1 f8 1f             	sar    $0x1f,%eax
  5c57bc:	29 c2                	sub    %eax,%edx
  5c57be:	48 63 c3             	movslq %ebx,%rax
  5c57c1:	89 94 c5 64 fe ff ff 	mov    %edx,-0x19c(%rbp,%rax,8)
  5c57c8:	eb 63                	jmp    5c582d <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93f5f>
  5c57ca:	8b 45 bc             	mov    -0x44(%rbp),%eax
  5c57cd:	69 c0 d0 07 00 00    	imul   $0x7d0,%eax,%eax
  5c57d3:	8b 55 bc             	mov    -0x44(%rbp),%edx
  5c57d6:	83 c2 64             	add    $0x64,%edx
  5c57d9:	89 95 2c fe ff ff    	mov    %edx,-0x1d4(%rbp)
  5c57df:	89 c2                	mov    %eax,%edx
  5c57e1:	c1 fa 1f             	sar    $0x1f,%edx
  5c57e4:	f7 bd 2c fe ff ff    	idivl  -0x1d4(%rbp)
  5c57ea:	89 45 bc             	mov    %eax,-0x44(%rbp)
  5c57ed:	8b 9d 7c ff ff ff    	mov    -0x84(%rbp),%ebx
  5c57f3:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c57f9:	48 98                	cltq
  5c57fb:	8b 84 c5 64 fe ff ff 	mov    -0x19c(%rbp,%rax,8),%eax
  5c5802:	8b 55 bc             	mov    -0x44(%rbp),%edx
  5c5805:	81 c2 e8 03 00 00    	add    $0x3e8,%edx
  5c580b:	89 c1                	mov    %eax,%ecx
  5c580d:	0f af ca             	imul   %edx,%ecx
  5c5810:	ba d3 4d 62 10       	mov    $0x10624dd3,%edx
  5c5815:	89 c8                	mov    %ecx,%eax
  5c5817:	f7 ea                	imul   %edx
  5c5819:	c1 fa 06             	sar    $0x6,%edx
  5c581c:	89 c8                	mov    %ecx,%eax
  5c581e:	c1 f8 1f             	sar    $0x1f,%eax
  5c5821:	29 c2                	sub    %eax,%edx
  5c5823:	48 63 c3             	movslq %ebx,%rax
  5c5826:	89 94 c5 64 fe ff ff 	mov    %edx,-0x19c(%rbp,%rax,8)
  5c582d:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c5833:	48 98                	cltq
  5c5835:	8b 84 c5 64 fe ff ff 	mov    -0x19c(%rbp,%rax,8),%eax
  5c583c:	89 85 28 ff ff ff    	mov    %eax,-0xd8(%rbp)
  5c5842:	48 8b b5 40 fe ff ff 	mov    -0x1c0(%rbp),%rsi
  5c5849:	48 8d 9d 2c ff ff ff 	lea    -0xd4(%rbp),%rbx
  5c5850:	48 8d 8d 28 ff ff ff 	lea    -0xd8(%rbp),%rcx
  5c5857:	48 8b 95 58 fe ff ff 	mov    -0x1a8(%rbp),%rdx
  5c585e:	8b 45 a0             	mov    -0x60(%rbp),%eax
  5c5861:	c7 44 24 08 00 00 00 	movl   $0x0,0x8(%rsp)
  5c5868:	00 
  5c5869:	48 c7 04 24 00 00 00 	movq   $0x0,(%rsp)
  5c5870:	00 
  5c5871:	49 89 f1             	mov    %rsi,%r9
  5c5874:	49 89 d8             	mov    %rbx,%r8
  5c5877:	89 c6                	mov    %eax,%esi
  5c5879:	48 8b 05 68 71 8c 01 	mov    0x18c7168(%rip),%rax        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5c5880:	48 8d 78 38          	lea    0x38(%rax),%rdi
  5c5884:	e8 99 b6 14 00       	call   710f22 <KBuySell::~KBuySell()@@Base+0x14bd8>
  5c5889:	85 c0                	test   %eax,%eax
  5c588b:	0f 95 c0             	setne  %al
  5c588e:	84 c0                	test   %al,%al
  5c5890:	74 22                	je     5c58b4 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93fe6>
  5c5892:	8b 85 7c ff ff ff    	mov    -0x84(%rbp),%eax
  5c5898:	8b 95 28 ff ff ff    	mov    -0xd8(%rbp),%edx
  5c589e:	48 98                	cltq
  5c58a0:	89 94 c5 64 fe ff ff 	mov    %edx,-0x19c(%rbp,%rax,8)
  5c58a7:	83 85 7c ff ff ff 01 	addl   $0x1,-0x84(%rbp)
  5c58ae:	eb 04                	jmp    5c58b4 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93fe6>
  5c58b0:	90                   	nop
  5c58b1:	eb 01                	jmp    5c58b4 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93fe6>
  5c58b3:	90                   	nop
  5c58b4:	83 45 98 01          	addl   $0x1,-0x68(%rbp)
  5c58b8:	8b 45 98             	mov    -0x68(%rbp),%eax
  5c58bb:	3b 85 54 fe ff ff    	cmp    -0x1ac(%rbp),%eax
  5c58c1:	0f 9c c0             	setl   %al
  5c58c4:	84 c0                	test   %al,%al
  5c58c6:	0f 85 26 f4 ff ff    	jne    5c4cf2 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93424>
  5c58cc:	eb 01                	jmp    5c58cf <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94001>
  5c58ce:	90                   	nop
  5c58cf:	83 bd 7c ff ff ff 00 	cmpl   $0x0,-0x84(%rbp)
  5c58d6:	0f 84 07 04 00 00    	je     5c5ce3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94415>
  5c58dc:	83 bd 54 ff ff ff 03 	cmpl   $0x3,-0xac(%rbp)
  5c58e3:	74 09                	je     5c58ee <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94020>
  5c58e5:	83 bd 54 ff ff ff 19 	cmpl   $0x19,-0xac(%rbp)
  5c58ec:	75 0c                	jne    5c58fa <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x9402c>
  5c58ee:	c7 45 c0 ff ff ff ff 	movl   $0xffffffff,-0x40(%rbp)
  5c58f5:	e9 25 03 00 00       	jmp    5c5c1f <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94351>
  5c58fa:	8b 85 4c ff ff ff    	mov    -0xb4(%rbp),%eax
  5c5900:	89 c6                	mov    %eax,%esi
  5c5902:	48 8b 05 17 80 8c 01 	mov    0x18c8017(%rip),%rax        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5c5909:	48 89 c7             	mov    %rax,%rdi
  5c590c:	e8 8b 1a 01 00       	call   5d739c <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa5ace>
  5c5911:	89 85 40 ff ff ff    	mov    %eax,-0xc0(%rbp)
  5c5917:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c591e:	48 8d 90 90 09 00 00 	lea    0x990(%rax),%rdx
  5c5925:	48 8d 85 40 ff ff ff 	lea    -0xc0(%rbp),%rax
  5c592c:	48 89 c6             	mov    %rax,%rsi
  5c592f:	48 89 d7             	mov    %rdx,%rdi
  5c5932:	e8 39 de f2 ff       	call   4f3770 <std::map<int, int, std::less<int>, std::allocator<std::pair<int const, int> > >::~map()@@Base+0x3ca>
  5c5937:	8b 00                	mov    (%rax),%eax
  5c5939:	3d fe ff 00 00       	cmp    $0xfffe,%eax
  5c593e:	0f 9f c0             	setg   %al
  5c5941:	84 c0                	test   %al,%al
  5c5943:	74 1d                	je     5c5962 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94094>
  5c5945:	48 8b 05 7c 8b 8c 01 	mov    0x18c8b7c(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5c594c:	8b 40 1c             	mov    0x1c(%rax),%eax
  5c594f:	ba ff ff ff 7f       	mov    $0x7fffffff,%edx
  5c5954:	89 d1                	mov    %edx,%ecx
  5c5956:	29 c1                	sub    %eax,%ecx
  5c5958:	89 c8                	mov    %ecx,%eax
  5c595a:	89 45 c0             	mov    %eax,-0x40(%rbp)
  5c595d:	e9 bd 02 00 00       	jmp    5c5c1f <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94351>
  5c5962:	8b 85 2c ff ff ff    	mov    -0xd4(%rbp),%eax
  5c5968:	89 45 c0             	mov    %eax,-0x40(%rbp)
  5c596b:	c7 45 c8 00 00 00 00 	movl   $0x0,-0x38(%rbp)
  5c5972:	48 8b 85 48 fe ff ff 	mov    -0x1b8(%rbp),%rax
  5c5979:	48 8b 00             	mov    (%rax),%rax
  5c597c:	48 83 c0 10          	add    $0x10,%rax
  5c5980:	48 8b 00             	mov    (%rax),%rax
  5c5983:	48 8b 95 48 fe ff ff 	mov    -0x1b8(%rbp),%rdx
  5c598a:	be 18 00 00 00       	mov    $0x18,%esi
  5c598f:	48 89 d7             	mov    %rdx,%rdi
  5c5992:	ff d0                	call   *%rax
  5c5994:	89 45 cc             	mov    %eax,-0x34(%rbp)
  5c5997:	83 7d cc 00          	cmpl   $0x0,-0x34(%rbp)
  5c599b:	75 1f                	jne    5c59bc <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x940ee>
  5c599d:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c59a4:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c59aa:	be 3f 00 00 00       	mov    $0x3f,%esi
  5c59af:	48 89 c7             	mov    %rax,%rdi
  5c59b2:	e8 83 ee f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c59b7:	01 45 c8             	add    %eax,-0x38(%rbp)
  5c59ba:	eb 45                	jmp    5c5a01 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94133>
  5c59bc:	83 7d cc 01          	cmpl   $0x1,-0x34(%rbp)
  5c59c0:	75 3f                	jne    5c5a01 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94133>
  5c59c2:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c59c9:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c59cf:	be 3e 00 00 00       	mov    $0x3e,%esi
  5c59d4:	48 89 c7             	mov    %rax,%rdi
  5c59d7:	e8 5e ee f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c59dc:	89 c3                	mov    %eax,%ebx
  5c59de:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c59e5:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c59eb:	be 15 01 00 00       	mov    $0x115,%esi
  5c59f0:	48 89 c7             	mov    %rax,%rdi
  5c59f3:	e8 42 ee f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c59f8:	89 da                	mov    %ebx,%edx
  5c59fa:	29 c2                	sub    %eax,%edx
  5c59fc:	89 d0                	mov    %edx,%eax
  5c59fe:	01 45 c8             	add    %eax,-0x38(%rbp)
  5c5a01:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c5a08:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c5a0e:	be 0c 01 00 00       	mov    $0x10c,%esi
  5c5a13:	48 89 c7             	mov    %rax,%rdi
  5c5a16:	e8 1f ee f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c5a1b:	01 45 c8             	add    %eax,-0x38(%rbp)
  5c5a1e:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c5a25:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c5a2b:	be 0d 01 00 00       	mov    $0x10d,%esi
  5c5a30:	48 89 c7             	mov    %rax,%rdi
  5c5a33:	e8 02 ee f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c5a38:	29 45 c8             	sub    %eax,-0x38(%rbp)
  5c5a3b:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c5a42:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c5a48:	be 1a 01 00 00       	mov    $0x11a,%esi
  5c5a4d:	48 89 c7             	mov    %rax,%rdi
  5c5a50:	e8 e5 ed f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c5a55:	29 45 c8             	sub    %eax,-0x38(%rbp)
  5c5a58:	8b 85 4c ff ff ff    	mov    -0xb4(%rbp),%eax
  5c5a5e:	89 c6                	mov    %eax,%esi
  5c5a60:	48 8b 05 b9 7e 8c 01 	mov    0x18c7eb9(%rip),%rax        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5c5a67:	48 89 c7             	mov    %rax,%rdi
  5c5a6a:	e8 2d 19 01 00       	call   5d739c <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa5ace>
  5c5a6f:	89 85 44 ff ff ff    	mov    %eax,-0xbc(%rbp)
  5c5a75:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c5a7c:	48 8d 90 90 09 00 00 	lea    0x990(%rax),%rdx
  5c5a83:	48 8d 85 44 ff ff ff 	lea    -0xbc(%rbp),%rax
  5c5a8a:	48 89 c6             	mov    %rax,%rsi
  5c5a8d:	48 89 d7             	mov    %rdx,%rdi
  5c5a90:	e8 db dc f2 ff       	call   4f3770 <std::map<int, int, std::less<int>, std::allocator<std::pair<int const, int> > >::~map()@@Base+0x3ca>
  5c5a95:	8b 00                	mov    (%rax),%eax
  5c5a97:	01 45 c8             	add    %eax,-0x38(%rbp)
  5c5a9a:	48 8b 85 48 fe ff ff 	mov    -0x1b8(%rbp),%rax
  5c5aa1:	48 8b 00             	mov    (%rax),%rax
  5c5aa4:	48 83 c0 10          	add    $0x10,%rax
  5c5aa8:	48 8b 00             	mov    (%rax),%rax
  5c5aab:	48 8b 95 48 fe ff ff 	mov    -0x1b8(%rbp),%rdx
  5c5ab2:	be 06 00 00 00       	mov    $0x6,%esi
  5c5ab7:	48 89 d7             	mov    %rdx,%rdi
  5c5aba:	ff d0                	call   *%rax
  5c5abc:	89 45 d0             	mov    %eax,-0x30(%rbp)
  5c5abf:	83 7d d0 08          	cmpl   $0x8,-0x30(%rbp)
  5c5ac3:	75 1f                	jne    5c5ae4 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94216>
  5c5ac5:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c5acc:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c5ad2:	be dc 00 00 00       	mov    $0xdc,%esi
  5c5ad7:	48 89 c7             	mov    %rax,%rdi
  5c5ada:	e8 5b ed f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c5adf:	01 45 c8             	add    %eax,-0x38(%rbp)
  5c5ae2:	eb 4e                	jmp    5c5b32 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94264>
  5c5ae4:	83 7d d0 0a          	cmpl   $0xa,-0x30(%rbp)
  5c5ae8:	75 1f                	jne    5c5b09 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x9423b>
  5c5aea:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c5af1:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c5af7:	be dd 00 00 00       	mov    $0xdd,%esi
  5c5afc:	48 89 c7             	mov    %rax,%rdi
  5c5aff:	e8 36 ed f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c5b04:	01 45 c8             	add    %eax,-0x38(%rbp)
  5c5b07:	eb 29                	jmp    5c5b32 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94264>
  5c5b09:	83 7d d0 0f          	cmpl   $0xf,-0x30(%rbp)
  5c5b0d:	7e 23                	jle    5c5b32 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94264>
  5c5b0f:	83 7d d0 13          	cmpl   $0x13,-0x30(%rbp)
  5c5b13:	7f 1d                	jg     5c5b32 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94264>
  5c5b15:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c5b1c:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c5b22:	be 70 01 00 00       	mov    $0x170,%esi
  5c5b27:	48 89 c7             	mov    %rax,%rdi
  5c5b2a:	e8 0b ed f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c5b2f:	01 45 c8             	add    %eax,-0x38(%rbp)
  5c5b32:	83 bd 54 ff ff ff 0a 	cmpl   $0xa,-0xac(%rbp)
  5c5b39:	75 1d                	jne    5c5b58 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x9428a>
  5c5b3b:	48 8b 85 40 fe ff ff 	mov    -0x1c0(%rbp),%rax
  5c5b42:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5c5b48:	be 7d 00 00 00       	mov    $0x7d,%esi
  5c5b4d:	48 89 c7             	mov    %rax,%rdi
  5c5b50:	e8 e5 ec f0 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5c5b55:	01 45 c8             	add    %eax,-0x38(%rbp)
  5c5b58:	48 8b 85 48 fe ff ff 	mov    -0x1b8(%rbp),%rax
  5c5b5f:	48 8b 00             	mov    (%rax),%rax
  5c5b62:	48 83 c0 10          	add    $0x10,%rax
  5c5b66:	48 8b 00             	mov    (%rax),%rax
  5c5b69:	48 8b 95 48 fe ff ff 	mov    -0x1b8(%rbp),%rdx
  5c5b70:	be 22 00 00 00       	mov    $0x22,%esi
  5c5b75:	48 89 d7             	mov    %rdx,%rdi
  5c5b78:	ff d0                	call   *%rax
  5c5b7a:	89 45 d4             	mov    %eax,-0x2c(%rbp)
  5c5b7d:	8b 45 c8             	mov    -0x38(%rbp),%eax
  5c5b80:	89 c1                	mov    %eax,%ecx
  5c5b82:	0f af 4d d4          	imul   -0x2c(%rbp),%ecx
  5c5b86:	ba d3 4d 62 10       	mov    $0x10624dd3,%edx
  5c5b8b:	89 c8                	mov    %ecx,%eax
  5c5b8d:	f7 ea                	imul   %edx
  5c5b8f:	c1 fa 06             	sar    $0x6,%edx
  5c5b92:	89 c8                	mov    %ecx,%eax
  5c5b94:	c1 f8 1f             	sar    $0x1f,%eax
  5c5b97:	89 d1                	mov    %edx,%ecx
  5c5b99:	29 c1                	sub    %eax,%ecx
  5c5b9b:	89 c8                	mov    %ecx,%eax
  5c5b9d:	89 45 c8             	mov    %eax,-0x38(%rbp)
  5c5ba0:	8b 45 c8             	mov    -0x38(%rbp),%eax
  5c5ba3:	83 c0 64             	add    $0x64,%eax
  5c5ba6:	89 c1                	mov    %eax,%ecx
  5c5ba8:	0f af 4d c0          	imul   -0x40(%rbp),%ecx
  5c5bac:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  5c5bb1:	89 c8                	mov    %ecx,%eax
  5c5bb3:	f7 ea                	imul   %edx
  5c5bb5:	c1 fa 05             	sar    $0x5,%edx
  5c5bb8:	89 c8                	mov    %ecx,%eax
  5c5bba:	c1 f8 1f             	sar    $0x1f,%eax
  5c5bbd:	89 d1                	mov    %edx,%ecx
  5c5bbf:	29 c1                	sub    %eax,%ecx
  5c5bc1:	89 c8                	mov    %ecx,%eax
  5c5bc3:	89 45 c0             	mov    %eax,-0x40(%rbp)
  5c5bc6:	83 7d c0 00          	cmpl   $0x0,-0x40(%rbp)
  5c5bca:	7e 46                	jle    5c5c12 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94344>
  5c5bcc:	48 8b 85 48 fe ff ff 	mov    -0x1b8(%rbp),%rax
  5c5bd3:	48 8b 00             	mov    (%rax),%rax
  5c5bd6:	48 83 c0 10          	add    $0x10,%rax
  5c5bda:	48 8b 00             	mov    (%rax),%rax
  5c5bdd:	48 8b 95 48 fe ff ff 	mov    -0x1b8(%rbp),%rdx
  5c5be4:	be 23 00 00 00       	mov    $0x23,%esi
  5c5be9:	48 89 d7             	mov    %rdx,%rdi
  5c5bec:	ff d0                	call   *%rax
  5c5bee:	89 c2                	mov    %eax,%edx
  5c5bf0:	89 d0                	mov    %edx,%eax
  5c5bf2:	c1 e0 03             	shl    $0x3,%eax
  5c5bf5:	01 d0                	add    %edx,%eax
  5c5bf7:	01 c0                	add    %eax,%eax
  5c5bf9:	89 45 d8             	mov    %eax,-0x28(%rbp)
  5c5bfc:	83 7d d8 00          	cmpl   $0x0,-0x28(%rbp)
  5c5c00:	7e 1d                	jle    5c5c1f <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94351>
  5c5c02:	8b 45 c0             	mov    -0x40(%rbp),%eax
  5c5c05:	3b 45 d8             	cmp    -0x28(%rbp),%eax
  5c5c08:	7e 15                	jle    5c5c1f <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94351>
  5c5c0a:	8b 45 d8             	mov    -0x28(%rbp),%eax
  5c5c0d:	89 45 c0             	mov    %eax,-0x40(%rbp)
  5c5c10:	eb 0d                	jmp    5c5c1f <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94351>
  5c5c12:	83 7d c0 00          	cmpl   $0x0,-0x40(%rbp)
  5c5c16:	79 07                	jns    5c5c1f <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94351>
  5c5c18:	c7 45 c0 00 00 00 00 	movl   $0x0,-0x40(%rbp)
  5c5c1f:	48 8b 85 48 fe ff ff 	mov    -0x1b8(%rbp),%rax
  5c5c26:	48 8b 00             	mov    (%rax),%rax
  5c5c29:	48 83 c0 10          	add    $0x10,%rax
  5c5c2d:	48 8b 00             	mov    (%rax),%rax
  5c5c30:	48 8b 95 48 fe ff ff 	mov    -0x1b8(%rbp),%rdx
  5c5c37:	be 07 00 00 00       	mov    $0x7,%esi
  5c5c3c:	48 89 d7             	mov    %rdx,%rdi
  5c5c3f:	ff d0                	call   *%rax
  5c5c41:	85 c0                	test   %eax,%eax
  5c5c43:	0f 94 c0             	sete   %al
  5c5c46:	0f b6 c0             	movzbl %al,%eax
  5c5c49:	89 45 c4             	mov    %eax,-0x3c(%rbp)
  5c5c4c:	83 7d c0 00          	cmpl   $0x0,-0x40(%rbp)
  5c5c50:	0f 84 8d 00 00 00    	je     5c5ce3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94415>
  5c5c56:	48 8b 85 48 fe ff ff 	mov    -0x1b8(%rbp),%rax
  5c5c5d:	48 8b 00             	mov    (%rax),%rax
  5c5c60:	48 83 c0 10          	add    $0x10,%rax
  5c5c64:	48 8b 00             	mov    (%rax),%rax
  5c5c67:	48 8b 95 48 fe ff ff 	mov    -0x1b8(%rbp),%rdx
  5c5c6e:	be 00 00 00 00       	mov    $0x0,%esi
  5c5c73:	48 89 d7             	mov    %rdx,%rdi
  5c5c76:	ff d0                	call   *%rax
  5c5c78:	89 c2                	mov    %eax,%edx
  5c5c7a:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c5c81:	8b 40 0c             	mov    0xc(%rax),%eax
  5c5c84:	8b b5 7c ff ff ff    	mov    -0x84(%rbp),%esi
  5c5c8a:	48 8d 9d 60 fe ff ff 	lea    -0x1a0(%rbp),%rbx
  5c5c91:	c7 44 24 30 00 00 00 	movl   $0x0,0x30(%rsp)
  5c5c98:	00 
  5c5c99:	8b 4d c4             	mov    -0x3c(%rbp),%ecx
  5c5c9c:	89 4c 24 28          	mov    %ecx,0x28(%rsp)
  5c5ca0:	8b 8d 50 ff ff ff    	mov    -0xb0(%rbp),%ecx
  5c5ca6:	89 4c 24 20          	mov    %ecx,0x20(%rsp)
  5c5caa:	c7 44 24 18 00 00 00 	movl   $0x0,0x18(%rsp)
  5c5cb1:	00 
  5c5cb2:	c7 44 24 10 01 00 00 	movl   $0x1,0x10(%rsp)
  5c5cb9:	00 
  5c5cba:	c7 44 24 08 01 00 00 	movl   $0x1,0x8(%rsp)
  5c5cc1:	00 
  5c5cc2:	8b 4d c0             	mov    -0x40(%rbp),%ecx
  5c5cc5:	89 0c 24             	mov    %ecx,(%rsp)
  5c5cc8:	41 89 f1             	mov    %esi,%r9d
  5c5ccb:	49 89 d8             	mov    %rbx,%r8
  5c5cce:	8b 4d 10             	mov    0x10(%rbp),%ecx
  5c5cd1:	89 c6                	mov    %eax,%esi
  5c5cd3:	48 8b 05 0e 6d 8c 01 	mov    0x18c6d0e(%rip),%rax        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5c5cda:	48 8d 78 38          	lea    0x38(%rax),%rdi
  5c5cde:	e8 c1 96 14 00       	call   70f3a4 <KBuySell::~KBuySell()@@Base+0x1305a>
  5c5ce3:	83 bd 7c ff ff ff 00 	cmpl   $0x0,-0x84(%rbp)
  5c5cea:	75 57                	jne    5c5d43 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94475>
  5c5cec:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c5cf3:	48 89 c7             	mov    %rax,%rdi
  5c5cf6:	e8 f3 41 ef ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5c5cfb:	85 c0                	test   %eax,%eax
  5c5cfd:	74 07                	je     5c5d06 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94438>
  5c5cff:	b8 08 00 00 00       	mov    $0x8,%eax
  5c5d04:	eb 05                	jmp    5c5d0b <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x9443d>
  5c5d06:	b8 09 00 00 00       	mov    $0x9,%eax
  5c5d0b:	89 45 dc             	mov    %eax,-0x24(%rbp)
  5c5d0e:	8b 45 dc             	mov    -0x24(%rbp),%eax
  5c5d11:	48 89 c2             	mov    %rax,%rdx
  5c5d14:	48 8b 85 58 fe ff ff 	mov    -0x1a8(%rbp),%rax
  5c5d1b:	c7 04 24 00 00 00 00 	movl   $0x0,(%rsp)
  5c5d22:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  5c5d28:	41 b8 00 00 00 00    	mov    $0x0,%r8d
  5c5d2e:	b9 00 00 00 00       	mov    $0x0,%ecx
  5c5d33:	be 0c 00 00 00       	mov    $0xc,%esi
  5c5d38:	48 89 c7             	mov    %rax,%rdi
  5c5d3b:	e8 70 54 fe ff       	call   5ab1b0 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x798e2>
  5c5d40:	eb 01                	jmp    5c5d43 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94475>
  5c5d42:	90                   	nop
  5c5d43:	48 81 c4 08 02 00 00 	add    $0x208,%rsp
  5c5d4a:	5b                   	pop    %rbx
  5c5d4b:	41 5c                	pop    %r12
  5c5d4d:	41 5d                	pop    %r13
  5c5d4f:	c9                   	leave
  5c5d50:	c3                   	ret
  5c5d51:	90                   	nop
