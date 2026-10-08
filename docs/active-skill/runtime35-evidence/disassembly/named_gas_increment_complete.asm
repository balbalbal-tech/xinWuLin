
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

000000000071be18 <_ZN17KSpecialAttribute17AddGasProbabilityEiP4KNpci@@Base>:
  71be18:	55                   	push   rbp
  71be19:	48 89 e5             	mov    rbp,rsp
  71be1c:	53                   	push   rbx
  71be1d:	48 83 ec 28          	sub    rsp,0x28
  71be21:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  71be25:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  71be28:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  71be2c:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  71be2f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71be33:	48 05 c0 01 00 00    	add    rax,0x1c0
  71be39:	be bd 00 00 00       	mov    esi,0xbd
  71be3e:	48 89 c7             	mov    rdi,rax
  71be41:	e8 f4 89 db ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  71be46:	89 c3                	mov    ebx,eax
  71be48:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71be4c:	48 05 c0 01 00 00    	add    rax,0x1c0
  71be52:	be bc 00 00 00       	mov    esi,0xbc
  71be57:	48 89 c7             	mov    rdi,rax
  71be5a:	e8 db 89 db ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  71be5f:	39 c3                	cmp    ebx,eax
  71be61:	0f 9c c0             	setl   al
  71be64:	84 c0                	test   al,al
  71be66:	74 21                	je     71be89 <_ZN17KSpecialAttribute17AddGasProbabilityEiP4KNpci@@Base+0x71>
  71be68:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71be6c:	48 05 c0 01 00 00    	add    rax,0x1c0
  71be72:	b9 01 00 00 00       	mov    ecx,0x1
  71be77:	ba 01 00 00 00       	mov    edx,0x1
  71be7c:	be bd 00 00 00       	mov    esi,0xbd
  71be81:	48 89 c7             	mov    rdi,rax
  71be84:	e8 57 ed ee ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  71be89:	48 83 c4 28          	add    rsp,0x28
  71be8d:	5b                   	pop    rbx
  71be8e:	c9                   	leave
  71be8f:	c3                   	ret
