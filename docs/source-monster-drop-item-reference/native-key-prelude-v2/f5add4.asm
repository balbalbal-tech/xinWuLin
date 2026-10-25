
hash-verified-derived-ELF:     file format elf64-x86-64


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
