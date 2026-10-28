
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000059b498:
  59b498:	55                   	push   rbp
  59b499:	48 89 e5             	mov    rbp,rsp
  59b49c:	41 54                	push   r12
  59b49e:	53                   	push   rbx
  59b49f:	48 83 ec 10          	sub    rsp,0x10
  59b4a3:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  59b4a7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  59b4ab:	48 89 c7             	mov    rdi,rax
  59b4ae:	e8 59 68 00 00       	call   5a1d0c
  59b4b3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  59b4b7:	48 8b 15 0a 2c 8f 01 	mov    rdx,QWORD PTR [rip+0x18f2c0a]        # 1e8e0c8
  59b4be:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  59b4c2:	48 89 10             	mov    QWORD PTR [rax],rdx
  59b4c5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  59b4c9:	ba 0e 00 00 00       	mov    edx,0xe
  59b4ce:	be 00 00 00 00       	mov    esi,0x0
  59b4d3:	48 89 c7             	mov    rdi,rax
  59b4d6:	e8 57 04 87 00       	call   e0b932
  59b4db:	eb 1f                	jmp    59b4fc
  59b4dd:	89 d3                	mov    ebx,edx
  59b4df:	49 89 c4             	mov    r12,rax
  59b4e2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  59b4e6:	48 89 c7             	mov    rdi,rax
  59b4e9:	e8 4a 68 00 00       	call   5a1d38
  59b4ee:	4c 89 e0             	mov    rax,r12
  59b4f1:	48 63 d3             	movsxd rdx,ebx
  59b4f4:	48 89 c7             	mov    rdi,rax
  59b4f7:	e8 2c 03 eb ff       	call   44b828
  59b4fc:	48 83 c4 10          	add    rsp,0x10
  59b500:	5b                   	pop    rbx
  59b501:	41 5c                	pop    r12
  59b503:	c9                   	leave
  59b504:	c3                   	ret
