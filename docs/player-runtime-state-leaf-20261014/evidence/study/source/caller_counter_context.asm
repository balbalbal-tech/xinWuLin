
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004dc3a0 <_ZN12KNpcTemplateD1Ev@@Base+0x3bf6>:
  4dc3a0:	48 8b 05 21 21 9b 01 	mov    rax,QWORD PTR [rip+0x19b2121]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc3a7:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  4dc3aa:	ba 07 45 2e c2       	mov    edx,0xc22e4507
  4dc3af:	89 c8                	mov    eax,ecx
  4dc3b1:	f7 ea                	imul   edx
  4dc3b3:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  4dc3b6:	89 c2                	mov    edx,eax
  4dc3b8:	c1 fa 0d             	sar    edx,0xd
  4dc3bb:	89 c8                	mov    eax,ecx
  4dc3bd:	c1 f8 1f             	sar    eax,0x1f
  4dc3c0:	89 d3                	mov    ebx,edx
  4dc3c2:	29 c3                	sub    ebx,eax
  4dc3c4:	89 d8                	mov    eax,ebx
  4dc3c6:	69 c0 30 2a 00 00    	imul   eax,eax,0x2a30
  4dc3cc:	89 ca                	mov    edx,ecx
  4dc3ce:	29 c2                	sub    edx,eax
  4dc3d0:	89 d0                	mov    eax,edx
  4dc3d2:	85 c0                	test   eax,eax
  4dc3d4:	0f 85 91 00 00 00    	jne    4dc46b <_ZN12KNpcTemplateD1Ev@@Base+0x3cc1>
  4dc3da:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4dc3de:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  4dc3e5:	98                   	cwde
  4dc3e6:	89 c6                	mov    esi,eax
  4dc3e8:	48 8b 05 d9 20 9b 01 	mov    rax,QWORD PTR [rip+0x19b20d9]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc3ef:	48 8d 78 28          	lea    rdi,[rax+0x28]
  4dc3f3:	e8 fe 19 ff ff       	call   4cddf6 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xed7c>
  4dc3f8:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  4dc3fb:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc3ff:	48 89 c7             	mov    rdi,rax
  4dc402:	e8 5d 84 00 00       	call   4e4864 <_ZN12KNpcTemplateD1Ev@@Base+0xc0ba>
  4dc407:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  4dc40b:	8b 92 98 2a 09 00    	mov    edx,DWORD PTR [rdx+0x92a98]
  4dc411:	83 c2 01             	add    edx,0x1
  4dc414:	6b d2 64             	imul   edx,edx,0x64
  4dc417:	89 c1                	mov    ecx,eax
  4dc419:	0f af ca             	imul   ecx,edx
  4dc41c:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  4dc421:	89 c8                	mov    eax,ecx
  4dc423:	f7 ea                	imul   edx
  4dc425:	c1 fa 05             	sar    edx,0x5
  4dc428:	89 c8                	mov    eax,ecx
  4dc42a:	c1 f8 1f             	sar    eax,0x1f
  4dc42d:	89 d1                	mov    ecx,edx
  4dc42f:	29 c1                	sub    ecx,eax
  4dc431:	89 c8                	mov    eax,ecx
  4dc433:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  4dc436:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc43a:	8b 80 90 2a 09 00    	mov    eax,DWORD PTR [rax+0x92a90]
  4dc440:	89 c2                	mov    edx,eax
  4dc442:	03 55 c0             	add    edx,DWORD PTR [rbp-0x40]
  4dc445:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc449:	89 90 90 2a 09 00    	mov    DWORD PTR [rax+0x92a90],edx
  4dc44f:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc453:	8b 80 90 2a 09 00    	mov    eax,DWORD PTR [rax+0x92a90]
  4dc459:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  4dc45c:	7e 0d                	jle    4dc46b <_ZN12KNpcTemplateD1Ev@@Base+0x3cc1>
  4dc45e:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc462:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  4dc465:	89 90 90 2a 09 00    	mov    DWORD PTR [rax+0x92a90],edx
