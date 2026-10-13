
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066a298:
  66a298:	55                   	push   rbp
  66a299:	48 89 e5             	mov    rbp,rsp
  66a29c:	53                   	push   rbx
  66a29d:	48 83 ec 38          	sub    rsp,0x38
  66a2a1:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  66a2a5:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  66a2a8:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  66a2ac:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  66a2af:	48 8b 05 12 42 82 01 	mov    rax,QWORD PTR [rip+0x1824212]        # 1e8e4c8
  66a2b6:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a2bd:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66a2c0:	89 d6                	mov    esi,edx
  66a2c2:	48 89 c7             	mov    rdi,rax
  66a2c5:	e8 72 ac e6 ff       	call   4d4f3c
  66a2ca:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66a2ce:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  66a2d3:	74 4a                	je     66a31f
  66a2d5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  66a2d9:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66a2dd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66a2e1:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  66a2e4:	0f b7 d0             	movzx  edx,ax
  66a2e7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66a2eb:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  66a2ee:	c1 e8 10             	shr    eax,0x10
  66a2f1:	0f b7 c0             	movzx  eax,ax
  66a2f4:	89 c6                	mov    esi,eax
  66a2f6:	83 e6 0f             	and    esi,0xf
  66a2f9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66a2fd:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  66a300:	c1 e8 14             	shr    eax,0x14
  66a303:	0f b7 c0             	movzx  eax,ax
  66a306:	89 c3                	mov    ebx,eax
  66a308:	83 e3 0f             	and    ebx,0xf
  66a30b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66a30f:	89 d1                	mov    ecx,edx
  66a311:	89 f2                	mov    edx,esi
  66a313:	89 de                	mov    esi,ebx
  66a315:	48 89 c7             	mov    rdi,rax
  66a318:	e8 2f c6 e7 ff       	call   4e694c
  66a31d:	eb 01                	jmp    66a320
  66a31f:	90                   	nop
  66a320:	48 83 c4 38          	add    rsp,0x38
  66a324:	5b                   	pop    rbx
  66a325:	c9                   	leave
  66a326:	c3                   	ret
