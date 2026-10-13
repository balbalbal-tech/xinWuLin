
/workspace/scratch/82170c2f696a/gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004bf784:
  4bf784:	55                   	push   rbp
  4bf785:	48 89 e5             	mov    rbp,rsp
  4bf788:	41 54                	push   r12
  4bf78a:	53                   	push   rbx
  4bf78b:	48 83 ec 10          	sub    rsp,0x10
  4bf78f:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4bf793:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4bf797:	48 89 c7             	mov    rdi,rax
  4bf79a:	e8 35 ad 58 00       	call   a4a4d4
  4bf79f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4bf7a3:	48 83 c0 38          	add    rax,0x38
  4bf7a7:	48 89 c7             	mov    rdi,rax
  4bf7aa:	e8 21 a7 24 00       	call   709ed0
  4bf7af:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4bf7b3:	48 05 50 29 00 00    	add    rax,0x2950
  4bf7b9:	48 89 c7             	mov    rdi,rax
  4bf7bc:	e8 23 8c 18 00       	call   6483e4
  4bf7c1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4bf7c5:	48 05 24 34 00 00    	add    rax,0x3424
  4bf7cb:	48 89 c7             	mov    rdi,rax
  4bf7ce:	e8 59 e6 27 00       	call   73de2c
  4bf7d3:	eb 3c                	jmp    4bf811
  4bf7d5:	89 d3                	mov    ebx,edx
  4bf7d7:	49 89 c4             	mov    r12,rax
  4bf7da:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4bf7de:	48 83 c0 38          	add    rax,0x38
  4bf7e2:	48 89 c7             	mov    rdi,rax
  4bf7e5:	e8 56 f6 24 00       	call   70ee40
  4bf7ea:	4c 89 e0             	mov    rax,r12
  4bf7ed:	48 63 d3             	movsxd rdx,ebx
  4bf7f0:	eb 00                	jmp    4bf7f2
  4bf7f2:	89 d3                	mov    ebx,edx
  4bf7f4:	49 89 c4             	mov    r12,rax
  4bf7f7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4bf7fb:	48 89 c7             	mov    rdi,rax
  4bf7fe:	e8 5d f8 ff ff       	call   4bf060
  4bf803:	4c 89 e0             	mov    rax,r12
  4bf806:	48 63 d3             	movsxd rdx,ebx
  4bf809:	48 89 c7             	mov    rdi,rax
  4bf80c:	e8 17 c0 f8 ff       	call   44b828
  4bf811:	48 83 c4 10          	add    rsp,0x10
  4bf815:	5b                   	pop    rbx
  4bf816:	41 5c                	pop    r12
  4bf818:	c9                   	leave
  4bf819:	c3                   	ret
