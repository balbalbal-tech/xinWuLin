
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000e477c9 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3bf45>:
  e477c9:	55                   	push   rbp
  e477ca:	48 89 e5             	mov    rbp,rsp
  e477cd:	48 83 ec 40          	sub    rsp,0x40
  e477d1:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  e477d5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e477d9:	48 89 c7             	mov    rdi,rax
  e477dc:	e8 89 da fe ff       	call   e3526a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x299e6>
  e477e1:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e477e4:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  e477e8:	0f 8e 90 01 00 00    	jle    e4797e <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3c0fa>
  e477ee:	48 8b 05 d3 6c 04 01 	mov    rax,QWORD PTR [rip+0x1046cd3]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e477f5:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  e477fc:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  e477ff:	89 d6                	mov    esi,edx
  e47801:	48 89 c7             	mov    rdi,rax
  e47804:	e8 33 d7 68 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  e47809:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  e4780d:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  e47812:	75 3a                	jne    e4784e <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3bfca>
  e47814:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e47818:	66 0f 57 c0          	xorpd  xmm0,xmm0
  e4781c:	48 89 c7             	mov    rdi,rax
  e4781f:	e8 e0 e1 13 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e47824:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e47828:	66 0f 57 c0          	xorpd  xmm0,xmm0
  e4782c:	48 89 c7             	mov    rdi,rax
  e4782f:	e8 d0 e1 13 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e47834:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e47838:	66 0f 57 c0          	xorpd  xmm0,xmm0
  e4783c:	48 89 c7             	mov    rdi,rax
  e4783f:	e8 c0 e1 13 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e47844:	b8 03 00 00 00       	mov    eax,0x3
  e47849:	e9 65 01 00 00       	jmp    e479b3 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3c12f>
  e4784e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e47852:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  e47858:	48 8b 05 69 6c 04 01 	mov    rax,QWORD PTR [rip+0x1046c69]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e4785f:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e47866:	89 d6                	mov    esi,edx
  e47868:	48 89 c7             	mov    rdi,rax
  e4786b:	e8 be 3b 67 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  e47870:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  e47874:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  e47879:	75 3a                	jne    e478b5 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3c031>
  e4787b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e4787f:	66 0f 57 c0          	xorpd  xmm0,xmm0
  e47883:	48 89 c7             	mov    rdi,rax
  e47886:	e8 79 e1 13 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e4788b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e4788f:	66 0f 57 c0          	xorpd  xmm0,xmm0
  e47893:	48 89 c7             	mov    rdi,rax
  e47896:	e8 69 e1 13 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e4789b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e4789f:	66 0f 57 c0          	xorpd  xmm0,xmm0
  e478a3:	48 89 c7             	mov    rdi,rax
  e478a6:	e8 59 e1 13 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e478ab:	b8 03 00 00 00       	mov    eax,0x3
  e478b0:	e9 fe 00 00 00       	jmp    e479b3 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3c12f>
  e478b5:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  e478bc:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  e478c3:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  e478ca:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  e478ce:	48 8d 4d dc          	lea    rcx,[rbp-0x24]
  e478d2:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  e478d6:	48 89 c6             	mov    rsi,rax
  e478d9:	48 8b 05 08 51 04 01 	mov    rax,QWORD PTR [rip+0x1045108]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  e478e0:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  e478e7:	e8 14 8d 7f ff       	call   640600 <_ZN11KResListSvrD1Ev@@Base+0x16450>
  e478ec:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  e478f0:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  e478f3:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  e478f6:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  e478fa:	78 2e                	js     e4792a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3c0a6>
  e478fc:	48 8b 05 4d 39 04 01 	mov    rax,QWORD PTR [rip+0x104394d]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  e47903:	8b 00                	mov    eax,DWORD PTR [rax]
  e47905:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  e47908:	7e 20                	jle    e4792a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3c0a6>
  e4790a:	48 8b 05 57 66 04 01 	mov    rax,QWORD PTR [rip+0x1046657]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  e47911:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e47914:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  e47917:	48 98                	cdqe
  e47919:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e47920:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e47924:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  e47927:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  e4792a:	f2 0f 2a 45 f8       	cvtsi2sd xmm0,DWORD PTR [rbp-0x8]
  e4792f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e47933:	48 89 c7             	mov    rdi,rax
  e47936:	e8 c9 e0 13 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e4793b:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  e4793e:	8d 50 1f             	lea    edx,[rax+0x1f]
  e47941:	85 c0                	test   eax,eax
  e47943:	0f 48 c2             	cmovs  eax,edx
  e47946:	c1 f8 05             	sar    eax,0x5
  e47949:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  e4794d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e47951:	48 89 c7             	mov    rdi,rax
  e47954:	e8 ab e0 13 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e47959:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  e4795c:	8d 50 1f             	lea    edx,[rax+0x1f]
  e4795f:	85 c0                	test   eax,eax
  e47961:	0f 48 c2             	cmovs  eax,edx
  e47964:	c1 f8 05             	sar    eax,0x5
  e47967:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  e4796b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e4796f:	48 89 c7             	mov    rdi,rax
  e47972:	e8 8d e0 13 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e47977:	b8 03 00 00 00       	mov    eax,0x3
  e4797c:	eb 35                	jmp    e479b3 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3c12f>
  e4797e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e47982:	66 0f 57 c0          	xorpd  xmm0,xmm0
  e47986:	48 89 c7             	mov    rdi,rax
  e47989:	e8 76 e0 13 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e4798e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e47992:	66 0f 57 c0          	xorpd  xmm0,xmm0
  e47996:	48 89 c7             	mov    rdi,rax
  e47999:	e8 66 e0 13 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e4799e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e479a2:	66 0f 57 c0          	xorpd  xmm0,xmm0
  e479a6:	48 89 c7             	mov    rdi,rax
  e479a9:	e8 56 e0 13 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e479ae:	b8 03 00 00 00       	mov    eax,0x3
  e479b3:	c9                   	leave
  e479b4:	c3                   	ret
