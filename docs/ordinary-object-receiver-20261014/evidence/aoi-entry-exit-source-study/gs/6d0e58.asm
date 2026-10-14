
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006d0e58 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6b4e>:
  6d0e58:	55                                              	push   rbp
  6d0e59:	48 89 e5                                        	mov    rbp,rsp
  6d0e5c:	48 83 ec 20                                     	sub    rsp,0x20
  6d0e60:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  6d0e64:	89 75 e4                                        	mov    DWORD PTR [rbp-0x1c],esi
  6d0e67:	83 7d e4 00                                     	cmp    DWORD PTR [rbp-0x1c],0x0
  6d0e6b:	7e 6f                                           	jle    6d0edc <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6bd2>
  6d0e6d:	81 7d e4 07 07 00 00                            	cmp    DWORD PTR [rbp-0x1c],0x707
  6d0e74:	7f 66                                           	jg     6d0edc <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6bd2>
  6d0e76:	48 8b 05 4b d6 7b 01                            	mov    rax,QWORD PTR [rip+0x17bd64b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6d0e7d:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  6d0e84:	8b 55 e4                                        	mov    edx,DWORD PTR [rbp-0x1c]
  6d0e87:	89 d6                                           	mov    esi,edx
  6d0e89:	48 89 c7                                        	mov    rdi,rax
  6d0e8c:	e8 ab 40 e0 ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  6d0e91:	48 89 45 f8                                     	mov    QWORD PTR [rbp-0x8],rax
  6d0e95:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  6d0e99:	8b 80 64 5f 00 00                               	mov    eax,DWORD PTR [rax+0x5f64]
  6d0e9f:	85 c0                                           	test   eax,eax
  6d0ea1:	75 39                                           	jne    6d0edc <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6bd2>
  6d0ea3:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  6d0ea7:	48 8d 90 48 5f 00 00                            	lea    rdx,[rax+0x5f48]
  6d0eae:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6d0eb2:	48 05 c8 00 00 00                               	add    rax,0xc8
  6d0eb8:	48 89 d6                                        	mov    rsi,rdx
  6d0ebb:	48 89 c7                                        	mov    rdi,rax
  6d0ebe:	e8 4d 39 e0 ff                                  	call   4d4810 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15796>
  6d0ec3:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  6d0ec7:	48 05 48 5f 00 00                               	add    rax,0x5f48
  6d0ecd:	48 89 c7                                        	mov    rdi,rax
  6d0ed0:	e8 bb 76 00 00                                  	call   6d8590 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe286>
  6d0ed5:	b8 01 00 00 00                                  	mov    eax,0x1
  6d0eda:	eb 05                                           	jmp    6d0ee1 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6bd7>
  6d0edc:	b8 00 00 00 00                                  	mov    eax,0x0
  6d0ee1:	c9                                              	leave
  6d0ee2:	c3                                              	ret
