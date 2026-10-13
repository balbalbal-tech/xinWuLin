
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004c0a58 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x19de>:
  4c0a58:	55                   	push   rbp
  4c0a59:	48 89 e5             	mov    rbp,rsp
  4c0a5c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4c0a60:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4c0a64:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4c0a68:	c9                   	leave
  4c0a69:	c3                   	ret
  4c0a6a:	55                   	push   rbp
  4c0a6b:	48 89 e5             	mov    rbp,rsp
  4c0a6e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4c0a72:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4c0a76:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4c0a7a:	c9                   	leave
  4c0a7b:	c3                   	ret
  4c0a7c:	55                   	push   rbp
  4c0a7d:	48 89 e5             	mov    rbp,rsp
  4c0a80:	41 54                	push   r12
  4c0a82:	53                   	push   rbx
  4c0a83:	48 83 ec 20          	sub    rsp,0x20
  4c0a87:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  4c0a8b:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  4c0a8f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4c0a93:	48 8d 58 20          	lea    rbx,[rax+0x20]
  4c0a97:	48 8d 45 ef          	lea    rax,[rbp-0x11]
  4c0a9b:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  4c0a9f:	48 89 d6             	mov    rsi,rdx
  4c0aa2:	48 89 c7             	mov    rdi,rax
  4c0aa5:	e8 8e 06 00 00       	call   4c1138 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x20be>
  4c0aaa:	48 8d 45 ef          	lea    rax,[rbp-0x11]
  4c0aae:	48 89 de             	mov    rsi,rbx
  4c0ab1:	48 89 c7             	mov    rdi,rax
  4c0ab4:	e8 df 06 00 00       	call   4c1198 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x211e>
  4c0ab9:	eb 1f                	jmp    4c0ada <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1a60>
  4c0abb:	89 d3                	mov    ebx,edx
  4c0abd:	49 89 c4             	mov    r12,rax
  4c0ac0:	48 8d 45 ef          	lea    rax,[rbp-0x11]
  4c0ac4:	48 89 c7             	mov    rdi,rax
  4c0ac7:	e8 a8 06 00 00       	call   4c1174 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x20fa>
  4c0acc:	4c 89 e0             	mov    rax,r12
  4c0acf:	48 63 d3             	movsxd rdx,ebx
  4c0ad2:	48 89 c7             	mov    rdi,rax
  4c0ad5:	e8 4e ad f8 ff       	call   44b828 <_Unwind_Resume@plt>
  4c0ada:	48 8d 45 ef          	lea    rax,[rbp-0x11]
  4c0ade:	48 89 c7             	mov    rdi,rax
  4c0ae1:	e8 8e 06 00 00       	call   4c1174 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x20fa>
  4c0ae6:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4c0aea:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4c0aee:	48 89 d6             	mov    rsi,rdx
  4c0af1:	48 89 c7             	mov    rdi,rax
  4c0af4:	e8 bd 06 00 00       	call   4c11b6 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x213c>
  4c0af9:	48 83 c4 20          	add    rsp,0x20
  4c0afd:	5b                   	pop    rbx
  4c0afe:	41 5c                	pop    r12
  4c0b00:	c9                   	leave
  4c0b01:	c3                   	ret
