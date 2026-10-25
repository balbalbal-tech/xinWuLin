
bounded-byte-verified-cached-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5add4:
  f5add4:	55                   	push   rbp
  f5add5:	48 89 e5             	mov    rbp,rsp
  f5add8:	53                   	push   rbx
  f5add9:	48 83 ec 48          	sub    rsp,0x48
  f5addd:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f5ade1:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  f5ade4:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  f5ade7:	48 89 4d c8          	mov    QWORD PTR [rbp-0x38],rcx
  f5adeb:	4c 89 45 c0          	mov    QWORD PTR [rbp-0x40],r8
  f5adef:	44 89 4d bc          	mov    DWORD PTR [rbp-0x44],r9d
  f5adf3:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  f5adfa:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  f5adfd:	8d 70 ff             	lea    esi,[rax-0x1]
  f5ae00:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  f5ae03:	8d 58 ff             	lea    ebx,[rax-0x1]
  f5ae06:	8b 4d bc             	mov    ecx,DWORD PTR [rbp-0x44]
  f5ae09:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  f5ae0d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f5ae11:	41 89 c8             	mov    r8d,ecx
  f5ae14:	48 89 d1             	mov    rcx,rdx
  f5ae17:	89 f2                	mov    edx,esi
  f5ae19:	89 de                	mov    esi,ebx
  f5ae1b:	48 89 c7             	mov    rdi,rax
  f5ae1e:	e8 cd 08 00 00       	call   f5b6f0
  f5ae23:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f5ae26:	83 7d ec 01          	cmp    DWORD PTR [rbp-0x14],0x1
  f5ae2a:	74 25                	je     f5ae51
  f5ae2c:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  f5ae2f:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  f5ae33:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  f5ae37:	48 89 ce             	mov    rsi,rcx
  f5ae3a:	48 89 c7             	mov    rdi,rax
  f5ae3d:	e8 c6 01 4f ff       	call   44b008
  f5ae42:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  f5ae45:	83 e8 01             	sub    eax,0x1
  f5ae48:	89 c0                	mov    eax,eax
  f5ae4a:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  f5ae4e:	c6 00 00             	mov    BYTE PTR [rax],0x0
  f5ae51:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f5ae54:	48 83 c4 48          	add    rsp,0x48
  f5ae58:	5b                   	pop    rbx
  f5ae59:	c9                   	leave
  f5ae5a:	c3                   	ret


bounded-byte-verified-cached-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5b6f0:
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
  f5b714:	7e 18                	jle    f5b72e
  f5b716:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5b71a:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  f5b71d:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  f5b720:	7e 0c                	jle    f5b72e
  f5b722:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  f5b726:	78 06                	js     f5b72e
  f5b728:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  f5b72c:	79 0a                	jns    f5b738
  f5b72e:	b8 00 00 00 00       	mov    eax,0x0
  f5b733:	e9 b9 00 00 00       	jmp    f5b7f1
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
  f5b77d:	75 0e                	jne    f5b78d
  f5b77f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f5b783:	c6 00 00             	mov    BYTE PTR [rax],0x0
  f5b786:	b8 ff ff ff ff       	mov    eax,0xffffffff
  f5b78b:	eb 64                	jmp    f5b7f1
  f5b78d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5b791:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  f5b794:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  f5b797:	73 2e                	jae    f5b7c7
  f5b799:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5b79d:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  f5b7a0:	89 c2                	mov    edx,eax
  f5b7a2:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  f5b7a6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f5b7aa:	48 89 ce             	mov    rsi,rcx
  f5b7ad:	48 89 c7             	mov    rdi,rax
  f5b7b0:	e8 13 08 4f ff       	call   44bfc8
  f5b7b5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5b7b9:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  f5b7bc:	89 c0                	mov    eax,eax
  f5b7be:	48 03 45 d8          	add    rax,QWORD PTR [rbp-0x28]
  f5b7c2:	c6 00 00             	mov    BYTE PTR [rax],0x0
  f5b7c5:	eb 25                	jmp    f5b7ec
  f5b7c7:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  f5b7ca:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  f5b7ce:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f5b7d2:	48 89 ce             	mov    rsi,rcx
  f5b7d5:	48 89 c7             	mov    rdi,rax
  f5b7d8:	e8 eb 07 4f ff       	call   44bfc8
  f5b7dd:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  f5b7e0:	83 e8 01             	sub    eax,0x1
  f5b7e3:	89 c0                	mov    eax,eax
  f5b7e5:	48 03 45 d8          	add    rax,QWORD PTR [rbp-0x28]
  f5b7e9:	c6 00 00             	mov    BYTE PTR [rax],0x0
  f5b7ec:	b8 01 00 00 00       	mov    eax,0x1
  f5b7f1:	c9                   	leave
  f5b7f2:	c3                   	ret


bounded-byte-verified-cached-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004bab46:
  4bab46:	55                   	push   rbp
  4bab47:	48 89 e5             	mov    rbp,rsp
  4bab4a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4bab4e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bab52:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bab55:	c9                   	leave
  4bab56:	c3                   	ret
