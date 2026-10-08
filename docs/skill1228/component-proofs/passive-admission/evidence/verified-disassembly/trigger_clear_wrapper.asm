
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000004e0456 <KNpcTemplate::~KNpcTemplate()@@Base+0x7cac>:
  4e0456:	55                   	push   %rbp
  4e0457:	48 89 e5             	mov    %rsp,%rbp
  4e045a:	53                   	push   %rbx
  4e045b:	48 83 ec 28          	sub    $0x28,%rsp
  4e045f:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  4e0463:	48 89 75 e0          	mov    %rsi,-0x20(%rbp)
  4e0467:	48 89 55 d8          	mov    %rdx,-0x28(%rbp)
  4e046b:	89 4d d4             	mov    %ecx,-0x2c(%rbp)
  4e046e:	44 89 45 d0          	mov    %r8d,-0x30(%rbp)
  4e0472:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  4e0476:	48 8d 98 d8 52 00 00 	lea    0x52d8(%rax),%rbx
  4e047d:	8b 75 d0             	mov    -0x30(%rbp),%esi
  4e0480:	8b 4d d4             	mov    -0x2c(%rbp),%ecx
  4e0483:	48 8b 55 d8          	mov    -0x28(%rbp),%rdx
  4e0487:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  4e048b:	41 89 f1             	mov    %esi,%r9d
  4e048e:	41 89 c8             	mov    %ecx,%r8d
  4e0491:	b9 00 00 00 00       	mov    $0x0,%ecx
  4e0496:	48 89 c6             	mov    %rax,%rsi
  4e0499:	48 89 df             	mov    %rbx,%rdi
  4e049c:	e8 fd 90 38 00       	call   86959e <CTongProcess::c2sTotemBtnClicked(int, unsigned char*, int)@@Base+0x30364>
  4e04a1:	48 83 c4 28          	add    $0x28,%rsp
  4e04a5:	5b                   	pop    %rbx
  4e04a6:	c9                   	leave
  4e04a7:	c3                   	ret
