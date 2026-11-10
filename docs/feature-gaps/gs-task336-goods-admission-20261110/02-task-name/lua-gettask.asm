
fixed-hash-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e3b51d:
  e3b51d:	55                   	push   rbp
  e3b51e:	48 89 e5             	mov    rbp,rsp
  e3b521:	48 83 ec 30          	sub    rsp,0x30
  e3b525:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  e3b529:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e3b52d:	48 89 c7             	mov    rdi,rax
  e3b530:	e8 c2 97 14 00       	call   f84cf7
  e3b535:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  e3b538:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  e3b53c:	7f 16                	jg     e3b554
  e3b53e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e3b542:	48 89 c7             	mov    rdi,rax
  e3b545:	e8 68 a4 14 00       	call   f859b2
  e3b54a:	b8 01 00 00 00       	mov    eax,0x1
  e3b54f:	e9 b5 00 00 00       	jmp    e3b609
  e3b554:	83 7d e8 01          	cmp    DWORD PTR [rbp-0x18],0x1
  e3b558:	7e 17                	jle    e3b571
  e3b55a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e3b55e:	be 02 00 00 00       	mov    esi,0x2
  e3b563:	48 89 c7             	mov    rdi,rax
  e3b566:	e8 2f a1 14 00       	call   f8569a
  e3b56b:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e3b56f:	eb 0c                	jmp    e3b57d
  e3b571:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e3b575:	48 89 c7             	mov    rdi,rax
  e3b578:	e8 ed 9c ff ff       	call   e3526a
  e3b57d:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e3b580:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  e3b584:	7e 72                	jle    e3b5f8
  e3b586:	48 8b 05 3b 2f 05 01 	mov    rax,QWORD PTR [rip+0x1052f3b]        # 1e8e4c8
  e3b58d:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  e3b594:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  e3b597:	89 d6                	mov    esi,edx
  e3b599:	48 89 c7             	mov    rdi,rax
  e3b59c:	e8 9b 99 69 ff       	call   4d4f3c
  e3b5a1:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  e3b5a5:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  e3b5aa:	75 13                	jne    e3b5bf
  e3b5ac:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e3b5b0:	48 89 c7             	mov    rdi,rax
  e3b5b3:	e8 fa a3 14 00       	call   f859b2
  e3b5b8:	b8 01 00 00 00       	mov    eax,0x1
  e3b5bd:	eb 4a                	jmp    e3b609
  e3b5bf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e3b5c3:	be 01 00 00 00       	mov    esi,0x1
  e3b5c8:	48 89 c7             	mov    rdi,rax
  e3b5cb:	e8 ca a0 14 00       	call   f8569a
  e3b5d0:	f2 0f 2c d0          	cvttsd2si edx,xmm0
  e3b5d4:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  e3b5d8:	89 d6                	mov    esi,edx
  e3b5da:	48 89 c7             	mov    rdi,rax
  e3b5dd:	e8 d4 c0 6a ff       	call   4e76b6
  e3b5e2:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  e3b5e5:	f2 0f 2a 45 fc       	cvtsi2sd xmm0,DWORD PTR [rbp-0x4]
  e3b5ea:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e3b5ee:	48 89 c7             	mov    rdi,rax
  e3b5f1:	e8 0e a4 14 00       	call   f85a04
  e3b5f6:	eb 0c                	jmp    e3b604
  e3b5f8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e3b5fc:	48 89 c7             	mov    rdi,rax
  e3b5ff:	e8 ae a3 14 00       	call   f859b2
  e3b604:	b8 01 00 00 00       	mov    eax,0x1
  e3b609:	c9                   	leave
  e3b60a:	c3                   	ret
