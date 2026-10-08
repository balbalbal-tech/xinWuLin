
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000006c124a <KSkillManager::~KSkillManager()@@Base+0x2f4e>:
  6c124a:	55                   	push   %rbp
  6c124b:	48 89 e5             	mov    %rsp,%rbp
  6c124e:	53                   	push   %rbx
  6c124f:	48 81 ec e8 00 00 00 	sub    $0xe8,%rsp
  6c1256:	48 89 bd 48 ff ff ff 	mov    %rdi,-0xb8(%rbp)
  6c125d:	48 89 b5 40 ff ff ff 	mov    %rsi,-0xc0(%rbp)
  6c1264:	89 95 3c ff ff ff    	mov    %edx,-0xc4(%rbp)
  6c126a:	89 8d 38 ff ff ff    	mov    %ecx,-0xc8(%rbp)
  6c1270:	44 89 85 34 ff ff ff 	mov    %r8d,-0xcc(%rbp)
  6c1277:	f3 0f 11 85 30 ff ff 	movss  %xmm0,-0xd0(%rbp)
  6c127e:	ff 
  6c127f:	44 89 8d 2c ff ff ff 	mov    %r9d,-0xd4(%rbp)
  6c1286:	48 83 bd 40 ff ff ff 	cmpq   $0x0,-0xc0(%rbp)
  6c128d:	00 
  6c128e:	0f 84 e4 05 00 00    	je     6c1878 <KSkillManager::~KSkillManager()@@Base+0x357c>
  6c1294:	48 c7 45 b8 00 00 00 	movq   $0x0,-0x48(%rbp)
  6c129b:	00 
  6c129c:	48 c7 45 c0 00 00 00 	movq   $0x0,-0x40(%rbp)
  6c12a3:	00 
  6c12a4:	48 8b 85 40 ff ff ff 	mov    -0xc0(%rbp),%rax
  6c12ab:	48 8b 00             	mov    (%rax),%rax
  6c12ae:	48 83 c0 08          	add    $0x8,%rax
  6c12b2:	48 8b 00             	mov    (%rax),%rax
  6c12b5:	48 8b 95 40 ff ff ff 	mov    -0xc0(%rbp),%rdx
  6c12bc:	48 89 d7             	mov    %rdx,%rdi
  6c12bf:	ff d0                	call   *%rax
  6c12c1:	85 c0                	test   %eax,%eax
  6c12c3:	0f 95 c0             	setne  %al
  6c12c6:	84 c0                	test   %al,%al
  6c12c8:	74 1d                	je     6c12e7 <KSkillManager::~KSkillManager()@@Base+0x2feb>
  6c12ca:	48 8b 85 40 ff ff ff 	mov    -0xc0(%rbp),%rax
  6c12d1:	48 89 45 c0          	mov    %rax,-0x40(%rbp)
  6c12d5:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  6c12d9:	48 89 c7             	mov    %rax,%rdi
  6c12dc:	e8 71 21 e2 ff       	call   4e3452 <KNpcTemplate::~KNpcTemplate()@@Base+0xaca8>
  6c12e1:	48 89 45 b8          	mov    %rax,-0x48(%rbp)
  6c12e5:	eb 41                	jmp    6c1328 <KSkillManager::~KSkillManager()@@Base+0x302c>
  6c12e7:	48 8b 85 40 ff ff ff 	mov    -0xc0(%rbp),%rax
  6c12ee:	48 8b 00             	mov    (%rax),%rax
  6c12f1:	48 83 c0 10          	add    $0x10,%rax
  6c12f5:	48 8b 00             	mov    (%rax),%rax
  6c12f8:	48 8b 95 40 ff ff ff 	mov    -0xc0(%rbp),%rdx
  6c12ff:	48 89 d7             	mov    %rdx,%rdi
  6c1302:	ff d0                	call   *%rax
  6c1304:	85 c0                	test   %eax,%eax
  6c1306:	0f 95 c0             	setne  %al
  6c1309:	84 c0                	test   %al,%al
  6c130b:	74 1b                	je     6c1328 <KSkillManager::~KSkillManager()@@Base+0x302c>
  6c130d:	48 8b 85 40 ff ff ff 	mov    -0xc0(%rbp),%rax
  6c1314:	48 89 45 b8          	mov    %rax,-0x48(%rbp)
  6c1318:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  6c131c:	48 89 c7             	mov    %rax,%rdi
  6c131f:	e8 70 e8 f3 ff       	call   5ffb94 <BinSTree<KItemDropRateNode>::~BinSTree()@@Base+0x600>
  6c1324:	48 89 45 c0          	mov    %rax,-0x40(%rbp)
  6c1328:	48 8d 35 a9 0c d0 00 	lea    0xd00ca9(%rip),%rsi        # 13c1fd8 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x378>
  6c132f:	48 8b 05 6a bf 7c 01 	mov    0x17cbf6a(%rip),%rax        # 1e8d2a0 <g_LuaScript@@Base-0x283de0>
  6c1336:	48 89 c7             	mov    %rax,%rdi
  6c1339:	e8 4e 51 03 00       	call   6f648c <KSortScript::~KSortScript()@@Base+0xba0>
  6c133e:	48 89 45 c8          	mov    %rax,-0x38(%rbp)
  6c1342:	48 83 7d c8 00       	cmpq   $0x0,-0x38(%rbp)
  6c1347:	0f 84 2e 05 00 00    	je     6c187b <KSkillManager::~KSkillManager()@@Base+0x357f>
  6c134d:	48 83 7d c0 00       	cmpq   $0x0,-0x40(%rbp)
  6c1352:	74 1e                	je     6c1372 <KSkillManager::~KSkillManager()@@Base+0x3076>
  6c1354:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  6c1358:	48 89 c7             	mov    %rax,%rdi
  6c135b:	e8 94 bb e1 ff       	call   4dcef4 <KNpcTemplate::~KNpcTemplate()@@Base+0x474a>
  6c1360:	f2 0f 2a c0          	cvtsi2sd %eax,%xmm0
  6c1364:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6c1368:	48 89 c7             	mov    %rax,%rdi
  6c136b:	e8 36 68 8a 00       	call   f67ba6 <KMemList::~KMemList()@@Base+0x6f64>
  6c1370:	eb 14                	jmp    6c1386 <KSkillManager::~KSkillManager()@@Base+0x308a>
  6c1372:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6c1376:	f2 0f 10 05 82 cd d0 	movsd  0xd0cd82(%rip),%xmm0        # 13ce100 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xc4a0>
  6c137d:	00 
  6c137e:	48 89 c7             	mov    %rax,%rdi
  6c1381:	e8 20 68 8a 00       	call   f67ba6 <KMemList::~KMemList()@@Base+0x6f64>
  6c1386:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6c138a:	48 8d 35 31 0d d0 00 	lea    0xd00d31(%rip),%rsi        # 13c20c2 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x462>
  6c1391:	48 89 c7             	mov    %rax,%rdi
  6c1394:	e8 11 67 8a 00       	call   f67aaa <KMemList::~KMemList()@@Base+0x6e68>
  6c1399:	c7 85 5c ff ff ff 00 	movl   $0x0,-0xa4(%rbp)
  6c13a0:	00 00 00 
  6c13a3:	83 bd 34 ff ff ff 00 	cmpl   $0x0,-0xcc(%rbp)
  6c13aa:	0f 88 a7 01 00 00    	js     6c1557 <KSkillManager::~KSkillManager()@@Base+0x325b>
  6c13b0:	0f 57 c9             	xorps  %xmm1,%xmm1
  6c13b3:	f3 0f 10 85 30 ff ff 	movss  -0xd0(%rbp),%xmm0
  6c13ba:	ff 
  6c13bb:	0f 2e c1             	ucomiss %xmm1,%xmm0
  6c13be:	0f 97 c0             	seta   %al
  6c13c1:	84 c0                	test   %al,%al
  6c13c3:	0f 84 8e 01 00 00    	je     6c1557 <KSkillManager::~KSkillManager()@@Base+0x325b>
  6c13c9:	48 8b 85 48 ff ff ff 	mov    -0xb8(%rbp),%rax
  6c13d0:	48 05 c8 01 00 00    	add    $0x1c8,%rax
  6c13d6:	48 89 c7             	mov    %rax,%rdi
  6c13d9:	e8 8c 3e e3 ff       	call   4f526a <std::map<int, int, std::less<int>, std::allocator<std::pair<int const, int> > >::~map()@@Base+0x1ec4>
  6c13de:	48 89 85 60 ff ff ff 	mov    %rax,-0xa0(%rbp)
  6c13e5:	48 8b 85 48 ff ff ff 	mov    -0xb8(%rbp),%rax
  6c13ec:	48 8d 90 c8 01 00 00 	lea    0x1c8(%rax),%rdx
  6c13f3:	48 8d 85 3c ff ff ff 	lea    -0xc4(%rbp),%rax
  6c13fa:	48 89 c6             	mov    %rax,%rsi
  6c13fd:	48 89 d7             	mov    %rdx,%rdi
  6c1400:	e8 3f 3e e3 ff       	call   4f5244 <std::map<int, int, std::less<int>, std::allocator<std::pair<int const, int> > >::~map()@@Base+0x1e9e>
  6c1405:	48 89 85 70 ff ff ff 	mov    %rax,-0x90(%rbp)
  6c140c:	48 8d 95 60 ff ff ff 	lea    -0xa0(%rbp),%rdx
  6c1413:	48 8d 85 70 ff ff ff 	lea    -0x90(%rbp),%rax
  6c141a:	48 89 d6             	mov    %rdx,%rsi
  6c141d:	48 89 c7             	mov    %rax,%rdi
  6c1420:	e8 81 5d f5 ff       	call   6171a6 <BinSTree<KItemDropRateNode>::~BinSTree()@@Base+0x17c12>
  6c1425:	84 c0                	test   %al,%al
  6c1427:	0f 84 2a 01 00 00    	je     6c1557 <KSkillManager::~KSkillManager()@@Base+0x325b>
  6c142d:	48 8b 85 48 ff ff ff 	mov    -0xb8(%rbp),%rax
  6c1434:	48 8d 90 c8 01 00 00 	lea    0x1c8(%rax),%rdx
  6c143b:	48 8d 85 3c ff ff ff 	lea    -0xc4(%rbp),%rax
  6c1442:	48 89 c6             	mov    %rax,%rsi
  6c1445:	48 89 d7             	mov    %rdx,%rdi
  6c1448:	e8 85 3c e3 ff       	call   4f50d2 <std::map<int, int, std::less<int>, std::allocator<std::pair<int const, int> > >::~map()@@Base+0x1d2c>
  6c144d:	48 89 45 d0          	mov    %rax,-0x30(%rbp)
  6c1451:	c7 45 dc 00 00 00 00 	movl   $0x0,-0x24(%rbp)
  6c1458:	e9 e0 00 00 00       	jmp    6c153d <KSkillManager::~KSkillManager()@@Base+0x3241>
  6c145d:	8b 45 dc             	mov    -0x24(%rbp),%eax
  6c1460:	48 63 d0             	movslq %eax,%rdx
  6c1463:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  6c1467:	48 89 d6             	mov    %rdx,%rsi
  6c146a:	48 89 c7             	mov    %rax,%rdi
  6c146d:	e8 70 39 e1 ff       	call   4d4de2 <KBlueBoss::~KBlueBoss()@@Base+0x2fc>
  6c1472:	8b 00                	mov    (%rax),%eax
  6c1474:	f3 0f 2a c0          	cvtsi2ss %eax,%xmm0
  6c1478:	f3 0f 5e 85 30 ff ff 	divss  -0xd0(%rbp),%xmm0
  6c147f:	ff 
  6c1480:	f3 0f 2c c0          	cvttss2si %xmm0,%eax
  6c1484:	3b 85 34 ff ff ff    	cmp    -0xcc(%rbp),%eax
  6c148a:	0f 94 c0             	sete   %al
  6c148d:	84 c0                	test   %al,%al
  6c148f:	0f 84 a4 00 00 00    	je     6c1539 <KSkillManager::~KSkillManager()@@Base+0x323d>
  6c1495:	48 83 7d c0 00       	cmpq   $0x0,-0x40(%rbp)
  6c149a:	74 16                	je     6c14b2 <KSkillManager::~KSkillManager()@@Base+0x31b6>
  6c149c:	48 8d 3d 35 0b d0 00 	lea    0xd00b35(%rip),%rdi        # 13c1fd8 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x378>
  6c14a3:	e8 63 53 89 00       	call   f5680b <KStateChessConfig::~KStateChessConfig()@@Base+0x2945>
  6c14a8:	48 8b 55 c0          	mov    -0x40(%rbp),%rdx
  6c14ac:	89 82 a8 75 08 00    	mov    %eax,0x875a8(%rdx)
  6c14b2:	48 8d 95 5c ff ff ff 	lea    -0xa4(%rbp),%rdx
  6c14b9:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6c14bd:	48 89 d6             	mov    %rdx,%rsi
  6c14c0:	48 89 c7             	mov    %rax,%rdi
  6c14c3:	e8 86 64 8a 00       	call   f6794e <KMemList::~KMemList()@@Base+0x6d0c>
  6c14c8:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6c14cc:	48 8b 00             	mov    (%rax),%rax
  6c14cf:	48 83 c0 38          	add    $0x38,%rax
  6c14d3:	48 8b 18             	mov    (%rax),%rbx
  6c14d6:	8b 45 dc             	mov    -0x24(%rbp),%eax
  6c14d9:	48 63 d0             	movslq %eax,%rdx
  6c14dc:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  6c14e0:	48 89 d6             	mov    %rdx,%rsi
  6c14e3:	48 89 c7             	mov    %rax,%rdi
  6c14e6:	e8 f7 38 e1 ff       	call   4d4de2 <KBlueBoss::~KBlueBoss()@@Base+0x2fc>
  6c14eb:	8b 30                	mov    (%rax),%esi
  6c14ed:	8b 8d 3c ff ff ff    	mov    -0xc4(%rbp),%ecx
  6c14f3:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6c14f7:	8b 95 38 ff ff ff    	mov    -0xc8(%rbp),%edx
  6c14fd:	89 14 24             	mov    %edx,(%rsp)
  6c1500:	41 89 f1             	mov    %esi,%r9d
  6c1503:	41 89 c8             	mov    %ecx,%r8d
  6c1506:	48 8d 0d c1 0b d0 00 	lea    0xd00bc1(%rip),%rcx        # 13c20ce <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x46e>
  6c150d:	ba 00 00 00 00       	mov    $0x0,%edx
  6c1512:	48 8d 35 b9 0b d0 00 	lea    0xd00bb9(%rip),%rsi        # 13c20d2 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x472>
  6c1519:	48 89 c7             	mov    %rax,%rdi
  6c151c:	b8 00 00 00 00       	mov    $0x0,%eax
  6c1521:	ff d3                	call   *%rbx
  6c1523:	8b 95 5c ff ff ff    	mov    -0xa4(%rbp),%edx
  6c1529:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6c152d:	89 d6                	mov    %edx,%esi
  6c152f:	48 89 c7             	mov    %rax,%rdi
  6c1532:	e8 57 64 8a 00       	call   f6798e <KMemList::~KMemList()@@Base+0x6d4c>
  6c1537:	eb 1e                	jmp    6c1557 <KSkillManager::~KSkillManager()@@Base+0x325b>
  6c1539:	83 45 dc 01          	addl   $0x1,-0x24(%rbp)
  6c153d:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  6c1541:	48 89 c7             	mov    %rax,%rdi
  6c1544:	e8 6f 38 e1 ff       	call   4d4db8 <KBlueBoss::~KBlueBoss()@@Base+0x2d2>
  6c1549:	3b 45 dc             	cmp    -0x24(%rbp),%eax
  6c154c:	0f 9f c0             	setg   %al
  6c154f:	84 c0                	test   %al,%al
  6c1551:	0f 85 06 ff ff ff    	jne    6c145d <KSkillManager::~KSkillManager()@@Base+0x3161>
  6c1557:	8b 85 2c ff ff ff    	mov    -0xd4(%rbp),%eax
  6c155d:	85 c0                	test   %eax,%eax
  6c155f:	0f 88 17 03 00 00    	js     6c187c <KSkillManager::~KSkillManager()@@Base+0x3580>
  6c1565:	8b 85 2c ff ff ff    	mov    -0xd4(%rbp),%eax
  6c156b:	83 f8 03             	cmp    $0x3,%eax
  6c156e:	0f 8f 08 03 00 00    	jg     6c187c <KSkillManager::~KSkillManager()@@Base+0x3580>
  6c1574:	48 8b 85 48 ff ff ff 	mov    -0xb8(%rbp),%rax
  6c157b:	48 05 f8 01 00 00    	add    $0x1f8,%rax
  6c1581:	48 89 c7             	mov    %rax,%rdi
  6c1584:	e8 f5 22 e3 ff       	call   4f387e <std::map<int, int, std::less<int>, std::allocator<std::pair<int const, int> > >::~map()@@Base+0x4d8>
  6c1589:	48 89 45 80          	mov    %rax,-0x80(%rbp)
  6c158d:	48 8b 85 48 ff ff ff 	mov    -0xb8(%rbp),%rax
  6c1594:	48 8d 90 f8 01 00 00 	lea    0x1f8(%rax),%rdx
  6c159b:	48 8d 85 3c ff ff ff 	lea    -0xc4(%rbp),%rax
  6c15a2:	48 89 c6             	mov    %rax,%rsi
  6c15a5:	48 89 d7             	mov    %rdx,%rdi
  6c15a8:	e8 ab 22 e3 ff       	call   4f3858 <std::map<int, int, std::less<int>, std::allocator<std::pair<int const, int> > >::~map()@@Base+0x4b2>
  6c15ad:	48 89 45 90          	mov    %rax,-0x70(%rbp)
  6c15b1:	48 8d 55 80          	lea    -0x80(%rbp),%rdx
  6c15b5:	48 8d 45 90          	lea    -0x70(%rbp),%rax
  6c15b9:	48 89 d6             	mov    %rdx,%rsi
  6c15bc:	48 89 c7             	mov    %rax,%rdi
  6c15bf:	e8 fa 99 e8 ff       	call   54afbe <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x196f0>
  6c15c4:	84 c0                	test   %al,%al
  6c15c6:	0f 84 df 00 00 00    	je     6c16ab <KSkillManager::~KSkillManager()@@Base+0x33af>
  6c15cc:	48 8b 85 48 ff ff ff 	mov    -0xb8(%rbp),%rax
  6c15d3:	48 8d 90 f8 01 00 00 	lea    0x1f8(%rax),%rdx
  6c15da:	48 8d 85 3c ff ff ff 	lea    -0xc4(%rbp),%rax
  6c15e1:	48 89 c6             	mov    %rax,%rsi
  6c15e4:	48 89 d7             	mov    %rdx,%rdi
  6c15e7:	e8 84 21 e3 ff       	call   4f3770 <std::map<int, int, std::less<int>, std::allocator<std::pair<int const, int> > >::~map()@@Base+0x3ca>
  6c15ec:	8b 10                	mov    (%rax),%edx
  6c15ee:	8b 85 2c ff ff ff    	mov    -0xd4(%rbp),%eax
  6c15f4:	89 d3                	mov    %edx,%ebx
  6c15f6:	89 c1                	mov    %eax,%ecx
  6c15f8:	d3 fb                	sar    %cl,%ebx
  6c15fa:	89 d8                	mov    %ebx,%eax
  6c15fc:	83 e0 01             	and    $0x1,%eax
  6c15ff:	84 c0                	test   %al,%al
  6c1601:	0f 84 a4 00 00 00    	je     6c16ab <KSkillManager::~KSkillManager()@@Base+0x33af>
  6c1607:	48 83 7d c0 00       	cmpq   $0x0,-0x40(%rbp)
  6c160c:	74 16                	je     6c1624 <KSkillManager::~KSkillManager()@@Base+0x3328>
  6c160e:	48 8d 3d c3 09 d0 00 	lea    0xd009c3(%rip),%rdi        # 13c1fd8 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x378>
  6c1615:	e8 f1 51 89 00       	call   f5680b <KStateChessConfig::~KStateChessConfig()@@Base+0x2945>
  6c161a:	48 8b 55 c0          	mov    -0x40(%rbp),%rdx
  6c161e:	89 82 a8 75 08 00    	mov    %eax,0x875a8(%rdx)
  6c1624:	48 8d 95 5c ff ff ff 	lea    -0xa4(%rbp),%rdx
  6c162b:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6c162f:	48 89 d6             	mov    %rdx,%rsi
  6c1632:	48 89 c7             	mov    %rax,%rdi
  6c1635:	e8 14 63 8a 00       	call   f6794e <KMemList::~KMemList()@@Base+0x6d0c>
  6c163a:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6c163e:	48 8b 00             	mov    (%rax),%rax
  6c1641:	48 83 c0 38          	add    $0x38,%rax
  6c1645:	48 8b 18             	mov    (%rax),%rbx
  6c1648:	8b 8d 3c ff ff ff    	mov    -0xc4(%rbp),%ecx
  6c164e:	8b 85 2c ff ff ff    	mov    -0xd4(%rbp),%eax
  6c1654:	48 98                	cltq
  6c1656:	48 89 c2             	mov    %rax,%rdx
  6c1659:	48 c1 e2 05          	shl    $0x5,%rdx
  6c165d:	48 8b 05 bc af 7c 01 	mov    0x17cafbc(%rip),%rax        # 1e8c620 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xaca9c0>
  6c1664:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  6c1668:	48 89 c6             	mov    %rax,%rsi
  6c166b:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6c166f:	8b 95 38 ff ff ff    	mov    -0xc8(%rbp),%edx
  6c1675:	89 14 24             	mov    %edx,(%rsp)
  6c1678:	41 b9 ff ff ff ff    	mov    $0xffffffff,%r9d
  6c167e:	41 89 c8             	mov    %ecx,%r8d
  6c1681:	48 8d 0d 46 0a d0 00 	lea    0xd00a46(%rip),%rcx        # 13c20ce <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x46e>
  6c1688:	ba 00 00 00 00       	mov    $0x0,%edx
  6c168d:	48 89 c7             	mov    %rax,%rdi
  6c1690:	b8 00 00 00 00       	mov    $0x0,%eax
  6c1695:	ff d3                	call   *%rbx
  6c1697:	8b 95 5c ff ff ff    	mov    -0xa4(%rbp),%edx
  6c169d:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6c16a1:	89 d6                	mov    %edx,%esi
  6c16a3:	48 89 c7             	mov    %rax,%rdi
  6c16a6:	e8 e3 62 8a 00       	call   f6798e <KMemList::~KMemList()@@Base+0x6d4c>
  6c16ab:	8b 95 3c ff ff ff    	mov    -0xc4(%rbp),%edx
  6c16b1:	48 8b 85 48 ff ff ff 	mov    -0xb8(%rbp),%rax
  6c16b8:	89 d6                	mov    %edx,%esi
  6c16ba:	48 89 c7             	mov    %rax,%rdi
  6c16bd:	e8 8e 5b f1 ff       	call   5d7250 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa5982>
  6c16c2:	89 85 58 ff ff ff    	mov    %eax,-0xa8(%rbp)
  6c16c8:	48 8b 85 48 ff ff ff 	mov    -0xb8(%rbp),%rax
  6c16cf:	48 05 28 02 00 00    	add    $0x228,%rax
  6c16d5:	48 89 c7             	mov    %rax,%rdi
  6c16d8:	e8 8d 3b e3 ff       	call   4f526a <std::map<int, int, std::less<int>, std::allocator<std::pair<int const, int> > >::~map()@@Base+0x1ec4>
  6c16dd:	48 89 45 a0          	mov    %rax,-0x60(%rbp)
  6c16e1:	48 8b 85 48 ff ff ff 	mov    -0xb8(%rbp),%rax
  6c16e8:	48 8d 90 28 02 00 00 	lea    0x228(%rax),%rdx
  6c16ef:	48 8d 85 58 ff ff ff 	lea    -0xa8(%rbp),%rax
  6c16f6:	48 89 c6             	mov    %rax,%rsi
  6c16f9:	48 89 d7             	mov    %rdx,%rdi
  6c16fc:	e8 43 3b e3 ff       	call   4f5244 <std::map<int, int, std::less<int>, std::allocator<std::pair<int const, int> > >::~map()@@Base+0x1e9e>
  6c1701:	48 89 45 b0          	mov    %rax,-0x50(%rbp)
  6c1705:	48 8d 55 a0          	lea    -0x60(%rbp),%rdx
  6c1709:	48 8d 45 b0          	lea    -0x50(%rbp),%rax
  6c170d:	48 89 d6             	mov    %rdx,%rsi
  6c1710:	48 89 c7             	mov    %rax,%rdi
  6c1713:	e8 8e 5a f5 ff       	call   6171a6 <BinSTree<KItemDropRateNode>::~BinSTree()@@Base+0x17c12>
  6c1718:	84 c0                	test   %al,%al
  6c171a:	0f 84 5c 01 00 00    	je     6c187c <KSkillManager::~KSkillManager()@@Base+0x3580>
  6c1720:	48 8b 85 48 ff ff ff 	mov    -0xb8(%rbp),%rax
  6c1727:	48 8d 90 28 02 00 00 	lea    0x228(%rax),%rdx
  6c172e:	48 8d 85 58 ff ff ff 	lea    -0xa8(%rbp),%rax
  6c1735:	48 89 c6             	mov    %rax,%rsi
  6c1738:	48 89 d7             	mov    %rdx,%rdi
  6c173b:	e8 92 39 e3 ff       	call   4f50d2 <std::map<int, int, std::less<int>, std::allocator<std::pair<int const, int> > >::~map()@@Base+0x1d2c>
  6c1740:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  6c1744:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  6c1748:	be 00 00 00 00       	mov    $0x0,%esi
  6c174d:	48 89 c7             	mov    %rax,%rdi
  6c1750:	e8 8d 36 e1 ff       	call   4d4de2 <KBlueBoss::~KBlueBoss()@@Base+0x2fc>
  6c1755:	8b 10                	mov    (%rax),%edx
  6c1757:	8b 85 2c ff ff ff    	mov    -0xd4(%rbp),%eax
  6c175d:	89 d3                	mov    %edx,%ebx
  6c175f:	89 c1                	mov    %eax,%ecx
  6c1761:	d3 fb                	sar    %cl,%ebx
  6c1763:	89 d8                	mov    %ebx,%eax
  6c1765:	83 e0 01             	and    $0x1,%eax
  6c1768:	84 c0                	test   %al,%al
  6c176a:	0f 84 0c 01 00 00    	je     6c187c <KSkillManager::~KSkillManager()@@Base+0x3580>
  6c1770:	c6 45 eb 00          	movb   $0x0,-0x15(%rbp)
  6c1774:	c7 45 ec 01 00 00 00 	movl   $0x1,-0x14(%rbp)
  6c177b:	eb 30                	jmp    6c17ad <KSkillManager::~KSkillManager()@@Base+0x34b1>
  6c177d:	8b 45 ec             	mov    -0x14(%rbp),%eax
  6c1780:	48 63 d0             	movslq %eax,%rdx
  6c1783:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  6c1787:	48 89 d6             	mov    %rdx,%rsi
  6c178a:	48 89 c7             	mov    %rax,%rdi
  6c178d:	e8 50 36 e1 ff       	call   4d4de2 <KBlueBoss::~KBlueBoss()@@Base+0x2fc>
  6c1792:	8b 10                	mov    (%rax),%edx
  6c1794:	8b 85 3c ff ff ff    	mov    -0xc4(%rbp),%eax
  6c179a:	39 c2                	cmp    %eax,%edx
  6c179c:	0f 94 c0             	sete   %al
  6c179f:	84 c0                	test   %al,%al
  6c17a1:	74 06                	je     6c17a9 <KSkillManager::~KSkillManager()@@Base+0x34ad>
  6c17a3:	c6 45 eb 01          	movb   $0x1,-0x15(%rbp)
  6c17a7:	eb 1a                	jmp    6c17c3 <KSkillManager::~KSkillManager()@@Base+0x34c7>
  6c17a9:	83 45 ec 01          	addl   $0x1,-0x14(%rbp)
  6c17ad:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  6c17b1:	48 89 c7             	mov    %rax,%rdi
  6c17b4:	e8 ff 35 e1 ff       	call   4d4db8 <KBlueBoss::~KBlueBoss()@@Base+0x2d2>
  6c17b9:	3b 45 ec             	cmp    -0x14(%rbp),%eax
  6c17bc:	0f 9f c0             	setg   %al
  6c17bf:	84 c0                	test   %al,%al
  6c17c1:	75 ba                	jne    6c177d <KSkillManager::~KSkillManager()@@Base+0x3481>
  6c17c3:	0f b6 45 eb          	movzbl -0x15(%rbp),%eax
  6c17c7:	83 f0 01             	xor    $0x1,%eax
  6c17ca:	84 c0                	test   %al,%al
  6c17cc:	0f 84 aa 00 00 00    	je     6c187c <KSkillManager::~KSkillManager()@@Base+0x3580>
  6c17d2:	48 83 7d c0 00       	cmpq   $0x0,-0x40(%rbp)
  6c17d7:	74 16                	je     6c17ef <KSkillManager::~KSkillManager()@@Base+0x34f3>
  6c17d9:	48 8d 3d f8 07 d0 00 	lea    0xd007f8(%rip),%rdi        # 13c1fd8 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x378>
  6c17e0:	e8 26 50 89 00       	call   f5680b <KStateChessConfig::~KStateChessConfig()@@Base+0x2945>
  6c17e5:	48 8b 55 c0          	mov    -0x40(%rbp),%rdx
  6c17e9:	89 82 a8 75 08 00    	mov    %eax,0x875a8(%rdx)
  6c17ef:	48 8d 95 5c ff ff ff 	lea    -0xa4(%rbp),%rdx
  6c17f6:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6c17fa:	48 89 d6             	mov    %rdx,%rsi
  6c17fd:	48 89 c7             	mov    %rax,%rdi
  6c1800:	e8 49 61 8a 00       	call   f6794e <KMemList::~KMemList()@@Base+0x6d0c>
  6c1805:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6c1809:	48 8b 00             	mov    (%rax),%rax
  6c180c:	48 83 c0 38          	add    $0x38,%rax
  6c1810:	48 8b 18             	mov    (%rax),%rbx
  6c1813:	8b 8d 58 ff ff ff    	mov    -0xa8(%rbp),%ecx
  6c1819:	8b 85 2c ff ff ff    	mov    -0xd4(%rbp),%eax
  6c181f:	48 98                	cltq
  6c1821:	48 89 c2             	mov    %rax,%rdx
  6c1824:	48 c1 e2 05          	shl    $0x5,%rdx
  6c1828:	48 8b 05 f1 ad 7c 01 	mov    0x17cadf1(%rip),%rax        # 1e8c620 <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0xaca9c0>
  6c182f:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  6c1833:	48 89 c6             	mov    %rax,%rsi
  6c1836:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6c183a:	8b 95 38 ff ff ff    	mov    -0xc8(%rbp),%edx
  6c1840:	89 14 24             	mov    %edx,(%rsp)
  6c1843:	41 89 c9             	mov    %ecx,%r9d
  6c1846:	41 b8 ff ff ff ff    	mov    $0xffffffff,%r8d
  6c184c:	48 8d 0d 7b 08 d0 00 	lea    0xd0087b(%rip),%rcx        # 13c20ce <KSkillManager::ms_szSkillProcessScriptCallbackEventFunctions@@Base+0x46e>
  6c1853:	ba 00 00 00 00       	mov    $0x0,%edx
  6c1858:	48 89 c7             	mov    %rax,%rdi
  6c185b:	b8 00 00 00 00       	mov    $0x0,%eax
  6c1860:	ff d3                	call   *%rbx
  6c1862:	8b 95 5c ff ff ff    	mov    -0xa4(%rbp),%edx
  6c1868:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6c186c:	89 d6                	mov    %edx,%esi
  6c186e:	48 89 c7             	mov    %rax,%rdi
  6c1871:	e8 18 61 8a 00       	call   f6798e <KMemList::~KMemList()@@Base+0x6d4c>
  6c1876:	eb 04                	jmp    6c187c <KSkillManager::~KSkillManager()@@Base+0x3580>
  6c1878:	90                   	nop
  6c1879:	eb 01                	jmp    6c187c <KSkillManager::~KSkillManager()@@Base+0x3580>
  6c187b:	90                   	nop
  6c187c:	48 81 c4 e8 00 00 00 	add    $0xe8,%rsp
  6c1883:	5b                   	pop    %rbx
  6c1884:	c9                   	leave
  6c1885:	c3                   	ret
