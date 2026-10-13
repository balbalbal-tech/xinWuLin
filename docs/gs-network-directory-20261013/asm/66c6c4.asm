
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066c6c4:
  66c6c4:	55                   	push   rbp
  66c6c5:	48 89 e5             	mov    rbp,rsp
  66c6c8:	53                   	push   rbx
  66c6c9:	48 83 ec 58          	sub    rsp,0x58
  66c6cd:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  66c6d1:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  66c6d4:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  66c6d8:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  66c6db:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  66c6e2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  66c6e6:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  66c6ea:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  66c6f1:	00 
  66c6f2:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  66c6f9:	00 
  66c6fa:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  66c6ff:	0f 84 88 00 00 00    	je     66c78d
  66c705:	48 8b 05 bc 1d 82 01 	mov    rax,QWORD PTR [rip+0x1821dbc]        # 1e8e4c8
  66c70c:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66c713:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  66c716:	89 d6                	mov    esi,edx
  66c718:	48 89 c7             	mov    rdi,rax
  66c71b:	e8 1c 88 e6 ff       	call   4d4f3c
  66c720:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66c724:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  66c729:	74 65                	je     66c790
  66c72b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66c72f:	48 89 c7             	mov    rdi,rax
  66c732:	e8 1b 6d e7 ff       	call   4e3452
  66c737:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66c73b:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  66c740:	74 51                	je     66c793
  66c742:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66c746:	48 8d 58 01          	lea    rbx,[rax+0x1]
  66c74a:	48 8d 3d c7 e1 d3 00 	lea    rdi,[rip+0xd3e1c7]        # 13aa918
  66c751:	e8 b5 a0 8e 00       	call   f5680b
  66c756:	89 c2                	mov    edx,eax
  66c758:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66c75c:	48 89 1c 24          	mov    QWORD PTR [rsp],rbx
  66c760:	4c 8d 0d c9 ee d3 00 	lea    r9,[rip+0xd3eec9]        # 13ab630
  66c767:	41 b8 00 00 00 00    	mov    r8d,0x0
  66c76d:	48 8d 0d be ee d3 00 	lea    rcx,[rip+0xd3eebe]        # 13ab632
  66c774:	48 89 c6             	mov    rsi,rax
  66c777:	48 8b 05 6a 02 82 01 	mov    rax,QWORD PTR [rip+0x182026a]        # 1e8c9e8
  66c77e:	48 89 c7             	mov    rdi,rax
  66c781:	b8 00 00 00 00       	mov    eax,0x0
  66c786:	e8 af 5a e4 ff       	call   4b223a
  66c78b:	eb 07                	jmp    66c794
  66c78d:	90                   	nop
  66c78e:	eb 04                	jmp    66c794
  66c790:	90                   	nop
  66c791:	eb 01                	jmp    66c794
  66c793:	90                   	nop
  66c794:	48 83 c4 58          	add    rsp,0x58
  66c798:	5b                   	pop    rbx
  66c799:	c9                   	leave
  66c79a:	c3                   	ret
