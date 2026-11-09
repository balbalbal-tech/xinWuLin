Static verified ELF disassembly; nearest-symbol annotations removed.

  5d764a:	55                   	push   rbp
  5d764b:	48 89 e5             	mov    rbp,rsp
  5d764e:	48 83 ec 20          	sub    rsp,0x20
  5d7652:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5d7656:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  5d7659:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d765d:	48 89 c7             	mov    rdi,rax
  5d7660:	e8 f5 69 ff ff       	call   5ce05a
  5d7665:	89 c2                	mov    edx,eax
  5d7667:	b9 29 00 00 00       	mov    ecx,0x29
  5d766c:	89 d0                	mov    eax,edx
  5d766e:	f6 e1                	mul    cl
  5d7670:	66 c1 e8 08          	shr    ax,0x8
  5d7674:	c0 e8 04             	shr    al,0x4
  5d7677:	88 45 ff             	mov    BYTE PTR [rbp-0x1],al
  5d767a:	b9 64 00 00 00       	mov    ecx,0x64
  5d767f:	0f b6 45 ff          	movzx  eax,BYTE PTR [rbp-0x1]
  5d7683:	0f af c1             	imul   eax,ecx
  5d7686:	89 d1                	mov    ecx,edx
  5d7688:	28 c1                	sub    cl,al
  5d768a:	89 c8                	mov    eax,ecx
  5d768c:	88 45 ff             	mov    BYTE PTR [rbp-0x1],al
  5d768f:	0f b6 45 ff          	movzx  eax,BYTE PTR [rbp-0x1]
  5d7693:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  5d7696:	0f 9c c0             	setl   al
  5d7699:	c9                   	leave
  5d769a:	c3                   	ret
