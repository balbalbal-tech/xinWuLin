
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066bd94:
  66bd94:	55                   	push   rbp
  66bd95:	48 89 e5             	mov    rbp,rsp
  66bd98:	53                   	push   rbx
  66bd99:	48 83 ec 48          	sub    rsp,0x48
  66bd9d:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  66bda1:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  66bda4:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  66bda8:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  66bdab:	48 8b 05 16 27 82 01 	mov    rax,QWORD PTR [rip+0x1822716]        # 1e8e4c8
  66bdb2:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66bdb9:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  66bdbc:	89 d6                	mov    esi,edx
  66bdbe:	48 89 c7             	mov    rdi,rax
  66bdc1:	e8 76 91 e6 ff       	call   4d4f3c
  66bdc6:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66bdca:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  66bdcf:	0f 84 95 00 00 00    	je     66be6a
  66bdd5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  66bdd9:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66bddd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66bde1:	8b 40 09             	mov    eax,DWORD PTR [rax+0x9]
  66bde4:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  66bde7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66bdeb:	8b 40 0d             	mov    eax,DWORD PTR [rax+0xd]
  66bdee:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  66bdf1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66bdf5:	48 8d 70 12          	lea    rsi,[rax+0x12]
  66bdf9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66bdfd:	0f b6 40 11          	movzx  eax,BYTE PTR [rax+0x11]
  66be01:	0f b6 c0             	movzx  eax,al
  66be04:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  66be08:	48 8d 9a d0 10 09 00 	lea    rbx,[rdx+0x910d0]
  66be0f:	48 8d 4d d8          	lea    rcx,[rbp-0x28]
  66be13:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  66be17:	49 89 f0             	mov    r8,rsi
  66be1a:	89 c6                	mov    esi,eax
  66be1c:	48 89 df             	mov    rdi,rbx
  66be1f:	e8 52 17 56 00       	call   bcd576
  66be24:	85 c0                	test   eax,eax
  66be26:	0f 95 c0             	setne  al
  66be29:	84 c0                	test   al,al
  66be2b:	74 3e                	je     66be6b
  66be2d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66be31:	48 8d 78 12          	lea    rdi,[rax+0x12]
  66be35:	8b 75 d8             	mov    esi,DWORD PTR [rbp-0x28]
  66be38:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  66be3b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66be3f:	0f b6 40 11          	movzx  eax,BYTE PTR [rax+0x11]
  66be43:	0f b6 d0             	movzx  edx,al
  66be46:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66be4a:	8b 40 05             	mov    eax,DWORD PTR [rax+0x5]
  66be4d:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  66be51:	48 81 c3 d0 10 09 00 	add    rbx,0x910d0
  66be58:	49 89 f9             	mov    r9,rdi
  66be5b:	41 89 f0             	mov    r8d,esi
  66be5e:	89 c6                	mov    esi,eax
  66be60:	48 89 df             	mov    rdi,rbx
  66be63:	e8 30 15 56 00       	call   bcd398
  66be68:	eb 01                	jmp    66be6b
  66be6a:	90                   	nop
  66be6b:	48 83 c4 48          	add    rsp,0x48
  66be6f:	5b                   	pop    rbx
  66be70:	c9                   	leave
  66be71:	c3                   	ret
