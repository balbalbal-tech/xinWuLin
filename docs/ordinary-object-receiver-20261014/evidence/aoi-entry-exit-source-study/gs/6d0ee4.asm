
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006d0ee4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6bda>:
  6d0ee4:	55                                              	push   rbp
  6d0ee5:	48 89 e5                                        	mov    rbp,rsp
  6d0ee8:	48 83 ec 20                                     	sub    rsp,0x20
  6d0eec:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  6d0ef0:	89 75 e4                                        	mov    DWORD PTR [rbp-0x1c],esi
  6d0ef3:	83 7d e4 00                                     	cmp    DWORD PTR [rbp-0x1c],0x0
  6d0ef7:	7e 61                                           	jle    6d0f5a <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6c50>
  6d0ef9:	81 7d e4 07 07 00 00                            	cmp    DWORD PTR [rbp-0x1c],0x707
  6d0f00:	7f 58                                           	jg     6d0f5a <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6c50>
  6d0f02:	48 8b 05 bf d5 7b 01                            	mov    rax,QWORD PTR [rip+0x17bd5bf]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6d0f09:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  6d0f10:	8b 55 e4                                        	mov    edx,DWORD PTR [rbp-0x1c]
  6d0f13:	89 d6                                           	mov    esi,edx
  6d0f15:	48 89 c7                                        	mov    rdi,rax
  6d0f18:	e8 1f 40 e0 ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  6d0f1d:	48 89 45 f8                                     	mov    QWORD PTR [rbp-0x8],rax
  6d0f21:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  6d0f25:	8b 80 64 5f 00 00                               	mov    eax,DWORD PTR [rax+0x5f64]
  6d0f2b:	85 c0                                           	test   eax,eax
  6d0f2d:	7e 2b                                           	jle    6d0f5a <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6c50>
  6d0f2f:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  6d0f33:	48 05 48 5f 00 00                               	add    rax,0x5f48
  6d0f39:	48 89 c7                                        	mov    rdi,rax
  6d0f3c:	e8 03 14 e2 ff                                  	call   4f2344 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x94c2>
  6d0f41:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  6d0f45:	48 05 48 5f 00 00                               	add    rax,0x5f48
  6d0f4b:	48 89 c7                                        	mov    rdi,rax
  6d0f4e:	e8 59 76 00 00                                  	call   6d85ac <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe2a2>
  6d0f53:	b8 01 00 00 00                                  	mov    eax,0x1
  6d0f58:	eb 05                                           	jmp    6d0f5f <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6c55>
  6d0f5a:	b8 00 00 00 00                                  	mov    eax,0x0
  6d0f5f:	c9                                              	leave
  6d0f60:	c3                                              	ret
