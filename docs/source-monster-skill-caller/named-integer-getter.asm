
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5ae5c:
  f5ae5c:	55                   	push   rbp
  f5ae5d:	48 89 e5             	mov    rbp,rsp
  f5ae60:	53                   	push   rbx
  f5ae61:	48 83 ec 68          	sub    rsp,0x68
  f5ae65:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  f5ae69:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  f5ae6c:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  f5ae70:	89 4d a4             	mov    DWORD PTR [rbp-0x5c],ecx
  f5ae73:	4c 89 45 98          	mov    QWORD PTR [rbp-0x68],r8
  f5ae77:	44 89 4d 94          	mov    DWORD PTR [rbp-0x6c],r9d
  f5ae7b:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  f5ae82:	83 7d 94 00          	cmp    DWORD PTR [rbp-0x6c],0x0
  f5ae86:	74 23                	je     f5aeab
  f5ae88:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5ae8c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5ae8f:	48 83 c0 18          	add    rax,0x18
  f5ae93:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5ae96:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  f5ae9a:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f5ae9e:	48 89 ce             	mov    rsi,rcx
  f5aea1:	48 89 d7             	mov    rdi,rdx
  f5aea4:	ff d0                	call   rax
  f5aea6:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  f5aea9:	eb 16                	jmp    f5aec1
  f5aeab:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  f5aeaf:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5aeb3:	48 89 d6             	mov    rsi,rdx
  f5aeb6:	48 89 c7             	mov    rdi,rax
  f5aeb9:	e8 c8 fc ff ff       	call   f5ab86
  f5aebe:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  f5aec1:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  f5aec4:	8d 70 ff             	lea    esi,[rax-0x1]
  f5aec7:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  f5aeca:	8d 58 ff             	lea    ebx,[rax-0x1]
  f5aecd:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  f5aed1:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5aed5:	41 b8 20 00 00 00    	mov    r8d,0x20
  f5aedb:	48 89 d1             	mov    rcx,rdx
  f5aede:	89 f2                	mov    edx,esi
  f5aee0:	89 de                	mov    esi,ebx
  f5aee2:	48 89 c7             	mov    rdi,rax
  f5aee5:	e8 06 08 00 00       	call   f5b6f0
  f5aeea:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f5aeed:	83 7d ec 01          	cmp    DWORD PTR [rbp-0x14],0x1
  f5aef1:	75 14                	jne    f5af07
  f5aef3:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  f5aef7:	48 89 c7             	mov    rdi,rax
  f5aefa:	e8 99 03 4f ff       	call   44b298
  f5aeff:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  f5af03:	89 02                	mov    DWORD PTR [rdx],eax
  f5af05:	eb 09                	jmp    f5af10
  f5af07:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  f5af0b:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  f5af0e:	89 10                	mov    DWORD PTR [rax],edx
  f5af10:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f5af13:	48 83 c4 68          	add    rsp,0x68
  f5af17:	5b                   	pop    rbx
  f5af18:	c9                   	leave
  f5af19:	c3                   	ret


hash-verified-derived-ELF:     file format elf64-x86-64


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
