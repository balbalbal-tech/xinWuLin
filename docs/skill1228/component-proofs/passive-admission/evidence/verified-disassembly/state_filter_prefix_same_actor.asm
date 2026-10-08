
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000710f22 <KBuySell::~KBuySell()@@Base+0x14bd8>:
  710f22:	55                   	push   %rbp
  710f23:	48 89 e5             	mov    %rsp,%rbp
  710f26:	41 55                	push   %r13
  710f28:	41 54                	push   %r12
  710f2a:	53                   	push   %rbx
  710f2b:	48 81 ec 58 01 00 00 	sub    $0x158,%rsp
  710f32:	48 89 bd 18 ff ff ff 	mov    %rdi,-0xe8(%rbp)
  710f39:	89 b5 14 ff ff ff    	mov    %esi,-0xec(%rbp)
  710f3f:	48 89 95 08 ff ff ff 	mov    %rdx,-0xf8(%rbp)
  710f46:	48 89 8d 00 ff ff ff 	mov    %rcx,-0x100(%rbp)
  710f4d:	4c 89 85 f8 fe ff ff 	mov    %r8,-0x108(%rbp)
  710f54:	4c 89 8d f0 fe ff ff 	mov    %r9,-0x110(%rbp)
  710f5b:	8b 45 18             	mov    0x18(%rbp),%eax
  710f5e:	88 85 ec fe ff ff    	mov    %al,-0x114(%rbp)
  710f64:	48 83 bd 08 ff ff ff 	cmpq   $0x0,-0xf8(%rbp)
  710f6b:	00 
  710f6c:	74 14                	je     710f82 <KBuySell::~KBuySell()@@Base+0x14c38>
  710f6e:	48 83 bd 00 ff ff ff 	cmpq   $0x0,-0x100(%rbp)
  710f75:	00 
  710f76:	74 0a                	je     710f82 <KBuySell::~KBuySell()@@Base+0x14c38>
  710f78:	48 83 bd f8 fe ff ff 	cmpq   $0x0,-0x108(%rbp)
  710f7f:	00 
  710f80:	75 0a                	jne    710f8c <KBuySell::~KBuySell()@@Base+0x14c42>
  710f82:	b8 00 00 00 00       	mov    $0x0,%eax
  710f87:	e9 65 1e 00 00       	jmp    712df1 <KBuySell::~KBuySell()@@Base+0x16aa7>
  710f8c:	8b 85 14 ff ff ff    	mov    -0xec(%rbp),%eax
  710f92:	3d 41 02 00 00       	cmp    $0x241,%eax
  710f97:	7e 1a                	jle    710fb3 <KBuySell::~KBuySell()@@Base+0x14c69>
  710f99:	8b 85 14 ff ff ff    	mov    -0xec(%rbp),%eax
  710f9f:	3d 81 02 00 00       	cmp    $0x281,%eax
  710fa4:	7f 0d                	jg     710fb3 <KBuySell::~KBuySell()@@Base+0x14c69>
  710fa6:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  710fad:	c7 00 00 00 00 00    	movl   $0x0,(%rax)
  710fb3:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  710fba:	8b 00                	mov    (%rax),%eax
  710fbc:	89 45 84             	mov    %eax,-0x7c(%rbp)
  710fbf:	48 83 bd f0 fe ff ff 	cmpq   $0x0,-0x110(%rbp)
  710fc6:	00 
  710fc7:	0f 84 18 04 00 00    	je     7113e5 <KBuySell::~KBuySell()@@Base+0x1509b>
  710fcd:	48 8b 85 f0 fe ff ff 	mov    -0x110(%rbp),%rax
  710fd4:	48 3b 85 08 ff ff ff 	cmp    -0xf8(%rbp),%rax
  710fdb:	0f 84 07 04 00 00    	je     7113e8 <KBuySell::~KBuySell()@@Base+0x1509e>
  710fe1:	80 bd ec fe ff ff 00 	cmpb   $0x0,-0x114(%rbp)
  710fe8:	0f 85 fd 03 00 00    	jne    7113eb <KBuySell::~KBuySell()@@Base+0x150a1>
