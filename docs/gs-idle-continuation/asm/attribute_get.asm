
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004d483a:
  4d483a:	55                   	push   %rbp
  4d483b:	48 89 e5             	mov    %rsp,%rbp
  4d483e:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  4d4842:	89 75 f4             	mov    %esi,-0xc(%rbp)
  4d4845:	8b 55 f4             	mov    -0xc(%rbp),%edx
  4d4848:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  4d484c:	48 63 d2             	movslq %edx,%rdx
  4d484f:	8b 04 90             	mov    (%rax,%rdx,4),%eax
  4d4852:	c9                   	leave
  4d4853:	c3                   	ret
