  9061b6:	55                   	push   rbp
  9061b7:	48 89 e5             	mov    rbp,rsp
  9061ba:	48 83 ec 60          	sub    rsp,0x60
  9061be:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  9061c2:	89 75 a4             	mov    DWORD PTR [rbp-0x5c],esi
  9061c5:	48 8b 05 fc 82 58 01 	mov    rax,QWORD PTR [rip+0x15882fc]        # 1e8e4c8
  9061cc:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  9061d3:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  9061d6:	89 d6                	mov    esi,edx
  9061d8:	48 89 c7             	mov    rdi,rax
  9061db:	e8 4e 52 bb ff       	call   4bb42e
  9061e0:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  9061e4:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  9061e8:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  9061ef:	0f bf d0             	movsx  edx,ax
  9061f2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  9061f6:	89 d6                	mov    esi,edx
  9061f8:	48 89 c7             	mov    rdi,rax
  9061fb:	e8 e8 fe ff ff       	call   9060e8
  906200:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  906203:	83 7d b8 ff          	cmp    DWORD PTR [rbp-0x48],0xffffffff
  906207:	0f 84 60 06 00 00    	je     90686d
  90620d:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  906211:	ba 01 00 00 00       	mov    edx,0x1
  906216:	be 00 00 20 00       	mov    esi,0x200000
  90621b:	48 89 c7             	mov    rdi,rax
  90621e:	e8 75 31 ca ff       	call   5a9398
  906223:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  906227:	48 89 c7             	mov    rdi,rax
  90622a:	e8 9f e6 bc ff       	call   4d48ce
  90622f:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  906232:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  906236:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  906239:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  90623c:	48 8b 05 25 7d 58 01 	mov    rax,QWORD PTR [rip+0x1587d25]        # 1e8df68
  906243:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  906246:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  906249:	48 98                	cdqe
  90624b:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  906252:	48 01 c2             	add    rdx,rax
  906255:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  906258:	89 c6                	mov    esi,eax
  90625a:	48 89 d7             	mov    rdi,rdx
  90625d:	e8 82 16 cd ff       	call   5d78e4
  906262:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  906265:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  906268:	8d 50 01             	lea    edx,[rax+0x1]
  90626b:	48 8b 05 f6 7c 58 01 	mov    rax,QWORD PTR [rip+0x1587cf6]        # 1e8df68
  906272:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  906275:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  906278:	48 98                	cdqe
  90627a:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  906281:	48 01 c1             	add    rcx,rax
  906284:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  906287:	89 c6                	mov    esi,eax
  906289:	48 89 cf             	mov    rdi,rcx
  90628c:	e8 3f 17 cd ff       	call   5d79d0
  906291:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  906294:	48 63 d0             	movsxd rdx,eax
  906297:	48 89 d0             	mov    rax,rdx
  90629a:	48 01 c0             	add    rax,rax
  90629d:	48 01 d0             	add    rax,rdx
  9062a0:	48 c1 e0 04          	shl    rax,0x4
  9062a4:	48 03 45 a8          	add    rax,QWORD PTR [rbp-0x58]
  9062a8:	48 83 c0 08          	add    rax,0x8
  9062ac:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  9062b0:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  9062b4:	48 05 c0 01 00 00    	add    rax,0x1c0
  9062ba:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  9062be:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  9062c2:	0f b6 80 d5 00 00 00 	movzx  eax,BYTE PTR [rax+0xd5]
  9062c9:	89 c2                	mov    edx,eax
  9062cb:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  9062cf:	0f b7 40 0a          	movzx  eax,WORD PTR [rax+0xa]
  9062d3:	8d 04 02             	lea    eax,[rdx+rax*1]
  9062d6:	89 c2                	mov    edx,eax
  9062d8:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  9062dc:	88 90 d5 00 00 00    	mov    BYTE PTR [rax+0xd5],dl
  9062e2:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  9062e6:	0f b6 80 d5 00 00 00 	movzx  eax,BYTE PTR [rax+0xd5]
  9062ed:	0f be d0             	movsx  edx,al
  9062f0:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  9062f4:	b9 00 00 00 00       	mov    ecx,0x0
  9062f9:	be 99 00 00 00       	mov    esi,0x99
  9062fe:	48 89 c7             	mov    rdi,rax
  906301:	e8 da 48 d0 ff       	call   60abe0
  906306:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  90630a:	0f b6 80 d5 00 00 00 	movzx  eax,BYTE PTR [rax+0xd5]
  906311:	0f be d0             	movsx  edx,al
  906314:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  906318:	b9 00 00 00 00       	mov    ecx,0x0
  90631d:	be 9a 00 00 00       	mov    esi,0x9a
  906322:	48 89 c7             	mov    rdi,rax
  906325:	e8 b6 48 d0 ff       	call   60abe0
  90632a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  90632e:	be 01 00 00 00       	mov    esi,0x1
  906333:	48 89 c7             	mov    rdi,rax
  906336:	e8 ff e4 bc ff       	call   4d483a
  90633b:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  90633f:	0f b7 52 02          	movzx  edx,WORD PTR [rdx+0x2]
  906343:	0f b7 d2             	movzx  edx,dx
  906346:	83 c2 64             	add    edx,0x64
  906349:	89 c1                	mov    ecx,eax
  90634b:	0f af ca             	imul   ecx,edx
  90634e:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  906353:	89 c8                	mov    eax,ecx
  906355:	f7 ea                	imul   edx
  906357:	c1 fa 05             	sar    edx,0x5
  90635a:	89 c8                	mov    eax,ecx
  90635c:	c1 f8 1f             	sar    eax,0x1f
  90635f:	89 d1                	mov    ecx,edx
  906361:	29 c1                	sub    ecx,eax
  906363:	89 c8                	mov    eax,ecx
  906365:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  906368:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  90636c:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  90636f:	89 90 08 18 00 00    	mov    DWORD PTR [rax+0x1808],edx
  906375:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  906378:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  90637c:	b9 00 00 00 00       	mov    ecx,0x0
  906381:	be 01 00 00 00       	mov    esi,0x1
  906386:	48 89 c7             	mov    rdi,rax
  906389:	e8 52 48 d0 ff       	call   60abe0
  90638e:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  906391:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  906395:	b9 00 00 00 00       	mov    ecx,0x0
  90639a:	be 02 00 00 00       	mov    esi,0x2
  90639f:	48 89 c7             	mov    rdi,rax
  9063a2:	e8 39 48 d0 ff       	call   60abe0
  9063a7:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  9063ab:	be 1b 00 00 00       	mov    esi,0x1b
  9063b0:	48 89 c7             	mov    rdi,rax
  9063b3:	e8 82 e4 bc ff       	call   4d483a
  9063b8:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  9063bc:	0f b7 52 10          	movzx  edx,WORD PTR [rdx+0x10]
  9063c0:	0f b7 d2             	movzx  edx,dx
  9063c3:	83 c2 64             	add    edx,0x64
  9063c6:	89 c1                	mov    ecx,eax
  9063c8:	0f af ca             	imul   ecx,edx
  9063cb:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  9063d0:	89 c8                	mov    eax,ecx
  9063d2:	f7 ea                	imul   edx
  9063d4:	c1 fa 05             	sar    edx,0x5
  9063d7:	89 c8                	mov    eax,ecx
  9063d9:	c1 f8 1f             	sar    eax,0x1f
  9063dc:	89 d1                	mov    ecx,edx
  9063de:	29 c1                	sub    ecx,eax
  9063e0:	89 c8                	mov    eax,ecx
  9063e2:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  9063e5:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  9063e8:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  9063ec:	b9 00 00 00 00       	mov    ecx,0x0
  9063f1:	be 1b 00 00 00       	mov    esi,0x1b
  9063f6:	48 89 c7             	mov    rdi,rax
  9063f9:	e8 e2 47 d0 ff       	call   60abe0
  9063fe:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  906401:	89 c2                	mov    edx,eax
  906403:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  906407:	66 89 90 20 18 00 00 	mov    WORD PTR [rax+0x1820],dx
  90640e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  906412:	be 1a 00 00 00       	mov    esi,0x1a
  906417:	48 89 c7             	mov    rdi,rax
  90641a:	e8 1b e4 bc ff       	call   4d483a
  90641f:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  906423:	0f b7 52 12          	movzx  edx,WORD PTR [rdx+0x12]
  906427:	0f b7 d2             	movzx  edx,dx
  90642a:	83 c2 64             	add    edx,0x64
  90642d:	89 c1                	mov    ecx,eax
  90642f:	0f af ca             	imul   ecx,edx
  906432:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  906437:	89 c8                	mov    eax,ecx
  906439:	f7 ea                	imul   edx
  90643b:	c1 fa 05             	sar    edx,0x5
  90643e:	89 c8                	mov    eax,ecx
  906440:	c1 f8 1f             	sar    eax,0x1f
  906443:	89 d1                	mov    ecx,edx
  906445:	29 c1                	sub    ecx,eax
  906447:	89 c8                	mov    eax,ecx
  906449:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  90644c:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  90644f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  906453:	b9 00 00 00 00       	mov    ecx,0x0
  906458:	be 1a 00 00 00       	mov    esi,0x1a
  90645d:	48 89 c7             	mov    rdi,rax
  906460:	e8 7b 47 d0 ff       	call   60abe0
  906465:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  906469:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  90646c:	89 90 1c 18 00 00    	mov    DWORD PTR [rax+0x181c],edx
  906472:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  906476:	be 1f 00 00 00       	mov    esi,0x1f
  90647b:	48 89 c7             	mov    rdi,rax
  90647e:	e8 b7 e3 bc ff       	call   4d483a
  906483:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  906487:	0f b7 52 0c          	movzx  edx,WORD PTR [rdx+0xc]
  90648b:	0f b7 d2             	movzx  edx,dx
  90648e:	83 c2 64             	add    edx,0x64
  906491:	89 c1                	mov    ecx,eax
  906493:	0f af ca             	imul   ecx,edx
  906496:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  90649b:	89 c8                	mov    eax,ecx
  90649d:	f7 ea                	imul   edx
  90649f:	c1 fa 05             	sar    edx,0x5
  9064a2:	89 c8                	mov    eax,ecx
  9064a4:	c1 f8 1f             	sar    eax,0x1f
  9064a7:	89 d1                	mov    ecx,edx
  9064a9:	29 c1                	sub    ecx,eax
  9064ab:	89 c8                	mov    eax,ecx
  9064ad:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  9064b0:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  9064b4:	be 1e 00 00 00       	mov    esi,0x1e
  9064b9:	48 89 c7             	mov    rdi,rax
  9064bc:	e8 79 e3 bc ff       	call   4d483a
  9064c1:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  9064c5:	0f b7 52 0c          	movzx  edx,WORD PTR [rdx+0xc]
  9064c9:	0f b7 d2             	movzx  edx,dx
  9064cc:	83 c2 64             	add    edx,0x64
  9064cf:	89 c1                	mov    ecx,eax
  9064d1:	0f af ca             	imul   ecx,edx
  9064d4:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  9064d9:	89 c8                	mov    eax,ecx
  9064db:	f7 ea                	imul   edx
  9064dd:	c1 fa 05             	sar    edx,0x5
  9064e0:	89 c8                	mov    eax,ecx
  9064e2:	c1 f8 1f             	sar    eax,0x1f
  9064e5:	89 d1                	mov    ecx,edx
  9064e7:	29 c1                	sub    ecx,eax
  9064e9:	89 c8                	mov    eax,ecx
  9064eb:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  9064ee:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  9064f1:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  9064f5:	b9 00 00 00 00       	mov    ecx,0x0
  9064fa:	be 1e 00 00 00       	mov    esi,0x1e
  9064ff:	48 89 c7             	mov    rdi,rax
  906502:	e8 d9 46 d0 ff       	call   60abe0
  906507:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  90650a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  90650e:	b9 00 00 00 00       	mov    ecx,0x0
  906513:	be 1f 00 00 00       	mov    esi,0x1f
  906518:	48 89 c7             	mov    rdi,rax
  90651b:	e8 c0 46 d0 ff       	call   60abe0
  906520:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  906524:	be 1f 00 00 00       	mov    esi,0x1f
  906529:	48 89 c7             	mov    rdi,rax
  90652c:	e8 09 e3 bc ff       	call   4d483a
  906531:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  906535:	89 82 14 18 00 00    	mov    DWORD PTR [rdx+0x1814],eax
  90653b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  90653f:	be 1e 00 00 00       	mov    esi,0x1e
  906544:	48 89 c7             	mov    rdi,rax
  906547:	e8 ee e2 bc ff       	call   4d483a
  90654c:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  906550:	89 82 10 18 00 00    	mov    DWORD PTR [rdx+0x1810],eax
  906556:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  90655a:	be 21 00 00 00       	mov    esi,0x21
  90655f:	48 89 c7             	mov    rdi,rax
  906562:	e8 d3 e2 bc ff       	call   4d483a
  906567:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  90656b:	0f b7 52 0e          	movzx  edx,WORD PTR [rdx+0xe]
  90656f:	0f b7 d2             	movzx  edx,dx
  906572:	83 c2 64             	add    edx,0x64
  906575:	89 c1                	mov    ecx,eax
  906577:	0f af ca             	imul   ecx,edx
  90657a:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  90657f:	89 c8                	mov    eax,ecx
  906581:	f7 ea                	imul   edx
  906583:	c1 fa 05             	sar    edx,0x5
  906586:	89 c8                	mov    eax,ecx
  906588:	c1 f8 1f             	sar    eax,0x1f
  90658b:	89 d1                	mov    ecx,edx
  90658d:	29 c1                	sub    ecx,eax
  90658f:	89 c8                	mov    eax,ecx
  906591:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  906594:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  906598:	be 20 00 00 00       	mov    esi,0x20
  90659d:	48 89 c7             	mov    rdi,rax
  9065a0:	e8 95 e2 bc ff       	call   4d483a
  9065a5:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  9065a9:	0f b7 52 0e          	movzx  edx,WORD PTR [rdx+0xe]
  9065ad:	0f b7 d2             	movzx  edx,dx
  9065b0:	83 c2 64             	add    edx,0x64
  9065b3:	89 c1                	mov    ecx,eax
  9065b5:	0f af ca             	imul   ecx,edx
  9065b8:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  9065bd:	89 c8                	mov    eax,ecx
  9065bf:	f7 ea                	imul   edx
  9065c1:	c1 fa 05             	sar    edx,0x5
  9065c4:	89 c8                	mov    eax,ecx
  9065c6:	c1 f8 1f             	sar    eax,0x1f
  9065c9:	89 d1                	mov    ecx,edx
  9065cb:	29 c1                	sub    ecx,eax
  9065cd:	89 c8                	mov    eax,ecx
  9065cf:	89 45 f0             	mov    DWORD PTR [rbp-0x10],eax
  9065d2:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  9065d5:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  9065d9:	b9 00 00 00 00       	mov    ecx,0x0
  9065de:	be 20 00 00 00       	mov    esi,0x20
  9065e3:	48 89 c7             	mov    rdi,rax
  9065e6:	e8 f5 45 d0 ff       	call   60abe0
  9065eb:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  9065ee:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  9065f2:	b9 00 00 00 00       	mov    ecx,0x0
  9065f7:	be 21 00 00 00       	mov    esi,0x21
  9065fc:	48 89 c7             	mov    rdi,rax
  9065ff:	e8 dc 45 d0 ff       	call   60abe0
  906604:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  906608:	be 21 00 00 00       	mov    esi,0x21
  90660d:	48 89 c7             	mov    rdi,rax
  906610:	e8 25 e2 bc ff       	call   4d483a
  906615:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  906619:	89 82 0c 18 00 00    	mov    DWORD PTR [rdx+0x180c],eax
  90661f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  906623:	be 20 00 00 00       	mov    esi,0x20
  906628:	48 89 c7             	mov    rdi,rax
  90662b:	e8 0a e2 bc ff       	call   4d483a
  906630:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  906634:	89 82 24 18 00 00    	mov    DWORD PTR [rdx+0x1824],eax
  90663a:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  90663e:	48 05 40 12 00 00    	add    rax,0x1240
  906644:	48 89 c7             	mov    rdi,rax
  906647:	e8 ca ac ef ff       	call   801316
  90664c:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  906650:	0f b7 52 04          	movzx  edx,WORD PTR [rdx+0x4]
  906654:	0f b7 d2             	movzx  edx,dx
  906657:	83 c2 64             	add    edx,0x64
  90665a:	89 c1                	mov    ecx,eax
  90665c:	0f af ca             	imul   ecx,edx
  90665f:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  906664:	89 c8                	mov    eax,ecx
  906666:	f7 ea                	imul   edx
  906668:	c1 fa 05             	sar    edx,0x5
  90666b:	89 c8                	mov    eax,ecx
  90666d:	c1 f8 1f             	sar    eax,0x1f
  906670:	89 d1                	mov    ecx,edx
  906672:	29 c1                	sub    ecx,eax
  906674:	89 c8                	mov    eax,ecx
  906676:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  906679:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  90667d:	48 8d 90 40 12 00 00 	lea    rdx,[rax+0x1240]
  906684:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  906687:	89 c6                	mov    esi,eax
  906689:	48 89 d7             	mov    rdi,rdx
  90668c:	e8 ab b0 cd ff       	call   5e173c
  906691:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  906695:	0f b7 40 14          	movzx  eax,WORD PTR [rax+0x14]
  906699:	66 85 c0             	test   ax,ax
  90669c:	74 15                	je     9066b3
  90669e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  9066a2:	0f b7 40 14          	movzx  eax,WORD PTR [rax+0x14]
  9066a6:	0f b7 d0             	movzx  edx,ax
  9066a9:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  9066ad:	89 90 20 12 00 00    	mov    DWORD PTR [rax+0x1220],edx
  9066b3:	48 8b 05 0e 7e 58 01 	mov    rax,QWORD PTR [rip+0x1587e0e]        # 1e8e4c8
  9066ba:	48 8d 80 e8 08 13 00 	lea    rax,[rax+0x1308e8]
  9066c1:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  9066c5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  9066c9:	0f b7 40 06          	movzx  eax,WORD PTR [rax+0x6]
  9066cd:	0f b7 c0             	movzx  eax,ax
  9066d0:	83 f8 07             	cmp    eax,0x7
  9066d3:	0f 87 70 01 00 00    	ja     906849
  9066d9:	89 c0                	mov    eax,eax
  9066db:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  9066e2:	00
  9066e3:	48 8d 05 c6 68 b3 00 	lea    rax,[rip+0xb368c6]        # 143cfb0
  9066ea:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  9066ed:	48 63 d0             	movsxd rdx,eax
  9066f0:	48 8d 05 b9 68 b3 00 	lea    rax,[rip+0xb368b9]        # 143cfb0
  9066f7:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  9066fb:	ff e0                	jmp    rax
  9066fd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  906701:	be 01 00 00 00       	mov    esi,0x1
  906706:	48 89 c7             	mov    rdi,rax
  906709:	e8 e0 c7 be ff       	call   4f2eee
  90670e:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  906712:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  906719:	ba 00 00 00 00       	mov    edx,0x0
  90671e:	48 89 c6             	mov    rsi,rax
  906721:	48 89 cf             	mov    rdi,rcx
  906724:	e8 93 4a c8 ff       	call   58b1bc
  906729:	e9 1b 01 00 00       	jmp    906849
  90672e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  906732:	be 05 00 00 00       	mov    esi,0x5
  906737:	48 89 c7             	mov    rdi,rax
  90673a:	e8 af c7 be ff       	call   4f2eee
  90673f:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  906743:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  90674a:	ba 00 00 00 00       	mov    edx,0x0
  90674f:	48 89 c6             	mov    rsi,rax
  906752:	48 89 cf             	mov    rdi,rcx
  906755:	e8 62 4a c8 ff       	call   58b1bc
  90675a:	e9 ea 00 00 00       	jmp    906849
  90675f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  906763:	be 06 00 00 00       	mov    esi,0x6
  906768:	48 89 c7             	mov    rdi,rax
  90676b:	e8 7e c7 be ff       	call   4f2eee
  906770:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  906774:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  90677b:	ba 00 00 00 00       	mov    edx,0x0
  906780:	48 89 c6             	mov    rsi,rax
  906783:	48 89 cf             	mov    rdi,rcx
  906786:	e8 31 4a c8 ff       	call   58b1bc
  90678b:	e9 b9 00 00 00       	jmp    906849
  906790:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  906794:	be 04 00 00 00       	mov    esi,0x4
  906799:	48 89 c7             	mov    rdi,rax
  90679c:	e8 4d c7 be ff       	call   4f2eee
  9067a1:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  9067a5:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  9067ac:	ba 00 00 00 00       	mov    edx,0x0
  9067b1:	48 89 c6             	mov    rsi,rax
  9067b4:	48 89 cf             	mov    rdi,rcx
  9067b7:	e8 00 4a c8 ff       	call   58b1bc
  9067bc:	e9 88 00 00 00       	jmp    906849
  9067c1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  9067c5:	be 03 00 00 00       	mov    esi,0x3
  9067ca:	48 89 c7             	mov    rdi,rax
  9067cd:	e8 1c c7 be ff       	call   4f2eee
  9067d2:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  9067d6:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  9067dd:	ba 00 00 00 00       	mov    edx,0x0
  9067e2:	48 89 c6             	mov    rsi,rax
  9067e5:	48 89 cf             	mov    rdi,rcx
  9067e8:	e8 cf 49 c8 ff       	call   58b1bc
  9067ed:	eb 5a                	jmp    906849
  9067ef:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  9067f3:	be 07 00 00 00       	mov    esi,0x7
  9067f8:	48 89 c7             	mov    rdi,rax
  9067fb:	e8 ee c6 be ff       	call   4f2eee
  906800:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  906804:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  90680b:	ba 00 00 00 00       	mov    edx,0x0
  906810:	48 89 c6             	mov    rsi,rax
  906813:	48 89 cf             	mov    rdi,rcx
  906816:	e8 a1 49 c8 ff       	call   58b1bc
  90681b:	eb 2c                	jmp    906849
  90681d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  906821:	be 0a 00 00 00       	mov    esi,0xa
  906826:	48 89 c7             	mov    rdi,rax
  906829:	e8 c0 c6 be ff       	call   4f2eee
  90682e:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  906832:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  906839:	ba 00 00 00 00       	mov    edx,0x0
  90683e:	48 89 c6             	mov    rsi,rax
  906841:	48 89 cf             	mov    rdi,rcx
  906844:	e8 73 49 c8 ff       	call   58b1bc
  906849:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  90684d:	0f b7 40 08          	movzx  eax,WORD PTR [rax+0x8]
  906851:	66 85 c0             	test   ax,ax
  906854:	74 18                	je     90686e
  906856:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  90685a:	0f b7 40 08          	movzx  eax,WORD PTR [rax+0x8]
  90685e:	0f b7 d0             	movzx  edx,ax
  906861:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  906865:	89 90 18 0f 00 00    	mov    DWORD PTR [rax+0xf18],edx
  90686b:	eb 01                	jmp    90686e
  90686d:	90                   	nop
  90686e:	c9                   	leave
  90686f:	c3                   	ret
