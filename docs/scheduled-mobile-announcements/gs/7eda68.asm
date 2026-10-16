
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000007eda68 <_ZN17KPlayerTaskConfigD1Ev@@Base+0x6cce>:
  7eda68:	55                                              	push   rbp
  7eda69:	48 89 e5                                        	mov    rbp,rsp
  7eda6c:	41 54                                           	push   r12
  7eda6e:	53                                              	push   rbx
  7eda6f:	48 83 ec 30                                     	sub    rsp,0x30
  7eda73:	48 89 7d d8                                     	mov    QWORD PTR [rbp-0x28],rdi
  7eda77:	48 89 75 d0                                     	mov    QWORD PTR [rbp-0x30],rsi
  7eda7b:	48 89 55 c8                                     	mov    QWORD PTR [rbp-0x38],rdx
  7eda7f:	89 4d c4                                        	mov    DWORD PTR [rbp-0x3c],ecx
  7eda82:	c7 45 e4 00 00 00 00                            	mov    DWORD PTR [rbp-0x1c],0x0
  7eda89:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  7eda8d:	89 c6                                           	mov    esi,eax
  7eda8f:	48 8b 05 0a f8 69 01                            	mov    rax,QWORD PTR [rip+0x169f80a]        # 1e8d2a0 <g_LuaScript@@Base-0x283de0>
  7eda96:	48 89 c7                                        	mov    rdi,rax
  7eda99:	e8 7e 89 f0 ff                                  	call   6f641c <_ZN11KSortScriptD1Ev@@Base+0xb30>
  7eda9e:	48 89 45 e8                                     	mov    QWORD PTR [rbp-0x18],rax
  7edaa2:	c7 45 e0 00 00 00 00                            	mov    DWORD PTR [rbp-0x20],0x0
  7edaa9:	48 83 7d e8 00                                  	cmp    QWORD PTR [rbp-0x18],0x0
  7edaae:	0f 84 0d 01 00 00                               	je     7edbc1 <_ZN17KPlayerTaskConfigD1Ev@@Base+0x6e27>
  7edab4:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  7edab8:	66 0f 57 c0                                     	xorpd  xmm0,xmm0
  7edabc:	48 89 c7                                        	mov    rdi,rax
  7edabf:	e8 e2 a0 77 00                                  	call   f67ba6 <_ZN8KMemListD1Ev@@Base+0x6f64>
  7edac4:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  7edac8:	48 8d 35 c3 5b c1 00                            	lea    rsi,[rip+0xc15bc3]        # 1403692 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x18212>
  7edacf:	48 89 c7                                        	mov    rdi,rax
  7edad2:	e8 d3 9f 77 00                                  	call   f67aaa <_ZN8KMemListD1Ev@@Base+0x6e68>
  7edad7:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  7edadb:	66 0f 57 c0                                     	xorpd  xmm0,xmm0
  7edadf:	48 89 c7                                        	mov    rdi,rax
  7edae2:	e8 bf a0 77 00                                  	call   f67ba6 <_ZN8KMemListD1Ev@@Base+0x6f64>
  7edae7:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  7edaeb:	48 8d 35 ac 5b c1 00                            	lea    rsi,[rip+0xc15bac]        # 140369e <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x1821e>
  7edaf2:	48 89 c7                                        	mov    rdi,rax
  7edaf5:	e8 b0 9f 77 00                                  	call   f67aaa <_ZN8KMemListD1Ev@@Base+0x6e68>
  7edafa:	f2 0f 2a 45 c4                                  	cvtsi2sd xmm0,DWORD PTR [rbp-0x3c]
  7edaff:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  7edb03:	48 89 c7                                        	mov    rdi,rax
  7edb06:	e8 9b a0 77 00                                  	call   f67ba6 <_ZN8KMemListD1Ev@@Base+0x6f64>
  7edb0b:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  7edb0f:	48 8d 35 91 5b c1 00                            	lea    rsi,[rip+0xc15b91]        # 14036a7 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x18227>
  7edb16:	48 89 c7                                        	mov    rdi,rax
  7edb19:	e8 8c 9f 77 00                                  	call   f67aaa <_ZN8KMemListD1Ev@@Base+0x6e68>
  7edb1e:	48 8d 55 e0                                     	lea    rdx,[rbp-0x20]
  7edb22:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  7edb26:	48 89 d6                                        	mov    rsi,rdx
  7edb29:	48 89 c7                                        	mov    rdi,rax
  7edb2c:	e8 1d 9e 77 00                                  	call   f6794e <_ZN8KMemListD1Ev@@Base+0x6d0c>
  7edb31:	48 83 7d c8 00                                  	cmp    QWORD PTR [rbp-0x38],0x0
  7edb36:	74 0b                                           	je     7edb43 <_ZN17KPlayerTaskConfigD1Ev@@Base+0x6da9>
  7edb38:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  7edb3c:	0f b6 00                                        	movzx  eax,BYTE PTR [rax]
  7edb3f:	84 c0                                           	test   al,al
  7edb41:	75 31                                           	jne    7edb74 <_ZN17KPlayerTaskConfigD1Ev@@Base+0x6dda>
  7edb43:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  7edb47:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  7edb4a:	48 83 c0 38                                     	add    rax,0x38
  7edb4e:	48 8b 18                                        	mov    rbx,QWORD PTR [rax]
  7edb51:	48 8b 75 d0                                     	mov    rsi,QWORD PTR [rbp-0x30]
  7edb55:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  7edb59:	48 8d 0d 22 5b c1 00                            	lea    rcx,[rip+0xc15b22]        # 1403682 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x18202>
  7edb60:	ba 00 00 00 00                                  	mov    edx,0x0
  7edb65:	48 89 c7                                        	mov    rdi,rax
  7edb68:	b8 00 00 00 00                                  	mov    eax,0x0
  7edb6d:	ff d3                                           	call   rbx
  7edb6f:	89 45 e4                                        	mov    DWORD PTR [rbp-0x1c],eax
  7edb72:	eb 3c                                           	jmp    7edbb0 <_ZN17KPlayerTaskConfigD1Ev@@Base+0x6e16>
  7edb74:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  7edb78:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  7edb7b:	48 83 c0 38                                     	add    rax,0x38
  7edb7f:	48 8b 18                                        	mov    rbx,QWORD PTR [rax]
  7edb82:	48 8b 55 c8                                     	mov    rdx,QWORD PTR [rbp-0x38]
  7edb86:	48 8b 75 d0                                     	mov    rsi,QWORD PTR [rbp-0x30]
  7edb8a:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  7edb8e:	41 b9 00 00 00 00                               	mov    r9d,0x0
  7edb94:	49 89 d0                                        	mov    r8,rdx
  7edb97:	48 8d 0d 12 5b c1 00                            	lea    rcx,[rip+0xc15b12]        # 14036b0 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x18230>
  7edb9e:	ba 00 00 00 00                                  	mov    edx,0x0
  7edba3:	48 89 c7                                        	mov    rdi,rax
  7edba6:	b8 00 00 00 00                                  	mov    eax,0x0
  7edbab:	ff d3                                           	call   rbx
  7edbad:	89 45 e4                                        	mov    DWORD PTR [rbp-0x1c],eax
  7edbb0:	8b 55 e0                                        	mov    edx,DWORD PTR [rbp-0x20]
  7edbb3:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  7edbb7:	89 d6                                           	mov    esi,edx
  7edbb9:	48 89 c7                                        	mov    rdi,rax
  7edbbc:	e8 cd 9d 77 00                                  	call   f6798e <_ZN8KMemListD1Ev@@Base+0x6d4c>
  7edbc1:	8b 5d e4                                        	mov    ebx,DWORD PTR [rbp-0x1c]
  7edbc4:	eb 44                                           	jmp    7edc0a <_ZN17KPlayerTaskConfigD1Ev@@Base+0x6e70>
  7edbc6:	48 89 c7                                        	mov    rdi,rax
  7edbc9:	e8 8a d2 c5 ff                                  	call   44ae58 <__cxa_begin_catch@plt>
  7edbce:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  7edbd2:	48 89 c6                                        	mov    rsi,rax
  7edbd5:	48 8d 3d dc 5a c1 00                            	lea    rdi,[rip+0xc15adc]        # 14036b8 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x18238>
  7edbdc:	b8 00 00 00 00                                  	mov    eax,0x0
  7edbe1:	e8 82 d2 c5 ff                                  	call   44ae68 <printf@plt>
  7edbe6:	bb 00 00 00 00                                  	mov    ebx,0x0
  7edbeb:	e8 c8 de c5 ff                                  	call   44bab8 <__cxa_end_catch@plt>
  7edbf0:	eb 18                                           	jmp    7edc0a <_ZN17KPlayerTaskConfigD1Ev@@Base+0x6e70>
  7edbf2:	89 d3                                           	mov    ebx,edx
  7edbf4:	49 89 c4                                        	mov    r12,rax
  7edbf7:	e8 bc de c5 ff                                  	call   44bab8 <__cxa_end_catch@plt>
  7edbfc:	4c 89 e0                                        	mov    rax,r12
  7edbff:	48 63 d3                                        	movsxd rdx,ebx
  7edc02:	48 89 c7                                        	mov    rdi,rax
  7edc05:	e8 1e dc c5 ff                                  	call   44b828 <_Unwind_Resume@plt>
  7edc0a:	89 d8                                           	mov    eax,ebx
  7edc0c:	48 83 c4 30                                     	add    rsp,0x30
  7edc10:	5b                                              	pop    rbx
  7edc11:	41 5c                                           	pop    r12
  7edc13:	c9                                              	leave
  7edc14:	c3                                              	ret
