
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e0b4d0:
  e0b4d0:	55                   	push   rbp
  e0b4d1:	48 89 e5             	mov    rbp,rsp
  e0b4d4:	53                   	push   rbx
  e0b4d5:	48 83 ec 78          	sub    rsp,0x78
  e0b4d9:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  e0b4dd:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  e0b4e1:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  e0b4e5:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  e0b4ec:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  e0b4f1:	0f 84 26 02 00 00    	je     e0b71d
  e0b4f7:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  e0b4fc:	0f 84 1b 02 00 00    	je     e0b71d
  e0b502:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b506:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  e0b50a:	48 8d 4d d4          	lea    rcx,[rbp-0x2c]
  e0b50e:	48 89 ce             	mov    rsi,rcx
  e0b511:	48 89 c7             	mov    rdi,rax
  e0b514:	e8 71 47 7f ff       	call   5ffc8a
  e0b519:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e0b51d:	48 8d 55 d8          	lea    rdx,[rbp-0x28]
  e0b521:	48 8d 4d dc          	lea    rcx,[rbp-0x24]
  e0b525:	48 89 ce             	mov    rsi,rcx
  e0b528:	48 89 c7             	mov    rdi,rax
  e0b52b:	e8 5a 47 7f ff       	call   5ffc8a
  e0b530:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  e0b533:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  e0b536:	29 c2                	sub    edx,eax
  e0b538:	89 d0                	mov    eax,edx
  e0b53a:	c1 f8 1f             	sar    eax,0x1f
  e0b53d:	31 c2                	xor    edx,eax
  e0b53f:	89 55 e8             	mov    DWORD PTR [rbp-0x18],edx
  e0b542:	29 45 e8             	sub    DWORD PTR [rbp-0x18],eax
  e0b545:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  e0b548:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  e0b54b:	29 c2                	sub    edx,eax
  e0b54d:	89 d0                	mov    eax,edx
  e0b54f:	c1 f8 1f             	sar    eax,0x1f
  e0b552:	31 c2                	xor    edx,eax
  e0b554:	89 55 ec             	mov    DWORD PTR [rbp-0x14],edx
  e0b557:	29 45 ec             	sub    DWORD PTR [rbp-0x14],eax
  e0b55a:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b55e:	be 00 40 00 00       	mov    esi,0x4000
  e0b563:	48 89 c7             	mov    rdi,rax
  e0b566:	e8 77 93 6c ff       	call   4d48e2
  e0b56b:	85 c0                	test   eax,eax
  e0b56d:	75 7c                	jne    e0b5eb
  e0b56f:	48 8b 05 52 2f 08 01 	mov    rax,QWORD PTR [rip+0x1082f52]        # 1e8e4c8
  e0b576:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e0b579:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b57d:	8b 80 60 0f 00 00    	mov    eax,DWORD PTR [rax+0xf60]
  e0b583:	89 d1                	mov    ecx,edx
  e0b585:	29 c1                	sub    ecx,eax
  e0b587:	48 8b 05 3a 2f 08 01 	mov    rax,QWORD PTR [rip+0x1082f3a]        # 1e8e4c8
  e0b58e:	8b 90 90 6f 12 00    	mov    edx,DWORD PTR [rax+0x126f90]
  e0b594:	89 d0                	mov    eax,edx
  e0b596:	c1 e0 03             	shl    eax,0x3
  e0b599:	01 d0                	add    eax,edx
  e0b59b:	01 c0                	add    eax,eax
  e0b59d:	39 c1                	cmp    ecx,eax
  e0b59f:	7e 4a                	jle    e0b5eb
  e0b5a1:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b5a5:	8b 90 68 0f 00 00    	mov    edx,DWORD PTR [rax+0xf68]
  e0b5ab:	48 8b 05 16 2f 08 01 	mov    rax,QWORD PTR [rip+0x1082f16]        # 1e8e4c8
  e0b5b2:	8b 80 98 6f 12 00    	mov    eax,DWORD PTR [rax+0x126f98]
  e0b5b8:	39 c2                	cmp    edx,eax
  e0b5ba:	7c 2f                	jl     e0b5eb
  e0b5bc:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0b5c0:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  e0b5c4:	48 83 f8 41          	cmp    rax,0x41
  e0b5c8:	75 1a                	jne    e0b5e4
  e0b5ca:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0b5ce:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  e0b5d2:	48 85 c0             	test   rax,rax
  e0b5d5:	74 14                	je     e0b5eb
  e0b5d7:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0b5db:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  e0b5df:	48 85 c0             	test   rax,rax
  e0b5e2:	74 07                	je     e0b5eb
  e0b5e4:	b8 01 00 00 00       	mov    eax,0x1
  e0b5e9:	eb 05                	jmp    e0b5f0
  e0b5eb:	b8 00 00 00 00       	mov    eax,0x0
  e0b5f0:	84 c0                	test   al,al
  e0b5f2:	74 61                	je     e0b655
  e0b5f4:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b5f8:	c7 80 68 0f 00 00 00 	mov    DWORD PTR [rax+0xf68],0x0
  e0b5ff:	00 00 00 
  e0b602:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b606:	c7 80 60 0f 00 00 00 	mov    DWORD PTR [rax+0xf60],0x0
  e0b60d:	00 00 00 
  e0b610:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b614:	c7 80 20 0f 00 00 00 	mov    DWORD PTR [rax+0xf20],0x0
  e0b61b:	00 00 00 
  e0b61e:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b622:	48 05 f8 0e 00 00    	add    rax,0xef8
  e0b628:	be 09 00 00 00       	mov    esi,0x9
  e0b62d:	48 89 c7             	mov    rdi,rax
  e0b630:	e8 13 fc 77 ff       	call   58b248
  e0b635:	48 8b 05 8c 2e 08 01 	mov    rax,QWORD PTR [rip+0x1082e8c]        # 1e8e4c8
  e0b63c:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e0b63f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b643:	89 90 64 0f 00 00    	mov    DWORD PTR [rax+0xf64],edx
  e0b649:	c7 45 e0 01 00 00 00 	mov    DWORD PTR [rbp-0x20],0x1
  e0b650:	e9 c8 00 00 00       	jmp    e0b71d
  e0b655:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b659:	48 89 c7             	mov    rdi,rax
  e0b65c:	e8 09 20 76 ff       	call   56d66a
  e0b661:	8d 0c 00             	lea    ecx,[rax+rax*1]
  e0b664:	ba 56 55 55 55       	mov    edx,0x55555556
  e0b669:	89 c8                	mov    eax,ecx
  e0b66b:	f7 ea                	imul   edx
  e0b66d:	89 c8                	mov    eax,ecx
  e0b66f:	c1 f8 1f             	sar    eax,0x1f
  e0b672:	89 d1                	mov    ecx,edx
  e0b674:	29 c1                	sub    ecx,eax
  e0b676:	89 c8                	mov    eax,ecx
  e0b678:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e0b67b:	83 7d e4 27          	cmp    DWORD PTR [rbp-0x1c],0x27
  e0b67f:	7f 07                	jg     e0b688
  e0b681:	c7 45 e4 28 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x28
  e0b688:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e0b68b:	83 c0 10             	add    eax,0x10
  e0b68e:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  e0b691:	7c 0b                	jl     e0b69e
  e0b693:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e0b696:	83 c0 10             	add    eax,0x10
  e0b699:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  e0b69c:	7d 78                	jge    e0b716
  e0b69e:	8b 75 d8             	mov    esi,DWORD PTR [rbp-0x28]
  e0b6a1:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  e0b6a4:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  e0b6a7:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e0b6aa:	48 8d 7d cc          	lea    rdi,[rbp-0x34]
  e0b6ae:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  e0b6b1:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  e0b6b5:	48 8d 5d c8          	lea    rbx,[rbp-0x38]
  e0b6b9:	48 89 1c 24          	mov    QWORD PTR [rsp],rbx
  e0b6bd:	49 89 f9             	mov    r9,rdi
  e0b6c0:	41 89 f0             	mov    r8d,esi
  e0b6c3:	89 c6                	mov    esi,eax
  e0b6c5:	48 8b 05 1c 13 08 01 	mov    rax,QWORD PTR [rip+0x108131c]        # 1e8c9e8
  e0b6cc:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  e0b6d3:	e8 d2 68 83 ff       	call   641faa
  e0b6d8:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b6dc:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  e0b6df:	8b 4d c8             	mov    ecx,DWORD PTR [rbp-0x38]
  e0b6e2:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  e0b6e5:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b6e9:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0b6f0:	00 
  e0b6f1:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0b6f8:	00 
  e0b6f9:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0b700:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0b706:	41 89 d8             	mov    r8d,ebx
  e0b709:	be 02 00 00 00       	mov    esi,0x2
  e0b70e:	48 89 c7             	mov    rdi,rax
  e0b711:	e8 3c 13 7a ff       	call   5aca52
  e0b716:	c7 45 e0 01 00 00 00 	mov    DWORD PTR [rbp-0x20],0x1
  e0b71d:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  e0b720:	48 83 c4 78          	add    rsp,0x78
  e0b724:	5b                   	pop    rbx
  e0b725:	c9                   	leave
  e0b726:	c3                   	ret
