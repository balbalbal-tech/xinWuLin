
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000e5876c <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4cee8>:
  e5876c:	55                   	push   rbp
  e5876d:	48 89 e5             	mov    rbp,rsp
  e58770:	48 83 ec 30          	sub    rsp,0x30
  e58774:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  e58778:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  e5877f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e58783:	48 89 c7             	mov    rdi,rax
  e58786:	e8 6c c5 12 00       	call   f84cf7 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x33b3>
  e5878b:	85 c0                	test   eax,eax
  e5878d:	0f 9f c0             	setg   al
  e58790:	84 c0                	test   al,al
  e58792:	74 1a                	je     e587ae <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4cf2a>
  e58794:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e58798:	be 01 00 00 00       	mov    esi,0x1
  e5879d:	48 89 c7             	mov    rdi,rax
  e587a0:	e8 f5 ce 12 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e587a5:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e587a9:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e587ac:	eb 0f                	jmp    e587bd <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4cf39>
  e587ae:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e587b2:	48 89 c7             	mov    rdi,rax
  e587b5:	e8 b0 ca fd ff       	call   e3526a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x299e6>
  e587ba:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e587bd:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  e587c1:	7f 16                	jg     e587d9 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4cf55>
  e587c3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e587c7:	48 89 c7             	mov    rdi,rax
  e587ca:	e8 e3 d1 12 00       	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e587cf:	b8 01 00 00 00       	mov    eax,0x1
  e587d4:	e9 9c 00 00 00       	jmp    e58875 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4cff1>
  e587d9:	48 8b 05 e8 5c 03 01 	mov    rax,QWORD PTR [rip+0x1035ce8]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e587e0:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  e587e7:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  e587ea:	89 d6                	mov    esi,edx
  e587ec:	48 89 c7             	mov    rdi,rax
  e587ef:	e8 48 c7 67 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  e587f4:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  e587f8:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  e587fd:	75 13                	jne    e58812 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4cf8e>
  e587ff:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e58803:	48 89 c7             	mov    rdi,rax
  e58806:	e8 a7 d1 12 00       	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e5880b:	b8 01 00 00 00       	mov    eax,0x1
  e58810:	eb 63                	jmp    e58875 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4cff1>
  e58812:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  e58816:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  e5881c:	48 8b 05 a5 5c 03 01 	mov    rax,QWORD PTR [rip+0x1035ca5]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e58823:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e5882a:	89 d6                	mov    esi,edx
  e5882c:	48 89 c7             	mov    rdi,rax
  e5882f:	e8 fa 2b 66 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  e58834:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  e58838:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  e5883d:	75 13                	jne    e58852 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4cfce>
  e5883f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e58843:	48 89 c7             	mov    rdi,rax
  e58846:	e8 67 d1 12 00       	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e5884b:	b8 01 00 00 00       	mov    eax,0x1
  e58850:	eb 23                	jmp    e58875 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x4cff1>
  e58852:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e58856:	0f b6 80 d1 00 00 00 	movzx  eax,BYTE PTR [rax+0xd1]
  e5885d:	0f be c0             	movsx  eax,al
  e58860:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  e58864:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e58868:	48 89 c7             	mov    rdi,rax
  e5886b:	e8 94 d1 12 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e58870:	b8 01 00 00 00       	mov    eax,0x1
  e58875:	c9                   	leave
  e58876:	c3                   	ret
