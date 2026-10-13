
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066923a:
  66923a:	55                   	push   rbp
  66923b:	48 89 e5             	mov    rbp,rsp
  66923e:	48 83 ec 30          	sub    rsp,0x30
  669242:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  669246:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  669249:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  66924d:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  669250:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  669254:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  669258:	48 8b 05 69 52 82 01 	mov    rax,QWORD PTR [rip+0x1825269]        # 1e8e4c8
  66925f:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  669266:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  669269:	89 d6                	mov    esi,edx
  66926b:	48 89 c7             	mov    rdi,rax
  66926e:	e8 c9 bc e6 ff       	call   4d4f3c
  669273:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  669277:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  66927c:	74 4d                	je     6692cb
  66927e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  669282:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  669286:	84 c0                	test   al,al
  669288:	75 1c                	jne    6692a6
  66928a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66928e:	48 89 c6             	mov    rsi,rax
  669291:	48 8b 05 30 52 82 01 	mov    rax,QWORD PTR [rip+0x1825230]        # 1e8e4c8
  669298:	48 8d b8 68 ea 12 00 	lea    rdi,[rax+0x12ea68]
  66929f:	e8 fc 17 5a 00       	call   c0aaa0
  6692a4:	eb 25                	jmp    6692cb
  6692a6:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6692aa:	0f b7 40 02          	movzx  eax,WORD PTR [rax+0x2]
  6692ae:	0f bf d0             	movsx  edx,ax
  6692b1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6692b5:	48 89 c6             	mov    rsi,rax
  6692b8:	48 8b 05 09 52 82 01 	mov    rax,QWORD PTR [rip+0x1825209]        # 1e8e4c8
  6692bf:	48 8d b8 68 ea 12 00 	lea    rdi,[rax+0x12ea68]
  6692c6:	e8 21 18 5a 00       	call   c0aaec
  6692cb:	c9                   	leave
  6692cc:	c3                   	ret
