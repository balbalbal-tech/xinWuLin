
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004e4864 <_ZN12KNpcTemplateD1Ev@@Base+0xc0ba>:
  4e4864:	55                   	push   rbp
  4e4865:	48 89 e5             	mov    rbp,rsp
  4e4868:	53                   	push   rbx
  4e4869:	48 83 ec 28          	sub    rsp,0x28
  4e486d:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  4e4871:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  4e4878:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4e487c:	48 89 c7             	mov    rdi,rax
  4e487f:	e8 ce eb ff ff       	call   4e3452 <_ZN12KNpcTemplateD1Ev@@Base+0xaca8>
  4e4884:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4e4888:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  4e488d:	74 63                	je     4e48f2 <_ZN12KNpcTemplateD1Ev@@Base+0xc148>
  4e488f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e4893:	be 08 00 00 00       	mov    esi,0x8
  4e4898:	48 89 c7             	mov    rdi,rax
  4e489b:	e8 42 00 ff ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  4e48a0:	85 c0                	test   eax,eax
  4e48a2:	0f 94 c0             	sete   al
  4e48a5:	84 c0                	test   al,al
  4e48a7:	74 49                	je     4e48f2 <_ZN12KNpcTemplateD1Ev@@Base+0xc148>
  4e48a9:	48 8b 05 18 9c 9a 01 	mov    rax,QWORD PTR [rip+0x19a9c18]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4e48b0:	8b 80 54 6f 12 00    	mov    eax,DWORD PTR [rax+0x126f54]
  4e48b6:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4e48b9:	48 8b 05 08 9c 9a 01 	mov    rax,QWORD PTR [rip+0x19a9c08]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4e48c0:	8b 90 58 6f 12 00    	mov    edx,DWORD PTR [rax+0x126f58]
  4e48c6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e48ca:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  4e48d1:	0f bf c8             	movsx  ecx,ax
  4e48d4:	69 c9 67 66 00 00    	imul   ecx,ecx,0x6667
  4e48da:	c1 e9 10             	shr    ecx,0x10
  4e48dd:	66 d1 f9             	sar    cx,1
  4e48e0:	66 c1 f8 0f          	sar    ax,0xf
  4e48e4:	89 cb                	mov    ebx,ecx
  4e48e6:	66 29 c3             	sub    bx,ax
  4e48e9:	89 d8                	mov    eax,ebx
  4e48eb:	98                   	cwde
  4e48ec:	0f af c2             	imul   eax,edx
  4e48ef:	01 45 e4             	add    DWORD PTR [rbp-0x1c],eax
  4e48f2:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4e48f5:	48 83 c4 28          	add    rsp,0x28
  4e48f9:	5b                   	pop    rbx
  4e48fa:	c9                   	leave
  4e48fb:	c3                   	ret
