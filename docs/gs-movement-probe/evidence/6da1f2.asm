
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006da1f2 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xfee8>:
  6da1f2:	55                   	push   rbp
  6da1f3:	48 89 e5             	mov    rbp,rsp
  6da1f6:	53                   	push   rbx
  6da1f7:	48 83 ec 38          	sub    rsp,0x38
  6da1fb:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6da1ff:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  6da202:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  6da205:	89 4d cc             	mov    DWORD PTR [rbp-0x34],ecx
  6da208:	44 89 45 c8          	mov    DWORD PTR [rbp-0x38],r8d
  6da20c:	44 89 4d c4          	mov    DWORD PTR [rbp-0x3c],r9d
  6da210:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  6da213:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  6da216:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6da219:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  6da21c:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6da21f:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  6da222:	8b 45 10             	mov    eax,DWORD PTR [rbp+0x10]
  6da225:	01 45 c8             	add    DWORD PTR [rbp-0x38],eax
  6da228:	8b 45 18             	mov    eax,DWORD PTR [rbp+0x18]
  6da22b:	01 45 c4             	add    DWORD PTR [rbp-0x3c],eax
  6da22e:	eb 0b                	jmp    6da23b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xff31>
  6da230:	81 45 c8 00 80 00 00 	add    DWORD PTR [rbp-0x38],0x8000
  6da237:	83 6d d0 01          	sub    DWORD PTR [rbp-0x30],0x1
  6da23b:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  6da23e:	c1 e8 1f             	shr    eax,0x1f
  6da241:	84 c0                	test   al,al
  6da243:	75 eb                	jne    6da230 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xff26>
  6da245:	eb 0b                	jmp    6da252 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xff48>
  6da247:	81 6d c8 00 80 00 00 	sub    DWORD PTR [rbp-0x38],0x8000
  6da24e:	83 45 d0 01          	add    DWORD PTR [rbp-0x30],0x1
  6da252:	81 7d c8 ff 7f 00 00 	cmp    DWORD PTR [rbp-0x38],0x7fff
  6da259:	0f 9f c0             	setg   al
  6da25c:	84 c0                	test   al,al
  6da25e:	75 e7                	jne    6da247 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xff3d>
  6da260:	eb 0b                	jmp    6da26d <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xff63>
  6da262:	81 45 c4 00 80 00 00 	add    DWORD PTR [rbp-0x3c],0x8000
  6da269:	83 6d cc 01          	sub    DWORD PTR [rbp-0x34],0x1
  6da26d:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6da270:	c1 e8 1f             	shr    eax,0x1f
  6da273:	84 c0                	test   al,al
  6da275:	75 eb                	jne    6da262 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xff58>
  6da277:	eb 0b                	jmp    6da284 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xff7a>
  6da279:	81 6d c4 00 80 00 00 	sub    DWORD PTR [rbp-0x3c],0x8000
  6da280:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  6da284:	81 7d c4 ff 7f 00 00 	cmp    DWORD PTR [rbp-0x3c],0x7fff
  6da28b:	0f 9f c0             	setg   al
  6da28e:	84 c0                	test   al,al
  6da290:	75 e7                	jne    6da279 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xff6f>
  6da292:	eb 52                	jmp    6da2e6 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xffdc>
  6da294:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6da298:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6da29c:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6da29f:	48 98                	cdqe
  6da2a1:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6da2a8:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6da2ac:	8b 80 30 01 00 00    	mov    eax,DWORD PTR [rax+0x130]
  6da2b2:	83 f8 ff             	cmp    eax,0xffffffff
  6da2b5:	75 0a                	jne    6da2c1 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xffb7>
  6da2b7:	b8 ff 00 00 00       	mov    eax,0xff
  6da2bc:	e9 ba 01 00 00       	jmp    6da47b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10171>
  6da2c1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6da2c5:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6da2c9:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6da2cc:	48 98                	cdqe
  6da2ce:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6da2d5:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6da2d9:	8b 80 30 01 00 00    	mov    eax,DWORD PTR [rax+0x130]
  6da2df:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6da2e2:	83 45 d0 10          	add    DWORD PTR [rbp-0x30],0x10
  6da2e6:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  6da2e9:	c1 e8 1f             	shr    eax,0x1f
  6da2ec:	84 c0                	test   al,al
  6da2ee:	75 a4                	jne    6da294 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xff8a>
  6da2f0:	eb 52                	jmp    6da344 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1003a>
  6da2f2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6da2f6:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6da2fa:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6da2fd:	48 98                	cdqe
  6da2ff:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6da306:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6da30a:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  6da310:	83 f8 ff             	cmp    eax,0xffffffff
  6da313:	75 0a                	jne    6da31f <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10015>
  6da315:	b8 ff 00 00 00       	mov    eax,0xff
  6da31a:	e9 5c 01 00 00       	jmp    6da47b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10171>
  6da31f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6da323:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6da327:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6da32a:	48 98                	cdqe
  6da32c:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6da333:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6da337:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  6da33d:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6da340:	83 6d d0 10          	sub    DWORD PTR [rbp-0x30],0x10
  6da344:	83 7d d0 0f          	cmp    DWORD PTR [rbp-0x30],0xf
  6da348:	0f 9f c0             	setg   al
  6da34b:	84 c0                	test   al,al
  6da34d:	75 a3                	jne    6da2f2 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xffe8>
  6da34f:	eb 52                	jmp    6da3a3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10099>
  6da351:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6da355:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6da359:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6da35c:	48 98                	cdqe
  6da35e:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6da365:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6da369:	8b 80 38 01 00 00    	mov    eax,DWORD PTR [rax+0x138]
  6da36f:	83 f8 ff             	cmp    eax,0xffffffff
  6da372:	75 0a                	jne    6da37e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10074>
  6da374:	b8 ff 00 00 00       	mov    eax,0xff
  6da379:	e9 fd 00 00 00       	jmp    6da47b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10171>
  6da37e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6da382:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6da386:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6da389:	48 98                	cdqe
  6da38b:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6da392:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6da396:	8b 80 38 01 00 00    	mov    eax,DWORD PTR [rax+0x138]
  6da39c:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6da39f:	83 45 cc 20          	add    DWORD PTR [rbp-0x34],0x20
  6da3a3:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6da3a6:	c1 e8 1f             	shr    eax,0x1f
  6da3a9:	84 c0                	test   al,al
  6da3ab:	75 a4                	jne    6da351 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10047>
  6da3ad:	eb 52                	jmp    6da401 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x100f7>
  6da3af:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6da3b3:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6da3b7:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6da3ba:	48 98                	cdqe
  6da3bc:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6da3c3:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6da3c7:	8b 80 28 01 00 00    	mov    eax,DWORD PTR [rax+0x128]
  6da3cd:	83 f8 ff             	cmp    eax,0xffffffff
  6da3d0:	75 0a                	jne    6da3dc <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x100d2>
  6da3d2:	b8 ff 00 00 00       	mov    eax,0xff
  6da3d7:	e9 9f 00 00 00       	jmp    6da47b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10171>
  6da3dc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6da3e0:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6da3e4:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6da3e7:	48 98                	cdqe
  6da3e9:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6da3f0:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6da3f4:	8b 80 28 01 00 00    	mov    eax,DWORD PTR [rax+0x128]
  6da3fa:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6da3fd:	83 6d cc 20          	sub    DWORD PTR [rbp-0x34],0x20
  6da401:	83 7d cc 1f          	cmp    DWORD PTR [rbp-0x34],0x1f
  6da405:	0f 9f c0             	setg   al
  6da408:	84 c0                	test   al,al
  6da40a:	75 a3                	jne    6da3af <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x100a5>
  6da40c:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6da40f:	89 c6                	mov    esi,eax
  6da411:	c1 fe 0a             	sar    esi,0xa
  6da414:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  6da417:	89 c1                	mov    ecx,eax
  6da419:	c1 f9 0a             	sar    ecx,0xa
  6da41c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6da420:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6da424:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6da427:	48 98                	cdqe
  6da429:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6da430:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  6da434:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6da437:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  6da43a:	41 b9 01 00 00 00    	mov    r9d,0x1
  6da440:	41 89 f0             	mov    r8d,esi
  6da443:	89 c6                	mov    esi,eax
  6da445:	48 89 df             	mov    rdi,rbx
  6da448:	e8 07 54 ff ff       	call   6cf854 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x554a>
  6da44d:	0f b6 c0             	movzx  eax,al
  6da450:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6da453:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  6da456:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  6da459:	75 1d                	jne    6da478 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1016e>
  6da45b:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6da45e:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  6da461:	75 15                	jne    6da478 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1016e>
  6da463:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6da466:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  6da469:	75 0d                	jne    6da478 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1016e>
  6da46b:	83 7d ec 04          	cmp    DWORD PTR [rbp-0x14],0x4
  6da46f:	75 07                	jne    6da478 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1016e>
  6da471:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  6da478:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6da47b:	48 83 c4 38          	add    rsp,0x38
  6da47f:	5b                   	pop    rbx
  6da480:	c9                   	leave
  6da481:	c3                   	ret
