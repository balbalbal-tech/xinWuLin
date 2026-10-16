
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000e5564b <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49dc7>:
  e5564b:	55                                              	push   rbp
  e5564c:	48 89 e5                                        	mov    rbp,rsp
  e5564f:	48 83 ec 30                                     	sub    rsp,0x30
  e55653:	48 89 7d d8                                     	mov    QWORD PTR [rbp-0x28],rdi
  e55657:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  e5565b:	48 89 c7                                        	mov    rdi,rax
  e5565e:	e8 07 fc fd ff                                  	call   e3526a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x299e6>
  e55663:	89 45 ec                                        	mov    DWORD PTR [rbp-0x14],eax
  e55666:	83 7d ec 00                                     	cmp    DWORD PTR [rbp-0x14],0x0
  e5566a:	7e 09                                           	jle    e55675 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49df1>
  e5566c:	81 7d ec 07 07 00 00                            	cmp    DWORD PTR [rbp-0x14],0x707
  e55673:	7e 0a                                           	jle    e5567f <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49dfb>
  e55675:	b8 00 00 00 00                                  	mov    eax,0x0
  e5567a:	e9 8d 00 00 00                                  	jmp    e5570c <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49e88>
  e5567f:	48 8b 05 42 8e 03 01                            	mov    rax,QWORD PTR [rip+0x1038e42]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e55686:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  e5568d:	8b 55 ec                                        	mov    edx,DWORD PTR [rbp-0x14]
  e55690:	89 d6                                           	mov    esi,edx
  e55692:	48 89 c7                                        	mov    rdi,rax
  e55695:	e8 a2 f8 67 ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  e5569a:	48 89 45 f0                                     	mov    QWORD PTR [rbp-0x10],rax
  e5569e:	48 83 7d f0 00                                  	cmp    QWORD PTR [rbp-0x10],0x0
  e556a3:	75 07                                           	jne    e556ac <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49e28>
  e556a5:	b8 00 00 00 00                                  	mov    eax,0x0
  e556aa:	eb 60                                           	jmp    e5570c <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49e88>
  e556ac:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  e556b0:	8b 90 78 01 00 00                               	mov    edx,DWORD PTR [rax+0x178]
  e556b6:	48 8b 05 0b 8e 03 01                            	mov    rax,QWORD PTR [rip+0x1038e0b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e556bd:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  e556c4:	89 d6                                           	mov    esi,edx
  e556c6:	48 89 c7                                        	mov    rdi,rax
  e556c9:	e8 60 5d 66 ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  e556ce:	48 89 45 f8                                     	mov    QWORD PTR [rbp-0x8],rax
  e556d2:	48 83 7d f8 00                                  	cmp    QWORD PTR [rbp-0x8],0x0
  e556d7:	75 07                                           	jne    e556e0 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49e5c>
  e556d9:	b8 00 00 00 00                                  	mov    eax,0x0
  e556de:	eb 2c                                           	jmp    e5570c <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x49e88>
  e556e0:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  e556e4:	48 05 c0 01 00 00                               	add    rax,0x1c0
  e556ea:	be 0e 00 00 00                                  	mov    esi,0xe
  e556ef:	48 89 c7                                        	mov    rdi,rax
  e556f2:	e8 43 f1 67 ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  e556f7:	f2 0f 2a c0                                     	cvtsi2sd xmm0,eax
  e556fb:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  e556ff:	48 89 c7                                        	mov    rdi,rax
  e55702:	e8 fd 02 13 00                                  	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e55707:	b8 01 00 00 00                                  	mov    eax,0x1
  e5570c:	c9                                              	leave
  e5570d:	c3                                              	ret
