# short-present-file-clears-only-first-field

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006ce038:
  6ce038:	83 f8 33             	cmp    $0x33,%eax
  6ce03b:	0f 96 c0             	setbe  %al
  6ce03e:	84 c0                	test   %al,%al
  6ce040:	74 24                	je     6ce066
  6ce042:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  6ce049:	48 05 70 01 00 00    	add    $0x170,%rax
  6ce04f:	ba 00 08 00 00       	mov    $0x800,%edx
  6ce054:	be 00 00 00 00       	mov    $0x0,%esi
  6ce059:	48 89 c7             	mov    %rax,%rdi
  6ce05c:	e8 07 d2 d7 ff       	call   44b268
  6ce061:	e9 03 02 00 00       	jmp    6ce269

# first-two-section-dispatch

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006ce131:
  6ce131:	8b 55 a0             	mov    -0x60(%rbp),%edx
  6ce134:	03 55 ec             	add    -0x14(%rbp),%edx
  6ce137:	89 d3                	mov    %edx,%ebx
  6ce139:	ba 00 00 00 00       	mov    $0x0,%edx
  6ce13e:	89 de                	mov    %ebx,%esi
  6ce140:	48 89 c7             	mov    %rax,%rdi
  6ce143:	ff d1                	call   *%rcx
  6ce145:	8b 5d a4             	mov    -0x5c(%rbp),%ebx
  6ce148:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6ce14c:	48 89 c7             	mov    %rax,%rdi
  6ce14f:	e8 bc a5 00 00       	call   6d8710
  6ce154:	48 89 c1             	mov    %rax,%rcx
  6ce157:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  6ce15e:	89 da                	mov    %ebx,%edx
  6ce160:	48 89 ce             	mov    %rcx,%rsi
  6ce163:	48 89 c7             	mov    %rax,%rdi
  6ce166:	e8 7d 01 00 00       	call   6ce2e8
  6ce16b:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6ce16f:	48 89 c7             	mov    %rax,%rdi
  6ce172:	e8 87 a5 00 00       	call   6d86fe
  6ce177:	48 8b 10             	mov    (%rax),%rdx
  6ce17a:	48 83 c2 18          	add    $0x18,%rdx
  6ce17e:	48 8b 0a             	mov    (%rdx),%rcx
  6ce181:	8b 55 a8             	mov    -0x58(%rbp),%edx
  6ce184:	03 55 ec             	add    -0x14(%rbp),%edx
  6ce187:	89 d3                	mov    %edx,%ebx
  6ce189:	ba 00 00 00 00       	mov    $0x0,%edx
  6ce18e:	89 de                	mov    %ebx,%esi
  6ce190:	48 89 c7             	mov    %rax,%rdi
  6ce193:	ff d1                	call   *%rcx
  6ce195:	8b 5d ac             	mov    -0x54(%rbp),%ebx
  6ce198:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  6ce19c:	48 89 c7             	mov    %rax,%rdi
  6ce19f:	e8 6c a5 00 00       	call   6d8710
  6ce1a4:	48 89 c1             	mov    %rax,%rcx
  6ce1a7:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  6ce1ae:	89 da                	mov    %ebx,%edx
  6ce1b0:	48 89 ce             	mov    %rcx,%rsi
  6ce1b3:	48 89 c7             	mov    %rax,%rdi
  6ce1b6:	e8 a7 01 00 00       	call   6ce362

# open-failure-calls-both-null-loaders

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006ce277:
  6ce277:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  6ce27e:	ba 00 00 00 00       	mov    $0x0,%edx
  6ce283:	be 00 00 00 00       	mov    $0x0,%esi
  6ce288:	48 89 c7             	mov    %rax,%rdi
  6ce28b:	e8 58 00 00 00       	call   6ce2e8
  6ce290:	48 8b 85 f8 fe ff ff 	mov    -0x108(%rbp),%rax
  6ce297:	ba 00 00 00 00       	mov    $0x0,%edx
  6ce29c:	be 00 00 00 00       	mov    $0x0,%esi
  6ce2a1:	48 89 c7             	mov    %rax,%rdi
  6ce2a4:	e8 b9 00 00 00       	call   6ce362
  6ce2a9:	bb 01 00 00 00       	mov    $0x1,%ebx

# first-field-exact-size-loader

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006ce2e8:
  6ce2e8:	55                   	push   %rbp
  6ce2e9:	48 89 e5             	mov    %rsp,%rbp
  6ce2ec:	53                   	push   %rbx
  6ce2ed:	48 83 ec 28          	sub    $0x28,%rsp
  6ce2f1:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  6ce2f5:	48 89 75 e0          	mov    %rsi,-0x20(%rbp)
  6ce2f9:	89 55 dc             	mov    %edx,-0x24(%rbp)
  6ce2fc:	48 83 7d e0 00       	cmpq   $0x0,-0x20(%rbp)
  6ce301:	74 09                	je     6ce30c
  6ce303:	81 7d dc 00 08 00 00 	cmpl   $0x800,-0x24(%rbp)
  6ce30a:	74 23                	je     6ce32f
  6ce30c:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6ce310:	48 05 70 01 00 00    	add    $0x170,%rax
  6ce316:	ba 00 08 00 00       	mov    $0x800,%edx
  6ce31b:	be 00 00 00 00       	mov    $0x0,%esi
  6ce320:	48 89 c7             	mov    %rax,%rdi
  6ce323:	e8 40 cf d7 ff       	call   44b268
  6ce328:	b8 00 00 00 00       	mov    $0x0,%eax
  6ce32d:	eb 2b                	jmp    6ce35a
  6ce32f:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  6ce333:	48 8b 00             	mov    (%rax),%rax
  6ce336:	48 8b 00             	mov    (%rax),%rax
  6ce339:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  6ce33d:	48 8d 9a 70 01 00 00 	lea    0x170(%rdx),%rbx
  6ce344:	48 8b 4d e0          	mov    -0x20(%rbp),%rcx
  6ce348:	ba 00 08 00 00       	mov    $0x800,%edx
  6ce34d:	48 89 de             	mov    %rbx,%rsi
  6ce350:	48 89 cf             	mov    %rcx,%rdi
  6ce353:	ff d0                	call   *%rax
  6ce355:	b8 01 00 00 00       	mov    $0x1,%eax
  6ce35a:	48 83 c4 28          	add    $0x28,%rsp
  6ce35e:	5b                   	pop    %rbx
  6ce35f:	c9                   	leave
  6ce360:	c3                   	ret

# second-field-run-loader

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006ce362:
  6ce362:	55                   	push   %rbp
  6ce363:	48 89 e5             	mov    %rsp,%rbp
  6ce366:	53                   	push   %rbx
  6ce367:	48 83 ec 58          	sub    $0x58,%rsp
  6ce36b:	48 89 7d b8          	mov    %rdi,-0x48(%rbp)
  6ce36f:	48 89 75 b0          	mov    %rsi,-0x50(%rbp)
  6ce373:	89 55 ac             	mov    %edx,-0x54(%rbp)
  6ce376:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  6ce37a:	48 05 70 09 00 00    	add    $0x970,%rax
  6ce380:	ba 00 08 00 00       	mov    $0x800,%edx
  6ce385:	be 00 00 00 00       	mov    $0x0,%esi
  6ce38a:	48 89 c7             	mov    %rax,%rdi
  6ce38d:	e8 d6 ce d7 ff       	call   44b268
  6ce392:	48 83 7d b0 00       	cmpq   $0x0,-0x50(%rbp)
  6ce397:	74 06                	je     6ce39f
  6ce399:	83 7d ac 0b          	cmpl   $0xb,-0x54(%rbp)
  6ce39d:	77 0a                	ja     6ce3a9
  6ce39f:	b8 00 00 00 00       	mov    $0x0,%eax
  6ce3a4:	e9 fa 00 00 00       	jmp    6ce4a3
  6ce3a9:	48 8b 45 b0          	mov    -0x50(%rbp),%rax
  6ce3ad:	48 8b 00             	mov    (%rax),%rax
  6ce3b0:	48 8b 00             	mov    (%rax),%rax
  6ce3b3:	48 8d 5d d0          	lea    -0x30(%rbp),%rbx
  6ce3b7:	48 8b 4d b0          	mov    -0x50(%rbp),%rcx
  6ce3bb:	ba 0c 00 00 00       	mov    $0xc,%edx
  6ce3c0:	48 89 de             	mov    %rbx,%rsi
  6ce3c3:	48 89 cf             	mov    %rcx,%rdi
  6ce3c6:	ff d0                	call   *%rax
  6ce3c8:	8b 45 d0             	mov    -0x30(%rbp),%eax
  6ce3cb:	89 c0                	mov    %eax,%eax
  6ce3cd:	48 c1 e0 03          	shl    $0x3,%rax
  6ce3d1:	48 8d 50 0c          	lea    0xc(%rax),%rdx
  6ce3d5:	8b 45 ac             	mov    -0x54(%rbp),%eax
  6ce3d8:	48 39 c2             	cmp    %rax,%rdx
  6ce3db:	74 0a                	je     6ce3e7
  6ce3dd:	b8 00 00 00 00       	mov    $0x0,%eax
  6ce3e2:	e9 bc 00 00 00       	jmp    6ce4a3
  6ce3e7:	c7 45 e8 00 00 00 00 	movl   $0x0,-0x18(%rbp)
  6ce3ee:	e9 9a 00 00 00       	jmp    6ce48d
  6ce3f3:	48 8b 45 b0          	mov    -0x50(%rbp),%rax
  6ce3f7:	48 8b 00             	mov    (%rax),%rax
  6ce3fa:	48 8b 00             	mov    (%rax),%rax
  6ce3fd:	48 8d 5d c0          	lea    -0x40(%rbp),%rbx
  6ce401:	48 8b 4d b0          	mov    -0x50(%rbp),%rcx
  6ce405:	ba 08 00 00 00       	mov    $0x8,%edx
  6ce40a:	48 89 de             	mov    %rbx,%rsi
  6ce40d:	48 89 cf             	mov    %rcx,%rdi
  6ce410:	ff d0                	call   *%rax
  6ce412:	0f b6 45 c1          	movzbl -0x3f(%rbp),%eax
  6ce416:	3c 1f                	cmp    $0x1f,%al
  6ce418:	77 6b                	ja     6ce485
  6ce41a:	0f b6 45 c0          	movzbl -0x40(%rbp),%eax
  6ce41e:	0f b6 d0             	movzbl %al,%edx
  6ce421:	0f b6 45 c2          	movzbl -0x3e(%rbp),%eax
  6ce425:	0f b6 c0             	movzbl %al,%eax
  6ce428:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  6ce42b:	83 e8 01             	sub    $0x1,%eax
  6ce42e:	83 f8 0f             	cmp    $0xf,%eax
  6ce431:	7f 55                	jg     6ce488
  6ce433:	c7 45 ec 00 00 00 00 	movl   $0x0,-0x14(%rbp)
  6ce43a:	eb 36                	jmp    6ce472
  6ce43c:	0f b6 45 c0          	movzbl -0x40(%rbp),%eax
  6ce440:	0f b6 c0             	movzbl %al,%eax
  6ce443:	89 c3                	mov    %eax,%ebx
  6ce445:	03 5d ec             	add    -0x14(%rbp),%ebx
  6ce448:	0f b6 45 c1          	movzbl -0x3f(%rbp),%eax
  6ce44c:	0f b6 c8             	movzbl %al,%ecx
  6ce44f:	8b 55 c4             	mov    -0x3c(%rbp),%edx
  6ce452:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  6ce456:	48 63 c9             	movslq %ecx,%rcx
  6ce459:	48 63 db             	movslq %ebx,%rbx
  6ce45c:	48 c1 e3 05          	shl    $0x5,%rbx
  6ce460:	48 8d 0c 0b          	lea    (%rbx,%rcx,1),%rcx
  6ce464:	48 81 c1 5c 02 00 00 	add    $0x25c,%rcx
  6ce46b:	89 14 88             	mov    %edx,(%rax,%rcx,4)
  6ce46e:	83 45 ec 01          	addl   $0x1,-0x14(%rbp)
  6ce472:	0f b6 45 c2          	movzbl -0x3e(%rbp),%eax
  6ce476:	0f b6 c0             	movzbl %al,%eax
  6ce479:	3b 45 ec             	cmp    -0x14(%rbp),%eax
  6ce47c:	0f 9f c0             	setg   %al
  6ce47f:	84 c0                	test   %al,%al
  6ce481:	75 b9                	jne    6ce43c
  6ce483:	eb 04                	jmp    6ce489
  6ce485:	90                   	nop
  6ce486:	eb 01                	jmp    6ce489
  6ce488:	90                   	nop
  6ce489:	83 45 e8 01          	addl   $0x1,-0x18(%rbp)
  6ce48d:	8b 45 d0             	mov    -0x30(%rbp),%eax
  6ce490:	3b 45 e8             	cmp    -0x18(%rbp),%eax
  6ce493:	0f 9f c0             	setg   %al
  6ce496:	84 c0                	test   %al,%al
  6ce498:	0f 85 55 ff ff ff    	jne    6ce3f3
  6ce49e:	b8 01 00 00 00       	mov    $0x1,%eax
  6ce4a3:	48 83 c4 58          	add    $0x58,%rsp
  6ce4a7:	5b                   	pop    %rbx
  6ce4a8:	c9                   	leave
  6ce4a9:	c3                   	ret

# trap-cell-getter

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006cf6ca:
  6cf6ca:	55                   	push   %rbp
  6cf6cb:	48 89 e5             	mov    %rsp,%rbp
  6cf6ce:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  6cf6d2:	89 75 f4             	mov    %esi,-0xc(%rbp)
  6cf6d5:	89 55 f0             	mov    %edx,-0x10(%rbp)
  6cf6d8:	83 7d f4 00          	cmpl   $0x0,-0xc(%rbp)
  6cf6dc:	78 12                	js     6cf6f0
  6cf6de:	83 7d f0 00          	cmpl   $0x0,-0x10(%rbp)
  6cf6e2:	78 0c                	js     6cf6f0
  6cf6e4:	83 7d f4 0f          	cmpl   $0xf,-0xc(%rbp)
  6cf6e8:	7f 06                	jg     6cf6f0
  6cf6ea:	83 7d f0 1f          	cmpl   $0x1f,-0x10(%rbp)
  6cf6ee:	7e 07                	jle    6cf6f7
  6cf6f0:	b8 00 00 00 00       	mov    $0x0,%eax
  6cf6f5:	eb 22                	jmp    6cf719
  6cf6f7:	8b 4d f4             	mov    -0xc(%rbp),%ecx
  6cf6fa:	8b 55 f0             	mov    -0x10(%rbp),%edx
  6cf6fd:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  6cf701:	48 63 d2             	movslq %edx,%rdx
  6cf704:	48 63 c9             	movslq %ecx,%rcx
  6cf707:	48 c1 e1 05          	shl    $0x5,%rcx
  6cf70b:	48 8d 14 11          	lea    (%rcx,%rdx,1),%rdx
  6cf70f:	48 81 c2 5c 02 00 00 	add    $0x25c,%rdx
  6cf716:	8b 04 90             	mov    (%rax,%rdx,4),%eax
  6cf719:	c9                   	leave
  6cf71a:	c3                   	ret

# dynamic-consumer-shape-filter-and-fallback

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006cf71c:
  6cf71c:	55                   	push   %rbp
  6cf71d:	48 89 e5             	mov    %rsp,%rbp
  6cf720:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  6cf724:	89 75 e4             	mov    %esi,-0x1c(%rbp)
  6cf727:	89 55 e0             	mov    %edx,-0x20(%rbp)
  6cf72a:	89 4d dc             	mov    %ecx,-0x24(%rbp)
  6cf72d:	44 89 45 d8          	mov    %r8d,-0x28(%rbp)
  6cf731:	c7 45 fc 00 00 00 00 	movl   $0x0,-0x4(%rbp)
  6cf738:	8b 4d e4             	mov    -0x1c(%rbp),%ecx
  6cf73b:	8b 55 e0             	mov    -0x20(%rbp),%edx
  6cf73e:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6cf742:	48 63 d2             	movslq %edx,%rdx
  6cf745:	48 63 c9             	movslq %ecx,%rcx
  6cf748:	48 c1 e1 05          	shl    $0x5,%rcx
  6cf74c:	48 8d 14 11          	lea    (%rcx,%rdx,1),%rdx
  6cf750:	48 83 c2 5c          	add    $0x5c,%rdx
  6cf754:	8b 04 90             	mov    (%rax,%rdx,4),%eax
  6cf757:	89 45 f8             	mov    %eax,-0x8(%rbp)
  6cf75a:	8b 45 f8             	mov    -0x8(%rbp),%eax
  6cf75d:	83 e0 0f             	and    $0xf,%eax
  6cf760:	89 45 fc             	mov    %eax,-0x4(%rbp)
  6cf763:	8b 45 f8             	mov    -0x8(%rbp),%eax
  6cf766:	c1 f8 04             	sar    $0x4,%eax
  6cf769:	83 e0 0f             	and    $0xf,%eax
  6cf76c:	89 45 f4             	mov    %eax,-0xc(%rbp)
  6cf76f:	8b 45 f4             	mov    -0xc(%rbp),%eax
  6cf772:	83 f8 03             	cmp    $0x3,%eax
  6cf775:	74 2f                	je     6cf7a6
  6cf777:	83 f8 03             	cmp    $0x3,%eax
  6cf77a:	7f 07                	jg     6cf783
  6cf77c:	83 f8 02             	cmp    $0x2,%eax
  6cf77f:	74 0e                	je     6cf78f
  6cf781:	eb 63                	jmp    6cf7e6
  6cf783:	83 f8 04             	cmp    $0x4,%eax
  6cf786:	74 2f                	je     6cf7b7
  6cf788:	83 f8 05             	cmp    $0x5,%eax
  6cf78b:	74 3b                	je     6cf7c8
  6cf78d:	eb 57                	jmp    6cf7e6
  6cf78f:	8b 45 d8             	mov    -0x28(%rbp),%eax
  6cf792:	8b 55 dc             	mov    -0x24(%rbp),%edx
  6cf795:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  6cf798:	83 f8 20             	cmp    $0x20,%eax
  6cf79b:	7e 42                	jle    6cf7df
  6cf79d:	c7 45 fc 00 00 00 00 	movl   $0x0,-0x4(%rbp)
  6cf7a4:	eb 40                	jmp    6cf7e6
  6cf7a6:	8b 45 dc             	mov    -0x24(%rbp),%eax
  6cf7a9:	3b 45 d8             	cmp    -0x28(%rbp),%eax
  6cf7ac:	7d 34                	jge    6cf7e2
  6cf7ae:	c7 45 fc 00 00 00 00 	movl   $0x0,-0x4(%rbp)
  6cf7b5:	eb 2f                	jmp    6cf7e6
  6cf7b7:	8b 45 dc             	mov    -0x24(%rbp),%eax
  6cf7ba:	3b 45 d8             	cmp    -0x28(%rbp),%eax
  6cf7bd:	7e 26                	jle    6cf7e5
  6cf7bf:	c7 45 fc 00 00 00 00 	movl   $0x0,-0x4(%rbp)
  6cf7c6:	eb 1e                	jmp    6cf7e6
  6cf7c8:	8b 45 d8             	mov    -0x28(%rbp),%eax
  6cf7cb:	8b 55 dc             	mov    -0x24(%rbp),%edx
  6cf7ce:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  6cf7d1:	83 f8 1f             	cmp    $0x1f,%eax
  6cf7d4:	7f 10                	jg     6cf7e6
  6cf7d6:	c7 45 fc 00 00 00 00 	movl   $0x0,-0x4(%rbp)
  6cf7dd:	eb 07                	jmp    6cf7e6
  6cf7df:	90                   	nop
  6cf7e0:	eb 04                	jmp    6cf7e6
  6cf7e2:	90                   	nop
  6cf7e3:	eb 01                	jmp    6cf7e6
  6cf7e5:	90                   	nop
  6cf7e6:	83 7d fc 00          	cmpl   $0x0,-0x4(%rbp)
  6cf7ea:	74 05                	je     6cf7f1
  6cf7ec:	8b 45 fc             	mov    -0x4(%rbp),%eax
  6cf7ef:	eb 61                	jmp    6cf852
  6cf7f1:	8b 4d e0             	mov    -0x20(%rbp),%ecx
  6cf7f4:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  6cf7f7:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  6cf7fb:	48 98                	cltq
  6cf7fd:	48 63 c9             	movslq %ecx,%rcx
  6cf800:	48 c1 e1 04          	shl    $0x4,%rcx
  6cf804:	48 01 ca             	add    %rcx,%rdx
  6cf807:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  6cf80b:	48 05 70 15 00 00    	add    $0x1570,%rax
  6cf811:	0f b6 00             	movzbl (%rax),%eax
  6cf814:	84 c0                	test   %al,%al
  6cf816:	74 07                	je     6cf81f
  6cf818:	b8 05 00 00 00       	mov    $0x5,%eax
  6cf81d:	eb 33                	jmp    6cf852
  6cf81f:	8b 4d e0             	mov    -0x20(%rbp),%ecx
  6cf822:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  6cf825:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  6cf829:	48 98                	cltq
  6cf82b:	48 63 c9             	movslq %ecx,%rcx
  6cf82e:	48 c1 e1 04          	shl    $0x4,%rcx
  6cf832:	48 01 ca             	add    %rcx,%rdx
  6cf835:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  6cf839:	48 05 70 11 00 00    	add    $0x1170,%rax
  6cf83f:	0f b6 00             	movzbl (%rax),%eax
  6cf842:	84 c0                	test   %al,%al
  6cf844:	74 07                	je     6cf84d
  6cf846:	b8 04 00 00 00       	mov    $0x4,%eax
  6cf84b:	eb 05                	jmp    6cf852
  6cf84d:	b8 00 00 00 00       	mov    $0x0,%eax
  6cf852:	c9                   	leave
  6cf853:	c3                   	ret

# static-consumer-mode-zero

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006cf854:
  6cf854:	55                   	push   %rbp
  6cf855:	48 89 e5             	mov    %rsp,%rbp
  6cf858:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  6cf85c:	89 75 e4             	mov    %esi,-0x1c(%rbp)
  6cf85f:	89 55 e0             	mov    %edx,-0x20(%rbp)
  6cf862:	89 4d dc             	mov    %ecx,-0x24(%rbp)
  6cf865:	44 89 45 d8          	mov    %r8d,-0x28(%rbp)
  6cf869:	44 89 4d d4          	mov    %r9d,-0x2c(%rbp)
  6cf86d:	c7 45 fc 00 00 00 00 	movl   $0x0,-0x4(%rbp)
  6cf874:	8b 4d e4             	mov    -0x1c(%rbp),%ecx
  6cf877:	8b 55 e0             	mov    -0x20(%rbp),%edx
  6cf87a:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6cf87e:	48 63 d2             	movslq %edx,%rdx
  6cf881:	48 63 c9             	movslq %ecx,%rcx
  6cf884:	48 c1 e1 05          	shl    $0x5,%rcx
  6cf888:	48 8d 14 11          	lea    (%rcx,%rdx,1),%rdx
  6cf88c:	48 83 c2 5c          	add    $0x5c,%rdx
  6cf890:	8b 04 90             	mov    (%rax,%rdx,4),%eax
  6cf893:	83 e0 0f             	and    $0xf,%eax
  6cf896:	89 45 fc             	mov    %eax,-0x4(%rbp)
  6cf899:	8b 4d e4             	mov    -0x1c(%rbp),%ecx
  6cf89c:	8b 55 e0             	mov    -0x20(%rbp),%edx
  6cf89f:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6cf8a3:	48 63 d2             	movslq %edx,%rdx
  6cf8a6:	48 63 c9             	movslq %ecx,%rcx
  6cf8a9:	48 c1 e1 05          	shl    $0x5,%rcx
  6cf8ad:	48 8d 14 11          	lea    (%rcx,%rdx,1),%rdx
  6cf8b1:	48 83 c2 5c          	add    $0x5c,%rdx
  6cf8b5:	8b 04 90             	mov    (%rax,%rdx,4),%eax
  6cf8b8:	c1 f8 04             	sar    $0x4,%eax
  6cf8bb:	83 e0 0f             	and    $0xf,%eax
  6cf8be:	89 45 f8             	mov    %eax,-0x8(%rbp)
  6cf8c1:	83 7d fc 00          	cmpl   $0x0,-0x4(%rbp)
  6cf8c5:	75 6c                	jne    6cf933
  6cf8c7:	83 7d d4 00          	cmpl   $0x0,-0x2c(%rbp)
  6cf8cb:	74 5f                	je     6cf92c
  6cf8cd:	8b 4d e0             	mov    -0x20(%rbp),%ecx
  6cf8d0:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  6cf8d3:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  6cf8d7:	48 98                	cltq
  6cf8d9:	48 63 c9             	movslq %ecx,%rcx
  6cf8dc:	48 c1 e1 04          	shl    $0x4,%rcx
  6cf8e0:	48 01 ca             	add    %rcx,%rdx
  6cf8e3:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  6cf8e7:	48 05 70 15 00 00    	add    $0x1570,%rax
  6cf8ed:	0f b6 00             	movzbl (%rax),%eax
  6cf8f0:	84 c0                	test   %al,%al
  6cf8f2:	74 0a                	je     6cf8fe
  6cf8f4:	b8 05 00 00 00       	mov    $0x5,%eax
  6cf8f9:	e9 a7 00 00 00       	jmp    6cf9a5
  6cf8fe:	8b 4d e0             	mov    -0x20(%rbp),%ecx
  6cf901:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  6cf904:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  6cf908:	48 98                	cltq
  6cf90a:	48 63 c9             	movslq %ecx,%rcx
  6cf90d:	48 c1 e1 04          	shl    $0x4,%rcx
  6cf911:	48 01 ca             	add    %rcx,%rdx
  6cf914:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  6cf918:	48 05 70 11 00 00    	add    $0x1170,%rax
  6cf91e:	0f b6 00             	movzbl (%rax),%eax
  6cf921:	84 c0                	test   %al,%al
  6cf923:	74 07                	je     6cf92c
  6cf925:	b8 04 00 00 00       	mov    $0x4,%eax
  6cf92a:	eb 79                	jmp    6cf9a5
  6cf92c:	b8 00 00 00 00       	mov    $0x0,%eax
  6cf931:	eb 72                	jmp    6cf9a5
  6cf933:	8b 45 f8             	mov    -0x8(%rbp),%eax
  6cf936:	83 f8 03             	cmp    $0x3,%eax
  6cf939:	74 2d                	je     6cf968
  6cf93b:	83 f8 03             	cmp    $0x3,%eax
  6cf93e:	7f 07                	jg     6cf947
  6cf940:	83 f8 02             	cmp    $0x2,%eax
  6cf943:	74 0e                	je     6cf953
  6cf945:	eb 5b                	jmp    6cf9a2
  6cf947:	83 f8 04             	cmp    $0x4,%eax
  6cf94a:	74 2b                	je     6cf977
  6cf94c:	83 f8 05             	cmp    $0x5,%eax
  6cf94f:	74 35                	je     6cf986
  6cf951:	eb 4f                	jmp    6cf9a2
  6cf953:	8b 45 d8             	mov    -0x28(%rbp),%eax
  6cf956:	8b 55 dc             	mov    -0x24(%rbp),%edx
  6cf959:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  6cf95c:	83 f8 20             	cmp    $0x20,%eax
  6cf95f:	7e 3a                	jle    6cf99b
  6cf961:	b8 00 00 00 00       	mov    $0x0,%eax
  6cf966:	eb 3d                	jmp    6cf9a5
  6cf968:	8b 45 dc             	mov    -0x24(%rbp),%eax
  6cf96b:	3b 45 d8             	cmp    -0x28(%rbp),%eax
  6cf96e:	7d 2e                	jge    6cf99e
  6cf970:	b8 00 00 00 00       	mov    $0x0,%eax
  6cf975:	eb 2e                	jmp    6cf9a5
  6cf977:	8b 45 dc             	mov    -0x24(%rbp),%eax
  6cf97a:	3b 45 d8             	cmp    -0x28(%rbp),%eax
  6cf97d:	7e 22                	jle    6cf9a1
  6cf97f:	b8 00 00 00 00       	mov    $0x0,%eax
  6cf984:	eb 1f                	jmp    6cf9a5
  6cf986:	8b 45 d8             	mov    -0x28(%rbp),%eax
  6cf989:	8b 55 dc             	mov    -0x24(%rbp),%edx
  6cf98c:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  6cf98f:	83 f8 1f             	cmp    $0x1f,%eax
  6cf992:	7f 0e                	jg     6cf9a2
  6cf994:	b8 00 00 00 00       	mov    $0x0,%eax
  6cf999:	eb 0a                	jmp    6cf9a5
  6cf99b:	90                   	nop
  6cf99c:	eb 04                	jmp    6cf9a2
  6cf99e:	90                   	nop
  6cf99f:	eb 01                	jmp    6cf9a2
  6cf9a1:	90                   	nop
  6cf9a2:	8b 45 fc             	mov    -0x4(%rbp),%eax
  6cf9a5:	c9                   	leave
  6cf9a6:	c3                   	ret

# whole-world-maptrap-clear-and-point-writer

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006d93b2:
  6d93b2:	55                   	push   %rbp
  6d93b3:	48 89 e5             	mov    %rsp,%rbp
  6d93b6:	48 83 ec 20          	sub    $0x20,%rsp
  6d93ba:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  6d93be:	c7 45 fc 00 00 00 00 	movl   $0x0,-0x4(%rbp)
  6d93c5:	eb 24                	jmp    6d93eb
  6d93c7:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6d93cb:	48 8b 50 18          	mov    0x18(%rax),%rdx
  6d93cf:	8b 45 fc             	mov    -0x4(%rbp),%eax
  6d93d2:	48 98                	cltq
  6d93d4:	48 69 c0 88 1f 00 00 	imul   $0x1f88,%rax,%rax
  6d93db:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  6d93df:	48 89 c7             	mov    %rax,%rdi
  6d93e2:	e8 49 8e ff ff       	call   6d2230
  6d93e7:	83 45 fc 01          	addl   $0x1,-0x4(%rbp)
  6d93eb:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6d93ef:	8b 40 28             	mov    0x28(%rax),%eax
  6d93f2:	3b 45 fc             	cmp    -0x4(%rbp),%eax
  6d93f5:	0f 9f c0             	setg   %al
  6d93f8:	84 c0                	test   %al,%al
  6d93fa:	75 cb                	jne    6d93c7
  6d93fc:	c9                   	leave
  6d93fd:	c3                   	ret
  6d93fe:	55                   	push   %rbp
  6d93ff:	48 89 e5             	mov    %rsp,%rbp
  6d9402:	53                   	push   %rbx
  6d9403:	48 83 ec 58          	sub    $0x58,%rsp
  6d9407:	48 89 7d c8          	mov    %rdi,-0x38(%rbp)
  6d940b:	89 75 c4             	mov    %esi,-0x3c(%rbp)
  6d940e:	89 55 c0             	mov    %edx,-0x40(%rbp)
  6d9411:	89 4d bc             	mov    %ecx,-0x44(%rbp)
  6d9414:	4c 8d 45 e4          	lea    -0x1c(%rbp),%r8
  6d9418:	48 8d 7d e8          	lea    -0x18(%rbp),%rdi
  6d941c:	48 8d 4d ec          	lea    -0x14(%rbp),%rcx
  6d9420:	8b 55 c0             	mov    -0x40(%rbp),%edx
  6d9423:	8b 5d c4             	mov    -0x3c(%rbp),%ebx
  6d9426:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6d942a:	48 8d 75 dc          	lea    -0x24(%rbp),%rsi
  6d942e:	48 89 74 24 08       	mov    %rsi,0x8(%rsp)
  6d9433:	48 8d 75 e0          	lea    -0x20(%rbp),%rsi
  6d9437:	48 89 34 24          	mov    %rsi,(%rsp)
  6d943b:	4d 89 c1             	mov    %r8,%r9
  6d943e:	49 89 f8             	mov    %rdi,%r8
  6d9441:	89 de                	mov    %ebx,%esi
  6d9443:	48 89 c7             	mov    %rax,%rdi
  6d9446:	e8 93 06 00 00       	call   6d9ade
  6d944b:	8b 45 ec             	mov    -0x14(%rbp),%eax
  6d944e:	85 c0                	test   %eax,%eax
  6d9450:	78 2b                	js     6d947d
  6d9452:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  6d9455:	8b 45 e8             	mov    -0x18(%rbp),%eax
  6d9458:	48 8b 4d c8          	mov    -0x38(%rbp),%rcx
  6d945c:	48 8b 59 18          	mov    0x18(%rcx),%rbx
  6d9460:	8b 4d ec             	mov    -0x14(%rbp),%ecx
  6d9463:	48 63 c9             	movslq %ecx,%rcx
  6d9466:	48 69 c9 88 1f 00 00 	imul   $0x1f88,%rcx,%rcx
  6d946d:	48 01 cb             	add    %rcx,%rbx
  6d9470:	8b 4d bc             	mov    -0x44(%rbp),%ecx
  6d9473:	89 c6                	mov    %eax,%esi
  6d9475:	48 89 df             	mov    %rbx,%rdi
  6d9478:	e8 dd 8d ff ff       	call   6d225a
  6d947d:	48 83 c4 58          	add    $0x58,%rsp
  6d9481:	5b                   	pop    %rbx
  6d9482:	c9                   	leave
  6d9483:	c3                   	ret

# world-static-barrier-coordinate-query

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006da05e:
  6da05e:	55                   	push   %rbp
  6da05f:	48 89 e5             	mov    %rsp,%rbp
  6da062:	53                   	push   %rbx
  6da063:	48 83 ec 38          	sub    $0x38,%rsp
  6da067:	48 89 7d c8          	mov    %rdi,-0x38(%rbp)
  6da06b:	89 75 c4             	mov    %esi,-0x3c(%rbp)
  6da06e:	89 55 c0             	mov    %edx,-0x40(%rbp)
  6da071:	8b 45 c4             	mov    -0x3c(%rbp),%eax
  6da074:	8d 90 ff 01 00 00    	lea    0x1ff(%rax),%edx
  6da07a:	85 c0                	test   %eax,%eax
  6da07c:	0f 48 c2             	cmovs  %edx,%eax
  6da07f:	c1 f8 09             	sar    $0x9,%eax
  6da082:	89 45 d4             	mov    %eax,-0x2c(%rbp)
  6da085:	8b 45 c0             	mov    -0x40(%rbp),%eax
  6da088:	8d 90 ff 03 00 00    	lea    0x3ff(%rax),%edx
  6da08e:	85 c0                	test   %eax,%eax
  6da090:	0f 48 c2             	cmovs  %edx,%eax
  6da093:	c1 f8 0a             	sar    $0xa,%eax
  6da096:	89 45 d8             	mov    %eax,-0x28(%rbp)
  6da099:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6da09d:	8b 50 20             	mov    0x20(%rax),%edx
  6da0a0:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6da0a4:	8b 40 2c             	mov    0x2c(%rax),%eax
  6da0a7:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  6da0aa:	3b 45 d4             	cmp    -0x2c(%rbp),%eax
  6da0ad:	7e 2e                	jle    6da0dd
  6da0af:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6da0b3:	8b 50 24             	mov    0x24(%rax),%edx
  6da0b6:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6da0ba:	8b 40 30             	mov    0x30(%rax),%eax
  6da0bd:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  6da0c0:	3b 45 d8             	cmp    -0x28(%rbp),%eax
  6da0c3:	7e 18                	jle    6da0dd
  6da0c5:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6da0c9:	8b 40 2c             	mov    0x2c(%rax),%eax
  6da0cc:	3b 45 d4             	cmp    -0x2c(%rbp),%eax
  6da0cf:	7f 0c                	jg     6da0dd
  6da0d1:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6da0d5:	8b 40 30             	mov    0x30(%rax),%eax
  6da0d8:	3b 45 d8             	cmp    -0x28(%rbp),%eax
  6da0db:	7e 0a                	jle    6da0e7
  6da0dd:	b8 ff 00 00 00       	mov    $0xff,%eax
  6da0e2:	e9 03 01 00 00       	jmp    6da1ea
  6da0e7:	8b 45 d4             	mov    -0x2c(%rbp),%eax
  6da0ea:	0f b7 d0             	movzwl %ax,%edx
  6da0ed:	8b 45 d8             	mov    -0x28(%rbp),%eax
  6da0f0:	c1 e0 10             	shl    $0x10,%eax
  6da0f3:	09 d0                	or     %edx,%eax
  6da0f5:	89 c2                	mov    %eax,%edx
  6da0f7:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6da0fb:	89 d6                	mov    %edx,%esi
  6da0fd:	48 89 c7             	mov    %rax,%rdi
  6da100:	e8 1b 36 00 00       	call   6dd720
  6da105:	89 45 dc             	mov    %eax,-0x24(%rbp)
  6da108:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6da10c:	8b 40 28             	mov    0x28(%rax),%eax
  6da10f:	3b 45 dc             	cmp    -0x24(%rbp),%eax
  6da112:	7f 0a                	jg     6da11e
  6da114:	b8 ff 00 00 00       	mov    $0xff,%eax
  6da119:	e9 cc 00 00 00       	jmp    6da1ea
  6da11e:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6da122:	48 8b 50 18          	mov    0x18(%rax),%rdx
  6da126:	8b 45 dc             	mov    -0x24(%rbp),%eax
  6da129:	48 98                	cltq
  6da12b:	48 69 c0 88 1f 00 00 	imul   $0x1f88,%rax,%rax
  6da132:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  6da136:	8b 80 68 01 00 00    	mov    0x168(%rax),%eax
  6da13c:	8b 55 c4             	mov    -0x3c(%rbp),%edx
  6da13f:	89 d1                	mov    %edx,%ecx
  6da141:	29 c1                	sub    %eax,%ecx
  6da143:	89 c8                	mov    %ecx,%eax
  6da145:	89 45 d4             	mov    %eax,-0x2c(%rbp)
  6da148:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6da14c:	48 8b 50 18          	mov    0x18(%rax),%rdx
  6da150:	8b 45 dc             	mov    -0x24(%rbp),%eax
  6da153:	48 98                	cltq
  6da155:	48 69 c0 88 1f 00 00 	imul   $0x1f88,%rax,%rax
  6da15c:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  6da160:	8b 80 6c 01 00 00    	mov    0x16c(%rax),%eax
  6da166:	8b 55 c0             	mov    -0x40(%rbp),%edx
  6da169:	89 d1                	mov    %edx,%ecx
  6da16b:	29 c1                	sub    %eax,%ecx
  6da16d:	89 c8                	mov    %ecx,%eax
  6da16f:	89 45 d8             	mov    %eax,-0x28(%rbp)
  6da172:	8b 45 d4             	mov    -0x2c(%rbp),%eax
  6da175:	8d 50 1f             	lea    0x1f(%rax),%edx
  6da178:	85 c0                	test   %eax,%eax
  6da17a:	0f 48 c2             	cmovs  %edx,%eax
  6da17d:	c1 f8 05             	sar    $0x5,%eax
  6da180:	89 45 e0             	mov    %eax,-0x20(%rbp)
  6da183:	8b 45 d8             	mov    -0x28(%rbp),%eax
  6da186:	8d 50 1f             	lea    0x1f(%rax),%edx
  6da189:	85 c0                	test   %eax,%eax
  6da18b:	0f 48 c2             	cmovs  %edx,%eax
  6da18e:	c1 f8 05             	sar    $0x5,%eax
  6da191:	89 45 e4             	mov    %eax,-0x1c(%rbp)
  6da194:	8b 45 e0             	mov    -0x20(%rbp),%eax
  6da197:	c1 e0 05             	shl    $0x5,%eax
  6da19a:	f7 d8                	neg    %eax
  6da19c:	03 45 d4             	add    -0x2c(%rbp),%eax
  6da19f:	89 45 e8             	mov    %eax,-0x18(%rbp)
  6da1a2:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  6da1a5:	c1 e0 05             	shl    $0x5,%eax
  6da1a8:	f7 d8                	neg    %eax
  6da1aa:	03 45 d8             	add    -0x28(%rbp),%eax
  6da1ad:	89 45 ec             	mov    %eax,-0x14(%rbp)
  6da1b0:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6da1b4:	48 8b 50 18          	mov    0x18(%rax),%rdx
  6da1b8:	8b 45 dc             	mov    -0x24(%rbp),%eax
  6da1bb:	48 98                	cltq
  6da1bd:	48 69 c0 88 1f 00 00 	imul   $0x1f88,%rax,%rax
  6da1c4:	48 8d 1c 02          	lea    (%rdx,%rax,1),%rbx
  6da1c8:	8b 75 ec             	mov    -0x14(%rbp),%esi
  6da1cb:	8b 4d e8             	mov    -0x18(%rbp),%ecx
  6da1ce:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  6da1d1:	8b 45 e0             	mov    -0x20(%rbp),%eax
  6da1d4:	41 b9 00 00 00 00    	mov    $0x0,%r9d
  6da1da:	41 89 f0             	mov    %esi,%r8d
  6da1dd:	89 c6                	mov    %eax,%esi
  6da1df:	48 89 df             	mov    %rbx,%rdi
  6da1e2:	e8 6d 56 ff ff       	call   6cf854
  6da1e7:	0f b6 c0             	movzbl %al,%eax
  6da1ea:	48 83 c4 38          	add    $0x38,%rsp
  6da1ee:	5b                   	pop    %rbx
  6da1ef:	c9                   	leave
  6da1f0:	c3                   	ret

# signed16-row-major-region-index

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006dd720:
  6dd720:	55                   	push   %rbp
  6dd721:	48 89 e5             	mov    %rsp,%rbp
  6dd724:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  6dd728:	89 75 e4             	mov    %esi,-0x1c(%rbp)
  6dd72b:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  6dd72e:	89 c2                	mov    %eax,%edx
  6dd730:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6dd734:	8b 40 2c             	mov    0x2c(%rax),%eax
  6dd737:	89 d1                	mov    %edx,%ecx
  6dd739:	66 29 c1             	sub    %ax,%cx
  6dd73c:	89 c8                	mov    %ecx,%eax
  6dd73e:	66 89 45 fc          	mov    %ax,-0x4(%rbp)
  6dd742:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  6dd745:	c1 e8 10             	shr    $0x10,%eax
  6dd748:	89 c2                	mov    %eax,%edx
  6dd74a:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6dd74e:	8b 40 30             	mov    0x30(%rax),%eax
  6dd751:	89 d1                	mov    %edx,%ecx
  6dd753:	66 29 c1             	sub    %ax,%cx
  6dd756:	89 c8                	mov    %ecx,%eax
  6dd758:	66 89 45 fe          	mov    %ax,-0x2(%rbp)
  6dd75c:	66 83 7d fc 00       	cmpw   $0x0,-0x4(%rbp)
  6dd761:	78 25                	js     6dd788
  6dd763:	66 83 7d fe 00       	cmpw   $0x0,-0x2(%rbp)
  6dd768:	78 1e                	js     6dd788
  6dd76a:	0f bf 55 fc          	movswl -0x4(%rbp),%edx
  6dd76e:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6dd772:	8b 40 20             	mov    0x20(%rax),%eax
  6dd775:	39 c2                	cmp    %eax,%edx
  6dd777:	7d 0f                	jge    6dd788
  6dd779:	0f bf 55 fe          	movswl -0x2(%rbp),%edx
  6dd77d:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6dd781:	8b 40 24             	mov    0x24(%rax),%eax
  6dd784:	39 c2                	cmp    %eax,%edx
  6dd786:	7c 07                	jl     6dd78f
  6dd788:	b8 ff ff ff ff       	mov    $0xffffffff,%eax
  6dd78d:	eb 1b                	jmp    6dd7aa
  6dd78f:	0f bf 55 fe          	movswl -0x2(%rbp),%edx
  6dd793:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6dd797:	8b 40 20             	mov    0x20(%rax),%eax
  6dd79a:	0f af d0             	imul   %eax,%edx
  6dd79d:	0f bf 45 fc          	movswl -0x4(%rbp),%eax
  6dd7a1:	8d 04 02             	lea    (%rdx,%rax,1),%eax
  6dd7a4:	89 45 f8             	mov    %eax,-0x8(%rbp)
  6dd7a7:	8b 45 f8             	mov    -0x8(%rbp),%eax
  6dd7aa:	c9                   	leave
  6dd7ab:	c3                   	ret

# maptrap-field-clear-and-bounded-write

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006d2230:
  6d2230:	55                   	push   %rbp
  6d2231:	48 89 e5             	mov    %rsp,%rbp
  6d2234:	48 83 ec 10          	sub    $0x10,%rsp
  6d2238:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  6d223c:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  6d2240:	48 05 70 09 00 00    	add    $0x970,%rax
  6d2246:	ba 00 08 00 00       	mov    $0x800,%edx
  6d224b:	be 00 00 00 00       	mov    $0x0,%esi
  6d2250:	48 89 c7             	mov    %rax,%rdi
  6d2253:	e8 10 90 d7 ff       	call   44b268
  6d2258:	c9                   	leave
  6d2259:	c3                   	ret
  6d225a:	55                   	push   %rbp
  6d225b:	48 89 e5             	mov    %rsp,%rbp
  6d225e:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  6d2262:	89 75 f4             	mov    %esi,-0xc(%rbp)
  6d2265:	89 55 f0             	mov    %edx,-0x10(%rbp)
  6d2268:	89 4d ec             	mov    %ecx,-0x14(%rbp)
  6d226b:	83 7d f4 00          	cmpl   $0x0,-0xc(%rbp)
  6d226f:	78 37                	js     6d22a8
  6d2271:	83 7d f4 0f          	cmpl   $0xf,-0xc(%rbp)
  6d2275:	7f 31                	jg     6d22a8
  6d2277:	83 7d f0 00          	cmpl   $0x0,-0x10(%rbp)
  6d227b:	78 2b                	js     6d22a8
  6d227d:	83 7d f0 1f          	cmpl   $0x1f,-0x10(%rbp)
  6d2281:	7f 25                	jg     6d22a8
  6d2283:	8b 4d f4             	mov    -0xc(%rbp),%ecx
  6d2286:	8b 55 f0             	mov    -0x10(%rbp),%edx
  6d2289:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  6d228d:	48 63 d2             	movslq %edx,%rdx
  6d2290:	48 63 c9             	movslq %ecx,%rcx
  6d2293:	48 c1 e1 05          	shl    $0x5,%rcx
  6d2297:	48 8d 14 11          	lea    (%rcx,%rdx,1),%rdx
  6d229b:	48 8d 8a 5c 02 00 00 	lea    0x25c(%rdx),%rcx
  6d22a2:	8b 55 ec             	mov    -0x14(%rbp),%edx
  6d22a5:	89 14 88             	mov    %edx,(%rax,%rcx,4)
  6d22a8:	c9                   	leave
  6d22a9:	c3                   	ret

# maptrap-value-change-calls-main

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000005f0987:
  5f0987:	89 c6                	mov    %eax,%esi
  5f0989:	48 89 cf             	mov    %rcx,%rdi
  5f098c:	e8 39 ed 0d 00       	call   6cf6ca
  5f0991:	89 45 e4             	mov    %eax,-0x1c(%rbp)
  5f0994:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5f0998:	8b 80 b4 00 00 00    	mov    0xb4(%rax),%eax
  5f099e:	3b 45 e4             	cmp    -0x1c(%rbp),%eax
  5f09a1:	74 72                	je     5f0a15
  5f09a3:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5f09a7:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  5f09aa:	89 90 b4 00 00 00    	mov    %edx,0xb4(%rax)
  5f09b0:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5f09b4:	8b 80 b4 00 00 00    	mov    0xb4(%rax),%eax
  5f09ba:	85 c0                	test   %eax,%eax
  5f09bc:	74 5a                	je     5f0a18
  5f09be:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  5f09c2:	48 89 c7             	mov    %rax,%rdi
  5f09c5:	e8 ca f1 00 00       	call   5ffb94
  5f09ca:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  5f09ce:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5f09d2:	8b 90 b4 00 00 00    	mov    0xb4(%rax),%edx
  5f09d8:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  5f09dc:	4c 8d 0d 9d 77 da 00 	lea    0xda779d(%rip),%r9        # 1398180
  5f09e3:	41 b8 00 00 00 00    	mov    $0x0,%r8d
  5f09e9:	48 8d 0d 92 77 da 00 	lea    0xda7792(%rip),%rcx        # 1398182
  5f09f0:	48 89 c6             	mov    %rax,%rsi
  5f09f3:	48 8b 05 ee bf 89 01 	mov    0x189bfee(%rip),%rax        # 1e8c9e8
  5f09fa:	48 89 c7             	mov    %rax,%rdi
  5f09fd:	b8 00 00 00 00       	mov    $0x0,%eax
  5f0a02:	e8 33 18 ec ff       	call   4b223a

# script-id-lookup-through-g-LuaScript

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000004b2311:
  4b2311:	8b 85 cc fe ff ff    	mov    -0x134(%rbp),%eax
  4b2317:	89 c6                	mov    %eax,%esi
  4b2319:	48 8b 05 80 af 9d 01 	mov    0x19daf80(%rip),%rax        # 1e8d2a0
  4b2320:	48 89 c7             	mov    %rax,%rdi
  4b2323:	e8 f4 40 24 00       	call   6f641c
  4b2328:	48 89 85 10 ff ff ff 	mov    %rax,-0xf0(%rbp)
  4b232f:	48 83 bd 10 ff ff ff 	cmpq   $0x0,-0xf0(%rbp)
  4b2336:	00 
  4b2337:	75 3a                	jne    4b2373

# Lua-AddMapTrap-path-hash-and-call

<input>:     file format elf64-x86-64


Disassembly of section .text:

0000000000e35ccb:
  e35ccb:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e35ccf:	be 04 00 00 00       	mov    $0x4,%esi
  e35cd4:	48 89 c7             	mov    %rax,%rdi
  e35cd7:	e8 be f9 14 00       	call   f8569a
  e35cdc:	f2 0f 2c c0          	cvttsd2si %xmm0,%eax
  e35ce0:	89 45 e8             	mov    %eax,-0x18(%rbp)
  e35ce3:	eb 1c                	jmp    e35d01
  e35ce5:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e35ce9:	be 04 00 00 00       	mov    $0x4,%esi
  e35cee:	48 89 c7             	mov    %rax,%rdi
  e35cf1:	e8 04 fa 14 00       	call   f856fa
  e35cf6:	48 89 c7             	mov    %rax,%rdi
  e35cf9:	e8 0d 0b 12 00       	call   f5680b
  e35cfe:	89 45 e8             	mov    %eax,-0x18(%rbp)
  e35d01:	8b 45 dc             	mov    -0x24(%rbp),%eax
  e35d04:	89 c6                	mov    %eax,%esi
  e35d06:	48 8b 05 5b 82 05 01 	mov    0x105825b(%rip),%rax        # 1e8df68
  e35d0d:	48 89 c7             	mov    %rax,%rdi
  e35d10:	e8 a3 12 8b ff       	call   6e6fb8
  e35d15:	89 45 ec             	mov    %eax,-0x14(%rbp)
  e35d18:	83 7d ec 00          	cmpl   $0x0,-0x14(%rbp)
  e35d1c:	78 2d                	js     e35d4b
  e35d1e:	48 8b 05 43 82 05 01 	mov    0x1058243(%rip),%rax        # 1e8df68
  e35d25:	48 8b 10             	mov    (%rax),%rdx
  e35d28:	8b 45 ec             	mov    -0x14(%rbp),%eax
  e35d2b:	48 98                	cltq
  e35d2d:	48 69 c0 70 0c 00 00 	imul   $0xc70,%rax,%rax
  e35d34:	48 8d 1c 02          	lea    (%rdx,%rax,1),%rbx
  e35d38:	8b 4d e8             	mov    -0x18(%rbp),%ecx
  e35d3b:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  e35d3e:	8b 45 e0             	mov    -0x20(%rbp),%eax
  e35d41:	89 c6                	mov    %eax,%esi
  e35d43:	48 89 df             	mov    %rbx,%rdi
  e35d46:	e8 b3 36 8a ff       	call   6d93fe
  e35d4b:	b8 00 00 00 00       	mov    $0x0,%eax
  e35d50:	48 83 c4 38          	add    $0x38,%rsp
  e35d54:	5b                   	pop    %rbx
  e35d55:	c9                   	leave
  e35d56:	c3                   	ret

# Lua-ClearMapTrap-call

<input>:     file format elf64-x86-64


Disassembly of section .text:

0000000000e35c0b:
  e35c0b:	89 45 fc             	mov    %eax,-0x4(%rbp)
  e35c0e:	83 7d fc 00          	cmpl   $0x0,-0x4(%rbp)
  e35c12:	78 22                	js     e35c36
  e35c14:	48 8b 05 4d 83 05 01 	mov    0x105834d(%rip),%rax        # 1e8df68
  e35c1b:	48 8b 10             	mov    (%rax),%rdx
  e35c1e:	8b 45 fc             	mov    -0x4(%rbp),%eax
  e35c21:	48 98                	cltq
  e35c23:	48 69 c0 70 0c 00 00 	imul   $0xc70,%rax,%rax
  e35c2a:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  e35c2e:	48 89 c7             	mov    %rax,%rdi
  e35c31:	e8 7c 37 8a ff       	call   6d93b2
  e35c36:	b8 00 00 00 00       	mov    $0x0,%eax
  e35c3b:	c9                   	leave
  e35c3c:	c3                   	ret

# Lua-TestBarrier-point-scaling-and-call

<input>:     file format elf64-x86-64


Disassembly of section .text:

0000000000e38eb2:
  e38eb2:	8b 45 e8             	mov    -0x18(%rbp),%eax
  e38eb5:	c1 e0 05             	shl    $0x5,%eax
  e38eb8:	89 45 f8             	mov    %eax,-0x8(%rbp)
  e38ebb:	8b 45 ec             	mov    -0x14(%rbp),%eax
  e38ebe:	c1 e0 05             	shl    $0x5,%eax
  e38ec1:	89 45 fc             	mov    %eax,-0x4(%rbp)
  e38ec4:	48 8b 05 9d 50 05 01 	mov    0x105509d(%rip),%rax        # 1e8df68
  e38ecb:	48 8b 10             	mov    (%rax),%rdx
  e38ece:	8b 45 f4             	mov    -0xc(%rbp),%eax
  e38ed1:	48 98                	cltq
  e38ed3:	48 69 c0 70 0c 00 00 	imul   $0xc70,%rax,%rax
  e38eda:	48 8d 0c 02          	lea    (%rdx,%rax,1),%rcx
  e38ede:	8b 55 fc             	mov    -0x4(%rbp),%edx
  e38ee1:	8b 45 f8             	mov    -0x8(%rbp),%eax
  e38ee4:	89 c6                	mov    %eax,%esi
  e38ee6:	48 89 cf             	mov    %rcx,%rdi
  e38ee9:	e8 70 11 8a ff       	call   6da05e
  e38eee:	89 45 e0             	mov    %eax,-0x20(%rbp)
  e38ef1:	eb 0c                	jmp    e38eff
  e38ef3:	48 8d 3d 96 19 71 00 	lea    0x711996(%rip),%rdi        # 154a890
  e38efa:	e8 69 30 61 ff       	call   44bf68
  e38eff:	f2 0f 2a 45 e0       	cvtsi2sdl -0x20(%rbp),%xmm0
  e38f04:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  e38f08:	48 89 c7             	mov    %rax,%rdi
  e38f0b:	e8 f4 ca 14 00       	call   f85a04
  e38f10:	b8 01 00 00 00       	mov    $0x1,%eax
  e38f15:	c9                   	leave
  e38f16:	c3                   	ret

# relative-query-one-cell-carry

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006d9e58:
  6d9e58:	8b 45 10             	mov    0x10(%rbp),%eax
  6d9e5b:	01 45 b8             	add    %eax,-0x48(%rbp)
  6d9e5e:	8b 45 18             	mov    0x18(%rbp),%eax
  6d9e61:	01 45 b4             	add    %eax,-0x4c(%rbp)
  6d9e64:	83 7d b8 00          	cmpl   $0x0,-0x48(%rbp)
  6d9e68:	79 0d                	jns    6d9e77
  6d9e6a:	81 45 b8 00 80 00 00 	addl   $0x8000,-0x48(%rbp)
  6d9e71:	83 6d c0 01          	subl   $0x1,-0x40(%rbp)
  6d9e75:	eb 14                	jmp    6d9e8b
  6d9e77:	81 7d b8 ff 7f 00 00 	cmpl   $0x7fff,-0x48(%rbp)
  6d9e7e:	7e 0b                	jle    6d9e8b
  6d9e80:	81 6d b8 00 80 00 00 	subl   $0x8000,-0x48(%rbp)
  6d9e87:	83 45 c0 01          	addl   $0x1,-0x40(%rbp)
  6d9e8b:	83 7d b4 00          	cmpl   $0x0,-0x4c(%rbp)
  6d9e8f:	79 0d                	jns    6d9e9e
  6d9e91:	81 45 b4 00 80 00 00 	addl   $0x8000,-0x4c(%rbp)
  6d9e98:	83 6d bc 01          	subl   $0x1,-0x44(%rbp)
  6d9e9c:	eb 14                	jmp    6d9eb2
  6d9e9e:	81 7d b4 ff 7f 00 00 	cmpl   $0x7fff,-0x4c(%rbp)
  6d9ea5:	7e 0b                	jle    6d9eb2
  6d9ea7:	81 6d b4 00 80 00 00 	subl   $0x8000,-0x4c(%rbp)
  6d9eae:	83 45 bc 01          	addl   $0x1,-0x44(%rbp)

# relative-query-X-minus-neighbor

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006d9eb2:
  6d9eb2:	83 7d c0 00          	cmpl   $0x0,-0x40(%rbp)
  6d9eb6:	79 54                	jns    6d9f0c
  6d9eb8:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6d9ebc:	48 8b 50 18          	mov    0x18(%rax),%rdx
  6d9ec0:	8b 45 c4             	mov    -0x3c(%rbp),%eax
  6d9ec3:	48 98                	cltq
  6d9ec5:	48 69 c0 88 1f 00 00 	imul   $0x1f88,%rax,%rax
  6d9ecc:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  6d9ed0:	8b 80 30 01 00 00    	mov    0x130(%rax),%eax
  6d9ed6:	83 f8 ff             	cmp    $0xffffffff,%eax
  6d9ed9:	75 0a                	jne    6d9ee5
  6d9edb:	b8 ff ff ff ff       	mov    $0xffffffff,%eax
  6d9ee0:	e9 71 01 00 00       	jmp    6da056
  6d9ee5:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6d9ee9:	48 8b 50 18          	mov    0x18(%rax),%rdx
  6d9eed:	8b 45 c4             	mov    -0x3c(%rbp),%eax
  6d9ef0:	48 98                	cltq
  6d9ef2:	48 69 c0 88 1f 00 00 	imul   $0x1f88,%rax,%rax
  6d9ef9:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  6d9efd:	8b 80 30 01 00 00    	mov    0x130(%rax),%eax
  6d9f03:	89 45 c4             	mov    %eax,-0x3c(%rbp)
  6d9f06:	83 45 c0 10          	addl   $0x10,-0x40(%rbp)
  6d9f0a:	eb 58                	jmp    6d9f64

# relative-query-X-plus-neighbor

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006d9f0c:
  6d9f0c:	83 7d c0 0f          	cmpl   $0xf,-0x40(%rbp)
  6d9f10:	7e 52                	jle    6d9f64
  6d9f12:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6d9f16:	48 8b 50 18          	mov    0x18(%rax),%rdx
  6d9f1a:	8b 45 c4             	mov    -0x3c(%rbp),%eax
  6d9f1d:	48 98                	cltq
  6d9f1f:	48 69 c0 88 1f 00 00 	imul   $0x1f88,%rax,%rax
  6d9f26:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  6d9f2a:	8b 80 40 01 00 00    	mov    0x140(%rax),%eax
  6d9f30:	83 f8 ff             	cmp    $0xffffffff,%eax
  6d9f33:	75 0a                	jne    6d9f3f
  6d9f35:	b8 ff ff ff ff       	mov    $0xffffffff,%eax
  6d9f3a:	e9 17 01 00 00       	jmp    6da056
  6d9f3f:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6d9f43:	48 8b 50 18          	mov    0x18(%rax),%rdx
  6d9f47:	8b 45 c4             	mov    -0x3c(%rbp),%eax
  6d9f4a:	48 98                	cltq
  6d9f4c:	48 69 c0 88 1f 00 00 	imul   $0x1f88,%rax,%rax
  6d9f53:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  6d9f57:	8b 80 40 01 00 00    	mov    0x140(%rax),%eax
  6d9f5d:	89 45 c4             	mov    %eax,-0x3c(%rbp)
  6d9f60:	83 6d c0 10          	subl   $0x10,-0x40(%rbp)

# relative-query-Y-minus-neighbor

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006d9f64:
  6d9f64:	83 7d bc 00          	cmpl   $0x0,-0x44(%rbp)
  6d9f68:	79 54                	jns    6d9fbe
  6d9f6a:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6d9f6e:	48 8b 50 18          	mov    0x18(%rax),%rdx
  6d9f72:	8b 45 c4             	mov    -0x3c(%rbp),%eax
  6d9f75:	48 98                	cltq
  6d9f77:	48 69 c0 88 1f 00 00 	imul   $0x1f88,%rax,%rax
  6d9f7e:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  6d9f82:	8b 80 38 01 00 00    	mov    0x138(%rax),%eax
  6d9f88:	83 f8 ff             	cmp    $0xffffffff,%eax
  6d9f8b:	75 0a                	jne    6d9f97
  6d9f8d:	b8 ff ff ff ff       	mov    $0xffffffff,%eax
  6d9f92:	e9 bf 00 00 00       	jmp    6da056
  6d9f97:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6d9f9b:	48 8b 50 18          	mov    0x18(%rax),%rdx
  6d9f9f:	8b 45 c4             	mov    -0x3c(%rbp),%eax
  6d9fa2:	48 98                	cltq
  6d9fa4:	48 69 c0 88 1f 00 00 	imul   $0x1f88,%rax,%rax
  6d9fab:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  6d9faf:	8b 80 38 01 00 00    	mov    0x138(%rax),%eax
  6d9fb5:	89 45 c4             	mov    %eax,-0x3c(%rbp)
  6d9fb8:	83 45 bc 20          	addl   $0x20,-0x44(%rbp)
  6d9fbc:	eb 55                	jmp    6da013

# relative-query-Y-plus-neighbor-and-dynamic-consumer

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006d9fbe:
  6d9fbe:	83 7d bc 1f          	cmpl   $0x1f,-0x44(%rbp)
  6d9fc2:	7e 4f                	jle    6da013
  6d9fc4:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6d9fc8:	48 8b 50 18          	mov    0x18(%rax),%rdx
  6d9fcc:	8b 45 c4             	mov    -0x3c(%rbp),%eax
  6d9fcf:	48 98                	cltq
  6d9fd1:	48 69 c0 88 1f 00 00 	imul   $0x1f88,%rax,%rax
  6d9fd8:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  6d9fdc:	8b 80 28 01 00 00    	mov    0x128(%rax),%eax
  6d9fe2:	83 f8 ff             	cmp    $0xffffffff,%eax
  6d9fe5:	75 07                	jne    6d9fee
  6d9fe7:	b8 ff ff ff ff       	mov    $0xffffffff,%eax
  6d9fec:	eb 68                	jmp    6da056
  6d9fee:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6d9ff2:	48 8b 50 18          	mov    0x18(%rax),%rdx
  6d9ff6:	8b 45 c4             	mov    -0x3c(%rbp),%eax
  6d9ff9:	48 98                	cltq
  6d9ffb:	48 69 c0 88 1f 00 00 	imul   $0x1f88,%rax,%rax
  6da002:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  6da006:	8b 80 28 01 00 00    	mov    0x128(%rax),%eax
  6da00c:	89 45 c4             	mov    %eax,-0x3c(%rbp)
  6da00f:	83 6d bc 20          	subl   $0x20,-0x44(%rbp)
  6da013:	8b 45 b8             	mov    -0x48(%rbp),%eax
  6da016:	c1 f8 0a             	sar    $0xa,%eax
  6da019:	89 45 e8             	mov    %eax,-0x18(%rbp)
  6da01c:	8b 45 b4             	mov    -0x4c(%rbp),%eax
  6da01f:	c1 f8 0a             	sar    $0xa,%eax
  6da022:	89 45 ec             	mov    %eax,-0x14(%rbp)
  6da025:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6da029:	48 8b 50 18          	mov    0x18(%rax),%rdx
  6da02d:	8b 45 c4             	mov    -0x3c(%rbp),%eax
  6da030:	48 98                	cltq
  6da032:	48 69 c0 88 1f 00 00 	imul   $0x1f88,%rax,%rax
  6da039:	48 8d 1c 02          	lea    (%rdx,%rax,1),%rbx
  6da03d:	8b 75 ec             	mov    -0x14(%rbp),%esi
  6da040:	8b 4d e8             	mov    -0x18(%rbp),%ecx
  6da043:	8b 55 bc             	mov    -0x44(%rbp),%edx
  6da046:	8b 45 c0             	mov    -0x40(%rbp),%eax
  6da049:	41 89 f0             	mov    %esi,%r8d
  6da04c:	89 c6                	mov    %eax,%esi
  6da04e:	48 89 df             	mov    %rbx,%rdi
  6da051:	e8 c6 56 ff ff       	call   6cf71c
  6da056:	48 83 c4 48          	add    $0x48,%rsp
  6da05a:	5b                   	pop    %rbx
  6da05b:	c9                   	leave
  6da05c:	c3                   	ret

# region-state-initializer-tail

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006cdd55:
  6cdd55:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  6cdd59:	48 05 70 09 00 00    	add    $0x970,%rax
  6cdd5f:	ba 00 08 00 00       	mov    $0x800,%edx
  6cdd64:	be 00 00 00 00       	mov    $0x0,%esi
  6cdd69:	48 89 c7             	mov    %rax,%rdi
  6cdd6c:	e8 f7 d4 d7 ff       	call   44b268
  6cdd71:	c9                   	leave
  6cdd72:	c3                   	ret
