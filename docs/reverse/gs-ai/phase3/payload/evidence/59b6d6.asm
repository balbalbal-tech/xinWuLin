
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000059b6d6:
  59b6d6:	55                   	push   rbp
  59b6d7:	48 89 e5             	mov    rbp,rsp
  59b6da:	41 54                	push   r12
  59b6dc:	53                   	push   rbx
  59b6dd:	48 83 ec 10          	sub    rsp,0x10
  59b6e1:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  59b6e5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  59b6e9:	48 89 c7             	mov    rdi,rax
  59b6ec:	e8 1b 66 00 00       	call   5a1d0c
  59b6f1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  59b6f5:	48 8b 15 7c 26 8f 01 	mov    rdx,QWORD PTR [rip+0x18f267c]        # 1e8dd78
  59b6fc:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  59b700:	48 89 10             	mov    QWORD PTR [rax],rdx
  59b703:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  59b707:	ba 0f 00 00 00       	mov    edx,0xf
  59b70c:	be 00 00 00 00       	mov    esi,0x0
  59b711:	48 89 c7             	mov    rdi,rax
  59b714:	e8 19 02 87 00       	call   e0b932
  59b719:	eb 1f                	jmp    59b73a
  59b71b:	89 d3                	mov    ebx,edx
  59b71d:	49 89 c4             	mov    r12,rax
  59b720:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  59b724:	48 89 c7             	mov    rdi,rax
  59b727:	e8 0c 66 00 00       	call   5a1d38
  59b72c:	4c 89 e0             	mov    rax,r12
  59b72f:	48 63 d3             	movsxd rdx,ebx
  59b732:	48 89 c7             	mov    rdi,rax
  59b735:	e8 ee 00 eb ff       	call   44b828
  59b73a:	48 83 c4 10          	add    rsp,0x10
  59b73e:	5b                   	pop    rbx
  59b73f:	41 5c                	pop    r12
  59b741:	c9                   	leave
  59b742:	c3                   	ret
