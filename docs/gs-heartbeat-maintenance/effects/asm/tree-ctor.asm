
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000619428:
  619428:	55                   	push   rbp
  619429:	48 89 e5             	mov    rbp,rsp
  61942c:	41 54                	push   r12
  61942e:	53                   	push   rbx
  61942f:	48 83 ec 10          	sub    rsp,0x10
  619433:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  619437:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61943b:	48 89 c7             	mov    rdi,rax
  61943e:	e8 85 22 00 00       	call   61b6c8
  619443:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  619447:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  61944e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  619452:	48 c7 40 10 00 00 00 	mov    QWORD PTR [rax+0x10],0x0
  619459:	00 
  61945a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61945e:	48 c7 40 18 00 00 00 	mov    QWORD PTR [rax+0x18],0x0
  619465:	00 
  619466:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61946a:	48 c7 40 20 00 00 00 	mov    QWORD PTR [rax+0x20],0x0
  619471:	00 
  619472:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  619476:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  61947d:	00 
  61947e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  619482:	48 89 c7             	mov    rdi,rax
  619485:	e8 58 22 00 00       	call   61b6e2
  61948a:	eb 1f                	jmp    6194ab
  61948c:	89 d3                	mov    ebx,edx
  61948e:	49 89 c4             	mov    r12,rax
  619491:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  619495:	48 89 c7             	mov    rdi,rax
  619498:	e8 d7 e4 ff ff       	call   617974
  61949d:	4c 89 e0             	mov    rax,r12
  6194a0:	48 63 d3             	movsxd rdx,ebx
  6194a3:	48 89 c7             	mov    rdi,rax
  6194a6:	e8 7d 23 e3 ff       	call   44b828
  6194ab:	48 83 c4 10          	add    rsp,0x10
  6194af:	5b                   	pop    rbx
  6194b0:	41 5c                	pop    r12
  6194b2:	c9                   	leave
  6194b3:	c3                   	ret
