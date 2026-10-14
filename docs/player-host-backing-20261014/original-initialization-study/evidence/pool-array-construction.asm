
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004bbbaa <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x73e>:
  4bbbaa:	55                                              	push   rbp
  4bbbab:	48 89 e5                                        	mov    rbp,rsp
  4bbbae:	41 57                                           	push   r15
  4bbbb0:	41 56                                           	push   r14
  4bbbb2:	41 55                                           	push   r13
  4bbbb4:	41 54                                           	push   r12
  4bbbb6:	53                                              	push   rbx
  4bbbb7:	48 83 ec 48                                     	sub    rsp,0x48
  4bbbbb:	48 89 7d a8                                     	mov    QWORD PTR [rbp-0x58],rdi
  4bbbbf:	89 75 a4                                        	mov    DWORD PTR [rbp-0x5c],esi
  4bbbc2:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  4bbbc6:	8b 40 0c                                        	mov    eax,DWORD PTR [rax+0xc]
  4bbbc9:	0f af 45 a4                                     	imul   eax,DWORD PTR [rbp-0x5c]
  4bbbcd:	83 c0 01                                        	add    eax,0x1
  4bbbd0:	89 45 b4                                        	mov    DWORD PTR [rbp-0x4c],eax
  4bbbd3:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  4bbbd7:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  4bbbda:	8b 55 b4                                        	mov    edx,DWORD PTR [rbp-0x4c]
  4bbbdd:	48 63 d2                                        	movsxd rdx,edx
  4bbbe0:	48 c1 e2 03                                     	shl    rdx,0x3
  4bbbe4:	48 01 d0                                        	add    rax,rdx
  4bbbe7:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  4bbbea:	48 85 c0                                        	test   rax,rax
  4bbbed:	0f 85 2f 01 00 00                               	jne    4bbd22 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x8b6>
  4bbbf3:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  4bbbf7:	8b 40 0c                                        	mov    eax,DWORD PTR [rax+0xc]
  4bbbfa:	83 e8 01                                        	sub    eax,0x1
  4bbbfd:	48 63 d8                                        	movsxd rbx,eax
  4bbc00:	48 69 c3 d2 25 01 00                            	imul   rax,rbx,0x125d2
  4bbc07:	48 83 c0 01                                     	add    rax,0x1
  4bbc0b:	48 c1 e0 03                                     	shl    rax,0x3
  4bbc0f:	48 89 c7                                        	mov    rdi,rax
  4bbc12:	e8 e9 93 e9 00                                  	call   1355000 <_Znam@@Base>
  4bbc17:	49 89 c4                                        	mov    r12,rax
  4bbc1a:	4c 89 e0                                        	mov    rax,r12
  4bbc1d:	48 89 18                                        	mov    QWORD PTR [rax],rbx
  4bbc20:	4c 89 e0                                        	mov    rax,r12
  4bbc23:	4c 8d 68 08                                     	lea    r13,[rax+0x8]
  4bbc27:	4d 89 ef                                        	mov    r15,r13
  4bbc2a:	48 8d 43 ff                                     	lea    rax,[rbx-0x1]
  4bbc2e:	49 89 c6                                        	mov    r14,rax
  4bbc31:	eb 13                                           	jmp    4bbc46 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x7da>
  4bbc33:	4c 89 ff                                        	mov    rdi,r15
  4bbc36:	e8 d5 d3 01 00                                  	call   4d9010 <_ZN12KNpcTemplateD1Ev@@Base+0x866>
  4bbc3b:	49 81 c7 90 2e 09 00                            	add    r15,0x92e90
  4bbc42:	49 83 ee 01                                     	sub    r14,0x1
  4bbc46:	49 83 fe ff                                     	cmp    r14,0xffffffffffffffff
  4bbc4a:	0f 95 c0                                        	setne  al
  4bbc4d:	84 c0                                           	test   al,al
  4bbc4f:	75 e2                                           	jne    4bbc33 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x7c7>
  4bbc51:	eb 57                                           	jmp    4bbcaa <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x83e>
  4bbc53:	41 89 d7                                        	mov    r15d,edx
  4bbc56:	48 89 45 98                                     	mov    QWORD PTR [rbp-0x68],rax
  4bbc5a:	4d 85 ed                                        	test   r13,r13
  4bbc5d:	74 29                                           	je     4bbc88 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x81c>
  4bbc5f:	48 8d 43 ff                                     	lea    rax,[rbx-0x1]
  4bbc63:	4c 29 f0                                        	sub    rax,r14
  4bbc66:	48 69 c0 90 2e 09 00                            	imul   rax,rax,0x92e90
  4bbc6d:	49 8d 5c 05 00                                  	lea    rbx,[r13+rax*1+0x0]
  4bbc72:	4c 39 eb                                        	cmp    rbx,r13
  4bbc75:	74 11                                           	je     4bbc88 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x81c>
  4bbc77:	48 81 eb 90 2e 09 00                            	sub    rbx,0x92e90
  4bbc7e:	48 89 df                                        	mov    rdi,rbx
  4bbc81:	e8 16 e6 01 00                                  	call   4da29c <_ZN12KNpcTemplateD1Ev@@Base+0x1af2>
  4bbc86:	eb ea                                           	jmp    4bbc72 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x806>
  4bbc88:	48 8b 45 98                                     	mov    rax,QWORD PTR [rbp-0x68]
  4bbc8c:	49 63 d7                                        	movsxd rdx,r15d
  4bbc8f:	89 d3                                           	mov    ebx,edx
  4bbc91:	49 89 c5                                        	mov    r13,rax
  4bbc94:	4c 89 e7                                        	mov    rdi,r12
  4bbc97:	e8 24 87 e9 00                                  	call   13543c0 <_ZdaPv@@Base>
  4bbc9c:	4c 89 e8                                        	mov    rax,r13
  4bbc9f:	48 63 d3                                        	movsxd rdx,ebx
  4bbca2:	48 89 c7                                        	mov    rdi,rax
  4bbca5:	e8 7e fb f8 ff                                  	call   44b828 <_Unwind_Resume@plt>
  4bbcaa:	4c 89 e0                                        	mov    rax,r12
  4bbcad:	48 83 c0 08                                     	add    rax,0x8
  4bbcb1:	48 89 45 b8                                     	mov    QWORD PTR [rbp-0x48],rax
  4bbcb5:	48 83 7d b8 00                                  	cmp    QWORD PTR [rbp-0x48],0x0
  4bbcba:	74 66                                           	je     4bbd22 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x8b6>
  4bbcbc:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  4bbcc0:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  4bbcc3:	8b 55 b4                                        	mov    edx,DWORD PTR [rbp-0x4c]
  4bbcc6:	48 63 d2                                        	movsxd rdx,edx
  4bbcc9:	48 c1 e2 03                                     	shl    rdx,0x3
  4bbccd:	48 01 d0                                        	add    rax,rdx
  4bbcd0:	48 89 45 c0                                     	mov    QWORD PTR [rbp-0x40],rax
  4bbcd4:	c7 45 cc 01 00 00 00                            	mov    DWORD PTR [rbp-0x34],0x1
  4bbcdb:	eb 1c                                           	jmp    4bbcf9 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x88d>
  4bbcdd:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  4bbce1:	48 8b 55 b8                                     	mov    rdx,QWORD PTR [rbp-0x48]
  4bbce5:	48 89 10                                        	mov    QWORD PTR [rax],rdx
  4bbce8:	48 83 45 c0 08                                  	add    QWORD PTR [rbp-0x40],0x8
  4bbced:	48 81 45 b8 90 2e 09 00                         	add    QWORD PTR [rbp-0x48],0x92e90
  4bbcf5:	83 45 cc 01                                     	add    DWORD PTR [rbp-0x34],0x1
  4bbcf9:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  4bbcfd:	8b 40 0c                                        	mov    eax,DWORD PTR [rax+0xc]
  4bbd00:	3b 45 cc                                        	cmp    eax,DWORD PTR [rbp-0x34]
  4bbd03:	0f 9f c0                                        	setg   al
  4bbd06:	84 c0                                           	test   al,al
  4bbd08:	75 d3                                           	jne    4bbcdd <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x871>
  4bbd0a:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  4bbd0e:	8b 40 14                                        	mov    eax,DWORD PTR [rax+0x14]
  4bbd11:	8d 50 01                                        	lea    edx,[rax+0x1]
  4bbd14:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  4bbd18:	89 50 14                                        	mov    DWORD PTR [rax+0x14],edx
  4bbd1b:	b8 01 00 00 00                                  	mov    eax,0x1
  4bbd20:	eb 05                                           	jmp    4bbd27 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x8bb>
  4bbd22:	b8 00 00 00 00                                  	mov    eax,0x0
  4bbd27:	48 83 c4 48                                     	add    rsp,0x48
  4bbd2b:	5b                                              	pop    rbx
  4bbd2c:	41 5c                                           	pop    r12
  4bbd2e:	41 5d                                           	pop    r13
  4bbd30:	41 5e                                           	pop    r14
  4bbd32:	41 5f                                           	pop    r15
  4bbd34:	c9                                              	leave
  4bbd35:	c3                                              	ret
