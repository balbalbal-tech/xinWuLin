
missile-region-audit-20261108/derived.data:     file format elf64-x86-64


Disassembly of section .text:

000000000056d5ee:
  56d5ee:	55                   	push   %rbp
  56d5ef:	48 89 e5             	mov    %rsp,%rbp
  56d5f2:	48 83 ec 10          	sub    $0x10,%rsp
  56d5f6:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  56d5fa:	89 75 f4             	mov    %esi,-0xc(%rbp)
  56d5fd:	8b 45 f4             	mov    -0xc(%rbp),%eax
  56d600:	85 c0                	test   %eax,%eax
  56d602:	7e 0a                	jle    56d60e
  56d604:	8b 45 f4             	mov    -0xc(%rbp),%eax
  56d607:	3d ff ff 00 00       	cmp    $0xffff,%eax
  56d60c:	7e 07                	jle    56d615
  56d60e:	b8 00 00 00 00       	mov    $0x0,%eax
  56d613:	eb 24                	jmp    56d639
  56d615:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  56d619:	48 8d 90 48 02 00 00 	lea    0x248(%rax),%rdx
  56d620:	48 8d 45 f4          	lea    -0xc(%rbp),%rax
  56d624:	48 89 c6             	mov    %rax,%rsi
  56d627:	48 89 d7             	mov    %rdx,%rdi
  56d62a:	e8 41 61 f8 ff       	call   4f3770
  56d62f:	8b 00                	mov    (%rax),%eax
  56d631:	85 c0                	test   %eax,%eax
  56d633:	0f 9f c0             	setg   %al
  56d636:	0f b6 c0             	movzbl %al,%eax
  56d639:	c9                   	leave
  56d63a:	c3                   	ret
