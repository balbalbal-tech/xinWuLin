
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

000000000072095e <_ZN17KSpecialAttribute12ImmuneFetterEiP4KNpci@@Base>:
  72095e:	55                   	push   rbp
  72095f:	48 89 e5             	mov    rbp,rsp
  720962:	53                   	push   rbx
  720963:	48 83 ec 28          	sub    rsp,0x28
  720967:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  72096b:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  72096e:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  720972:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  720975:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  720979:	0f 8e 8e 00 00 00    	jle    720a0d <_ZN17KSpecialAttribute12ImmuneFetterEiP4KNpci@@Base+0xaf>
  72097f:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  720983:	74 64                	je     7209e9 <_ZN17KSpecialAttribute12ImmuneFetterEiP4KNpci@@Base+0x8b>
  720985:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  720988:	89 c2                	mov    edx,eax
  72098a:	f7 da                	neg    edx
  72098c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  720990:	48 05 c0 01 00 00    	add    rax,0x1c0
  720996:	b9 01 00 00 00       	mov    ecx,0x1
  72099b:	be f6 00 00 00       	mov    esi,0xf6
  7209a0:	48 89 c7             	mov    rdi,rax
  7209a3:	e8 38 a2 ee ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  7209a8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7209ac:	48 05 c0 01 00 00    	add    rax,0x1c0
  7209b2:	be f6 00 00 00       	mov    esi,0xf6
  7209b7:	48 89 c7             	mov    rdi,rax
  7209ba:	e8 7b 3e db ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  7209bf:	c1 e8 1f             	shr    eax,0x1f
  7209c2:	84 c0                	test   al,al
  7209c4:	74 48                	je     720a0e <_ZN17KSpecialAttribute12ImmuneFetterEiP4KNpci@@Base+0xb0>
  7209c6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7209ca:	48 05 c0 01 00 00    	add    rax,0x1c0
  7209d0:	b9 00 00 00 00       	mov    ecx,0x0
  7209d5:	ba 00 00 00 00       	mov    edx,0x0
  7209da:	be f6 00 00 00       	mov    esi,0xf6
  7209df:	48 89 c7             	mov    rdi,rax
  7209e2:	e8 f9 a1 ee ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  7209e7:	eb 25                	jmp    720a0e <_ZN17KSpecialAttribute12ImmuneFetterEiP4KNpci@@Base+0xb0>
  7209e9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7209ed:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  7209f4:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  7209f7:	b9 01 00 00 00       	mov    ecx,0x1
  7209fc:	89 c2                	mov    edx,eax
  7209fe:	be f6 00 00 00       	mov    esi,0xf6
  720a03:	48 89 df             	mov    rdi,rbx
  720a06:	e8 d5 a1 ee ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  720a0b:	eb 01                	jmp    720a0e <_ZN17KSpecialAttribute12ImmuneFetterEiP4KNpci@@Base+0xb0>
  720a0d:	90                   	nop
  720a0e:	48 83 c4 28          	add    rsp,0x28
  720a12:	5b                   	pop    rbx
  720a13:	c9                   	leave
  720a14:	c3                   	ret
