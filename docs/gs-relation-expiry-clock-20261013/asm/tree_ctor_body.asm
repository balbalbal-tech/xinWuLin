
/workspace/scratch/82170c2f696a/gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004c0dae <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1d34>:
  4c0dae:	55                   	push   rbp
  4c0daf:	48 89 e5             	mov    rbp,rsp
  4c0db2:	41 54                	push   r12
  4c0db4:	53                   	push   rbx
  4c0db5:	48 83 ec 10          	sub    rsp,0x10
  4c0db9:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4c0dbd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4c0dc1:	48 89 c7             	mov    rdi,rax
  4c0dc4:	e8 2b 06 00 00       	call   4c13f4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x237a>
  4c0dc9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4c0dcd:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  4c0dd4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4c0dd8:	48 c7 40 10 00 00 00 00 	mov    QWORD PTR [rax+0x10],0x0
  4c0de0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4c0de4:	48 c7 40 18 00 00 00 00 	mov    QWORD PTR [rax+0x18],0x0
  4c0dec:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4c0df0:	48 c7 40 20 00 00 00 00 	mov    QWORD PTR [rax+0x20],0x0
  4c0df8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4c0dfc:	48 c7 40 28 00 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  4c0e04:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4c0e08:	48 89 c7             	mov    rdi,rax
  4c0e0b:	e8 fe 05 00 00       	call   4c140e <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x2394>
  4c0e10:	eb 1f                	jmp    4c0e31 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1db7>
  4c0e12:	89 d3                	mov    ebx,edx
  4c0e14:	49 89 c4             	mov    r12,rax
  4c0e17:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4c0e1b:	48 89 c7             	mov    rdi,rax
  4c0e1e:	e8 29 f4 ff ff       	call   4c024c <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x11d2>
  4c0e23:	4c 89 e0             	mov    rax,r12
  4c0e26:	48 63 d3             	movsxd rdx,ebx
  4c0e29:	48 89 c7             	mov    rdi,rax
  4c0e2c:	e8 f7 a9 f8 ff       	call   44b828 <_Unwind_Resume@plt>
  4c0e31:	48 83 c4 10          	add    rsp,0x10
  4c0e35:	5b                   	pop    rbx
  4c0e36:	41 5c                	pop    r12
  4c0e38:	c9                   	leave
  4c0e39:	c3                   	ret
