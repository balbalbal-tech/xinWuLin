
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000053b5bc:
  53b5bc:	55                   	push   rbp
  53b5bd:	48 89 e5             	mov    rbp,rsp
  53b5c0:	48 83 ec 20          	sub    rsp,0x20
  53b5c4:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  53b5c8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  53b5cc:	48 89 c7             	mov    rdi,rax
  53b5cf:	e8 72 ff ff ff       	call   53b546
  53b5d4:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  53b5d8:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  53b5dd:	0f 84 96 00 00 00    	je     53b679
  53b5e3:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  53b5e7:	0f b6 80 5c 01 00 00 	movzx  eax,BYTE PTR [rax+0x15c]
  53b5ee:	3c 01                	cmp    al,0x1
  53b5f0:	75 0e                	jne    53b600
  53b5f2:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  53b5f6:	0f b7 80 64 01 00 00 	movzx  eax,WORD PTR [rax+0x164]
  53b5fd:	98                   	cwde
  53b5fe:	eb 7e                	jmp    53b67e
  53b600:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  53b604:	0f b6 80 5c 01 00 00 	movzx  eax,BYTE PTR [rax+0x15c]
  53b60b:	3c 02                	cmp    al,0x2
  53b60d:	75 63                	jne    53b672
  53b60f:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  53b613:	8b 90 60 01 00 00    	mov    edx,DWORD PTR [rax+0x160]
  53b619:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  53b61d:	0f b6 80 54 01 00 00 	movzx  eax,BYTE PTR [rax+0x154]
  53b624:	0f be c0             	movsx  eax,al
  53b627:	39 c2                	cmp    edx,eax
  53b629:	7c 10                	jl     53b63b
  53b62b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  53b62f:	c7 80 60 01 00 00 01 	mov    DWORD PTR [rax+0x160],0x1
  53b636:	00 00 00 
  53b639:	eb 17                	jmp    53b652
  53b63b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  53b63f:	8b 80 60 01 00 00    	mov    eax,DWORD PTR [rax+0x160]
  53b645:	8d 50 01             	lea    edx,[rax+0x1]
  53b648:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  53b64c:	89 90 60 01 00 00    	mov    DWORD PTR [rax+0x160],edx
  53b652:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  53b656:	8b 90 60 01 00 00    	mov    edx,DWORD PTR [rax+0x160]
  53b65c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  53b660:	89 d6                	mov    esi,edx
  53b662:	48 89 c7             	mov    rdi,rax
  53b665:	e8 26 2a 01 00       	call   54e090
  53b66a:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  53b66d:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  53b670:	eb 0c                	jmp    53b67e
  53b672:	b8 00 00 00 00       	mov    eax,0x0
  53b677:	eb 05                	jmp    53b67e
  53b679:	b8 00 00 00 00       	mov    eax,0x0
  53b67e:	c9                   	leave
  53b67f:	c3                   	ret
