
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000064935a <_ZN11KResListSvrD1Ev@@Base+0x1f1aa>:
  64935a:	55                   	push   rbp
  64935b:	48 89 e5             	mov    rbp,rsp
  64935e:	53                   	push   rbx
  64935f:	48 83 ec 58          	sub    rsp,0x58
  649363:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  649367:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  64936b:	89 d0                	mov    eax,edx
  64936d:	89 4d a8             	mov    DWORD PTR [rbp-0x58],ecx
  649370:	44 89 45 a4          	mov    DWORD PTR [rbp-0x5c],r8d
  649374:	44 89 4d a0          	mov    DWORD PTR [rbp-0x60],r9d
  649378:	88 45 ac             	mov    BYTE PTR [rbp-0x54],al
  64937b:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64937f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  649382:	48 83 c0 10          	add    rax,0x10
  649386:	48 8b 00             	mov    rax,QWORD PTR [rax]
  649389:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  64938d:	48 89 d7             	mov    rdi,rdx
  649390:	ff d0                	call   rax
  649392:	85 c0                	test   eax,eax
  649394:	0f 95 c0             	setne  al
  649397:	84 c0                	test   al,al
  649399:	74 0a                	je     6493a5 <_ZN11KResListSvrD1Ev@@Base+0x1f1f5>
  64939b:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64939f:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6493a3:	eb 4a                	jmp    6493ef <_ZN11KResListSvrD1Ev@@Base+0x1f23f>
  6493a5:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6493a9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6493ac:	48 83 c0 08          	add    rax,0x8
  6493b0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6493b3:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6493b7:	48 89 d7             	mov    rdi,rdx
  6493ba:	ff d0                	call   rax
  6493bc:	85 c0                	test   eax,eax
  6493be:	0f 95 c0             	setne  al
  6493c1:	84 c0                	test   al,al
  6493c3:	0f 84 de 00 00 00    	je     6494a7 <_ZN11KResListSvrD1Ev@@Base+0x1f2f7>
  6493c9:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6493cd:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  6493d3:	48 8b 05 ee 50 84 01 	mov    rax,QWORD PTR [rip+0x18450ee]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6493da:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6493e1:	89 d6                	mov    esi,edx
  6493e3:	48 89 c7             	mov    rdi,rax
  6493e6:	e8 43 20 e7 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  6493eb:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6493ef:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6493f3:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6493f7:	80 7d ac 03          	cmp    BYTE PTR [rbp-0x54],0x3
  6493fb:	74 06                	je     649403 <_ZN11KResListSvrD1Ev@@Base+0x1f253>
  6493fd:	80 7d ac 19          	cmp    BYTE PTR [rbp-0x54],0x19
  649401:	75 0d                	jne    649410 <_ZN11KResListSvrD1Ev@@Base+0x1f260>
  649403:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649407:	c7 40 01 1e 00 00 00 	mov    DWORD PTR [rax+0x1],0x1e
  64940e:	eb 0b                	jmp    64941b <_ZN11KResListSvrD1Ev@@Base+0x1f26b>
  649410:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649414:	c7 40 01 16 00 00 00 	mov    DWORD PTR [rax+0x1],0x16
  64941b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64941f:	c6 00 26             	mov    BYTE PTR [rax],0x26
  649422:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  649426:	48 89 c7             	mov    rdi,rax
  649429:	e8 9c 0a e7 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  64942e:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  649432:	89 42 05             	mov    DWORD PTR [rdx+0x5],eax
  649435:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649439:	0f b6 55 ac          	movzx  edx,BYTE PTR [rbp-0x54]
  64943d:	88 50 09             	mov    BYTE PTR [rax+0x9],dl
  649440:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649444:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  649447:	89 50 0a             	mov    DWORD PTR [rax+0xa],edx
  64944a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64944e:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  649451:	89 50 0e             	mov    DWORD PTR [rax+0xe],edx
  649454:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649458:	8b 55 a0             	mov    edx,DWORD PTR [rbp-0x60]
  64945b:	89 50 12             	mov    DWORD PTR [rax+0x12],edx
  64945e:	80 7d ac 03          	cmp    BYTE PTR [rbp-0x54],0x3
  649462:	74 06                	je     64946a <_ZN11KResListSvrD1Ev@@Base+0x1f2ba>
  649464:	80 7d ac 19          	cmp    BYTE PTR [rbp-0x54],0x19
  649468:	75 14                	jne    64947e <_ZN11KResListSvrD1Ev@@Base+0x1f2ce>
  64946a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64946e:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  649471:	89 50 17             	mov    DWORD PTR [rax+0x17],edx
  649474:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649478:	8b 55 18             	mov    edx,DWORD PTR [rbp+0x18]
  64947b:	89 50 1b             	mov    DWORD PTR [rax+0x1b],edx
  64947e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649482:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  649485:	8d 48 01             	lea    ecx,[rax+0x1]
  649488:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  64948c:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  649490:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  649494:	41 b8 64 00 00 00    	mov    r8d,0x64
  64949a:	48 89 de             	mov    rsi,rbx
  64949d:	48 89 c7             	mov    rdi,rax
  6494a0:	e8 a5 ef ff ff       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  6494a5:	eb 01                	jmp    6494a8 <_ZN11KResListSvrD1Ev@@Base+0x1f2f8>
  6494a7:	90                   	nop
  6494a8:	48 83 c4 58          	add    rsp,0x58
  6494ac:	5b                   	pop    rbx
  6494ad:	c9                   	leave
  6494ae:	c3                   	ret
