SO2GameSvrD.unpacked.elf:     file format elf64-x86-64
Disassembly of section .text:
00000000004e694c:
  4e694c:	55                   	push   rbp
  4e694d:	48 89 e5             	mov    rbp,rsp
  4e6950:	53                   	push   rbx
  4e6951:	48 83 ec 28          	sub    rsp,0x28
  4e6955:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4e6959:	89 f3                	mov    ebx,esi
  4e695b:	89 c8                	mov    eax,ecx
  4e695d:	66 89 5d e4          	mov    WORD PTR [rbp-0x1c],bx
  4e6961:	66 89 55 e0          	mov    WORD PTR [rbp-0x20],dx
  4e6965:	66 89 45 dc          	mov    WORD PTR [rbp-0x24],ax
  4e6969:	0f b7 4d dc          	movzx  ecx,WORD PTR [rbp-0x24]
  4e696d:	0f b7 55 e0          	movzx  edx,WORD PTR [rbp-0x20]
  4e6971:	0f b7 45 e4          	movzx  eax,WORD PTR [rbp-0x1c]
  4e6975:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  4e6979:	48 81 c3 28 73 08 00 	add    rbx,0x87328
  4e6980:	89 c6                	mov    esi,eax
  4e6982:	48 89 df             	mov    rdi,rbx
  4e6985:	e8 c0 dd 40 00       	call   8f474a
  4e698a:	48 83 c4 28          	add    rsp,0x28
  4e698e:	5b                   	pop    rbx
  4e698f:	c9                   	leave
  4e6990:	c3                   	ret
