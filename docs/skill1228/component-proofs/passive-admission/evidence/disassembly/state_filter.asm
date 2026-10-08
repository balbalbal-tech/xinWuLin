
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
  710fee:	8b 85 14 ff ff ff    	mov    -0xec(%rbp),%eax
  710ff4:	83 f8 44             	cmp    $0x44,%eax
  710ff7:	74 6d                	je     711066 <KBuySell::~KBuySell()@@Base+0x14d1c>
  710ff9:	8b 85 14 ff ff ff    	mov    -0xec(%rbp),%eax
  710fff:	83 f8 67             	cmp    $0x67,%eax
  711002:	74 62                	je     711066 <KBuySell::~KBuySell()@@Base+0x14d1c>
  711004:	8b 85 14 ff ff ff    	mov    -0xec(%rbp),%eax
  71100a:	83 f8 66             	cmp    $0x66,%eax
  71100d:	74 57                	je     711066 <KBuySell::~KBuySell()@@Base+0x14d1c>
  71100f:	8b 85 14 ff ff ff    	mov    -0xec(%rbp),%eax
  711015:	83 f8 68             	cmp    $0x68,%eax
  711018:	74 4c                	je     711066 <KBuySell::~KBuySell()@@Base+0x14d1c>
  71101a:	8b 85 14 ff ff ff    	mov    -0xec(%rbp),%eax
  711020:	3d 25 01 00 00       	cmp    $0x125,%eax
  711025:	74 3f                	je     711066 <KBuySell::~KBuySell()@@Base+0x14d1c>
  711027:	8b 85 14 ff ff ff    	mov    -0xec(%rbp),%eax
  71102d:	83 f8 64             	cmp    $0x64,%eax
  711030:	74 34                	je     711066 <KBuySell::~KBuySell()@@Base+0x14d1c>
  711032:	8b 85 14 ff ff ff    	mov    -0xec(%rbp),%eax
  711038:	3d 74 01 00 00       	cmp    $0x174,%eax
  71103d:	74 27                	je     711066 <KBuySell::~KBuySell()@@Base+0x14d1c>
  71103f:	8b 85 14 ff ff ff    	mov    -0xec(%rbp),%eax
  711045:	83 f8 4c             	cmp    $0x4c,%eax
  711048:	74 1c                	je     711066 <KBuySell::~KBuySell()@@Base+0x14d1c>
  71104a:	8b 85 14 ff ff ff    	mov    -0xec(%rbp),%eax
  711050:	83 f8 7e             	cmp    $0x7e,%eax
  711053:	74 11                	je     711066 <KBuySell::~KBuySell()@@Base+0x14d1c>
  711055:	8b 85 14 ff ff ff    	mov    -0xec(%rbp),%eax
  71105b:	3d 1a 01 00 00       	cmp    $0x11a,%eax
  711060:	0f 85 88 03 00 00    	jne    7113ee <KBuySell::~KBuySell()@@Base+0x150a4>
  711066:	48 8b 85 08 ff ff ff 	mov    -0xf8(%rbp),%rax
  71106d:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  711073:	be ea 01 00 00       	mov    $0x1ea,%esi
  711078:	48 89 c7             	mov    %rax,%rdi
  71107b:	e8 ba 37 dc ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  711080:	89 45 88             	mov    %eax,-0x78(%rbp)
  711083:	83 7d 88 00          	cmpl   $0x0,-0x78(%rbp)
  711087:	0f 8e 64 03 00 00    	jle    7113f1 <KBuySell::~KBuySell()@@Base+0x150a7>
  71108d:	48 8b 85 08 ff ff ff 	mov    -0xf8(%rbp),%rax
  711094:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  71109a:	be e9 01 00 00       	mov    $0x1e9,%esi
  71109f:	48 89 c7             	mov    %rax,%rdi
  7110a2:	e8 93 37 dc ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  7110a7:	89 45 8c             	mov    %eax,-0x74(%rbp)
  7110aa:	8b 85 14 ff ff ff    	mov    -0xec(%rbp),%eax
  7110b0:	83 f8 44             	cmp    $0x44,%eax
  7110b3:	75 11                	jne    7110c6 <KBuySell::~KBuySell()@@Base+0x14d7c>
  7110b5:	8b 45 8c             	mov    -0x74(%rbp),%eax
  7110b8:	83 e0 01             	and    $0x1,%eax
  7110bb:	83 f0 01             	xor    $0x1,%eax
  7110be:	84 c0                	test   %al,%al
  7110c0:	0f 85 2e 03 00 00    	jne    7113f4 <KBuySell::~KBuySell()@@Base+0x150aa>
  7110c6:	8b 85 14 ff ff ff    	mov    -0xec(%rbp),%eax
  7110cc:	83 f8 67             	cmp    $0x67,%eax
  7110cf:	75 0e                	jne    7110df <KBuySell::~KBuySell()@@Base+0x14d95>
  7110d1:	8b 45 8c             	mov    -0x74(%rbp),%eax
  7110d4:	83 e0 02             	and    $0x2,%eax
  7110d7:	85 c0                	test   %eax,%eax
  7110d9:	0f 84 18 03 00 00    	je     7113f7 <KBuySell::~KBuySell()@@Base+0x150ad>
  7110df:	8b 85 14 ff ff ff    	mov    -0xec(%rbp),%eax
  7110e5:	83 f8 66             	cmp    $0x66,%eax
  7110e8:	75 0e                	jne    7110f8 <KBuySell::~KBuySell()@@Base+0x14dae>
  7110ea:	8b 45 8c             	mov    -0x74(%rbp),%eax
  7110ed:	83 e0 04             	and    $0x4,%eax
  7110f0:	85 c0                	test   %eax,%eax
  7110f2:	0f 84 02 03 00 00    	je     7113fa <KBuySell::~KBuySell()@@Base+0x150b0>
  7110f8:	8b 85 14 ff ff ff    	mov    -0xec(%rbp),%eax
  7110fe:	83                   	.byte 0x83
  7110ff:	f8                   	clc
