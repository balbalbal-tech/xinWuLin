
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005a295e:
  5a295e:	55                   	push   rbp
  5a295f:	48 89 e5             	mov    rbp,rsp
  5a2962:	53                   	push   rbx
  5a2963:	48 83 ec 58          	sub    rsp,0x58
  5a2967:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5a296b:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  5a296f:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  5a2973:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a2977:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a297e:	f3 0f 10 40 5c       	movss  xmm0,DWORD PTR [rax+0x5c]
  5a2983:	f3 0f 2c c8          	cvttss2si ecx,xmm0
  5a2987:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a298b:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a2992:	f3 0f 10 40 58       	movss  xmm0,DWORD PTR [rax+0x58]
  5a2997:	f3 0f 2c d0          	cvttss2si edx,xmm0
  5a299b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a299f:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a29a6:	f3 0f 10 40 7c       	movss  xmm0,DWORD PTR [rax+0x7c]
  5a29ab:	f3 0f 2c d8          	cvttss2si ebx,xmm0
  5a29af:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a29b3:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a29ba:	f3 0f 10 40 78       	movss  xmm0,DWORD PTR [rax+0x78]
  5a29bf:	f3 0f 2c c0          	cvttss2si eax,xmm0
  5a29c3:	89 de                	mov    esi,ebx
  5a29c5:	89 c7                	mov    edi,eax
  5a29c7:	e8 4c 37 f6 ff       	call   506118
  5a29cc:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5a29cf:	83 7d ec 14          	cmp    DWORD PTR [rbp-0x14],0x14
  5a29d3:	7e 60                	jle    5a2a35
  5a29d5:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5a29d9:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  5a29dc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a29e0:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a29e7:	f3 0f 10 40 5c       	movss  xmm0,DWORD PTR [rax+0x5c]
  5a29ec:	f3 0f 2c c8          	cvttss2si ecx,xmm0
  5a29f0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a29f4:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a29fb:	f3 0f 10 40 58       	movss  xmm0,DWORD PTR [rax+0x58]
  5a2a00:	f3 0f 2c d0          	cvttss2si edx,xmm0
  5a2a04:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5a2a08:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5a2a0f:	00 
  5a2a10:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5a2a17:	00 
  5a2a18:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5a2a1f:	41 b9 00 00 00 00    	mov    r9d,0x0
  5a2a25:	41 89 d8             	mov    r8d,ebx
  5a2a28:	be 02 00 00 00       	mov    esi,0x2
  5a2a2d:	48 89 c7             	mov    rdi,rax
  5a2a30:	e8 1d a0 00 00       	call   5aca52
  5a2a35:	b8 01 00 00 00       	mov    eax,0x1
  5a2a3a:	48 83 c4 58          	add    rsp,0x58
  5a2a3e:	5b                   	pop    rbx
  5a2a3f:	c9                   	leave
  5a2a40:	c3                   	ret
