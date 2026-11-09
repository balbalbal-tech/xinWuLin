Static verified ELF disassembly; nearest-symbol annotations removed.

  6dd720:	55                   	push   rbp
  6dd721:	48 89 e5             	mov    rbp,rsp
  6dd724:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6dd728:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  6dd72b:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6dd72e:	89 c2                	mov    edx,eax
  6dd730:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6dd734:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6dd737:	89 d1                	mov    ecx,edx
  6dd739:	66 29 c1             	sub    cx,ax
  6dd73c:	89 c8                	mov    eax,ecx
  6dd73e:	66 89 45 fc          	mov    WORD PTR [rbp-0x4],ax
  6dd742:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6dd745:	c1 e8 10             	shr    eax,0x10
  6dd748:	89 c2                	mov    edx,eax
  6dd74a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6dd74e:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  6dd751:	89 d1                	mov    ecx,edx
  6dd753:	66 29 c1             	sub    cx,ax
  6dd756:	89 c8                	mov    eax,ecx
  6dd758:	66 89 45 fe          	mov    WORD PTR [rbp-0x2],ax
  6dd75c:	66 83 7d fc 00       	cmp    WORD PTR [rbp-0x4],0x0
  6dd761:	78 25                	js     6dd788
  6dd763:	66 83 7d fe 00       	cmp    WORD PTR [rbp-0x2],0x0
  6dd768:	78 1e                	js     6dd788
  6dd76a:	0f bf 55 fc          	movsx  edx,WORD PTR [rbp-0x4]
  6dd76e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6dd772:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6dd775:	39 c2                	cmp    edx,eax
  6dd777:	7d 0f                	jge    6dd788
  6dd779:	0f bf 55 fe          	movsx  edx,WORD PTR [rbp-0x2]
  6dd77d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6dd781:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  6dd784:	39 c2                	cmp    edx,eax
  6dd786:	7c 07                	jl     6dd78f
  6dd788:	b8 ff ff ff ff       	mov    eax,0xffffffff
  6dd78d:	eb 1b                	jmp    6dd7aa
  6dd78f:	0f bf 55 fe          	movsx  edx,WORD PTR [rbp-0x2]
  6dd793:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6dd797:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6dd79a:	0f af d0             	imul   edx,eax
  6dd79d:	0f bf 45 fc          	movsx  eax,WORD PTR [rbp-0x4]
  6dd7a1:	8d 04 02             	lea    eax,[rdx+rax*1]
  6dd7a4:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  6dd7a7:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  6dd7aa:	c9                   	leave
  6dd7ab:	c3                   	ret
