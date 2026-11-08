
missile-region-audit-20261108/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000e09b42 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x1ff4c>:
  e09b42:	55                   	push   %rbp
  e09b43:	48 89 e5             	mov    %rsp,%rbp
  e09b46:	41 54                	push   %r12
  e09b48:	53                   	push   %rbx
  e09b49:	48 83 ec 30          	sub    $0x30,%rsp
  e09b4d:	48 89 7d d8          	mov    %rdi,-0x28(%rbp)
  e09b51:	48 89 75 d0          	mov    %rsi,-0x30(%rbp)
  e09b55:	48 89 55 c8          	mov    %rdx,-0x38(%rbp)
  e09b59:	c7 45 ec 00 00 00 00 	movl   $0x0,-0x14(%rbp)
  e09b60:	48 83 7d d0 00       	cmpq   $0x0,-0x30(%rbp)
  e09b65:	74 1e                	je     e09b85 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x1ff8f>
  e09b67:	48 83 7d c8 00       	cmpq   $0x0,-0x38(%rbp)
  e09b6c:	74 17                	je     e09b85 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x1ff8f>
  e09b6e:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e09b72:	48 89 c7             	mov    %rax,%rdi
  e09b75:	e8 74 03 6b ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  e09b7a:	85 c0                	test   %eax,%eax
  e09b7c:	74 07                	je     e09b85 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x1ff8f>
  e09b7e:	b8 01 00 00 00       	mov    $0x1,%eax
  e09b83:	eb 05                	jmp    e09b8a <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x1ff94>
  e09b85:	b8 00 00 00 00       	mov    $0x0,%eax
  e09b8a:	84 c0                	test   %al,%al
  e09b8c:	74 39                	je     e09bc7 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x1ffd1>
  e09b8e:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  e09b92:	48 89 c7             	mov    %rax,%rdi
  e09b95:	e8 42 03 6b ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  e09b9a:	41 89 c4             	mov    %eax,%r12d
  e09b9d:	48 8b 5d c8          	mov    -0x38(%rbp),%rbx
  e09ba1:	e8 b4 3a f6 ff       	call   d6d65a <_ZN12KEventCenterD1Ev@@Base+0xf2>
  e09ba6:	45 89 e0             	mov    %r12d,%r8d
  e09ba9:	48 8d 0d 10 ed 72 00 	lea    0x72ed10(%rip),%rcx        # 15388c0 <__lzo_copyright@@Base+0xdd7d>
  e09bb0:	48 8d 15 18 ed 72 00 	lea    0x72ed18(%rip),%rdx        # 15388cf <__lzo_copyright@@Base+0xdd8c>
  e09bb7:	48 89 de             	mov    %rbx,%rsi
  e09bba:	48 89 c7             	mov    %rax,%rdi
  e09bbd:	b8 00 00 00 00       	mov    $0x0,%eax
  e09bc2:	e8 ad 3b f6 ff       	call   d6d774 <_ZN12KEventCenterD1Ev@@Base+0x20c>
  e09bc7:	8b 45 ec             	mov    -0x14(%rbp),%eax
  e09bca:	48 83 c4 30          	add    $0x30,%rsp
  e09bce:	5b                   	pop    %rbx
  e09bcf:	41 5c                	pop    %r12
  e09bd1:	c9                   	leave
  e09bd2:	c3                   	ret
