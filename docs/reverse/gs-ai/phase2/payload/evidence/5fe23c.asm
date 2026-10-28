
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005fe23c:
  5fe23c:	55                   	push   rbp
  5fe23d:	48 89 e5             	mov    rbp,rsp
  5fe240:	53                   	push   rbx
  5fe241:	48 89 7d f0          	mov    QWORD PTR [rbp-0x10],rdi
  5fe245:	48 89 75 e8          	mov    QWORD PTR [rbp-0x18],rsi
  5fe249:	48 89 55 e0          	mov    QWORD PTR [rbp-0x20],rdx
  5fe24d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5fe251:	8b 10                	mov    edx,DWORD PTR [rax]
  5fe253:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5fe257:	89 10                	mov    DWORD PTR [rax],edx
  5fe259:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5fe25d:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  5fe261:	48 83 c0 04          	add    rax,0x4
  5fe265:	48 89 d3             	mov    rbx,rdx
  5fe268:	41 b8 6c 01 00 00    	mov    r8d,0x16c
  5fe26e:	48 89 c2             	mov    rdx,rax
  5fe271:	83 e2 04             	and    edx,0x4
  5fe274:	48 85 d2             	test   rdx,rdx
  5fe277:	74 10                	je     5fe289
  5fe279:	8b 13                	mov    edx,DWORD PTR [rbx]
  5fe27b:	89 10                	mov    DWORD PTR [rax],edx
  5fe27d:	48 83 c0 04          	add    rax,0x4
  5fe281:	48 83 c3 04          	add    rbx,0x4
  5fe285:	41 83 e8 04          	sub    r8d,0x4
  5fe289:	44 89 c2             	mov    edx,r8d
  5fe28c:	c1 ea 03             	shr    edx,0x3
  5fe28f:	89 d2                	mov    edx,edx
  5fe291:	48 89 c7             	mov    rdi,rax
  5fe294:	48 89 de             	mov    rsi,rbx
  5fe297:	48 89 d1             	mov    rcx,rdx
  5fe29a:	f3 48 a5             	rep movs QWORD PTR es:[rdi],QWORD PTR ds:[rsi]
  5fe29d:	48 89 f3             	mov    rbx,rsi
  5fe2a0:	48 89 f8             	mov    rax,rdi
  5fe2a3:	ba 00 00 00 00       	mov    edx,0x0
  5fe2a8:	44 89 c1             	mov    ecx,r8d
  5fe2ab:	83 e1 04             	and    ecx,0x4
  5fe2ae:	85 c9                	test   ecx,ecx
  5fe2b0:	74 08                	je     5fe2ba
  5fe2b2:	8b 0b                	mov    ecx,DWORD PTR [rbx]
  5fe2b4:	89 08                	mov    DWORD PTR [rax],ecx
  5fe2b6:	48 83 c2 04          	add    rdx,0x4
  5fe2ba:	44 89 c1             	mov    ecx,r8d
  5fe2bd:	83 e1 02             	and    ecx,0x2
  5fe2c0:	85 c9                	test   ecx,ecx
  5fe2c2:	74 0c                	je     5fe2d0
  5fe2c4:	0f b7 0c 13          	movzx  ecx,WORD PTR [rbx+rdx*1]
  5fe2c8:	66 89 0c 10          	mov    WORD PTR [rax+rdx*1],cx
  5fe2cc:	48 83 c2 02          	add    rdx,0x2
  5fe2d0:	44 89 c1             	mov    ecx,r8d
  5fe2d3:	83 e1 01             	and    ecx,0x1
  5fe2d6:	85 c9                	test   ecx,ecx
  5fe2d8:	74 07                	je     5fe2e1
  5fe2da:	0f b6 0c 13          	movzx  ecx,BYTE PTR [rbx+rdx*1]
  5fe2de:	88 0c 10             	mov    BYTE PTR [rax+rdx*1],cl
  5fe2e1:	5b                   	pop    rbx
  5fe2e2:	c9                   	leave
  5fe2e3:	c3                   	ret
