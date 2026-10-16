
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000008a9e18 <_ZN12KGlobalValueD1Ev@@Base+0x6924>:
  8a9e18:	55                   	push   rbp
  8a9e19:	48 89 e5             	mov    rbp,rsp
  8a9e1c:	41 54                	push   r12
  8a9e1e:	53                   	push   rbx
  8a9e1f:	48 83 ec 10          	sub    rsp,0x10
  8a9e23:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  8a9e27:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  8a9e2b:	48 89 c7             	mov    rdi,rax
  8a9e2e:	e8 61 07 00 00       	call   8aa594 <_ZN12KGlobalValueD1Ev@@Base+0x70a0>
  8a9e33:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  8a9e37:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  8a9e3e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  8a9e42:	48 c7 40 10 00 00 00 	mov    QWORD PTR [rax+0x10],0x0
  8a9e49:	00 
  8a9e4a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  8a9e4e:	48 c7 40 18 00 00 00 	mov    QWORD PTR [rax+0x18],0x0
  8a9e55:	00 
  8a9e56:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  8a9e5a:	48 c7 40 20 00 00 00 	mov    QWORD PTR [rax+0x20],0x0
  8a9e61:	00 
  8a9e62:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  8a9e66:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  8a9e6d:	00 
  8a9e6e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  8a9e72:	48 89 c7             	mov    rdi,rax
  8a9e75:	e8 34 07 00 00       	call   8aa5ae <_ZN12KGlobalValueD1Ev@@Base+0x70ba>
  8a9e7a:	eb 1f                	jmp    8a9e9b <_ZN12KGlobalValueD1Ev@@Base+0x69a7>
  8a9e7c:	89 d3                	mov    ebx,edx
  8a9e7e:	49 89 c4             	mov    r12,rax
  8a9e81:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  8a9e85:	48 89 c7             	mov    rdi,rax
  8a9e88:	e8 17 00 00 00       	call   8a9ea4 <_ZN12KGlobalValueD1Ev@@Base+0x69b0>
  8a9e8d:	4c 89 e0             	mov    rax,r12
  8a9e90:	48 63 d3             	movsxd rdx,ebx
  8a9e93:	48 89 c7             	mov    rdi,rax
  8a9e96:	e8 8d 19 ba ff       	call   44b828 <_Unwind_Resume@plt>
  8a9e9b:	48 83 c4 10          	add    rsp,0x10
  8a9e9f:	5b                   	pop    rbx
  8a9ea0:	41 5c                	pop    r12
  8a9ea2:	c9                   	leave
  8a9ea3:	c3                   	ret
