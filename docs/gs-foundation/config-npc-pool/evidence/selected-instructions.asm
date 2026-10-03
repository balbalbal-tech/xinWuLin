
# global value constructor including NPC maximum30000

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

000000000089d4a8 <_ZN13KChannelAliasD1Ev@@Base+0x7482>:
  89d4a8:	55                   	push   rbp
  89d4a9:	48 89 e5             	mov    rbp,rsp
  89d4ac:	48 83 ec 10          	sub    rsp,0x10
  89d4b0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  89d4b4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  89d4b8:	48 83 c0 20          	add    rax,0x20
  89d4bc:	48 89 c7             	mov    rdi,rax
  89d4bf:	e8 0e e4 bb ff       	call   45b8d2 <_ZN6KMutexD1Ev@@Base+0x1c6>
  89d4c4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  89d4c8:	c7 00 90 01 00 00    	mov    DWORD PTR [rax],0x190
  89d4ce:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  89d4d2:	c7 40 04 b0 04 00 00 	mov    DWORD PTR [rax+0x4],0x4b0
  89d4d9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  89d4dd:	c7 40 08 30 75 00 00 	mov    DWORD PTR [rax+0x8],0x7530
  89d4e4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  89d4e8:	c7 40 0c e0 93 04 00 	mov    DWORD PTR [rax+0xc],0x493e0
  89d4ef:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  89d4f3:	c7 40 10 20 4e 00 00 	mov    DWORD PTR [rax+0x10],0x4e20
  89d4fa:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  89d4fe:	c7 40 14 50 c3 00 00 	mov    DWORD PTR [rax+0x14],0xc350
  89d505:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  89d509:	c7 40 18 30 75 00 00 	mov    DWORD PTR [rax+0x18],0x7530
  89d510:	c9                   	leave
  89d511:	c3                   	ret

# global config load and seven getters

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

000000000089d512 <_ZN13KChannelAliasD1Ev@@Base+0x74ec>:
  89d512:	55                   	push   rbp
  89d513:	48 89 e5             	mov    rbp,rsp
  89d516:	53                   	push   rbx
  89d517:	48 83 ec 18          	sub    rsp,0x18
  89d51b:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  89d51f:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  89d523:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  89d528:	74 0b                	je     89d535 <_ZN13KChannelAliasD1Ev@@Base+0x750f>
  89d52a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  89d52e:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  89d531:	84 c0                	test   al,al
  89d533:	75 0a                	jne    89d53f <_ZN13KChannelAliasD1Ev@@Base+0x7519>
  89d535:	b8 00 00 00 00       	mov    eax,0x0
  89d53a:	e9 0d 02 00 00       	jmp    89d74c <_ZN13KChannelAliasD1Ev@@Base+0x7726>
  89d53f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  89d543:	48 8d 50 28          	lea    rdx,[rax+0x28]
  89d547:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  89d54b:	48 89 c6             	mov    rsi,rax
  89d54e:	48 89 d7             	mov    rdi,rdx
  89d551:	e8 92 de ba ff       	call   44b3e8 <strcpy@plt>
  89d556:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  89d55a:	ba 00 00 00 00       	mov    edx,0x0
  89d55f:	be 00 00 00 00       	mov    esi,0x0
  89d564:	48 89 c7             	mov    rdi,rax
  89d567:	e8 bc 95 6b 00       	call   f56b28 <_ZN17KStateChessConfigD1Ev@@Base+0x2c62>
  89d56c:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  89d570:	48 83 c2 20          	add    rdx,0x20
  89d574:	48 89 c6             	mov    rsi,rax
  89d577:	48 89 d7             	mov    rdi,rdx
  89d57a:	e8 83 e3 bb ff       	call   45b902 <_ZN6KMutexD1Ev@@Base+0x1f6>
  89d57f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  89d583:	48 83 c0 20          	add    rax,0x20
  89d587:	48 89 c7             	mov    rdi,rax
  89d58a:	e8 a3 e3 bb ff       	call   45b932 <_ZN6KMutexD1Ev@@Base+0x226>
  89d58f:	83 f0 01             	xor    eax,0x1
  89d592:	84 c0                	test   al,al
  89d594:	74 0a                	je     89d5a0 <_ZN13KChannelAliasD1Ev@@Base+0x757a>
  89d596:	b8 00 00 00 00       	mov    eax,0x0
  89d59b:	e9 ac 01 00 00       	jmp    89d74c <_ZN13KChannelAliasD1Ev@@Base+0x7726>
  89d5a0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  89d5a4:	48 83 c0 20          	add    rax,0x20
  89d5a8:	48 89 c7             	mov    rdi,rax
  89d5ab:	e8 9a e3 bb ff       	call   45b94a <_ZN6KMutexD1Ev@@Base+0x23e>
  89d5b0:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  89d5b3:	48 83 c2 50          	add    rdx,0x50
  89d5b7:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  89d5ba:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  89d5be:	49 89 d0             	mov    r8,rdx
  89d5c1:	b9 90 01 00 00       	mov    ecx,0x190
  89d5c6:	48 8d 15 33 95 b8 00 	lea    rdx,[rip+0xb89533]        # 1426b00 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x3b680>
  89d5cd:	48 8d 35 3d 95 b8 00 	lea    rsi,[rip+0xb8953d]        # 1426b11 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x3b691>
  89d5d4:	48 89 c7             	mov    rdi,rax
  89d5d7:	ff d3                	call   rbx
  89d5d9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  89d5dd:	48 83 c0 20          	add    rax,0x20
  89d5e1:	48 89 c7             	mov    rdi,rax
  89d5e4:	e8 61 e3 bb ff       	call   45b94a <_ZN6KMutexD1Ev@@Base+0x23e>
  89d5e9:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  89d5ec:	48 83 c2 50          	add    rdx,0x50
  89d5f0:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  89d5f3:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  89d5f7:	48 83 c2 04          	add    rdx,0x4
  89d5fb:	49 89 d0             	mov    r8,rdx
  89d5fe:	b9 b0 04 00 00       	mov    ecx,0x4b0
  89d603:	48 8d 15 14 95 b8 00 	lea    rdx,[rip+0xb89514]        # 1426b1e <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x3b69e>
  89d60a:	48 8d 35 00 95 b8 00 	lea    rsi,[rip+0xb89500]        # 1426b11 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x3b691>
  89d611:	48 89 c7             	mov    rdi,rax
  89d614:	ff d3                	call   rbx
  89d616:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  89d61a:	48 83 c0 20          	add    rax,0x20
  89d61e:	48 89 c7             	mov    rdi,rax
  89d621:	e8 24 e3 bb ff       	call   45b94a <_ZN6KMutexD1Ev@@Base+0x23e>
  89d626:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  89d629:	48 83 c2 50          	add    rdx,0x50
  89d62d:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  89d630:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  89d634:	48 83 c2 08          	add    rdx,0x8
  89d638:	49 89 d0             	mov    r8,rdx
  89d63b:	b9 30 75 00 00       	mov    ecx,0x7530
  89d640:	48 8d 15 e6 94 b8 00 	lea    rdx,[rip+0xb894e6]        # 1426b2d <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x3b6ad>
  89d647:	48 8d 35 c3 94 b8 00 	lea    rsi,[rip+0xb894c3]        # 1426b11 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x3b691>
  89d64e:	48 89 c7             	mov    rdi,rax
  89d651:	ff d3                	call   rbx
  89d653:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  89d657:	48 83 c0 20          	add    rax,0x20
  89d65b:	48 89 c7             	mov    rdi,rax
  89d65e:	e8 e7 e2 bb ff       	call   45b94a <_ZN6KMutexD1Ev@@Base+0x23e>
  89d663:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  89d666:	48 83 c2 50          	add    rdx,0x50
  89d66a:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  89d66d:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  89d671:	48 83 c2 0c          	add    rdx,0xc
  89d675:	49 89 d0             	mov    r8,rdx
  89d678:	b9 e0 93 04 00       	mov    ecx,0x493e0
  89d67d:	48 8d 15 b5 94 b8 00 	lea    rdx,[rip+0xb894b5]        # 1426b39 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x3b6b9>
  89d684:	48 8d 35 86 94 b8 00 	lea    rsi,[rip+0xb89486]        # 1426b11 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x3b691>
  89d68b:	48 89 c7             	mov    rdi,rax
  89d68e:	ff d3                	call   rbx
  89d690:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  89d694:	48 83 c0 20          	add    rax,0x20
  89d698:	48 89 c7             	mov    rdi,rax
  89d69b:	e8 aa e2 bb ff       	call   45b94a <_ZN6KMutexD1Ev@@Base+0x23e>
  89d6a0:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  89d6a3:	48 83 c2 50          	add    rdx,0x50
  89d6a7:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  89d6aa:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  89d6ae:	48 83 c2 10          	add    rdx,0x10
  89d6b2:	49 89 d0             	mov    r8,rdx
  89d6b5:	b9 20 4e 00 00       	mov    ecx,0x4e20
  89d6ba:	48 8d 15 85 94 b8 00 	lea    rdx,[rip+0xb89485]        # 1426b46 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x3b6c6>
  89d6c1:	48 8d 35 49 94 b8 00 	lea    rsi,[rip+0xb89449]        # 1426b11 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x3b691>
  89d6c8:	48 89 c7             	mov    rdi,rax
  89d6cb:	ff d3                	call   rbx
  89d6cd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  89d6d1:	48 83 c0 20          	add    rax,0x20
  89d6d5:	48 89 c7             	mov    rdi,rax
  89d6d8:	e8 6d e2 bb ff       	call   45b94a <_ZN6KMutexD1Ev@@Base+0x23e>
  89d6dd:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  89d6e0:	48 83 c2 50          	add    rdx,0x50
  89d6e4:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  89d6e7:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  89d6eb:	48 83 c2 14          	add    rdx,0x14
  89d6ef:	49 89 d0             	mov    r8,rdx
  89d6f2:	b9 50 c3 00 00       	mov    ecx,0xc350
  89d6f7:	48 8d 15 54 94 b8 00 	lea    rdx,[rip+0xb89454]        # 1426b52 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x3b6d2>
  89d6fe:	48 8d 35 0c 94 b8 00 	lea    rsi,[rip+0xb8940c]        # 1426b11 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x3b691>
  89d705:	48 89 c7             	mov    rdi,rax
  89d708:	ff d3                	call   rbx
  89d70a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  89d70e:	48 83 c0 20          	add    rax,0x20
  89d712:	48 89 c7             	mov    rdi,rax
  89d715:	e8 30 e2 bb ff       	call   45b94a <_ZN6KMutexD1Ev@@Base+0x23e>
  89d71a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  89d71d:	48 83 c2 50          	add    rdx,0x50
  89d721:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  89d724:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  89d728:	48 83 c2 18          	add    rdx,0x18
  89d72c:	49 89 d0             	mov    r8,rdx
  89d72f:	b9 30 75 00 00       	mov    ecx,0x7530
  89d734:	48 8d 15 26 94 b8 00 	lea    rdx,[rip+0xb89426]        # 1426b61 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x3b6e1>
  89d73b:	48 8d 35 cf 93 b8 00 	lea    rsi,[rip+0xb893cf]        # 1426b11 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x3b691>
  89d742:	48 89 c7             	mov    rdi,rax
  89d745:	ff d3                	call   rbx
  89d747:	b8 01 00 00 00       	mov    eax,0x1
  89d74c:	48 83 c4 18          	add    rsp,0x18
  89d750:	5b                   	pop    rbx
  89d751:	c9                   	leave
  89d752:	c3                   	ret

# global receiver wrapper

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

00000000004b1327 <Decrypt@@Base+0x3b58>:
  4b1327:	55                   	push   rbp
  4b1328:	48 89 e5             	mov    rbp,rsp
  4b132b:	48 83 ec 10          	sub    rsp,0x10
  4b132f:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4b1333:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b1337:	48 89 c6             	mov    rsi,rax
  4b133a:	48 8b 05 0f 9f 9d 01 	mov    rax,QWORD PTR [rip+0x19d9f0f]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  4b1341:	48 89 c7             	mov    rdi,rax
  4b1344:	e8 c9 c1 3e 00       	call   89d512 <_ZN13KChannelAliasD1Ev@@Base+0x74ec>
  4b1349:	c9                   	leave
  4b134a:	c3                   	ret

# bounded startup config call to NPC pool init; unrelated calls not implemented

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

00000000004b04db <Decrypt@@Base+0x2d0c>:
  4b04db:	48 8d 3d 5a d7 ea 00 	lea    rdi,[rip+0xead75a]        # 135dc3c <IID_IUnknown@@Base+0x63c>
  4b04e2:	e8 40 0e 00 00       	call   4b1327 <Decrypt@@Base+0x3b58>
  4b04e7:	48 8d 45 a8          	lea    rax,[rbp-0x58]
  4b04eb:	48 89 c7             	mov    rdi,rax
  4b04ee:	e8 e5 b4 f9 ff       	call   44b9d8 <time@plt>
  4b04f3:	89 c7                	mov    edi,eax
  4b04f5:	e8 9e bc f9 ff       	call   44c198 <srand@plt>
  4b04fa:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4b04fe:	89 c7                	mov    edi,eax
  4b0500:	e8 af 23 ab 00       	call   f628b4 <_ZN8KMemListD1Ev@@Base+0x1c72>
  4b0505:	48 8b 05 bc df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddfbc]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b050c:	c7 80 00 ef 12 00 00 	mov    DWORD PTR [rax+0x12ef00],0x0
  4b0513:	00 00 00 
  4b0516:	48 8b 05 ab df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddfab]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b051d:	c7 40 1c 00 00 00 00 	mov    DWORD PTR [rax+0x1c],0x0
  4b0524:	48 8b 05 9d df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf9d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b052b:	c7 40 20 00 00 00 00 	mov    DWORD PTR [rax+0x20],0x0
  4b0532:	48 8b 05 8f df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf8f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b0539:	c7 80 04 ef 12 00 00 	mov    DWORD PTR [rax+0x12ef04],0x0
  4b0540:	00 00 00 
  4b0543:	48 8b 05 7e df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf7e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b054a:	48 c7 80 e0 a9 12 00 	mov    QWORD PTR [rax+0x12a9e0],0x0
  4b0551:	00 00 00 00 
  4b0555:	48 8b 05 6c df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf6c]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b055c:	48 c7 80 e8 a9 12 00 	mov    QWORD PTR [rax+0x12a9e8],0x0
  4b0563:	00 00 00 00 
  4b0567:	48 8b 05 5a df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf5a]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b056e:	48 c7 80 f0 a9 12 00 	mov    QWORD PTR [rax+0x12a9f0],0x0
  4b0575:	00 00 00 00 
  4b0579:	48 8b 05 48 df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf48]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b0580:	48 c7 80 f8 a9 12 00 	mov    QWORD PTR [rax+0x12a9f8],0x0
  4b0587:	00 00 00 00 
  4b058b:	48 8b 05 36 df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf36]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b0592:	48 c7 80 a8 07 13 00 	mov    QWORD PTR [rax+0x1307a8],0x0
  4b0599:	00 00 00 00 
  4b059d:	48 8b 05 24 df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf24]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b05a4:	48 c7 80 b8 09 13 00 	mov    QWORD PTR [rax+0x1309b8],0x0
  4b05ab:	00 00 00 00 
  4b05af:	48 8b 05 12 df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf12]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b05b6:	48 c7 80 b0 09 13 00 	mov    QWORD PTR [rax+0x1309b0],0x0
  4b05bd:	00 00 00 00 
  4b05c1:	48 8b 05 00 df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf00]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b05c8:	c7 80 b8 2b 17 00 00 	mov    DWORD PTR [rax+0x172bb8],0x0
  4b05cf:	00 00 00 
  4b05d2:	48 8b 05 ef de 9d 01 	mov    rax,QWORD PTR [rip+0x19ddeef]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b05d9:	66 c7 80 40 2c 17 00 	mov    WORD PTR [rax+0x172c40],0x0
  4b05e0:	00 00 
  4b05e2:	48 8b 05 df de 9d 01 	mov    rax,QWORD PTR [rip+0x19ddedf]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b05e9:	66 c7 80 42 2c 17 00 	mov    WORD PTR [rax+0x172c42],0x0
  4b05f0:	00 00 
  4b05f2:	48 8b 05 cf de 9d 01 	mov    rax,QWORD PTR [rip+0x19ddecf]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b05f9:	66 c7 80 44 2c 17 00 	mov    WORD PTR [rax+0x172c44],0x0
  4b0600:	00 00 
  4b0602:	48 8b 05 bf de 9d 01 	mov    rax,QWORD PTR [rip+0x19ddebf]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b0609:	c7 80 48 2c 17 00 00 	mov    DWORD PTR [rax+0x172c48],0x0
  4b0610:	00 00 00 
  4b0613:	48 8b 05 ae de 9d 01 	mov    rax,QWORD PTR [rip+0x19ddeae]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b061a:	c7 80 4c 2c 17 00 00 	mov    DWORD PTR [rax+0x172c4c],0x0
  4b0621:	00 00 00 
  4b0624:	48 8b 05 9d de 9d 01 	mov    rax,QWORD PTR [rip+0x19dde9d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b062b:	c7 80 e0 2c 17 00 00 	mov    DWORD PTR [rax+0x172ce0],0x0
  4b0632:	00 00 00 
  4b0635:	48 8b 05 8c de 9d 01 	mov    rax,QWORD PTR [rip+0x19dde8c]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b063c:	c7 80 e4 2c 17 00 00 	mov    DWORD PTR [rax+0x172ce4],0x0
  4b0643:	00 00 00 
  4b0646:	48 8b 05 7b de 9d 01 	mov    rax,QWORD PTR [rip+0x19dde7b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b064d:	c7 80 e8 2c 17 00 00 	mov    DWORD PTR [rax+0x172ce8],0x0
  4b0654:	00 00 00 
  4b0657:	48 8b 05 6a de 9d 01 	mov    rax,QWORD PTR [rip+0x19dde6a]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b065e:	c6 80 ec 2c 17 00 01 	mov    BYTE PTR [rax+0x172cec],0x1
  4b0665:	e8 be 7f 87 00       	call   d28628 <_ZN10KGblVarCfgD1Ev@@Base+0x1a>
  4b066a:	48 89 c7             	mov    rdi,rax
  4b066d:	e8 58 80 87 00       	call   d286ca <_ZN10KGblVarCfgD1Ev@@Base+0xbc>
  4b0672:	e8 65 16 8a 00       	call   d51cdc <_ZNSt3mapIyPN17KCommonEnhanceGem9KSettingsESt4lessIyESaISt4pairIKyS2_EEED1Ev@@Base+0x36>
  4b0677:	48 89 c7             	mov    rdi,rax
  4b067a:	e8 d7 18 8a 00       	call   d51f56 <_ZN15KCustomAwardCfgD1Ev@@Base+0x104>
  4b067f:	e8 eb ec ff ff       	call   4af36f <Decrypt@@Base+0x1ba0>
  4b0684:	85 c0                	test   eax,eax
  4b0686:	0f 94 c0             	sete   al
  4b0689:	84 c0                	test   al,al
  4b068b:	74 0a                	je     4b0697 <Decrypt@@Base+0x2ec8>
  4b068d:	bb 00 00 00 00       	mov    ebx,0x0
  4b0692:	e9 48 08 00 00       	jmp    4b0edf <Decrypt@@Base+0x3710>
  4b0697:	48 8b 05 7a 8f 9d 01 	mov    rax,QWORD PTR [rip+0x19d8f7a]        # 1e89618 <g_clsTongProcess@@Base-0xe28b68>
  4b069e:	48 89 c7             	mov    rdi,rax
  4b06a1:	e8 3a ef 37 00       	call   82f5e0 <_ZN12CTongProcessD1Ev@@Base+0x13c>
  4b06a6:	85 c0                	test   eax,eax
  4b06a8:	0f 94 c0             	sete   al
  4b06ab:	84 c0                	test   al,al
  4b06ad:	74 0c                	je     4b06bb <Decrypt@@Base+0x2eec>
  4b06af:	48 8d 3d a2 d5 ea 00 	lea    rdi,[rip+0xead5a2]        # 135dc58 <IID_IUnknown@@Base+0x658>
  4b06b6:	e8 ad b8 f9 ff       	call   44bf68 <puts@plt>
  4b06bb:	48 8b 05 8e a3 9d 01 	mov    rax,QWORD PTR [rip+0x19da38e]        # 1e8aa50 <g_CharacterConfig@@Base-0x6da6d0>
  4b06c2:	48 89 c7             	mov    rdi,rax
  4b06c5:	e8 dc d1 16 00       	call   61d8a6 <_ZN16KCharacterConfigD1Ev@@Base+0x5c>
  4b06ca:	83 f0 01             	xor    eax,0x1
  4b06cd:	84 c0                	test   al,al
  4b06cf:	74 0a                	je     4b06db <Decrypt@@Base+0x2f0c>
  4b06d1:	bb 00 00 00 00       	mov    ebx,0x0
  4b06d6:	e9 04 08 00 00       	jmp    4b0edf <Decrypt@@Base+0x3710>
  4b06db:	48 8b 05 86 d8 9d 01 	mov    rax,QWORD PTR [rip+0x19dd886]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  4b06e2:	48 89 c7             	mov    rdi,rax
  4b06e5:	e8 c8 67 23 00       	call   6e6eb2 <_ZN12KSubWorldSetD1Ev@@Base+0x19c>
  4b06ea:	bf 28 00 00 00       	mov    edi,0x28
  4b06ef:	e8 0c 49 ea 00       	call   1355000 <_Znam@@Base>
  4b06f4:	48 89 c3             	mov    rbx,rax
  4b06f7:	48 89 d8             	mov    rax,rbx
  4b06fa:	48 89 c7             	mov    rdi,rax
  4b06fd:	e8 56 a4 00 00       	call   4bab58 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x44>
  4b0702:	eb 19                	jmp    4b071d <Decrypt@@Base+0x2f4e>
  4b0704:	41 89 d4             	mov    r12d,edx
  4b0707:	49 89 c5             	mov    r13,rax
  4b070a:	48 89 df             	mov    rdi,rbx
  4b070d:	e8 ae 3c ea 00       	call   13543c0 <_ZdaPv@@Base>
  4b0712:	4c 89 e8             	mov    rax,r13
  4b0715:	49 63 d4             	movsxd rdx,r12d
  4b0718:	e9 a3 07 00 00       	jmp    4b0ec0 <Decrypt@@Base+0x36f1>
  4b071d:	48 89 da             	mov    rdx,rbx
  4b0720:	48 8b 05 a1 dd 9d 01 	mov    rax,QWORD PTR [rip+0x19ddda1]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b0727:	48 89 90 e0 a9 12 00 	mov    QWORD PTR [rax+0x12a9e0],rdx
  4b072e:	48 8b 05 93 dd 9d 01 	mov    rax,QWORD PTR [rip+0x19ddd93]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b0735:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  4b073c:	ba 2c 01 00 00       	mov    edx,0x12c
  4b0741:	be 08 07 00 00       	mov    esi,0x708
  4b0746:	48 89 c7             	mov    rdi,rax
  4b0749:	e8 62 a4 00 00       	call   4babb0 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x9c>
  4b074e:	bf 28 00 00 00       	mov    edi,0x28
  4b0753:	e8 a8 48 ea 00       	call   1355000 <_Znam@@Base>
  4b0758:	48 89 c3             	mov    rbx,rax
  4b075b:	48 89 d8             	mov    rax,rbx
  4b075e:	48 89 c7             	mov    rdi,rax
  4b0761:	e8 f0 a4 00 00       	call   4bac56 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x142>
  4b0766:	eb 19                	jmp    4b0781 <Decrypt@@Base+0x2fb2>
  4b0768:	41 89 d4             	mov    r12d,edx
  4b076b:	49 89 c5             	mov    r13,rax
  4b076e:	48 89 df             	mov    rdi,rbx
  4b0771:	e8 4a 3c ea 00       	call   13543c0 <_ZdaPv@@Base>
  4b0776:	4c 89 e8             	mov    rax,r13
  4b0779:	49 63 d4             	movsxd rdx,r12d
  4b077c:	e9 3f 07 00 00       	jmp    4b0ec0 <Decrypt@@Base+0x36f1>
  4b0781:	48 89 da             	mov    rdx,rbx
  4b0784:	48 8b 05 3d dd 9d 01 	mov    rax,QWORD PTR [rip+0x19ddd3d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b078b:	48 89 90 f0 a9 12 00 	mov    QWORD PTR [rax+0x12a9f0],rdx
  4b0792:	48 8b 05 2f dd 9d 01 	mov    rax,QWORD PTR [rip+0x19ddd2f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b0799:	48 8b 80 f0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f0]
  4b07a0:	ba 2c 01 00 00       	mov    edx,0x12c
  4b07a5:	be 08 07 00 00       	mov    esi,0x708
  4b07aa:	48 89 c7             	mov    rdi,rax
  4b07ad:	e8 fc a4 00 00       	call   4bacae <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x19a>
  4b07b2:	bf 28 00 00 00       	mov    edi,0x28
  4b07b7:	e8 44 48 ea 00       	call   1355000 <_Znam@@Base>
  4b07bc:	48 89 c3             	mov    rbx,rax
  4b07bf:	48 89 d8             	mov    rax,rbx
  4b07c2:	48 89 c7             	mov    rdi,rax
  4b07c5:	e8 8a a5 00 00       	call   4bad54 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x240>
  4b07ca:	eb 19                	jmp    4b07e5 <Decrypt@@Base+0x3016>
  4b07cc:	41 89 d4             	mov    r12d,edx
  4b07cf:	49 89 c5             	mov    r13,rax
  4b07d2:	48 89 df             	mov    rdi,rbx
  4b07d5:	e8 e6 3b ea 00       	call   13543c0 <_ZdaPv@@Base>
  4b07da:	4c 89 e8             	mov    rax,r13
  4b07dd:	49 63 d4             	movsxd rdx,r12d
  4b07e0:	e9 db 06 00 00       	jmp    4b0ec0 <Decrypt@@Base+0x36f1>
  4b07e5:	48 89 da             	mov    rdx,rbx
  4b07e8:	48 8b 05 d9 dc 9d 01 	mov    rax,QWORD PTR [rip+0x19ddcd9]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b07ef:	48 89 90 f8 a9 12 00 	mov    QWORD PTR [rax+0x12a9f8],rdx
  4b07f6:	48 8b 05 53 aa 9d 01 	mov    rax,QWORD PTR [rip+0x19daa53]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  4b07fd:	8b 48 0c             	mov    ecx,DWORD PTR [rax+0xc]
  4b0800:	ba 67 66 66 66       	mov    edx,0x66666667
  4b0805:	89 c8                	mov    eax,ecx
  4b0807:	f7 ea                	imul   edx
  4b0809:	c1 fa 03             	sar    edx,0x3
  4b080c:	89 c8                	mov    eax,ecx
  4b080e:	c1 f8 1f             	sar    eax,0x1f
  4b0811:	29 c2                	sub    edx,eax
  4b0813:	48 8b 05 36 aa 9d 01 	mov    rax,QWORD PTR [rip+0x19daa36]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  4b081a:	8b 48 0c             	mov    ecx,DWORD PTR [rax+0xc]
  4b081d:	48 8b 05 a4 dc 9d 01 	mov    rax,QWORD PTR [rip+0x19ddca4]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b0824:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  4b082b:	89 ce                	mov    esi,ecx
  4b082d:	48 89 c7             	mov    rdi,rax
  4b0830:	e8 77 a5 00 00       	call   4badac <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x298>
  4b0835:	e8 d2 e1 ff ff       	call   4aea0c <Decrypt@@Base+0x123d>
  4b083a:	e8 4e e8 ff ff       	call   4af08d <Decrypt@@Base+0x18be>
  4b083f:	e8 40 e5 ff ff       	call   4aed84 <Decrypt@@Base+0x15b5>
  4b0844:	e8 a3 e6 ff ff       	call   4aeeec <Decrypt@@Base+0x171d>
  4b0849:	bf 28 00 00 00       	mov    edi,0x28
  4b084e:	e8 ad 47 ea 00       	call   1355000 <_Znam@@Base>
  4b0853:	48 89 c3             	mov    rbx,rax
  4b0856:	48 89 d8             	mov    rax,rbx
  4b0859:	48 89 c7             	mov    rdi,rax
  4b085c:	e8 f1 a5 00 00       	call   4bae52 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x33e>
  4b0861:	eb 19                	jmp    4b087c <Decrypt@@Base+0x30ad>
  4b0863:	41 89 d4             	mov    r12d,edx
  4b0866:	49 89 c5             	mov    r13,rax
  4b0869:	48 89 df             	mov    rdi,rbx
  4b086c:	e8 4f 3b ea 00       	call   13543c0 <_ZdaPv@@Base>
  4b0871:	4c 89 e8             	mov    rax,r13
  4b0874:	49 63 d4             	movsxd rdx,r12d
  4b0877:	e9 44 06 00 00       	jmp    4b0ec0 <Decrypt@@Base+0x36f1>
  4b087c:	48 89 da             	mov    rdx,rbx
  4b087f:	48 8b 05 42 dc 9d 01 	mov    rax,QWORD PTR [rip+0x19ddc42]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b0886:	48 89 90 e8 a9 12 00 	mov    QWORD PTR [rax+0x12a9e8],rdx
  4b088d:	48 8b 05 bc a9 9d 01 	mov    rax,QWORD PTR [rip+0x19da9bc]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  4b0894:	8b 48 08             	mov    ecx,DWORD PTR [rax+0x8]
  4b0897:	ba 67 66 66 66       	mov    edx,0x66666667
  4b089c:	89 c8                	mov    eax,ecx
  4b089e:	f7 ea                	imul   edx
  4b08a0:	c1 fa 02             	sar    edx,0x2
  4b08a3:	89 c8                	mov    eax,ecx
  4b08a5:	c1 f8 1f             	sar    eax,0x1f
  4b08a8:	29 c2                	sub    edx,eax
  4b08aa:	48 8b 05 9f a9 9d 01 	mov    rax,QWORD PTR [rip+0x19da99f]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  4b08b1:	8b 48 08             	mov    ecx,DWORD PTR [rax+0x8]
  4b08b4:	48 8b 05 0d dc 9d 01 	mov    rax,QWORD PTR [rip+0x19ddc0d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b08bb:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  4b08c2:	89 ce                	mov    esi,ecx
  4b08c4:	48 89 c7             	mov    rdi,rax
  4b08c7:	e8 de a5 00 00       	call   4baeaa <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x396>

# INI factory load parse and null handling

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

0000000000f56b28 <_ZN17KStateChessConfigD1Ev@@Base+0x2c62>:
  f56b28:	55                   	push   rbp
  f56b29:	48 89 e5             	mov    rbp,rsp
  f56b2c:	48 83 ec 20          	sub    rsp,0x20
  f56b30:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f56b34:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  f56b37:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  f56b3a:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  f56b41:	00 
  f56b42:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  f56b45:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  f56b48:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56b4c:	89 ce                	mov    esi,ecx
  f56b4e:	48 89 c7             	mov    rdi,rax
  f56b51:	e8 31 ef ff ff       	call   f55a87 <_ZN17KStateChessConfigD1Ev@@Base+0x1bc1>
  f56b56:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f56b5a:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f56b5f:	74 6a                	je     f56bcb <_ZN17KStateChessConfigD1Ev@@Base+0x2d05>
  f56b61:	e8 3c 02 00 00       	call   f56da2 <_ZN17KStateChessConfigD1Ev@@Base+0x2edc>
  f56b66:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f56b6a:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  f56b6f:	74 3b                	je     f56bac <_ZN17KStateChessConfigD1Ev@@Base+0x2ce6>
  f56b71:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f56b75:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f56b79:	48 89 d6             	mov    rsi,rdx
  f56b7c:	48 89 c7             	mov    rdi,rax
  f56b7f:	e8 34 02 00 00       	call   f56db8 <_ZN17KStateChessConfigD1Ev@@Base+0x2ef2>
  f56b84:	85 c0                	test   eax,eax
  f56b86:	0f 94 c0             	sete   al
  f56b89:	84 c0                	test   al,al
  f56b8b:	74 1f                	je     f56bac <_ZN17KStateChessConfigD1Ev@@Base+0x2ce6>
  f56b8d:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f56b91:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56b94:	48 83 c0 10          	add    rax,0x10
  f56b98:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56b9b:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f56b9f:	48 89 d7             	mov    rdi,rdx
  f56ba2:	ff d0                	call   rax
  f56ba4:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  f56bab:	00 
  f56bac:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f56bb0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56bb3:	48 83 c0 60          	add    rax,0x60
  f56bb7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56bba:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f56bbe:	48 89 d7             	mov    rdi,rdx
  f56bc1:	ff d0                	call   rax
  f56bc3:	48 c7 45 f8 00 00 00 	mov    QWORD PTR [rbp-0x8],0x0
  f56bca:	00 
  f56bcb:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  f56bd0:	75 0f                	jne    f56be1 <_ZN17KStateChessConfigD1Ev@@Base+0x2d1b>
  f56bd2:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  f56bd6:	74 09                	je     f56be1 <_ZN17KStateChessConfigD1Ev@@Base+0x2d1b>
  f56bd8:	e8 c5 01 00 00       	call   f56da2 <_ZN17KStateChessConfigD1Ev@@Base+0x2edc>
  f56bdd:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f56be1:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f56be5:	c9                   	leave
  f56be6:	c3                   	ret

# complete stream read before plain parse

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

0000000000f56db8 <_ZN17KStateChessConfigD1Ev@@Base+0x2ef2>:
  f56db8:	55                   	push   rbp
  f56db9:	48 89 e5             	mov    rbp,rsp
  f56dbc:	53                   	push   rbx
  f56dbd:	48 83 ec 28          	sub    rsp,0x28
  f56dc1:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f56dc5:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  f56dc9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f56dcd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56dd0:	48 83 c0 08          	add    rax,0x8
  f56dd4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56dd7:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f56ddb:	48 89 d7             	mov    rdi,rdx
  f56dde:	ff d0                	call   rax
  f56de0:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  f56de7:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f56deb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56dee:	48 83 c0 28          	add    rax,0x28
  f56df2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56df5:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  f56df9:	48 89 d7             	mov    rdi,rdx
  f56dfc:	ff d0                	call   rax
  f56dfe:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  f56e01:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f56e04:	83 c0 04             	add    eax,0x4
  f56e07:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f56e0b:	48 83 c2 48          	add    rdx,0x48
  f56e0f:	89 c6                	mov    esi,eax
  f56e11:	48 89 d7             	mov    rdi,rdx
  f56e14:	e8 61 9f 00 00       	call   f60d7a <_ZN8KMemListD1Ev@@Base+0x138>
  f56e19:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f56e1d:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f56e22:	74 44                	je     f56e68 <_ZN17KStateChessConfigD1Ev@@Base+0x2fa2>
  f56e24:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f56e28:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56e2b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56e2e:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f56e31:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  f56e35:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  f56e39:	48 89 de             	mov    rsi,rbx
  f56e3c:	48 89 cf             	mov    rdi,rcx
  f56e3f:	ff d0                	call   rax
  f56e41:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  f56e44:	0f 94 c0             	sete   al
  f56e47:	84 c0                	test   al,al
  f56e49:	74 1d                	je     f56e68 <_ZN17KStateChessConfigD1Ev@@Base+0x2fa2>
  f56e4b:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f56e4e:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  f56e52:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f56e56:	48 89 ce             	mov    rsi,rcx
  f56e59:	48 89 c7             	mov    rdi,rax
  f56e5c:	e8 31 03 00 00       	call   f57192 <_ZN17KStateChessConfigD1Ev@@Base+0x32cc>
  f56e61:	c7 45 e0 01 00 00 00 	mov    DWORD PTR [rbp-0x20],0x1
  f56e68:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  f56e6b:	48 83 c4 28          	add    rsp,0x28
  f56e6f:	5b                   	pop    rbx
  f56e70:	c9                   	leave
  f56e71:	c3                   	ret

# 32byte integer getter and atoi

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

0000000000f57e12 <_ZN17KStateChessConfigD1Ev@@Base+0x3f4c>:
  f57e12:	55                   	push   rbp
  f57e13:	48 89 e5             	mov    rbp,rsp
  f57e16:	53                   	push   rbx
  f57e17:	48 83 ec 58          	sub    rsp,0x58
  f57e1b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  f57e1f:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  f57e23:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  f57e27:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  f57e2a:	4c 89 45 a8          	mov    QWORD PTR [rbp-0x58],r8
  f57e2e:	48 8d 4d d0          	lea    rcx,[rbp-0x30]
  f57e32:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f57e36:	48 8b 5d c0          	mov    rbx,QWORD PTR [rbp-0x40]
  f57e3a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f57e3e:	41 b8 20 00 00 00    	mov    r8d,0x20
  f57e44:	48 89 de             	mov    rsi,rbx
  f57e47:	48 89 c7             	mov    rdi,rax
  f57e4a:	e8 c3 fd ff ff       	call   f57c12 <_ZN17KStateChessConfigD1Ev@@Base+0x3d4c>
  f57e4f:	85 c0                	test   eax,eax
  f57e51:	0f 95 c0             	setne  al
  f57e54:	84 c0                	test   al,al
  f57e56:	74 19                	je     f57e71 <_ZN17KStateChessConfigD1Ev@@Base+0x3fab>
  f57e58:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  f57e5c:	48 89 c7             	mov    rdi,rax
  f57e5f:	e8 34 34 4f ff       	call   44b298 <atoi@plt>
  f57e64:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  f57e68:	89 02                	mov    DWORD PTR [rdx],eax
  f57e6a:	b8 01 00 00 00       	mov    eax,0x1
  f57e6f:	eb 0e                	jmp    f57e7f <_ZN17KStateChessConfigD1Ev@@Base+0x3fb9>
  f57e71:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  f57e75:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  f57e78:	89 10                	mov    DWORD PTR [rax],edx
  f57e7a:	b8 00 00 00 00       	mov    eax,0x0
  f57e7f:	48 83 c4 58          	add    rsp,0x58
  f57e83:	5b                   	pop    rbx
  f57e84:	c9                   	leave
  f57e85:	c3                   	ret

# smart pointer cold constructor

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

000000000045b8d2 <_ZN6KMutexD1Ev@@Base+0x1c6>:
  45b8d2:	55                   	push   rbp
  45b8d3:	48 89 e5             	mov    rbp,rsp
  45b8d6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  45b8da:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  45b8de:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  45b8e5:	c9                   	leave
  45b8e6:	c3                   	ret

# smart pointer assignment

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

000000000045b902 <_ZN6KMutexD1Ev@@Base+0x1f6>:
  45b902:	55                   	push   rbp
  45b903:	48 89 e5             	mov    rbp,rsp
  45b906:	48 83 ec 10          	sub    rsp,0x10
  45b90a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  45b90e:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  45b912:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  45b916:	48 89 c7             	mov    rdi,rax
  45b919:	e8 c0 01 00 00       	call   45bade <_ZN6KMutexD1Ev@@Base+0x3d2>
  45b91e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  45b922:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  45b926:	48 89 10             	mov    QWORD PTR [rax],rdx
  45b929:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  45b92d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  45b930:	c9                   	leave
  45b931:	c3                   	ret

# smart pointer nonnull test

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

000000000045b932 <_ZN6KMutexD1Ev@@Base+0x226>:
  45b932:	55                   	push   rbp
  45b933:	48 89 e5             	mov    rbp,rsp
  45b936:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  45b93a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  45b93e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  45b941:	48 85 c0             	test   rax,rax
  45b944:	0f 95 c0             	setne  al
  45b947:	c9                   	leave
  45b948:	c3                   	ret

# static global ctor receiver and call

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

00000000008a3462 <_ZN13KChannelAliasD1Ev@@Base+0xd43c>:
  8a3462:	48 8b 05 e7 7d 5e 01 	mov    rax,QWORD PTR [rip+0x15e7de7]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  8a3469:	48 89 c7             	mov    rdi,rax
  8a346c:	e8 37 a0 ff ff       	call   89d4a8 <_ZN13KChannelAliasD1Ev@@Base+0x7482>

# ctors wrapper with1ffff arguments

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

00000000008a34df <_ZN13KChannelAliasD1Ev@@Base+0xd4b9>:
  8a34df:	55                   	push   rbp
  8a34e0:	48 89 e5             	mov    rbp,rsp
  8a34e3:	be ff ff 00 00       	mov    esi,0xffff
  8a34e8:	bf 01 00 00 00       	mov    edi,0x1
  8a34ed:	e8 96 a2 ff ff       	call   89d788 <_ZN13KChannelAliasD1Ev@@Base+0x7762>
  8a34f2:	c9                   	leave
  8a34f3:	c3                   	ret
