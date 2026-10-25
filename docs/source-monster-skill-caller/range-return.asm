
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000056d66a:
  56d66a:	55                   	push   rbp
  56d66b:	48 89 e5             	mov    rbp,rsp
  56d66e:	53                   	push   rbx
  56d66f:	48 83 ec 38          	sub    rsp,0x38
  56d673:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  56d677:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  56d67b:	0f b6 80 92 13 00 00 	movzx  eax,BYTE PTR [rax+0x1392]
  56d682:	0f be d0             	movsx  edx,al
  56d685:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  56d689:	0f b7 80 90 13 00 00 	movzx  eax,WORD PTR [rax+0x1390]
  56d690:	98                   	cwde
  56d691:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  56d697:	b9 00 00 00 00       	mov    ecx,0x0
  56d69c:	89 c6                	mov    esi,eax
  56d69e:	48 8b 05 7b 02 92 01 	mov    rax,QWORD PTR [rip+0x192027b]        # 1e8d920
  56d6a5:	48 89 c7             	mov    rdi,rax
  56d6a8:	e8 93 2a 15 00       	call   6c0140
  56d6ad:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  56d6b1:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  56d6b6:	0f 84 3a 01 00 00    	je     56d7f6
  56d6bc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  56d6c0:	8b 80 00 0f 00 00    	mov    eax,DWORD PTR [rax+0xf00]
  56d6c6:	85 c0                	test   eax,eax
  56d6c8:	0f 8e 28 01 00 00    	jle    56d7f6
  56d6ce:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  56d6d2:	8b 80 fc 0e 00 00    	mov    eax,DWORD PTR [rax+0xefc]
  56d6d8:	85 c0                	test   eax,eax
  56d6da:	0f 84 16 01 00 00    	je     56d7f6
  56d6e0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  56d6e4:	48 05 c0 01 00 00    	add    rax,0x1c0
  56d6ea:	be 6e 01 00 00       	mov    esi,0x16e
  56d6ef:	48 89 c7             	mov    rdi,rax
  56d6f2:	e8 43 71 f6 ff       	call   4d483a
  56d6f7:	85 c0                	test   eax,eax
  56d6f9:	0f 95 c0             	setne  al
  56d6fc:	84 c0                	test   al,al
  56d6fe:	0f 84 c2 00 00 00    	je     56d7c6
  56d704:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  56d708:	48 8b 00             	mov    rax,QWORD PTR [rax]
  56d70b:	48 83 c0 20          	add    rax,0x20
  56d70f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  56d712:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  56d716:	0f b6 92 92 13 00 00 	movzx  edx,BYTE PTR [rdx+0x1392]
  56d71d:	0f be d2             	movsx  edx,dl
  56d720:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  56d724:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  56d728:	be 03 00 00 00       	mov    esi,0x3
  56d72d:	48 89 df             	mov    rdi,rbx
  56d730:	ff d0                	call   rax
  56d732:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  56d735:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  56d739:	48 05 c0 01 00 00    	add    rax,0x1c0
  56d73f:	be 6e 01 00 00       	mov    esi,0x16e
  56d744:	48 89 c7             	mov    rdi,rax
  56d747:	e8 ee 70 f6 ff       	call   4d483a
  56d74c:	c1 e8 10             	shr    eax,0x10
  56d74f:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  56d752:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  56d756:	48 05 c0 01 00 00    	add    rax,0x1c0
  56d75c:	be 6e 01 00 00       	mov    esi,0x16e
  56d761:	48 89 c7             	mov    rdi,rax
  56d764:	e8 d1 70 f6 ff       	call   4d483a
  56d769:	25 ff ff 00 00       	and    eax,0xffff
  56d76e:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  56d771:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  56d775:	74 11                	je     56d788
  56d777:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  56d77b:	0f b7 80 90 13 00 00 	movzx  eax,WORD PTR [rax+0x1390]
  56d782:	98                   	cwde
  56d783:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  56d786:	75 2c                	jne    56d7b4
  56d788:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  56d78c:	7e 26                	jle    56d7b4
  56d78e:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  56d791:	83 c0 64             	add    eax,0x64
  56d794:	89 c1                	mov    ecx,eax
  56d796:	0f af 4d e4          	imul   ecx,DWORD PTR [rbp-0x1c]
  56d79a:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  56d79f:	89 c8                	mov    eax,ecx
  56d7a1:	f7 ea                	imul   edx
  56d7a3:	c1 fa 05             	sar    edx,0x5
  56d7a6:	89 c8                	mov    eax,ecx
  56d7a8:	c1 f8 1f             	sar    eax,0x1f
  56d7ab:	89 d1                	mov    ecx,edx
  56d7ad:	29 c1                	sub    ecx,eax
  56d7af:	89 c8                	mov    eax,ecx
  56d7b1:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  56d7b4:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  56d7b8:	79 07                	jns    56d7c1
  56d7ba:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  56d7c1:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  56d7c4:	eb 35                	jmp    56d7fb
  56d7c6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  56d7ca:	48 8b 00             	mov    rax,QWORD PTR [rax]
  56d7cd:	48 83 c0 20          	add    rax,0x20
  56d7d1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  56d7d4:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  56d7d8:	0f b6 92 92 13 00 00 	movzx  edx,BYTE PTR [rdx+0x1392]
  56d7df:	0f be d2             	movsx  edx,dl
  56d7e2:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  56d7e6:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  56d7ea:	be 03 00 00 00       	mov    esi,0x3
  56d7ef:	48 89 df             	mov    rdi,rbx
  56d7f2:	ff d0                	call   rax
  56d7f4:	eb 05                	jmp    56d7fb
  56d7f6:	b8 00 00 00 00       	mov    eax,0x0
  56d7fb:	48 83 c4 38          	add    rsp,0x38
  56d7ff:	5b                   	pop    rbx
  56d800:	c9                   	leave
  56d801:	c3                   	ret


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006ab57e:
  6ab57e:	55                   	push   rbp
  6ab57f:	48 89 e5             	mov    rbp,rsp
  6ab582:	53                   	push   rbx
  6ab583:	48 83 ec 38          	sub    rsp,0x38
  6ab587:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6ab58b:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  6ab58e:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  6ab591:	48 89 4d c8          	mov    QWORD PTR [rbp-0x38],rcx
  6ab595:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6ab599:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ab59c:	48 83 c0 18          	add    rax,0x18
  6ab5a0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ab5a3:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  6ab5a6:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  6ab5a9:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  6ab5ad:	89 de                	mov    esi,ebx
  6ab5af:	48 89 cf             	mov    rdi,rcx
  6ab5b2:	ff d0                	call   rax
  6ab5b4:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6ab5b7:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  6ab5bc:	74 2f                	je     6ab5ed
  6ab5be:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6ab5c2:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6ab5c5:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  6ab5c9:	48 8d 9a 28 19 00 00 	lea    rbx,[rdx+0x1928]
  6ab5d0:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  6ab5d3:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6ab5d6:	41 89 c8             	mov    r8d,ecx
  6ab5d9:	89 d1                	mov    ecx,edx
  6ab5db:	ba 01 00 00 00       	mov    edx,0x1
  6ab5e0:	89 c6                	mov    esi,eax
  6ab5e2:	48 89 df             	mov    rdi,rbx
  6ab5e5:	e8 64 6b 61 00       	call   cc214e
  6ab5ea:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6ab5ed:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6ab5f0:	48 83 c4 38          	add    rsp,0x38
  6ab5f4:	5b                   	pop    rbx
  6ab5f5:	c9                   	leave
  6ab5f6:	c3                   	ret
