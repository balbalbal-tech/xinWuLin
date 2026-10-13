
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004874d6:
  4874d6:	55                   	push   rbp
  4874d7:	48 89 e5             	mov    rbp,rsp
  4874da:	53                   	push   rbx
  4874db:	48 83 ec 78          	sub    rsp,0x78
  4874df:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  4874e3:	48 89 75 a0          	mov    QWORD PTR [rbp-0x60],rsi
  4874e7:	89 55 9c             	mov    DWORD PTR [rbp-0x64],edx
  4874ea:	48 89 4d 90          	mov    QWORD PTR [rbp-0x70],rcx
  4874ee:	4c 89 45 88          	mov    QWORD PTR [rbp-0x78],r8
  4874f2:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  4874f6:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  4874f9:	88 45 bf             	mov    BYTE PTR [rbp-0x41],al
  4874fc:	80 7d bf 6f          	cmp    BYTE PTR [rbp-0x41],0x6f
  487500:	77 0a                	ja     48750c
  487502:	b8 00 00 00 00       	mov    eax,0x0
  487507:	e9 51 01 00 00       	jmp    48765d
  48750c:	83 7d 9c 00          	cmp    DWORD PTR [rbp-0x64],0x0
  487510:	74 07                	je     487519
  487512:	48 83 7d 88 05       	cmp    QWORD PTR [rbp-0x78],0x5
  487517:	77 0a                	ja     487523
  487519:	b8 01 00 00 00       	mov    eax,0x1
  48751e:	e9 3a 01 00 00       	jmp    48765d
  487523:	48 c7 45 c0 00 00 00 	mov    QWORD PTR [rbp-0x40],0x0
  48752a:	00 
  48752b:	c7 45 d0 00 00 00 00 	mov    DWORD PTR [rbp-0x30],0x0
  487532:	0f b6 45 bf          	movzx  eax,BYTE PTR [rbp-0x41]
  487536:	83 f8 71             	cmp    eax,0x71
  487539:	74 07                	je     487542
  48753b:	83 f8 72             	cmp    eax,0x72
  48753e:	74 34                	je     487574
  487540:	eb 47                	jmp    487589
  487542:	48 c7 45 c0 0c 5b 46 	mov    QWORD PTR [rbp-0x40],0x465b0c
  487549:	00 
  48754a:	c6 45 cf 26          	mov    BYTE PTR [rbp-0x31],0x26
  48754e:	48 8b 75 88          	mov    rsi,QWORD PTR [rbp-0x78]
  487552:	48 8b 4d 90          	mov    rcx,QWORD PTR [rbp-0x70]
  487556:	8b 55 9c             	mov    edx,DWORD PTR [rbp-0x64]
  487559:	48 8b 5d a0          	mov    rbx,QWORD PTR [rbp-0x60]
  48755d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  487561:	49 89 f0             	mov    r8,rsi
  487564:	48 89 de             	mov    rsi,rbx
  487567:	48 89 c7             	mov    rdi,rax
  48756a:	e8 f5 00 00 00       	call   487664
  48756f:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  487572:	eb 1f                	jmp    487593
  487574:	48 c7 45 c0 1c 89 47 	mov    QWORD PTR [rbp-0x40],0x47891c
  48757b:	00 
  48757c:	c6 45 cf 23          	mov    BYTE PTR [rbp-0x31],0x23
  487580:	c7 45 d0 01 00 00 00 	mov    DWORD PTR [rbp-0x30],0x1
  487587:	eb 0a                	jmp    487593
  487589:	b8 01 00 00 00       	mov    eax,0x1
  48758e:	e9 ca 00 00 00       	jmp    48765d
  487593:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  487598:	0f 84 ba 00 00 00    	je     487658
  48759e:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  4875a2:	0f 84 b0 00 00 00    	je     487658
  4875a8:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  4875ab:	48 63 d0             	movsxd rdx,eax
  4875ae:	48 8b 05 cb 43 ad 01 	mov    rax,QWORD PTR [rip+0x1ad43cb]        # 1f5b980
  4875b5:	b9 00 00 00 00       	mov    ecx,0x0
  4875ba:	be 03 00 00 00       	mov    esi,0x3
  4875bf:	48 89 c7             	mov    rdi,rax
  4875c2:	e8 8f df 1e 00       	call   675556
  4875c7:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  4875ca:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4875ce:	48 83 c0 08          	add    rax,0x8
  4875d2:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4875d6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4875da:	48 83 c0 0f          	add    rax,0xf
  4875de:	48 83 c0 0f          	add    rax,0xf
  4875e2:	48 c1 e8 04          	shr    rax,0x4
  4875e6:	48 c1 e0 04          	shl    rax,0x4
  4875ea:	48 29 c4             	sub    rsp,rax
  4875ed:	48 89 e0             	mov    rax,rsp
  4875f0:	48 83 c0 0f          	add    rax,0xf
  4875f4:	48 c1 e8 04          	shr    rax,0x4
  4875f8:	48 c1 e0 04          	shl    rax,0x4
  4875fc:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  487600:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  487604:	48 8b 4d 90          	mov    rcx,QWORD PTR [rbp-0x70]
  487608:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  48760c:	48 89 ce             	mov    rsi,rcx
  48760f:	48 89 c7             	mov    rdi,rax
  487612:	e8 b1 49 fc ff       	call   44bfc8
  487617:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  48761b:	0f b6 55 cf          	movzx  edx,BYTE PTR [rbp-0x31]
  48761f:	88 10                	mov    BYTE PTR [rax],dl
  487621:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  487625:	48 03 45 88          	add    rax,QWORD PTR [rbp-0x78]
  487629:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  48762d:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  487630:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  487634:	89 10                	mov    DWORD PTR [rax],edx
  487636:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  48763a:	89 c2                	mov    edx,eax
  48763c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  487640:	89 50 04             	mov    DWORD PTR [rax+0x4],edx
  487643:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  487647:	89 c1                	mov    ecx,eax
  487649:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  48764d:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  487651:	89 ce                	mov    esi,ecx
  487653:	48 89 d7             	mov    rdi,rdx
  487656:	ff d0                	call   rax
  487658:	b8 01 00 00 00       	mov    eax,0x1
  48765d:	48 8b 5d f8          	mov    rbx,QWORD PTR [rbp-0x8]
  487661:	c9                   	leave
  487662:	c3                   	ret
