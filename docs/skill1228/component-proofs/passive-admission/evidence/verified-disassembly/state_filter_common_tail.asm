
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000712aee <KBuySell::~KBuySell()@@Base+0x167a4>:
  712aee:	48 8b 85 18 ff ff ff 	mov    -0xe8(%rbp),%rax
  712af5:	48 05 38 28 00 00    	add    $0x2838,%rax
  712afb:	48 89 c7             	mov    %rax,%rdi
  712afe:	e8 dd 36 02 00       	call   7361e0 <KSpecialAttribute::FUNC_COST_LINGLI_PER_SECOND(int, KNpc*, int)@@Base+0x660c>
  712b03:	48 89 85 40 ff ff ff 	mov    %rax,-0xc0(%rbp)
  712b0a:	48 8b 85 18 ff ff ff 	mov    -0xe8(%rbp),%rax
  712b11:	48 8d 90 38 28 00 00 	lea    0x2838(%rax),%rdx
  712b18:	48 8d 85 14 ff ff ff 	lea    -0xec(%rbp),%rax
  712b1f:	48 89 c6             	mov    %rax,%rsi
  712b22:	48 89 d7             	mov    %rdx,%rdi
  712b25:	e8 90 36 02 00       	call   7361ba <KSpecialAttribute::FUNC_COST_LINGLI_PER_SECOND(int, KNpc*, int)@@Base+0x65e6>
  712b2a:	48 89 85 50 ff ff ff 	mov    %rax,-0xb0(%rbp)
  712b31:	48 8d 95 40 ff ff ff 	lea    -0xc0(%rbp),%rdx
  712b38:	48 8d 85 50 ff ff ff 	lea    -0xb0(%rbp),%rax
  712b3f:	48 89 d6             	mov    %rdx,%rsi
  712b42:	48 89 c7             	mov    %rax,%rdi
  712b45:	e8 b0 36 02 00       	call   7361fa <KSpecialAttribute::FUNC_COST_LINGLI_PER_SECOND(int, KNpc*, int)@@Base+0x6626>
  712b4a:	84 c0                	test   %al,%al
  712b4c:	0f 84 74 02 00 00    	je     712dc6 <KBuySell::~KBuySell()@@Base+0x16a7c>
  712b52:	48 8b 85 18 ff ff ff 	mov    -0xe8(%rbp),%rax
  712b59:	48 8d 90 38 28 00 00 	lea    0x2838(%rax),%rdx
  712b60:	48 8d 85 14 ff ff ff 	lea    -0xec(%rbp),%rax
  712b67:	48 89 c6             	mov    %rax,%rsi
  712b6a:	48 89 d7             	mov    %rdx,%rdi
  712b6d:	e8 0c 35 02 00       	call   73607e <KSpecialAttribute::FUNC_COST_LINGLI_PER_SECOND(int, KNpc*, int)@@Base+0x64aa>
  712b72:	48 89 45 c0          	mov    %rax,-0x40(%rbp)
  712b76:	c7 45 c8 00 00 00 00 	movl   $0x0,-0x38(%rbp)
  712b7d:	48 8b 85 08 ff ff ff 	mov    -0xf8(%rbp),%rax
  712b84:	48 05 c0 0a 00 00    	add    $0xac0,%rax
  712b8a:	48 89 c7             	mov    %rax,%rdi
  712b8d:	e8 58 45 f0 ff       	call   6170ea <BinSTree<KItemDropRateNode>::~BinSTree()@@Base+0x17b56>
  712b92:	48 89 85 60 ff ff ff 	mov    %rax,-0xa0(%rbp)
  712b99:	48 8b 85 08 ff ff ff 	mov    -0xf8(%rbp),%rax
  712ba0:	48 8d 90 c0 0a 00 00 	lea    0xac0(%rax),%rdx
  712ba7:	48 8d 85 14 ff ff ff 	lea    -0xec(%rbp),%rax
  712bae:	48 89 c6             	mov    %rax,%rsi
  712bb1:	48 89 d7             	mov    %rdx,%rdi
  712bb4:	e8 4f 37 02 00       	call   736308 <KSpecialAttribute::FUNC_COST_LINGLI_PER_SECOND(int, KNpc*, int)@@Base+0x6734>
  712bb9:	48 89 85 70 ff ff ff 	mov    %rax,-0x90(%rbp)
  712bc0:	48 8d 95 60 ff ff ff 	lea    -0xa0(%rbp),%rdx
  712bc7:	48 8d 85 70 ff ff ff 	lea    -0x90(%rbp),%rax
  712bce:	48 89 d6             	mov    %rdx,%rsi
  712bd1:	48 89 c7             	mov    %rax,%rdi
  712bd4:	e8 2b 45 f0 ff       	call   617104 <BinSTree<KItemDropRateNode>::~BinSTree()@@Base+0x17b70>
  712bd9:	84 c0                	test   %al,%al
  712bdb:	74 60                	je     712c3d <KBuySell::~KBuySell()@@Base+0x168f3>
  712bdd:	48 8b 85 08 ff ff ff 	mov    -0xf8(%rbp),%rax
  712be4:	48 8d 90 c0 0a 00 00 	lea    0xac0(%rax),%rdx
  712beb:	48 8d 85 14 ff ff ff 	lea    -0xec(%rbp),%rax
  712bf2:	48 89 c6             	mov    %rax,%rsi
  712bf5:	48 89 d7             	mov    %rdx,%rdi
  712bf8:	e8 1f 36 02 00       	call   73621c <KSpecialAttribute::FUNC_COST_LINGLI_PER_SECOND(int, KNpc*, int)@@Base+0x6648>
  712bfd:	48 89 45 d0          	mov    %rax,-0x30(%rbp)
  712c01:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  712c05:	8b 10                	mov    (%rax),%edx
  712c07:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712c0b:	8b 00                	mov    (%rax),%eax
  712c0d:	39 c2                	cmp    %eax,%edx
  712c0f:	7c 44                	jl     712c55 <KBuySell::~KBuySell()@@Base+0x1690b>
  712c11:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  712c15:	8b 10                	mov    (%rax),%edx
  712c17:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712c1b:	8b 40 04             	mov    0x4(%rax),%eax
  712c1e:	39 c2                	cmp    %eax,%edx
  712c20:	7e 09                	jle    712c2b <KBuySell::~KBuySell()@@Base+0x168e1>
  712c22:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712c26:	8b 40 04             	mov    0x4(%rax),%eax
  712c29:	eb 06                	jmp    712c31 <KBuySell::~KBuySell()@@Base+0x168e7>
  712c2b:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  712c2f:	8b 00                	mov    (%rax),%eax
  712c31:	89 45 cc             	mov    %eax,-0x34(%rbp)
  712c34:	c7 45 c8 01 00 00 00 	movl   $0x1,-0x38(%rbp)
  712c3b:	eb 18                	jmp    712c55 <KBuySell::~KBuySell()@@Base+0x1690b>
  712c3d:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712c41:	8b 00                	mov    (%rax),%eax
  712c43:	85 c0                	test   %eax,%eax
  712c45:	75 0e                	jne    712c55 <KBuySell::~KBuySell()@@Base+0x1690b>
  712c47:	c7 45 cc 00 00 00 00 	movl   $0x0,-0x34(%rbp)
  712c4e:	c7 45 c8 01 00 00 00 	movl   $0x1,-0x38(%rbp)
  712c55:	83 7d c8 00          	cmpl   $0x0,-0x38(%rbp)
  712c59:	0f 84 67 01 00 00    	je     712dc6 <KBuySell::~KBuySell()@@Base+0x16a7c>
  712c5f:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712c63:	8b 10                	mov    (%rax),%edx
  712c65:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712c69:	8b 40 04             	mov    0x4(%rax),%eax
  712c6c:	39 c2                	cmp    %eax,%edx
  712c6e:	74 49                	je     712cb9 <KBuySell::~KBuySell()@@Base+0x1696f>
  712c70:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712c74:	8b 48 08             	mov    0x8(%rax),%ecx
  712c77:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712c7b:	8b 50 0c             	mov    0xc(%rax),%edx
  712c7e:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712c82:	8b 40 08             	mov    0x8(%rax),%eax
  712c85:	29 c2                	sub    %eax,%edx
  712c87:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712c8b:	8b 58 04             	mov    0x4(%rax),%ebx
  712c8e:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712c92:	8b 00                	mov    (%rax),%eax
  712c94:	29 c3                	sub    %eax,%ebx
  712c96:	89 d0                	mov    %edx,%eax
  712c98:	c1 fa 1f             	sar    $0x1f,%edx
  712c9b:	f7 fb                	idiv   %ebx
  712c9d:	89 c2                	mov    %eax,%edx
  712c9f:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712ca3:	8b 00                	mov    (%rax),%eax
  712ca5:	8b 5d cc             	mov    -0x34(%rbp),%ebx
  712ca8:	89 de                	mov    %ebx,%esi
  712caa:	29 c6                	sub    %eax,%esi
  712cac:	89 f0                	mov    %esi,%eax
  712cae:	0f af c2             	imul   %edx,%eax
  712cb1:	8d 04 01             	lea    (%rcx,%rax,1),%eax
  712cb4:	89 45 d8             	mov    %eax,-0x28(%rbp)
  712cb7:	eb 0a                	jmp    712cc3 <KBuySell::~KBuySell()@@Base+0x16979>
  712cb9:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712cbd:	8b 40 08             	mov    0x8(%rax),%eax
  712cc0:	89 45 d8             	mov    %eax,-0x28(%rbp)
  712cc3:	48 8b 85 00 ff ff ff 	mov    -0x100(%rbp),%rax
  712cca:	8b 10                	mov    (%rax),%edx
  712ccc:	b8 64 00 00 00       	mov    $0x64,%eax
  712cd1:	2b 45 d8             	sub    -0x28(%rbp),%eax
  712cd4:	89 d1                	mov    %edx,%ecx
  712cd6:	0f af c8             	imul   %eax,%ecx
  712cd9:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  712cde:	89 c8                	mov    %ecx,%eax
  712ce0:	f7 ea                	imul   %edx
  712ce2:	c1 fa 05             	sar    $0x5,%edx
  712ce5:	89 c8                	mov    %ecx,%eax
  712ce7:	c1 f8 1f             	sar    $0x1f,%eax
  712cea:	29 c2                	sub    %eax,%edx
  712cec:	48 8b 85 00 ff ff ff 	mov    -0x100(%rbp),%rax
  712cf3:	89 10                	mov    %edx,(%rax)
  712cf5:	83 7d 84 00          	cmpl   $0x0,-0x7c(%rbp)
  712cf9:	0f 8e c7 00 00 00    	jle    712dc6 <KBuySell::~KBuySell()@@Base+0x16a7c>
  712cff:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712d03:	8b 10                	mov    (%rax),%edx
  712d05:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712d09:	8b 40 04             	mov    0x4(%rax),%eax
  712d0c:	39 c2                	cmp    %eax,%edx
  712d0e:	74 49                	je     712d59 <KBuySell::~KBuySell()@@Base+0x16a0f>
  712d10:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712d14:	8b 48 10             	mov    0x10(%rax),%ecx
  712d17:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712d1b:	8b 50 14             	mov    0x14(%rax),%edx
  712d1e:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712d22:	8b 40 10             	mov    0x10(%rax),%eax
  712d25:	29 c2                	sub    %eax,%edx
  712d27:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712d2b:	8b 58 04             	mov    0x4(%rax),%ebx
  712d2e:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712d32:	8b 00                	mov    (%rax),%eax
  712d34:	29 c3                	sub    %eax,%ebx
  712d36:	89 d0                	mov    %edx,%eax
  712d38:	c1 fa 1f             	sar    $0x1f,%edx
  712d3b:	f7 fb                	idiv   %ebx
  712d3d:	89 c2                	mov    %eax,%edx
  712d3f:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712d43:	8b 00                	mov    (%rax),%eax
  712d45:	8b 5d cc             	mov    -0x34(%rbp),%ebx
  712d48:	89 de                	mov    %ebx,%esi
  712d4a:	29 c6                	sub    %eax,%esi
  712d4c:	89 f0                	mov    %esi,%eax
  712d4e:	0f af c2             	imul   %edx,%eax
  712d51:	8d 04 01             	lea    (%rcx,%rax,1),%eax
  712d54:	89 45 dc             	mov    %eax,-0x24(%rbp)
  712d57:	eb 0a                	jmp    712d63 <KBuySell::~KBuySell()@@Base+0x16a19>
  712d59:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712d5d:	8b 40 10             	mov    0x10(%rax),%eax
  712d60:	89 45 dc             	mov    %eax,-0x24(%rbp)
  712d63:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  712d6a:	8b 10                	mov    (%rax),%edx
  712d6c:	b8 64 00 00 00       	mov    $0x64,%eax
  712d71:	2b 45 dc             	sub    -0x24(%rbp),%eax
  712d74:	89 d1                	mov    %edx,%ecx
  712d76:	0f af c8             	imul   %eax,%ecx
  712d79:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  712d7e:	89 c8                	mov    %ecx,%eax
  712d80:	f7 ea                	imul   %edx
  712d82:	c1 fa 05             	sar    $0x5,%edx
  712d85:	89 c8                	mov    %ecx,%eax
  712d87:	c1 f8 1f             	sar    $0x1f,%eax
  712d8a:	29 c2                	sub    %eax,%edx
  712d8c:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  712d93:	89 10                	mov    %edx,(%rax)
  712d95:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  712d9c:	8b 00                	mov    (%rax),%eax
  712d9e:	85 c0                	test   %eax,%eax
  712da0:	7e 24                	jle    712dc6 <KBuySell::~KBuySell()@@Base+0x16a7c>
  712da2:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  712da9:	8b 10                	mov    (%rax),%edx
  712dab:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712daf:	8b 40 24             	mov    0x24(%rax),%eax
  712db2:	39 c2                	cmp    %eax,%edx
  712db4:	7d 10                	jge    712dc6 <KBuySell::~KBuySell()@@Base+0x16a7c>
  712db6:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  712dba:	8b 50 24             	mov    0x24(%rax),%edx
  712dbd:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  712dc4:	89 10                	mov    %edx,(%rax)
  712dc6:	83 7d 84 00          	cmpl   $0x0,-0x7c(%rbp)
  712dca:	7e 14                	jle    712de0 <KBuySell::~KBuySell()@@Base+0x16a96>
  712dcc:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  712dd3:	8b 00                	mov    (%rax),%eax
  712dd5:	85 c0                	test   %eax,%eax
  712dd7:	7f 13                	jg     712dec <KBuySell::~KBuySell()@@Base+0x16aa2>
  712dd9:	b8 00 00 00 00       	mov    $0x0,%eax
  712dde:	eb 11                	jmp    712df1 <KBuySell::~KBuySell()@@Base+0x16aa7>
  712de0:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  712de7:	8b 55 84             	mov    -0x7c(%rbp),%edx
  712dea:	89 10                	mov    %edx,(%rax)
  712dec:	b8 01 00 00 00       	mov    $0x1,%eax
  712df1:	48 81 c4 58 01 00 00 	add    $0x158,%rsp
  712df8:	5b                   	pop    %rbx
  712df9:	41 5c                	pop    %r12
  712dfb:	41 5d                	pop    %r13
  712dfd:	c9                   	leave
  712dfe:	c3                   	ret
