Static verified ELF disassembly; nearest-symbol annotations removed.

  5d7612:	55                   	push   rbp
  5d7613:	48 89 e5             	mov    rbp,rsp
  5d7616:	48 83 ec 10          	sub    rsp,0x10
  5d761a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d761e:	89 f1                	mov    ecx,esi
  5d7620:	89 d0                	mov    eax,edx
  5d7622:	88 4d f4             	mov    BYTE PTR [rbp-0xc],cl
  5d7625:	88 45 f0             	mov    BYTE PTR [rbp-0x10],al
  5d7628:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d762c:	0f b6 55 f4          	movzx  edx,BYTE PTR [rbp-0xc]
  5d7630:	88 90 40 14 00 00    	mov    BYTE PTR [rax+0x1440],dl
  5d7636:	0f b6 55 f0          	movzx  edx,BYTE PTR [rbp-0x10]
  5d763a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d763e:	89 d6                	mov    esi,edx
  5d7640:	48 89 c7             	mov    rdi,rax
  5d7643:	e8 60 ff ff ff       	call   5d75a8
  5d7648:	c9                   	leave
  5d7649:	c3                   	ret
