
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004affe1:
  4affe1:	55                   	push   rbp
  4affe2:	48 89 e5             	mov    rbp,rsp
  4affe5:	41 55                	push   r13
  4affe7:	41 54                	push   r12
  4affe9:	53                   	push   rbx
  4affea:	48 81 ec c8 00 00 00 	sub    rsp,0xc8
  4afff1:	e8 40 d7 ab 00       	call   f6d736
  4afff6:	48 8b 05 eb c9 9d 01 	mov    rax,QWORD PTR [rip+0x19dc9eb]        # 1e8c9e8
  4afffd:	48 89 c7             	mov    rdi,rax
  4b0000:	e8 c1 3c 00 00       	call   4b3cc6
  4b0005:	48 8b 05 bc e4 9d 01 	mov    rax,QWORD PTR [rip+0x19de4bc]        # 1e8e4c8
  4b000c:	c7 80 08 ef 12 00 12 	mov    DWORD PTR [rax+0x12ef08],0x12
  4b0013:	00 00 00 
  4b0016:	48 8b 05 ab e4 9d 01 	mov    rax,QWORD PTR [rip+0x19de4ab]        # 1e8e4c8
  4b001d:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  4b0024:	48 8d 35 4e d7 ea 00 	lea    rsi,[rip+0xead74e]        # 135d779
  4b002b:	bf 06 00 00 00       	mov    edi,0x6
  4b0030:	e8 63 ba f9 ff       	call   44ba98
  4b0035:	b9 00 00 10 00       	mov    ecx,0x100000
  4b003a:	48 8d 15 23 da ea 00 	lea    rdx,[rip+0xeada23]        # 135da64
  4b0041:	48 8d 35 26 da ea 00 	lea    rsi,[rip+0xeada26]        # 135da6e
  4b0048:	48 8b 05 a9 d8 9d 01 	mov    rax,QWORD PTR [rip+0x19dd8a9]        # 1e8d8f8
  4b004f:	48 89 c7             	mov    rdi,rax
  4b0052:	e8 b1 f1 aa 00       	call   f5f208
  4b0057:	b9 00 00 10 00       	mov    ecx,0x100000
  4b005c:	48 8d 15 1a da ea 00 	lea    rdx,[rip+0xeada1a]        # 135da7d
  4b0063:	48 8d 35 04 da ea 00 	lea    rsi,[rip+0xeada04]        # 135da6e
  4b006a:	48 8b 05 cf e0 9d 01 	mov    rax,QWORD PTR [rip+0x19de0cf]        # 1e8e140
  4b0071:	48 89 c7             	mov    rdi,rax
  4b0074:	e8 8f f1 aa 00       	call   f5f208
  4b0079:	48 8b 05 48 e4 9d 01 	mov    rax,QWORD PTR [rip+0x19de448]        # 1e8e4c8
  4b0080:	c7 80 bc 2b 17 00 00 	mov    DWORD PTR [rax+0x172bbc],0x0
  4b0087:	00 00 00 
  4b008a:	ba 80 00 00 00       	mov    edx,0x80
  4b008f:	be 00 00 00 00       	mov    esi,0x0
  4b0094:	48 8b 05 2d e4 9d 01 	mov    rax,QWORD PTR [rip+0x19de42d]        # 1e8e4c8
  4b009b:	48 8d b8 c0 2b 17 00 	lea    rdi,[rax+0x172bc0]
  4b00a2:	e8 c1 b1 f9 ff       	call   44b268
  4b00a7:	b9 00 00 10 00       	mov    ecx,0x100000
  4b00ac:	48 8d 15 d1 d9 ea 00 	lea    rdx,[rip+0xead9d1]        # 135da84
  4b00b3:	48 8d 35 d0 d9 ea 00 	lea    rsi,[rip+0xead9d0]        # 135da8a
  4b00ba:	48 8b 05 a7 c8 9d 01 	mov    rax,QWORD PTR [rip+0x19dc8a7]        # 1e8c968
  4b00c1:	48 89 c7             	mov    rdi,rax
  4b00c4:	e8 3f f1 aa 00       	call   f5f208
  4b00c9:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4b00cd:	48 89 c7             	mov    rdi,rax
  4b00d0:	e8 fd b7 fa ff       	call   45b8d2
  4b00d5:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  4b00dc:	ba 01 00 00 00       	mov    edx,0x1
  4b00e1:	be 00 00 00 00       	mov    esi,0x0
  4b00e6:	48 8d 3d a8 d9 ea 00 	lea    rdi,[rip+0xead9a8]        # 135da95
  4b00ed:	e8 36 6a aa 00       	call   f56b28
  4b00f2:	48 89 c2             	mov    rdx,rax
  4b00f5:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4b00f9:	48 89 d6             	mov    rsi,rdx
  4b00fc:	48 89 c7             	mov    rdi,rax
  4b00ff:	e8 fe b7 fa ff       	call   45b902
  4b0104:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4b0108:	48 89 c7             	mov    rdi,rax
  4b010b:	e8 3a b8 fa ff       	call   45b94a
  4b0110:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4b0113:	48 83 c2 50          	add    rdx,0x50
  4b0117:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4b011a:	48 8b 15 a7 e3 9d 01 	mov    rdx,QWORD PTR [rip+0x19de3a7]        # 1e8e4c8
  4b0121:	49 89 d0             	mov    r8,rdx
  4b0124:	b9 00 00 00 00       	mov    ecx,0x0
  4b0129:	48 8d 15 74 d9 ea 00 	lea    rdx,[rip+0xead974]        # 135daa4
  4b0130:	48 8d 35 77 d9 ea 00 	lea    rsi,[rip+0xead977]        # 135daae
  4b0137:	48 89 c7             	mov    rdi,rax
  4b013a:	ff d3                	call   rbx
  4b013c:	48 8b 05 85 e3 9d 01 	mov    rax,QWORD PTR [rip+0x19de385]        # 1e8e4c8
  4b0143:	c7 40 04 00 00 00 00 	mov    DWORD PTR [rax+0x4],0x0
  4b014a:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4b014e:	48 89 c7             	mov    rdi,rax
  4b0151:	e8 f4 b7 fa ff       	call   45b94a
  4b0156:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4b0159:	48 81 c2 a8 00 00 00 	add    rdx,0xa8
  4b0160:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4b0163:	48 8b 15 5e e3 9d 01 	mov    rdx,QWORD PTR [rip+0x19de35e]        # 1e8e4c8
  4b016a:	48 8d 4a 04          	lea    rcx,[rdx+0x4]
  4b016e:	48 8d 15 40 d9 ea 00 	lea    rdx,[rip+0xead940]        # 135dab5
  4b0175:	48 8d 35 32 d9 ea 00 	lea    rsi,[rip+0xead932]        # 135daae
  4b017c:	48 89 c7             	mov    rdi,rax
  4b017f:	ff d3                	call   rbx
  4b0181:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  4b0184:	48 8b 05 3d e3 9d 01 	mov    rax,QWORD PTR [rip+0x19de33d]        # 1e8e4c8
  4b018b:	8b 50 04             	mov    edx,DWORD PTR [rax+0x4]
  4b018e:	48 8b 05 33 e3 9d 01 	mov    rax,QWORD PTR [rip+0x19de333]        # 1e8e4c8
  4b0195:	8b 00                	mov    eax,DWORD PTR [rax]
  4b0197:	89 d1                	mov    ecx,edx
  4b0199:	89 c2                	mov    edx,eax
  4b019b:	48 8d 35 26 d9 ea 00 	lea    rsi,[rip+0xead926]        # 135dac8
  4b01a2:	bf 06 00 00 01       	mov    edi,0x1000006
  4b01a7:	b8 00 00 00 00       	mov    eax,0x0
  4b01ac:	e8 eb 00 ab 00       	call   f6029c
  4b01b1:	48 8b 05 10 e3 9d 01 	mov    rax,QWORD PTR [rip+0x19de310]        # 1e8e4c8
  4b01b8:	c7 40 0c 00 00 00 00 	mov    DWORD PTR [rax+0xc],0x0
  4b01bf:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4b01c3:	48 89 c7             	mov    rdi,rax
  4b01c6:	e8 7f b7 fa ff       	call   45b94a
  4b01cb:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4b01ce:	48 83 c2 50          	add    rdx,0x50
  4b01d2:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4b01d5:	48 8b 15 ec e2 9d 01 	mov    rdx,QWORD PTR [rip+0x19de2ec]        # 1e8e4c8
  4b01dc:	4c 8d 42 10          	lea    r8,[rdx+0x10]
  4b01e0:	b9 01 00 00 00       	mov    ecx,0x1
  4b01e5:	48 8d 15 0c d9 ea 00 	lea    rdx,[rip+0xead90c]        # 135daf8
  4b01ec:	48 8d 35 17 d9 ea 00 	lea    rsi,[rip+0xead917]        # 135db0a
  4b01f3:	48 89 c7             	mov    rdi,rax
  4b01f6:	ff d3                	call   rbx
  4b01f8:	48 8b 05 c9 e2 9d 01 	mov    rax,QWORD PTR [rip+0x19de2c9]        # 1e8e4c8
  4b01ff:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  4b0202:	89 c2                	mov    edx,eax
  4b0204:	48 8d 35 06 d9 ea 00 	lea    rsi,[rip+0xead906]        # 135db11
  4b020b:	bf 06 00 00 00       	mov    edi,0x6
  4b0210:	b8 00 00 00 00       	mov    eax,0x0
  4b0215:	e8 82 00 ab 00       	call   f6029c
  4b021a:	48 8b 05 a7 e2 9d 01 	mov    rax,QWORD PTR [rip+0x19de2a7]        # 1e8e4c8
  4b0221:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  4b0224:	85 c0                	test   eax,eax
  4b0226:	7e 59                	jle    4b0281
  4b0228:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4b022c:	48 89 c7             	mov    rdi,rax
  4b022f:	e8 16 b7 fa ff       	call   45b94a
  4b0234:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4b0237:	48 81 c2 b8 00 00 00 	add    rdx,0xb8
  4b023e:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4b0241:	48 8b 15 80 e2 9d 01 	mov    rdx,QWORD PTR [rip+0x19de280]        # 1e8e4c8
  4b0248:	8b 52 10             	mov    edx,DWORD PTR [rdx+0x10]
  4b024b:	83 ea 01             	sub    edx,0x1
  4b024e:	89 d1                	mov    ecx,edx
  4b0250:	48 8d 15 a1 d8 ea 00 	lea    rdx,[rip+0xead8a1]        # 135daf8
  4b0257:	48 8d 35 ac d8 ea 00 	lea    rsi,[rip+0xead8ac]        # 135db0a
  4b025e:	48 89 c7             	mov    rdi,rax
  4b0261:	ff d3                	call   rbx
  4b0263:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4b0267:	48 89 c7             	mov    rdi,rax
  4b026a:	e8 db b6 fa ff       	call   45b94a
  4b026f:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4b0272:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  4b0275:	48 8d 35 19 d8 ea 00 	lea    rsi,[rip+0xead819]        # 135da95
  4b027c:	48 89 c7             	mov    rdi,rax
  4b027f:	ff d2                	call   rdx
  4b0281:	c7 45 bc 00 00 00 00 	mov    DWORD PTR [rbp-0x44],0x0
  4b0288:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4b028c:	48 89 c7             	mov    rdi,rax
  4b028f:	e8 b6 b6 fa ff       	call   45b94a
  4b0294:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4b0297:	48 83 c2 50          	add    rdx,0x50
  4b029b:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4b029e:	48 8d 55 bc          	lea    rdx,[rbp-0x44]
  4b02a2:	49 89 d0             	mov    r8,rdx
  4b02a5:	b9 00 00 00 00       	mov    ecx,0x0
  4b02aa:	48 8d 15 7f d8 ea 00 	lea    rdx,[rip+0xead87f]        # 135db30
  4b02b1:	48 8d 35 f6 d7 ea 00 	lea    rsi,[rip+0xead7f6]        # 135daae
  4b02b8:	48 89 c7             	mov    rdi,rax
  4b02bb:	ff d3                	call   rbx
  4b02bd:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4b02c0:	b9 00 00 00 00       	mov    ecx,0x0
  4b02c5:	89 c2                	mov    edx,eax
  4b02c7:	48 8d 35 92 d8 ea 00 	lea    rsi,[rip+0xead892]        # 135db60
  4b02ce:	bf 06 00 00 00       	mov    edi,0x6
  4b02d3:	b8 00 00 00 00       	mov    eax,0x0
  4b02d8:	e8 bf ff aa 00       	call   f6029c
  4b02dd:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  4b02e4:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4b02e7:	39 45 d4             	cmp    DWORD PTR [rbp-0x2c],eax
  4b02ea:	74 25                	je     4b0311
  4b02ec:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4b02ef:	ba 00 00 00 00       	mov    edx,0x0
  4b02f4:	89 c6                	mov    esi,eax
  4b02f6:	48 8d 3d 83 d8 ea 00 	lea    rdi,[rip+0xead883]        # 135db80
  4b02fd:	b8 00 00 00 00       	mov    eax,0x0
  4b0302:	e8 61 ab f9 ff       	call   44ae68
  4b0307:	bb 00 00 00 00       	mov    ebx,0x0
  4b030c:	e9 ce 0b 00 00       	jmp    4b0edf
  4b0311:	c7 45 b8 00 00 00 00 	mov    DWORD PTR [rbp-0x48],0x0
  4b0318:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4b031c:	48 89 c7             	mov    rdi,rax
  4b031f:	e8 26 b6 fa ff       	call   45b94a
  4b0324:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4b0327:	48 83 c2 50          	add    rdx,0x50
  4b032b:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4b032e:	48 8d 55 b8          	lea    rdx,[rbp-0x48]
  4b0332:	49 89 d0             	mov    r8,rdx
  4b0335:	b9 00 00 00 00       	mov    ecx,0x0
  4b033a:	48 8d 15 67 d8 ea 00 	lea    rdx,[rip+0xead867]        # 135dba8
  4b0341:	48 8d 35 66 d7 ea 00 	lea    rsi,[rip+0xead766]        # 135daae
  4b0348:	48 89 c7             	mov    rdi,rax
  4b034b:	ff d3                	call   rbx
  4b034d:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4b0350:	b9 00 00 00 00       	mov    ecx,0x0
  4b0355:	89 c2                	mov    edx,eax
  4b0357:	48 8d 35 55 d8 ea 00 	lea    rsi,[rip+0xead855]        # 135dbb3
  4b035e:	bf 06 00 00 00       	mov    edi,0x6
  4b0363:	b8 00 00 00 00       	mov    eax,0x0
  4b0368:	e8 2f ff aa 00       	call   f6029c
  4b036d:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  4b0374:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4b0377:	39 45 d8             	cmp    DWORD PTR [rbp-0x28],eax
  4b037a:	74 25                	je     4b03a1
  4b037c:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4b037f:	ba 00 00 00 00       	mov    edx,0x0
  4b0384:	89 c6                	mov    esi,eax
  4b0386:	48 8d 3d 37 d8 ea 00 	lea    rdi,[rip+0xead837]        # 135dbc4
  4b038d:	b8 00 00 00 00       	mov    eax,0x0
  4b0392:	e8 d1 aa f9 ff       	call   44ae68
  4b0397:	bb 00 00 00 00       	mov    ebx,0x0
  4b039c:	e9 3e 0b 00 00       	jmp    4b0edf
  4b03a1:	c7 45 b4 00 00 00 00 	mov    DWORD PTR [rbp-0x4c],0x0
  4b03a8:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4b03ac:	48 89 c7             	mov    rdi,rax
  4b03af:	e8 96 b5 fa ff       	call   45b94a
  4b03b4:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4b03b7:	48 83 c2 50          	add    rdx,0x50
  4b03bb:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4b03be:	48 8d 55 b4          	lea    rdx,[rbp-0x4c]
  4b03c2:	49 89 d0             	mov    r8,rdx
  4b03c5:	b9 01 00 00 00       	mov    ecx,0x1
  4b03ca:	48 8d 15 0c d8 ea 00 	lea    rdx,[rip+0xead80c]        # 135dbdd
  4b03d1:	48 8d 35 d6 d6 ea 00 	lea    rsi,[rip+0xead6d6]        # 135daae
  4b03d8:	48 89 c7             	mov    rdi,rax
  4b03db:	ff d3                	call   rbx
  4b03dd:	e8 4a b8 6f 00       	call   babc2c
  4b03e2:	be 03 00 00 00       	mov    esi,0x3
  4b03e7:	48 89 c7             	mov    rdi,rax
  4b03ea:	e8 25 bd 6f 00       	call   bac114
  4b03ef:	41 89 c4             	mov    r12d,eax
  4b03f2:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  4b03f5:	83 f8 01             	cmp    eax,0x1
  4b03f8:	0f 94 c0             	sete   al
  4b03fb:	0f b6 d8             	movzx  ebx,al
  4b03fe:	e8 29 b8 6f 00       	call   babc2c
  4b0403:	44 89 e1             	mov    ecx,r12d
  4b0406:	89 da                	mov    edx,ebx
  4b0408:	be 03 00 00 00       	mov    esi,0x3
  4b040d:	48 89 c7             	mov    rdi,rax
  4b0410:	e8 2b bd 6f 00       	call   bac140
  4b0415:	c7 45 b0 00 00 00 00 	mov    DWORD PTR [rbp-0x50],0x0
  4b041c:	48 c7 85 20 ff ff ff 	mov    QWORD PTR [rbp-0xe0],0x0
  4b0423:	00 00 00 00 
  4b0427:	48 8d 9d 28 ff ff ff 	lea    rbx,[rbp-0xd8]
  4b042e:	b8 00 00 00 00       	mov    eax,0x0
  4b0433:	ba 0f 00 00 00       	mov    edx,0xf
  4b0438:	48 89 df             	mov    rdi,rbx
  4b043b:	48 89 d1             	mov    rcx,rdx
  4b043e:	f3 48 ab             	rep stos QWORD PTR es:[rdi],rax
  4b0441:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4b0445:	48 89 c7             	mov    rdi,rax
  4b0448:	e8 fd b4 fa ff       	call   45b94a
  4b044d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4b0450:	48 83 c2 50          	add    rdx,0x50
  4b0454:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4b0457:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  4b045a:	48 8d 4d b0          	lea    rcx,[rbp-0x50]
  4b045e:	49 89 c8             	mov    r8,rcx
  4b0461:	89 d1                	mov    ecx,edx
  4b0463:	48 8d 15 88 d7 ea 00 	lea    rdx,[rip+0xead788]        # 135dbf2
  4b046a:	48 8d 35 3d d6 ea 00 	lea    rsi,[rip+0xead63d]        # 135daae
  4b0471:	48 89 c7             	mov    rdi,rax
  4b0474:	ff d3                	call   rbx
  4b0476:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4b047a:	48 89 c7             	mov    rdi,rax
  4b047d:	e8 c8 b4 fa ff       	call   45b94a
  4b0482:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4b0485:	48 83 c2 48          	add    rdx,0x48
  4b0489:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4b048c:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  4b0493:	41 b9 80 00 00 00    	mov    r9d,0x80
  4b0499:	49 89 d0             	mov    r8,rdx
  4b049c:	48 8d 0d d6 d2 ea 00 	lea    rcx,[rip+0xead2d6]        # 135d779
  4b04a3:	48 8d 15 54 d7 ea 00 	lea    rdx,[rip+0xead754]        # 135dbfe
  4b04aa:	48 8d 35 fd d5 ea 00 	lea    rsi,[rip+0xead5fd]        # 135daae
  4b04b1:	48 89 c7             	mov    rdi,rax
  4b04b4:	ff d3                	call   rbx
  4b04b6:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  4b04b9:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  4b04c0:	48 89 d1             	mov    rcx,rdx
  4b04c3:	89 c2                	mov    edx,eax
  4b04c5:	48 8d 35 44 d7 ea 00 	lea    rsi,[rip+0xead744]        # 135dc10
  4b04cc:	bf 06 00 00 01       	mov    edi,0x1000006
  4b04d1:	b8 00 00 00 00       	mov    eax,0x0
  4b04d6:	e8 c1 fd aa 00       	call   f6029c
  4b04db:	48 8d 3d 5a d7 ea 00 	lea    rdi,[rip+0xead75a]        # 135dc3c
  4b04e2:	e8 40 0e 00 00       	call   4b1327
  4b04e7:	48 8d 45 a8          	lea    rax,[rbp-0x58]
  4b04eb:	48 89 c7             	mov    rdi,rax
  4b04ee:	e8 e5 b4 f9 ff       	call   44b9d8
  4b04f3:	89 c7                	mov    edi,eax
  4b04f5:	e8 9e bc f9 ff       	call   44c198
  4b04fa:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4b04fe:	89 c7                	mov    edi,eax
  4b0500:	e8 af 23 ab 00       	call   f628b4
  4b0505:	48 8b 05 bc df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddfbc]        # 1e8e4c8
  4b050c:	c7 80 00 ef 12 00 00 	mov    DWORD PTR [rax+0x12ef00],0x0
  4b0513:	00 00 00 
  4b0516:	48 8b 05 ab df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddfab]        # 1e8e4c8
  4b051d:	c7 40 1c 00 00 00 00 	mov    DWORD PTR [rax+0x1c],0x0
  4b0524:	48 8b 05 9d df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf9d]        # 1e8e4c8
  4b052b:	c7 40 20 00 00 00 00 	mov    DWORD PTR [rax+0x20],0x0
  4b0532:	48 8b 05 8f df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf8f]        # 1e8e4c8
  4b0539:	c7 80 04 ef 12 00 00 	mov    DWORD PTR [rax+0x12ef04],0x0
  4b0540:	00 00 00 
  4b0543:	48 8b 05 7e df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf7e]        # 1e8e4c8
  4b054a:	48 c7 80 e0 a9 12 00 	mov    QWORD PTR [rax+0x12a9e0],0x0
  4b0551:	00 00 00 00 
  4b0555:	48 8b 05 6c df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf6c]        # 1e8e4c8
  4b055c:	48 c7 80 e8 a9 12 00 	mov    QWORD PTR [rax+0x12a9e8],0x0
  4b0563:	00 00 00 00 
  4b0567:	48 8b 05 5a df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf5a]        # 1e8e4c8
  4b056e:	48 c7 80 f0 a9 12 00 	mov    QWORD PTR [rax+0x12a9f0],0x0
  4b0575:	00 00 00 00 
  4b0579:	48 8b 05 48 df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf48]        # 1e8e4c8
  4b0580:	48 c7 80 f8 a9 12 00 	mov    QWORD PTR [rax+0x12a9f8],0x0
  4b0587:	00 00 00 00 
  4b058b:	48 8b 05 36 df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf36]        # 1e8e4c8
  4b0592:	48 c7 80 a8 07 13 00 	mov    QWORD PTR [rax+0x1307a8],0x0
  4b0599:	00 00 00 00 
  4b059d:	48 8b 05 24 df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf24]        # 1e8e4c8
  4b05a4:	48 c7 80 b8 09 13 00 	mov    QWORD PTR [rax+0x1309b8],0x0
  4b05ab:	00 00 00 00 
  4b05af:	48 8b 05 12 df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf12]        # 1e8e4c8
  4b05b6:	48 c7 80 b0 09 13 00 	mov    QWORD PTR [rax+0x1309b0],0x0
  4b05bd:	00 00 00 00 
  4b05c1:	48 8b 05 00 df 9d 01 	mov    rax,QWORD PTR [rip+0x19ddf00]        # 1e8e4c8
  4b05c8:	c7 80 b8 2b 17 00 00 	mov    DWORD PTR [rax+0x172bb8],0x0
  4b05cf:	00 00 00 
  4b05d2:	48 8b 05 ef de 9d 01 	mov    rax,QWORD PTR [rip+0x19ddeef]        # 1e8e4c8
  4b05d9:	66 c7 80 40 2c 17 00 	mov    WORD PTR [rax+0x172c40],0x0
  4b05e0:	00 00 
  4b05e2:	48 8b 05 df de 9d 01 	mov    rax,QWORD PTR [rip+0x19ddedf]        # 1e8e4c8
  4b05e9:	66 c7 80 42 2c 17 00 	mov    WORD PTR [rax+0x172c42],0x0
  4b05f0:	00 00 
  4b05f2:	48 8b 05 cf de 9d 01 	mov    rax,QWORD PTR [rip+0x19ddecf]        # 1e8e4c8
  4b05f9:	66 c7 80 44 2c 17 00 	mov    WORD PTR [rax+0x172c44],0x0
  4b0600:	00 00 
  4b0602:	48 8b 05 bf de 9d 01 	mov    rax,QWORD PTR [rip+0x19ddebf]        # 1e8e4c8
  4b0609:	c7 80 48 2c 17 00 00 	mov    DWORD PTR [rax+0x172c48],0x0
  4b0610:	00 00 00 
  4b0613:	48 8b 05 ae de 9d 01 	mov    rax,QWORD PTR [rip+0x19ddeae]        # 1e8e4c8
  4b061a:	c7 80 4c 2c 17 00 00 	mov    DWORD PTR [rax+0x172c4c],0x0
  4b0621:	00 00 00 
  4b0624:	48 8b 05 9d de 9d 01 	mov    rax,QWORD PTR [rip+0x19dde9d]        # 1e8e4c8
  4b062b:	c7 80 e0 2c 17 00 00 	mov    DWORD PTR [rax+0x172ce0],0x0
  4b0632:	00 00 00 
  4b0635:	48 8b 05 8c de 9d 01 	mov    rax,QWORD PTR [rip+0x19dde8c]        # 1e8e4c8
  4b063c:	c7 80 e4 2c 17 00 00 	mov    DWORD PTR [rax+0x172ce4],0x0
  4b0643:	00 00 00 
  4b0646:	48 8b 05 7b de 9d 01 	mov    rax,QWORD PTR [rip+0x19dde7b]        # 1e8e4c8
  4b064d:	c7 80 e8 2c 17 00 00 	mov    DWORD PTR [rax+0x172ce8],0x0
  4b0654:	00 00 00 
  4b0657:	48 8b 05 6a de 9d 01 	mov    rax,QWORD PTR [rip+0x19dde6a]        # 1e8e4c8
  4b065e:	c6 80 ec 2c 17 00 01 	mov    BYTE PTR [rax+0x172cec],0x1
  4b0665:	e8 be 7f 87 00       	call   d28628
  4b066a:	48 89 c7             	mov    rdi,rax
  4b066d:	e8 58 80 87 00       	call   d286ca
  4b0672:	e8 65 16 8a 00       	call   d51cdc
  4b0677:	48 89 c7             	mov    rdi,rax
  4b067a:	e8 d7 18 8a 00       	call   d51f56
  4b067f:	e8 eb ec ff ff       	call   4af36f
  4b0684:	85 c0                	test   eax,eax
  4b0686:	0f 94 c0             	sete   al
  4b0689:	84 c0                	test   al,al
  4b068b:	74 0a                	je     4b0697
  4b068d:	bb 00 00 00 00       	mov    ebx,0x0
  4b0692:	e9 48 08 00 00       	jmp    4b0edf
  4b0697:	48 8b 05 7a 8f 9d 01 	mov    rax,QWORD PTR [rip+0x19d8f7a]        # 1e89618
  4b069e:	48 89 c7             	mov    rdi,rax
  4b06a1:	e8 3a ef 37 00       	call   82f5e0
  4b06a6:	85 c0                	test   eax,eax
  4b06a8:	0f 94 c0             	sete   al
  4b06ab:	84 c0                	test   al,al
  4b06ad:	74 0c                	je     4b06bb
  4b06af:	48 8d 3d a2 d5 ea 00 	lea    rdi,[rip+0xead5a2]        # 135dc58
  4b06b6:	e8 ad b8 f9 ff       	call   44bf68
  4b06bb:	48 8b 05 8e a3 9d 01 	mov    rax,QWORD PTR [rip+0x19da38e]        # 1e8aa50
  4b06c2:	48 89 c7             	mov    rdi,rax
  4b06c5:	e8 dc d1 16 00       	call   61d8a6
  4b06ca:	83 f0 01             	xor    eax,0x1
  4b06cd:	84 c0                	test   al,al
  4b06cf:	74 0a                	je     4b06db
  4b06d1:	bb 00 00 00 00       	mov    ebx,0x0
  4b06d6:	e9 04 08 00 00       	jmp    4b0edf
  4b06db:	48 8b 05 86 d8 9d 01 	mov    rax,QWORD PTR [rip+0x19dd886]        # 1e8df68
  4b06e2:	48 89 c7             	mov    rdi,rax
  4b06e5:	e8 c8 67 23 00       	call   6e6eb2
  4b06ea:	bf 28 00 00 00       	mov    edi,0x28
  4b06ef:	e8 0c 49 ea 00       	call   1355000
  4b06f4:	48 89 c3             	mov    rbx,rax
  4b06f7:	48 89 d8             	mov    rax,rbx
  4b06fa:	48 89 c7             	mov    rdi,rax
  4b06fd:	e8 56 a4 00 00       	call   4bab58
  4b0702:	eb 19                	jmp    4b071d
  4b0704:	41 89 d4             	mov    r12d,edx
  4b0707:	49 89 c5             	mov    r13,rax
  4b070a:	48 89 df             	mov    rdi,rbx
  4b070d:	e8 ae 3c ea 00       	call   13543c0
  4b0712:	4c 89 e8             	mov    rax,r13
  4b0715:	49 63 d4             	movsxd rdx,r12d
  4b0718:	e9 a3 07 00 00       	jmp    4b0ec0
  4b071d:	48 89 da             	mov    rdx,rbx
  4b0720:	48 8b 05 a1 dd 9d 01 	mov    rax,QWORD PTR [rip+0x19ddda1]        # 1e8e4c8
  4b0727:	48 89 90 e0 a9 12 00 	mov    QWORD PTR [rax+0x12a9e0],rdx
  4b072e:	48 8b 05 93 dd 9d 01 	mov    rax,QWORD PTR [rip+0x19ddd93]        # 1e8e4c8
  4b0735:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  4b073c:	ba 2c 01 00 00       	mov    edx,0x12c
  4b0741:	be 08 07 00 00       	mov    esi,0x708
  4b0746:	48 89 c7             	mov    rdi,rax
  4b0749:	e8 62 a4 00 00       	call   4babb0
  4b074e:	bf 28 00 00 00       	mov    edi,0x28
  4b0753:	e8 a8 48 ea 00       	call   1355000
  4b0758:	48 89 c3             	mov    rbx,rax
  4b075b:	48 89 d8             	mov    rax,rbx
  4b075e:	48 89 c7             	mov    rdi,rax
  4b0761:	e8 f0 a4 00 00       	call   4bac56
  4b0766:	eb 19                	jmp    4b0781
  4b0768:	41 89 d4             	mov    r12d,edx
  4b076b:	49 89 c5             	mov    r13,rax
  4b076e:	48 89 df             	mov    rdi,rbx
  4b0771:	e8 4a 3c ea 00       	call   13543c0
  4b0776:	4c 89 e8             	mov    rax,r13
  4b0779:	49 63 d4             	movsxd rdx,r12d
  4b077c:	e9 3f 07 00 00       	jmp    4b0ec0
  4b0781:	48 89 da             	mov    rdx,rbx
  4b0784:	48 8b 05 3d dd 9d 01 	mov    rax,QWORD PTR [rip+0x19ddd3d]        # 1e8e4c8
  4b078b:	48 89 90 f0 a9 12 00 	mov    QWORD PTR [rax+0x12a9f0],rdx
  4b0792:	48 8b 05 2f dd 9d 01 	mov    rax,QWORD PTR [rip+0x19ddd2f]        # 1e8e4c8
  4b0799:	48 8b 80 f0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f0]
  4b07a0:	ba 2c 01 00 00       	mov    edx,0x12c
  4b07a5:	be 08 07 00 00       	mov    esi,0x708
  4b07aa:	48 89 c7             	mov    rdi,rax
  4b07ad:	e8 fc a4 00 00       	call   4bacae
  4b07b2:	bf 28 00 00 00       	mov    edi,0x28
  4b07b7:	e8 44 48 ea 00       	call   1355000
  4b07bc:	48 89 c3             	mov    rbx,rax
  4b07bf:	48 89 d8             	mov    rax,rbx
  4b07c2:	48 89 c7             	mov    rdi,rax
  4b07c5:	e8 8a a5 00 00       	call   4bad54
  4b07ca:	eb 19                	jmp    4b07e5
  4b07cc:	41 89 d4             	mov    r12d,edx
  4b07cf:	49 89 c5             	mov    r13,rax
  4b07d2:	48 89 df             	mov    rdi,rbx
  4b07d5:	e8 e6 3b ea 00       	call   13543c0
  4b07da:	4c 89 e8             	mov    rax,r13
  4b07dd:	49 63 d4             	movsxd rdx,r12d
  4b07e0:	e9 db 06 00 00       	jmp    4b0ec0
  4b07e5:	48 89 da             	mov    rdx,rbx
  4b07e8:	48 8b 05 d9 dc 9d 01 	mov    rax,QWORD PTR [rip+0x19ddcd9]        # 1e8e4c8
  4b07ef:	48 89 90 f8 a9 12 00 	mov    QWORD PTR [rax+0x12a9f8],rdx
  4b07f6:	48 8b 05 53 aa 9d 01 	mov    rax,QWORD PTR [rip+0x19daa53]        # 1e8b250
  4b07fd:	8b 48 0c             	mov    ecx,DWORD PTR [rax+0xc]
  4b0800:	ba 67 66 66 66       	mov    edx,0x66666667
  4b0805:	89 c8                	mov    eax,ecx
  4b0807:	f7 ea                	imul   edx
  4b0809:	c1 fa 03             	sar    edx,0x3
  4b080c:	89 c8                	mov    eax,ecx
  4b080e:	c1 f8 1f             	sar    eax,0x1f
  4b0811:	29 c2                	sub    edx,eax
  4b0813:	48 8b 05 36 aa 9d 01 	mov    rax,QWORD PTR [rip+0x19daa36]        # 1e8b250
  4b081a:	8b 48 0c             	mov    ecx,DWORD PTR [rax+0xc]
  4b081d:	48 8b 05 a4 dc 9d 01 	mov    rax,QWORD PTR [rip+0x19ddca4]        # 1e8e4c8
  4b0824:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  4b082b:	89 ce                	mov    esi,ecx
  4b082d:	48 89 c7             	mov    rdi,rax
  4b0830:	e8 77 a5 00 00       	call   4badac
  4b0835:	e8 d2 e1 ff ff       	call   4aea0c
  4b083a:	e8 4e e8 ff ff       	call   4af08d
  4b083f:	e8 40 e5 ff ff       	call   4aed84
  4b0844:	e8 a3 e6 ff ff       	call   4aeeec
  4b0849:	bf 28 00 00 00       	mov    edi,0x28
  4b084e:	e8 ad 47 ea 00       	call   1355000
  4b0853:	48 89 c3             	mov    rbx,rax
  4b0856:	48 89 d8             	mov    rax,rbx
  4b0859:	48 89 c7             	mov    rdi,rax
  4b085c:	e8 f1 a5 00 00       	call   4bae52
  4b0861:	eb 19                	jmp    4b087c
  4b0863:	41 89 d4             	mov    r12d,edx
  4b0866:	49 89 c5             	mov    r13,rax
  4b0869:	48 89 df             	mov    rdi,rbx
  4b086c:	e8 4f 3b ea 00       	call   13543c0
  4b0871:	4c 89 e8             	mov    rax,r13
  4b0874:	49 63 d4             	movsxd rdx,r12d
  4b0877:	e9 44 06 00 00       	jmp    4b0ec0
  4b087c:	48 89 da             	mov    rdx,rbx
  4b087f:	48 8b 05 42 dc 9d 01 	mov    rax,QWORD PTR [rip+0x19ddc42]        # 1e8e4c8
  4b0886:	48 89 90 e8 a9 12 00 	mov    QWORD PTR [rax+0x12a9e8],rdx
  4b088d:	48 8b 05 bc a9 9d 01 	mov    rax,QWORD PTR [rip+0x19da9bc]        # 1e8b250
  4b0894:	8b 48 08             	mov    ecx,DWORD PTR [rax+0x8]
  4b0897:	ba 67 66 66 66       	mov    edx,0x66666667
  4b089c:	89 c8                	mov    eax,ecx
  4b089e:	f7 ea                	imul   edx
  4b08a0:	c1 fa 02             	sar    edx,0x2
  4b08a3:	89 c8                	mov    eax,ecx
  4b08a5:	c1 f8 1f             	sar    eax,0x1f
  4b08a8:	29 c2                	sub    edx,eax
  4b08aa:	48 8b 05 9f a9 9d 01 	mov    rax,QWORD PTR [rip+0x19da99f]        # 1e8b250
  4b08b1:	8b 48 08             	mov    ecx,DWORD PTR [rax+0x8]
  4b08b4:	48 8b 05 0d dc 9d 01 	mov    rax,QWORD PTR [rip+0x19ddc0d]        # 1e8e4c8
  4b08bb:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  4b08c2:	89 ce                	mov    esi,ecx
  4b08c4:	48 89 c7             	mov    rdi,rax
  4b08c7:	e8 de a5 00 00       	call   4baeaa
  4b08cc:	48 8b 05 f5 db 9d 01 	mov    rax,QWORD PTR [rip+0x19ddbf5]        # 1e8e4c8
  4b08d3:	48 8d b8 40 0c 17 00 	lea    rdi,[rax+0x170c40]
  4b08da:	e8 1b 0f 3b 00       	call   8617fa
  4b08df:	48 8b 05 e2 db 9d 01 	mov    rax,QWORD PTR [rip+0x19ddbe2]        # 1e8e4c8
  4b08e6:	48 8d b8 60 0c 17 00 	lea    rdi,[rax+0x170c60]
  4b08ed:	e8 ce 98 5f 00       	call   aaa1c0
  4b08f2:	48 8b 05 cf db 9d 01 	mov    rax,QWORD PTR [rip+0x19ddbcf]        # 1e8e4c8
  4b08f9:	48 8d b8 18 2e 17 00 	lea    rdi,[rax+0x172e18]
  4b0900:	e8 2d 75 03 00       	call   4e7e32
  4b0905:	48 8b 05 bc db 9d 01 	mov    rax,QWORD PTR [rip+0x19ddbbc]        # 1e8e4c8
  4b090c:	48 8d b8 a8 2e 1a 00 	lea    rdi,[rax+0x1a2ea8]
  4b0913:	e8 40 2e 65 00       	call   b03758
  4b0918:	48 8b 05 a9 db 9d 01 	mov    rax,QWORD PTR [rip+0x19ddba9]        # 1e8e4c8
  4b091f:	48 8d b8 b0 07 13 00 	lea    rdi,[rax+0x1307b0]
  4b0926:	e8 a9 6d 35 00       	call   8076d4
  4b092b:	48 8b 05 96 db 9d 01 	mov    rax,QWORD PTR [rip+0x19ddb96]        # 1e8e4c8
  4b0932:	48 8d b8 b0 07 13 00 	lea    rdi,[rax+0x1307b0]
  4b0939:	e8 e6 6d 35 00       	call   807724
  4b093e:	48 8b 05 83 db 9d 01 	mov    rax,QWORD PTR [rip+0x19ddb83]        # 1e8e4c8
  4b0945:	c7 80 0c ef 12 00 10 	mov    DWORD PTR [rax+0x12ef0c],0x2710
  4b094c:	27 00 00 
  4b094f:	bf 28 00 00 00       	mov    edi,0x28
  4b0954:	e8 a7 46 ea 00       	call   1355000
  4b0959:	48 89 c3             	mov    rbx,rax
  4b095c:	48 89 d8             	mov    rax,rbx
  4b095f:	48 89 c7             	mov    rdi,rax
  4b0962:	e8 e9 a5 00 00       	call   4baf50
  4b0967:	eb 19                	jmp    4b0982
  4b0969:	41 89 d4             	mov    r12d,edx
  4b096c:	49 89 c5             	mov    r13,rax
  4b096f:	48 89 df             	mov    rdi,rbx
  4b0972:	e8 49 3a ea 00       	call   13543c0
  4b0977:	4c 89 e8             	mov    rax,r13
  4b097a:	49 63 d4             	movsxd rdx,r12d
  4b097d:	e9 3e 05 00 00       	jmp    4b0ec0
  4b0982:	48 89 da             	mov    rdx,rbx
  4b0985:	48 8b 05 3c db 9d 01 	mov    rax,QWORD PTR [rip+0x19ddb3c]        # 1e8e4c8
  4b098c:	48 89 90 a8 07 13 00 	mov    QWORD PTR [rax+0x1307a8],rdx
  4b0993:	48 8b 05 b6 a8 9d 01 	mov    rax,QWORD PTR [rip+0x19da8b6]        # 1e8b250
  4b099a:	8b 48 04             	mov    ecx,DWORD PTR [rax+0x4]
  4b099d:	ba ab aa aa 2a       	mov    edx,0x2aaaaaab
  4b09a2:	89 c8                	mov    eax,ecx
  4b09a4:	f7 ea                	imul   edx
  4b09a6:	89 c8                	mov    eax,ecx
  4b09a8:	c1 f8 1f             	sar    eax,0x1f
  4b09ab:	29 c2                	sub    edx,eax
  4b09ad:	48 8b 05 9c a8 9d 01 	mov    rax,QWORD PTR [rip+0x19da89c]        # 1e8b250
  4b09b4:	8b 48 04             	mov    ecx,DWORD PTR [rax+0x4]
  4b09b7:	48 8b 05 0a db 9d 01 	mov    rax,QWORD PTR [rip+0x19ddb0a]        # 1e8e4c8
  4b09be:	48 8b 80 a8 07 13 00 	mov    rax,QWORD PTR [rax+0x1307a8]
  4b09c5:	89 ce                	mov    esi,ecx
  4b09c7:	48 89 c7             	mov    rdi,rax
  4b09ca:	e8 d9 a5 00 00       	call   4bafa8
  4b09cf:	48 8d 3d ba d2 ea 00 	lea    rdi,[rip+0xead2ba]        # 135dc90
  4b09d6:	e8 8d b5 f9 ff       	call   44bf68
  4b09db:	48 8b 05 6e a8 9d 01 	mov    rax,QWORD PTR [rip+0x19da86e]        # 1e8b250
  4b09e2:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  4b09e5:	48 8b 05 64 a8 9d 01 	mov    rax,QWORD PTR [rip+0x19da864]        # 1e8b250
  4b09ec:	8b 00                	mov    eax,DWORD PTR [rax]
  4b09ee:	89 d1                	mov    ecx,edx
  4b09f0:	ba 08 07 00 00       	mov    edx,0x708
  4b09f5:	89 c6                	mov    esi,eax
  4b09f7:	48 8d 3d d2 d2 ea 00 	lea    rdi,[rip+0xead2d2]        # 135dcd0
  4b09fe:	b8 00 00 00 00       	mov    eax,0x0
  4b0a03:	e8 60 a4 f9 ff       	call   44ae68
  4b0a08:	48 8b 05 41 a8 9d 01 	mov    rax,QWORD PTR [rip+0x19da841]        # 1e8b250
  4b0a0f:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
  4b0a12:	48 8b 05 37 a8 9d 01 	mov    rax,QWORD PTR [rip+0x19da837]        # 1e8b250
  4b0a19:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4b0a1c:	89 c6                	mov    esi,eax
  4b0a1e:	48 8d 3d eb d2 ea 00 	lea    rdi,[rip+0xead2eb]        # 135dd10
  4b0a25:	b8 00 00 00 00       	mov    eax,0x0
  4b0a2a:	e8 39 a4 f9 ff       	call   44ae68
  4b0a2f:	48 8b 05 1a a8 9d 01 	mov    rax,QWORD PTR [rip+0x19da81a]        # 1e8b250
  4b0a36:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  4b0a39:	89 c6                	mov    esi,eax
  4b0a3b:	48 8d 3d f2 d2 ea 00 	lea    rdi,[rip+0xead2f2]        # 135dd34
  4b0a42:	b8 00 00 00 00       	mov    eax,0x0
  4b0a47:	e8 1c a4 f9 ff       	call   44ae68
  4b0a4c:	48 8d 3d 3d d2 ea 00 	lea    rdi,[rip+0xead23d]        # 135dc90
  4b0a53:	e8 10 b5 f9 ff       	call   44bf68
  4b0a58:	e8 f2 f4 ff ff       	call   4aff4f
  4b0a5d:	e8 61 2b 3f 00       	call   8a35c3
  4b0a62:	48 8b 05 cf a7 9d 01 	mov    rax,QWORD PTR [rip+0x19da7cf]        # 1e8b238
  4b0a69:	48 89 c7             	mov    rdi,rax
  4b0a6c:	e8 fb 41 32 00       	call   7d4c6c
  4b0a71:	48 8b 05 a0 a7 9d 01 	mov    rax,QWORD PTR [rip+0x19da7a0]        # 1e8b218
  4b0a78:	48 89 c7             	mov    rdi,rax
  4b0a7b:	e8 a2 67 05 00       	call   507222
  4b0a80:	e8 13 df ff ff       	call   4ae998
  4b0a85:	48 8d 35 c4 d2 ea 00 	lea    rsi,[rip+0xead2c4]        # 135dd50
  4b0a8c:	48 8b 05 25 d9 9d 01 	mov    rax,QWORD PTR [rip+0x19dd925]        # 1e8e3b8
  4b0a93:	48 89 c7             	mov    rdi,rax
  4b0a96:	e8 d3 f0 78 00       	call   c3fb6e
  4b0a9b:	85 c0                	test   eax,eax
  4b0a9d:	0f 94 c0             	sete   al
  4b0aa0:	84 c0                	test   al,al
  4b0aa2:	74 0c                	je     4b0ab0
  4b0aa4:	48 8d 3d d3 d2 ea 00 	lea    rdi,[rip+0xead2d3]        # 135dd7e
  4b0aab:	e8 b8 b4 f9 ff       	call   44bf68
  4b0ab0:	48 8b 05 69 ce 9d 01 	mov    rax,QWORD PTR [rip+0x19dce69]        # 1e8d920
  4b0ab7:	48 89 c7             	mov    rdi,rax
  4b0aba:	e8 4f e2 20 00       	call   6bed0e
  4b0abf:	85 c0                	test   eax,eax
  4b0ac1:	0f 94 c0             	sete   al
  4b0ac4:	84 c0                	test   al,al
  4b0ac6:	74 0a                	je     4b0ad2
  4b0ac8:	bb 00 00 00 00       	mov    ebx,0x0
  4b0acd:	e9 0d 04 00 00       	jmp    4b0edf
  4b0ad2:	e8 76 a5 00 00       	call   4bb04d
  4b0ad7:	48 89 c7             	mov    rdi,rax
  4b0ada:	e8 ab 25 82 00       	call   cd308a
  4b0adf:	48 8b 05 1a 8b 9d 01 	mov    rax,QWORD PTR [rip+0x19d8b1a]        # 1e89600
  4b0ae6:	48 89 c7             	mov    rdi,rax
  4b0ae9:	e8 66 e2 1d 00       	call   68ed54
  4b0aee:	48 8b 05 0b d5 9d 01 	mov    rax,QWORD PTR [rip+0x19dd50b]        # 1e8e000
  4b0af5:	48 89 c7             	mov    rdi,rax
  4b0af8:	e8 0d 49 1e 00       	call   69540a
  4b0afd:	48 8b 05 c4 a7 9d 01 	mov    rax,QWORD PTR [rip+0x19da7c4]        # 1e8b2c8
  4b0b04:	48 89 c7             	mov    rdi,rax
  4b0b07:	e8 44 cf 44 00       	call   8fda50
  4b0b0c:	48 8b 05 75 ac 9d 01 	mov    rax,QWORD PTR [rip+0x19dac75]        # 1e8b788
  4b0b13:	48 89 c7             	mov    rdi,rax
  4b0b16:	e8 8d 86 43 00       	call   8e91a8
  4b0b1b:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  4b0b22:	48 8b 05 9f d9 9d 01 	mov    rax,QWORD PTR [rip+0x19dd99f]        # 1e8e4c8
  4b0b29:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  4b0b30:	e8 e3 3b 0a 00       	call   554718
  4b0b35:	ba 00 00 00 00       	mov    edx,0x0
  4b0b3a:	be 00 00 00 00       	mov    esi,0x0
  4b0b3f:	48 8d 3d 52 d2 ea 00 	lea    rdi,[rip+0xead252]        # 135dd98
  4b0b46:	e8 89 95 aa 00       	call   f5a0d4
  4b0b4b:	48 8b 15 76 d9 9d 01 	mov    rdx,QWORD PTR [rip+0x19dd976]        # 1e8e4c8
  4b0b52:	48 89 82 a8 09 13 00 	mov    QWORD PTR [rdx+0x1309a8],rax
  4b0b59:	48 8b 05 d0 c7 9d 01 	mov    rax,QWORD PTR [rip+0x19dc7d0]        # 1e8d330
  4b0b60:	48 89 c7             	mov    rdi,rax
  4b0b63:	e8 68 97 17 00       	call   62a2d0
  4b0b68:	48 8b 05 b1 b7 9d 01 	mov    rax,QWORD PTR [rip+0x19db7b1]        # 1e8c320
  4b0b6f:	48 89 c7             	mov    rdi,rax
  4b0b72:	e8 af 11 30 00       	call   7b1d26
  4b0b77:	48 8b 05 4a d9 9d 01 	mov    rax,QWORD PTR [rip+0x19dd94a]        # 1e8e4c8
  4b0b7e:	48 8d 78 28          	lea    rdi,[rax+0x28]
  4b0b82:	e8 61 6c 01 00       	call   4c77e8
  4b0b87:	48 8b 05 3a d9 9d 01 	mov    rax,QWORD PTR [rip+0x19dd93a]        # 1e8e4c8
  4b0b8e:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  4b0b95:	e8 fc 69 2c 00       	call   777596
  4b0b9a:	48 8b 05 bf ca 9d 01 	mov    rax,QWORD PTR [rip+0x19dcabf]        # 1e8d660
  4b0ba1:	48 89 c7             	mov    rdi,rax
  4b0ba4:	e8 97 94 2d 00       	call   78a040
  4b0ba9:	48 8b 05 18 d9 9d 01 	mov    rax,QWORD PTR [rip+0x19dd918]        # 1e8e4c8
  4b0bb0:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  4b0bb7:	e8 f4 7c 2c 00       	call   7788b0
  4b0bbc:	e8 b5 16 7a 00       	call   c52276
  4b0bc1:	48 89 c7             	mov    rdi,rax
  4b0bc4:	e8 0b 1b 7a 00       	call   c526d4
  4b0bc9:	e8 6e 88 88 00       	call   d3943c
  4b0bce:	48 89 c7             	mov    rdi,rax
  4b0bd1:	e8 0e 97 88 00       	call   d3a2e4
  4b0bd6:	48 8b 05 d3 8a 9d 01 	mov    rax,QWORD PTR [rip+0x19d8ad3]        # 1e896b0
  4b0bdd:	48 89 c7             	mov    rdi,rax
  4b0be0:	e8 15 b9 24 00       	call   6fc4fa
  4b0be5:	85 c0                	test   eax,eax
  4b0be7:	0f 94 c0             	sete   al
  4b0bea:	84 c0                	test   al,al
  4b0bec:	74 11                	je     4b0bff
  4b0bee:	48 8d 3d b6 d1 ea 00 	lea    rdi,[rip+0xead1b6]        # 135ddab
  4b0bf5:	b8 00 00 00 00       	mov    eax,0x0
  4b0bfa:	e8 65 e3 aa 00       	call   f5ef64
  4b0bff:	48 8b 05 62 d3 9d 01 	mov    rax,QWORD PTR [rip+0x19dd362]        # 1e8df68
  4b0c06:	48 89 c7             	mov    rdi,rax
  4b0c09:	e8 22 68 23 00       	call   6e7430
  4b0c0e:	ba 2c 01 00 00       	mov    edx,0x12c
  4b0c13:	be 08 07 00 00       	mov    esi,0x708
  4b0c18:	48 8b 05 a9 d8 9d 01 	mov    rax,QWORD PTR [rip+0x19dd8a9]        # 1e8e4c8
  4b0c1f:	48 8d b8 98 0a 13 00 	lea    rdi,[rax+0x130a98]
  4b0c26:	e8 97 a4 00 00       	call   4bb0c2
  4b0c2b:	e8 d0 63 4a 00       	call   957000
  4b0c30:	48 8d 45 a8          	lea    rax,[rbp-0x58]
  4b0c34:	48 89 c7             	mov    rdi,rax
  4b0c37:	e8 3c b3 f9 ff       	call   44bf78
  4b0c3c:	48 89 c6             	mov    rsi,rax
  4b0c3f:	48 8d 3d 7a d1 ea 00 	lea    rdi,[rip+0xead17a]        # 135ddc0
  4b0c46:	b8 00 00 00 00       	mov    eax,0x0
  4b0c4b:	e8 14 e3 aa 00       	call   f5ef64
  4b0c50:	e8 11 0b 01 00       	call   4c1766
  4b0c55:	e8 f6 0a 01 00       	call   4c1750
  4b0c5a:	85 c0                	test   eax,eax
  4b0c5c:	0f 94 c0             	sete   al
  4b0c5f:	84 c0                	test   al,al
  4b0c61:	74 1b                	je     4b0c7e
  4b0c63:	48 8b 05 56 c5 9d 01 	mov    rax,QWORD PTR [rip+0x19dc556]        # 1e8d1c0
  4b0c6a:	48 8d 80 00 44 03 00 	lea    rax,[rax+0x34400]
  4b0c71:	48 89 c7             	mov    rdi,rax
  4b0c74:	b8 00 00 00 00       	mov    eax,0x0
  4b0c79:	e8 e6 e2 aa 00       	call   f5ef64
  4b0c7e:	e8 a9 af 6f 00       	call   babc2c
  4b0c83:	48 89 c7             	mov    rdi,rax
  4b0c86:	e8 b3 b0 6f 00       	call   babd3e
  4b0c8b:	e8 f6 e7 8a 00       	call   d5f486
  4b0c90:	48 89 c7             	mov    rdi,rax
  4b0c93:	e8 90 e8 8a 00       	call   d5f528
  4b0c98:	48 8b 05 19 d7 9d 01 	mov    rax,QWORD PTR [rip+0x19dd719]        # 1e8e3b8
  4b0c9f:	48 89 c7             	mov    rdi,rax
  4b0ca2:	e8 7f f3 78 00       	call   c40026
  4b0ca7:	48 8d 3d 28 d1 ea 00 	lea    rdi,[rip+0xead128]        # 135ddd6
  4b0cae:	b8 00 00 00 00       	mov    eax,0x0
  4b0cb3:	e8 ac e2 aa 00       	call   f5ef64
  4b0cb8:	be 00 00 00 00       	mov    esi,0x0
  4b0cbd:	48 8b 05 d4 89 9d 01 	mov    rax,QWORD PTR [rip+0x19d89d4]        # 1e89698
  4b0cc4:	48 89 c7             	mov    rdi,rax
  4b0cc7:	e8 18 b0 42 00       	call   8dbce4
  4b0ccc:	48 8b 05 f5 d7 9d 01 	mov    rax,QWORD PTR [rip+0x19dd7f5]        # 1e8e4c8
  4b0cd3:	48 8d b8 e8 09 13 00 	lea    rdi,[rax+0x1309e8]
  4b0cda:	e8 d9 61 4c 00       	call   976eb8
  4b0cdf:	e8 74 57 60 00       	call   ab6458
  4b0ce4:	e8 67 df 67 00       	call   b2ec50
  4b0ce9:	48 8b 05 d8 d7 9d 01 	mov    rax,QWORD PTR [rip+0x19dd7d8]        # 1e8e4c8
  4b0cf0:	48 8d b8 38 2f 1a 00 	lea    rdi,[rax+0x1a2f38]
  4b0cf7:	e8 06 f6 6b 00       	call   b70302
  4b0cfc:	be 00 00 00 00       	mov    esi,0x0
  4b0d01:	48 8b 05 c0 d7 9d 01 	mov    rax,QWORD PTR [rip+0x19dd7c0]        # 1e8e4c8
  4b0d08:	48 8d b8 28 0a 13 00 	lea    rdi,[rax+0x130a28]
  4b0d0f:	e8 d0 f4 77 00       	call   c301e4
  4b0d14:	e8 0b 61 6c 00       	call   b76e24
  4b0d19:	48 89 c7             	mov    rdi,rax
  4b0d1c:	e8 a5 61 6c 00       	call   b76ec6
  4b0d21:	e8 0c 15 6d 00       	call   b82232
  4b0d26:	48 89 c7             	mov    rdi,rax
  4b0d29:	e8 58 16 6d 00       	call   b82386
  4b0d2e:	e8 f5 e2 6e 00       	call   b9f028
  4b0d33:	48 89 c7             	mov    rdi,rax
  4b0d36:	e8 cd e5 6e 00       	call   b9f308
  4b0d3b:	e8 94 5f 33 00       	call   7e6cd4
  4b0d40:	48 89 c7             	mov    rdi,rax
  4b0d43:	e8 5c 60 33 00       	call   7e6da4
  4b0d48:	e8 4f 13 70 00       	call   bb209c
  4b0d4d:	48 89 c7             	mov    rdi,rax
  4b0d50:	e8 27 14 70 00       	call   bb217c
  4b0d55:	e8 28 7a 70 00       	call   bb8782
  4b0d5a:	48 89 c7             	mov    rdi,rax
  4b0d5d:	e8 c2 7a 70 00       	call   bb8824
  4b0d62:	e8 00 a4 00 00       	call   4bb167
  4b0d67:	48 8b 05 3a c1 9d 01 	mov    rax,QWORD PTR [rip+0x19dc13a]        # 1e8cea8
  4b0d6e:	48 89 c7             	mov    rdi,rax
  4b0d71:	e8 da 03 7c 00       	call   c71150
  4b0d76:	e8 49 23 85 00       	call   d030c4
  4b0d7b:	48 89 c7             	mov    rdi,rax
  4b0d7e:	e8 e3 23 85 00       	call   d03166
  4b0d83:	e8 c8 a2 86 00       	call   d1b050
  4b0d88:	48 89 c7             	mov    rdi,rax
  4b0d8b:	e8 62 a3 86 00       	call   d1b0f2
  4b0d90:	e8 63 14 87 00       	call   d221f8
  4b0d95:	48 89 c7             	mov    rdi,rax
  4b0d98:	e8 fd 14 87 00       	call   d2229a
  4b0d9d:	e8 26 29 86 00       	call   d136c8
  4b0da2:	48 89 c7             	mov    rdi,rax
  4b0da5:	e8 c0 29 86 00       	call   d1376a
  4b0daa:	e8 9f ee 7c 00       	call   c7fc4e
  4b0daf:	48 89 c7             	mov    rdi,rax
  4b0db2:	e8 cb e5 7c 00       	call   c7f382
  4b0db7:	e8 8c cb 7d 00       	call   c8d948
  4b0dbc:	48 89 c7             	mov    rdi,rax
  4b0dbf:	e8 26 cc 7d 00       	call   c8d9ea
  4b0dc4:	e8 f3 0b 84 00       	call   cf19bc
  4b0dc9:	48 89 c7             	mov    rdi,rax
  4b0dcc:	e8 8d 0c 84 00       	call   cf1a5e
  4b0dd1:	e8 fe 95 00 00       	call   4ba3d4
  4b0dd6:	48 89 c7             	mov    rdi,rax
  4b0dd9:	e8 56 d6 7e 00       	call   c9e434
  4b0dde:	e8 cf e1 87 00       	call   d2efb2
  4b0de3:	48 89 c7             	mov    rdi,rax
  4b0de6:	e8 6d f4 87 00       	call   d30258
  4b0deb:	ba 20 00 00 00       	mov    edx,0x20
  4b0df0:	be 00 00 00 00       	mov    esi,0x0
  4b0df5:	48 8b 05 cc d6 9d 01 	mov    rax,QWORD PTR [rip+0x19dd6cc]        # 1e8e4c8
  4b0dfc:	48 8d b8 e9 2f 1a 00 	lea    rdi,[rax+0x1a2fe9]
  4b0e03:	e8 60 a4 f9 ff       	call   44b268
  4b0e08:	e8 1d 6f 84 00       	call   cf7d2a
  4b0e0d:	48 89 c7             	mov    rdi,rax
  4b0e10:	e8 b7 6f 84 00       	call   cf7dcc
  4b0e15:	e8 c1 a3 00 00       	call   4bb1db
  4b0e1a:	48 89 c7             	mov    rdi,rax
  4b0e1d:	e8 d8 db 8d 00       	call   d8e9fa
  4b0e22:	e8 33 c8 8b 00       	call   d6d65a
  4b0e27:	48 8d 0d c3 cf ea 00 	lea    rcx,[rip+0xeacfc3]        # 135ddf1
  4b0e2e:	48 8d 15 cf cf ea 00 	lea    rdx,[rip+0xeacfcf]        # 135de04
  4b0e35:	be 00 00 00 00       	mov    esi,0x0
  4b0e3a:	48 89 c7             	mov    rdi,rax
  4b0e3d:	b8 00 00 00 00       	mov    eax,0x0
  4b0e42:	e8 2d c9 8b 00       	call   d6d774
  4b0e47:	48 8b 05 3a a8 9d 01 	mov    rax,QWORD PTR [rip+0x19da83a]        # 1e8b688
  4b0e4e:	48 8b 58 28          	mov    rbx,QWORD PTR [rax+0x28]
  4b0e52:	e8 dd 7c 8c 00       	call   d78b34
  4b0e57:	4c 8d 05 1b c9 ea 00 	lea    r8,[rip+0xeac91b]        # 135d779
  4b0e5e:	b9 00 00 00 00       	mov    ecx,0x0
  4b0e63:	48 89 da             	mov    rdx,rbx
  4b0e66:	be 00 00 00 00       	mov    esi,0x0
  4b0e6b:	48 89 c7             	mov    rdi,rax
  4b0e6e:	b8 00 00 00 00       	mov    eax,0x0
  4b0e73:	e8 b8 90 8c 00       	call   d79f30
  4b0e78:	e8 0c 96 00 00       	call   4ba489
  4b0e7d:	48 89 c7             	mov    rdi,rax
  4b0e80:	e8 e9 5f 8e 00       	call   d96e6e
  4b0e85:	e8 0a 96 00 00       	call   4ba494
  4b0e8a:	48 89 c7             	mov    rdi,rax
  4b0e8d:	e8 18 52 8f 00       	call   da60aa
  4b0e92:	e8 b8 a3 00 00       	call   4bb24f
  4b0e97:	48 89 c7             	mov    rdi,rax
  4b0e9a:	e8 13 59 92 00       	call   dd67b2
  4b0e9f:	e8 1f a4 00 00       	call   4bb2c3
  4b0ea4:	48 89 c7             	mov    rdi,rax
  4b0ea7:	e8 1e f9 92 00       	call   de07ca
  4b0eac:	e8 86 a4 00 00       	call   4bb337
  4b0eb1:	48 89 c7             	mov    rdi,rax
  4b0eb4:	e8 fb e4 90 00       	call   dbf3b4
  4b0eb9:	bb 01 00 00 00       	mov    ebx,0x1
  4b0ebe:	eb 1f                	jmp    4b0edf
  4b0ec0:	89 d3                	mov    ebx,edx
  4b0ec2:	49 89 c4             	mov    r12,rax
  4b0ec5:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4b0ec9:	48 89 c7             	mov    rdi,rax
  4b0ecc:	e8 17 aa fa ff       	call   45b8e8
  4b0ed1:	4c 89 e0             	mov    rax,r12
  4b0ed4:	48 63 d3             	movsxd rdx,ebx
  4b0ed7:	48 89 c7             	mov    rdi,rax
  4b0eda:	e8 49 a9 f9 ff       	call   44b828
  4b0edf:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4b0ee3:	48 89 c7             	mov    rdi,rax
  4b0ee6:	e8 fd a9 fa ff       	call   45b8e8
  4b0eeb:	89 d8                	mov    eax,ebx
  4b0eed:	48 81 c4 c8 00 00 00 	add    rsp,0xc8
  4b0ef4:	5b                   	pop    rbx
  4b0ef5:	41 5c                	pop    r12
  4b0ef7:	41 5d                	pop    r13
  4b0ef9:	c9                   	leave
  4b0efa:	c3                   	ret
