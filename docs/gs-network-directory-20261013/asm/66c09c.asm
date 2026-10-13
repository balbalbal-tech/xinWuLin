
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066c09c:
  66c09c:	55                   	push   rbp
  66c09d:	48 89 e5             	mov    rbp,rsp
  66c0a0:	41 54                	push   r12
  66c0a2:	53                   	push   rbx
  66c0a3:	48 83 ec 30          	sub    rsp,0x30
  66c0a7:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  66c0ab:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  66c0ae:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  66c0b2:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  66c0b5:	48 8b 05 0c 24 82 01 	mov    rax,QWORD PTR [rip+0x182240c]        # 1e8e4c8
  66c0bc:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66c0c3:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66c0c6:	89 d6                	mov    esi,edx
  66c0c8:	48 89 c7             	mov    rdi,rax
  66c0cb:	e8 6c 8e e6 ff       	call   4d4f3c
  66c0d0:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66c0d4:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  66c0d9:	74 21                	je     66c0fc
  66c0db:	44 8b 65 c4          	mov    r12d,DWORD PTR [rbp-0x3c]
  66c0df:	e8 f0 e2 e4 ff       	call   4ba3d4
  66c0e4:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  66c0e8:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  66c0ec:	44 89 e1             	mov    ecx,r12d
  66c0ef:	48 89 de             	mov    rsi,rbx
  66c0f2:	48 89 c7             	mov    rdi,rax
  66c0f5:	e8 54 2b 63 00       	call   c9ec4e
  66c0fa:	eb 01                	jmp    66c0fd
  66c0fc:	90                   	nop
  66c0fd:	48 83 c4 30          	add    rsp,0x30
  66c101:	5b                   	pop    rbx
  66c102:	41 5c                	pop    r12
  66c104:	c9                   	leave
  66c105:	c3                   	ret
