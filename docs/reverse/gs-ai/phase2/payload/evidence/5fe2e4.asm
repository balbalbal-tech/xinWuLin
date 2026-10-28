
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005fe2e4:
  5fe2e4:	55                   	push   rbp
  5fe2e5:	48 89 e5             	mov    rbp,rsp
  5fe2e8:	53                   	push   rbx
  5fe2e9:	48 89 7d f0          	mov    QWORD PTR [rbp-0x10],rdi
  5fe2ed:	48 89 75 e8          	mov    QWORD PTR [rbp-0x18],rsi
  5fe2f1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5fe2f5:	8b 10                	mov    edx,DWORD PTR [rax]
  5fe2f7:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5fe2fb:	89 10                	mov    DWORD PTR [rax],edx
  5fe2fd:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5fe301:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  5fe305:	48 83 c0 04          	add    rax,0x4
  5fe309:	48 8d 5a 04          	lea    rbx,[rdx+0x4]
  5fe30d:	41 b8 6c 01 00 00    	mov    r8d,0x16c
  5fe313:	48 89 c2             	mov    rdx,rax
  5fe316:	83 e2 04             	and    edx,0x4
  5fe319:	48 85 d2             	test   rdx,rdx
  5fe31c:	74 10                	je     5fe32e
  5fe31e:	8b 13                	mov    edx,DWORD PTR [rbx]
  5fe320:	89 10                	mov    DWORD PTR [rax],edx
  5fe322:	48 83 c0 04          	add    rax,0x4
  5fe326:	48 83 c3 04          	add    rbx,0x4
  5fe32a:	41 83 e8 04          	sub    r8d,0x4
  5fe32e:	44 89 c2             	mov    edx,r8d
  5fe331:	c1 ea 03             	shr    edx,0x3
  5fe334:	89 d2                	mov    edx,edx
  5fe336:	48 89 c7             	mov    rdi,rax
  5fe339:	48 89 de             	mov    rsi,rbx
  5fe33c:	48 89 d1             	mov    rcx,rdx
  5fe33f:	f3 48 a5             	rep movs QWORD PTR es:[rdi],QWORD PTR ds:[rsi]
  5fe342:	48 89 f3             	mov    rbx,rsi
  5fe345:	48 89 f8             	mov    rax,rdi
  5fe348:	ba 00 00 00 00       	mov    edx,0x0
  5fe34d:	44 89 c1             	mov    ecx,r8d
  5fe350:	83 e1 04             	and    ecx,0x4
  5fe353:	85 c9                	test   ecx,ecx
  5fe355:	74 08                	je     5fe35f
  5fe357:	8b 0b                	mov    ecx,DWORD PTR [rbx]
  5fe359:	89 08                	mov    DWORD PTR [rax],ecx
  5fe35b:	48 83 c2 04          	add    rdx,0x4
  5fe35f:	44 89 c1             	mov    ecx,r8d
  5fe362:	83 e1 02             	and    ecx,0x2
  5fe365:	85 c9                	test   ecx,ecx
  5fe367:	74 0c                	je     5fe375
  5fe369:	0f b7 0c 13          	movzx  ecx,WORD PTR [rbx+rdx*1]
  5fe36d:	66 89 0c 10          	mov    WORD PTR [rax+rdx*1],cx
  5fe371:	48 83 c2 02          	add    rdx,0x2
  5fe375:	44 89 c1             	mov    ecx,r8d
  5fe378:	83 e1 01             	and    ecx,0x1
  5fe37b:	85 c9                	test   ecx,ecx
  5fe37d:	74 07                	je     5fe386
  5fe37f:	0f b6 0c 13          	movzx  ecx,BYTE PTR [rbx+rdx*1]
  5fe383:	88 0c 10             	mov    BYTE PTR [rax+rdx*1],cl
  5fe386:	5b                   	pop    rbx
  5fe387:	c9                   	leave
  5fe388:	c3                   	ret
