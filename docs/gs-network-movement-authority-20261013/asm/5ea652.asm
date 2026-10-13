SO2GameSvrD.unpacked.elf:     file format elf64-x86-64
Disassembly of section .text:
00000000005ea652:
  5ea652:	55                   	push   rbp
  5ea653:	48 89 e5             	mov    rbp,rsp
  5ea656:	53                   	push   rbx
  5ea657:	48 83 ec 38          	sub    rsp,0x38
  5ea65b:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5ea65f:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  5ea662:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  5ea665:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ea669:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ea66c:	48 83 c0 70          	add    rax,0x70
  5ea670:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5ea674:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ea678:	44 8b 40 20          	mov    r8d,DWORD PTR [rax+0x20]
  5ea67c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ea680:	8b 70 1c             	mov    esi,DWORD PTR [rax+0x1c]
  5ea683:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ea687:	8b 48 14             	mov    ecx,DWORD PTR [rax+0x14]
  5ea68a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ea68e:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
  5ea691:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ea695:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5ea698:	48 8b 1d c9 38 8a 01 	mov    rbx,QWORD PTR [rip+0x18a38c9]        # 1e8df68
  5ea69f:	48 8b 3b             	mov    rdi,QWORD PTR [rbx]
  5ea6a2:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  5ea6a6:	8b 5b 04             	mov    ebx,DWORD PTR [rbx+0x4]
  5ea6a9:	48 63 db             	movsxd rbx,ebx
  5ea6ac:	48 69 db 70 0c 00 00 	imul   rbx,rbx,0xc70
  5ea6b3:	48 01 df             	add    rdi,rbx
  5ea6b6:	8b 5d d0             	mov    ebx,DWORD PTR [rbp-0x30]
  5ea6b9:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  5ea6bd:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  5ea6c0:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5ea6c3:	45 89 c1             	mov    r9d,r8d
  5ea6c6:	41 89 f0             	mov    r8d,esi
  5ea6c9:	89 c6                	mov    esi,eax
  5ea6cb:	e8 22 fb 0e 00       	call   6da1f2
  5ea6d0:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5ea6d3:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea6d6:	48 83 c4 38          	add    rsp,0x38
  5ea6da:	5b                   	pop    rbx
  5ea6db:	c9                   	leave
  5ea6dc:	c3                   	ret
