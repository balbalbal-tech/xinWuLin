
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000668a2a:
  668a2a:	55                   	push   rbp
  668a2b:	48 89 e5             	mov    rbp,rsp
  668a2e:	53                   	push   rbx
  668a2f:	48 83 ec 58          	sub    rsp,0x58
  668a33:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  668a37:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  668a3a:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  668a3e:	89 4d a4             	mov    DWORD PTR [rbp-0x5c],ecx
  668a41:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  668a45:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  668a49:	48 8b 05 78 5a 82 01 	mov    rax,QWORD PTR [rip+0x1825a78]        # 1e8e4c8
  668a50:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  668a57:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  668a5a:	89 d6                	mov    esi,edx
  668a5c:	48 89 c7             	mov    rdi,rax
  668a5f:	e8 d8 c4 e6 ff       	call   4d4f3c
  668a64:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  668a68:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  668a6d:	0f 84 0a 01 00 00    	je     668b7d
  668a73:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  668a77:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  668a7d:	48 8b 05 44 5a 82 01 	mov    rax,QWORD PTR [rip+0x1825a44]        # 1e8e4c8
  668a84:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  668a8b:	89 d6                	mov    esi,edx
  668a8d:	48 89 c7             	mov    rdi,rax
  668a90:	e8 99 29 e5 ff       	call   4bb42e
  668a95:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  668a99:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  668a9e:	0f 84 dc 00 00 00    	je     668b80
  668aa4:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  668aa8:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  668aac:	0f b6 c0             	movzx  eax,al
  668aaf:	83 f8 02             	cmp    eax,0x2
  668ab2:	74 4b                	je     668aff
  668ab4:	83 f8 06             	cmp    eax,0x6
  668ab7:	74 62                	je     668b1b
  668ab9:	85 c0                	test   eax,eax
  668abb:	0f 85 c0 00 00 00    	jne    668b81
  668ac1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  668ac5:	0f b6 40 06          	movzx  eax,BYTE PTR [rax+0x6]
  668ac9:	0f b6 c0             	movzx  eax,al
  668acc:	89 c2                	mov    edx,eax
  668ace:	c1 fa 04             	sar    edx,0x4
  668ad1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  668ad5:	0f b6 40 06          	movzx  eax,BYTE PTR [rax+0x6]
  668ad9:	0f b6 c0             	movzx  eax,al
  668adc:	89 c3                	mov    ebx,eax
  668ade:	83 e3 0f             	and    ebx,0xf
  668ae1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  668ae5:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  668aeb:	b9 00 00 00 00       	mov    ecx,0x0
  668af0:	89 de                	mov    esi,ebx
  668af2:	48 89 c7             	mov    rdi,rax
  668af5:	e8 ae e6 ea ff       	call   5171a8
  668afa:	e9 82 00 00 00       	jmp    668b81
  668aff:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  668b03:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  668b07:	48 81 c2 d0 5f 00 00 	add    rdx,0x5fd0
  668b0e:	48 89 c6             	mov    rsi,rax
  668b11:	48 89 d7             	mov    rdi,rdx
  668b14:	e8 67 ed ea ff       	call   517880
  668b19:	eb 66                	jmp    668b81
  668b1b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  668b1f:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  668b23:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  668b27:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  668b2a:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  668b2d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  668b31:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  668b34:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  668b37:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  668b3b:	8b 48 06             	mov    ecx,DWORD PTR [rax+0x6]
  668b3e:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  668b41:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  668b44:	89 c6                	mov    esi,eax
  668b46:	48 8b 05 9b 3e 82 01 	mov    rax,QWORD PTR [rip+0x1823e9b]        # 1e8c9e8
  668b4d:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  668b54:	e8 57 8c fd ff       	call   6417b0
  668b59:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  668b5c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  668b60:	8b 50 0a             	mov    edx,DWORD PTR [rax+0xa]
  668b63:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  668b67:	48 8d 88 d0 5f 00 00 	lea    rcx,[rax+0x5fd0]
  668b6e:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  668b71:	89 c6                	mov    esi,eax
  668b73:	48 89 cf             	mov    rdi,rcx
  668b76:	e8 e7 f1 ea ff       	call   517d62
  668b7b:	eb 04                	jmp    668b81
  668b7d:	90                   	nop
  668b7e:	eb 01                	jmp    668b81
  668b80:	90                   	nop
  668b81:	48 83 c4 58          	add    rsp,0x58
  668b85:	5b                   	pop    rbx
  668b86:	c9                   	leave
  668b87:	c3                   	ret
