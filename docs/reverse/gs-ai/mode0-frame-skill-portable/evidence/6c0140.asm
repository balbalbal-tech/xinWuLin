
cloudlane-task-native-inventory/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000006c0140 <_ZN13KSkillManagerD1Ev@@Base+0x1e44>:
  6c0140:	55                   	push   rbp
  6c0141:	48 89 e5             	mov    rbp,rsp
  6c0144:	41 55                	push   r13
  6c0146:	41 54                	push   r12
  6c0148:	53                   	push   rbx
  6c0149:	48 83 ec 38          	sub    rsp,0x38
  6c014d:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  6c0151:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  6c0154:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  6c0157:	89 4d bc             	mov    DWORD PTR [rbp-0x44],ecx
  6c015a:	44 89 45 b8          	mov    DWORD PTR [rbp-0x48],r8d
  6c015e:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  6c0165:	00 
  6c0166:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  6c016a:	0f 84 0f 03 00 00    	je     6c047f <_ZN13KSkillManagerD1Ev@@Base+0x2183>
  6c0170:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  6c0174:	7e 0c                	jle    6c0182 <_ZN13KSkillManagerD1Ev@@Base+0x1e86>
  6c0176:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  6c017a:	7e 06                	jle    6c0182 <_ZN13KSkillManagerD1Ev@@Base+0x1e86>
  6c017c:	83 7d c0 63          	cmp    DWORD PTR [rbp-0x40],0x63
  6c0180:	7e 0a                	jle    6c018c <_ZN13KSkillManagerD1Ev@@Base+0x1e90>
  6c0182:	b8 00 00 00 00       	mov    eax,0x0
  6c0187:	e9 ef 04 00 00       	jmp    6c067b <_ZN13KSkillManagerD1Ev@@Base+0x237f>
  6c018c:	c7 45 d8 01 00 00 00 	mov    DWORD PTR [rbp-0x28],0x1
  6c0193:	83 7d b8 01          	cmp    DWORD PTR [rbp-0x48],0x1
  6c0197:	0f 85 67 01 00 00    	jne    6c0304 <_ZN13KSkillManagerD1Ev@@Base+0x2008>
  6c019d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c01a1:	8b 80 bc 03 00 00    	mov    eax,DWORD PTR [rax+0x3bc]
  6c01a7:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  6c01aa:	7f 0a                	jg     6c01b6 <_ZN13KSkillManagerD1Ev@@Base+0x1eba>
  6c01ac:	b8 00 00 00 00       	mov    eax,0x0
  6c01b1:	e9 c5 04 00 00       	jmp    6c067b <_ZN13KSkillManagerD1Ev@@Base+0x237f>
  6c01b6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c01ba:	48 8b 80 d8 00 00 00 	mov    rax,QWORD PTR [rax+0xd8]
  6c01c1:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c01c4:	48 63 d2             	movsxd rdx,edx
  6c01c7:	48 c1 e2 03          	shl    rdx,0x3
  6c01cb:	48 01 d0             	add    rax,rdx
  6c01ce:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c01d1:	48 85 c0             	test   rax,rax
  6c01d4:	75 3f                	jne    6c0215 <_ZN13KSkillManagerD1Ev@@Base+0x1f19>
  6c01d6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c01da:	48 8b 80 d8 00 00 00 	mov    rax,QWORD PTR [rax+0xd8]
  6c01e1:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c01e4:	48 63 d2             	movsxd rdx,edx
  6c01e7:	48 c1 e2 03          	shl    rdx,0x3
  6c01eb:	4c 8d 24 10          	lea    r12,[rax+rdx*1]
  6c01ef:	bf 38 00 00 00       	mov    edi,0x38
  6c01f4:	e8 07 4e c9 00       	call   1355000 <_Znam@@Base>
  6c01f9:	48 89 c3             	mov    rbx,rax
  6c01fc:	48 89 d8             	mov    rax,rbx
  6c01ff:	48 89 c7             	mov    rdi,rax
  6c0202:	e8 b9 a3 00 00       	call   6ca5c0 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x2b6>
  6c0207:	48 89 d8             	mov    rax,rbx
  6c020a:	49 89 04 24          	mov    QWORD PTR [r12],rax
  6c020e:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  6c0215:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c0219:	48 8b 80 d8 00 00 00 	mov    rax,QWORD PTR [rax+0xd8]
  6c0220:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c0223:	48 63 d2             	movsxd rdx,edx
  6c0226:	48 c1 e2 03          	shl    rdx,0x3
  6c022a:	48 01 d0             	add    rax,rdx
  6c022d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c0230:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6c0234:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6c0238:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c023b:	48 83 c0 28          	add    rax,0x28
  6c023f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c0242:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c0245:	8d 7a 01             	lea    edi,[rdx+0x1]
  6c0248:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  6c024c:	48 8b b2 f8 00 00 00 	mov    rsi,QWORD PTR [rdx+0xf8]
  6c0253:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6c0256:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6c0259:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  6c025d:	41 89 c8             	mov    r8d,ecx
  6c0260:	89 d1                	mov    ecx,edx
  6c0262:	89 fa                	mov    edx,edi
  6c0264:	48 89 df             	mov    rdi,rbx
  6c0267:	ff d0                	call   rax
  6c0269:	85 c0                	test   eax,eax
  6c026b:	0f 94 c0             	sete   al
  6c026e:	84 c0                	test   al,al
  6c0270:	0f 84 01 04 00 00    	je     6c0677 <_ZN13KSkillManagerD1Ev@@Base+0x237b>
  6c0276:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c027a:	48 8b 80 d8 00 00 00 	mov    rax,QWORD PTR [rax+0xd8]
  6c0281:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c0284:	48 63 d2             	movsxd rdx,edx
  6c0287:	48 c1 e2 03          	shl    rdx,0x3
  6c028b:	48 01 d0             	add    rax,rdx
  6c028e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c0291:	48 85 c0             	test   rax,rax
  6c0294:	74 45                	je     6c02db <_ZN13KSkillManagerD1Ev@@Base+0x1fdf>
  6c0296:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c029a:	48 8b 80 d8 00 00 00 	mov    rax,QWORD PTR [rax+0xd8]
  6c02a1:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c02a4:	48 63 d2             	movsxd rdx,edx
  6c02a7:	48 c1 e2 03          	shl    rdx,0x3
  6c02ab:	48 01 d0             	add    rax,rdx
  6c02ae:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c02b1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c02b4:	48 83 c0 08          	add    rax,0x8
  6c02b8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c02bb:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  6c02bf:	48 8b 92 d8 00 00 00 	mov    rdx,QWORD PTR [rdx+0xd8]
  6c02c6:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  6c02c9:	48 63 c9             	movsxd rcx,ecx
  6c02cc:	48 c1 e1 03          	shl    rcx,0x3
  6c02d0:	48 01 ca             	add    rdx,rcx
  6c02d3:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  6c02d6:	48 89 d7             	mov    rdi,rdx
  6c02d9:	ff d0                	call   rax
  6c02db:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c02df:	48 8b 80 d8 00 00 00 	mov    rax,QWORD PTR [rax+0xd8]
  6c02e6:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c02e9:	48 63 d2             	movsxd rdx,edx
  6c02ec:	48 c1 e2 03          	shl    rdx,0x3
  6c02f0:	48 01 d0             	add    rax,rdx
  6c02f3:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  6c02fa:	b8 00 00 00 00       	mov    eax,0x0
  6c02ff:	e9 77 03 00 00       	jmp    6c067b <_ZN13KSkillManagerD1Ev@@Base+0x237f>
  6c0304:	83 7d b8 00          	cmp    DWORD PTR [rbp-0x48],0x0
  6c0308:	0f 85 67 01 00 00    	jne    6c0475 <_ZN13KSkillManagerD1Ev@@Base+0x2179>
  6c030e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c0312:	8b 80 c0 03 00 00    	mov    eax,DWORD PTR [rax+0x3c0]
  6c0318:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  6c031b:	7f 0a                	jg     6c0327 <_ZN13KSkillManagerD1Ev@@Base+0x202b>
  6c031d:	b8 00 00 00 00       	mov    eax,0x0
  6c0322:	e9 54 03 00 00       	jmp    6c067b <_ZN13KSkillManagerD1Ev@@Base+0x237f>
  6c0327:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c032b:	48 8b 80 e0 00 00 00 	mov    rax,QWORD PTR [rax+0xe0]
  6c0332:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c0335:	48 63 d2             	movsxd rdx,edx
  6c0338:	48 c1 e2 03          	shl    rdx,0x3
  6c033c:	48 01 d0             	add    rax,rdx
  6c033f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c0342:	48 85 c0             	test   rax,rax
  6c0345:	75 3f                	jne    6c0386 <_ZN13KSkillManagerD1Ev@@Base+0x208a>
  6c0347:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c034b:	48 8b 80 e0 00 00 00 	mov    rax,QWORD PTR [rax+0xe0]
  6c0352:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c0355:	48 63 d2             	movsxd rdx,edx
  6c0358:	48 c1 e2 03          	shl    rdx,0x3
  6c035c:	4c 8d 24 10          	lea    r12,[rax+rdx*1]
  6c0360:	bf 98 7b 00 00       	mov    edi,0x7b98
  6c0365:	e8 96 4c c9 00       	call   1355000 <_Znam@@Base>
  6c036a:	48 89 c3             	mov    rbx,rax
  6c036d:	48 89 d8             	mov    rax,rbx
  6c0370:	48 89 c7             	mov    rdi,rax
  6c0373:	e8 a8 a2 00 00       	call   6ca620 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x316>
  6c0378:	48 89 d8             	mov    rax,rbx
  6c037b:	49 89 04 24          	mov    QWORD PTR [r12],rax
  6c037f:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  6c0386:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c038a:	48 8b 80 e0 00 00 00 	mov    rax,QWORD PTR [rax+0xe0]
  6c0391:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c0394:	48 63 d2             	movsxd rdx,edx
  6c0397:	48 c1 e2 03          	shl    rdx,0x3
  6c039b:	48 01 d0             	add    rax,rdx
  6c039e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c03a1:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6c03a5:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6c03a9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c03ac:	48 83 c0 28          	add    rax,0x28
  6c03b0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c03b3:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c03b6:	8d 7a 01             	lea    edi,[rdx+0x1]
  6c03b9:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  6c03bd:	48 8b b2 00 01 00 00 	mov    rsi,QWORD PTR [rdx+0x100]
  6c03c4:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6c03c7:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6c03ca:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  6c03ce:	41 89 c8             	mov    r8d,ecx
  6c03d1:	89 d1                	mov    ecx,edx
  6c03d3:	89 fa                	mov    edx,edi
  6c03d5:	48 89 df             	mov    rdi,rbx
  6c03d8:	ff d0                	call   rax
  6c03da:	85 c0                	test   eax,eax
  6c03dc:	0f 94 c0             	sete   al
  6c03df:	84 c0                	test   al,al
  6c03e1:	0f 84 90 02 00 00    	je     6c0677 <_ZN13KSkillManagerD1Ev@@Base+0x237b>
  6c03e7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c03eb:	48 8b 80 e0 00 00 00 	mov    rax,QWORD PTR [rax+0xe0]
  6c03f2:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c03f5:	48 63 d2             	movsxd rdx,edx
  6c03f8:	48 c1 e2 03          	shl    rdx,0x3
  6c03fc:	48 01 d0             	add    rax,rdx
  6c03ff:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c0402:	48 85 c0             	test   rax,rax
  6c0405:	74 45                	je     6c044c <_ZN13KSkillManagerD1Ev@@Base+0x2150>
  6c0407:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c040b:	48 8b 80 e0 00 00 00 	mov    rax,QWORD PTR [rax+0xe0]
  6c0412:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c0415:	48 63 d2             	movsxd rdx,edx
  6c0418:	48 c1 e2 03          	shl    rdx,0x3
  6c041c:	48 01 d0             	add    rax,rdx
  6c041f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c0422:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c0425:	48 83 c0 08          	add    rax,0x8
  6c0429:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c042c:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  6c0430:	48 8b 92 e0 00 00 00 	mov    rdx,QWORD PTR [rdx+0xe0]
  6c0437:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  6c043a:	48 63 c9             	movsxd rcx,ecx
  6c043d:	48 c1 e1 03          	shl    rcx,0x3
  6c0441:	48 01 ca             	add    rdx,rcx
  6c0444:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  6c0447:	48 89 d7             	mov    rdi,rdx
  6c044a:	ff d0                	call   rax
  6c044c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c0450:	48 8b 80 e0 00 00 00 	mov    rax,QWORD PTR [rax+0xe0]
  6c0457:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c045a:	48 63 d2             	movsxd rdx,edx
  6c045d:	48 c1 e2 03          	shl    rdx,0x3
  6c0461:	48 01 d0             	add    rax,rdx
  6c0464:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  6c046b:	b8 00 00 00 00       	mov    eax,0x0
  6c0470:	e9 06 02 00 00       	jmp    6c067b <_ZN13KSkillManagerD1Ev@@Base+0x237f>
  6c0475:	b8 00 00 00 00       	mov    eax,0x0
  6c047a:	e9 fc 01 00 00       	jmp    6c067b <_ZN13KSkillManagerD1Ev@@Base+0x237f>
  6c047f:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c0482:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c0486:	89 d6                	mov    esi,edx
  6c0488:	48 89 c7             	mov    rdi,rax
  6c048b:	e8 e6 6f f1 ff       	call   5d7476 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5ba8>
  6c0490:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  6c0493:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6c0497:	7f 0a                	jg     6c04a3 <_ZN13KSkillManagerD1Ev@@Base+0x21a7>
  6c0499:	b8 00 00 00 00       	mov    eax,0x0
  6c049e:	e9 d8 01 00 00       	jmp    6c067b <_ZN13KSkillManagerD1Ev@@Base+0x237f>
  6c04a3:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  6c04a7:	7e 31                	jle    6c04da <_ZN13KSkillManagerD1Ev@@Base+0x21de>
  6c04a9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c04ad:	48 8b 88 c8 00 00 00 	mov    rcx,QWORD PTR [rax+0xc8]
  6c04b4:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6c04b7:	48 63 d0             	movsxd rdx,eax
  6c04ba:	48 89 d0             	mov    rax,rdx
  6c04bd:	48 c1 e0 03          	shl    rax,0x3
  6c04c1:	48 01 d0             	add    rax,rdx
  6c04c4:	48 01 c0             	add    rax,rax
  6c04c7:	48 01 d0             	add    rax,rdx
  6c04ca:	48 c1 e0 02          	shl    rax,0x2
  6c04ce:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6c04d2:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  6c04d5:	3b 45 c0             	cmp    eax,DWORD PTR [rbp-0x40]
  6c04d8:	7d 0a                	jge    6c04e4 <_ZN13KSkillManagerD1Ev@@Base+0x21e8>
  6c04da:	b8 00 00 00 00       	mov    eax,0x0
  6c04df:	e9 97 01 00 00       	jmp    6c067b <_ZN13KSkillManagerD1Ev@@Base+0x237f>
  6c04e4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c04e8:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  6c04ef:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6c04f2:	48 63 d2             	movsxd rdx,edx
  6c04f5:	48 c1 e2 03          	shl    rdx,0x3
  6c04f9:	48 01 d0             	add    rax,rdx
  6c04fc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c04ff:	48 85 c0             	test   rax,rax
  6c0502:	0f 84 8c 00 00 00    	je     6c0594 <_ZN13KSkillManagerD1Ev@@Base+0x2298>
  6c0508:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c050c:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  6c0513:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6c0516:	48 63 d2             	movsxd rdx,edx
  6c0519:	48 c1 e2 03          	shl    rdx,0x3
  6c051d:	48 01 d0             	add    rax,rdx
  6c0520:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c0523:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6c0527:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6c052b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c052e:	48 83 c0 28          	add    rax,0x28
  6c0532:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6c0535:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c0539:	48 8b 88 c8 00 00 00 	mov    rcx,QWORD PTR [rax+0xc8]
  6c0540:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6c0543:	48 63 d0             	movsxd rdx,eax
  6c0546:	48 89 d0             	mov    rax,rdx
  6c0549:	48 c1 e0 03          	shl    rax,0x3
  6c054d:	48 01 d0             	add    rax,rdx
  6c0550:	48 01 c0             	add    rax,rax
  6c0553:	48 01 d0             	add    rax,rdx
  6c0556:	48 c1 e0 02          	shl    rax,0x2
  6c055a:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6c055e:	8b 10                	mov    edx,DWORD PTR [rax]
  6c0560:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c0564:	48 8b b0 f0 00 00 00 	mov    rsi,QWORD PTR [rax+0xf0]
  6c056b:	8b 4d c0             	mov    ecx,DWORD PTR [rbp-0x40]
  6c056e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6c0572:	41 b8 01 00 00 00    	mov    r8d,0x1
  6c0578:	48 89 c7             	mov    rdi,rax
  6c057b:	ff d3                	call   rbx
  6c057d:	85 c0                	test   eax,eax
  6c057f:	0f 94 c0             	sete   al
  6c0582:	84 c0                	test   al,al
  6c0584:	0f 84 ed 00 00 00    	je     6c0677 <_ZN13KSkillManagerD1Ev@@Base+0x237b>
  6c058a:	b8 00 00 00 00       	mov    eax,0x0
  6c058f:	e9 e7 00 00 00       	jmp    6c067b <_ZN13KSkillManagerD1Ev@@Base+0x237f>
  6c0594:	bf 10 81 01 00       	mov    edi,0x18110
  6c0599:	e8 62 4a c9 00       	call   1355000 <_Znam@@Base>
  6c059e:	48 89 c3             	mov    rbx,rax
  6c05a1:	48 89 d8             	mov    rax,rbx
  6c05a4:	48 89 c7             	mov    rdi,rax
  6c05a7:	e8 70 ba fd ff       	call   69c01c <_ZN10KMissleSetD1Ev@@Base+0x6d2a>
  6c05ac:	eb 1c                	jmp    6c05ca <_ZN13KSkillManagerD1Ev@@Base+0x22ce>
  6c05ae:	41 89 d4             	mov    r12d,edx
  6c05b1:	49 89 c5             	mov    r13,rax
  6c05b4:	48 89 df             	mov    rdi,rbx
  6c05b7:	e8 04 3e c9 00       	call   13543c0 <_ZdaPv@@Base>
  6c05bc:	4c 89 e8             	mov    rax,r13
  6c05bf:	49 63 d4             	movsxd rdx,r12d
  6c05c2:	48 89 c7             	mov    rdi,rax
  6c05c5:	e8 5e b2 d8 ff       	call   44b828 <_Unwind_Resume@plt>
  6c05ca:	48 89 d8             	mov    rax,rbx
  6c05cd:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6c05d1:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6c05d5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c05d8:	48 83 c0 28          	add    rax,0x28
  6c05dc:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6c05df:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c05e3:	48 8b 88 c8 00 00 00 	mov    rcx,QWORD PTR [rax+0xc8]
  6c05ea:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6c05ed:	48 63 d0             	movsxd rdx,eax
  6c05f0:	48 89 d0             	mov    rax,rdx
  6c05f3:	48 c1 e0 03          	shl    rax,0x3
  6c05f7:	48 01 d0             	add    rax,rdx
  6c05fa:	48 01 c0             	add    rax,rax
  6c05fd:	48 01 d0             	add    rax,rdx
  6c0600:	48 c1 e0 02          	shl    rax,0x2
  6c0604:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6c0608:	8b 10                	mov    edx,DWORD PTR [rax]
  6c060a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c060e:	48 8b b0 f0 00 00 00 	mov    rsi,QWORD PTR [rax+0xf0]
  6c0615:	8b 4d c0             	mov    ecx,DWORD PTR [rbp-0x40]
  6c0618:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6c061c:	41 b8 00 00 00 00    	mov    r8d,0x0
  6c0622:	48 89 c7             	mov    rdi,rax
  6c0625:	ff d3                	call   rbx
  6c0627:	85 c0                	test   eax,eax
  6c0629:	0f 95 c0             	setne  al
  6c062c:	84 c0                	test   al,al
  6c062e:	74 22                	je     6c0652 <_ZN13KSkillManagerD1Ev@@Base+0x2356>
  6c0630:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c0634:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  6c063b:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6c063e:	48 63 d2             	movsxd rdx,edx
  6c0641:	48 c1 e2 03          	shl    rdx,0x3
  6c0645:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  6c0649:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6c064d:	48 89 02             	mov    QWORD PTR [rdx],rax
  6c0650:	eb 25                	jmp    6c0677 <_ZN13KSkillManagerD1Ev@@Base+0x237b>
  6c0652:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  6c0657:	74 17                	je     6c0670 <_ZN13KSkillManagerD1Ev@@Base+0x2374>
  6c0659:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6c065d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c0660:	48 83 c0 08          	add    rax,0x8
  6c0664:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c0667:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  6c066b:	48 89 d7             	mov    rdi,rdx
  6c066e:	ff d0                	call   rax
  6c0670:	b8 00 00 00 00       	mov    eax,0x0
  6c0675:	eb 04                	jmp    6c067b <_ZN13KSkillManagerD1Ev@@Base+0x237f>
  6c0677:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6c067b:	48 83 c4 38          	add    rsp,0x38
  6c067f:	5b                   	pop    rbx
  6c0680:	41 5c                	pop    r12
  6c0682:	41 5d                	pop    r13
  6c0684:	c9                   	leave
  6c0685:	c3                   	ret
