
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000e48ad1 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3d24d>:
  e48ad1:	55                                              	push   rbp
  e48ad2:	48 89 e5                                        	mov    rbp,rsp
  e48ad5:	48 83 ec 20                                     	sub    rsp,0x20
  e48ad9:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  e48add:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  e48ae1:	48 89 c7                                        	mov    rdi,rax
  e48ae4:	e8 0e c2 13 00                                  	call   f84cf7 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x33b3>
  e48ae9:	85 c0                                           	test   eax,eax
  e48aeb:	0f 9e c0                                        	setle  al
  e48aee:	84 c0                                           	test   al,al
  e48af0:	74 07                                           	je     e48af9 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3d275>
  e48af2:	b8 00 00 00 00                                  	mov    eax,0x0
  e48af7:	eb 4e                                           	jmp    e48b47 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3d2c3>
  e48af9:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  e48afd:	be 01 00 00 00                                  	mov    esi,0x1
  e48b02:	48 89 c7                                        	mov    rdi,rax
  e48b05:	e8 f0 cb 13 00                                  	call   f856fa <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3db6>
  e48b0a:	48 89 45 f8                                     	mov    QWORD PTR [rbp-0x8],rax
  e48b0e:	48 83 7d f8 00                                  	cmp    QWORD PTR [rbp-0x8],0x0
  e48b13:	74 2d                                           	je     e48b42 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3d2be>
  e48b15:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  e48b19:	48 89 c7                                        	mov    rdi,rax
  e48b1c:	e8 b7 28 60 ff                                  	call   44b3d8 <strlen@plt>
  e48b21:	89 c1                                           	mov    ecx,eax
  e48b23:	48 8b 05 96 46 04 01                            	mov    rax,QWORD PTR [rip+0x1044696]        # 1e8d1c0 <g_strTable@@Base-0x2a77220>
  e48b2a:	48 8d 80 00 b5 02 00                            	lea    rax,[rax+0x2b500]
  e48b31:	48 8b 55 f8                                     	mov    rdx,QWORD PTR [rbp-0x8]
  e48b35:	48 89 c6                                        	mov    rsi,rax
  e48b38:	bf 00 00 00 00                                  	mov    edi,0x0
  e48b3d:	e8 2a b2 8b ff                                  	call   703d6c <_ZN8KBuySellD1Ev@@Base+0x7a22>
  e48b42:	b8 00 00 00 00                                  	mov    eax,0x0
  e48b47:	c9                                              	leave
  e48b48:	c3                                              	ret
