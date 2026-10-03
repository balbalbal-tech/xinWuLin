# startup-mount-and-loose-priority; nearest-symbol text is not a method name

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000045224a <KMutex::~KMutex()@@Base-0x94c2>:
  45224a:	ba 01 00 00 00       	mov    $0x1,%edx
  45224f:	be 84 6b 35 01       	mov    $0x1356b84,%esi
  452254:	bf 8c 6b 35 01       	mov    $0x1356b8c,%edi
  452259:	e8 b0 36 b0 00       	call   f5590e <KStateChessConfig::~KStateChessConfig()@@Base+0x1a48>
  45225e:	bf 00 00 00 00       	mov    $0x0,%edi
  452263:	e8 94 36 b0 00       	call   f558fc <KStateChessConfig::~KStateChessConfig()@@Base+0x1a36>

# mount-wrapper; nearest-symbol text is not a method name

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5590e <KStateChessConfig::~KStateChessConfig()@@Base+0x1a48>:
  f5590e:	55                   	push   %rbp
  f5590f:	48 89 e5             	mov    %rsp,%rbp
  f55912:	48 83 ec 20          	sub    $0x20,%rsp
  f55916:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  f5591a:	48 89 75 f0          	mov    %rsi,-0x10(%rbp)
  f5591e:	89 55 ec             	mov    %edx,-0x14(%rbp)
  f55921:	48 83 7d f8 00       	cmpq   $0x0,-0x8(%rbp)
  f55926:	74 3c                	je     f55964 <KStateChessConfig::~KStateChessConfig()@@Base+0x1a9e>
  f55928:	48 83 7d f0 00       	cmpq   $0x0,-0x10(%rbp)
  f5592d:	74 35                	je     f55964 <KStateChessConfig::~KStateChessConfig()@@Base+0x1a9e>
  f5592f:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  f55933:	0f b6 00             	movzbl (%rax),%eax
  f55936:	84 c0                	test   %al,%al
  f55938:	74 2a                	je     f55964 <KStateChessConfig::~KStateChessConfig()@@Base+0x1a9e>
  f5593a:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  f5593e:	0f b6 00             	movzbl (%rax),%eax
  f55941:	84 c0                	test   %al,%al
  f55943:	74 1f                	je     f55964 <KStateChessConfig::~KStateChessConfig()@@Base+0x1a9e>
  f55945:	8b 4d ec             	mov    -0x14(%rbp),%ecx
  f55948:	48 8b 55 f0          	mov    -0x10(%rbp),%rdx
  f5594c:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  f55950:	48 89 c6             	mov    %rax,%rsi
  f55953:	48 8b 05 3e 67 f3 00 	mov    0xf3673e(%rip),%rax        # 1e8c098 <g_EnginePackList@@Base-0x2a72188>
  f5595a:	48 89 c7             	mov    %rax,%rdi
  f5595d:	e8 86 8f 00 00       	call   f5e8e8 <KPackList::~KPackList()@@Base+0x190>
  f55962:	eb 05                	jmp    f55969 <KStateChessConfig::~KStateChessConfig()@@Base+0x1aa3>
  f55964:	b8 00 00 00 00       	mov    $0x0,%eax
  f55969:	c9                   	leave
  f5596a:	c3                   	ret

# priority-setter; nearest-symbol text is not a method name

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f558fc <KStateChessConfig::~KStateChessConfig()@@Base+0x1a36>:
  f558fc:	55                   	push   %rbp
  f558fd:	48 89 e5             	mov    %rsp,%rbp
  f55900:	89 7d fc             	mov    %edi,-0x4(%rbp)
  f55903:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f55906:	89 05 d4 70 f4 00    	mov    %eax,0xf470d4(%rip)        # 1e9c9e0 <g_BitMaskTable@@Base+0x80>
  f5590c:	c9                   	leave
  f5590d:	c3                   	ret

# ordinary-open-selection; nearest-symbol text is not a method name

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f55a87 <KStateChessConfig::~KStateChessConfig()@@Base+0x1bc1>:
  f55a87:	55                   	push   %rbp
  f55a88:	48 89 e5             	mov    %rsp,%rbp
  f55a8b:	41 54                	push   %r12
  f55a8d:	53                   	push   %rbx
  f55a8e:	48 83 ec 60          	sub    $0x60,%rsp
  f55a92:	48 89 7d 98          	mov    %rdi,-0x68(%rbp)
  f55a96:	89 75 94             	mov    %esi,-0x6c(%rbp)
  f55a99:	89 55 90             	mov    %edx,-0x70(%rbp)
  f55a9c:	48 83 7d 98 00       	cmpq   $0x0,-0x68(%rbp)
  f55aa1:	74 0b                	je     f55aae <KStateChessConfig::~KStateChessConfig()@@Base+0x1be8>
  f55aa3:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  f55aa7:	0f b6 00             	movzbl (%rax),%eax
  f55aaa:	84 c0                	test   %al,%al
  f55aac:	75 0a                	jne    f55ab8 <KStateChessConfig::~KStateChessConfig()@@Base+0x1bf2>
  f55aae:	b8 00 00 00 00       	mov    $0x0,%eax
  f55ab3:	e9 88 01 00 00       	jmp    f55c40 <KStateChessConfig::~KStateChessConfig()@@Base+0x1d7a>
  f55ab8:	c7 45 d0 00 00 00 00 	movl   $0x0,-0x30(%rbp)
  f55abf:	c7 45 d4 00 00 00 00 	movl   $0x0,-0x2c(%rbp)
  f55ac6:	83 7d 94 00          	cmpl   $0x0,-0x6c(%rbp)
  f55aca:	75 06                	jne    f55ad2 <KStateChessConfig::~KStateChessConfig()@@Base+0x1c0c>
  f55acc:	83 7d 90 00          	cmpl   $0x0,-0x70(%rbp)
  f55ad0:	74 09                	je     f55adb <KStateChessConfig::~KStateChessConfig()@@Base+0x1c15>
  f55ad2:	c7 45 d0 01 00 00 00 	movl   $0x1,-0x30(%rbp)
  f55ad9:	eb 28                	jmp    f55b03 <KStateChessConfig::~KStateChessConfig()@@Base+0x1c3d>
  f55adb:	8b 05 ff 6e f4 00    	mov    0xf46eff(%rip),%eax        # 1e9c9e0 <g_BitMaskTable@@Base+0x80>
  f55ae1:	85 c0                	test   %eax,%eax
  f55ae3:	74 10                	je     f55af5 <KStateChessConfig::~KStateChessConfig()@@Base+0x1c2f>
  f55ae5:	c7 45 d0 02 00 00 00 	movl   $0x2,-0x30(%rbp)
  f55aec:	c7 45 d4 01 00 00 00 	movl   $0x1,-0x2c(%rbp)
  f55af3:	eb 0e                	jmp    f55b03 <KStateChessConfig::~KStateChessConfig()@@Base+0x1c3d>
  f55af5:	c7 45 d0 01 00 00 00 	movl   $0x1,-0x30(%rbp)
  f55afc:	c7 45 d4 02 00 00 00 	movl   $0x2,-0x2c(%rbp)
  f55b03:	48 c7 45 e0 00 00 00 	movq   $0x0,-0x20(%rbp)
  f55b0a:	00 
  f55b0b:	c7 45 ec 00 00 00 00 	movl   $0x0,-0x14(%rbp)
  f55b12:	e9 16 01 00 00       	jmp    f55c2d <KStateChessConfig::~KStateChessConfig()@@Base+0x1d67>
  f55b17:	8b 45 ec             	mov    -0x14(%rbp),%eax
  f55b1a:	48 98                	cltq
  f55b1c:	8b 44 85 d0          	mov    -0x30(%rbp,%rax,4),%eax
  f55b20:	83 f8 02             	cmp    $0x2,%eax
  f55b23:	75 7e                	jne    f55ba3 <KStateChessConfig::~KStateChessConfig()@@Base+0x1cdd>
  f55b25:	48 8d 45 a0          	lea    -0x60(%rbp),%rax
  f55b29:	48 89 c7             	mov    %rax,%rdi
  f55b2c:	e8 1b 3b 00 00       	call   f5964c <KRecycleBin<KIniFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x120>
  f55b31:	48 8b 55 98          	mov    -0x68(%rbp),%rdx
  f55b35:	48 8d 45 a0          	lea    -0x60(%rbp),%rax
  f55b39:	48 89 d6             	mov    %rdx,%rsi
  f55b3c:	48 89 c7             	mov    %rax,%rdi
  f55b3f:	e8 2e 3c 00 00       	call   f59772 <KRecycleBin<KIniFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x246>
  f55b44:	85 c0                	test   %eax,%eax
  f55b46:	0f 95 c0             	setne  %al
  f55b49:	84 c0                	test   %al,%al
  f55b4b:	74 17                	je     f55b64 <KStateChessConfig::~KStateChessConfig()@@Base+0x1c9e>
  f55b4d:	48 8d 45 a0          	lea    -0x60(%rbp),%rax
  f55b51:	48 89 c7             	mov    %rax,%rdi
  f55b54:	e8 83 40 00 00       	call   f59bdc <KRecycleBin<KIniFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x6b0>
  f55b59:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  f55b5d:	bb 00 00 00 00       	mov    $0x0,%ebx
  f55b62:	eb 26                	jmp    f55b8a <KStateChessConfig::~KStateChessConfig()@@Base+0x1cc4>
  f55b64:	bb 01 00 00 00       	mov    $0x1,%ebx
  f55b69:	eb 1f                	jmp    f55b8a <KStateChessConfig::~KStateChessConfig()@@Base+0x1cc4>
  f55b6b:	89 d3                	mov    %edx,%ebx
  f55b6d:	49 89 c4             	mov    %rax,%r12
  f55b70:	48 8d 45 a0          	lea    -0x60(%rbp),%rax
  f55b74:	48 89 c7             	mov    %rax,%rdi
  f55b77:	e8 48 3b 00 00       	call   f596c4 <KRecycleBin<KIniFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x198>
  f55b7c:	4c 89 e0             	mov    %r12,%rax
  f55b7f:	48 63 d3             	movslq %ebx,%rdx
  f55b82:	48 89 c7             	mov    %rax,%rdi
  f55b85:	e8 9e 5c 4f ff       	call   44b828 <_Unwind_Resume@plt>
  f55b8a:	48 8d 45 a0          	lea    -0x60(%rbp),%rax
  f55b8e:	48 89 c7             	mov    %rax,%rdi
  f55b91:	e8 2e 3b 00 00       	call   f596c4 <KRecycleBin<KIniFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x198>
  f55b96:	85 db                	test   %ebx,%ebx
  f55b98:	0f 84 9e 00 00 00    	je     f55c3c <KStateChessConfig::~KStateChessConfig()@@Base+0x1d76>
  f55b9e:	e9 86 00 00 00       	jmp    f55c29 <KStateChessConfig::~KStateChessConfig()@@Base+0x1d63>
  f55ba3:	8b 45 ec             	mov    -0x14(%rbp),%eax
  f55ba6:	48 98                	cltq
  f55ba8:	8b 44 85 d0          	mov    -0x30(%rbp,%rax,4),%eax
  f55bac:	83 f8 01             	cmp    $0x1,%eax
  f55baf:	75 78                	jne    f55c29 <KStateChessConfig::~KStateChessConfig()@@Base+0x1d63>
  f55bb1:	48 8d 45 a0          	lea    -0x60(%rbp),%rax
  f55bb5:	48 89 c7             	mov    %rax,%rdi
  f55bb8:	e8 23 b3 02 00       	call   f80ee0 <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x18e6>
  f55bbd:	8b 55 90             	mov    -0x70(%rbp),%edx
  f55bc0:	48 8b 4d 98          	mov    -0x68(%rbp),%rcx
  f55bc4:	48 8d 45 a0          	lea    -0x60(%rbp),%rax
  f55bc8:	48 89 ce             	mov    %rcx,%rsi
  f55bcb:	48 89 c7             	mov    %rax,%rdi
  f55bce:	e8 fb b3 02 00       	call   f80fce <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x19d4>
  f55bd3:	85 c0                	test   %eax,%eax
  f55bd5:	0f 95 c0             	setne  %al
  f55bd8:	84 c0                	test   %al,%al
  f55bda:	74 17                	je     f55bf3 <KStateChessConfig::~KStateChessConfig()@@Base+0x1d2d>
  f55bdc:	48 8d 45 a0          	lea    -0x60(%rbp),%rax
  f55be0:	48 89 c7             	mov    %rax,%rdi
  f55be3:	e8 f6 b9 02 00       	call   f815de <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1fe4>
  f55be8:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  f55bec:	bb 00 00 00 00       	mov    $0x0,%ebx
  f55bf1:	eb 26                	jmp    f55c19 <KStateChessConfig::~KStateChessConfig()@@Base+0x1d53>
  f55bf3:	bb 01 00 00 00       	mov    $0x1,%ebx
  f55bf8:	eb 1f                	jmp    f55c19 <KStateChessConfig::~KStateChessConfig()@@Base+0x1d53>
  f55bfa:	89 d3                	mov    %edx,%ebx
  f55bfc:	49 89 c4             	mov    %rax,%r12
  f55bff:	48 8d 45 a0          	lea    -0x60(%rbp),%rax
  f55c03:	48 89 c7             	mov    %rax,%rdi
  f55c06:	e8 25 b3 02 00       	call   f80f30 <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1936>
  f55c0b:	4c 89 e0             	mov    %r12,%rax
  f55c0e:	48 63 d3             	movslq %ebx,%rdx
  f55c11:	48 89 c7             	mov    %rax,%rdi
  f55c14:	e8 0f 5c 4f ff       	call   44b828 <_Unwind_Resume@plt>
  f55c19:	48 8d 45 a0          	lea    -0x60(%rbp),%rax
  f55c1d:	48 89 c7             	mov    %rax,%rdi
  f55c20:	e8 0b b3 02 00       	call   f80f30 <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1936>
  f55c25:	85 db                	test   %ebx,%ebx
  f55c27:	74 13                	je     f55c3c <KStateChessConfig::~KStateChessConfig()@@Base+0x1d76>
  f55c29:	83 45 ec 01          	addl   $0x1,-0x14(%rbp)
  f55c2d:	83 7d ec 01          	cmpl   $0x1,-0x14(%rbp)
  f55c31:	0f 9e c0             	setle  %al
  f55c34:	84 c0                	test   %al,%al
  f55c36:	0f 85 db fe ff ff    	jne    f55b17 <KStateChessConfig::~KStateChessConfig()@@Base+0x1c51>
  f55c3c:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  f55c40:	48 83 c4 60          	add    $0x60,%rsp
  f55c44:	5b                   	pop    %rbx
  f55c45:	41 5c                	pop    %r12
  f55c47:	c9                   	leave
  f55c48:	c3                   	ret

# clear-pack-list; nearest-symbol text is not a method name

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5e772 <KPackList::~KPackList()@@Base+0x1a>:
  f5e772:	55                   	push   %rbp
  f5e773:	48 89 e5             	mov    %rsp,%rbp
  f5e776:	53                   	push   %rbx
  f5e777:	48 83 ec 28          	sub    $0x28,%rsp
  f5e77b:	48 89 7d d8          	mov    %rdi,-0x28(%rbp)
  f5e77f:	c7 45 ec 00 00 00 00 	movl   $0x0,-0x14(%rbp)
  f5e786:	eb 27                	jmp    f5e7af <KPackList::~KPackList()@@Base+0x57>
  f5e788:	8b 55 ec             	mov    -0x14(%rbp),%edx
  f5e78b:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f5e78f:	48 63 d2             	movslq %edx,%rdx
  f5e792:	48 8b 1c d0          	mov    (%rax,%rdx,8),%rbx
  f5e796:	48 85 db             	test   %rbx,%rbx
  f5e799:	74 10                	je     f5e7ab <KPackList::~KPackList()@@Base+0x53>
  f5e79b:	48 89 df             	mov    %rbx,%rdi
  f5e79e:	e8 cf 33 02 00       	call   f81b72 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x22e>
  f5e7a3:	48 89 df             	mov    %rbx,%rdi
  f5e7a6:	e8 15 5c 3f 00       	call   13543c0 <operator delete[](void*)@@Base>
  f5e7ab:	83 45 ec 01          	addl   $0x1,-0x14(%rbp)
  f5e7af:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f5e7b3:	8b 80 00 01 00 00    	mov    0x100(%rax),%eax
  f5e7b9:	3b 45 ec             	cmp    -0x14(%rbp),%eax
  f5e7bc:	0f 9f c0             	setg   %al
  f5e7bf:	84 c0                	test   %al,%al
  f5e7c1:	75 c5                	jne    f5e788 <KPackList::~KPackList()@@Base+0x30>
  f5e7c3:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f5e7c7:	c7 80 00 01 00 00 00 	movl   $0x0,0x100(%rax)
  f5e7ce:	00 00 00 
  f5e7d1:	e8 cc 32 02 00       	call   f81aa2 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x15e>
  f5e7d6:	48 83 c4 28          	add    $0x28,%rsp
  f5e7da:	5b                   	pop    %rbx
  f5e7db:	c9                   	leave
  f5e7dc:	c3                   	ret
  f5e7dd:	90                   	nop

# ordered-pack-lookup; nearest-symbol text is not a method name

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

# pack-path-query; nearest-symbol text is not a method name

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5e850 <KPackList::~KPackList()@@Base+0xf8>:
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

# mount-config-iteration; nearest-symbol text is not a method name

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5e8e8 <KPackList::~KPackList()@@Base+0x190>:
  f5e8e8:	55                   	push   %rbp
  f5e8e9:	48 89 e5             	mov    %rsp,%rbp
  f5e8ec:	41 55                	push   %r13
  f5e8ee:	41 54                	push   %r12
  f5e8f0:	53                   	push   %rbx
  f5e8f1:	48 81 ec 98 01 00 00 	sub    $0x198,%rsp
  f5e8f8:	48 89 bd 68 fe ff ff 	mov    %rdi,-0x198(%rbp)
  f5e8ff:	48 89 b5 60 fe ff ff 	mov    %rsi,-0x1a0(%rbp)
  f5e906:	48 89 95 58 fe ff ff 	mov    %rdx,-0x1a8(%rbp)
  f5e90d:	89 8d 54 fe ff ff    	mov    %ecx,-0x1ac(%rbp)
  f5e913:	48 8b 85 68 fe ff ff 	mov    -0x198(%rbp),%rax
  f5e91a:	48 89 c7             	mov    %rax,%rdi
  f5e91d:	e8 50 fe ff ff       	call   f5e772 <KPackList::~KPackList()@@Base+0x1a>
  f5e922:	e8 3d 31 02 00       	call   f81a64 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x120>
  f5e927:	85 c0                	test   %eax,%eax
  f5e929:	0f 94 c0             	sete   %al
  f5e92c:	84 c0                	test   %al,%al
  f5e92e:	74 0a                	je     f5e93a <KPackList::~KPackList()@@Base+0x1e2>
  f5e930:	bb 00 00 00 00       	mov    $0x0,%ebx
  f5e935:	e9 d7 03 00 00       	jmp    f5ed11 <KPackList::~KPackList()@@Base+0x5b9>
  f5e93a:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  f5e93e:	48 89 c7             	mov    %rax,%rdi
  f5e941:	e8 8c cf 4f ff       	call   45b8d2 <KMutex::~KMutex()@@Base+0x1c6>
  f5e946:	48 8b 85 60 fe ff ff 	mov    -0x1a0(%rbp),%rax
  f5e94d:	ba 00 00 00 00       	mov    $0x0,%edx
  f5e952:	be 01 00 00 00       	mov    $0x1,%esi
  f5e957:	48 89 c7             	mov    %rax,%rdi
  f5e95a:	e8 c9 81 ff ff       	call   f56b28 <KStateChessConfig::~KStateChessConfig()@@Base+0x2c62>
  f5e95f:	48 89 c2             	mov    %rax,%rdx
  f5e962:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  f5e966:	48 89 d6             	mov    %rdx,%rsi
  f5e969:	48 89 c7             	mov    %rax,%rdi
  f5e96c:	e8 91 cf 4f ff       	call   45b902 <KMutex::~KMutex()@@Base+0x1f6>
  f5e971:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  f5e975:	48 89 c7             	mov    %rax,%rdi
  f5e978:	e8 b5 cf 4f ff       	call   45b932 <KMutex::~KMutex()@@Base+0x226>
  f5e97d:	83 f0 01             	xor    $0x1,%eax
  f5e980:	84 c0                	test   %al,%al
  f5e982:	74 25                	je     f5e9a9 <KPackList::~KPackList()@@Base+0x251>
  f5e984:	48 8b 85 60 fe ff ff 	mov    -0x1a0(%rbp),%rax
  f5e98b:	48 89 c6             	mov    %rax,%rsi
  f5e98e:	48 8d 3d 3b d6 61 00 	lea    0x61d63b(%rip),%rdi        # 157bfd0 <__lzo_copyright@@Base+0x5148d>
  f5e995:	b8 00 00 00 00       	mov    $0x0,%eax
  f5e99a:	e8 c9 c4 4e ff       	call   44ae68 <printf@plt>
  f5e99f:	bb 00 00 00 00       	mov    $0x0,%ebx
  f5e9a4:	e9 5c 03 00 00       	jmp    f5ed05 <KPackList::~KPackList()@@Base+0x5ad>
  f5e9a9:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  f5e9ad:	48 89 c7             	mov    %rax,%rdi
  f5e9b0:	e8 95 cf 4f ff       	call   45b94a <KMutex::~KMutex()@@Base+0x23e>
  f5e9b5:	48 8b 10             	mov    (%rax),%rdx
  f5e9b8:	48 83 c2 48          	add    $0x48,%rdx
  f5e9bc:	48 8b 1a             	mov    (%rdx),%rbx
  f5e9bf:	48 8d 55 80          	lea    -0x80(%rbp),%rdx
  f5e9c3:	48 8b b5 58 fe ff ff 	mov    -0x1a8(%rbp),%rsi
  f5e9ca:	41 b9 40 00 00 00    	mov    $0x40,%r9d
  f5e9d0:	49 89 d0             	mov    %rdx,%r8
  f5e9d3:	48 8d 0d 19 d6 61 00 	lea    0x61d619(%rip),%rcx        # 157bff3 <__lzo_copyright@@Base+0x514b0>
  f5e9da:	48 8d 15 13 d6 61 00 	lea    0x61d613(%rip),%rdx        # 157bff4 <__lzo_copyright@@Base+0x514b1>
  f5e9e1:	48 89 c7             	mov    %rax,%rdi
  f5e9e4:	ff d3                	call   *%rbx
  f5e9e6:	85 c0                	test   %eax,%eax
  f5e9e8:	0f 95 c0             	setne  %al
  f5e9eb:	84 c0                	test   %al,%al
  f5e9ed:	74 18                	je     f5ea07 <KPackList::~KPackList()@@Base+0x2af>
  f5e9ef:	48 8d 55 80          	lea    -0x80(%rbp),%rdx
  f5e9f3:	48 8d 85 70 fe ff ff 	lea    -0x190(%rbp),%rax
  f5e9fa:	48 89 d6             	mov    %rdx,%rsi
  f5e9fd:	48 89 c7             	mov    %rax,%rdi
  f5ea00:	e8 e3 c9 4e ff       	call   44b3e8 <strcpy@plt>
  f5ea05:	eb 0f                	jmp    f5ea16 <KPackList::~KPackList()@@Base+0x2be>
  f5ea07:	48 8d 85 70 fe ff ff 	lea    -0x190(%rbp),%rax
  f5ea0e:	48 89 c7             	mov    %rax,%rdi
  f5ea11:	e8 4b 75 ff ff       	call   f55f61 <KStateChessConfig::~KStateChessConfig()@@Base+0x209b>
  f5ea16:	48 8d 85 70 fe ff ff 	lea    -0x190(%rbp),%rax
  f5ea1d:	48 89 c7             	mov    %rax,%rdi
  f5ea20:	e8 b3 c9 4e ff       	call   44b3d8 <strlen@plt>
  f5ea25:	89 45 d8             	mov    %eax,-0x28(%rbp)
  f5ea28:	8b 45 d8             	mov    -0x28(%rbp),%eax
  f5ea2b:	83 e8 01             	sub    $0x1,%eax
  f5ea2e:	48 98                	cltq
  f5ea30:	0f b6 84 05 70 fe ff 	movzbl -0x190(%rbp,%rax,1),%eax
  f5ea37:	ff 
  f5ea38:	3c 5c                	cmp    $0x5c,%al
  f5ea3a:	75 14                	jne    f5ea50 <KPackList::~KPackList()@@Base+0x2f8>
  f5ea3c:	8b 45 d8             	mov    -0x28(%rbp),%eax
  f5ea3f:	83 e8 01             	sub    $0x1,%eax
  f5ea42:	48 98                	cltq
  f5ea44:	0f b6 84 05 70 fe ff 	movzbl -0x190(%rbp,%rax,1),%eax
  f5ea4b:	ff 
  f5ea4c:	3c 2f                	cmp    $0x2f,%al
  f5ea4e:	74 1e                	je     f5ea6e <KPackList::~KPackList()@@Base+0x316>
  f5ea50:	8b 45 d8             	mov    -0x28(%rbp),%eax
  f5ea53:	48 98                	cltq
  f5ea55:	c6 84 05 70 fe ff ff 	movb   $0x2f,-0x190(%rbp,%rax,1)
  f5ea5c:	2f 
  f5ea5d:	83 45 d8 01          	addl   $0x1,-0x28(%rbp)
  f5ea61:	8b 45 d8             	mov    -0x28(%rbp),%eax
  f5ea64:	48 98                	cltq
  f5ea66:	c6 84 05 70 fe ff ff 	movb   $0x0,-0x190(%rbp,%rax,1)
  f5ea6d:	00 
  f5ea6e:	c7 45 dc 00 00 00 00 	movl   $0x0,-0x24(%rbp)
  f5ea75:	e9 50 02 00 00       	jmp    f5ecca <KPackList::~KPackList()@@Base+0x572>
  f5ea7a:	8b 55 dc             	mov    -0x24(%rbp),%edx
  f5ea7d:	48 8d 45 c0          	lea    -0x40(%rbp),%rax
  f5ea81:	48 8d 35 71 d5 61 00 	lea    0x61d571(%rip),%rsi        # 157bff9 <__lzo_copyright@@Base+0x514b6>
  f5ea88:	48 89 c7             	mov    %rax,%rdi
  f5ea8b:	b8 00 00 00 00       	mov    $0x0,%eax
  f5ea90:	e8 23 d5 4e ff       	call   44bfb8 <sprintf@plt>
  f5ea95:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  f5ea99:	48 89 c7             	mov    %rax,%rdi
  f5ea9c:	e8 a9 ce 4f ff       	call   45b94a <KMutex::~KMutex()@@Base+0x23e>
  f5eaa1:	48 8b 10             	mov    (%rax),%rdx
  f5eaa4:	48 83 c2 48          	add    $0x48,%rdx
  f5eaa8:	48 8b 1a             	mov    (%rdx),%rbx
  f5eaab:	48 8d 4d 80          	lea    -0x80(%rbp),%rcx
  f5eaaf:	48 8d 55 c0          	lea    -0x40(%rbp),%rdx
  f5eab3:	48 8b b5 58 fe ff ff 	mov    -0x1a8(%rbp),%rsi
  f5eaba:	41 b9 40 00 00 00    	mov    $0x40,%r9d
  f5eac0:	49 89 c8             	mov    %rcx,%r8
  f5eac3:	48 8d 0d 29 d5 61 00 	lea    0x61d529(%rip),%rcx        # 157bff3 <__lzo_copyright@@Base+0x514b0>
  f5eaca:	48 89 c7             	mov    %rax,%rdi
  f5eacd:	ff d3                	call   *%rbx
  f5eacf:	85 c0                	test   %eax,%eax
  f5ead1:	0f 94 c0             	sete   %al
  f5ead4:	84 c0                	test   %al,%al
  f5ead6:	0f 85 ff 01 00 00    	jne    f5ecdb <KPackList::~KPackList()@@Base+0x583>
  f5eadc:	0f b6 45 80          	movzbl -0x80(%rbp),%eax
  f5eae0:	84 c0                	test   %al,%al
  f5eae2:	0f 84 f6 01 00 00    	je     f5ecde <KPackList::~KPackList()@@Base+0x586>
  f5eae8:	8b 45 d8             	mov    -0x28(%rbp),%eax
  f5eaeb:	48 63 d0             	movslq %eax,%rdx
  f5eaee:	48 8d 85 70 fe ff ff 	lea    -0x190(%rbp),%rax
  f5eaf5:	48 01 d0             	add    %rdx,%rax
  f5eaf8:	48 8d 55 80          	lea    -0x80(%rbp),%rdx
  f5eafc:	48 89 d6             	mov    %rdx,%rsi
  f5eaff:	48 89 c7             	mov    %rax,%rdi
  f5eb02:	e8 e1 c8 4e ff       	call   44b3e8 <strcpy@plt>
  f5eb07:	bf 40 00 00 00       	mov    $0x40,%edi
  f5eb0c:	e8 ef 64 3f 00       	call   1355000 <operator new[](unsigned long)@@Base>
  f5eb11:	48 89 c3             	mov    %rax,%rbx
  f5eb14:	48 89 d8             	mov    %rbx,%rax
  f5eb17:	48 89 c7             	mov    %rax,%rdi
  f5eb1a:	e8 0b 30 02 00       	call   f81b2a <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x1e6>
  f5eb1f:	eb 19                	jmp    f5eb3a <KPackList::~KPackList()@@Base+0x3e2>
  f5eb21:	41 89 d4             	mov    %edx,%r12d
  f5eb24:	49 89 c5             	mov    %rax,%r13
  f5eb27:	48 89 df             	mov    %rbx,%rdi
  f5eb2a:	e8 91 58 3f 00       	call   13543c0 <operator delete[](void*)@@Base>
  f5eb2f:	4c 89 e8             	mov    %r13,%rax
  f5eb32:	49 63 d4             	movslq %r12d,%rdx
  f5eb35:	e9 ac 01 00 00       	jmp    f5ece6 <KPackList::~KPackList()@@Base+0x58e>
  f5eb3a:	48 8b 85 68 fe ff ff 	mov    -0x198(%rbp),%rax
  f5eb41:	8b 90 00 01 00 00    	mov    0x100(%rax),%edx
  f5eb47:	48 89 d9             	mov    %rbx,%rcx
  f5eb4a:	48 8b 85 68 fe ff ff 	mov    -0x198(%rbp),%rax
  f5eb51:	48 63 d2             	movslq %edx,%rdx
  f5eb54:	48 89 0c d0          	mov    %rcx,(%rax,%rdx,8)
  f5eb58:	48 8b 85 68 fe ff ff 	mov    -0x198(%rbp),%rax
  f5eb5f:	8b 90 00 01 00 00    	mov    0x100(%rax),%edx
  f5eb65:	48 8b 85 68 fe ff ff 	mov    -0x198(%rbp),%rax
  f5eb6c:	48 63 d2             	movslq %edx,%rdx
  f5eb6f:	48 8b 04 d0          	mov    (%rax,%rdx,8),%rax
  f5eb73:	48 85 c0             	test   %rax,%rax
  f5eb76:	0f 84 4a 01 00 00    	je     f5ecc6 <KPackList::~KPackList()@@Base+0x56e>
  f5eb7c:	83 bd 54 fe ff ff 00 	cmpl   $0x0,-0x1ac(%rbp)
  f5eb83:	0f 85 9e 00 00 00    	jne    f5ec27 <KPackList::~KPackList()@@Base+0x4cf>
  f5eb89:	48 8b 85 68 fe ff ff 	mov    -0x198(%rbp),%rax
  f5eb90:	8b 90 00 01 00 00    	mov    0x100(%rax),%edx
  f5eb96:	48 8b 85 68 fe ff ff 	mov    -0x198(%rbp),%rax
  f5eb9d:	8b 88 00 01 00 00    	mov    0x100(%rax),%ecx
  f5eba3:	48 8b 85 68 fe ff ff 	mov    -0x198(%rbp),%rax
  f5ebaa:	48 63 c9             	movslq %ecx,%rcx
  f5ebad:	48 8b 04 c8          	mov    (%rax,%rcx,8),%rax
  f5ebb1:	48 8d 8d 70 fe ff ff 	lea    -0x190(%rbp),%rcx
  f5ebb8:	48 89 ce             	mov    %rcx,%rsi
  f5ebbb:	48 89 c7             	mov    %rax,%rdi
  f5ebbe:	e8 01 30 02 00       	call   f81bc4 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x280>
  f5ebc3:	85 c0                	test   %eax,%eax
  f5ebc5:	0f 95 c0             	setne  %al
  f5ebc8:	84 c0                	test   %al,%al
  f5ebca:	74 22                	je     f5ebee <KPackList::~KPackList()@@Base+0x496>
  f5ebcc:	48 8b 85 68 fe ff ff 	mov    -0x198(%rbp),%rax
  f5ebd3:	8b 80 00 01 00 00    	mov    0x100(%rax),%eax
  f5ebd9:	8d 50 01             	lea    0x1(%rax),%edx
  f5ebdc:	48 8b 85 68 fe ff ff 	mov    -0x198(%rbp),%rax
  f5ebe3:	89 90 00 01 00 00    	mov    %edx,0x100(%rax)
  f5ebe9:	e9 d8 00 00 00       	jmp    f5ecc6 <KPackList::~KPackList()@@Base+0x56e>
  f5ebee:	48 8b 85 68 fe ff ff 	mov    -0x198(%rbp),%rax
  f5ebf5:	8b 90 00 01 00 00    	mov    0x100(%rax),%edx
  f5ebfb:	48 8b 85 68 fe ff ff 	mov    -0x198(%rbp),%rax
  f5ec02:	48 63 d2             	movslq %edx,%rdx
  f5ec05:	48 8b 1c d0          	mov    (%rax,%rdx,8),%rbx
  f5ec09:	48 85 db             	test   %rbx,%rbx
  f5ec0c:	0f 84 b4 00 00 00    	je     f5ecc6 <KPackList::~KPackList()@@Base+0x56e>
  f5ec12:	48 89 df             	mov    %rbx,%rdi
  f5ec15:	e8 58 2f 02 00       	call   f81b72 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x22e>
  f5ec1a:	48 89 df             	mov    %rbx,%rdi
  f5ec1d:	e8 9e 57 3f 00       	call   13543c0 <operator delete[](void*)@@Base>
  f5ec22:	e9 9f 00 00 00       	jmp    f5ecc6 <KPackList::~KPackList()@@Base+0x56e>
  f5ec27:	83 bd 54 fe ff ff 01 	cmpl   $0x1,-0x1ac(%rbp)
  f5ec2e:	0f 85 92 00 00 00    	jne    f5ecc6 <KPackList::~KPackList()@@Base+0x56e>
  f5ec34:	48 8b 85 68 fe ff ff 	mov    -0x198(%rbp),%rax
  f5ec3b:	8b 90 00 01 00 00    	mov    0x100(%rax),%edx
  f5ec41:	48 8b 85 68 fe ff ff 	mov    -0x198(%rbp),%rax
  f5ec48:	8b 88 00 01 00 00    	mov    0x100(%rax),%ecx
  f5ec4e:	48 8b 85 68 fe ff ff 	mov    -0x198(%rbp),%rax
  f5ec55:	48 63 c9             	movslq %ecx,%rcx
  f5ec58:	48 8b 04 c8          	mov    (%rax,%rcx,8),%rax
  f5ec5c:	48 8d 8d 70 fe ff ff 	lea    -0x190(%rbp),%rcx
  f5ec63:	48 89 ce             	mov    %rcx,%rsi
  f5ec66:	48 89 c7             	mov    %rax,%rdi
  f5ec69:	e8 46 31 02 00       	call   f81db4 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x470>
  f5ec6e:	85 c0                	test   %eax,%eax
  f5ec70:	0f 95 c0             	setne  %al
  f5ec73:	84 c0                	test   %al,%al
  f5ec75:	74 1f                	je     f5ec96 <KPackList::~KPackList()@@Base+0x53e>
  f5ec77:	48 8b 85 68 fe ff ff 	mov    -0x198(%rbp),%rax
  f5ec7e:	8b 80 00 01 00 00    	mov    0x100(%rax),%eax
  f5ec84:	8d 50 01             	lea    0x1(%rax),%edx
  f5ec87:	48 8b 85 68 fe ff ff 	mov    -0x198(%rbp),%rax
  f5ec8e:	89 90 00 01 00 00    	mov    %edx,0x100(%rax)
  f5ec94:	eb 30                	jmp    f5ecc6 <KPackList::~KPackList()@@Base+0x56e>
  f5ec96:	48 8b 85 68 fe ff ff 	mov    -0x198(%rbp),%rax
  f5ec9d:	8b 90 00 01 00 00    	mov    0x100(%rax),%edx
  f5eca3:	48 8b 85 68 fe ff ff 	mov    -0x198(%rbp),%rax
  f5ecaa:	48 63 d2             	movslq %edx,%rdx
  f5ecad:	48 8b 1c d0          	mov    (%rax,%rdx,8),%rbx
  f5ecb1:	48 85 db             	test   %rbx,%rbx
  f5ecb4:	74 10                	je     f5ecc6 <KPackList::~KPackList()@@Base+0x56e>
  f5ecb6:	48 89 df             	mov    %rbx,%rdi
  f5ecb9:	e8 b4 2e 02 00       	call   f81b72 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x22e>
  f5ecbe:	48 89 df             	mov    %rbx,%rdi
  f5ecc1:	e8 fa 56 3f 00       	call   13543c0 <operator delete[](void*)@@Base>
  f5ecc6:	83 45 dc 01          	addl   $0x1,-0x24(%rbp)
  f5ecca:	83 7d dc 1f          	cmpl   $0x1f,-0x24(%rbp)
  f5ecce:	0f 9e c0             	setle  %al
  f5ecd1:	84 c0                	test   %al,%al
  f5ecd3:	0f 85 a1 fd ff ff    	jne    f5ea7a <KPackList::~KPackList()@@Base+0x322>
  f5ecd9:	eb 04                	jmp    f5ecdf <KPackList::~KPackList()@@Base+0x587>
  f5ecdb:	90                   	nop
  f5ecdc:	eb 01                	jmp    f5ecdf <KPackList::~KPackList()@@Base+0x587>
  f5ecde:	90                   	nop
  f5ecdf:	bb 01 00 00 00       	mov    $0x1,%ebx
  f5ece4:	eb 1f                	jmp    f5ed05 <KPackList::~KPackList()@@Base+0x5ad>
  f5ece6:	89 d3                	mov    %edx,%ebx
  f5ece8:	49 89 c4             	mov    %rax,%r12
  f5eceb:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  f5ecef:	48 89 c7             	mov    %rax,%rdi
  f5ecf2:	e8 f1 cb 4f ff       	call   45b8e8 <KMutex::~KMutex()@@Base+0x1dc>
  f5ecf7:	4c 89 e0             	mov    %r12,%rax
  f5ecfa:	48 63 d3             	movslq %ebx,%rdx
  f5ecfd:	48 89 c7             	mov    %rax,%rdi
  f5ed00:	e8 23 cb 4e ff       	call   44b828 <_Unwind_Resume@plt>
  f5ed05:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  f5ed09:	48 89 c7             	mov    %rax,%rdi
  f5ed0c:	e8 d7 cb 4f ff       	call   45b8e8 <KMutex::~KMutex()@@Base+0x1dc>
  f5ed11:	89 d8                	mov    %ebx,%eax
  f5ed13:	48 81 c4 98 01 00 00 	add    $0x198,%rsp
  f5ed1a:	5b                   	pop    %rbx
  f5ed1b:	41 5c                	pop    %r12
  f5ed1d:	41 5d                	pop    %r13
  f5ed1f:	c9                   	leave
  f5ed20:	c3                   	ret

# pack-file-open; nearest-symbol text is not a method name

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f59772 <KRecycleBin<KIniFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x246>:
  f59772:	55                   	push   %rbp
  f59773:	48 89 e5             	mov    %rsp,%rbp
  f59776:	48 83 ec 10          	sub    $0x10,%rsp
  f5977a:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  f5977e:	48 89 75 f0          	mov    %rsi,-0x10(%rbp)
  f59782:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  f59786:	48 8b 00             	mov    (%rax),%rax
  f59789:	48 83 c0 58          	add    $0x58,%rax
  f5978d:	48 8b 00             	mov    (%rax),%rax
  f59790:	48 8b 55 f8          	mov    -0x8(%rbp),%rdx
  f59794:	48 89 d7             	mov    %rdx,%rdi
  f59797:	ff d0                	call   *%rax
  f59799:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  f5979d:	48 8d 50 08          	lea    0x8(%rax),%rdx
  f597a1:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  f597a5:	48 89 c6             	mov    %rax,%rsi
  f597a8:	48 8b 05 e9 28 f3 00 	mov    0xf328e9(%rip),%rax        # 1e8c098 <g_EnginePackList@@Base-0x2a72188>
  f597af:	48 89 c7             	mov    %rax,%rdi
  f597b2:	e8 99 50 00 00       	call   f5e850 <KPackList::~KPackList()@@Base+0xf8>
  f597b7:	85 c0                	test   %eax,%eax
  f597b9:	0f 95 c0             	setne  %al
  f597bc:	84 c0                	test   %al,%al
  f597be:	74 07                	je     f597c7 <KRecycleBin<KIniFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x29b>
  f597c0:	b8 01 00 00 00       	mov    $0x1,%eax
  f597c5:	eb 1c                	jmp    f597e3 <KRecycleBin<KIniFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x2b7>
  f597c7:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  f597cb:	48 8b 00             	mov    (%rax),%rax
  f597ce:	48 83 c0 58          	add    $0x58,%rax
  f597d2:	48 8b 00             	mov    (%rax),%rax
  f597d5:	48 8b 55 f8          	mov    -0x8(%rbp),%rdx
  f597d9:	48 89 d7             	mov    %rdx,%rdi
  f597dc:	ff d0                	call   *%rax
  f597de:	b8 00 00 00 00       	mov    $0x0,%eax
  f597e3:	c9                   	leave
  f597e4:	c3                   	ret

# pack-file-transfer; nearest-symbol text is not a method name

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f59bdc <KRecycleBin<KIniFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x6b0>:
  f59bdc:	55                   	push   %rbp
  f59bdd:	48 89 e5             	mov    %rsp,%rbp
  f59be0:	48 83 ec 20          	sub    $0x20,%rsp
  f59be4:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  f59be8:	48 8b 05 09 0f f3 00 	mov    0xf30f09(%rip),%rax        # 1e8aaf8 <KPackFile::ms_Recycle@@Base-0x2a736a8>
  f59bef:	48 89 c7             	mov    %rax,%rdi
  f59bf2:	e8 e5 02 00 00       	call   f59edc <KRecycleBin<KIniFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x9b0>
  f59bf7:	48 89 45 f8          	mov    %rax,-0x8(%rbp)
  f59bfb:	48 83 7d f8 00       	cmpq   $0x0,-0x8(%rbp)
  f59c00:	74 5f                	je     f59c61 <KRecycleBin<KIniFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x735>
  f59c02:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  f59c06:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  f59c0a:	48 89 d6             	mov    %rdx,%rsi
  f59c0d:	48 89 c7             	mov    %rax,%rdi
  f59c10:	e8 55 01 00 00       	call   f59d6a <KRecycleBin<KIniFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x83e>
  f59c15:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f59c19:	c7 40 08 00 00 00 00 	movl   $0x0,0x8(%rax)
  f59c20:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f59c24:	66 c7 40 0c 00 00    	movw   $0x0,0xc(%rax)
  f59c2a:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f59c2e:	c7 40 10 00 00 00 00 	movl   $0x0,0x10(%rax)
  f59c35:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f59c39:	66 c7 40 0e ff ff    	movw   $0xffff,0xe(%rax)
  f59c3f:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f59c43:	c7 40 14 00 00 00 00 	movl   $0x0,0x14(%rax)
  f59c4a:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f59c4e:	c7 40 18 00 00 00 00 	movl   $0x0,0x18(%rax)
  f59c55:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f59c59:	48 c7 40 20 00 00 00 	movq   $0x0,0x20(%rax)
  f59c60:	00 
  f59c61:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  f59c65:	c9                   	leave
  f59c66:	c3                   	ret

# loose-file-open; nearest-symbol text is not a method name

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f80fce <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x19d4>:
  f80fce:	55                   	push   %rbp
  f80fcf:	48 89 e5             	mov    %rsp,%rbp
  f80fd2:	48 81 ec 40 01 00 00 	sub    $0x140,%rsp
  f80fd9:	48 89 bd d8 fe ff ff 	mov    %rdi,-0x128(%rbp)
  f80fe0:	48 89 b5 d0 fe ff ff 	mov    %rsi,-0x130(%rbp)
  f80fe7:	89 95 cc fe ff ff    	mov    %edx,-0x134(%rbp)
  f80fed:	48 8b 85 d8 fe ff ff 	mov    -0x128(%rbp),%rax
  f80ff4:	48 8b 00             	mov    (%rax),%rax
  f80ff7:	48 83 c0 58          	add    $0x58,%rax
  f80ffb:	48 8b 00             	mov    (%rax),%rax
  f80ffe:	48 8b 95 d8 fe ff ff 	mov    -0x128(%rbp),%rdx
  f81005:	48 89 d7             	mov    %rdx,%rdi
  f81008:	ff d0                	call   *%rax
  f8100a:	48 8b 95 d0 fe ff ff 	mov    -0x130(%rbp),%rdx
  f81011:	48 8d 85 e0 fe ff ff 	lea    -0x120(%rbp),%rax
  f81018:	48 89 d6             	mov    %rdx,%rsi
  f8101b:	48 89 c7             	mov    %rax,%rdi
  f8101e:	e8 bc 50 fd ff       	call   f560df <KStateChessConfig::~KStateChessConfig()@@Base+0x2219>
  f81023:	48 8d 85 e0 fe ff ff 	lea    -0x120(%rbp),%rax
  f8102a:	48 89 45 f0          	mov    %rax,-0x10(%rbp)
  f8102e:	eb 17                	jmp    f81047 <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1a4d>
  f81030:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  f81034:	0f b6 00             	movzbl (%rax),%eax
  f81037:	3c 5c                	cmp    $0x5c,%al
  f81039:	75 07                	jne    f81042 <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1a48>
  f8103b:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  f8103f:	c6 00 2f             	movb   $0x2f,(%rax)
  f81042:	48 83 45 f0 01       	addq   $0x1,-0x10(%rbp)
  f81047:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  f8104b:	0f b6 00             	movzbl (%rax),%eax
  f8104e:	84 c0                	test   %al,%al
  f81050:	0f 95 c0             	setne  %al
  f81053:	84 c0                	test   %al,%al
  f81055:	75 d9                	jne    f81030 <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1a36>
  f81057:	48 8d 05 82 df 5f 00 	lea    0x5fdf82(%rip),%rax        # 157efe0 <__ucl_copyright@@Base+0x1fa0>
  f8105e:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  f81062:	83 bd cc fe ff ff 00 	cmpl   $0x0,-0x134(%rbp)
  f81069:	74 35                	je     f810a0 <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1aa6>
  f8106b:	48 8d 85 e0 fe ff ff 	lea    -0x120(%rbp),%rax
  f81072:	be 00 00 00 00       	mov    $0x0,%esi
  f81077:	48 89 c7             	mov    %rax,%rdi
  f8107a:	e8 e6 55 fd ff       	call   f56665 <KStateChessConfig::~KStateChessConfig()@@Base+0x279f>
  f8107f:	85 c0                	test   %eax,%eax
  f81081:	0f 95 c0             	setne  %al
  f81084:	84 c0                	test   %al,%al
  f81086:	74 0d                	je     f81095 <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1a9b>
  f81088:	48 8d 05 54 df 5f 00 	lea    0x5fdf54(%rip),%rax        # 157efe3 <__ucl_copyright@@Base+0x1fa3>
  f8108f:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  f81093:	eb 0b                	jmp    f810a0 <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1aa6>
  f81095:	48 8d 05 4b df 5f 00 	lea    0x5fdf4b(%rip),%rax        # 157efe7 <__ucl_copyright@@Base+0x1fa7>
  f8109c:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  f810a0:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  f810a4:	48 8d 85 e0 fe ff ff 	lea    -0x120(%rbp),%rax
  f810ab:	48 89 d6             	mov    %rdx,%rsi
  f810ae:	48 89 c7             	mov    %rax,%rdi
  f810b1:	e8 52 b1 4c ff       	call   44c208 <fopen@plt>
  f810b6:	48 8b 95 d8 fe ff ff 	mov    -0x128(%rbp),%rdx
  f810bd:	48 89 42 08          	mov    %rax,0x8(%rdx)
  f810c1:	48 8b 85 d8 fe ff ff 	mov    -0x128(%rbp),%rax
  f810c8:	48 8b 40 08          	mov    0x8(%rax),%rax
  f810cc:	48 85 c0             	test   %rax,%rax
  f810cf:	75 68                	jne    f81139 <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1b3f>
  f810d1:	c7 45 fc 00 00 00 00 	movl   $0x0,-0x4(%rbp)
  f810d8:	eb 23                	jmp    f810fd <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1b03>
  f810da:	80 7d fb 40          	cmpb   $0x40,-0x5(%rbp)
  f810de:	7e 19                	jle    f810f9 <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1aff>
  f810e0:	80 7d fb 5a          	cmpb   $0x5a,-0x5(%rbp)
  f810e4:	7f 13                	jg     f810f9 <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1aff>
  f810e6:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f810e9:	0f b6 55 fb          	movzbl -0x5(%rbp),%edx
  f810ed:	83 c2 20             	add    $0x20,%edx
  f810f0:	48 98                	cltq
  f810f2:	88 94 05 e0 fe ff ff 	mov    %dl,-0x120(%rbp,%rax,1)
  f810f9:	83 45 fc 01          	addl   $0x1,-0x4(%rbp)
  f810fd:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f81100:	48 98                	cltq
  f81102:	0f b6 84 05 e0 fe ff 	movzbl -0x120(%rbp,%rax,1),%eax
  f81109:	ff 
  f8110a:	88 45 fb             	mov    %al,-0x5(%rbp)
  f8110d:	80 7d fb 00          	cmpb   $0x0,-0x5(%rbp)
  f81111:	0f 95 c0             	setne  %al
  f81114:	84 c0                	test   %al,%al
  f81116:	75 c2                	jne    f810da <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1ae0>
  f81118:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  f8111c:	48 8d 85 e0 fe ff ff 	lea    -0x120(%rbp),%rax
  f81123:	48 89 d6             	mov    %rdx,%rsi
  f81126:	48 89 c7             	mov    %rax,%rdi
  f81129:	e8 da b0 4c ff       	call   44c208 <fopen@plt>
  f8112e:	48 8b 95 d8 fe ff ff 	mov    -0x128(%rbp),%rdx
  f81135:	48 89 42 08          	mov    %rax,0x8(%rdx)
  f81139:	83 bd cc fe ff ff 00 	cmpl   $0x0,-0x134(%rbp)
  f81140:	74 1e                	je     f81160 <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1b66>
  f81142:	48 8b 85 d8 fe ff ff 	mov    -0x128(%rbp),%rax
  f81149:	48 8b 40 08          	mov    0x8(%rax),%rax
  f8114d:	48 85 c0             	test   %rax,%rax
  f81150:	74 0e                	je     f81160 <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1b66>
  f81152:	48 8b 85 d8 fe ff ff 	mov    -0x128(%rbp),%rax
  f81159:	c7 40 18 ff ff ff ff 	movl   $0xffffffff,0x18(%rax)
  f81160:	48 8b 85 d8 fe ff ff 	mov    -0x128(%rbp),%rax
  f81167:	48 8b 40 08          	mov    0x8(%rax),%rax
  f8116b:	48 85 c0             	test   %rax,%rax
  f8116e:	0f 95 c0             	setne  %al
  f81171:	0f b6 c0             	movzbl %al,%eax
  f81174:	c9                   	leave
  f81175:	c3                   	ret

# lookup-cache-before-directory; nearest-symbol text is not a method name

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f82938 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xff4>:
  f82938:	55                   	push   %rbp
  f82939:	48 89 e5             	mov    %rsp,%rbp
  f8293c:	48 83 ec 30          	sub    $0x30,%rsp
  f82940:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  f82944:	89 75 e4             	mov    %esi,-0x1c(%rbp)
  f82947:	48 89 55 d8          	mov    %rdx,-0x28(%rbp)
  f8294b:	c7 45 f8 00 00 00 00 	movl   $0x0,-0x8(%rbp)
  f82952:	83 7d e4 00          	cmpl   $0x0,-0x1c(%rbp)
  f82956:	0f 84 73 01 00 00    	je     f82acf <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x118b>
  f8295c:	48 8b 05 b5 a0 f0 00 	mov    0xf0a0b5(%rip),%rax        # 1e8ca18 <XPackFile::ms_ReadCritical@@Base-0x2a77968>
  f82963:	48 89 c7             	mov    %rax,%rdi
  f82966:	e8 8d 88 4c ff       	call   44b1f8 <pthread_mutex_lock@plt>
  f8296b:	8b 4d e4             	mov    -0x1c(%rbp),%ecx
  f8296e:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f82972:	ba ff ff ff ff       	mov    $0xffffffff,%edx
  f82977:	89 ce                	mov    %ecx,%esi
  f82979:	48 89 c7             	mov    %rax,%rdi
  f8297c:	e8 61 02 00 00       	call   f82be2 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x129e>
  f82981:	89 c2                	mov    %eax,%edx
  f82983:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f82987:	66 89 50 04          	mov    %dx,0x4(%rax)
  f8298b:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f8298f:	0f b7 40 04          	movzwl 0x4(%rax),%eax
  f82993:	66 85 c0             	test   %ax,%ax
  f82996:	0f 88 b1 00 00 00    	js     f82a4d <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x1109>
  f8299c:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f829a0:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  f829a3:	89 10                	mov    %edx,(%rax)
  f829a5:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f829a9:	0f b7 40 04          	movzwl 0x4(%rax),%eax
  f829ad:	98                   	cwtl
  f829ae:	48 8b 0d 33 94 f0 00 	mov    0xf09433(%rip),%rcx        # 1e8bde8 <XPackFile::ms_ElemFileCache@@Base-0x2a783f8>
  f829b5:	48 63 d0             	movslq %eax,%rdx
  f829b8:	48 89 d0             	mov    %rdx,%rax
  f829bb:	48 c1 e0 02          	shl    $0x2,%rax
  f829bf:	48 01 d0             	add    %rdx,%rax
  f829c2:	48 c1 e0 03          	shl    $0x3,%rax
  f829c6:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  f829ca:	48 83 c0 10          	add    $0x10,%rax
  f829ce:	8b 00                	mov    (%rax),%eax
  f829d0:	89 c2                	mov    %eax,%edx
  f829d2:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f829d6:	66 89 50 06          	mov    %dx,0x6(%rax)
  f829da:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f829de:	0f b7 40 04          	movzwl 0x4(%rax),%eax
  f829e2:	98                   	cwtl
  f829e3:	48 8b 0d fe 93 f0 00 	mov    0xf093fe(%rip),%rcx        # 1e8bde8 <XPackFile::ms_ElemFileCache@@Base-0x2a783f8>
  f829ea:	48 63 d0             	movslq %eax,%rdx
  f829ed:	48 89 d0             	mov    %rdx,%rax
  f829f0:	48 c1 e0 02          	shl    $0x2,%rax
  f829f4:	48 01 d0             	add    %rdx,%rax
  f829f7:	48 c1 e0 03          	shl    $0x3,%rax
  f829fb:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  f829ff:	48 83 c0 10          	add    $0x10,%rax
  f82a03:	8b 50 04             	mov    0x4(%rax),%edx
  f82a06:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f82a0a:	89 50 08             	mov    %edx,0x8(%rax)
  f82a0d:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f82a11:	0f b7 40 04          	movzwl 0x4(%rax),%eax
  f82a15:	98                   	cwtl
  f82a16:	48 8b 0d cb 93 f0 00 	mov    0xf093cb(%rip),%rcx        # 1e8bde8 <XPackFile::ms_ElemFileCache@@Base-0x2a783f8>
  f82a1d:	48 63 d0             	movslq %eax,%rdx
  f82a20:	48 89 d0             	mov    %rdx,%rax
  f82a23:	48 c1 e0 02          	shl    $0x2,%rax
  f82a27:	48 01 d0             	add    %rdx,%rax
  f82a2a:	48 c1 e0 03          	shl    $0x3,%rax
  f82a2e:	8b 54 08 0c          	mov    0xc(%rax,%rcx,1),%edx
  f82a32:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f82a36:	89 50 10             	mov    %edx,0x10(%rax)
  f82a39:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f82a3d:	c7 40 0c 00 00 00 00 	movl   $0x0,0xc(%rax)
  f82a44:	c7 45 f8 01 00 00 00 	movl   $0x1,-0x8(%rbp)
  f82a4b:	eb 73                	jmp    f82ac0 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x117c>
  f82a4d:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  f82a50:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f82a54:	89 d6                	mov    %edx,%esi
  f82a56:	48 89 c7             	mov    %rax,%rdi
  f82a59:	e8 32 fe ff ff       	call   f82890 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0xf4c>
  f82a5e:	89 45 fc             	mov    %eax,-0x4(%rbp)
  f82a61:	83 7d fc 00          	cmpl   $0x0,-0x4(%rbp)
  f82a65:	78 59                	js     f82ac0 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x117c>
  f82a67:	c7 45 f8 01 00 00 00 	movl   $0x1,-0x8(%rbp)
  f82a6e:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f82a72:	8b 55 fc             	mov    -0x4(%rbp),%edx
  f82a75:	89 50 08             	mov    %edx,0x8(%rax)
  f82a78:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f82a7c:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  f82a7f:	89 10                	mov    %edx,(%rax)
  f82a81:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f82a85:	8b 40 28             	mov    0x28(%rax),%eax
  f82a88:	89 c2                	mov    %eax,%edx
  f82a8a:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f82a8e:	66 89 50 06          	mov    %dx,0x6(%rax)
  f82a92:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  f82a96:	48 8b 50 30          	mov    0x30(%rax),%rdx
  f82a9a:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f82a9e:	8b 40 08             	mov    0x8(%rax),%eax
  f82aa1:	48 98                	cltq
  f82aa3:	48 c1 e0 04          	shl    $0x4,%rax
  f82aa7:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  f82aab:	8b 50 08             	mov    0x8(%rax),%edx
  f82aae:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f82ab2:	89 50 10             	mov    %edx,0x10(%rax)
  f82ab5:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f82ab9:	c7 40 0c 00 00 00 00 	movl   $0x0,0xc(%rax)
  f82ac0:	48 8b 05 51 9f f0 00 	mov    0xf09f51(%rip),%rax        # 1e8ca18 <XPackFile::ms_ReadCritical@@Base-0x2a77968>
  f82ac7:	48 89 c7             	mov    %rax,%rdi
  f82aca:	e8 89 86 4c ff       	call   44b158 <pthread_mutex_unlock@plt>
  f82acf:	8b 45 f8             	mov    -0x8(%rbp),%eax
  f82ad2:	c9                   	leave
  f82ad3:	c3                   	ret

# global-cache-id-only; nearest-symbol text is not a method name

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f82be2 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x129e>:
  f82be2:	55                   	push   %rbp
  f82be3:	48 89 e5             	mov    %rsp,%rbp
  f82be6:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  f82bea:	89 75 e4             	mov    %esi,-0x1c(%rbp)
  f82bed:	89 55 e0             	mov    %edx,-0x20(%rbp)
  f82bf0:	83 7d e0 00          	cmpl   $0x0,-0x20(%rbp)
  f82bf4:	78 64                	js     f82c5a <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x1316>
  f82bf6:	48 8b 05 f3 84 f0 00 	mov    0xf084f3(%rip),%rax        # 1e8b0f0 <XPackFile::ms_nNumElemFileCache@@Base-0x2a79280>
  f82bfd:	8b 00                	mov    (%rax),%eax
  f82bff:	39 45 e0             	cmp    %eax,-0x20(%rbp)
  f82c02:	7d 56                	jge    f82c5a <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x1316>
  f82c04:	8b 45 e0             	mov    -0x20(%rbp),%eax
  f82c07:	48 8b 0d da 91 f0 00 	mov    0xf091da(%rip),%rcx        # 1e8bde8 <XPackFile::ms_ElemFileCache@@Base-0x2a783f8>
  f82c0e:	48 63 d0             	movslq %eax,%rdx
  f82c11:	48 89 d0             	mov    %rdx,%rax
  f82c14:	48 c1 e0 02          	shl    $0x2,%rax
  f82c18:	48 01 d0             	add    %rdx,%rax
  f82c1b:	48 c1 e0 03          	shl    $0x3,%rax
  f82c1f:	8b 44 08 08          	mov    0x8(%rax,%rcx,1),%eax
  f82c23:	3b 45 e4             	cmp    -0x1c(%rbp),%eax
  f82c26:	75 32                	jne    f82c5a <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x1316>
  f82c28:	8b 45 e0             	mov    -0x20(%rbp),%eax
  f82c2b:	48 8b 0d b6 91 f0 00 	mov    0xf091b6(%rip),%rcx        # 1e8bde8 <XPackFile::ms_ElemFileCache@@Base-0x2a783f8>
  f82c32:	48 63 d0             	movslq %eax,%rdx
  f82c35:	48 89 d0             	mov    %rdx,%rax
  f82c38:	48 c1 e0 02          	shl    $0x2,%rax
  f82c3c:	48 01 d0             	add    %rdx,%rax
  f82c3f:	48 c1 e0 03          	shl    $0x3,%rax
  f82c43:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  f82c47:	48 83 c0 10          	add    $0x10,%rax
  f82c4b:	c7 40 08 ff ff ff ff 	movl   $0xffffffff,0x8(%rax)
  f82c52:	8b 45 e0             	mov    -0x20(%rbp),%eax
  f82c55:	e9 80 00 00 00       	jmp    f82cda <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x1396>
  f82c5a:	c7 45 e0 ff ff ff ff 	movl   $0xffffffff,-0x20(%rbp)
  f82c61:	c7 45 fc 00 00 00 00 	movl   $0x0,-0x4(%rbp)
  f82c68:	eb 5a                	jmp    f82cc4 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x1380>
  f82c6a:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f82c6d:	48 8b 0d 74 91 f0 00 	mov    0xf09174(%rip),%rcx        # 1e8bde8 <XPackFile::ms_ElemFileCache@@Base-0x2a783f8>
  f82c74:	48 63 d0             	movslq %eax,%rdx
  f82c77:	48 89 d0             	mov    %rdx,%rax
  f82c7a:	48 c1 e0 02          	shl    $0x2,%rax
  f82c7e:	48 01 d0             	add    %rdx,%rax
  f82c81:	48 c1 e0 03          	shl    $0x3,%rax
  f82c85:	8b 44 08 08          	mov    0x8(%rax,%rcx,1),%eax
  f82c89:	3b 45 e4             	cmp    -0x1c(%rbp),%eax
  f82c8c:	75 32                	jne    f82cc0 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x137c>
  f82c8e:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f82c91:	48 8b 0d 50 91 f0 00 	mov    0xf09150(%rip),%rcx        # 1e8bde8 <XPackFile::ms_ElemFileCache@@Base-0x2a783f8>
  f82c98:	48 63 d0             	movslq %eax,%rdx
  f82c9b:	48 89 d0             	mov    %rdx,%rax
  f82c9e:	48 c1 e0 02          	shl    $0x2,%rax
  f82ca2:	48 01 d0             	add    %rdx,%rax
  f82ca5:	48 c1 e0 03          	shl    $0x3,%rax
  f82ca9:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  f82cad:	48 83 c0 10          	add    $0x10,%rax
  f82cb1:	c7 40 08 ff ff ff ff 	movl   $0xffffffff,0x8(%rax)
  f82cb8:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f82cbb:	89 45 e0             	mov    %eax,-0x20(%rbp)
  f82cbe:	eb 17                	jmp    f82cd7 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x1393>
  f82cc0:	83 45 fc 01          	addl   $0x1,-0x4(%rbp)
  f82cc4:	48 8b 05 25 84 f0 00 	mov    0xf08425(%rip),%rax        # 1e8b0f0 <XPackFile::ms_nNumElemFileCache@@Base-0x2a79280>
  f82ccb:	8b 00                	mov    (%rax),%eax
  f82ccd:	39 45 fc             	cmp    %eax,-0x4(%rbp)
  f82cd0:	0f 9c c0             	setl   %al
  f82cd3:	84 c0                	test   %al,%al
  f82cd5:	75 93                	jne    f82c6a <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x1326>
  f82cd7:	8b 45 e0             	mov    -0x20(%rbp),%eax
  f82cda:	c9                   	leave
  f82cdb:	c3                   	ret

# file-backed-kapk-check; nearest symbol is not a method name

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

# memory-backed-kapk-check; nearest symbol is not a method name

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f81db4 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x470>:
  f81db4:	55                   	push   %rbp
  f81db5:	48 89 e5             	mov    %rsp,%rbp
  f81db8:	48 83 ec 50          	sub    $0x50,%rsp
  f81dbc:	48 89 7d c8          	mov    %rdi,-0x38(%rbp)
  f81dc0:	48 89 75 c0          	mov    %rsi,-0x40(%rbp)
  f81dc4:	89 55 bc             	mov    %edx,-0x44(%rbp)
  f81dc7:	48 8b 05 ea a5 f0 00 	mov    0xf0a5ea(%rip),%rax        # 1e8c3b8 <XPackFile::ms_HasInitialize@@Base-0x2a77fbc>
  f81dce:	8b 00                	mov    (%rax),%eax
  f81dd0:	85 c0                	test   %eax,%eax
  f81dd2:	75 0a                	jne    f81dde <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x49a>
  f81dd4:	b8 00 00 00 00       	mov    $0x0,%eax
  f81dd9:	e9 08 02 00 00       	jmp    f81fe6 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x6a2>
  f81dde:	c6 45 f7 00          	movb   $0x0,-0x9(%rbp)
  f81de2:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81de6:	48 89 c7             	mov    %rax,%rdi
  f81de9:	e8 fa 01 00 00       	call   f81fe8 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x6a4>
  f81dee:	48 8b 05 23 ac f0 00 	mov    0xf0ac23(%rip),%rax        # 1e8ca18 <XPackFile::ms_ReadCritical@@Base-0x2a77968>
  f81df5:	48 89 c7             	mov    %rax,%rdi
  f81df8:	e8 fb 93 4c ff       	call   44b1f8 <pthread_mutex_lock@plt>
  f81dfd:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81e01:	8b 55 bc             	mov    -0x44(%rbp),%edx
  f81e04:	89 50 28             	mov    %edx,0x28(%rax)
  f81e07:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81e0b:	48 c7 40 38 00 00 00 	movq   $0x0,0x38(%rax)
  f81e12:	00 
  f81e13:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81e17:	48 8b 4d c0          	mov    -0x40(%rbp),%rcx
  f81e1b:	ba 00 00 00 00       	mov    $0x0,%edx
  f81e20:	48 89 ce             	mov    %rcx,%rsi
  f81e23:	48 89 c7             	mov    %rax,%rdi
  f81e26:	e8 a3 f1 ff ff       	call   f80fce <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x19d4>
  f81e2b:	85 c0                	test   %eax,%eax
  f81e2d:	0f 95 c0             	setne  %al
  f81e30:	84 c0                	test   %al,%al
  f81e32:	0f 84 5a 01 00 00    	je     f81f92 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x64e>
  f81e38:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81e3c:	48 89 c7             	mov    %rax,%rdi
  f81e3f:	e8 b0 f6 ff ff       	call   f814f4 <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1efa>
  f81e44:	48 8b 55 c8          	mov    -0x38(%rbp),%rdx
  f81e48:	89 42 20             	mov    %eax,0x20(%rdx)
  f81e4b:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81e4f:	8b 40 20             	mov    0x20(%rax),%eax
  f81e52:	83 f8 20             	cmp    $0x20,%eax
  f81e55:	0f 86 24 01 00 00    	jbe    f81f7f <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x63b>
  f81e5b:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81e5f:	48 8b 40 38          	mov    0x38(%rax),%rax
  f81e63:	48 85 c0             	test   %rax,%rax
  f81e66:	74 1d                	je     f81e85 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x541>
  f81e68:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81e6c:	48 8b 40 38          	mov    0x38(%rax),%rax
  f81e70:	48 85 c0             	test   %rax,%rax
  f81e73:	74 10                	je     f81e85 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x541>
  f81e75:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81e79:	48 8b 40 38          	mov    0x38(%rax),%rax
  f81e7d:	48 89 c7             	mov    %rax,%rdi
  f81e80:	e8 3b 25 3d 00       	call   13543c0 <operator delete[](void*)@@Base>
  f81e85:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81e89:	8b 40 20             	mov    0x20(%rax),%eax
  f81e8c:	89 c0                	mov    %eax,%eax
  f81e8e:	48 89 c7             	mov    %rax,%rdi
  f81e91:	e8 6a 31 3d 00       	call   1355000 <operator new[](unsigned long)@@Base>
  f81e96:	48 89 c2             	mov    %rax,%rdx
  f81e99:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81e9d:	48 89 50 38          	mov    %rdx,0x38(%rax)
  f81ea1:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81ea5:	8b 50 20             	mov    0x20(%rax),%edx
  f81ea8:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81eac:	48 8b 48 38          	mov    0x38(%rax),%rcx
  f81eb0:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81eb4:	48 89 ce             	mov    %rcx,%rsi
  f81eb7:	48 89 c7             	mov    %rax,%rdi
  f81eba:	e8 dd f3 ff ff       	call   f8129c <CryptoPP::CannotFlush::~CannotFlush()@@Base+0x1ca2>
  f81ebf:	89 45 f8             	mov    %eax,-0x8(%rbp)
  f81ec2:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81ec6:	48 8b 48 38          	mov    0x38(%rax),%rcx
  f81eca:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  f81ece:	ba 20 00 00 00       	mov    $0x20,%edx
  f81ed3:	48 89 ce             	mov    %rcx,%rsi
  f81ed6:	48 89 c7             	mov    %rax,%rdi
  f81ed9:	e8 ea a0 4c ff       	call   44bfc8 <memcpy@plt>
  f81ede:	48 8d 45 d0          	lea    -0x30(%rbp),%rax
  f81ee2:	8b 00                	mov    (%rax),%eax
  f81ee4:	3d 4b 41 50 4b       	cmp    $0x4b50414b,%eax
  f81ee9:	0f 85 93 00 00 00    	jne    f81f82 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x63e>
  f81eef:	8b 45 d4             	mov    -0x2c(%rbp),%eax
  f81ef2:	85 c0                	test   %eax,%eax
  f81ef4:	0f 84 8b 00 00 00    	je     f81f85 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x641>
  f81efa:	8b 45 d8             	mov    -0x28(%rbp),%eax
  f81efd:	83 f8 1f             	cmp    $0x1f,%eax
  f81f00:	0f 86 82 00 00 00    	jbe    f81f88 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x644>
  f81f06:	8b 55 d8             	mov    -0x28(%rbp),%edx
  f81f09:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81f0d:	8b 40 20             	mov    0x20(%rax),%eax
  f81f10:	39 c2                	cmp    %eax,%edx
  f81f12:	73 77                	jae    f81f8b <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x647>
  f81f14:	8b 45 dc             	mov    -0x24(%rbp),%eax
  f81f17:	83 f8 1f             	cmp    $0x1f,%eax
  f81f1a:	76 72                	jbe    f81f8e <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x64a>
  f81f1c:	8b 55 dc             	mov    -0x24(%rbp),%edx
  f81f1f:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81f23:	8b 40 20             	mov    0x20(%rax),%eax
  f81f26:	39 c2                	cmp    %eax,%edx
  f81f28:	73 67                	jae    f81f91 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x64d>
  f81f2a:	8b 45 d4             	mov    -0x2c(%rbp),%eax
  f81f2d:	c1 e0 04             	shl    $0x4,%eax
  f81f30:	89 45 fc             	mov    %eax,-0x4(%rbp)
  f81f33:	8b 45 fc             	mov    -0x4(%rbp),%eax
  f81f36:	48 89 c7             	mov    %rax,%rdi
  f81f39:	e8 c2 2b 3d 00       	call   1354b00 <__libc_malloc@@Base>
  f81f3e:	48 89 c2             	mov    %rax,%rdx
  f81f41:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81f45:	48 89 50 30          	mov    %rdx,0x30(%rax)
  f81f49:	8b 55 fc             	mov    -0x4(%rbp),%edx
  f81f4c:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81f50:	48 8b 48 38          	mov    0x38(%rax),%rcx
  f81f54:	8b 45 d8             	mov    -0x28(%rbp),%eax
  f81f57:	89 c0                	mov    %eax,%eax
  f81f59:	48 01 c1             	add    %rax,%rcx
  f81f5c:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81f60:	48 8b 40 30          	mov    0x30(%rax),%rax
  f81f64:	48 89 ce             	mov    %rcx,%rsi
  f81f67:	48 89 c7             	mov    %rax,%rdi
  f81f6a:	e8 59 a0 4c ff       	call   44bfc8 <memcpy@plt>
  f81f6f:	8b 55 d4             	mov    -0x2c(%rbp),%edx
  f81f72:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81f76:	89 50 24             	mov    %edx,0x24(%rax)
  f81f79:	c6 45 f7 01          	movb   $0x1,-0x9(%rbp)
  f81f7d:	eb 13                	jmp    f81f92 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x64e>
  f81f7f:	90                   	nop
  f81f80:	eb 10                	jmp    f81f92 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x64e>
  f81f82:	90                   	nop
  f81f83:	eb 0d                	jmp    f81f92 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x64e>
  f81f85:	90                   	nop
  f81f86:	eb 0a                	jmp    f81f92 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x64e>
  f81f88:	90                   	nop
  f81f89:	eb 07                	jmp    f81f92 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x64e>
  f81f8b:	90                   	nop
  f81f8c:	eb 04                	jmp    f81f92 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x64e>
  f81f8e:	90                   	nop
  f81f8f:	eb 01                	jmp    f81f92 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x64e>
  f81f91:	90                   	nop
  f81f92:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81f96:	48 8b 40 38          	mov    0x38(%rax),%rax
  f81f9a:	48 85 c0             	test   %rax,%rax
  f81f9d:	74 1d                	je     f81fbc <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x678>
  f81f9f:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81fa3:	48 8b 40 38          	mov    0x38(%rax),%rax
  f81fa7:	48 85 c0             	test   %rax,%rax
  f81faa:	74 10                	je     f81fbc <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x678>
  f81fac:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81fb0:	48 8b 40 38          	mov    0x38(%rax),%rax
  f81fb4:	48 89 c7             	mov    %rax,%rdi
  f81fb7:	e8 04 24 3d 00       	call   13543c0 <operator delete[](void*)@@Base>
  f81fbc:	48 8b 05 55 aa f0 00 	mov    0xf0aa55(%rip),%rax        # 1e8ca18 <XPackFile::ms_ReadCritical@@Base-0x2a77968>
  f81fc3:	48 89 c7             	mov    %rax,%rdi
  f81fc6:	e8 8d 91 4c ff       	call   44b158 <pthread_mutex_unlock@plt>
  f81fcb:	0f b6 45 f7          	movzbl -0x9(%rbp),%eax
  f81fcf:	83 f0 01             	xor    $0x1,%eax
  f81fd2:	84 c0                	test   %al,%al
  f81fd4:	74 0c                	je     f81fe2 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x69e>
  f81fd6:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  f81fda:	48 89 c7             	mov    %rax,%rdi
  f81fdd:	e8 06 00 00 00       	call   f81fe8 <KRecycleBin<KAloneFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()@@Base+0x6a4>
  f81fe2:	0f b6 45 f7          	movzbl -0x9(%rbp),%eax
  f81fe6:	c9                   	leave
  f81fe7:	c3                   	ret
