
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066a434:
  66a434:	55                   	push   rbp
  66a435:	48 89 e5             	mov    rbp,rsp
  66a438:	41 54                	push   r12
  66a43a:	53                   	push   rbx
  66a43b:	48 83 ec 30          	sub    rsp,0x30
  66a43f:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  66a443:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  66a446:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  66a44a:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  66a44d:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  66a450:	48 63 d8             	movsxd rbx,eax
  66a453:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66a456:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  66a45a:	89 d6                	mov    esi,edx
  66a45c:	48 89 c7             	mov    rdi,rax
  66a45f:	e8 ac 49 21 00       	call   87ee10
  66a464:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  66a468:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  66a46c:	48 89 da             	mov    rdx,rbx
  66a46f:	48 89 ce             	mov    rsi,rcx
  66a472:	48 89 c7             	mov    rdi,rax
  66a475:	e8 b6 49 21 00       	call   87ee30
  66a47a:	eb 1f                	jmp    66a49b
  66a47c:	89 d3                	mov    ebx,edx
  66a47e:	49 89 c4             	mov    r12,rax
  66a481:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  66a485:	48 89 c7             	mov    rdi,rax
  66a488:	e8 99 49 21 00       	call   87ee26
  66a48d:	4c 89 e0             	mov    rax,r12
  66a490:	48 63 d3             	movsxd rdx,ebx
  66a493:	48 89 c7             	mov    rdi,rax
  66a496:	e8 8d 13 de ff       	call   44b828
  66a49b:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  66a49f:	48 89 c7             	mov    rdi,rax
  66a4a2:	e8 7f 49 21 00       	call   87ee26
  66a4a7:	48 83 c4 30          	add    rsp,0x30
  66a4ab:	5b                   	pop    rbx
  66a4ac:	41 5c                	pop    r12
  66a4ae:	c9                   	leave
  66a4af:	c3                   	ret
