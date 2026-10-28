
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000058b248:
  58b248:	55                   	push   rbp
  58b249:	48 89 e5             	mov    rbp,rsp
  58b24c:	48 83 ec 10          	sub    rsp,0x10
  58b250:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  58b254:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  58b257:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  58b25b:	78 45                	js     58b2a2
  58b25d:	83 7d f4 17          	cmp    DWORD PTR [rbp-0xc],0x17
  58b261:	7f 3f                	jg     58b2a2
  58b263:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58b267:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  58b26e:	48 85 c0             	test   rax,rax
  58b271:	74 2f                	je     58b2a2
  58b273:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  58b276:	89 c6                	mov    esi,eax
  58b278:	48 8b 05 49 32 90 01 	mov    rax,QWORD PTR [rip+0x1903249]        # 1e8e4c8
  58b27f:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  58b286:	e8 63 7c f6 ff       	call   4f2eee
  58b28b:	48 89 c1             	mov    rcx,rax
  58b28e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58b292:	ba 00 00 00 00       	mov    edx,0x0
  58b297:	48 89 ce             	mov    rsi,rcx
  58b29a:	48 89 c7             	mov    rdi,rax
  58b29d:	e8 1a ff ff ff       	call   58b1bc
  58b2a2:	c9                   	leave
  58b2a3:	c3                   	ret
