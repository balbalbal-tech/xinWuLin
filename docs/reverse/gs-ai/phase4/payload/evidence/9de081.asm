
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000009de081:
  9de081:	55                   	push   rbp
  9de082:	48 89 e5             	mov    rbp,rsp
  9de085:	48 83 ec 20          	sub    rsp,0x20
  9de089:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  9de08d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  9de091:	48 89 c7             	mov    rdi,rax
  9de094:	e8 5e 6c 5a 00       	call   f84cf7
  9de099:	85 c0                	test   eax,eax
  9de09b:	0f 9e c0             	setle  al
  9de09e:	84 c0                	test   al,al
  9de0a0:	74 0a                	je     9de0ac
  9de0a2:	b8 00 00 00 00       	mov    eax,0x0
  9de0a7:	e9 8c 00 00 00       	jmp    9de138
  9de0ac:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  9de0b0:	be 01 00 00 00       	mov    esi,0x1
  9de0b5:	48 89 c7             	mov    rdi,rax
  9de0b8:	e8 dd 75 5a 00       	call   f8569a
  9de0bd:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  9de0c1:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  9de0c4:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  9de0c8:	7f 16                	jg     9de0e0
  9de0ca:	48 8b 05 7f d1 4a 01 	mov    rax,QWORD PTR [rip+0x14ad17f]        # 1e8b250
  9de0d1:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  9de0d4:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  9de0d7:	7f 07                	jg     9de0e0
  9de0d9:	b8 00 00 00 00       	mov    eax,0x0
  9de0de:	eb 58                	jmp    9de138
  9de0e0:	48 8b 05 e1 03 4b 01 	mov    rax,QWORD PTR [rip+0x14b03e1]        # 1e8e4c8
  9de0e7:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  9de0ee:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  9de0f1:	89 d6                	mov    esi,edx
  9de0f3:	48 89 c7             	mov    rdi,rax
  9de0f6:	e8 33 d3 ad ff       	call   4bb42e
  9de0fb:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  9de0ff:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  9de104:	75 07                	jne    9de10d
  9de106:	b8 00 00 00 00       	mov    eax,0x0
  9de10b:	eb 2b                	jmp    9de138
  9de10d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  9de111:	48 05 f8 0e 00 00    	add    rax,0xef8
  9de117:	48 89 c7             	mov    rdi,rax
  9de11a:	e8 2d dd ba ff       	call   58be4c
  9de11f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  9de123:	f2 0f 10 05 4d ad a8 	movsd  xmm0,QWORD PTR [rip+0xa8ad4d]        # 1468e78
  9de12a:	00 
  9de12b:	48 89 c7             	mov    rdi,rax
  9de12e:	e8 d1 78 5a 00       	call   f85a04
  9de133:	b8 01 00 00 00       	mov    eax,0x1
  9de138:	c9                   	leave
  9de139:	c3                   	ret
