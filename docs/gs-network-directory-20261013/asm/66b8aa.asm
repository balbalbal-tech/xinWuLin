
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066b8aa:
  66b8aa:	55                   	push   rbp
  66b8ab:	48 89 e5             	mov    rbp,rsp
  66b8ae:	53                   	push   rbx
  66b8af:	48 83 ec 48          	sub    rsp,0x48
  66b8b3:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  66b8b7:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  66b8ba:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  66b8be:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  66b8c1:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  66b8c4:	83 f8 04             	cmp    eax,0x4
  66b8c7:	76 77                	jbe    66b940
  66b8c9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  66b8cd:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66b8d1:	48 8b 05 f0 2b 82 01 	mov    rax,QWORD PTR [rip+0x1822bf0]        # 1e8e4c8
  66b8d8:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66b8df:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66b8e2:	89 d6                	mov    esi,edx
  66b8e4:	48 89 c7             	mov    rdi,rax
  66b8e7:	e8 50 96 e6 ff       	call   4d4f3c
  66b8ec:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66b8f0:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  66b8f5:	74 4a                	je     66b941
  66b8f7:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66b8fb:	8b 58 01             	mov    ebx,DWORD PTR [rax+0x1]
  66b8fe:	48 8d 3d 33 fc d3 00 	lea    rdi,[rip+0xd3fc33]        # 13ab538
  66b905:	e8 01 af 8e 00       	call   f5680b
  66b90a:	89 c2                	mov    edx,eax
  66b90c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66b910:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  66b913:	4c 8d 0d c9 ef d3 00 	lea    r9,[rip+0xd3efc9]        # 13aa8e3
  66b91a:	41 b8 00 00 00 00    	mov    r8d,0x0
  66b920:	48 8d 0d 30 fc d3 00 	lea    rcx,[rip+0xd3fc30]        # 13ab557
  66b927:	48 89 c6             	mov    rsi,rax
  66b92a:	48 8b 05 b7 10 82 01 	mov    rax,QWORD PTR [rip+0x18210b7]        # 1e8c9e8
  66b931:	48 89 c7             	mov    rdi,rax
  66b934:	b8 00 00 00 00       	mov    eax,0x0
  66b939:	e8 fc 68 e4 ff       	call   4b223a
  66b93e:	eb 01                	jmp    66b941
  66b940:	90                   	nop
  66b941:	48 83 c4 48          	add    rsp,0x48
  66b945:	5b                   	pop    rbx
  66b946:	c9                   	leave
  66b947:	c3                   	ret
