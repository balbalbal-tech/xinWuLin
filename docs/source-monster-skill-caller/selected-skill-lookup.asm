
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006c0140:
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
  6c016a:	0f 84 0f 03 00 00    	je     6c047f


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006c047f:
  6c047f:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c0482:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c0486:	89 d6                	mov    esi,edx
  6c0488:	48 89 c7             	mov    rdi,rax
  6c048b:	e8 e6 6f f1 ff       	call   5d7476
  6c0490:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  6c0493:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6c0497:	7f 0a                	jg     6c04a3
  6c0499:	b8 00 00 00 00       	mov    eax,0x0
  6c049e:	e9 d8 01 00 00       	jmp    6c067b
  6c04a3:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  6c04a7:	7e 31                	jle    6c04da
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
  6c04d8:	7d 0a                	jge    6c04e4
  6c04da:	b8 00 00 00 00       	mov    eax,0x0
  6c04df:	e9 97 01 00 00       	jmp    6c067b
  6c04e4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c04e8:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  6c04ef:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6c04f2:	48 63 d2             	movsxd rdx,edx
  6c04f5:	48 c1 e2 03          	shl    rdx,0x3
  6c04f9:	48 01 d0             	add    rax,rdx
  6c04fc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c04ff:	48 85 c0             	test   rax,rax
  6c0502:	0f 84 8c 00 00 00    	je     6c0594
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
  6c0584:	0f 84 ed 00 00 00    	je     6c0677
  6c058a:	b8 00 00 00 00       	mov    eax,0x0
  6c058f:	e9 e7 00 00 00       	jmp    6c067b
  6c0594:	bf 10 81 01 00       	mov    edi,0x18110
  6c0599:	e8 62 4a c9 00       	call   1355000
  6c059e:	48 89 c3             	mov    rbx,rax
  6c05a1:	48 89 d8             	mov    rax,rbx
  6c05a4:	48 89 c7             	mov    rdi,rax
  6c05a7:	e8 70 ba fd ff       	call   69c01c
  6c05ac:	eb 1c                	jmp    6c05ca
  6c05ae:	41 89 d4             	mov    r12d,edx
  6c05b1:	49 89 c5             	mov    r13,rax
  6c05b4:	48 89 df             	mov    rdi,rbx
  6c05b7:	e8 04 3e c9 00       	call   13543c0
  6c05bc:	4c 89 e8             	mov    rax,r13
  6c05bf:	49 63 d4             	movsxd rdx,r12d
  6c05c2:	48 89 c7             	mov    rdi,rax
  6c05c5:	e8 5e b2 d8 ff       	call   44b828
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
  6c062e:	74 22                	je     6c0652
  6c0630:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6c0634:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  6c063b:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6c063e:	48 63 d2             	movsxd rdx,edx
  6c0641:	48 c1 e2 03          	shl    rdx,0x3
  6c0645:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  6c0649:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6c064d:	48 89 02             	mov    QWORD PTR [rdx],rax
  6c0650:	eb 25                	jmp    6c0677
  6c0652:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  6c0657:	74 17                	je     6c0670
  6c0659:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6c065d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c0660:	48 83 c0 08          	add    rax,0x8
  6c0664:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6c0667:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  6c066b:	48 89 d7             	mov    rdi,rdx
  6c066e:	ff d0                	call   rax
  6c0670:	b8 00 00 00 00       	mov    eax,0x0
  6c0675:	eb 04                	jmp    6c067b
  6c0677:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6c067b:	48 83 c4 38          	add    rsp,0x38
  6c067f:	5b                   	pop    rbx
  6c0680:	41 5c                	pop    r12
  6c0682:	41 5d                	pop    r13
  6c0684:	c9                   	leave
  6c0685:	c3                   	ret


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d7476:
  5d7476:	55                   	push   rbp
  5d7477:	48 89 e5             	mov    rbp,rsp
  5d747a:	48 83 ec 30          	sub    rsp,0x30
  5d747e:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5d7482:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  5d7485:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5d7489:	48 8d 90 08 01 00 00 	lea    rdx,[rax+0x108]
  5d7490:	48 8d 45 d4          	lea    rax,[rbp-0x2c]
  5d7494:	48 89 c6             	mov    rsi,rax
  5d7497:	48 89 d7             	mov    rdi,rdx
  5d749a:	e8 b9 c3 f1 ff       	call   4f3858
  5d749f:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5d74a3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5d74a7:	48 05 08 01 00 00    	add    rax,0x108
  5d74ad:	48 89 c7             	mov    rdi,rax
  5d74b0:	e8 c9 c3 f1 ff       	call   4f387e
  5d74b5:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  5d74b9:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  5d74bd:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5d74c1:	48 89 d6             	mov    rsi,rdx
  5d74c4:	48 89 c7             	mov    rdi,rax
  5d74c7:	e8 f2 3a f7 ff       	call   54afbe
  5d74cc:	84 c0                	test   al,al
  5d74ce:	74 11                	je     5d74e1
  5d74d0:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5d74d4:	48 89 c7             	mov    rdi,rax
  5d74d7:	e8 04 3b f7 ff       	call   54afe0
  5d74dc:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  5d74df:	eb 05                	jmp    5d74e6
  5d74e1:	b8 ff ff ff ff       	mov    eax,0xffffffff
  5d74e6:	c9                   	leave
  5d74e7:	c3                   	ret
