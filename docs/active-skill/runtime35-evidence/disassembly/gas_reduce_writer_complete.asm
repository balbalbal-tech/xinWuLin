
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000007223d8 <_ZN17KSpecialAttribute13GasCostReduceEiP4KNpci@@Base>:
  7223d8:	55                   	push   rbp
  7223d9:	48 89 e5             	mov    rbp,rsp
  7223dc:	53                   	push   rbx
  7223dd:	48 83 ec 28          	sub    rsp,0x28
  7223e1:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  7223e5:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  7223e8:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  7223ec:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  7223ef:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  7223f3:	0f 8e 8e 00 00 00    	jle    722487 <_ZN17KSpecialAttribute13GasCostReduceEiP4KNpci@@Base+0xaf>
  7223f9:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  7223fd:	74 64                	je     722463 <_ZN17KSpecialAttribute13GasCostReduceEiP4KNpci@@Base+0x8b>
  7223ff:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  722402:	89 c2                	mov    edx,eax
  722404:	f7 da                	neg    edx
  722406:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72240a:	48 05 c0 01 00 00    	add    rax,0x1c0
  722410:	b9 01 00 00 00       	mov    ecx,0x1
  722415:	be 0e 01 00 00       	mov    esi,0x10e
  72241a:	48 89 c7             	mov    rdi,rax
  72241d:	e8 be 87 ee ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  722422:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  722426:	48 05 c0 01 00 00    	add    rax,0x1c0
  72242c:	be 0e 01 00 00       	mov    esi,0x10e
  722431:	48 89 c7             	mov    rdi,rax
  722434:	e8 01 24 db ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  722439:	c1 e8 1f             	shr    eax,0x1f
  72243c:	84 c0                	test   al,al
  72243e:	74 48                	je     722488 <_ZN17KSpecialAttribute13GasCostReduceEiP4KNpci@@Base+0xb0>
  722440:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  722444:	48 05 c0 01 00 00    	add    rax,0x1c0
  72244a:	b9 00 00 00 00       	mov    ecx,0x0
  72244f:	ba 00 00 00 00       	mov    edx,0x0
  722454:	be 0e 01 00 00       	mov    esi,0x10e
  722459:	48 89 c7             	mov    rdi,rax
  72245c:	e8 7f 87 ee ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  722461:	eb 25                	jmp    722488 <_ZN17KSpecialAttribute13GasCostReduceEiP4KNpci@@Base+0xb0>
  722463:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  722467:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  72246e:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  722471:	b9 01 00 00 00       	mov    ecx,0x1
  722476:	89 c2                	mov    edx,eax
  722478:	be 0e 01 00 00       	mov    esi,0x10e
  72247d:	48 89 df             	mov    rdi,rbx
  722480:	e8 5b 87 ee ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  722485:	eb 01                	jmp    722488 <_ZN17KSpecialAttribute13GasCostReduceEiP4KNpci@@Base+0xb0>
  722487:	90                   	nop
  722488:	48 83 c4 28          	add    rsp,0x28
  72248c:	5b                   	pop    rbx
  72248d:	c9                   	leave
  72248e:	c3                   	ret
