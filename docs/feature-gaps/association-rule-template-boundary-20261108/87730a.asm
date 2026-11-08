  87730a:	55                   	push   rbp
  87730b:	48 89 e5             	mov    rbp,rsp
  87730e:	41 54                	push   r12
  877310:	53                   	push   rbx
  877311:	48 83 ec 30          	sub    rsp,0x30
  877315:	49 89 fc             	mov    r12,rdi
  877318:	48 89 75 c8          	mov    QWORD PTR [rbp-0x38],rsi
  87731c:	89 55 c4             	mov    DWORD PTR [rbp-0x3c],edx
  87731f:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  877323:	48 89 c7             	mov    rdi,rax
  877326:	e8 33 62 00 00       	call   87d55e
  87732b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  87732f:	48 8d 55 c4          	lea    rdx,[rbp-0x3c]
  877333:	48 89 d6             	mov    rsi,rdx
  877336:	48 89 c7             	mov    rdi,rax
  877339:	e8 36 62 00 00       	call   87d574
  87733e:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  877342:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  877346:	48 89 c7             	mov    rdi,rax
  877349:	e8 4c 62 00 00       	call   87d59a
  87734e:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  877352:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  877356:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  87735a:	48 89 d6             	mov    rsi,rdx
  87735d:	48 89 c7             	mov    rdi,rax
  877360:	e8 4f 62 00 00       	call   87d5b4
  877365:	84 c0                	test   al,al
  877367:	0f 84 98 00 00 00    	je     877405
  87736d:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  877371:	48 89 c7             	mov    rdi,rax
  877374:	e8 5d 62 00 00       	call   87d5d6
  877379:	48 89 c2             	mov    rdx,rax
  87737c:	4c 89 e0             	mov    rax,r12
  87737f:	48 8d 5a 04          	lea    rbx,[rdx+0x4]
  877383:	41 b8 80 03 00 00    	mov    r8d,0x380
  877389:	48 89 c2             	mov    rdx,rax
  87738c:	83 e2 04             	and    edx,0x4
  87738f:	48 85 d2             	test   rdx,rdx
  877392:	74 10                	je     8773a4
  877394:	8b 13                	mov    edx,DWORD PTR [rbx]
  877396:	89 10                	mov    DWORD PTR [rax],edx
  877398:	48 83 c0 04          	add    rax,0x4
  87739c:	48 83 c3 04          	add    rbx,0x4
  8773a0:	41 83 e8 04          	sub    r8d,0x4
  8773a4:	44 89 c2             	mov    edx,r8d
  8773a7:	c1 ea 03             	shr    edx,0x3
  8773aa:	89 d2                	mov    edx,edx
  8773ac:	48 89 c7             	mov    rdi,rax
  8773af:	48 89 de             	mov    rsi,rbx
  8773b2:	48 89 d1             	mov    rcx,rdx
  8773b5:	f3 48 a5             	rep movs QWORD PTR es:[rdi],QWORD PTR ds:[rsi]
  8773b8:	48 89 f3             	mov    rbx,rsi
  8773bb:	48 89 f8             	mov    rax,rdi
  8773be:	ba 00 00 00 00       	mov    edx,0x0
  8773c3:	44 89 c1             	mov    ecx,r8d
  8773c6:	83 e1 04             	and    ecx,0x4
  8773c9:	85 c9                	test   ecx,ecx
  8773cb:	74 08                	je     8773d5
  8773cd:	8b 0b                	mov    ecx,DWORD PTR [rbx]
  8773cf:	89 08                	mov    DWORD PTR [rax],ecx
  8773d1:	48 83 c2 04          	add    rdx,0x4
  8773d5:	44 89 c1             	mov    ecx,r8d
  8773d8:	83 e1 02             	and    ecx,0x2
  8773db:	85 c9                	test   ecx,ecx
  8773dd:	74 0c                	je     8773eb
  8773df:	0f b7 0c 13          	movzx  ecx,WORD PTR [rbx+rdx*1]
  8773e3:	66 89 0c 10          	mov    WORD PTR [rax+rdx*1],cx
  8773e7:	48 83 c2 02          	add    rdx,0x2
  8773eb:	44 89 c1             	mov    ecx,r8d
  8773ee:	83 e1 01             	and    ecx,0x1
  8773f1:	85 c9                	test   ecx,ecx
  8773f3:	0f 84 90 00 00 00    	je     877489
  8773f9:	0f b6 0c 13          	movzx  ecx,BYTE PTR [rbx+rdx*1]
  8773fd:	88 0c 10             	mov    BYTE PTR [rax+rdx*1],cl
  877400:	e9 84 00 00 00       	jmp    877489
  877405:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  877409:	4c 89 e0             	mov    rax,r12
  87740c:	48 8d 5a 30          	lea    rbx,[rdx+0x30]
  877410:	41 b8 80 03 00 00    	mov    r8d,0x380
  877416:	48 89 c2             	mov    rdx,rax
  877419:	83 e2 04             	and    edx,0x4
  87741c:	48 85 d2             	test   rdx,rdx
  87741f:	74 10                	je     877431
  877421:	8b 13                	mov    edx,DWORD PTR [rbx]
  877423:	89 10                	mov    DWORD PTR [rax],edx
  877425:	48 83 c0 04          	add    rax,0x4
  877429:	48 83 c3 04          	add    rbx,0x4
  87742d:	41 83 e8 04          	sub    r8d,0x4
  877431:	44 89 c2             	mov    edx,r8d
  877434:	c1 ea 03             	shr    edx,0x3
  877437:	89 d2                	mov    edx,edx
  877439:	48 89 c7             	mov    rdi,rax
  87743c:	48 89 de             	mov    rsi,rbx
  87743f:	48 89 d1             	mov    rcx,rdx
  877442:	f3 48 a5             	rep movs QWORD PTR es:[rdi],QWORD PTR ds:[rsi]
  877445:	48 89 f3             	mov    rbx,rsi
  877448:	48 89 f8             	mov    rax,rdi
  87744b:	ba 00 00 00 00       	mov    edx,0x0
  877450:	44 89 c1             	mov    ecx,r8d
  877453:	83 e1 04             	and    ecx,0x4
  877456:	85 c9                	test   ecx,ecx
  877458:	74 08                	je     877462
  87745a:	8b 0b                	mov    ecx,DWORD PTR [rbx]
  87745c:	89 08                	mov    DWORD PTR [rax],ecx
  87745e:	48 83 c2 04          	add    rdx,0x4
  877462:	44 89 c1             	mov    ecx,r8d
  877465:	83 e1 02             	and    ecx,0x2
  877468:	85 c9                	test   ecx,ecx
  87746a:	74 0c                	je     877478
  87746c:	0f b7 0c 13          	movzx  ecx,WORD PTR [rbx+rdx*1]
  877470:	66 89 0c 10          	mov    WORD PTR [rax+rdx*1],cx
  877474:	48 83 c2 02          	add    rdx,0x2
  877478:	44 89 c1             	mov    ecx,r8d
  87747b:	83 e1 01             	and    ecx,0x1
  87747e:	85 c9                	test   ecx,ecx
  877480:	74 07                	je     877489
  877482:	0f b6 0c 13          	movzx  ecx,BYTE PTR [rbx+rdx*1]
  877486:	88 0c 10             	mov    BYTE PTR [rax+rdx*1],cl
  877489:	4c 89 e0             	mov    rax,r12
  87748c:	48 83 c4 30          	add    rsp,0x30
  877490:	5b                   	pop    rbx
  877491:	41 5c                	pop    r12
  877493:	c9                   	leave
  877494:	c3                   	ret
