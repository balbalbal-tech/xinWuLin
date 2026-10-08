
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

000000000070f2d4 <KBuySell::~KBuySell()@@Base+0x12f8a>:
  70f2d4:	55                   	push   %rbp
  70f2d5:	48 89 e5             	mov    %rsp,%rbp
  70f2d8:	48 83 ec 20          	sub    $0x20,%rsp
  70f2dc:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  70f2e0:	48 89 75 e0          	mov    %rsi,-0x20(%rbp)
  70f2e4:	48 83 7d e0 00       	cmpq   $0x0,-0x20(%rbp)
  70f2e9:	0f 84 ae 00 00 00    	je     70f39d <KBuySell::~KBuySell()@@Base+0x13053>
  70f2ef:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  70f2f3:	0f b6 00             	movzbl (%rax),%eax
  70f2f6:	84 c0                	test   %al,%al
  70f2f8:	0f 84 9f 00 00 00    	je     70f39d <KBuySell::~KBuySell()@@Base+0x13053>
  70f2fe:	c7 45 f8 00 00 00 00 	movl   $0x0,-0x8(%rbp)
  70f305:	eb 36                	jmp    70f33d <KBuySell::~KBuySell()@@Base+0x12ff3>
  70f307:	8b 45 f8             	mov    -0x8(%rbp),%eax
  70f30a:	48 98                	cltq
  70f30c:	48 89 c2             	mov    %rax,%rdx
  70f30f:	48 c1 e2 06          	shl    $0x6,%rdx
  70f313:	48 8d 05 e6 bd cc 00 	lea    0xccbde6(%rip),%rax        # 13db100 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x194a0>
  70f31a:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  70f31e:	48 89 c2             	mov    %rax,%rdx
  70f321:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  70f325:	48 89 d6             	mov    %rdx,%rsi
  70f328:	48 89 c7             	mov    %rax,%rdi
  70f32b:	e8 e8 c8 d3 ff       	call   44bc18 <strcmp@plt>
  70f330:	85 c0                	test   %eax,%eax
  70f332:	75 05                	jne    70f339 <KBuySell::~KBuySell()@@Base+0x12fef>
  70f334:	8b 45 f8             	mov    -0x8(%rbp),%eax
  70f337:	eb 69                	jmp    70f3a2 <KBuySell::~KBuySell()@@Base+0x13058>
  70f339:	83 45 f8 01          	addl   $0x1,-0x8(%rbp)
  70f33d:	81 7d f8 41 02 00 00 	cmpl   $0x241,-0x8(%rbp)
  70f344:	0f 9e c0             	setle  %al
  70f347:	84 c0                	test   %al,%al
  70f349:	75 bc                	jne    70f307 <KBuySell::~KBuySell()@@Base+0x12fbd>
  70f34b:	c7 45 fc 42 02 00 00 	movl   $0x242,-0x4(%rbp)
  70f352:	eb 3b                	jmp    70f38f <KBuySell::~KBuySell()@@Base+0x13045>
  70f354:	8b 45 fc             	mov    -0x4(%rbp),%eax
  70f357:	2d 42 02 00 00       	sub    $0x242,%eax
  70f35c:	48 98                	cltq
  70f35e:	48 89 c2             	mov    %rax,%rdx
  70f361:	48 c1 e2 06          	shl    $0x6,%rdx
  70f365:	48 8d 05 14 4e cd 00 	lea    0xcd4e14(%rip),%rax        # 13e4180 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x22520>
  70f36c:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  70f370:	48 89 c2             	mov    %rax,%rdx
  70f373:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  70f377:	48 89 d6             	mov    %rdx,%rsi
  70f37a:	48 89 c7             	mov    %rax,%rdi
  70f37d:	e8 96 c8 d3 ff       	call   44bc18 <strcmp@plt>
  70f382:	85 c0                	test   %eax,%eax
  70f384:	75 05                	jne    70f38b <KBuySell::~KBuySell()@@Base+0x13041>
  70f386:	8b 45 fc             	mov    -0x4(%rbp),%eax
  70f389:	eb 17                	jmp    70f3a2 <KBuySell::~KBuySell()@@Base+0x13058>
  70f38b:	83 45 fc 01          	addl   $0x1,-0x4(%rbp)
  70f38f:	81 7d fc 81 02 00 00 	cmpl   $0x281,-0x4(%rbp)
  70f396:	0f 9e c0             	setle  %al
  70f399:	84 c0                	test   %al,%al
  70f39b:	75 b7                	jne    70f354 <KBuySell::~KBuySell()@@Base+0x1300a>
  70f39d:	b8 00 00 00 00       	mov    $0x0,%eax
  70f3a2:	c9                   	leave
  70f3a3:	c3                   	ret
