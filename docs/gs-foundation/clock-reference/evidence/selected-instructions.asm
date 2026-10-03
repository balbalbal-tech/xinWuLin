# default-frame-rate-write

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000004b0005:
  4b0005:	48 8b 05 bc e4 9d 01 	mov    0x19de4bc(%rip),%rax        # 1e8e4c8
  4b000c:	c7 80 08 ef 12 00 12 	movl   $0x12,0x12ef08(%rax)
  4b0013:	00 00 00 

# original-frame-gate

<input>:     file format elf64-x86-64


Disassembly of section .text:

000000000067b2e5:
  67b2e5:	55                   	push   %rbp
  67b2e6:	48 89 e5             	mov    %rsp,%rbp
  67b2e9:	53                   	push   %rbx
  67b2ea:	48 83 ec 58          	sub    $0x58,%rsp
  67b2ee:	89 7d dc             	mov    %edi,-0x24(%rbp)
  67b2f1:	c7 45 e0 00 00 00 00 	movl   $0x0,-0x20(%rbp)
  67b2f8:	48 8b 05 c9 31 81 01 	mov    0x18131c9(%rip),%rax        # 1e8e4c8
  67b2ff:	8b 50 1c             	mov    0x1c(%rax),%edx
  67b302:	48 8b 05 bf 31 81 01 	mov    0x18131bf(%rip),%rax        # 1e8e4c8
  67b309:	8b 40 20             	mov    0x20(%rax),%eax
  67b30c:	89 d1                	mov    %edx,%ecx
  67b30e:	29 c1                	sub    %eax,%ecx
  67b310:	89 c8                	mov    %ecx,%eax
  67b312:	69 d0 e8 03 00 00    	imul   $0x3e8,%eax,%edx
  67b318:	48 8b 05 a9 31 81 01 	mov    0x18131a9(%rip),%rax        # 1e8e4c8
  67b31f:	8b 80 08 ef 12 00    	mov    0x12ef08(%rax),%eax
  67b325:	0f af 45 dc          	imul   -0x24(%rbp),%eax
  67b329:	89 d1                	mov    %edx,%ecx
  67b32b:	29 c1                	sub    %eax,%ecx
  67b32d:	89 c8                	mov    %ecx,%eax
  67b32f:	85 c0                	test   %eax,%eax
  67b331:	7f 0a                	jg     67b33d
  67b333:	b8 01 00 00 00       	mov    $0x1,%eax
  67b338:	e9 fd 00 00 00       	jmp    67b43a
  67b33d:	e8 96 fa dc ff       	call   44add8
  67b342:	89 45 e4             	mov    %eax,-0x1c(%rbp)
  67b345:	8b 05 a5 f7 02 02    	mov    0x202f7a5(%rip),%eax        # 26aaaf0
  67b34b:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  67b34e:	89 d1                	mov    %edx,%ecx
  67b350:	29 c1                	sub    %eax,%ecx
  67b352:	89 c8                	mov    %ecx,%eax
  67b354:	89 45 e8             	mov    %eax,-0x18(%rbp)
  67b357:	8b 05 97 f7 02 02    	mov    0x202f797(%rip),%eax        # 26aaaf4
  67b35d:	8b 55 dc             	mov    -0x24(%rbp),%edx
  67b360:	89 d1                	mov    %edx,%ecx
  67b362:	29 c1                	sub    %eax,%ecx
  67b364:	89 c8                	mov    %ecx,%eax
  67b366:	89 45 ec             	mov    %eax,-0x14(%rbp)
  67b369:	81 7d e8 3f 42 0f 00 	cmpl   $0xf423f,-0x18(%rbp)
  67b370:	0f 86 af 00 00 00    	jbe    67b425
  67b376:	8b 05 74 f7 02 02    	mov    0x202f774(%rip),%eax        # 26aaaf0
  67b37c:	85 c0                	test   %eax,%eax
  67b37e:	0f 84 a1 00 00 00    	je     67b425
  67b384:	48 8b 05 3d 31 81 01 	mov    0x181313d(%rip),%rax        # 1e8e4c8
  67b38b:	8b 50 1c             	mov    0x1c(%rax),%edx
  67b38e:	48 8b 05 33 31 81 01 	mov    0x1813133(%rip),%rax        # 1e8e4c8
  67b395:	8b 40 20             	mov    0x20(%rax),%eax
  67b398:	89 d1                	mov    %edx,%ecx
  67b39a:	29 c1                	sub    %eax,%ecx
  67b39c:	89 c8                	mov    %ecx,%eax
  67b39e:	69 d0 e8 03 00 00    	imul   $0x3e8,%eax,%edx
  67b3a4:	48 8b 05 1d 31 81 01 	mov    0x181311d(%rip),%rax        # 1e8e4c8
  67b3ab:	8b 80 08 ef 12 00    	mov    0x12ef08(%rax),%eax
  67b3b1:	0f af 45 dc          	imul   -0x24(%rbp),%eax
  67b3b5:	89 d7                	mov    %edx,%edi
  67b3b7:	29 c7                	sub    %eax,%edi
  67b3b9:	48 8b 05 08 31 81 01 	mov    0x1813108(%rip),%rax        # 1e8e4c8
  67b3c0:	8b 90 08 ef 12 00    	mov    0x12ef08(%rax),%edx
  67b3c6:	48 8b 05 fb 30 81 01 	mov    0x18130fb(%rip),%rax        # 1e8e4c8
  67b3cd:	8b 70 20             	mov    0x20(%rax),%esi
  67b3d0:	48 8b 05 f1 30 81 01 	mov    0x18130f1(%rip),%rax        # 1e8e4c8
  67b3d7:	8b 58 1c             	mov    0x1c(%rax),%ebx
  67b3da:	8b 45 dc             	mov    -0x24(%rbp),%eax
  67b3dd:	8b 4d ec             	mov    -0x14(%rbp),%ecx
  67b3e0:	89 4c 24 20          	mov    %ecx,0x20(%rsp)
  67b3e4:	8b 4d e8             	mov    -0x18(%rbp),%ecx
  67b3e7:	89 4c 24 18          	mov    %ecx,0x18(%rsp)
  67b3eb:	8b 4d e4             	mov    -0x1c(%rbp),%ecx
  67b3ee:	89 4c 24 10          	mov    %ecx,0x10(%rsp)
  67b3f2:	89 7c 24 08          	mov    %edi,0x8(%rsp)
  67b3f6:	89 14 24             	mov    %edx,(%rsp)
  67b3f9:	41 89 f1             	mov    %esi,%r9d
  67b3fc:	41 89 d8             	mov    %ebx,%r8d
  67b3ff:	89 c1                	mov    %eax,%ecx
  67b401:	48 8d 15 d8 41 d3 00 	lea    0xd341d8(%rip),%rdx        # 13af5e0
  67b408:	48 8d 35 f9 25 d3 00 	lea    0xd325f9(%rip),%rsi        # 13ada08
  67b40f:	bf 04 00 00 00       	mov    $0x4,%edi
  67b414:	b8 00 00 00 00       	mov    $0x0,%eax
  67b419:	e8 7e 4e 8e 00       	call   f6029c
  67b41e:	c7 45 e0 01 00 00 00 	movl   $0x1,-0x20(%rbp)
  67b425:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  67b428:	89 05 c2 f6 02 02    	mov    %eax,0x202f6c2(%rip)        # 26aaaf0
  67b42e:	8b 45 dc             	mov    -0x24(%rbp),%eax
  67b431:	89 05 bd f6 02 02    	mov    %eax,0x202f6bd(%rip)        # 26aaaf4
  67b437:	8b 45 e0             	mov    -0x20(%rbp),%eax
  67b43a:	48 83 c4 58          	add    $0x58,%rsp
  67b43e:	5b                   	pop    %rbx
  67b43f:	c9                   	leave
  67b440:	c3                   	ret

# Breathe-read-timer-and-gate

<input>:     file format elf64-x86-64


Disassembly of section .text:

000000000067b456:
  67b456:	48 8b 05 6b 30 81 01 	mov    0x181306b(%rip),%rax        # 1e8e4c8
  67b45d:	48 8d b8 b8 a9 12 00 	lea    0x12a9b8(%rax),%rdi
  67b464:	e8 35 75 8e 00       	call   f6299e
  67b469:	89 45 c4             	mov    %eax,-0x3c(%rbp)
  67b46c:	8b 45 c4             	mov    -0x3c(%rbp),%eax
  67b46f:	89 c7                	mov    %eax,%edi
  67b471:	e8 6f fe ff ff       	call   67b2e5
  67b476:	85 c0                	test   %eax,%eax
  67b478:	0f 95 c0             	setne  %al
  67b47b:	84 c0                	test   %al,%al
  67b47d:	0f 84 92 03 00 00    	je     67b815

# accepted-frame-prefix-through-statistics-reset

<input>:     file format elf64-x86-64


Disassembly of section .text:

000000000067b4ad:
  67b4ad:	e8 26 f9 dc ff       	call   44add8
  67b4b2:	89 45 c8             	mov    %eax,-0x38(%rbp)
  67b4b5:	48 8b 45 90          	mov    -0x70(%rbp),%rax
  67b4b9:	c7 00 00 00 00 00    	movl   $0x0,(%rax)
  67b4bf:	48 8b 05 02 30 81 01 	mov    0x1813002(%rip),%rax        # 1e8e4c8
  67b4c6:	8b 40 1c             	mov    0x1c(%rax),%eax
  67b4c9:	8d 50 01             	lea    0x1(%rax),%edx
  67b4cc:	48 8b 05 f5 2f 81 01 	mov    0x1812ff5(%rip),%rax        # 1e8e4c8
  67b4d3:	89 50 1c             	mov    %edx,0x1c(%rax)
  67b4d6:	48 8b 05 eb 2f 81 01 	mov    0x1812feb(%rip),%rax        # 1e8e4c8
  67b4dd:	8b 48 1c             	mov    0x1c(%rax),%ecx
  67b4e0:	ba c3 9c e8 50       	mov    $0x50e89cc3,%edx
  67b4e5:	89 c8                	mov    %ecx,%eax
  67b4e7:	f7 ea                	imul   %edx
  67b4e9:	c1 fa 0a             	sar    $0xa,%edx
  67b4ec:	89 c8                	mov    %ecx,%eax
  67b4ee:	c1 f8 1f             	sar    $0x1f,%eax
  67b4f1:	89 d3                	mov    %edx,%ebx
  67b4f3:	29 c3                	sub    %eax,%ebx
  67b4f5:	89 d8                	mov    %ebx,%eax
  67b4f7:	69 c0 a8 0c 00 00    	imul   $0xca8,%eax,%eax
  67b4fd:	89 ca                	mov    %ecx,%edx
  67b4ff:	29 c2                	sub    %eax,%edx
  67b501:	89 d0                	mov    %edx,%eax
  67b503:	85 c0                	test   %eax,%eax
  67b505:	75 22                	jne    67b529
  67b507:	48 8b 05 ba 2f 81 01 	mov    0x1812fba(%rip),%rax        # 1e8e4c8
  67b50e:	8b 40 1c             	mov    0x1c(%rax),%eax
  67b511:	89 c2                	mov    %eax,%edx
  67b513:	48 8d 35 93 25 d3 00 	lea    0xd32593(%rip),%rsi        # 13adaad
  67b51a:	bf 06 00 00 00       	mov    $0x6,%edi
  67b51f:	b8 00 00 00 00       	mov    $0x0,%eax
  67b524:	e8 73 4d 8e 00       	call   f6029c
  67b529:	8b 45 c4             	mov    -0x3c(%rbp),%eax
  67b52c:	89 45 cc             	mov    %eax,-0x34(%rbp)
  67b52f:	e8 a4 f8 dc ff       	call   44add8
  67b534:	89 45 d0             	mov    %eax,-0x30(%rbp)
  67b537:	8b 05 a3 f5 02 02    	mov    0x202f5a3(%rip),%eax        # 26aaae0
  67b53d:	8b 55 cc             	mov    -0x34(%rbp),%edx
  67b540:	89 d1                	mov    %edx,%ecx
  67b542:	29 c1                	sub    %eax,%ecx
  67b544:	89 c8                	mov    %ecx,%eax
  67b546:	89 45 d4             	mov    %eax,-0x2c(%rbp)
  67b549:	8b 05 95 f5 02 02    	mov    0x202f595(%rip),%eax        # 26aaae4
  67b54f:	8b 55 d0             	mov    -0x30(%rbp),%edx
  67b552:	89 d3                	mov    %edx,%ebx
  67b554:	29 c3                	sub    %eax,%ebx
  67b556:	89 d8                	mov    %ebx,%eax
  67b558:	89 45 d8             	mov    %eax,-0x28(%rbp)
  67b55b:	8b 45 cc             	mov    -0x34(%rbp),%eax
  67b55e:	89 05 7c f5 02 02    	mov    %eax,0x202f57c(%rip)        # 26aaae0
  67b564:	8b 45 d0             	mov    -0x30(%rbp),%eax
  67b567:	89 05 77 f5 02 02    	mov    %eax,0x202f577(%rip)        # 26aaae4
  67b56d:	48 8b 05 54 2f 81 01 	mov    0x1812f54(%rip),%rax        # 1e8e4c8
  67b574:	8b 50 1c             	mov    0x1c(%rax),%edx
  67b577:	48 8b 05 4a 2f 81 01 	mov    0x1812f4a(%rip),%rax        # 1e8e4c8
  67b57e:	8b 40 18             	mov    0x18(%rax),%eax
  67b581:	89 d1                	mov    %edx,%ecx
  67b583:	29 c1                	sub    %eax,%ecx
  67b585:	89 c8                	mov    %ecx,%eax
  67b587:	3d b3 00 00 00       	cmp    $0xb3,%eax
  67b58c:	0f 8e 9b 00 00 00    	jle    67b62d
  67b592:	48 8b 05 2f 2f 81 01 	mov    0x1812f2f(%rip),%rax        # 1e8e4c8
  67b599:	8b 50 1c             	mov    0x1c(%rax),%edx
  67b59c:	48 8b 05 25 2f 81 01 	mov    0x1812f25(%rip),%rax        # 1e8e4c8
  67b5a3:	8b 40 18             	mov    0x18(%rax),%eax
  67b5a6:	89 d3                	mov    %edx,%ebx
  67b5a8:	29 c3                	sub    %eax,%ebx
  67b5aa:	89 d8                	mov    %ebx,%eax
  67b5ac:	69 c0 e8 03 00 00    	imul   $0x3e8,%eax,%eax
  67b5b2:	48 8b 15 0f 2f 81 01 	mov    0x1812f0f(%rip),%rdx        # 1e8e4c8
  67b5b9:	8b 52 14             	mov    0x14(%rdx),%edx
  67b5bc:	8b 4d c4             	mov    -0x3c(%rbp),%ecx
  67b5bf:	89 cb                	mov    %ecx,%ebx
  67b5c1:	29 d3                	sub    %edx,%ebx
  67b5c3:	89 da                	mov    %ebx,%edx
  67b5c5:	89 55 8c             	mov    %edx,-0x74(%rbp)
  67b5c8:	89 c2                	mov    %eax,%edx
  67b5ca:	c1 fa 1f             	sar    $0x1f,%edx
  67b5cd:	f7 7d 8c             	idivl  -0x74(%rbp)
  67b5d0:	89 c2                	mov    %eax,%edx
  67b5d2:	48 8b 05 ef 2e 81 01 	mov    0x1812eef(%rip),%rax        # 1e8e4c8
  67b5d9:	89 90 04 ef 12 00    	mov    %edx,0x12ef04(%rax)
  67b5df:	48 8b 05 e2 2e 81 01 	mov    0x1812ee2(%rip),%rax        # 1e8e4c8
  67b5e6:	8b 50 1c             	mov    0x1c(%rax),%edx
  67b5e9:	48 8b 05 d8 2e 81 01 	mov    0x1812ed8(%rip),%rax        # 1e8e4c8
  67b5f0:	89 50 18             	mov    %edx,0x18(%rax)
  67b5f3:	8b 55 c4             	mov    -0x3c(%rbp),%edx
  67b5f6:	48 8b 05 cb 2e 81 01 	mov    0x1812ecb(%rip),%rax        # 1e8e4c8
  67b5fd:	89 50 14             	mov    %edx,0x14(%rax)
  67b600:	48 8b 05 c1 2e 81 01 	mov    0x1812ec1(%rip),%rax        # 1e8e4c8
  67b607:	8b 50 1c             	mov    0x1c(%rax),%edx
  67b60a:	48 8b 05 b7 2e 81 01 	mov    0x1812eb7(%rip),%rax        # 1e8e4c8
  67b611:	8b 40 20             	mov    0x20(%rax),%eax
  67b614:	89 d1                	mov    %edx,%ecx
  67b616:	29 c1                	sub    %eax,%ecx
  67b618:	89 c8                	mov    %ecx,%eax
  67b61a:	3d 1f fd 00 00       	cmp    $0xfd1f,%eax
  67b61f:	7e 0c                	jle    67b62d
  67b621:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  67b625:	48 89 c7             	mov    %rax,%rdi
  67b628:	e8 37 29 00 00       	call   67df64

# baseline-reset-function

<input>:     file format elf64-x86-64


Disassembly of section .text:

000000000067df64:
  67df64:	55                   	push   %rbp
  67df65:	48 89 e5             	mov    %rsp,%rbp
  67df68:	48 83 ec 10          	sub    $0x10,%rsp
  67df6c:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  67df70:	48 8b 05 51 05 81 01 	mov    0x1810551(%rip),%rax        # 1e8e4c8
  67df77:	8b 50 1c             	mov    0x1c(%rax),%edx
  67df7a:	48 8b 05 47 05 81 01 	mov    0x1810547(%rip),%rax        # 1e8e4c8
  67df81:	89 50 20             	mov    %edx,0x20(%rax)
  67df84:	48 8b 05 3d 05 81 01 	mov    0x181053d(%rip),%rax        # 1e8e4c8
  67df8b:	c7 40 14 00 00 00 00 	movl   $0x0,0x14(%rax)
  67df92:	48 8b 05 2f 05 81 01 	mov    0x181052f(%rip),%rax        # 1e8e4c8
  67df99:	48 8d b8 b8 a9 12 00 	lea    0x12a9b8(%rax),%rdi
  67dfa0:	e8 d5 49 8e 00       	call   f6297a
  67dfa5:	48 8b 05 1c 05 81 01 	mov    0x181051c(%rip),%rax        # 1e8e4c8
  67dfac:	48 8d b8 b8 a9 12 00 	lea    0x12a9b8(%rax),%rdi
  67dfb3:	e8 a2 49 8e 00       	call   f6295a
  67dfb8:	c9                   	leave
  67dfb9:	c3                   	ret

# timer-start-stop-read

<input>:     file format elf64-x86-64


Disassembly of section .text:

0000000000f6295a:
  f6295a:	55                   	push   %rbp
  f6295b:	48 89 e5             	mov    %rsp,%rbp
  f6295e:	48 83 ec 10          	sub    $0x10,%rsp
  f62962:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  f62966:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  f6296a:	be 00 00 00 00       	mov    $0x0,%esi
  f6296f:	48 89 c7             	mov    %rax,%rdi
  f62972:	e8 d1 8b 4e ff       	call   44b548
  f62977:	c9                   	leave
  f62978:	c3                   	ret
  f62979:	90                   	nop
  f6297a:	55                   	push   %rbp
  f6297b:	48 89 e5             	mov    %rsp,%rbp
  f6297e:	48 83 ec 10          	sub    $0x10,%rsp
  f62982:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  f62986:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  f6298a:	48 83 c0 10          	add    $0x10,%rax
  f6298e:	be 00 00 00 00       	mov    $0x0,%esi
  f62993:	48 89 c7             	mov    %rax,%rdi
  f62996:	e8 ad 8b 4e ff       	call   44b548
  f6299b:	c9                   	leave
  f6299c:	c3                   	ret
  f6299d:	90                   	nop
  f6299e:	55                   	push   %rbp
  f6299f:	48 89 e5             	mov    %rsp,%rbp
  f629a2:	53                   	push   %rbx
  f629a3:	48 83 ec 28          	sub    $0x28,%rsp
  f629a7:	48 89 7d d8          	mov    %rdi,-0x28(%rbp)
  f629ab:	48 8d 45 e0          	lea    -0x20(%rbp),%rax
  f629af:	be 00 00 00 00       	mov    $0x0,%esi
  f629b4:	48 89 c7             	mov    %rax,%rdi
  f629b7:	e8 8c 8b 4e ff       	call   44b548
  f629bc:	48 8b 55 e0          	mov    -0x20(%rbp),%rdx
  f629c0:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  f629c4:	48 8b 00             	mov    (%rax),%rax
  f629c7:	48 89 d1             	mov    %rdx,%rcx
  f629ca:	48 29 c1             	sub    %rax,%rcx
  f629cd:	48 89 c8             	mov    %rcx,%rax
  f629d0:	69 d8 e8 03 00 00    	imul   $0x3e8,%eax,%ebx
  f629d6:	48 8b 4d e8          	mov    -0x18(%rbp),%rcx
  f629da:	48 ba cf f7 53 e3 a5 	movabs $0x20c49ba5e353f7cf,%rdx
  f629e1:	9b c4 20 
  f629e4:	48 89 c8             	mov    %rcx,%rax
  f629e7:	48 f7 ea             	imul   %rdx
  f629ea:	48 c1 fa 07          	sar    $0x7,%rdx
  f629ee:	48 89 c8             	mov    %rcx,%rax
  f629f1:	48 c1 f8 3f          	sar    $0x3f,%rax
  f629f5:	48 89 d1             	mov    %rdx,%rcx
  f629f8:	48 29 c1             	sub    %rax,%rcx
  f629fb:	48 89 c8             	mov    %rcx,%rax
  f629fe:	8d 04 03             	lea    (%rbx,%rax,1),%eax
  f62a01:	48 83 c4 28          	add    $0x28,%rsp
  f62a05:	5b                   	pop    %rbx
  f62a06:	c9                   	leave
  f62a07:	c3                   	ret

# clock-PLT

<input>:     file format elf64-x86-64


Disassembly of section .plt:

000000000044add8:
  44add8:	ff 25 b2 37 a4 01    	jmp    *0x1a437b2(%rip)        # 1e8e590
  44adde:	68 03 00 00 00       	push   $0x3
  44ade3:	e9 b0 ff ff ff       	jmp    44ad98

# gettimeofday-PLT

<input>:     file format elf64-x86-64


Disassembly of section .plt:

000000000044b548:
  44b548:	ff 25 fa 33 a4 01    	jmp    *0x1a433fa(%rip)        # 1e8e948
  44b54e:	68 7a 00 00 00       	push   $0x7a
  44b553:	e9 40 f8 ff ff       	jmp    44ad98
