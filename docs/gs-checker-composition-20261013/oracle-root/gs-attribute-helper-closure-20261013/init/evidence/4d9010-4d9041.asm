
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004d9010 <_ZN12KNpcTemplateD1Ev@@Base+0x866>:
  4d9010:	55                                              	push   rbp
  4d9011:	48 89 e5                                        	mov    rbp,rsp
  4d9014:	41 54                                           	push   r12
  4d9016:	53                                              	push   rbx
  4d9017:	48 83 ec 10                                     	sub    rsp,0x10
  4d901b:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  4d901f:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4d9023:	48 89 c7                                        	mov    rdi,rax
  4d9026:	e8 4b a3 01 00                                  	call   4f3376 <_ZN19KPlayerRestrictions27_ProcessUseItemRestrictionsEi@@Base+0x56a>
  4d902b:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4d902f:	48 8b 15 aa 49 9b 01                            	mov    rdx,QWORD PTR [rip+0x19b49aa]        # 1e8d9e0 <_ZTV7KPlayer@@Base+0x26cd00>
  4d9036:	48 8d 52 10                                     	lea    rdx,[rdx+0x10]
  4d903a:	48 89 10                                        	mov    QWORD PTR [rax],rdx
  4d903d:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
