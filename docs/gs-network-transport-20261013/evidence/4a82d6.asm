Disassembly of section .text:

00000000004a82d6:
  4a82d6:	55                   	push   rbp
  4a82d7:	48 89 e5             	mov    rbp,rsp
  4a82da:	41 54                	push   r12
  4a82dc:	53                   	push   rbx
  4a82dd:	48 83 ec 50          	sub    rsp,0x50
  4a82e1:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  4a82e5:	48 89 75 a0          	mov    QWORD PTR [rbp-0x60],rsi
  4a82e9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4a82ed:	48 8b 40 58          	mov    rax,QWORD PTR [rax+0x58]
  4a82f1:	48 83 f8 04          	cmp    rax,0x4
  4a82f5:	0f 94 c0             	sete   al
  4a82f8:	0f b6 c0             	movzx  eax,al
  4a82fb:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  4a82fe:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4a8302:	48 8b 40 58          	mov    rax,QWORD PTR [rax+0x58]
  4a8306:	48 83 f8 02          	cmp    rax,0x2
  4a830a:	0f 94 c0             	sete   al
  4a830d:	0f b6 c0             	movzx  eax,al
  4a8310:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  4a8313:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4a8317:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4a831b:	48 85 c0             	test   rax,rax
  4a831e:	74 14                	je     4a8334
  4a8320:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  4a8324:	74 07                	je     4a832d
  4a8326:	b8 05 00 00 00       	mov    eax,0x5
  4a832b:	eb 05                	jmp    4a8332
  4a832d:	b8 03 00 00 00       	mov    eax,0x3
  4a8332:	eb 08                	jmp    4a833c
  4a8334:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4a8338:	48 8b 40 58          	mov    rax,QWORD PTR [rax+0x58]
  4a833c:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  4a833f:	c7 45 c8 ff ff ff ff 	mov    DWORD PTR [rbp-0x38],0xffffffff
  4a8346:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  4a834d:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  4a8354:	00 
  4a8355:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  4a835c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4a8360:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  4a8363:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  4a8366:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  4a836d:	00 
  4a836e:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  4a8375:	00 
  4a8376:	48 83 7d a0 00       	cmp    QWORD PTR [rbp-0x60],0x0
  4a837b:	0f 84 76 01 00 00    	je     4a84f7
  4a8381:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  4a8385:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a8388:	48 83 c0 08          	add    rax,0x8
  4a838c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a838f:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  4a8393:	48 89 d7             	mov    rdi,rdx
  4a8396:	ff d0                	call   rax
  4a8398:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4a839c:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  4a839f:	83 f8 ff             	cmp    eax,0xffffffff
  4a83a2:	0f 84 4f 01 00 00    	je     4a84f7
  4a83a8:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  4a83ac:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a83af:	48 83 c0 20          	add    rax,0x20
  4a83b3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a83b6:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  4a83ba:	48 89 d7             	mov    rdi,rdx
  4a83bd:	ff d0                	call   rax
  4a83bf:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  4a83c2:	81 7d d8 00 00 04 00 	cmp    DWORD PTR [rbp-0x28],0x40000
  4a83c9:	0f 87 28 01 00 00    	ja     4a84f7
  4a83cf:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  4a83d3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a83d6:	48 83 c0 18          	add    rax,0x18
  4a83da:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a83dd:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  4a83e1:	48 89 d7             	mov    rdi,rdx
  4a83e4:	ff d0                	call   rax
  4a83e6:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  4a83ea:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  4a83ed:	48 98                	cdqe
  4a83ef:	48 f7 d8             	neg    rax
  4a83f2:	48 01 45 d0          	add    QWORD PTR [rbp-0x30],rax
  4a83f6:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  4a83f9:	01 45 d8             	add    DWORD PTR [rbp-0x28],eax
  4a83fc:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  4a8400:	74 59                	je     4a845b
  4a8402:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4a8406:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  4a840a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4a840e:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  4a8411:	89 10                	mov    DWORD PTR [rax],edx
  4a8413:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4a8417:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4a841b:	48 85 c0             	test   rax,rax
  4a841e:	0f 84 93 00 00 00    	je     4a84b7
  4a8424:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4a8428:	c6 40 04 00          	mov    BYTE PTR [rax+0x4],0x0
  4a842c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4a8430:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4a8434:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  4a8438:	48 8d 4a 18          	lea    rcx,[rdx+0x18]
  4a843c:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  4a8440:	48 83 c2 04          	add    rdx,0x4
  4a8444:	48 89 ce             	mov    rsi,rcx
  4a8447:	48 89 d7             	mov    rdi,rdx
  4a844a:	ff d0                	call   rax
  4a844c:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  4a844f:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  4a8453:	0f 85 9e 00 00 00    	jne    4a84f7
  4a8459:	eb 5c                	jmp    4a84b7
  4a845b:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  4a845f:	0f 84 91 00 00 00    	je     4a84f6
  4a8465:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4a8469:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4a846d:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  4a8470:	89 c2                	mov    edx,eax
  4a8472:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4a8476:	66 89 10             	mov    WORD PTR [rax],dx
  4a8479:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4a847d:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4a8481:	48 85 c0             	test   rax,rax
  4a8484:	74 31                	je     4a84b7
  4a8486:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4a848a:	c6 40 02 00          	mov    BYTE PTR [rax+0x2],0x0
  4a848e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4a8492:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4a8496:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  4a849a:	48 8d 4a 18          	lea    rcx,[rdx+0x18]
  4a849e:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4a84a2:	48 83 c2 02          	add    rdx,0x2
  4a84a6:	48 89 ce             	mov    rsi,rcx
  4a84a9:	48 89 d7             	mov    rdi,rdx
  4a84ac:	ff d0                	call   rax
  4a84ae:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  4a84b1:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  4a84b5:	75 40                	jne    4a84f7
  4a84b7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4a84bb:	48 8d 58 30          	lea    rbx,[rax+0x30]
  4a84bf:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  4a84c2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4a84c6:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  4a84c9:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4a84cd:	49 89 d8             	mov    r8,rbx
  4a84d0:	89 c6                	mov    esi,eax
  4a84d2:	bf 01 00 00 00       	mov    edi,0x1
  4a84d7:	e8 68 ed ff ff       	call   4a7244
  4a84dc:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  4a84df:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  4a84e3:	7f 08                	jg     4a84ed
  4a84e5:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  4a84e8:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  4a84eb:	eb 0a                	jmp    4a84f7
  4a84ed:	c7 45 c8 01 00 00 00 	mov    DWORD PTR [rbp-0x38],0x1
  4a84f4:	eb 01                	jmp    4a84f7
  4a84f6:	90                   	nop
  4a84f7:	48 83 7d a0 00       	cmp    QWORD PTR [rbp-0x60],0x0
  4a84fc:	74 1f                	je     4a851d
  4a84fe:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  4a8502:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a8505:	48 83 c0 10          	add    rax,0x10
  4a8509:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a850c:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  4a8510:	48 89 d7             	mov    rdi,rdx
  4a8513:	ff d0                	call   rax
  4a8515:	48 c7 45 a0 00 00 00 	mov    QWORD PTR [rbp-0x60],0x0
  4a851c:	00 
  4a851d:	83 7d c8 01          	cmp    DWORD PTR [rbp-0x38],0x1
  4a8521:	74 0a                	je     4a852d
  4a8523:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4a8527:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  4a852a:	89 50 18             	mov    DWORD PTR [rax+0x18],edx
  4a852d:	83 7d c8 01          	cmp    DWORD PTR [rbp-0x38],0x1
  4a8531:	74 42                	je     4a8575
  4a8533:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4a8537:	48 8b 40 50          	mov    rax,QWORD PTR [rax+0x50]
  4a853b:	49 89 c4             	mov    r12,rax
  4a853e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4a8542:	0f b7 40 42          	movzx  eax,WORD PTR [rax+0x42]
  4a8546:	0f b7 d8             	movzx  ebx,ax
  4a8549:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4a854d:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  4a8550:	89 c7                	mov    edi,eax
  4a8552:	e8 91 2d fa ff       	call   44b2e8
  4a8557:	4d 89 e0             	mov    r8,r12
  4a855a:	89 d9                	mov    ecx,ebx
  4a855c:	48 89 c2             	mov    rdx,rax
  4a855f:	48 8d 35 62 4c eb 00 	lea    rsi,[rip+0xeb4c62]        # 135d1c8
  4a8566:	bf 07 00 00 00       	mov    edi,0x7
  4a856b:	b8 00 00 00 00       	mov    eax,0x0
  4a8570:	e8 27 7d ab 00       	call   f6029c
  4a8575:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  4a8578:	48 83 c4 50          	add    rsp,0x50
  4a857c:	5b                   	pop    rbx
  4a857d:	41 5c                	pop    r12
  4a857f:	c9                   	leave
  4a8580:	c3                   	ret
