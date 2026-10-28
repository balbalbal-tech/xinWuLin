
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004d492a:
  4d492a:	55                   	push   rbp
  4d492b:	48 89 e5             	mov    rbp,rsp
  4d492e:	48 83 ec 10          	sub    rsp,0x10
  4d4932:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d4936:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d493a:	be 05 00 00 00       	mov    esi,0x5
  4d493f:	48 89 c7             	mov    rdi,rax
  4d4942:	e8 bf ff ff ff       	call   4d4906
  4d4947:	85 c0                	test   eax,eax
  4d4949:	75 15                	jne    4d4960
  4d494b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d494f:	be 06 00 00 00       	mov    esi,0x6
  4d4954:	48 89 c7             	mov    rdi,rax
  4d4957:	e8 aa ff ff ff       	call   4d4906
  4d495c:	85 c0                	test   eax,eax
  4d495e:	74 07                	je     4d4967
  4d4960:	b8 01 00 00 00       	mov    eax,0x1
  4d4965:	eb 05                	jmp    4d496c
  4d4967:	b8 00 00 00 00       	mov    eax,0x0
  4d496c:	0f b6 c0             	movzx  eax,al
  4d496f:	c9                   	leave
  4d4970:	c3                   	ret
