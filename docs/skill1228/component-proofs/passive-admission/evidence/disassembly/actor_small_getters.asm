
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000004b9eca <Decrypt@@Base+0xc6fb>:
  4b9eca:	55                   	push   %rbp
  4b9ecb:	48 89 e5             	mov    %rsp,%rbp
  4b9ece:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  4b9ed2:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  4b9ed6:	8b 40 08             	mov    0x8(%rax),%eax
  4b9ed9:	c9                   	leave
  4b9eda:	c3                   	ret
  4b9edb:	90                   	nop
  4b9edc:	55                   	push   %rbp
  4b9edd:	48 89 e5             	mov    %rsp,%rbp
  4b9ee0:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  4b9ee4:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  4b9ee8:	8b 40 0c             	mov    0xc(%rax),%eax
  4b9eeb:	c9                   	leave
  4b9eec:	c3                   	ret
  4b9eed:	90                   	nop
  4b9eee:	55                   	push   %rbp
  4b9eef:	48 89 e5             	mov    %rsp,%rbp
  4b9ef2:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  4b9ef6:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  4b9efa:	8b 80 38 01 00 00    	mov    0x138(%rax),%eax
  4b9f00:	25 00 02 00 00       	and    $0x200,%eax
  4b9f05:	c9                   	leave
  4b9f06:	c3                   	ret
  4b9f07:	90                   	nop
  4b9f08:	55                   	push   %rbp
  4b9f09:	48 89 e5             	mov    %rsp,%rbp
  4b9f0c:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  4b9f10:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  4b9f14:	8b 80 3c 01 00 00    	mov    0x13c(%rax),%eax
  4b9f1a:	c9                   	leave
  4b9f1b:	c3                   	ret
  4b9f1c:	55                   	push   %rbp
  4b9f1d:	48 89 e5             	mov    %rsp,%rbp
  4b9f20:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  4b9f24:	89 75 f4             	mov    %esi,-0xc(%rbp)
  4b9f27:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  4b9f2b:	8b                   	.byte 0x8b
  4b9f2c:	90                   	nop
  4b9f2d:	24 06                	and    $0x6,%al
	...
