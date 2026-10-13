
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004880e0:
  4880e0:	55                   	push   rbp
  4880e1:	48 89 e5             	mov    rbp,rsp
  4880e4:	41 54                	push   r12
  4880e6:	53                   	push   rbx
  4880e7:	48 81 ec 20 01 00 00 	sub    rsp,0x120
  4880ee:	48 89 bd 08 ff ff ff 	mov    QWORD PTR [rbp-0xf8],rdi
  4880f5:	89 b5 04 ff ff ff    	mov    DWORD PTR [rbp-0xfc],esi
  4880fb:	48 89 95 f8 fe ff ff 	mov    QWORD PTR [rbp-0x108],rdx
  488102:	48 89 8d f0 fe ff ff 	mov    QWORD PTR [rbp-0x110],rcx
  488109:	4c 89 85 e8 fe ff ff 	mov    QWORD PTR [rbp-0x118],r8
  488110:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  488117:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  48811b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  48811f:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  488122:	3c 21                	cmp    al,0x21
  488124:	74 0a                	je     488130
  488126:	b8 00 00 00 00       	mov    eax,0x0
  48812b:	e9 e6 03 00 00       	jmp    488516
  488130:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  488137:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  48813b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  48813f:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  488142:	83 f8 09             	cmp    eax,0x9
  488145:	75 6c                	jne    4881b3
  488147:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  48814b:	0f b7 40 05          	movzx  eax,WORD PTR [rax+0x5]
  48814f:	66 83 f8 0e          	cmp    ax,0xe
  488153:	75 5e                	jne    4881b3
  488155:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  488159:	0f b7 40 07          	movzx  eax,WORD PTR [rax+0x7]
  48815d:	66 83 f8 09          	cmp    ax,0x9
  488161:	75 50                	jne    4881b3
  488163:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  488167:	0f b6 40 09          	movzx  eax,BYTE PTR [rax+0x9]
  48816b:	3c 0e                	cmp    al,0xe
  48816d:	75 44                	jne    4881b3
  48816f:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  488175:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  48817c:	89 d6                	mov    esi,edx
  48817e:	48 89 c7             	mov    rdi,rax
  488181:	e8 f8 e1 ff ff       	call   48637e
  488186:	48 89 c2             	mov    rdx,rax
  488189:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  48818d:	48 8d 58 11          	lea    rbx,[rax+0x11]
  488191:	8b 85 04 ff ff ff    	mov    eax,DWORD PTR [rbp-0xfc]
  488197:	49 89 d0             	mov    r8,rdx
  48819a:	89 c1                	mov    ecx,eax
  48819c:	48 89 da             	mov    rdx,rbx
  48819f:	be 5a b1 35 01       	mov    esi,0x135b15a
  4881a4:	bf 03 00 00 00       	mov    edi,0x3
  4881a9:	b8 00 00 00 00       	mov    eax,0x0
  4881ae:	e8 e9 80 ad 00       	call   f6029c
  4881b3:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  4881b9:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  4881c0:	89 d6                	mov    esi,edx
  4881c2:	48 89 c7             	mov    rdi,rax
  4881c5:	e8 b4 e1 ff ff       	call   48637e
  4881ca:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4881ce:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  4881d3:	75 0a                	jne    4881df
  4881d5:	b8 00 00 00 00       	mov    eax,0x0
  4881da:	e9 37 03 00 00       	jmp    488516
  4881df:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4881e3:	48 89 c7             	mov    rdi,rax
  4881e6:	e8 19 65 fd ff       	call   45e704
  4881eb:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4881ee:	48 8d 45 c7          	lea    rax,[rbp-0x39]
  4881f2:	48 89 c7             	mov    rdi,rax
  4881f5:	e8 6e 3c fc ff       	call   44be68
  4881fa:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4881fe:	48 8d 48 31          	lea    rcx,[rax+0x31]
  488202:	48 8d 55 c7          	lea    rdx,[rbp-0x39]
  488206:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  48820a:	48 89 ce             	mov    rsi,rcx
  48820d:	48 89 c7             	mov    rdi,rax
  488210:	e8 b3 3f fc ff       	call   44c1c8
  488215:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  488219:	48 8d 70 01          	lea    rsi,[rax+0x1]
  48821d:	48 8b 05 5c 37 ad 01 	mov    rax,QWORD PTR [rip+0x1ad375c]        # 1f5b980
  488224:	48 8d 7d b0          	lea    rdi,[rbp-0x50]
  488228:	48 8d 4d ac          	lea    rcx,[rbp-0x54]
  48822c:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  48822f:	8b 9d 04 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xfc]
  488235:	49 89 f9             	mov    r9,rdi
  488238:	49 89 c8             	mov    r8,rcx
  48823b:	89 d1                	mov    ecx,edx
  48823d:	48 89 f2             	mov    rdx,rsi
  488240:	89 de                	mov    esi,ebx
  488242:	48 89 c7             	mov    rdi,rax
  488245:	e8 da 36 1f 00       	call   67b924
  48824a:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  48824d:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  488251:	48 89 c7             	mov    rdi,rax
  488254:	e8 4f 3f fc ff       	call   44c1a8
  488259:	eb 38                	jmp    488293
  48825b:	89 d3                	mov    ebx,edx
  48825d:	49 89 c4             	mov    r12,rax
  488260:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  488264:	48 89 c7             	mov    rdi,rax
  488267:	e8 3c 3f fc ff       	call   44c1a8
  48826c:	4c 89 e0             	mov    rax,r12
  48826f:	48 63 d3             	movsxd rdx,ebx
  488272:	eb 00                	jmp    488274
  488274:	89 d3                	mov    ebx,edx
  488276:	49 89 c4             	mov    r12,rax
  488279:	48 8d 45 c7          	lea    rax,[rbp-0x39]
  48827d:	48 89 c7             	mov    rdi,rax
  488280:	e8 53 40 fc ff       	call   44c2d8
  488285:	4c 89 e0             	mov    rax,r12
  488288:	48 63 d3             	movsxd rdx,ebx
  48828b:	48 89 c7             	mov    rdi,rax
  48828e:	e8 95 35 fc ff       	call   44b828
  488293:	48 8d 45 c7          	lea    rax,[rbp-0x39]
  488297:	48 89 c7             	mov    rdi,rax
  48829a:	e8 39 40 fc ff       	call   44c2d8
  48829f:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  4882a3:	0f 84 03 02 00 00    	je     4884ac
  4882a9:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  4882b0:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  4882b6:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  4882bc:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  4882c3:	89 d6                	mov    esi,edx
  4882c5:	48 89 c7             	mov    rdi,rax
  4882c8:	e8 4f 3b 01 00       	call   49be1c
  4882cd:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4882d0:	48 63 d0             	movsxd rdx,eax
  4882d3:	48 8b 05 a6 36 ad 01 	mov    rax,QWORD PTR [rip+0x1ad36a6]        # 1f5b980
  4882da:	b9 00 00 00 00       	mov    ecx,0x0
  4882df:	be 08 00 00 00       	mov    esi,0x8
  4882e4:	48 89 c7             	mov    rdi,rax
  4882e7:	e8 6a d2 1e 00       	call   675556
  4882ec:	85 c0                	test   eax,eax
  4882ee:	0f 95 c0             	setne  al
  4882f1:	88 45 ef             	mov    BYTE PTR [rbp-0x11],al
  4882f4:	c6 85 50 ff ff ff 23 	mov    BYTE PTR [rbp-0xb0],0x23
  4882fb:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4882fe:	48 63 d0             	movsxd rdx,eax
  488301:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  488308:	48 8d 58 01          	lea    rbx,[rax+0x1]
  48830c:	48 8b 05 6d 36 ad 01 	mov    rax,QWORD PTR [rip+0x1ad366d]        # 1f5b980
  488313:	48 89 d1             	mov    rcx,rdx
  488316:	48 89 da             	mov    rdx,rbx
  488319:	be 02 00 00 00       	mov    esi,0x2
  48831e:	48 89 c7             	mov    rdi,rax
  488321:	e8 30 d2 1e 00       	call   675556
  488326:	48 8b 05 53 36 ad 01 	mov    rax,QWORD PTR [rip+0x1ad3653]        # 1f5b980
  48832d:	48 8d 95 50 ff ff ff 	lea    rdx,[rbp-0xb0]
  488334:	48 8d 4a 01          	lea    rcx,[rdx+0x1]
  488338:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  48833b:	49 89 c8             	mov    r8,rcx
  48833e:	89 d1                	mov    ecx,edx
  488340:	ba 78 b1 35 01       	mov    edx,0x135b178
  488345:	be 00 00 00 00       	mov    esi,0x0
  48834a:	48 89 c7             	mov    rdi,rax
  48834d:	b8 00 00 00 00       	mov    eax,0x0
  488352:	e8 85 55 1f 00       	call   67d8dc
  488357:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  48835a:	48 63 c8             	movsxd rcx,eax
  48835d:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  488361:	48 8b 05 18 36 ad 01 	mov    rax,QWORD PTR [rip+0x1ad3618]        # 1f5b980
  488368:	be 00 00 00 00       	mov    esi,0x0
  48836d:	48 89 c7             	mov    rdi,rax
  488370:	e8 e1 d1 1e 00       	call   675556
  488375:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  488379:	4c 8d 60 31          	lea    r12,[rax+0x31]
  48837d:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  488383:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  48838a:	89 d6                	mov    esi,edx
  48838c:	48 89 c7             	mov    rdi,rax
  48838f:	e8 ea df ff ff       	call   48637e
  488394:	48 89 c2             	mov    rdx,rax
  488397:	48 8d 5d 80          	lea    rbx,[rbp-0x80]
  48839b:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  4883a2:	48 8d 48 01          	lea    rcx,[rax+0x1]
  4883a6:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4883a9:	4c 89 24 24          	mov    QWORD PTR [rsp],r12
  4883ad:	49 89 d1             	mov    r9,rdx
  4883b0:	49 89 d8             	mov    r8,rbx
  4883b3:	89 c2                	mov    edx,eax
  4883b5:	be a8 b1 35 01       	mov    esi,0x135b1a8
  4883ba:	bf 06 00 00 00       	mov    edi,0x6
  4883bf:	b8 00 00 00 00       	mov    eax,0x0
  4883c4:	e8 d3 7e ad 00       	call   f6029c
  4883c9:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  4883cf:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  4883d6:	89 d6                	mov    esi,edx
  4883d8:	48 89 c7             	mov    rdi,rax
  4883db:	e8 9e df ff ff       	call   48637e
  4883e0:	48 89 c1             	mov    rcx,rax
  4883e3:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  4883ea:	ba 10 00 00 00       	mov    edx,0x10
  4883ef:	48 89 ce             	mov    rsi,rcx
  4883f2:	48 89 c7             	mov    rdi,rax
  4883f5:	e8 0e 2c fc ff       	call   44b008
  4883fa:	c6 85 1f ff ff ff 00 	mov    BYTE PTR [rbp-0xe1],0x0
  488401:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  488408:	be e3 b1 35 01       	mov    esi,0x135b1e3
  48840d:	48 89 c7             	mov    rdi,rax
  488410:	e8 f3 2d fc ff       	call   44b208
  488415:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  488419:	48 8d 48 31          	lea    rcx,[rax+0x31]
  48841d:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  488424:	48 83 c0 10          	add    rax,0x10
  488428:	ba 10 00 00 00       	mov    edx,0x10
  48842d:	48 89 ce             	mov    rsi,rcx
  488430:	48 89 c7             	mov    rdi,rax
  488433:	e8 d0 2b fc ff       	call   44b008
  488438:	c6 85 2f ff ff ff 00 	mov    BYTE PTR [rbp-0xd1],0x0
  48843f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  488443:	48 8d 48 41          	lea    rcx,[rax+0x41]
  488447:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  48844e:	48 83 c0 20          	add    rax,0x20
  488452:	ba 20 00 00 00       	mov    edx,0x20
  488457:	48 89 ce             	mov    rsi,rcx
  48845a:	48 89 c7             	mov    rdi,rax
  48845d:	e8 66 3b fc ff       	call   44bfc8
  488462:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  488465:	48 63 c8             	movsxd rcx,eax
  488468:	48 8d 95 10 ff ff ff 	lea    rdx,[rbp-0xf0]
  48846f:	48 8b 05 0a 35 ad 01 	mov    rax,QWORD PTR [rip+0x1ad350a]        # 1f5b980
  488476:	be 35 00 00 00       	mov    esi,0x35
  48847b:	48 89 c7             	mov    rdi,rax
  48847e:	e8 93 e5 1e 00       	call   676a16
  488483:	0f b6 45 ef          	movzx  eax,BYTE PTR [rbp-0x11]
  488487:	83 f0 01             	xor    eax,0x1
  48848a:	84 c0                	test   al,al
  48848c:	74 19                	je     4884a7
  48848e:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  488495:	ba 21 00 00 00       	mov    edx,0x21
  48849a:	48 89 c6             	mov    rsi,rax
  48849d:	bf 80 4f f6 01       	mov    edi,0x1f64f80
  4884a2:	e8 c7 6f ff ff       	call   47f46e
  4884a7:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4884aa:	eb 6a                	jmp    488516
  4884ac:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4884b0:	48 8d 50 01          	lea    rdx,[rax+0x1]
  4884b4:	48 8b 05 c5 34 ad 01 	mov    rax,QWORD PTR [rip+0x1ad34c5]        # 1f5b980
  4884bb:	8b 8d 04 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xfc]
  4884c1:	89 ce                	mov    esi,ecx
  4884c3:	48 89 c7             	mov    rdi,rax
  4884c6:	e8 c9 c8 1e 00       	call   674d94
  4884cb:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  4884ce:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  4884d2:	74 3d                	je     488511
  4884d4:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  4884da:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  4884e1:	89 d6                	mov    esi,edx
  4884e3:	48 89 c7             	mov    rdi,rax
  4884e6:	e8 31 39 01 00       	call   49be1c
  4884eb:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  4884f2:	c7 00 01 00 00 00    	mov    DWORD PTR [rax],0x1
  4884f8:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4884fb:	89 c6                	mov    esi,eax
  4884fd:	bf e8 b1 35 01       	mov    edi,0x135b1e8
  488502:	b8 00 00 00 00       	mov    eax,0x0
  488507:	e8 5c 29 fc ff       	call   44ae68
  48850c:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  48850f:	eb 05                	jmp    488516
  488511:	b8 00 00 00 00       	mov    eax,0x0
  488516:	48 81 c4 20 01 00 00 	add    rsp,0x120
  48851d:	5b                   	pop    rbx
  48851e:	41 5c                	pop    r12
  488520:	c9                   	leave
  488521:	c3                   	ret
