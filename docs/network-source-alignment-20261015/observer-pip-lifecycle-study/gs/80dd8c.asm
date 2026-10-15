
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000080dd8c <_ZN8KTrigger14CommandTriggerEP11KCoreObjectji@@Base+0x129ba>:
  80dd8c:	55                                              	push   rbp
  80dd8d:	48 89 e5                                        	mov    rbp,rsp
  80dd90:	41 55                                           	push   r13
  80dd92:	41 54                                           	push   r12
  80dd94:	53                                              	push   rbx
  80dd95:	48 83 ec 18                                     	sub    rsp,0x18
  80dd99:	48 89 7d d8                                     	mov    QWORD PTR [rbp-0x28],rdi
  80dd9d:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  80dda1:	48 83 c0 10                                     	add    rax,0x10
  80dda5:	48 89 c7                                        	mov    rdi,rax
  80dda8:	e8 11 61 ce ff                                  	call   4f3ebe <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xb18>
  80ddad:	bf 20 00 00 00                                  	mov    edi,0x20
  80ddb2:	e8 49 72 b4 00                                  	call   1355000 <_Znam@@Base>
  80ddb7:	48 89 c3                                        	mov    rbx,rax
  80ddba:	48 89 d8                                        	mov    rax,rbx
  80ddbd:	48 89 c7                                        	mov    rdi,rax
  80ddc0:	e8 f3 5e e6 ff                                  	call   673cb8 <_ZN16KProtocolProcess14C2S_ActiveCodeEiPhi@@Base+0x75f4>
  80ddc5:	eb 16                                           	jmp    80dddd <_ZN8KTrigger14CommandTriggerEP11KCoreObjectji@@Base+0x12a0b>
  80ddc7:	41 89 d4                                        	mov    r12d,edx
  80ddca:	49 89 c5                                        	mov    r13,rax
  80ddcd:	48 89 df                                        	mov    rdi,rbx
  80ddd0:	e8 eb 65 b4 00                                  	call   13543c0 <_ZdaPv@@Base>
  80ddd5:	4c 89 e8                                        	mov    rax,r13
  80ddd8:	49 63 d4                                        	movsxd rdx,r12d
  80dddb:	eb 16                                           	jmp    80ddf3 <_ZN8KTrigger14CommandTriggerEP11KCoreObjectji@@Base+0x12a21>
  80dddd:	48 89 da                                        	mov    rdx,rbx
  80dde0:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  80dde4:	48 89 50 08                                     	mov    QWORD PTR [rax+0x8],rdx
  80dde8:	48 83 c4 18                                     	add    rsp,0x18
  80ddec:	5b                                              	pop    rbx
  80dded:	41 5c                                           	pop    r12
  80ddef:	41 5d                                           	pop    r13
  80ddf1:	c9                                              	leave
  80ddf2:	c3                                              	ret
  80ddf3:	89 d3                                           	mov    ebx,edx
  80ddf5:	49 89 c4                                        	mov    r12,rax
  80ddf8:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  80ddfc:	48 83 c0 10                                     	add    rax,0x10
  80de00:	48 89 c7                                        	mov    rdi,rax
  80de03:	e8 9e 55 ce ff                                  	call   4f33a6 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base>
  80de08:	4c 89 e0                                        	mov    rax,r12
  80de0b:	48 63 d3                                        	movsxd rdx,ebx
  80de0e:	48 89 c7                                        	mov    rdi,rax
  80de11:	e8 12 da c3 ff                                  	call   44b828 <_Unwind_Resume@plt>
