
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000616f54:
  616f54:	55                   	push   rbp
  616f55:	48 89 e5             	mov    rbp,rsp
  616f58:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  616f5c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  616f60:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  616f67:	c9                   	leave
  616f68:	c3                   	ret
  616f69:	90                   	nop
  616f6a:	55                   	push   rbp
  616f6b:	48 89 e5             	mov    rbp,rsp
  616f6e:	48 83 ec 10          	sub    rsp,0x10
  616f72:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  616f76:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  616f7a:	48 89 c7             	mov    rdi,rax
  616f7d:	e8 9c 12 00 00       	call   61821e
  616f82:	c9                   	leave
  616f83:	c3                   	ret
  616f84:	55                   	push   rbp
  616f85:	48 89 e5             	mov    rbp,rsp
  616f88:	41 54                	push   r12
  616f8a:	53                   	push   rbx
  616f8b:	48 83 ec 10          	sub    rsp,0x10
  616f8f:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  616f93:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  616f97:	48 89 c7             	mov    rdi,rax
  616f9a:	e8 27 13 00 00       	call   6182c6
  616f9f:	48 89 c2             	mov    rdx,rax
  616fa2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  616fa6:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  616faa:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  616fae:	48 8b 00             	mov    rax,QWORD PTR [rax]
  616fb1:	48 89 ce             	mov    rsi,rcx
  616fb4:	48 89 c7             	mov    rdi,rax
  616fb7:	e8 18 13 00 00       	call   6182d4
  616fbc:	eb 1f                	jmp    616fdd
  616fbe:	89 d3                	mov    ebx,edx
  616fc0:	49 89 c4             	mov    r12,rax
  616fc3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  616fc7:	48 89 c7             	mov    rdi,rax
  616fca:	e8 69 12 00 00       	call   618238
  616fcf:	4c 89 e0             	mov    rax,r12
  616fd2:	48 63 d3             	movsxd rdx,ebx
  616fd5:	48 89 c7             	mov    rdi,rax
  616fd8:	e8 4b 48 e3 ff       	call   44b828
  616fdd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  616fe1:	48 89 c7             	mov    rdi,rax
  616fe4:	e8 4f 12 00 00       	call   618238
  616fe9:	48 83 c4 10          	add    rsp,0x10
  616fed:	5b                   	pop    rbx
  616fee:	41 5c                	pop    r12
  616ff0:	c9                   	leave
  616ff1:	c3                   	ret
  616ff2:	55                   	push   rbp
  616ff3:	48 89 e5             	mov    rbp,rsp
  616ff6:	48 83 ec 10          	sub    rsp,0x10
  616ffa:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  616ffe:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  617002:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  617006:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  61700a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61700e:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  617012:	48 39 c2             	cmp    rdx,rax
  617015:	74 31                	je     617048
  617017:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61701b:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  61701f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  617023:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  617027:	48 89 ce             	mov    rsi,rcx
  61702a:	48 89 c7             	mov    rdi,rax
  61702d:	e8 cc 12 00 00       	call   6182fe
  617032:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  617036:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  61703a:	48 8d 50 18          	lea    rdx,[rax+0x18]
  61703e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  617042:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  617046:	eb 22                	jmp    61706a
  617048:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61704c:	48 89 c7             	mov    rdi,rax
  61704f:	e8 2a 16 00 00       	call   61867e
  617054:	48 89 c1             	mov    rcx,rax
  617057:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  61705b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61705f:	48 89 ce             	mov    rsi,rcx
  617062:	48 89 c7             	mov    rdi,rax
  617065:	e8 de 12 00 00       	call   618348
  61706a:	c9                   	leave
  61706b:	c3                   	ret
  61706c:	55                   	push   rbp
  61706d:	48 89 e5             	mov    rbp,rsp
  617070:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  617074:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  617078:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  61707c:	48 89 c2             	mov    rdx,rax
  61707f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  617083:	48 8b 00             	mov    rax,QWORD PTR [rax]
  617086:	48 89 d1             	mov    rcx,rdx
  617089:	48 29 c1             	sub    rcx,rax
  61708c:	48 89 c8             	mov    rax,rcx
  61708f:	48 89 c2             	mov    rdx,rax
  617092:	48 c1 fa 03          	sar    rdx,0x3
  617096:	48 b8 ab aa aa aa aa 	movabs rax,0xaaaaaaaaaaaaaaab
  61709d:	aa aa aa 
  6170a0:	48 0f af c2          	imul   rax,rdx
  6170a4:	c9                   	leave
  6170a5:	c3                   	ret
  6170a6:	55                   	push   rbp
  6170a7:	48 89 e5             	mov    rbp,rsp
  6170aa:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6170ae:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  6170b2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6170b6:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  6170b9:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  6170bd:	48 89 d0             	mov    rax,rdx
  6170c0:	48 01 c0             	add    rax,rax
  6170c3:	48 01 d0             	add    rax,rdx
  6170c6:	48 c1 e0 03          	shl    rax,0x3
  6170ca:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6170ce:	c9                   	leave
  6170cf:	c3                   	ret
  6170d0:	55                   	push   rbp
  6170d1:	48 89 e5             	mov    rbp,rsp
  6170d4:	48 83 ec 10          	sub    rsp,0x10
  6170d8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6170dc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6170e0:	48 89 c7             	mov    rdi,rax
  6170e3:	e8 c0 15 00 00       	call   6186a8
  6170e8:	c9                   	leave
  6170e9:	c3                   	ret
  6170ea:	55                   	push   rbp
  6170eb:	48 89 e5             	mov    rbp,rsp
  6170ee:	48 83 ec 10          	sub    rsp,0x10
  6170f2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6170f6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6170fa:	48 89 c7             	mov    rdi,rax
  6170fd:	e8 d2 15 00 00       	call   6186d4
  617102:	c9                   	leave
  617103:	c3                   	ret
  617104:	55                   	push   rbp
  617105:	48 89 e5             	mov    rbp,rsp
  617108:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61710c:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  617110:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  617114:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  617117:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  61711b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  61711e:	48 39 c2             	cmp    rdx,rax
  617121:	0f 95 c0             	setne  al
  617124:	c9                   	leave
  617125:	c3                   	ret
  617126:	55                   	push   rbp
  617127:	48 89 e5             	mov    rbp,rsp
  61712a:	48 83 ec 20          	sub    rsp,0x20
  61712e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  617132:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  617135:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  617139:	48 8b 00             	mov    rax,QWORD PTR [rax]
  61713c:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  617140:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  617144:	48 8b 00             	mov    rax,QWORD PTR [rax]
  617147:	48 89 c7             	mov    rdi,rax
  61714a:	e8 49 4d e3 ff       	call   44be98
  61714f:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  617153:	48 89 02             	mov    QWORD PTR [rdx],rax
  617156:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  61715a:	c9                   	leave
  61715b:	c3                   	ret
  61715c:	55                   	push   rbp
  61715d:	48 89 e5             	mov    rbp,rsp
  617160:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  617164:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  617168:	48 8b 00             	mov    rax,QWORD PTR [rax]
  61716b:	48 83 c0 20          	add    rax,0x20
  61716f:	c9                   	leave
  617170:	c3                   	ret
