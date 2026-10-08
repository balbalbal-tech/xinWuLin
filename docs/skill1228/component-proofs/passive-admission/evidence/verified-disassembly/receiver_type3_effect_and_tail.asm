
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000005b52a9 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x839db>:
  5b52a9:	48 8b 85 78 ff ff ff 	mov    -0x88(%rbp),%rax
  5b52b0:	48 89 c7             	mov    %rax,%rdi
  5b52b3:	e8 36 4c f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b52b8:	85 c0                	test   %eax,%eax
  5b52ba:	74 11                	je     5b52cd <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x839ff>
  5b52bc:	48 8b 85 78 ff ff ff 	mov    -0x88(%rbp),%rax
  5b52c3:	48 89 c7             	mov    %rax,%rdi
  5b52c6:	e8 c9 a8 04 00       	call   5ffb94 <BinSTree<KItemDropRateNode>::~BinSTree()@@Base+0x600>
  5b52cb:	eb 0f                	jmp    5b52dc <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83a0e>
  5b52cd:	48 8b 85 78 ff ff ff 	mov    -0x88(%rbp),%rax
  5b52d4:	48 89 c7             	mov    %rax,%rdi
  5b52d7:	e8 20 94 01 00       	call   5ce6fc <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x9ce2e>
  5b52dc:	48 89 45 80          	mov    %rax,-0x80(%rbp)
  5b52e0:	48 83 7d 80 00       	cmpq   $0x0,-0x80(%rbp)
  5b52e5:	74 40                	je     5b5327 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83a59>
  5b52e7:	48 8b b5 58 ff ff ff 	mov    -0xa8(%rbp),%rsi
  5b52ee:	48 8b 8d 78 ff ff ff 	mov    -0x88(%rbp),%rcx
  5b52f5:	8b 95 4c ff ff ff    	mov    -0xb4(%rbp),%edx
  5b52fb:	8b 9d 50 ff ff ff    	mov    -0xb0(%rbp),%ebx
  5b5301:	48 8b 45 80          	mov    -0x80(%rbp),%rax
  5b5305:	c7 44 24 08 ff ff ff 	movl   $0xffffffff,0x8(%rsp)
  5b530c:	ff 
  5b530d:	c7 04 24 ff ff ff ff 	movl   $0xffffffff,(%rsp)
  5b5314:	41 b9 09 00 00 00    	mov    $0x9,%r9d
  5b531a:	49 89 f0             	mov    %rsi,%r8
  5b531d:	89 de                	mov    %ebx,%esi
  5b531f:	48 89 c7             	mov    %rax,%rdi
  5b5322:	e8 8b b0 f2 ff       	call   4e03b2 <KNpcTemplate::~KNpcTemplate()@@Base+0x7c08>
  5b5327:	44 0f b6 85 40 ff ff 	movzbl -0xc0(%rbp),%r8d
  5b532e:	ff 
  5b532f:	8b bd 44 ff ff ff    	mov    -0xbc(%rbp),%edi
  5b5335:	8b 8d 4c ff ff ff    	mov    -0xb4(%rbp),%ecx
  5b533b:	8b 95 50 ff ff ff    	mov    -0xb0(%rbp),%edx
  5b5341:	8b 9d 54 ff ff ff    	mov    -0xac(%rbp),%ebx
  5b5347:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b534e:	8b 75 28             	mov    0x28(%rbp),%esi
  5b5351:	89 34 24             	mov    %esi,(%rsp)
  5b5354:	45 89 c1             	mov    %r8d,%r9d
  5b5357:	41 89 f8             	mov    %edi,%r8d
  5b535a:	89 de                	mov    %ebx,%esi
  5b535c:	48 89 c7             	mov    %rax,%rdi
  5b535f:	e8 98 0a 00 00       	call   5b5dfc <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x8452e>
  5b5364:	83 7d 18 00          	cmpl   $0x0,0x18(%rbp)
  5b5368:	7e 4c                	jle    5b53b6 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83ae8>
  5b536a:	81 7d 18 ff ff 00 00 	cmpl   $0xffff,0x18(%rbp)
  5b5371:	7f 43                	jg     5b53b6 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83ae8>
  5b5373:	83 7d 20 00          	cmpl   $0x0,0x20(%rbp)
  5b5377:	7e 3d                	jle    5b53b6 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83ae8>
  5b5379:	83 7d 20 14          	cmpl   $0x14,0x20(%rbp)
  5b537d:	7f 37                	jg     5b53b6 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83ae8>
  5b537f:	44 0f b6 85 40 ff ff 	movzbl -0xc0(%rbp),%r8d
  5b5386:	ff 
  5b5387:	8b bd 44 ff ff ff    	mov    -0xbc(%rbp),%edi
  5b538d:	8b 4d 20             	mov    0x20(%rbp),%ecx
  5b5390:	8b 55 18             	mov    0x18(%rbp),%edx
  5b5393:	8b 9d 54 ff ff ff    	mov    -0xac(%rbp),%ebx
  5b5399:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b53a0:	8b 75 28             	mov    0x28(%rbp),%esi
  5b53a3:	89 34 24             	mov    %esi,(%rsp)
  5b53a6:	45 89 c1             	mov    %r8d,%r9d
  5b53a9:	41 89 f8             	mov    %edi,%r8d
  5b53ac:	89 de                	mov    %ebx,%esi
  5b53ae:	48 89 c7             	mov    %rax,%rdi
  5b53b1:	e8 46 0a 00 00       	call   5b5dfc <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x8452e>
  5b53b6:	48 83 7d 80 00       	cmpq   $0x0,-0x80(%rbp)
  5b53bb:	74 40                	je     5b53fd <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83b2f>
  5b53bd:	48 8b b5 58 ff ff ff 	mov    -0xa8(%rbp),%rsi
  5b53c4:	48 8b 8d 78 ff ff ff 	mov    -0x88(%rbp),%rcx
  5b53cb:	8b 95 4c ff ff ff    	mov    -0xb4(%rbp),%edx
  5b53d1:	8b 9d 50 ff ff ff    	mov    -0xb0(%rbp),%ebx
  5b53d7:	48 8b 45 80          	mov    -0x80(%rbp),%rax
  5b53db:	c7 44 24 08 ff ff ff 	movl   $0xffffffff,0x8(%rsp)
  5b53e2:	ff 
  5b53e3:	c7 04 24 ff ff ff ff 	movl   $0xffffffff,(%rsp)
  5b53ea:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  5b53f0:	49 89 f0             	mov    %rsi,%r8
  5b53f3:	89 de                	mov    %ebx,%esi
  5b53f5:	48 89 c7             	mov    %rax,%rdi
  5b53f8:	e8 b5 af f2 ff       	call   4e03b2 <KNpcTemplate::~KNpcTemplate()@@Base+0x7c08>
  5b53fd:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b5404:	48 89 c7             	mov    %rax,%rdi
  5b5407:	e8 e2 4a f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b540c:	85 c0                	test   %eax,%eax
  5b540e:	74 11                	je     5b5421 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83b53>
  5b5410:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b5417:	48 89 c7             	mov    %rax,%rdi
  5b541a:	e8 75 a7 04 00       	call   5ffb94 <BinSTree<KItemDropRateNode>::~BinSTree()@@Base+0x600>
  5b541f:	eb 0f                	jmp    5b5430 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83b62>
  5b5421:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b5428:	48 89 c7             	mov    %rax,%rdi
  5b542b:	e8 cc 92 01 00       	call   5ce6fc <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x9ce2e>
  5b5430:	48 89 45 80          	mov    %rax,-0x80(%rbp)
  5b5434:	48 83 7d 80 00       	cmpq   $0x0,-0x80(%rbp)
  5b5439:	0f 84 68 01 00 00    	je     5b55a7 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83cd9>
  5b543f:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b5446:	be 07 00 00 00       	mov    $0x7,%esi
  5b544b:	48 89 c7             	mov    %rax,%rdi
  5b544e:	e8 b3 f4 f1 ff       	call   4d4906 <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x1588c>
  5b5453:	85 c0                	test   %eax,%eax
  5b5455:	74 17                	je     5b546e <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83ba0>
  5b5457:	48 8b 85 78 ff ff ff 	mov    -0x88(%rbp),%rax
  5b545e:	48 3b 85 58 ff ff ff 	cmp    -0xa8(%rbp),%rax
  5b5465:	74 07                	je     5b546e <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83ba0>
  5b5467:	b8 01 00 00 00       	mov    $0x1,%eax
  5b546c:	eb 05                	jmp    5b5473 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83ba5>
  5b546e:	b8 00 00 00 00       	mov    $0x0,%eax
  5b5473:	84 c0                	test   %al,%al
  5b5475:	0f 84 dc 00 00 00    	je     5b5557 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83c89>
  5b547b:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b5482:	48 89 c7             	mov    %rax,%rdi
  5b5485:	e8 6e 20 02 00       	call   5d74f8 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa5c2a>
  5b548a:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  5b548e:	48 83 7d e0 00       	cmpq   $0x0,-0x20(%rbp)
  5b5493:	0f 84 be 00 00 00    	je     5b5557 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83c89>
  5b5499:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b54a0:	0f b7 80 88 13 00 00 	movzwl 0x1388(%rax),%eax
  5b54a7:	98                   	cwtl
  5b54a8:	89 45 ec             	mov    %eax,-0x14(%rbp)
  5b54ab:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b54b2:	0f b6 80 a0 13 00 00 	movzbl 0x13a0(%rax),%eax
  5b54b9:	3c 01                	cmp    $0x1,%al
  5b54bb:	75 21                	jne    5b54de <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83c10>
  5b54bd:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  5b54c1:	48 8b 00             	mov    (%rax),%rax
  5b54c4:	48 83 c0 10          	add    $0x10,%rax
  5b54c8:	48 8b 00             	mov    (%rax),%rax
  5b54cb:	48 8b 55 e0          	mov    -0x20(%rbp),%rdx
  5b54cf:	be 16 00 00 00       	mov    $0x16,%esi
  5b54d4:	48 89 d7             	mov    %rdx,%rdi
  5b54d7:	ff d0                	call   *%rax
  5b54d9:	89 45 ec             	mov    %eax,-0x14(%rbp)
  5b54dc:	eb 31                	jmp    5b550f <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83c41>
  5b54de:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b54e5:	0f b6 80 a0 13 00 00 	movzbl 0x13a0(%rax),%eax
  5b54ec:	3c 02                	cmp    $0x2,%al
  5b54ee:	75 1f                	jne    5b550f <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83c41>
  5b54f0:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  5b54f4:	48 8b 00             	mov    (%rax),%rax
  5b54f7:	48 83 c0 10          	add    $0x10,%rax
  5b54fb:	48 8b 00             	mov    (%rax),%rax
  5b54fe:	48 8b 55 e0          	mov    -0x20(%rbp),%rdx
  5b5502:	be 17 00 00 00       	mov    $0x17,%esi
  5b5507:	48 89 d7             	mov    %rdx,%rdi
  5b550a:	ff d0                	call   *%rax
  5b550c:	89 45 ec             	mov    %eax,-0x14(%rbp)
  5b550f:	48 8b 85 58 ff ff ff 	mov    -0xa8(%rbp),%rax
  5b5516:	0f b6 80 8a 13 00 00 	movzbl 0x138a(%rax),%eax
  5b551d:	0f be d0             	movsbl %al,%edx
  5b5520:	48 8b b5 78 ff ff ff 	mov    -0x88(%rbp),%rsi
  5b5527:	48 8b 8d 58 ff ff ff 	mov    -0xa8(%rbp),%rcx
  5b552e:	8b 5d ec             	mov    -0x14(%rbp),%ebx
  5b5531:	48 8b 45 80          	mov    -0x80(%rbp),%rax
  5b5535:	c7 44 24 08 ff ff ff 	movl   $0xffffffff,0x8(%rsp)
  5b553c:	ff 
  5b553d:	c7 04 24 ff ff ff ff 	movl   $0xffffffff,(%rsp)
  5b5544:	41 b9 06 00 00 00    	mov    $0x6,%r9d
  5b554a:	49 89 f0             	mov    %rsi,%r8
  5b554d:	89 de                	mov    %ebx,%esi
  5b554f:	48 89 c7             	mov    %rax,%rdi
  5b5552:	e8 5b ae f2 ff       	call   4e03b2 <KNpcTemplate::~KNpcTemplate()@@Base+0x7c08>
  5b5557:	48 8b 85 78 ff ff ff 	mov    -0x88(%rbp),%rax
  5b555e:	48 3b 85 58 ff ff ff 	cmp    -0xa8(%rbp),%rax
  5b5565:	74 40                	je     5b55a7 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x83cd9>
  5b5567:	48 8b b5 78 ff ff ff 	mov    -0x88(%rbp),%rsi
  5b556e:	48 8b 8d 58 ff ff ff 	mov    -0xa8(%rbp),%rcx
  5b5575:	8b 95 4c ff ff ff    	mov    -0xb4(%rbp),%edx
  5b557b:	8b 9d 50 ff ff ff    	mov    -0xb0(%rbp),%ebx
  5b5581:	48 8b 45 80          	mov    -0x80(%rbp),%rax
  5b5585:	c7 44 24 08 ff ff ff 	movl   $0xffffffff,0x8(%rsp)
  5b558c:	ff 
  5b558d:	c7 04 24 ff ff ff ff 	movl   $0xffffffff,(%rsp)
  5b5594:	41 b9 07 00 00 00    	mov    $0x7,%r9d
  5b559a:	49 89 f0             	mov    %rsi,%r8
  5b559d:	89 de                	mov    %ebx,%esi
  5b559f:	48 89 c7             	mov    %rax,%rdi
  5b55a2:	e8 0b ae f2 ff       	call   4e03b2 <KNpcTemplate::~KNpcTemplate()@@Base+0x7c08>
  5b55a7:	b8 01 00 00 00       	mov    $0x1,%eax
  5b55ac:	48 81 c4 d8 00 00 00 	add    $0xd8,%rsp
  5b55b3:	5b                   	pop    %rbx
  5b55b4:	c9                   	leave
  5b55b5:	c3                   	ret
