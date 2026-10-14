
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5b6f0 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x173c>:
  f5b6f0:	55                   	push   rbp
  f5b6f1:	48 89 e5             	mov    rbp,rsp
  f5b6f4:	48 83 ec 30          	sub    rsp,0x30
  f5b6f8:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f5b6fc:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  f5b6ff:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  f5b702:	48 89 4d d8          	mov    QWORD PTR [rbp-0x28],rcx
  f5b706:	44 89 45 d4          	mov    DWORD PTR [rbp-0x2c],r8d
  f5b70a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5b70e:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f5b711:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  f5b714:	7e 18                	jle    f5b72e <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x177a>
  f5b716:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5b71a:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  f5b71d:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  f5b720:	7e 0c                	jle    f5b72e <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x177a>
  f5b722:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  f5b726:	78 06                	js     f5b72e <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x177a>
  f5b728:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  f5b72c:	79 0a                	jns    f5b738 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x1784>
  f5b72e:	b8 00 00 00 00       	mov    eax,0x0
  f5b733:	e9 b9 00 00 00       	jmp    f5b7f1 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x183d>
  f5b738:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5b73c:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f5b740:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f5b744:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5b748:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f5b74c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f5b750:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5b754:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  f5b757:	0f af 45 e4          	imul   eax,DWORD PTR [rbp-0x1c]
  f5b75b:	03 45 e0             	add    eax,DWORD PTR [rbp-0x20]
  f5b75e:	48 98                	cdqe
  f5b760:	48 c1 e0 03          	shl    rax,0x3
  f5b764:	48 01 45 f8          	add    QWORD PTR [rbp-0x8],rax
  f5b768:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5b76c:	8b 00                	mov    eax,DWORD PTR [rax]
  f5b76e:	89 c0                	mov    eax,eax
  f5b770:	48 01 45 f0          	add    QWORD PTR [rbp-0x10],rax
  f5b774:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5b778:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  f5b77b:	85 c0                	test   eax,eax
  f5b77d:	75 0e                	jne    f5b78d <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x17d9>
  f5b77f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f5b783:	c6 00 00             	mov    BYTE PTR [rax],0x0
  f5b786:	b8 ff ff ff ff       	mov    eax,0xffffffff
  f5b78b:	eb 64                	jmp    f5b7f1 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x183d>
  f5b78d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5b791:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  f5b794:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  f5b797:	73 2e                	jae    f5b7c7 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x1813>
  f5b799:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5b79d:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  f5b7a0:	89 c2                	mov    edx,eax
  f5b7a2:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  f5b7a6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f5b7aa:	48 89 ce             	mov    rsi,rcx
  f5b7ad:	48 89 c7             	mov    rdi,rax
  f5b7b0:	e8 13 08 4f ff       	call   44bfc8 <memcpy@plt>
  f5b7b5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5b7b9:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  f5b7bc:	89 c0                	mov    eax,eax
  f5b7be:	48 03 45 d8          	add    rax,QWORD PTR [rbp-0x28]
  f5b7c2:	c6 00 00             	mov    BYTE PTR [rax],0x0
  f5b7c5:	eb 25                	jmp    f5b7ec <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x1838>
  f5b7c7:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  f5b7ca:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  f5b7ce:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f5b7d2:	48 89 ce             	mov    rsi,rcx
  f5b7d5:	48 89 c7             	mov    rdi,rax
  f5b7d8:	e8 eb 07 4f ff       	call   44bfc8 <memcpy@plt>
  f5b7dd:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  f5b7e0:	83 e8 01             	sub    eax,0x1
  f5b7e3:	89 c0                	mov    eax,eax
  f5b7e5:	48 03 45 d8          	add    rax,QWORD PTR [rbp-0x28]
  f5b7e9:	c6 00 00             	mov    BYTE PTR [rax],0x0
  f5b7ec:	b8 01 00 00 00       	mov    eax,0x1
  f5b7f1:	c9                   	leave
  f5b7f2:	c3                   	ret
  f5b7f3:	90                   	nop
