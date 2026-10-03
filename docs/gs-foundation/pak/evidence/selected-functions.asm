
# path-dot-normalization; address authoritative; nearest-symbol labels are not function names

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f55cd4 <KStateChessConfig::~KStateChessConfig()@@Base+0x1e0e>:
  f55cd4:	55                   	push   %rbp
  f55cd5:	48 89 e5             	mov    %rsp,%rbp
  f55cd8:	53                   	push   %rbx
  f55cd9:	48 83 ec 38          	sub    $0x38,%rsp
  f55cdd:	48 89 7d c8          	mov    %rdi,-0x38(%rbp)
  f55ce1:	89 75 c4             	mov    %esi,-0x3c(%rbp)
  f55ce4:	c7 45 d4 00 00 00 00 	movl   $0x0,-0x2c(%rbp)
  f55ceb:	48 8d 05 ce 61 62 00 	lea    0x6261ce(%rip),%rax        # 157bec0 <__lzo_copyright@@Base+0x5137d>
  f55cf2:	48 89 45 d8          	mov    %rax,-0x28(%rbp)
  f55cf6:	48 8b 55 d8          	mov    -0x28(%rbp),%rdx
  f55cfa:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f55cfe:	48 89 d6             	mov    %rdx,%rsi
  f55d01:	48 89 c7             	mov    %rax,%rdi
  f55d04:	e8 df 57 4f ff       	call   44b4e8 <strstr@plt>
  f55d09:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  f55d0d:	48 83 7d e0 00       	cmpq   $0x0,-0x20(%rbp)
  f55d12:	0f 84 9c 00 00 00    	je     f55db4 <KStateChessConfig::~KStateChessConfig()@@Base+0x1eee>
  f55d18:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  f55d1c:	48 83 c0 03          	add    $0x3,%rax
  f55d20:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  f55d24:	eb 1b                	jmp    f55d41 <KStateChessConfig::~KStateChessConfig()@@Base+0x1e7b>
  f55d26:	48 83 6d e0 01       	subq   $0x1,-0x20(%rbp)
  f55d2b:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  f55d2f:	0f b6 00             	movzbl (%rax),%eax
  f55d32:	3c 5c                	cmp    $0x5c,%al
  f55d34:	74 1c                	je     f55d52 <KStateChessConfig::~KStateChessConfig()@@Base+0x1e8c>
  f55d36:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  f55d3a:	0f b6 00             	movzbl (%rax),%eax
  f55d3d:	3c 2f                	cmp    $0x2f,%al
  f55d3f:	74 14                	je     f55d55 <KStateChessConfig::~KStateChessConfig()@@Base+0x1e8f>
  f55d41:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  f55d45:	48 3b 45 c8          	cmp    -0x38(%rbp),%rax
  f55d49:	0f 97 c0             	seta   %al
  f55d4c:	84 c0                	test   %al,%al
  f55d4e:	75 d6                	jne    f55d26 <KStateChessConfig::~KStateChessConfig()@@Base+0x1e60>
  f55d50:	eb 04                	jmp    f55d56 <KStateChessConfig::~KStateChessConfig()@@Base+0x1e90>
  f55d52:	90                   	nop
  f55d53:	eb 01                	jmp    f55d56 <KStateChessConfig::~KStateChessConfig()@@Base+0x1e90>
  f55d55:	90                   	nop
  f55d56:	8b 45 c4             	mov    -0x3c(%rbp),%eax
  f55d59:	48 98                	cltq
  f55d5b:	48 8b 4d c8          	mov    -0x38(%rbp),%rcx
  f55d5f:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  f55d63:	48 89 cb             	mov    %rcx,%rbx
  f55d66:	48 29 d3             	sub    %rdx,%rbx
  f55d69:	48 89 da             	mov    %rbx,%rdx
  f55d6c:	48 01 d0             	add    %rdx,%rax
  f55d6f:	48 83 c0 01          	add    $0x1,%rax
  f55d73:	48 89 c2             	mov    %rax,%rdx
  f55d76:	48 8b 4d e8          	mov    -0x18(%rbp),%rcx
  f55d7a:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  f55d7e:	48 89 ce             	mov    %rcx,%rsi
  f55d81:	48 89 c7             	mov    %rax,%rdi
  f55d84:	e8 9f 52 4f ff       	call   44b028 <memmove@plt>
  f55d89:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f55d8d:	89 c2                	mov    %eax,%edx
  f55d8f:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  f55d93:	89 d1                	mov    %edx,%ecx
  f55d95:	29 c1                	sub    %eax,%ecx
  f55d97:	89 c8                	mov    %ecx,%eax
  f55d99:	89 45 d4             	mov    %eax,-0x2c(%rbp)
  f55d9c:	8b 45 d4             	mov    -0x2c(%rbp),%eax
  f55d9f:	8b 55 c4             	mov    -0x3c(%rbp),%edx
  f55da2:	29 c2                	sub    %eax,%edx
  f55da4:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f55da8:	89 d6                	mov    %edx,%esi
  f55daa:	48 89 c7             	mov    %rax,%rdi
  f55dad:	e8 22 ff ff ff       	call   f55cd4 <KStateChessConfig::~KStateChessConfig()@@Base+0x1e0e>
  f55db2:	eb 0c                	jmp    f55dc0 <KStateChessConfig::~KStateChessConfig()@@Base+0x1efa>
  f55db4:	8b 45 d4             	mov    -0x2c(%rbp),%eax
  f55db7:	8b 55 c4             	mov    -0x3c(%rbp),%edx
  f55dba:	89 d3                	mov    %edx,%ebx
  f55dbc:	29 c3                	sub    %eax,%ebx
  f55dbe:	89 d8                	mov    %ebx,%eax
  f55dc0:	48 83 c4 38          	add    $0x38,%rsp
  f55dc4:	5b                   	pop    %rbx
  f55dc5:	c9                   	leave
  f55dc6:	c3                   	ret
  f55dc7:	55                   	push   %rbp
  f55dc8:	48 89 e5             	mov    %rsp,%rbp
  f55dcb:	53                   	push   %rbx
  f55dcc:	48 83 ec 38          	sub    $0x38,%rsp
  f55dd0:	48 89 7d c8          	mov    %rdi,-0x38(%rbp)
  f55dd4:	89 75 c4             	mov    %esi,-0x3c(%rbp)
  f55dd7:	c7 45 d4 00 00 00 00 	movl   $0x0,-0x2c(%rbp)
  f55dde:	48 8d 05 e0 60 62 00 	lea    0x6260e0(%rip),%rax        # 157bec5 <__lzo_copyright@@Base+0x51382>
  f55de5:	48 89 45 d8          	mov    %rax,-0x28(%rbp)
  f55de9:	48 8b 55 d8          	mov    -0x28(%rbp),%rdx
  f55ded:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f55df1:	48 89 d6             	mov    %rdx,%rsi
  f55df4:	48 89 c7             	mov    %rax,%rdi
  f55df7:	e8 ec 56 4f ff       	call   44b4e8 <strstr@plt>
  f55dfc:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  f55e00:	48 83 7d e0 00       	cmpq   $0x0,-0x20(%rbp)
  f55e05:	74 6a                	je     f55e71 <KStateChessConfig::~KStateChessConfig()@@Base+0x1fab>
  f55e07:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  f55e0b:	48 83 c0 02          	add    $0x2,%rax
  f55e0f:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  f55e13:	8b 45 c4             	mov    -0x3c(%rbp),%eax
  f55e16:	48 98                	cltq
  f55e18:	48 8b 4d c8          	mov    -0x38(%rbp),%rcx
  f55e1c:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  f55e20:	48 89 cb             	mov    %rcx,%rbx
  f55e23:	48 29 d3             	sub    %rdx,%rbx
  f55e26:	48 89 da             	mov    %rbx,%rdx
  f55e29:	48 01 d0             	add    %rdx,%rax
  f55e2c:	48 83 c0 01          	add    $0x1,%rax
  f55e30:	48 89 c2             	mov    %rax,%rdx
  f55e33:	48 8b 4d e8          	mov    -0x18(%rbp),%rcx
  f55e37:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  f55e3b:	48 89 ce             	mov    %rcx,%rsi
  f55e3e:	48 89 c7             	mov    %rax,%rdi
  f55e41:	e8 e2 51 4f ff       	call   44b028 <memmove@plt>
  f55e46:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f55e4a:	89 c2                	mov    %eax,%edx
  f55e4c:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  f55e50:	89 d1                	mov    %edx,%ecx
  f55e52:	29 c1                	sub    %eax,%ecx
  f55e54:	89 c8                	mov    %ecx,%eax
  f55e56:	89 45 d4             	mov    %eax,-0x2c(%rbp)
  f55e59:	8b 45 d4             	mov    -0x2c(%rbp),%eax
  f55e5c:	8b 55 c4             	mov    -0x3c(%rbp),%edx
  f55e5f:	29 c2                	sub    %eax,%edx
  f55e61:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f55e65:	89 d6                	mov    %edx,%esi
  f55e67:	48 89 c7             	mov    %rax,%rdi
  f55e6a:	e8 58 ff ff ff       	call   f55dc7 <KStateChessConfig::~KStateChessConfig()@@Base+0x1f01>
  f55e6f:	eb 0c                	jmp    f55e7d <KStateChessConfig::~KStateChessConfig()@@Base+0x1fb7>
  f55e71:	8b 45 d4             	mov    -0x2c(%rbp),%eax
  f55e74:	8b 55 c4             	mov    -0x3c(%rbp),%edx
  f55e77:	89 d3                	mov    %edx,%ebx
  f55e79:	29 c3                	sub    %eax,%ebx
  f55e7b:	89 d8                	mov    %ebx,%eax
  f55e7d:	48 83 c4 38          	add    $0x38,%rsp
  f55e81:	5b                   	pop    %rbx
  f55e82:	c9                   	leave
  f55e83:	c3                   	ret
  f55e84:	55                   	push   %rbp
  f55e85:	48 89 e5             	mov    %rsp,%rbp
  f55e88:	48 83 ec 10          	sub    $0x10,%rsp
  f55e8c:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  f55e90:	89 75 f4             	mov    %esi,-0xc(%rbp)
  f55e93:	8b 55 f4             	mov    -0xc(%rbp),%edx
  f55e96:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  f55e9a:	89 d6                	mov    %edx,%esi
  f55e9c:	48 89 c7             	mov    %rax,%rdi
  f55e9f:	e8 30 fe ff ff       	call   f55cd4 <KStateChessConfig::~KStateChessConfig()@@Base+0x1e0e>
  f55ea4:	89 c2                	mov    %eax,%edx
  f55ea6:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  f55eaa:	89 d6                	mov    %edx,%esi
  f55eac:	48 89 c7             	mov    %rax,%rdi
  f55eaf:	e8 13 ff ff ff       	call   f55dc7 <KStateChessConfig::~KStateChessConfig()@@Base+0x1f01>
  f55eb4:	c9                   	leave
  f55eb5:	c3                   	ret

# path-prefix-normalization; address authoritative; nearest-symbol labels are not function names

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f56292 <KStateChessConfig::~KStateChessConfig()@@Base+0x23cc>:
  f56292:	55                   	push   %rbp
  f56293:	48 89 e5             	mov    %rsp,%rbp
  f56296:	48 83 ec 20          	sub    $0x20,%rsp
  f5629a:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  f5629e:	48 89 75 e0          	mov    %rsi,-0x20(%rbp)
  f562a2:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  f562a6:	0f b6 00             	movzbl (%rax),%eax
  f562a9:	3c 5c                	cmp    $0x5c,%al
  f562ab:	74 0b                	je     f562b8 <KStateChessConfig::~KStateChessConfig()@@Base+0x23f2>
  f562ad:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  f562b1:	0f b6 00             	movzbl (%rax),%eax
  f562b4:	3c 2f                	cmp    $0x2f,%al
  f562b6:	75 19                	jne    f562d1 <KStateChessConfig::~KStateChessConfig()@@Base+0x240b>
  f562b8:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  f562bc:	48 8d 50 01          	lea    0x1(%rax),%rdx
  f562c0:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f562c4:	48 89 d6             	mov    %rdx,%rsi
  f562c7:	48 89 c7             	mov    %rax,%rdi
  f562ca:	e8 19 51 4f ff       	call   44b3e8 <strcpy@plt>
  f562cf:	eb 26                	jmp    f562f7 <KStateChessConfig::~KStateChessConfig()@@Base+0x2431>
  f562d1:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f562d5:	48 8d 35 64 69 f4 00 	lea    0xf46964(%rip),%rsi        # 1e9cc40 <g_BitMaskTable@@Base+0x2e0>
  f562dc:	48 89 c7             	mov    %rax,%rdi
  f562df:	e8 04 51 4f ff       	call   44b3e8 <strcpy@plt>
  f562e4:	48 8b 55 e0          	mov    -0x20(%rbp),%rdx
  f562e8:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f562ec:	48 89 d6             	mov    %rdx,%rsi
  f562ef:	48 89 c7             	mov    %rax,%rdi
  f562f2:	e8 11 56 4f ff       	call   44b908 <strcat@plt>
  f562f7:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f562fb:	48 89 c7             	mov    %rax,%rdi
  f562fe:	e8 d5 50 4f ff       	call   44b3d8 <strlen@plt>
  f56303:	89 45 fc             	mov    %eax,-0x4(%rbp)
  f56306:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f56309:	8d 50 01             	lea    0x1(%rax),%edx
  f5630c:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f56310:	89 d6                	mov    %edx,%esi
  f56312:	48 89 c7             	mov    %rax,%rdi
  f56315:	e8 6a fb ff ff       	call   f55e84 <KStateChessConfig::~KStateChessConfig()@@Base+0x1fbe>
  f5631a:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f5631e:	48 89 c7             	mov    %rax,%rdi
  f56321:	e8 f6 e9 00 00       	call   f64d1c <KMemList::~KMemList()@@Base+0x40da>
  f56326:	c9                   	leave
  f56327:	c3                   	ret

# filename-hash; address authoritative; nearest-symbol labels are not function names

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5680b <KStateChessConfig::~KStateChessConfig()@@Base+0x2945>:
  f5680b:	55                   	push   %rbp
  f5680c:	48 89 e5             	mov    %rsp,%rbp
  f5680f:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  f56813:	c7 45 f4 00 00 00 00 	movl   $0x0,-0xc(%rbp)
  f5681a:	c6 45 fb 00          	movb   $0x0,-0x5(%rbp)
  f5681e:	c7 45 fc 00 00 00 00 	movl   $0x0,-0x4(%rbp)
  f56825:	eb 6d                	jmp    f56894 <KStateChessConfig::~KStateChessConfig()@@Base+0x29ce>
  f56827:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f5682a:	48 98                	cltq
  f5682c:	48 03 45 e8          	add    -0x18(%rbp),%rax
  f56830:	0f b6 00             	movzbl (%rax),%eax
  f56833:	88 45 fb             	mov    %al,-0x5(%rbp)
  f56836:	80 7d fb 40          	cmpb   $0x40,-0x5(%rbp)
  f5683a:	7e 12                	jle    f5684e <KStateChessConfig::~KStateChessConfig()@@Base+0x2988>
  f5683c:	80 7d fb 5a          	cmpb   $0x5a,-0x5(%rbp)
  f56840:	7f 0c                	jg     f5684e <KStateChessConfig::~KStateChessConfig()@@Base+0x2988>
  f56842:	0f b6 45 fb          	movzbl -0x5(%rbp),%eax
  f56846:	83 c0 20             	add    $0x20,%eax
  f56849:	88 45 fb             	mov    %al,-0x5(%rbp)
  f5684c:	eb 0a                	jmp    f56858 <KStateChessConfig::~KStateChessConfig()@@Base+0x2992>
  f5684e:	80 7d fb 2f          	cmpb   $0x2f,-0x5(%rbp)
  f56852:	75 04                	jne    f56858 <KStateChessConfig::~KStateChessConfig()@@Base+0x2992>
  f56854:	c6 45 fb 5c          	movb   $0x5c,-0x5(%rbp)
  f56858:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f5685b:	8d 50 01             	lea    0x1(%rax),%edx
  f5685e:	0f be 45 fb          	movsbl -0x5(%rbp),%eax
  f56862:	0f af c2             	imul   %edx,%eax
  f56865:	89 c2                	mov    %eax,%edx
  f56867:	03 55 f4             	add    -0xc(%rbp),%edx
  f5686a:	81 fa 0b 00 00 80    	cmp    $0x8000000b,%edx
  f56870:	0f 93 c0             	setae  %al
  f56873:	0f b6 c0             	movzbl %al,%eax
  f56876:	69 c0 0b 00 00 80    	imul   $0x8000000b,%eax,%eax
  f5687c:	89 d1                	mov    %edx,%ecx
  f5687e:	29 c1                	sub    %eax,%ecx
  f56880:	89 c8                	mov    %ecx,%eax
  f56882:	89 c2                	mov    %eax,%edx
  f56884:	c1 e2 04             	shl    $0x4,%edx
  f56887:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  f5688a:	89 45 f4             	mov    %eax,-0xc(%rbp)
  f5688d:	f7 5d f4             	negl   -0xc(%rbp)
  f56890:	83 45 fc 01          	addl   $0x1,-0x4(%rbp)
  f56894:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f56897:	48 98                	cltq
  f56899:	48 03 45 e8          	add    -0x18(%rbp),%rax
  f5689d:	0f b6 00             	movzbl (%rax),%eax
  f568a0:	84 c0                	test   %al,%al
  f568a2:	0f 95 c0             	setne  %al
  f568a5:	84 c0                	test   %al,%al
  f568a7:	0f 85 7a ff ff ff    	jne    f56827 <KStateChessConfig::~KStateChessConfig()@@Base+0x2961>
  f568ad:	8b 45 f4             	mov    -0xc(%rbp),%eax
  f568b0:	35 78 56 34 12       	xor    $0x12345678,%eax
  f568b5:	c9                   	leave
  f568b6:	c3                   	ret

# ascii-lowercase; address authoritative; nearest-symbol labels are not function names

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f64d1c <KMemList::~KMemList()@@Base+0x40da>:
  f64d1c:	55                   	push   %rbp
  f64d1d:	48 89 e5             	mov    %rsp,%rbp
  f64d20:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  f64d24:	48 83 7d e8 00       	cmpq   $0x0,-0x18(%rbp)
  f64d29:	74 47                	je     f64d72 <KMemList::~KMemList()@@Base+0x4130>
  f64d2b:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f64d2f:	48 89 45 f8          	mov    %rax,-0x8(%rbp)
  f64d33:	eb 2d                	jmp    f64d62 <KMemList::~KMemList()@@Base+0x4120>
  f64d35:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  f64d39:	0f b6 00             	movzbl (%rax),%eax
  f64d3c:	3c 40                	cmp    $0x40,%al
  f64d3e:	7e 1d                	jle    f64d5d <KMemList::~KMemList()@@Base+0x411b>
  f64d40:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  f64d44:	0f b6 00             	movzbl (%rax),%eax
  f64d47:	3c 5a                	cmp    $0x5a,%al
  f64d49:	7f 12                	jg     f64d5d <KMemList::~KMemList()@@Base+0x411b>
  f64d4b:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  f64d4f:	0f b6 00             	movzbl (%rax),%eax
  f64d52:	83 c0 20             	add    $0x20,%eax
  f64d55:	89 c2                	mov    %eax,%edx
  f64d57:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  f64d5b:	88 10                	mov    %dl,(%rax)
  f64d5d:	48 83 45 f8 01       	addq   $0x1,-0x8(%rbp)
  f64d62:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  f64d66:	0f b6 00             	movzbl (%rax),%eax
  f64d69:	84 c0                	test   %al,%al
  f64d6b:	0f 95 c0             	setne  %al
  f64d6e:	84 c0                	test   %al,%al
  f64d70:	75 c3                	jne    f64d35 <KMemList::~KMemList()@@Base+0x40f3>
  f64d72:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f64d76:	c9                   	leave
  f64d77:	c3                   	ret

# pack-list-lookup; address authoritative; nearest-symbol labels are not function names

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5e7de <KPackList::~KPackList()@@Base+0x86>:
  f5e7de:	55                   	push   %rbp
  f5e7df:	48 89 e5             	mov    %rsp,%rbp
  f5e7e2:	48 83 ec 30          	sub    $0x30,%rsp
  f5e7e6:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  f5e7ea:	89 75 e4             	mov    %esi,-0x1c(%rbp)
  f5e7ed:	48 89 55 d8          	mov    %rdx,-0x28(%rbp)
  f5e7f1:	c7 45 f8 00 00 00 00 	movl   $0x0,-0x8(%rbp)
  f5e7f8:	c7 45 fc 00 00 00 00 	movl   $0x0,-0x4(%rbp)
  f5e7ff:	eb 35                	jmp    f5e836 <KPackList::~KPackList()@@Base+0xde>
  f5e801:	8b 55 fc             	mov    -0x4(%rbp),%edx
  f5e804:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f5e808:	48 63 d2             	movslq %edx,%rdx
  f5e80b:	48 8b 04 d0          	mov    (%rax,%rdx,8),%rax
  f5e80f:	48 8b 55 d8          	mov    -0x28(%rbp),%rdx
  f5e813:	8b 4d e4             	mov    -0x1c(%rbp),%ecx
  f5e816:	89 ce                	mov    %ecx,%esi
  f5e818:	48 89 c7             	mov    %rax,%rdi
  f5e81b:	e8 18 41 02 00       	call   f82938 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xff4>
  f5e820:	85 c0                	test   %eax,%eax
  f5e822:	0f 95 c0             	setne  %al
  f5e825:	84 c0                	test   %al,%al
  f5e827:	74 09                	je     f5e832 <KPackList::~KPackList()@@Base+0xda>
  f5e829:	c7 45 f8 01 00 00 00 	movl   $0x1,-0x8(%rbp)
  f5e830:	eb 18                	jmp    f5e84a <KPackList::~KPackList()@@Base+0xf2>
  f5e832:	83 45 fc 01          	addl   $0x1,-0x4(%rbp)
  f5e836:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f5e83a:	8b 80 00 01 00 00    	mov    0x100(%rax),%eax
  f5e840:	3b 45 fc             	cmp    -0x4(%rbp),%eax
  f5e843:	0f 9f c0             	setg   %al
  f5e846:	84 c0                	test   %al,%al
  f5e848:	75 b7                	jne    f5e801 <KPackList::~KPackList()@@Base+0xa9>
  f5e84a:	8b 45 f8             	mov    -0x8(%rbp),%eax
  f5e84d:	c9                   	leave
  f5e84e:	c3                   	ret
  f5e84f:	90                   	nop
  f5e850:	55                   	push   %rbp
  f5e851:	48 89 e5             	mov    %rsp,%rbp
  f5e854:	48 81 ec 30 01 00 00 	sub    $0x130,%rsp
  f5e85b:	48 89 bd e8 fe ff ff 	mov    %rdi,-0x118(%rbp)
  f5e862:	48 89 b5 e0 fe ff ff 	mov    %rsi,-0x120(%rbp)
  f5e869:	48 89 95 d8 fe ff ff 	mov    %rdx,-0x128(%rbp)
  f5e870:	c7 45 f8 00 00 00 00 	movl   $0x0,-0x8(%rbp)
  f5e877:	48 83 bd e0 fe ff ff 	cmpq   $0x0,-0x120(%rbp)
  f5e87e:	00 
  f5e87f:	74 62                	je     f5e8e3 <KPackList::~KPackList()@@Base+0x18b>
  f5e881:	48 8b 85 e0 fe ff ff 	mov    -0x120(%rbp),%rax
  f5e888:	0f b6 00             	movzbl (%rax),%eax
  f5e88b:	84 c0                	test   %al,%al
  f5e88d:	74 54                	je     f5e8e3 <KPackList::~KPackList()@@Base+0x18b>
  f5e88f:	c6 85 f0 fe ff ff 2f 	movb   $0x2f,-0x110(%rbp)
  f5e896:	48 8b 85 e0 fe ff ff 	mov    -0x120(%rbp),%rax
  f5e89d:	48 8d 95 f0 fe ff ff 	lea    -0x110(%rbp),%rdx
  f5e8a4:	48 83 c2 01          	add    $0x1,%rdx
  f5e8a8:	48 89 c6             	mov    %rax,%rsi
  f5e8ab:	48 89 d7             	mov    %rdx,%rdi
  f5e8ae:	e8 df 79 ff ff       	call   f56292 <KStateChessConfig::~KStateChessConfig()@@Base+0x23cc>
  f5e8b3:	48 8d 85 f0 fe ff ff 	lea    -0x110(%rbp),%rax
  f5e8ba:	48 89 c7             	mov    %rax,%rdi
  f5e8bd:	e8 49 7f ff ff       	call   f5680b <KStateChessConfig::~KStateChessConfig()@@Base+0x2945>
  f5e8c2:	89 45 fc             	mov    %eax,-0x4(%rbp)
  f5e8c5:	48 8b 95 d8 fe ff ff 	mov    -0x128(%rbp),%rdx
  f5e8cc:	8b 4d fc             	mov    -0x4(%rbp),%ecx
  f5e8cf:	48 8b 85 e8 fe ff ff 	mov    -0x118(%rbp),%rax
  f5e8d6:	89 ce                	mov    %ecx,%esi
  f5e8d8:	48 89 c7             	mov    %rax,%rdi
  f5e8db:	e8 fe fe ff ff       	call   f5e7de <KPackList::~KPackList()@@Base+0x86>
  f5e8e0:	89 45 f8             	mov    %eax,-0x8(%rbp)
  f5e8e3:	8b 45 f8             	mov    -0x8(%rbp),%eax
  f5e8e6:	c9                   	leave
  f5e8e7:	c3                   	ret

# read-header-index; address authoritative; nearest-symbol labels are not function names

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f81bc4 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x280>:
  f81bc4:	55                   	push   %rbp
  f81bc5:	48 89 e5             	mov    %rsp,%rbp
  f81bc8:	48 83 ec 50          	sub    $0x50,%rsp
  f81bcc:	48 89 7d c8          	mov    %rdi,-0x38(%rbp)
  f81bd0:	48 89 75 c0          	mov    %rsi,-0x40(%rbp)
  f81bd4:	89 55 bc             	mov    %edx,-0x44(%rbp)
  f81bd7:	48 8b 05 da a7 f0 00 	mov    0xf0a7da(%rip),%rax        # 1e8c3b8 <XPackFile::ms_HasInitialize@@Base-0x2a77fbc>
  f81bde:	8b 00                	mov    (%rax),%eax
  f81be0:	85 c0                	test   %eax,%eax
  f81be2:	75 0a                	jne    f81bee <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2aa>
  f81be4:	b8 00 00 00 00       	mov    $0x0,%eax
  f81be9:	e9 c4 01 00 00       	jmp    f81db2 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x46e>
  f81bee:	c6 45 fb 00          	movb   $0x0,-0x5(%rbp)
  f81bf2:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81bf6:	48 89 c7             	mov    %rax,%rdi
  f81bf9:	e8 ea 03 00 00       	call   f81fe8 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x6a4>
  f81bfe:	48 8b 05 13 ae f0 00 	mov    0xf0ae13(%rip),%rax        # 1e8ca18 <XPackFile::ms_ReadCritical@@Base-0x2a77968>
  f81c05:	48 89 c7             	mov    %rax,%rdi
  f81c08:	e8 eb 95 4c ff       	call   44b1f8 <pthread_mutex_lock@plt>
  f81c0d:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81c11:	8b 55 bc             	mov    -0x44(%rbp),%edx
  f81c14:	89 50 28             	mov    %edx,0x28(%rax)
  f81c17:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81c1b:	48 8b 4d c0          	mov    -0x40(%rbp),%rcx
  f81c1f:	ba 00 00 00 00       	mov    $0x0,%edx
  f81c24:	48 89 ce             	mov    %rcx,%rsi
  f81c27:	48 89 c7             	mov    %rax,%rdi
  f81c2a:	e8 9f f3 ff ff       	call   f80fce <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x19d4>
  f81c2f:	85 c0                	test   %eax,%eax
  f81c31:	0f 95 c0             	setne  %al
  f81c34:	84 c0                	test   %al,%al
  f81c36:	0f 84 4c 01 00 00    	je     f81d88 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x444>
  f81c3c:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81c40:	48 89 c7             	mov    %rax,%rdi
  f81c43:	e8 ac f8 ff ff       	call   f814f4 <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1efa>
  f81c48:	48 8b 55 c8          	mov    -0x38(%rbp),%rdx
  f81c4c:	89 42 20             	mov    %eax,0x20(%rdx)
  f81c4f:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81c53:	8b 40 20             	mov    0x20(%rax),%eax
  f81c56:	83 f8 20             	cmp    $0x20,%eax
  f81c59:	0f 86 0d 01 00 00    	jbe    f81d6c <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x428>
  f81c5f:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81c63:	48 8d 4d d0          	lea    -0x30(%rbp),%rcx
  f81c67:	ba 20 00 00 00       	mov    $0x20,%edx
  f81c6c:	48 89 ce             	mov    %rcx,%rsi
  f81c6f:	48 89 c7             	mov    %rax,%rdi
  f81c72:	e8 25 f6 ff ff       	call   f8129c <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1ca2>
  f81c77:	83 f8 20             	cmp    $0x20,%eax
  f81c7a:	0f 95 c0             	setne  %al
  f81c7d:	84 c0                	test   %al,%al
  f81c7f:	0f 85 ea 00 00 00    	jne    f81d6f <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x42b>
  f81c85:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  f81c89:	8b 00                	mov    (%rax),%eax
  f81c8b:	3d 4b 41 50 4b       	cmp    $0x4b50414b,%eax
  f81c90:	0f 85 dc 00 00 00    	jne    f81d72 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x42e>
  f81c96:	8b 45 d4             	mov    -0x2c(%rbp),%eax
  f81c99:	85 c0                	test   %eax,%eax
  f81c9b:	0f 84 d4 00 00 00    	je     f81d75 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x431>
  f81ca1:	8b 45 d8             	mov    -0x28(%rbp),%eax
  f81ca4:	83 f8 1f             	cmp    $0x1f,%eax
  f81ca7:	0f 86 cb 00 00 00    	jbe    f81d78 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x434>
  f81cad:	8b 55 d8             	mov    -0x28(%rbp),%edx
  f81cb0:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81cb4:	8b 40 20             	mov    0x20(%rax),%eax
  f81cb7:	39 c2                	cmp    %eax,%edx
  f81cb9:	0f 83 bc 00 00 00    	jae    f81d7b <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x437>
  f81cbf:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f81cc2:	83 f8 1f             	cmp    $0x1f,%eax
  f81cc5:	0f 86 b3 00 00 00    	jbe    f81d7e <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x43a>
  f81ccb:	8b 55 dc             	mov    -0x24(%rbp),%edx
  f81cce:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81cd2:	8b 40 20             	mov    0x20(%rax),%eax
  f81cd5:	39 c2                	cmp    %eax,%edx
  f81cd7:	0f 83 a4 00 00 00    	jae    f81d81 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x43d>
  f81cdd:	8b 45 d4             	mov    -0x2c(%rbp),%eax
  f81ce0:	c1 e0 04             	shl    $0x4,%eax
  f81ce3:	89 45 fc             	mov    %eax,-0x4(%rbp)
  f81ce6:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f81ce9:	48 89 c7             	mov    %rax,%rdi
  f81cec:	e8 0f 2e 3d 00       	call   1354b00 <__libc_malloc@@Base>
  f81cf1:	48 89 c2             	mov    %rax,%rdx
  f81cf4:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81cf8:	48 89 50 30          	mov    %rdx,0x30(%rax)
  f81cfc:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81d00:	48 8b 40 30          	mov    0x30(%rax),%rax
  f81d04:	48 85 c0             	test   %rax,%rax
  f81d07:	74 1f                	je     f81d28 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x3e4>
  f81d09:	8b 45 d8             	mov    -0x28(%rbp),%eax
  f81d0c:	89 c1                	mov    %eax,%ecx
  f81d0e:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81d12:	ba 00 00 00 00       	mov    $0x0,%edx
  f81d17:	89 ce                	mov    %ecx,%esi
  f81d19:	48 89 c7             	mov    %rax,%rdi
  f81d1c:	e8 3d f7 ff ff       	call   f8145e <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1e64>
  f81d21:	8b 55 d8             	mov    -0x28(%rbp),%edx
  f81d24:	39 d0                	cmp    %edx,%eax
  f81d26:	74 07                	je     f81d2f <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x3eb>
  f81d28:	b8 01 00 00 00       	mov    $0x1,%eax
  f81d2d:	eb 05                	jmp    f81d34 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x3f0>
  f81d2f:	b8 00 00 00 00       	mov    $0x0,%eax
  f81d34:	84 c0                	test   %al,%al
  f81d36:	75 4c                	jne    f81d84 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x440>
  f81d38:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81d3c:	48 8b 48 30          	mov    0x30(%rax),%rcx
  f81d40:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81d44:	8b 55 fc             	mov    -0x4(%rbp),%edx
  f81d47:	48 89 ce             	mov    %rcx,%rsi
  f81d4a:	48 89 c7             	mov    %rax,%rdi
  f81d4d:	e8 4a f5 ff ff       	call   f8129c <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1ca2>
  f81d52:	3b 45 fc             	cmp    -0x4(%rbp),%eax
  f81d55:	0f 95 c0             	setne  %al
  f81d58:	84 c0                	test   %al,%al
  f81d5a:	75 2b                	jne    f81d87 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x443>
  f81d5c:	8b 55 d4             	mov    -0x2c(%rbp),%edx
  f81d5f:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81d63:	89 50 24             	mov    %edx,0x24(%rax)
  f81d66:	c6 45 fb 01          	movb   $0x1,-0x5(%rbp)
  f81d6a:	eb 1c                	jmp    f81d88 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x444>
  f81d6c:	90                   	nop
  f81d6d:	eb 19                	jmp    f81d88 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x444>
  f81d6f:	90                   	nop
  f81d70:	eb 16                	jmp    f81d88 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x444>
  f81d72:	90                   	nop
  f81d73:	eb 13                	jmp    f81d88 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x444>
  f81d75:	90                   	nop
  f81d76:	eb 10                	jmp    f81d88 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x444>
  f81d78:	90                   	nop
  f81d79:	eb 0d                	jmp    f81d88 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x444>
  f81d7b:	90                   	nop
  f81d7c:	eb 0a                	jmp    f81d88 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x444>
  f81d7e:	90                   	nop
  f81d7f:	eb 07                	jmp    f81d88 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x444>
  f81d81:	90                   	nop
  f81d82:	eb 04                	jmp    f81d88 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x444>
  f81d84:	90                   	nop
  f81d85:	eb 01                	jmp    f81d88 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x444>
  f81d87:	90                   	nop
  f81d88:	48 8b 05 89 ac f0 00 	mov    0xf0ac89(%rip),%rax        # 1e8ca18 <XPackFile::ms_ReadCritical@@Base-0x2a77968>
  f81d8f:	48 89 c7             	mov    %rax,%rdi
  f81d92:	e8 c1 93 4c ff       	call   44b158 <pthread_mutex_unlock@plt>
  f81d97:	0f b6 45 fb          	movzbl -0x5(%rbp),%eax
  f81d9b:	83 f0 01             	xor    $0x1,%eax
  f81d9e:	84 c0                	test   %al,%al
  f81da0:	74 0c                	je     f81dae <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x46a>
  f81da2:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81da6:	48 89 c7             	mov    %rax,%rdi
  f81da9:	e8 3a 02 00 00       	call   f81fe8 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x6a4>
  f81dae:	0f b6 45 fb          	movzbl -0x5(%rbp),%eax
  f81db2:	c9                   	leave
  f81db3:	c3                   	ret

# dispatch-decompression; address authoritative; nearest-symbol labels are not function names

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f823c4 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xa80>:
  f823c4:	55                   	push   %rbp
  f823c5:	48 89 e5             	mov    %rsp,%rbp
  f823c8:	53                   	push   %rbx
  f823c9:	48 83 ec 38          	sub    $0x38,%rsp
  f823cd:	48 89 7d d8          	mov    %rdi,-0x28(%rbp)
  f823d1:	48 89 75 d0          	mov    %rsi,-0x30(%rbp)
  f823d5:	89 55 cc             	mov    %edx,-0x34(%rbp)
  f823d8:	89 4d c8             	mov    %ecx,-0x38(%rbp)
  f823db:	44 89 45 c4          	mov    %r8d,-0x3c(%rbp)
  f823df:	44 89 4d c0          	mov    %r9d,-0x40(%rbp)
  f823e3:	c7 45 e4 00 00 00 00 	movl   $0x0,-0x1c(%rbp)
  f823ea:	83 7d c8 00          	cmpl   $0x0,-0x38(%rbp)
  f823ee:	75 2d                	jne    f8241d <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xad9>
  f823f0:	8b 45 cc             	mov    -0x34(%rbp),%eax
  f823f3:	3b 45 c0             	cmp    -0x40(%rbp),%eax
  f823f6:	0f 85 ad 00 00 00    	jne    f824a9 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xb65>
  f823fc:	8b 4d c0             	mov    -0x40(%rbp),%ecx
  f823ff:	8b 55 c4             	mov    -0x3c(%rbp),%edx
  f82402:	48 8b 5d d0          	mov    -0x30(%rbp),%rbx
  f82406:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f8240a:	48 89 de             	mov    %rbx,%rsi
  f8240d:	48 89 c7             	mov    %rax,%rdi
  f82410:	e8 2b ff ff ff       	call   f82340 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x9fc>
  f82415:	89 45 e4             	mov    %eax,-0x1c(%rbp)
  f82418:	e9 8c 00 00 00       	jmp    f824a9 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xb65>
  f8241d:	8b 45 c0             	mov    -0x40(%rbp),%eax
  f82420:	48 89 c7             	mov    %rax,%rdi
  f82423:	e8 d8 26 3d 00       	call   1354b00 <__libc_malloc@@Base>
  f82428:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  f8242c:	48 83 7d e8 00       	cmpq   $0x0,-0x18(%rbp)
  f82431:	74 76                	je     f824a9 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xb65>
  f82433:	81 7d c8 00 00 00 20 	cmpl   $0x20000000,-0x38(%rbp)
  f8243a:	75 24                	jne    f82460 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xb1c>
  f8243c:	8b 4d c0             	mov    -0x40(%rbp),%ecx
  f8243f:	8b 55 c4             	mov    -0x3c(%rbp),%edx
  f82442:	48 8b 5d e8          	mov    -0x18(%rbp),%rbx
  f82446:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f8244a:	48 89 de             	mov    %rbx,%rsi
  f8244d:	48 89 c7             	mov    %rax,%rdi
  f82450:	e8 eb fe ff ff       	call   f82340 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x9fc>
  f82455:	85 c0                	test   %eax,%eax
  f82457:	74 07                	je     f82460 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xb1c>
  f82459:	b8 01 00 00 00       	mov    $0x1,%eax
  f8245e:	eb 05                	jmp    f82465 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xb21>
  f82460:	b8 00 00 00 00       	mov    $0x0,%eax
  f82465:	84 c0                	test   %al,%al
  f82467:	74 34                	je     f8249d <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xb59>
  f82469:	8b 45 cc             	mov    -0x34(%rbp),%eax
  f8246c:	89 45 e0             	mov    %eax,-0x20(%rbp)
  f8246f:	48 8b 55 d0          	mov    -0x30(%rbp),%rdx
  f82473:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f82477:	48 8d 4d e0          	lea    -0x20(%rbp),%rcx
  f8247b:	8b 5d c0             	mov    -0x40(%rbp),%ebx
  f8247e:	41 b8 00 00 00 00    	mov    $0x0,%r8d
  f82484:	89 de                	mov    %ebx,%esi
  f82486:	48 89 c7             	mov    %rax,%rdi
  f82489:	e8 ea 17 00 00       	call   f83c78 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2334>
  f8248e:	8b 45 e0             	mov    -0x20(%rbp),%eax
  f82491:	3b 45 cc             	cmp    -0x34(%rbp),%eax
  f82494:	0f 94 c0             	sete   %al
  f82497:	0f b6 c0             	movzbl %al,%eax
  f8249a:	89 45 e4             	mov    %eax,-0x1c(%rbp)
  f8249d:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f824a1:	48 89 c7             	mov    %rax,%rdi
  f824a4:	e8 17 1f 3d 00       	call   13543c0 <operator delete[](void*)@@Base>
  f824a9:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  f824ac:	48 83 c4 38          	add    $0x38,%rsp
  f824b0:	5b                   	pop    %rbx
  f824b1:	c9                   	leave
  f824b2:	c3                   	ret
  f824b3:	90                   	nop

# binary-search; address authoritative; nearest-symbol labels are not function names

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f82890 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xf4c>:
  f82890:	55                   	push   %rbp
  f82891:	48 89 e5             	mov    %rsp,%rbp
  f82894:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  f82898:	89 75 e4             	mov    %esi,-0x1c(%rbp)
  f8289b:	c7 45 f4 00 00 00 00 	movl   $0x0,-0xc(%rbp)
  f828a2:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f828a6:	8b 40 24             	mov    0x24(%rax),%eax
  f828a9:	83 e8 01             	sub    $0x1,%eax
  f828ac:	89 45 f8             	mov    %eax,-0x8(%rbp)
  f828af:	eb 62                	jmp    f82913 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xfcf>
  f828b1:	8b 45 f8             	mov    -0x8(%rbp),%eax
  f828b4:	8b 55 f4             	mov    -0xc(%rbp),%edx
  f828b7:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  f828ba:	89 c2                	mov    %eax,%edx
  f828bc:	c1 ea 1f             	shr    $0x1f,%edx
  f828bf:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  f828c2:	d1 f8                	sar    $1,%eax
  f828c4:	89 45 fc             	mov    %eax,-0x4(%rbp)
  f828c7:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f828cb:	48 8b 40 30          	mov    0x30(%rax),%rax
  f828cf:	8b 55 fc             	mov    -0x4(%rbp),%edx
  f828d2:	48 63 d2             	movslq %edx,%rdx
  f828d5:	48 c1 e2 04          	shl    $0x4,%rdx
  f828d9:	48 01 d0             	add    %rdx,%rax
  f828dc:	8b 00                	mov    (%rax),%eax
  f828de:	3b 45 e4             	cmp    -0x1c(%rbp),%eax
  f828e1:	76 0b                	jbe    f828ee <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xfaa>
  f828e3:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f828e6:	83 e8 01             	sub    $0x1,%eax
  f828e9:	89 45 f8             	mov    %eax,-0x8(%rbp)
  f828ec:	eb 25                	jmp    f82913 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xfcf>
  f828ee:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f828f2:	48 8b 40 30          	mov    0x30(%rax),%rax
  f828f6:	8b 55 fc             	mov    -0x4(%rbp),%edx
  f828f9:	48 63 d2             	movslq %edx,%rdx
  f828fc:	48 c1 e2 04          	shl    $0x4,%rdx
  f82900:	48 01 d0             	add    %rdx,%rax
  f82903:	8b 00                	mov    (%rax),%eax
  f82905:	3b 45 e4             	cmp    -0x1c(%rbp),%eax
  f82908:	73 18                	jae    f82922 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xfde>
  f8290a:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f8290d:	83 c0 01             	add    $0x1,%eax
  f82910:	89 45 f4             	mov    %eax,-0xc(%rbp)
  f82913:	8b 45 f4             	mov    -0xc(%rbp),%eax
  f82916:	3b 45 f8             	cmp    -0x8(%rbp),%eax
  f82919:	0f 9e c0             	setle  %al
  f8291c:	84 c0                	test   %al,%al
  f8291e:	75 91                	jne    f828b1 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xf6d>
  f82920:	eb 01                	jmp    f82923 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xfdf>
  f82922:	90                   	nop
  f82923:	8b 45 f4             	mov    -0xc(%rbp),%eax
  f82926:	3b 45 f8             	cmp    -0x8(%rbp),%eax
  f82929:	7f 05                	jg     f82930 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xfec>
  f8292b:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f8292e:	eb 05                	jmp    f82935 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xff1>
  f82930:	b8 ff ff ff ff       	mov    $0xffffffff,%eax
  f82935:	c9                   	leave
  f82936:	c3                   	ret
  f82937:	90                   	nop

# member-read; address authoritative; nearest-symbol labels are not function names

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f82ad4 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x1190>:
  f82ad4:	55                   	push   %rbp
  f82ad5:	48 89 e5             	mov    %rsp,%rbp
  f82ad8:	53                   	push   %rbx
  f82ad9:	48 83 ec 28          	sub    $0x28,%rsp
  f82add:	48 89 7d d8          	mov    %rdi,-0x28(%rbp)
  f82ae1:	89 75 d4             	mov    %esi,-0x2c(%rbp)
  f82ae4:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f82ae8:	48 8b 40 30          	mov    0x30(%rax),%rax
  f82aec:	8b 55 d4             	mov    -0x2c(%rbp),%edx
  f82aef:	48 63 d2             	movslq %edx,%rdx
  f82af2:	48 c1 e2 04          	shl    $0x4,%rdx
  f82af6:	48 01 d0             	add    %rdx,%rax
  f82af9:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  f82afd:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  f82b01:	8b 40 08             	mov    0x8(%rax),%eax
  f82b04:	89 c0                	mov    %eax,%eax
  f82b06:	48 89 c7             	mov    %rax,%rdi
  f82b09:	e8 f2 1f 3d 00       	call   1354b00 <__libc_malloc@@Base>
  f82b0e:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  f82b12:	48 83 7d e8 00       	cmpq   $0x0,-0x18(%rbp)
  f82b17:	0f 84 ba 00 00 00    	je     f82bd7 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x1293>
  f82b1d:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  f82b21:	8b 40 0c             	mov    0xc(%rax),%eax
  f82b24:	25 00 00 00 10       	and    $0x10000000,%eax
  f82b29:	85 c0                	test   %eax,%eax
  f82b2b:	0f 85 a6 00 00 00    	jne    f82bd7 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x1293>
  f82b31:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f82b35:	48 8b 40 30          	mov    0x30(%rax),%rax
  f82b39:	8b 55 d4             	mov    -0x2c(%rbp),%edx
  f82b3c:	48 63 d2             	movslq %edx,%rdx
  f82b3f:	48 c1 e2 04          	shl    $0x4,%rdx
  f82b43:	48 01 d0             	add    %rdx,%rax
  f82b46:	8b 40 0c             	mov    0xc(%rax),%eax
  f82b49:	89 c7                	mov    %eax,%edi
  f82b4b:	81 e7 ff ff ff 07    	and    $0x7ffffff,%edi
  f82b51:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f82b55:	48 8b 40 30          	mov    0x30(%rax),%rax
  f82b59:	8b 55 d4             	mov    -0x2c(%rbp),%edx
  f82b5c:	48 63 d2             	movslq %edx,%rdx
  f82b5f:	48 c1 e2 04          	shl    $0x4,%rdx
  f82b63:	48 01 d0             	add    %rdx,%rax
  f82b66:	8b 70 04             	mov    0x4(%rax),%esi
  f82b69:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f82b6d:	48 8b 40 30          	mov    0x30(%rax),%rax
  f82b71:	8b 55 d4             	mov    -0x2c(%rbp),%edx
  f82b74:	48 63 d2             	movslq %edx,%rdx
  f82b77:	48 c1 e2 04          	shl    $0x4,%rdx
  f82b7b:	48 01 d0             	add    %rdx,%rax
  f82b7e:	8b 40 0c             	mov    0xc(%rax),%eax
  f82b81:	89 c1                	mov    %eax,%ecx
  f82b83:	81 e1 00 00 00 f0    	and    $0xf0000000,%ecx
  f82b89:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f82b8d:	48 8b 40 30          	mov    0x30(%rax),%rax
  f82b91:	8b 55 d4             	mov    -0x2c(%rbp),%edx
  f82b94:	48 63 d2             	movslq %edx,%rdx
  f82b97:	48 c1 e2 04          	shl    $0x4,%rdx
  f82b9b:	48 01 d0             	add    %rdx,%rax
  f82b9e:	8b 50 08             	mov    0x8(%rax),%edx
  f82ba1:	48 8b 5d e8          	mov    -0x18(%rbp),%rbx
  f82ba5:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f82ba9:	41 89 f9             	mov    %edi,%r9d
  f82bac:	41 89 f0             	mov    %esi,%r8d
  f82baf:	48 89 de             	mov    %rbx,%rsi
  f82bb2:	48 89 c7             	mov    %rax,%rdi
  f82bb5:	e8 0a f8 ff ff       	call   f823c4 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xa80>
  f82bba:	85 c0                	test   %eax,%eax
  f82bbc:	0f 94 c0             	sete   %al
  f82bbf:	84 c0                	test   %al,%al
  f82bc1:	74 14                	je     f82bd7 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x1293>
  f82bc3:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f82bc7:	48 89 c7             	mov    %rax,%rdi
  f82bca:	e8 f1 17 3d 00       	call   13543c0 <operator delete[](void*)@@Base>
  f82bcf:	48 c7 45 e8 00 00 00 	movq   $0x0,-0x18(%rbp)
  f82bd6:	00 
  f82bd7:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f82bdb:	48                   	rex.W
  f82bdc:	83                   	.byte 0x83
  f82bdd:	c4                   	.byte 0xc4

# fragment-header; address authoritative; nearest-symbol labels are not function names

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f82fca <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x1686>:
  f82fca:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f82fce:	48 8b 40 30          	mov    0x30(%rax),%rax
  f82fd2:	8b 55 bc             	mov    -0x44(%rbp),%edx
  f82fd5:	48 63 d2             	movslq %edx,%rdx
  f82fd8:	48 c1 e2 04          	shl    $0x4,%rdx
  f82fdc:	48 01 d0             	add    %rdx,%rax
  f82fdf:	8b 50 04             	mov    0x4(%rax),%edx
  f82fe2:	48 8d 5d d0          	lea    -0x30(%rbp),%rbx
  f82fe6:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f82fea:	b9 08 00 00 00       	mov    $0x8,%ecx
  f82fef:	48 89 de             	mov    %rbx,%rsi
  f82ff2:	48 89 c7             	mov    %rax,%rdi
  f82ff5:	e8 46 f3 ff ff       	call   f82340 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x9fc>
  f82ffa:	85 c0                	test   %eax,%eax
  f82ffc:	0f 95 c0             	setne  %al
  f82fff:	84 c0                	test   %al,%al
  f83001:	0f 84 0b 01 00 00    	je     f83112 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x17ce>
  f83007:	8b 45 d0             	mov    -0x30(%rbp),%eax
  f8300a:	48 98                	cltq
  f8300c:	89 c2                	mov    %eax,%edx
  f8300e:	89 d0                	mov    %edx,%eax
  f83010:	01 c0                	add    %eax,%eax
  f83012:	01 d0                	add    %edx,%eax
  f83014:	c1 e0 02             	shl    $0x2,%eax
  f83017:	89 45 ec             	mov    %eax,-0x14(%rbp)
  f8301a:	44 8b 65 e4          	mov    -0x1c(%rbp),%r12d
  f8301e:	8b 45 ec             	mov    -0x14(%rbp),%eax
  f83021:	48 98                	cltq
  f83023:	48 89 c7             	mov    %rax,%rdi
  f83026:	e8 d5 1a 3d 00       	call   1354b00 <__libc_malloc@@Base>
  f8302b:	48 89 c1             	mov    %rax,%rcx
  f8302e:	48 8b 1d b3 8d f0 00 	mov    0xf08db3(%rip),%rbx        # 1e8bde8 <XPackFile::ms_ElemFileCache@@Base-0x2a783f8>
  f83035:	49 63 d4             	movslq %r12d,%rdx
  f83038:	48 89 d0             	mov    %rdx,%rax
  f8303b:	48 c1 e0 02          	shl    $0x2,%rax
  f8303f:	48 01 d0             	add    %rdx,%rax
  f83042:	48 c1 e0 03          	shl    $0x3,%rax
  f83046:	48 8d 04 03          	lea    (%rbx,%rax,1),%rax
  f8304a:	48 83 c0 20          	add    $0x20,%rax
  f8304e:	48 89 08             	mov    %rcx,(%rax)
  f83051:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  f83054:	48 8b 0d 8d 8d f0 00 	mov    0xf08d8d(%rip),%rcx        # 1e8bde8 <XPackFile::ms_ElemFileCache@@Base-0x2a783f8>
  f8305b:	48 63 d0             	movslq %eax,%rdx
  f8305e:	48 89 d0             	mov    %rdx,%rax
  f83061:	48 c1 e0 02          	shl    $0x2,%rax
  f83065:	48 01 d0             	add    %rdx,%rax
  f83068:	48 c1 e0 03          	shl    $0x3,%rax
  f8306c:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  f83070:	48 83 c0 20          	add    $0x20,%rax
  f83074:	48 8b 00             	mov    (%rax),%rax
  f83077:	48 85 c0             	test   %rax,%rax
  f8307a:	0f 84 92 00 00 00    	je     f83112 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x17ce>
  f83080:	8b 4d ec             	mov    -0x14(%rbp),%ecx
  f83083:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f83087:	48 8b 40 30          	mov    0x30(%rax),%rax
  f8308b:	8b 55 bc             	mov    -0x44(%rbp),%edx
  f8308e:	48 63 d2             	movslq %edx,%rdx
  f83091:	48 c1 e2 04          	shl    $0x4,%rdx
  f83095:	48 01 d0             	add    %rdx,%rax
  f83098:	8b 50 04             	mov    0x4(%rax),%edx
  f8309b:	8b 45 d4             	mov    -0x2c(%rbp),%eax
  f8309e:	8d 34 02             	lea    (%rdx,%rax,1),%esi
  f830a1:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  f830a4:	48 8b 1d 3d 8d f0 00 	mov    0xf08d3d(%rip),%rbx        # 1e8bde8 <XPackFile::ms_ElemFileCache@@Base-0x2a783f8>
  f830ab:	48 63 d0             	movslq %eax,%rdx
  f830ae:	48 89 d0             	mov    %rdx,%rax
  f830b1:	48 c1 e0 02          	shl    $0x2,%rax
  f830b5:	48 01 d0             	add    %rdx,%rax
  f830b8:	48 c1 e0 03          	shl    $0x3,%rax
  f830bc:	48 8d 04 03          	lea    (%rbx,%rax,1),%rax
  f830c0:	48 83 c0 20          	add    $0x20,%rax
  f830c4:	48 8b 18             	mov    (%rax),%rbx
  f830c7:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f830cb:	89 f2                	mov    %esi,%edx
  f830cd:	48 89 de             	mov    %rbx,%rsi
  f830d0:	48 89 c7             	mov    %rax,%rdi
  f830d3:	e8 68 f2 ff ff       	call   f82340 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x9fc>
  f830d8:	85 c0                	test   %eax,%eax
  f830da:	0f 95 c0             	setne  %al
  f830dd:	84 c0                	test   %al,%al
  f830df:	74 31                	je     f83112 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x17ce>
  f830e1:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  f830e4:	8b 4d d0             	mov    -0x30(%rbp),%ecx
  f830e7:	48 8b 1d fa 8c f0 00 	mov    0xf08cfa(%rip),%rbx        # 1e8bde8 <XPackFile::ms_ElemFileCache@@Base-0x2a783f8>
  f830ee:	48 63 d0             	movslq %eax,%rdx
  f830f1:	48 89 d0             	mov    %rdx,%rax
  f830f4:	48 c1 e0 02          	shl    $0x2,%rax
  f830f8:	48 01 d0             	add    %rdx,%rax
  f830fb:	48 c1 e0 03          	shl    $0x3,%rax
  f830ff:	48 8d 04 03          	lea    (%rbx,%rax,1),%rax
  f83103:	48 83 c0 10          	add    $0x10,%rax
  f83107:	89 48 0c             	mov    %ecx,0xc(%rax)
  f8310a:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  f8310d:	e9 94 00 00 00       	jmp    f831a6 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x1862>

# fragment-read; address authoritative; nearest-symbol labels are not function names

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f838ca <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x1f86>:
  f838ca:	55                   	push   %rbp
  f838cb:	48 89 e5             	mov    %rsp,%rbp
  f838ce:	53                   	push   %rbx
  f838cf:	48 83 ec 48          	sub    $0x48,%rsp
  f838d3:	48 89 7d c8          	mov    %rdi,-0x38(%rbp)
  f838d7:	89 75 c4             	mov    %esi,-0x3c(%rbp)
  f838da:	89 55 c0             	mov    %edx,-0x40(%rbp)
  f838dd:	89 4d bc             	mov    %ecx,-0x44(%rbp)
  f838e0:	8b 45 c4             	mov    -0x3c(%rbp),%eax
  f838e3:	48 63 d0             	movslq %eax,%rdx
  f838e6:	48 89 d0             	mov    %rdx,%rax
  f838e9:	48 c1 e0 02          	shl    $0x2,%rax
  f838ed:	48 01 d0             	add    %rdx,%rax
  f838f0:	48 c1 e0 03          	shl    $0x3,%rax
  f838f4:	48 8b 15 ed 84 f0 00 	mov    0xf084ed(%rip),%rdx        # 1e8bde8 <XPackFile::ms_ElemFileCache@@Base-0x2a783f8>
  f838fb:	48 01 d0             	add    %rdx,%rax
  f838fe:	48 89 45 d0          	mov    %rax,-0x30(%rbp)
  f83902:	c7 45 d8 00 00 00 00 	movl   $0x0,-0x28(%rbp)
  f83909:	c7 45 dc 01 00 00 00 	movl   $0x1,-0x24(%rbp)
  f83910:	c6 45 e3 01          	movb   $0x1,-0x1d(%rbp)
  f83914:	c7 45 e4 00 00 00 00 	movl   $0x0,-0x1c(%rbp)
  f8391b:	e9 1f 01 00 00       	jmp    f83a3f <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x20fb>
  f83920:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  f83924:	48 8b 48 20          	mov    0x20(%rax),%rcx
  f83928:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  f8392b:	48 63 d0             	movslq %eax,%rdx
  f8392e:	48 89 d0             	mov    %rdx,%rax
  f83931:	48 01 c0             	add    %rax,%rax
  f83934:	48 01 d0             	add    %rdx,%rax
  f83937:	48 c1 e0 02          	shl    $0x2,%rax
  f8393b:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  f8393f:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  f83943:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f83947:	8b 40 08             	mov    0x8(%rax),%eax
  f8394a:	85 c0                	test   %eax,%eax
  f8394c:	0f 84 d9 00 00 00    	je     f83a2b <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x20e7>
  f83952:	8b 45 bc             	mov    -0x44(%rbp),%eax
  f83955:	3b 45 d8             	cmp    -0x28(%rbp),%eax
  f83958:	0f 8e c1 00 00 00    	jle    f83a1f <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x20db>
  f8395e:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f83962:	8b 50 04             	mov    0x4(%rax),%edx
  f83965:	8b 45 d8             	mov    -0x28(%rbp),%eax
  f83968:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  f8396b:	3b 45 c0             	cmp    -0x40(%rbp),%eax
  f8396e:	0f 8e ab 00 00 00    	jle    f83a1f <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x20db>
  f83974:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f83978:	8b 40 08             	mov    0x8(%rax),%eax
  f8397b:	89 c7                	mov    %eax,%edi
  f8397d:	81 e7 ff ff ff 07    	and    $0x7ffffff,%edi
  f83983:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f83987:	48 8b 50 30          	mov    0x30(%rax),%rdx
  f8398b:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  f8398f:	8b 40 14             	mov    0x14(%rax),%eax
  f83992:	48 98                	cltq
  f83994:	48 c1 e0 04          	shl    $0x4,%rax
  f83998:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  f8399c:	8b 50 04             	mov    0x4(%rax),%edx
  f8399f:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f839a3:	8b 00                	mov    (%rax),%eax
  f839a5:	8d 34 02             	lea    (%rdx,%rax,1),%esi
  f839a8:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f839ac:	8b 40 08             	mov    0x8(%rax),%eax
  f839af:	89 c1                	mov    %eax,%ecx
  f839b1:	81 e1 00 00 00 f0    	and    $0xf0000000,%ecx
  f839b7:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f839bb:	8b 50 04             	mov    0x4(%rax),%edx
  f839be:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  f839c2:	48 8b 00             	mov    (%rax),%rax
  f839c5:	48 89 c3             	mov    %rax,%rbx
  f839c8:	8b 45 d8             	mov    -0x28(%rbp),%eax
  f839cb:	48 98                	cltq
  f839cd:	48 01 c3             	add    %rax,%rbx
  f839d0:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f839d4:	41 89 f9             	mov    %edi,%r9d
  f839d7:	41 89 f0             	mov    %esi,%r8d
  f839da:	48 89 de             	mov    %rbx,%rsi
  f839dd:	48 89 c7             	mov    %rax,%rdi
  f839e0:	e8 df e9 ff ff       	call   f823c4 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xa80>
  f839e5:	85 c0                	test   %eax,%eax
  f839e7:	0f 94 c0             	sete   %al
  f839ea:	84 c0                	test   %al,%al
  f839ec:	74 09                	je     f839f7 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x20b3>
  f839ee:	c7 45 dc 00 00 00 00 	movl   $0x0,-0x24(%rbp)
  f839f5:	eb 60                	jmp    f83a57 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2113>
  f839f7:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  f839fb:	48 8b 48 20          	mov    0x20(%rax),%rcx
  f839ff:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  f83a02:	48 63 d0             	movslq %eax,%rdx
  f83a05:	48 89 d0             	mov    %rdx,%rax
  f83a08:	48 01 c0             	add    %rax,%rax
  f83a0b:	48 01 d0             	add    %rdx,%rax
  f83a0e:	48 c1 e0 02          	shl    $0x2,%rax
  f83a12:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  f83a16:	c7 40 08 00 00 00 00 	movl   $0x0,0x8(%rax)
  f83a1d:	eb 0c                	jmp    f83a2b <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x20e7>
  f83a1f:	c6 45 e3 00          	movb   $0x0,-0x1d(%rbp)
  f83a23:	8b 45 bc             	mov    -0x44(%rbp),%eax
  f83a26:	3b 45 d8             	cmp    -0x28(%rbp),%eax
  f83a29:	7e 2b                	jle    f83a56 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2112>
  f83a2b:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f83a2f:	8b 50 04             	mov    0x4(%rax),%edx
  f83a32:	8b 45 d8             	mov    -0x28(%rbp),%eax
  f83a35:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  f83a38:	89 45 d8             	mov    %eax,-0x28(%rbp)
  f83a3b:	83 45 e4 01          	addl   $0x1,-0x1c(%rbp)
  f83a3f:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  f83a43:	8b 40 1c             	mov    0x1c(%rax),%eax
  f83a46:	3b 45 e4             	cmp    -0x1c(%rbp),%eax
  f83a49:	0f 9f c0             	setg   %al
  f83a4c:	84 c0                	test   %al,%al
  f83a4e:	0f 85 cc fe ff ff    	jne    f83920 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x1fdc>
  f83a54:	eb 01                	jmp    f83a57 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2113>
  f83a56:	90                   	nop
  f83a57:	83 7d dc 00          	cmpl   $0x0,-0x24(%rbp)
  f83a5b:	74 3a                	je     f83a97 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2153>
  f83a5d:	80 7d e3 00          	cmpb   $0x0,-0x1d(%rbp)
  f83a61:	74 34                	je     f83a97 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2153>

# method-2-decoder; address authoritative; nearest-symbol labels are not function names

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f83c78 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2334>:
  f83c78:	55                   	push   %rbp
  f83c79:	48 89 e5             	mov    %rsp,%rbp
  f83c7c:	48 89 7d c8          	mov    %rdi,-0x38(%rbp)
  f83c80:	89 75 c4             	mov    %esi,-0x3c(%rbp)
  f83c83:	48 89 55 b8          	mov    %rdx,-0x48(%rbp)
  f83c87:	48 89 4d b0          	mov    %rcx,-0x50(%rbp)
  f83c8b:	4c 89 45 a8          	mov    %r8,-0x58(%rbp)
  f83c8f:	c7 45 dc 00 00 00 00 	movl   $0x0,-0x24(%rbp)
  f83c96:	c7 45 e0 00 00 00 00 	movl   $0x0,-0x20(%rbp)
  f83c9d:	c7 45 e4 00 00 00 00 	movl   $0x0,-0x1c(%rbp)
  f83ca4:	c7 45 e8 01 00 00 00 	movl   $0x1,-0x18(%rbp)
  f83cab:	48 8b 45 b0          	mov    -0x50(%rbp),%rax
  f83caf:	8b 00                	mov    (%rax),%eax
  f83cb1:	89 45 ec             	mov    %eax,-0x14(%rbp)
  f83cb4:	eb 51                	jmp    f83d07 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x23c3>
  f83cb6:	8b 45 e0             	mov    -0x20(%rbp),%eax
  f83cb9:	3b 45 c4             	cmp    -0x3c(%rbp),%eax
  f83cbc:	72 13                	jb     f83cd1 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x238d>
  f83cbe:	48 8b 45 b0          	mov    -0x50(%rbp),%rax
  f83cc2:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  f83cc5:	89 10                	mov    %edx,(%rax)
  f83cc7:	b8 37 ff ff ff       	mov    $0xffffff37,%eax
  f83ccc:	e9 90 03 00 00       	jmp    f84061 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x271d>
  f83cd1:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  f83cd4:	3b 45 ec             	cmp    -0x14(%rbp),%eax
  f83cd7:	72 13                	jb     f83cec <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x23a8>
  f83cd9:	48 8b 45 b0          	mov    -0x50(%rbp),%rax
  f83cdd:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  f83ce0:	89 10                	mov    %edx,(%rax)
  f83ce2:	b8 36 ff ff ff       	mov    $0xffffff36,%eax
  f83ce7:	e9 75 03 00 00       	jmp    f84061 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x271d>
  f83cec:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  f83cef:	48 03 45 b8          	add    -0x48(%rbp),%rax
  f83cf3:	8b 55 e0             	mov    -0x20(%rbp),%edx
  f83cf6:	48 03 55 c8          	add    -0x38(%rbp),%rdx
  f83cfa:	0f b6 12             	movzbl (%rdx),%edx
  f83cfd:	88 10                	mov    %dl,(%rax)
  f83cff:	83 45 e4 01          	addl   $0x1,-0x1c(%rbp)
  f83d03:	83 45 e0 01          	addl   $0x1,-0x20(%rbp)
  f83d07:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83d0a:	83 e0 7f             	and    $0x7f,%eax
  f83d0d:	85 c0                	test   %eax,%eax
  f83d0f:	74 07                	je     f83d18 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x23d4>
  f83d11:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83d14:	01 c0                	add    %eax,%eax
  f83d16:	eb 16                	jmp    f83d2e <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x23ea>
  f83d18:	8b 45 e0             	mov    -0x20(%rbp),%eax
  f83d1b:	48 03 45 c8          	add    -0x38(%rbp),%rax
  f83d1f:	0f b6 00             	movzbl (%rax),%eax
  f83d22:	0f b6 c0             	movzbl %al,%eax
  f83d25:	01 c0                	add    %eax,%eax
  f83d27:	83 c0 01             	add    $0x1,%eax
  f83d2a:	83 45 e0 01          	addl   $0x1,-0x20(%rbp)
  f83d2e:	89 45 dc             	mov    %eax,-0x24(%rbp)
  f83d31:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83d34:	25 00 01 00 00       	and    $0x100,%eax
  f83d39:	85 c0                	test   %eax,%eax
  f83d3b:	0f 85 75 ff ff ff    	jne    f83cb6 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2372>
  f83d41:	c7 45 f0 01 00 00 00 	movl   $0x1,-0x10(%rbp)
  f83d48:	8b 45 f0             	mov    -0x10(%rbp),%eax
  f83d4b:	8d 14 00             	lea    (%rax,%rax,1),%edx
  f83d4e:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83d51:	83 e0 7f             	and    $0x7f,%eax
  f83d54:	85 c0                	test   %eax,%eax
  f83d56:	74 07                	je     f83d5f <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x241b>
  f83d58:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83d5b:	01 c0                	add    %eax,%eax
  f83d5d:	eb 16                	jmp    f83d75 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2431>
  f83d5f:	8b 45 e0             	mov    -0x20(%rbp),%eax
  f83d62:	48 03 45 c8          	add    -0x38(%rbp),%rax
  f83d66:	0f b6 00             	movzbl (%rax),%eax
  f83d69:	0f b6 c0             	movzbl %al,%eax
  f83d6c:	01 c0                	add    %eax,%eax
  f83d6e:	83 c0 01             	add    $0x1,%eax
  f83d71:	83 45 e0 01          	addl   $0x1,-0x20(%rbp)
  f83d75:	89 45 dc             	mov    %eax,-0x24(%rbp)
  f83d78:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83d7b:	c1 e8 08             	shr    $0x8,%eax
  f83d7e:	83 e0 01             	and    $0x1,%eax
  f83d81:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  f83d84:	89 45 f0             	mov    %eax,-0x10(%rbp)
  f83d87:	8b 45 e0             	mov    -0x20(%rbp),%eax
  f83d8a:	3b 45 c4             	cmp    -0x3c(%rbp),%eax
  f83d8d:	72 13                	jb     f83da2 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x245e>
  f83d8f:	48 8b 45 b0          	mov    -0x50(%rbp),%rax
  f83d93:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  f83d96:	89 10                	mov    %edx,(%rax)
  f83d98:	b8 37 ff ff ff       	mov    $0xffffff37,%eax
  f83d9d:	e9 bf 02 00 00       	jmp    f84061 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x271d>
  f83da2:	81 7d f0 02 00 00 01 	cmpl   $0x1000002,-0x10(%rbp)
  f83da9:	76 13                	jbe    f83dbe <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x247a>
  f83dab:	48 8b 45 b0          	mov    -0x50(%rbp),%rax
  f83daf:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  f83db2:	89 10                	mov    %edx,(%rax)
  f83db4:	b8 35 ff ff ff       	mov    $0xffffff35,%eax
  f83db9:	e9 a3 02 00 00       	jmp    f84061 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x271d>
  f83dbe:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83dc1:	83 e0 7f             	and    $0x7f,%eax
  f83dc4:	85 c0                	test   %eax,%eax
  f83dc6:	74 07                	je     f83dcf <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x248b>
  f83dc8:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83dcb:	01 c0                	add    %eax,%eax
  f83dcd:	eb 16                	jmp    f83de5 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x24a1>
  f83dcf:	8b 45 e0             	mov    -0x20(%rbp),%eax
  f83dd2:	48 03 45 c8          	add    -0x38(%rbp),%rax
  f83dd6:	0f b6 00             	movzbl (%rax),%eax
  f83dd9:	0f b6 c0             	movzbl %al,%eax
  f83ddc:	01 c0                	add    %eax,%eax
  f83dde:	83 c0 01             	add    $0x1,%eax
  f83de1:	83 45 e0 01          	addl   $0x1,-0x20(%rbp)
  f83de5:	89 45 dc             	mov    %eax,-0x24(%rbp)
  f83de8:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83deb:	25 00 01 00 00       	and    $0x100,%eax
  f83df0:	85 c0                	test   %eax,%eax
  f83df2:	0f 84 50 ff ff ff    	je     f83d48 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2404>
  f83df8:	83 7d f0 02          	cmpl   $0x2,-0x10(%rbp)
  f83dfc:	75 08                	jne    f83e06 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x24c2>
  f83dfe:	8b 45 e8             	mov    -0x18(%rbp),%eax
  f83e01:	89 45 f0             	mov    %eax,-0x10(%rbp)
  f83e04:	eb 53                	jmp    f83e59 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2515>
  f83e06:	8b 45 e0             	mov    -0x20(%rbp),%eax
  f83e09:	3b 45 c4             	cmp    -0x3c(%rbp),%eax
  f83e0c:	72 13                	jb     f83e21 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x24dd>
  f83e0e:	48 8b 45 b0          	mov    -0x50(%rbp),%rax
  f83e12:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  f83e15:	89 10                	mov    %edx,(%rax)
  f83e17:	b8 37 ff ff ff       	mov    $0xffffff37,%eax
  f83e1c:	e9 40 02 00 00       	jmp    f84061 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x271d>
  f83e21:	8b 45 f0             	mov    -0x10(%rbp),%eax
  f83e24:	05 fd ff ff 00       	add    $0xfffffd,%eax
  f83e29:	89 c2                	mov    %eax,%edx
  f83e2b:	c1 e2 08             	shl    $0x8,%edx
  f83e2e:	8b 45 e0             	mov    -0x20(%rbp),%eax
  f83e31:	48 03 45 c8          	add    -0x38(%rbp),%rax
  f83e35:	0f b6 00             	movzbl (%rax),%eax
  f83e38:	0f b6 c0             	movzbl %al,%eax
  f83e3b:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  f83e3e:	89 45 f0             	mov    %eax,-0x10(%rbp)
  f83e41:	83 45 e0 01          	addl   $0x1,-0x20(%rbp)
  f83e45:	83 7d f0 ff          	cmpl   $0xffffffff,-0x10(%rbp)
  f83e49:	0f 84 e5 01 00 00    	je     f84034 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x26f0>
  f83e4f:	83 45 f0 01          	addl   $0x1,-0x10(%rbp)
  f83e53:	8b 45 f0             	mov    -0x10(%rbp),%eax
  f83e56:	89 45 e8             	mov    %eax,-0x18(%rbp)
  f83e59:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83e5c:	83 e0 7f             	and    $0x7f,%eax
  f83e5f:	85 c0                	test   %eax,%eax
  f83e61:	74 07                	je     f83e6a <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2526>
  f83e63:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83e66:	01 c0                	add    %eax,%eax
  f83e68:	eb 16                	jmp    f83e80 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x253c>
  f83e6a:	8b 45 e0             	mov    -0x20(%rbp),%eax
  f83e6d:	48 03 45 c8          	add    -0x38(%rbp),%rax
  f83e71:	0f b6 00             	movzbl (%rax),%eax
  f83e74:	0f b6 c0             	movzbl %al,%eax
  f83e77:	01 c0                	add    %eax,%eax
  f83e79:	83 c0 01             	add    $0x1,%eax
  f83e7c:	83 45 e0 01          	addl   $0x1,-0x20(%rbp)
  f83e80:	89 45 dc             	mov    %eax,-0x24(%rbp)
  f83e83:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83e86:	c1 e8 08             	shr    $0x8,%eax
  f83e89:	83 e0 01             	and    $0x1,%eax
  f83e8c:	89 45 f4             	mov    %eax,-0xc(%rbp)
  f83e8f:	8b 45 f4             	mov    -0xc(%rbp),%eax
  f83e92:	8d 14 00             	lea    (%rax,%rax,1),%edx
  f83e95:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83e98:	83 e0 7f             	and    $0x7f,%eax
  f83e9b:	85 c0                	test   %eax,%eax
  f83e9d:	74 07                	je     f83ea6 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2562>
  f83e9f:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83ea2:	01 c0                	add    %eax,%eax
  f83ea4:	eb 16                	jmp    f83ebc <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2578>
  f83ea6:	8b 45 e0             	mov    -0x20(%rbp),%eax
  f83ea9:	48 03 45 c8          	add    -0x38(%rbp),%rax
  f83ead:	0f b6 00             	movzbl (%rax),%eax
  f83eb0:	0f b6 c0             	movzbl %al,%eax
  f83eb3:	01 c0                	add    %eax,%eax
  f83eb5:	83 c0 01             	add    $0x1,%eax
  f83eb8:	83 45 e0 01          	addl   $0x1,-0x20(%rbp)
  f83ebc:	89 45 dc             	mov    %eax,-0x24(%rbp)
  f83ebf:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83ec2:	c1 e8 08             	shr    $0x8,%eax
  f83ec5:	83 e0 01             	and    $0x1,%eax
  f83ec8:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  f83ecb:	89 45 f4             	mov    %eax,-0xc(%rbp)
  f83ece:	83 7d f4 00          	cmpl   $0x0,-0xc(%rbp)
  f83ed2:	0f 85 b7 00 00 00    	jne    f83f8f <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x264b>
  f83ed8:	83 45 f4 01          	addl   $0x1,-0xc(%rbp)
  f83edc:	8b 45 f4             	mov    -0xc(%rbp),%eax
  f83edf:	8d 14 00             	lea    (%rax,%rax,1),%edx
  f83ee2:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83ee5:	83 e0 7f             	and    $0x7f,%eax
  f83ee8:	85 c0                	test   %eax,%eax
  f83eea:	74 07                	je     f83ef3 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x25af>
  f83eec:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83eef:	01 c0                	add    %eax,%eax
  f83ef1:	eb 16                	jmp    f83f09 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x25c5>
  f83ef3:	8b 45 e0             	mov    -0x20(%rbp),%eax
  f83ef6:	48 03 45 c8          	add    -0x38(%rbp),%rax
  f83efa:	0f b6 00             	movzbl (%rax),%eax
  f83efd:	0f b6 c0             	movzbl %al,%eax
  f83f00:	01 c0                	add    %eax,%eax
  f83f02:	83 c0 01             	add    $0x1,%eax
  f83f05:	83 45 e0 01          	addl   $0x1,-0x20(%rbp)
  f83f09:	89 45 dc             	mov    %eax,-0x24(%rbp)
  f83f0c:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83f0f:	c1 e8 08             	shr    $0x8,%eax
  f83f12:	83 e0 01             	and    $0x1,%eax
  f83f15:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  f83f18:	89 45 f4             	mov    %eax,-0xc(%rbp)
  f83f1b:	8b 45 e0             	mov    -0x20(%rbp),%eax
  f83f1e:	3b 45 c4             	cmp    -0x3c(%rbp),%eax
  f83f21:	72 13                	jb     f83f36 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x25f2>
  f83f23:	48 8b 45 b0          	mov    -0x50(%rbp),%rax
  f83f27:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  f83f2a:	89 10                	mov    %edx,(%rax)
  f83f2c:	b8 37 ff ff ff       	mov    $0xffffff37,%eax
  f83f31:	e9 2b 01 00 00       	jmp    f84061 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x271d>
  f83f36:	8b 45 f4             	mov    -0xc(%rbp),%eax
  f83f39:	3b 45 ec             	cmp    -0x14(%rbp),%eax
  f83f3c:	72 13                	jb     f83f51 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x260d>
  f83f3e:	48 8b 45 b0          	mov    -0x50(%rbp),%rax
  f83f42:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  f83f45:	89 10                	mov    %edx,(%rax)
  f83f47:	b8 36 ff ff ff       	mov    $0xffffff36,%eax
  f83f4c:	e9 10 01 00 00       	jmp    f84061 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x271d>
  f83f51:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83f54:	83 e0 7f             	and    $0x7f,%eax
  f83f57:	85 c0                	test   %eax,%eax
  f83f59:	74 07                	je     f83f62 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x261e>
  f83f5b:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83f5e:	01 c0                	add    %eax,%eax
  f83f60:	eb 16                	jmp    f83f78 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2634>
  f83f62:	8b 45 e0             	mov    -0x20(%rbp),%eax
  f83f65:	48 03 45 c8          	add    -0x38(%rbp),%rax
  f83f69:	0f b6 00             	movzbl (%rax),%eax
  f83f6c:	0f b6 c0             	movzbl %al,%eax
  f83f6f:	01 c0                	add    %eax,%eax
  f83f71:	83 c0 01             	add    $0x1,%eax
  f83f74:	83 45 e0 01          	addl   $0x1,-0x20(%rbp)
  f83f78:	89 45 dc             	mov    %eax,-0x24(%rbp)
  f83f7b:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f83f7e:	25 00 01 00 00       	and    $0x100,%eax
  f83f83:	85 c0                	test   %eax,%eax
  f83f85:	0f 84 51 ff ff ff    	je     f83edc <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2598>
  f83f8b:	83 45 f4 02          	addl   $0x2,-0xc(%rbp)
  f83f8f:	81 7d f0 00 0d 00 00 	cmpl   $0xd00,-0x10(%rbp)
  f83f96:	0f 97 c0             	seta   %al
  f83f99:	0f b6 c0             	movzbl %al,%eax
  f83f9c:	01 45 f4             	add    %eax,-0xc(%rbp)
  f83f9f:	8b 45 f4             	mov    -0xc(%rbp),%eax
  f83fa2:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  f83fa5:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  f83fa8:	3b 45 ec             	cmp    -0x14(%rbp),%eax
  f83fab:	76 13                	jbe    f83fc0 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x267c>
  f83fad:	48 8b 45 b0          	mov    -0x50(%rbp),%rax
  f83fb1:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  f83fb4:	89 10                	mov    %edx,(%rax)
  f83fb6:	b8 36 ff ff ff       	mov    $0xffffff36,%eax
  f83fbb:	e9 a1 00 00 00       	jmp    f84061 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x271d>
  f83fc0:	8b 45 f0             	mov    -0x10(%rbp),%eax
  f83fc3:	3b 45 e4             	cmp    -0x1c(%rbp),%eax
  f83fc6:	76 13                	jbe    f83fdb <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2697>
  f83fc8:	48 8b 45 b0          	mov    -0x50(%rbp),%rax
  f83fcc:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  f83fcf:	89 10                	mov    %edx,(%rax)
  f83fd1:	b8 35 ff ff ff       	mov    $0xffffff35,%eax
  f83fd6:	e9 86 00 00 00       	jmp    f84061 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x271d>
  f83fdb:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  f83fde:	8b 45 f0             	mov    -0x10(%rbp),%eax
  f83fe1:	48 89 d1             	mov    %rdx,%rcx
  f83fe4:	48 29 c1             	sub    %rax,%rcx
  f83fe7:	48 89 c8             	mov    %rcx,%rax
  f83fea:	48 03 45 b8          	add    -0x48(%rbp),%rax
  f83fee:	48 89 45 f8          	mov    %rax,-0x8(%rbp)
  f83ff2:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  f83ff5:	48 03 45 b8          	add    -0x48(%rbp),%rax
  f83ff9:	48 8b 55 f8          	mov    -0x8(%rbp),%rdx
  f83ffd:	0f b6 12             	movzbl (%rdx),%edx
  f84000:	88 10                	mov    %dl,(%rax)
  f84002:	83 45 e4 01          	addl   $0x1,-0x1c(%rbp)
  f84006:	48 83 45 f8 01       	addq   $0x1,-0x8(%rbp)
  f8400b:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  f8400e:	48 03 45 b8          	add    -0x48(%rbp),%rax
  f84012:	48 8b 55 f8          	mov    -0x8(%rbp),%rdx
  f84016:	0f b6 12             	movzbl (%rdx),%edx
  f84019:	88 10                	mov    %dl,(%rax)
  f8401b:	83 45 e4 01          	addl   $0x1,-0x1c(%rbp)
  f8401f:	48 83 45 f8 01       	addq   $0x1,-0x8(%rbp)
  f84024:	83 6d f4 01          	subl   $0x1,-0xc(%rbp)
  f84028:	83 7d f4 00          	cmpl   $0x0,-0xc(%rbp)
  f8402c:	75 dd                	jne    f8400b <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x26c7>
  f8402e:	90                   	nop
  f8402f:	e9 d3 fc ff ff       	jmp    f83d07 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x23c3>
  f84034:	90                   	nop
  f84035:	48 8b 45 b0          	mov    -0x50(%rbp),%rax
  f84039:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  f8403c:	89 10                	mov    %edx,(%rax)
  f8403e:	8b 45 e0             	mov    -0x20(%rbp),%eax
  f84041:	3b 45 c4             	cmp    -0x3c(%rbp),%eax
  f84044:	74 16                	je     f8405c <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2718>
  f84046:	8b 45 e0             	mov    -0x20(%rbp),%eax
  f84049:	3b 45 c4             	cmp    -0x3c(%rbp),%eax
  f8404c:	73 07                	jae    f84055 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2711>
  f8404e:	b8 33 ff ff ff       	mov    $0xffffff33,%eax
  f84053:	eb 05                	jmp    f8405a <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2716>
  f84055:	b8 37 ff ff ff       	mov    $0xffffff37,%eax
  f8405a:	eb 05                	jmp    f84061 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x271d>
  f8405c:	b8 00 00 00 00       	mov    $0x0,%eax
  f84061:	c9                   	leave
  f84062:	c3                   	ret
