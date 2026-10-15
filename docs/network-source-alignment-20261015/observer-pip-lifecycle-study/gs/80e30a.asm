
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000080e30a <_ZN8KPiPCoreD1Ev@@Base+0x4f4>:
  80e30a:	55                                              	push   rbp
  80e30b:	48 89 e5                                        	mov    rbp,rsp
  80e30e:	48 83 ec 30                                     	sub    rsp,0x30
  80e312:	48 89 7d d8                                     	mov    QWORD PTR [rbp-0x28],rdi
  80e316:	48 89 75 d0                                     	mov    QWORD PTR [rbp-0x30],rsi
  80e31a:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  80e31e:	48 83 c0 10                                     	add    rax,0x10
  80e322:	48 89 c7                                        	mov    rdi,rax
  80e325:	e8 54 55 ce ff                                  	call   4f387e <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x4d8>
  80e32a:	48 89 45 e0                                     	mov    QWORD PTR [rbp-0x20],rax
  80e32e:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  80e332:	48 8d 90 fc 02 00 00                            	lea    rdx,[rax+0x2fc]
  80e339:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  80e33d:	48 83 c0 10                                     	add    rax,0x10
  80e341:	48 89 d6                                        	mov    rsi,rdx
  80e344:	48 89 c7                                        	mov    rdi,rax
  80e347:	e8 0c 55 ce ff                                  	call   4f3858 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x4b2>
  80e34c:	48 89 45 f0                                     	mov    QWORD PTR [rbp-0x10],rax
  80e350:	48 8d 55 e0                                     	lea    rdx,[rbp-0x20]
  80e354:	48 8d 45 f0                                     	lea    rax,[rbp-0x10]
  80e358:	48 89 d6                                        	mov    rsi,rdx
  80e35b:	48 89 c7                                        	mov    rdi,rax
  80e35e:	e8 5b cc d3 ff                                  	call   54afbe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x196f0>
  80e363:	84 c0                                           	test   al,al
  80e365:	74 50                                           	je     80e3b7 <_ZN8KPiPCoreD1Ev@@Base+0x5a1>
  80e367:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  80e36b:	48 8d 90 fc 02 00 00                            	lea    rdx,[rax+0x2fc]
  80e372:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  80e376:	48 83 c0 10                                     	add    rax,0x10
  80e37a:	48 89 d6                                        	mov    rsi,rdx
  80e37d:	48 89 c7                                        	mov    rdi,rax
  80e380:	e8 eb 53 ce ff                                  	call   4f3770 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x3ca>
  80e385:	8b 10                                           	mov    edx,DWORD PTR [rax]
  80e387:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  80e38b:	48 8b 40 08                                     	mov    rax,QWORD PTR [rax+0x8]
  80e38f:	89 d6                                           	mov    esi,edx
  80e391:	48 89 c7                                        	mov    rdi,rax
  80e394:	e8 d7 6b e6 ff                                  	call   674f70 <_ZN16iCoreServerShellD1Ev@@Base+0x1250>
  80e399:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  80e39d:	48 8d 90 fc 02 00 00                            	lea    rdx,[rax+0x2fc]
  80e3a4:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  80e3a8:	48 83 c0 10                                     	add    rax,0x10
  80e3ac:	48 89 d6                                        	mov    rsi,rdx
  80e3af:	48 89 c7                                        	mov    rdi,rax
  80e3b2:	e8 99 85 e0 ff                                  	call   616950 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x173bc>
  80e3b7:	c9                                              	leave
  80e3b8:	c3                                              	ret
