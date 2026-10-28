
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006b3e70:
  6b3e70:	55                   	push   rbp
  6b3e71:	48 89 e5             	mov    rbp,rsp
  6b3e74:	53                   	push   rbx
  6b3e75:	48 83 ec 58          	sub    rsp,0x58
  6b3e79:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  6b3e7d:	89 f3                	mov    ebx,esi
  6b3e7f:	89 c8                	mov    eax,ecx
  6b3e81:	66 89 5d b4          	mov    WORD PTR [rbp-0x4c],bx
  6b3e85:	66 89 55 b0          	mov    WORD PTR [rbp-0x50],dx
  6b3e89:	88 45 ac             	mov    BYTE PTR [rbp-0x54],al
  6b3e8c:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  6b3e93:	e9 b0 00 00 00       	jmp    6b3f48
  6b3e98:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6b3e9b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6b3e9f:	48 63 d2             	movsxd rdx,edx
  6b3ea2:	48 83 c2 02          	add    rdx,0x2
  6b3ea6:	0f b7 44 d0 08       	movzx  eax,WORD PTR [rax+rdx*8+0x8]
  6b3eab:	66 3b 45 b4          	cmp    ax,WORD PTR [rbp-0x4c]
  6b3eaf:	75 32                	jne    6b3ee3
  6b3eb1:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6b3eb4:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6b3eb8:	48 63 d2             	movsxd rdx,edx
  6b3ebb:	48 8d 4a 02          	lea    rcx,[rdx+0x2]
  6b3ebf:	0f b7 55 b0          	movzx  edx,WORD PTR [rbp-0x50]
  6b3ec3:	66 89 54 c8 04       	mov    WORD PTR [rax+rcx*8+0x4],dx
  6b3ec8:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6b3ecb:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6b3ecf:	48 63 d2             	movsxd rdx,edx
  6b3ed2:	48 8d 4a 02          	lea    rcx,[rdx+0x2]
  6b3ed6:	0f b6 55 ac          	movzx  edx,BYTE PTR [rbp-0x54]
  6b3eda:	88 54 c8 06          	mov    BYTE PTR [rax+rcx*8+0x6],dl
  6b3ede:	e9 9b 02 00 00       	jmp    6b417e
  6b3ee3:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6b3ee6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6b3eea:	48 63 d2             	movsxd rdx,edx
  6b3eed:	48 83 c2 02          	add    rdx,0x2
  6b3ef1:	0f b7 44 d0 08       	movzx  eax,WORD PTR [rax+rdx*8+0x8]
  6b3ef6:	66 85 c0             	test   ax,ax
  6b3ef9:	75 49                	jne    6b3f44
  6b3efb:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6b3efe:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6b3f02:	48 63 d2             	movsxd rdx,edx
  6b3f05:	48 8d 4a 02          	lea    rcx,[rdx+0x2]
  6b3f09:	0f b7 55 b0          	movzx  edx,WORD PTR [rbp-0x50]
  6b3f0d:	66 89 54 c8 04       	mov    WORD PTR [rax+rcx*8+0x4],dx
  6b3f12:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6b3f15:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6b3f19:	48 63 d2             	movsxd rdx,edx
  6b3f1c:	48 8d 4a 02          	lea    rcx,[rdx+0x2]
  6b3f20:	0f b6 55 ac          	movzx  edx,BYTE PTR [rbp-0x54]
  6b3f24:	88 54 c8 06          	mov    BYTE PTR [rax+rcx*8+0x6],dl
  6b3f28:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6b3f2b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6b3f2f:	48 63 d2             	movsxd rdx,edx
  6b3f32:	48 8d 4a 02          	lea    rcx,[rdx+0x2]
  6b3f36:	0f b7 55 b4          	movzx  edx,WORD PTR [rbp-0x4c]
  6b3f3a:	66 89 54 c8 08       	mov    WORD PTR [rax+rcx*8+0x8],dx
  6b3f3f:	e9 3a 02 00 00       	jmp    6b417e
  6b3f44:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  6b3f48:	83 7d cc 03          	cmp    DWORD PTR [rbp-0x34],0x3
  6b3f4c:	0f 9e c0             	setle  al
  6b3f4f:	84 c0                	test   al,al
  6b3f51:	0f 85 41 ff ff ff    	jne    6b3e98
  6b3f57:	66 83 7d b0 00       	cmp    WORD PTR [rbp-0x50],0x0
  6b3f5c:	75 1a                	jne    6b3f78
  6b3f5e:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6b3f61:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6b3f65:	48 63 d2             	movsxd rdx,edx
  6b3f68:	48 83 c2 02          	add    rdx,0x2
  6b3f6c:	66 c7 44 d0 0a 00 00 	mov    WORD PTR [rax+rdx*8+0xa],0x0
  6b3f73:	e9 06 02 00 00       	jmp    6b417e
  6b3f78:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6b3f7c:	8b 10                	mov    edx,DWORD PTR [rax]
  6b3f7e:	48 8b 05 43 a5 7d 01 	mov    rax,QWORD PTR [rip+0x17da543]        # 1e8e4c8
  6b3f85:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6b3f8c:	89 d6                	mov    esi,edx
  6b3f8e:	48 89 c7             	mov    rdi,rax
  6b3f91:	e8 98 74 e0 ff       	call   4bb42e
  6b3f96:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6b3f9a:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  6b3f9f:	74 17                	je     6b3fb8
  6b3fa1:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6b3fa5:	48 89 c7             	mov    rdi,rax
  6b3fa8:	e8 41 5f e0 ff       	call   4b9eee
  6b3fad:	85 c0                	test   eax,eax
  6b3faf:	74 07                	je     6b3fb8
  6b3fb1:	b8 01 00 00 00       	mov    eax,0x1
  6b3fb6:	eb 05                	jmp    6b3fbd
  6b3fb8:	b8 00 00 00 00       	mov    eax,0x0
  6b3fbd:	84 c0                	test   al,al
  6b3fbf:	0f 84 b9 01 00 00    	je     6b417e
  6b3fc5:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6b3fc9:	48 89 c7             	mov    rdi,rax
  6b3fcc:	e8 37 5f e0 ff       	call   4b9f08
  6b3fd1:	89 c2                	mov    edx,eax
  6b3fd3:	48 8b 05 ee a4 7d 01 	mov    rax,QWORD PTR [rip+0x17da4ee]        # 1e8e4c8
  6b3fda:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  6b3fe1:	89 d6                	mov    esi,edx
  6b3fe3:	48 89 c7             	mov    rdi,rax
  6b3fe6:	e8 51 0f e2 ff       	call   4d4f3c
  6b3feb:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  6b3fef:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  6b3ff4:	0f 84 84 01 00 00    	je     6b417e
  6b3ffa:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6b3ffe:	48 05 a8 03 00 00    	add    rax,0x3a8
  6b4004:	be 0b 00 00 00       	mov    esi,0xb
  6b4009:	48 89 c7             	mov    rdi,rax
  6b400c:	e8 6b 59 0b 00       	call   76997c
  6b4011:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6b4014:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  6b4018:	74 2d                	je     6b4047
  6b401a:	48 8b 05 a7 a4 7d 01 	mov    rax,QWORD PTR [rip+0x17da4a7]        # 1e8e4c8
  6b4021:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  6b4028:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6b402b:	89 d6                	mov    esi,edx
  6b402d:	48 89 c7             	mov    rdi,rax
  6b4030:	e8 4b fe e3 ff       	call   4f3e80
  6b4035:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6b4039:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  6b403e:	74 07                	je     6b4047
  6b4040:	b8 01 00 00 00       	mov    eax,0x1
  6b4045:	eb 05                	jmp    6b404c
  6b4047:	b8 00 00 00 00       	mov    eax,0x0
  6b404c:	84 c0                	test   al,al
  6b404e:	74 6c                	je     6b40bc
  6b4050:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6b4054:	ba 01 00 00 00       	mov    edx,0x1
  6b4059:	be 40 00 00 00       	mov    esi,0x40
  6b405e:	48 89 c7             	mov    rdi,rax
  6b4061:	e8 96 08 e3 ff       	call   4e48fc
  6b4066:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6b406a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6b406e:	48 89 c6             	mov    rsi,rax
  6b4071:	48 8b 05 50 a4 7d 01 	mov    rax,QWORD PTR [rip+0x17da450]        # 1e8e4c8
  6b4078:	48 8d b8 70 ce 12 00 	lea    rdi,[rax+0x12ce70]
  6b407f:	e8 60 28 0e 00       	call   7968e4
  6b4084:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6b4088:	ba 00 00 00 00       	mov    edx,0x0
  6b408d:	be 40 00 00 00       	mov    esi,0x40
  6b4092:	48 89 c7             	mov    rdi,rax
  6b4095:	e8 62 08 e3 ff       	call   4e48fc
  6b409a:	0f bf 4d b0          	movsx  ecx,WORD PTR [rbp-0x50]
  6b409e:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6b40a2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6b40a6:	48 89 c6             	mov    rsi,rax
  6b40a9:	48 8b 05 18 a4 7d 01 	mov    rax,QWORD PTR [rip+0x17da418]        # 1e8e4c8
  6b40b0:	48 8d b8 70 ce 12 00 	lea    rdi,[rax+0x12ce70]
  6b40b7:	e8 06 26 0e 00       	call   7966c2
  6b40bc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6b40c0:	48 05 a8 03 00 00    	add    rax,0x3a8
  6b40c6:	be 09 00 00 00       	mov    esi,0x9
  6b40cb:	48 89 c7             	mov    rdi,rax
  6b40ce:	e8 a9 58 0b 00       	call   76997c
  6b40d3:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6b40d6:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  6b40da:	74 2d                	je     6b4109
  6b40dc:	48 8b 05 e5 a3 7d 01 	mov    rax,QWORD PTR [rip+0x17da3e5]        # 1e8e4c8
  6b40e3:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  6b40ea:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6b40ed:	89 d6                	mov    esi,edx
  6b40ef:	48 89 c7             	mov    rdi,rax
  6b40f2:	e8 89 fd e3 ff       	call   4f3e80
  6b40f7:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6b40fb:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  6b4100:	74 07                	je     6b4109
  6b4102:	b8 01 00 00 00       	mov    eax,0x1
  6b4107:	eb 05                	jmp    6b410e
  6b4109:	b8 00 00 00 00       	mov    eax,0x0
  6b410e:	84 c0                	test   al,al
  6b4110:	74 6c                	je     6b417e
  6b4112:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6b4116:	ba 01 00 00 00       	mov    edx,0x1
  6b411b:	be 40 00 00 00       	mov    esi,0x40
  6b4120:	48 89 c7             	mov    rdi,rax
  6b4123:	e8 d4 07 e3 ff       	call   4e48fc
  6b4128:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6b412c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6b4130:	48 89 c6             	mov    rsi,rax
  6b4133:	48 8b 05 8e a3 7d 01 	mov    rax,QWORD PTR [rip+0x17da38e]        # 1e8e4c8
  6b413a:	48 8d b8 70 ce 12 00 	lea    rdi,[rax+0x12ce70]
  6b4141:	e8 9e 27 0e 00       	call   7968e4
  6b4146:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6b414a:	ba 00 00 00 00       	mov    edx,0x0
  6b414f:	be 40 00 00 00       	mov    esi,0x40
  6b4154:	48 89 c7             	mov    rdi,rax
  6b4157:	e8 a0 07 e3 ff       	call   4e48fc
  6b415c:	0f bf 4d b0          	movsx  ecx,WORD PTR [rbp-0x50]
  6b4160:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6b4164:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6b4168:	48 89 c6             	mov    rsi,rax
  6b416b:	48 8b 05 56 a3 7d 01 	mov    rax,QWORD PTR [rip+0x17da356]        # 1e8e4c8
  6b4172:	48 8d b8 70 ce 12 00 	lea    rdi,[rax+0x12ce70]
  6b4179:	e8 44 25 0e 00       	call   7966c2
  6b417e:	48 83 c4 58          	add    rsp,0x58
  6b4182:	5b                   	pop    rbx
  6b4183:	c9                   	leave
  6b4184:	c3                   	ret
