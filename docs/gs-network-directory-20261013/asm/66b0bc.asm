
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066b0bc:
  66b0bc:	55                   	push   rbp
  66b0bd:	48 89 e5             	mov    rbp,rsp
  66b0c0:	53                   	push   rbx
  66b0c1:	48 83 ec 38          	sub    rsp,0x38
  66b0c5:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  66b0c9:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  66b0cc:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  66b0d0:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  66b0d3:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  66b0d7:	7e 7d                	jle    66b156
  66b0d9:	81 7d d4 07 07 00 00 	cmp    DWORD PTR [rbp-0x2c],0x707
  66b0e0:	7f 77                	jg     66b159
  66b0e2:	48 8b 05 df 33 82 01 	mov    rax,QWORD PTR [rip+0x18233df]        # 1e8e4c8
  66b0e9:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66b0f0:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66b0f3:	89 d6                	mov    esi,edx
  66b0f5:	48 89 c7             	mov    rdi,rax
  66b0f8:	e8 3f 9e e6 ff       	call   4d4f3c
  66b0fd:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66b101:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  66b106:	74 54                	je     66b15c
  66b108:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  66b10c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66b110:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66b114:	8b 70 06             	mov    esi,DWORD PTR [rax+0x6]
  66b117:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66b11b:	0f b7 40 04          	movzx  eax,WORD PTR [rax+0x4]
  66b11f:	0f bf d8             	movsx  ebx,ax
  66b122:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66b126:	0f b7 40 02          	movzx  eax,WORD PTR [rax+0x2]
  66b12a:	0f bf c8             	movsx  ecx,ax
  66b12d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66b131:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  66b135:	0f b6 d0             	movzx  edx,al
  66b138:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66b13c:	41 89 f1             	mov    r9d,esi
  66b13f:	41 89 d8             	mov    r8d,ebx
  66b142:	48 89 c6             	mov    rsi,rax
  66b145:	48 8b 05 84 0c 82 01 	mov    rax,QWORD PTR [rip+0x1820c84]        # 1e8bdd0
  66b14c:	48 89 c7             	mov    rdi,rax
  66b14f:	e8 3e 5f 48 00       	call   af1092
  66b154:	eb 07                	jmp    66b15d
  66b156:	90                   	nop
  66b157:	eb 04                	jmp    66b15d
  66b159:	90                   	nop
  66b15a:	eb 01                	jmp    66b15d
  66b15c:	90                   	nop
  66b15d:	48 83 c4 38          	add    rsp,0x38
  66b161:	5b                   	pop    rbx
  66b162:	c9                   	leave
  66b163:	c3                   	ret
