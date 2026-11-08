Static verified ELF disassembly; nearest-symbol annotations removed.

  6dced2:	55                   	push   rbp
  6dced3:	48 89 e5             	mov    rbp,rsp
  6dced6:	41 54                	push   r12
  6dced8:	53                   	push   rbx
  6dced9:	48 83 ec 40          	sub    rsp,0x40
  6dcedd:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  6dcee1:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6dcee5:	48 89 c7             	mov    rdi,rax
  6dcee8:	e8 db b6 ff ff       	call   6d85c8
  6dceed:	eb 13                	jmp    6dcf02
  6dceef:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  6dcef3:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6dcef7:	48 89 d6             	mov    rsi,rdx
  6dcefa:	48 89 c7             	mov    rdi,rax
  6dcefd:	e8 56 00 00 00       	call   6dcf58
  6dcf02:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6dcf06:	48 8d 50 38          	lea    rdx,[rax+0x38]
  6dcf0a:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6dcf0e:	48 89 c6             	mov    rsi,rax
  6dcf11:	48 89 d7             	mov    rdi,rdx
  6dcf14:	e8 7b 2a 01 00       	call   6ef994
  6dcf19:	85 c0                	test   eax,eax
  6dcf1b:	0f 95 c0             	setne  al
  6dcf1e:	84 c0                	test   al,al
  6dcf20:	75 cd                	jne    6dceef
  6dcf22:	eb 1f                	jmp    6dcf43
  6dcf24:	89 d3                	mov    ebx,edx
  6dcf26:	49 89 c4             	mov    r12,rax
  6dcf29:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6dcf2d:	48 89 c7             	mov    rdi,rax
  6dcf30:	e8 2f b8 ff ff       	call   6d8764
  6dcf35:	4c 89 e0             	mov    rax,r12
  6dcf38:	48 63 d3             	movsxd rdx,ebx
  6dcf3b:	48 89 c7             	mov    rdi,rax
  6dcf3e:	e8 e5 e8 d6 ff       	call   44b828
  6dcf43:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6dcf47:	48 89 c7             	mov    rdi,rax
  6dcf4a:	e8 15 b8 ff ff       	call   6d8764
  6dcf4f:	48 83 c4 40          	add    rsp,0x40
  6dcf53:	5b                   	pop    rbx
  6dcf54:	41 5c                	pop    r12
  6dcf56:	c9                   	leave
  6dcf57:	c3                   	ret
