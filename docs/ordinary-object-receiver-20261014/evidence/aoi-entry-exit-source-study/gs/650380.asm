
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000650380 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x5860>:
  650380:	55                                              	push   rbp
  650381:	48 89 e5                                        	mov    rbp,rsp
  650384:	53                                              	push   rbx
  650385:	48 83 ec 38                                     	sub    rsp,0x38
  650389:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  65038d:	89 75 e4                                        	mov    DWORD PTR [rbp-0x1c],esi
  650390:	48 89 55 d8                                     	mov    QWORD PTR [rbp-0x28],rdx
  650394:	48 89 4d d0                                     	mov    QWORD PTR [rbp-0x30],rcx
  650398:	4c 89 45 c8                                     	mov    QWORD PTR [rbp-0x38],r8
  65039c:	8b 55 e4                                        	mov    edx,DWORD PTR [rbp-0x1c]
  65039f:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6503a3:	48 63 d2                                        	movsxd rdx,edx
  6503a6:	48 c1 e2 04                                     	shl    rdx,0x4
  6503aa:	48 8b 04 02                                     	mov    rax,QWORD PTR [rdx+rax*1]
  6503ae:	48 85 c0                                        	test   rax,rax
  6503b1:	0f 84 99 00 00 00                               	je     650450 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x5930>
  6503b7:	8b 55 e4                                        	mov    edx,DWORD PTR [rbp-0x1c]
  6503ba:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6503be:	48 63 d2                                        	movsxd rdx,edx
  6503c1:	48 c1 e2 04                                     	shl    rdx,0x4
  6503c5:	48 8b 04 02                                     	mov    rax,QWORD PTR [rdx+rax*1]
  6503c9:	83 e0 01                                        	and    eax,0x1
  6503cc:	84 c0                                           	test   al,al
  6503ce:	74 3e                                           	je     65040e <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x58ee>
  6503d0:	8b 55 e4                                        	mov    edx,DWORD PTR [rbp-0x1c]
  6503d3:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6503d7:	48 63 d2                                        	movsxd rdx,edx
  6503da:	48 c1 e2 04                                     	shl    rdx,0x4
  6503de:	48 01 d0                                        	add    rax,rdx
  6503e1:	48 83 c0 08                                     	add    rax,0x8
  6503e5:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  6503e8:	48 03 45 e8                                     	add    rax,QWORD PTR [rbp-0x18]
  6503ec:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  6503ef:	8b 4d e4                                        	mov    ecx,DWORD PTR [rbp-0x1c]
  6503f2:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6503f6:	48 63 c9                                        	movsxd rcx,ecx
  6503f9:	48 c1 e1 04                                     	shl    rcx,0x4
  6503fd:	48 8b 04 01                                     	mov    rax,QWORD PTR [rcx+rax*1]
  650401:	48 83 e8 01                                     	sub    rax,0x1
  650405:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  650409:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  65040c:	eb 12                                           	jmp    650420 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x5900>
  65040e:	8b 55 e4                                        	mov    edx,DWORD PTR [rbp-0x1c]
  650411:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  650415:	48 63 d2                                        	movsxd rdx,edx
  650418:	48 c1 e2 04                                     	shl    rdx,0x4
  65041c:	48 8b 04 02                                     	mov    rax,QWORD PTR [rdx+rax*1]
  650420:	8b 4d e4                                        	mov    ecx,DWORD PTR [rbp-0x1c]
  650423:	48 8b 55 e8                                     	mov    rdx,QWORD PTR [rbp-0x18]
  650427:	48 63 c9                                        	movsxd rcx,ecx
  65042a:	48 c1 e1 04                                     	shl    rcx,0x4
  65042e:	48 01 ca                                        	add    rdx,rcx
  650431:	48 83 c2 08                                     	add    rdx,0x8
  650435:	48 8b 12                                        	mov    rdx,QWORD PTR [rdx]
  650438:	48 89 d3                                        	mov    rbx,rdx
  65043b:	48 03 5d e8                                     	add    rbx,QWORD PTR [rbp-0x18]
  65043f:	48 8b 4d c8                                     	mov    rcx,QWORD PTR [rbp-0x38]
  650443:	48 8b 55 d0                                     	mov    rdx,QWORD PTR [rbp-0x30]
  650447:	48 8b 75 d8                                     	mov    rsi,QWORD PTR [rbp-0x28]
  65044b:	48 89 df                                        	mov    rdi,rbx
  65044e:	ff d0                                           	call   rax
  650450:	48 83 c4 38                                     	add    rsp,0x38
  650454:	5b                                              	pop    rbx
  650455:	c9                                              	leave
  650456:	c3                                              	ret
