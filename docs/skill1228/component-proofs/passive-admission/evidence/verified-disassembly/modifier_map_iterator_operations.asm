
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000004f4fc8 <std::map<int, int, std::less<int>, std::allocator<std::pair<int const, int> > >::~map()@@Base+0x1c22>:
  4f4fc8:	55                   	push   %rbp
  4f4fc9:	48 89 e5             	mov    %rsp,%rbp
  4f4fcc:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  4f4fd0:	48 89 75 f0          	mov    %rsi,-0x10(%rbp)
  4f4fd4:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  4f4fd8:	48 8b 10             	mov    (%rax),%rdx
  4f4fdb:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  4f4fdf:	48 8b 00             	mov    (%rax),%rax
  4f4fe2:	48 39 c2             	cmp    %rax,%rdx
  4f4fe5:	0f 94 c0             	sete   %al
  4f4fe8:	c9                   	leave
  4f4fe9:	c3                   	ret
  4f4fea:	55                   	push   %rbp
  4f4feb:	48 89 e5             	mov    %rsp,%rbp
  4f4fee:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  4f4ff2:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  4f4ff6:	48 8b 00             	mov    (%rax),%rax
  4f4ff9:	48 83 c0 20          	add    $0x20,%rax
  4f4ffd:	c9                   	leave
  4f4ffe:	c3                   	ret
  4f4fff:	90                   	nop
  4f5000:	55                   	push   %rbp
  4f5001:	48                   	rex.W
