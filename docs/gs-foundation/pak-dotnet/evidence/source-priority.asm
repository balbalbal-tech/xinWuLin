# startup-zero-priority; original method name unknown; nearest-symbol annotation is not the name

jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000045225e <KMutex::~KMutex()@@Base-0x94ae>:
  45225e:	bf 00 00 00 00       	mov    $0x0,%edi
  452263:	e8 94 36 b0 00       	call   f558fc <KStateChessConfig::~KStateChessConfig()@@Base+0x1a36>

# priority-setter; original method name unknown; nearest-symbol annotation is not the name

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

# file-backend-selection; original method name unknown; nearest-symbol annotation is not the name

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
