
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000714636 <_ZN17KSpecialAttribute15AddStaminaPointEiP4KNpci@@Base>:
  714636:	55                   	push   rbp
  714637:	48 89 e5             	mov    rbp,rsp
  71463a:	53                   	push   rbx
  71463b:	48 83 ec 38          	sub    rsp,0x38
  71463f:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  714643:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  714646:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  71464a:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  71464d:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  714651:	74 4d                	je     7146a0 <_ZN17KSpecialAttribute15AddStaminaPointEiP4KNpci@@Base+0x6a>
  714653:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  714657:	48 05 c0 01 00 00    	add    rax,0x1c0
  71465d:	be 11 00 00 00       	mov    esi,0x11
  714662:	48 89 c7             	mov    rdi,rax
  714665:	e8 d0 01 dc ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  71466a:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  71466d:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  714670:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  714673:	7e 06                	jle    71467b <_ZN17KSpecialAttribute15AddStaminaPointEiP4KNpci@@Base+0x45>
  714675:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  714678:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  71467b:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  71467e:	89 c2                	mov    edx,eax
  714680:	f7 da                	neg    edx
  714682:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  714686:	48 05 c0 01 00 00    	add    rax,0x1c0
  71468c:	b9 01 00 00 00       	mov    ecx,0x1
  714691:	be 11 00 00 00       	mov    esi,0x11
  714696:	48 89 c7             	mov    rdi,rax
  714699:	e8 42 65 ef ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  71469e:	eb 69                	jmp    714709 <_ZN17KSpecialAttribute15AddStaminaPointEiP4KNpci@@Base+0xd3>
  7146a0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  7146a4:	48 05 c0 01 00 00    	add    rax,0x1c0
  7146aa:	be 10 00 00 00       	mov    esi,0x10
  7146af:	48 89 c7             	mov    rdi,rax
  7146b2:	e8 83 01 dc ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  7146b7:	89 c3                	mov    ebx,eax
  7146b9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  7146bd:	48 05 c0 01 00 00    	add    rax,0x1c0
  7146c3:	be 11 00 00 00       	mov    esi,0x11
  7146c8:	48 89 c7             	mov    rdi,rax
  7146cb:	e8 6a 01 dc ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  7146d0:	89 da                	mov    edx,ebx
  7146d2:	29 c2                	sub    edx,eax
  7146d4:	89 d0                	mov    eax,edx
  7146d6:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  7146d9:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  7146dc:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  7146df:	7e 06                	jle    7146e7 <_ZN17KSpecialAttribute15AddStaminaPointEiP4KNpci@@Base+0xb1>
  7146e1:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  7146e4:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  7146e7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  7146eb:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  7146f2:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  7146f5:	b9 01 00 00 00       	mov    ecx,0x1
  7146fa:	89 c2                	mov    edx,eax
  7146fc:	be 11 00 00 00       	mov    esi,0x11
  714701:	48 89 df             	mov    rdi,rbx
  714704:	e8 d7 64 ef ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  714709:	48 83 c4 38          	add    rsp,0x38
  71470d:	5b                   	pop    rbx
  71470e:	c9                   	leave
  71470f:	c3                   	ret
