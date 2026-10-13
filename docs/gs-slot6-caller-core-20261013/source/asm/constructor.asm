
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000052f1e4 <_ZN15KPlayerEventManD1Ev@@Base+0x1f18e>:
  52f1e4:	55                                              	push   rbp
  52f1e5:	48 89 e5                                        	mov    rbp,rsp
  52f1e8:	41 54                                           	push   r12
  52f1ea:	53                                              	push   rbx
  52f1eb:	48 83 ec 10                                     	sub    rsp,0x10
  52f1ef:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  52f1f3:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f1f7:	48 05 50 01 00 00                               	add    rax,0x150
  52f1fd:	48 89 c7                                        	mov    rdi,rax
  52f200:	e8 05 a0 00 00                                  	call   53920a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x793c>
  52f205:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f209:	be 00 00 00 00                                  	mov    esi,0x0
  52f20e:	48 89 c7                                        	mov    rdi,rax
  52f211:	e8 8c 01 00 00                                  	call   52f3a2 <_ZN15KPlayerEventManD1Ev@@Base+0x1f34c>
  52f216:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f21a:	ba a0 00 00 00                                  	mov    edx,0xa0
  52f21f:	be 00 00 00 00                                  	mov    esi,0x0
  52f224:	48 89 c7                                        	mov    rdi,rax
  52f227:	e8 3c c0 f1 ff                                  	call   44b268 <memset@plt>
  52f22c:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f230:	48 8b 15 a9 ee 95 01                            	mov    rdx,QWORD PTR [rip+0x195eea9]        # 1e8e0e0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x195c812>
  52f237:	48 89 10                                        	mov    QWORD PTR [rax],rdx
  52f23a:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f23e:	48 c7 40 08 00 00 00 00                         	mov    QWORD PTR [rax+0x8],0x0
  52f246:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f24a:	48 8b 15 3f e9 95 01                            	mov    rdx,QWORD PTR [rip+0x195e93f]        # 1e8db90 <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x195df28>
  52f251:	48 89 50 10                                     	mov    QWORD PTR [rax+0x10],rdx
  52f255:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f259:	48 c7 40 18 00 00 00 00                         	mov    QWORD PTR [rax+0x18],0x0
  52f261:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f265:	48 8b 15 e4 aa 95 01                            	mov    rdx,QWORD PTR [rip+0x195aae4]        # 1e89d50 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x1959dbc>
  52f26c:	48 89 50 20                                     	mov    QWORD PTR [rax+0x20],rdx
  52f270:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f274:	48 c7 40 28 00 00 00 00                         	mov    QWORD PTR [rax+0x28],0x0
  52f27c:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f280:	48 8b 15 21 be 95 01                            	mov    rdx,QWORD PTR [rip+0x195be21]        # 1e8b0a8 <_ZN16KPlayerSyncCheck14CheckSyncElem3EP4KNpc@@Base+0x195adb0>
  52f287:	48 89 50 30                                     	mov    QWORD PTR [rax+0x30],rdx
  52f28b:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f28f:	48 c7 40 38 00 00 00 00                         	mov    QWORD PTR [rax+0x38],0x0
  52f297:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f29b:	48 8b 15 ae e9 95 01                            	mov    rdx,QWORD PTR [rip+0x195e9ae]        # 1e8dc50 <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x195d670>
  52f2a2:	48 89 50 40                                     	mov    QWORD PTR [rax+0x40],rdx
  52f2a6:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f2aa:	48 c7 40 48 00 00 00 00                         	mov    QWORD PTR [rax+0x48],0x0
  52f2b2:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f2b6:	48 8b 15 9b d1 95 01                            	mov    rdx,QWORD PTR [rip+0x195d19b]        # 1e8c458 <_ZN16KPlayerSyncCheck14CheckSyncElem5EP4KNpc@@Base+0x195ba54>
  52f2bd:	48 89 50 50                                     	mov    QWORD PTR [rax+0x50],rdx
  52f2c1:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f2c5:	48 c7 40 58 00 00 00 00                         	mov    QWORD PTR [rax+0x58],0x0
  52f2cd:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f2d1:	48 8b 15 80 ed 95 01                            	mov    rdx,QWORD PTR [rip+0x195ed80]        # 1e8e058 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x195d0a2>
  52f2d8:	48 89 50 60                                     	mov    QWORD PTR [rax+0x60],rdx
  52f2dc:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f2e0:	48 c7 40 68 00 00 00 00                         	mov    QWORD PTR [rax+0x68],0x0
  52f2e8:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f2ec:	48 8b 15 7d a4 95 01                            	mov    rdx,QWORD PTR [rip+0x195a47d]        # 1e89770 <_ZN16KPlayerSyncCheck21CheckSyncCampRelationEP4KNpc@@Base+0x19581d6>
  52f2f3:	48 89 50 70                                     	mov    QWORD PTR [rax+0x70],rdx
  52f2f7:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f2fb:	48 c7 40 78 00 00 00 00                         	mov    QWORD PTR [rax+0x78],0x0
  52f303:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f307:	48 8b 15 c2 a2 95 01                            	mov    rdx,QWORD PTR [rip+0x195a2c2]        # 1e895d0 <_ZN16KPlayerSyncCheck14CheckSyncElem8EP4KNpc@@Base+0x1957e0a>
  52f30e:	48 89 90 80 00 00 00                            	mov    QWORD PTR [rax+0x80],rdx
  52f315:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f319:	48 c7 80 88 00 00 00 00 00 00 00                	mov    QWORD PTR [rax+0x88],0x0
  52f324:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f328:	48 8b 15 69 e9 95 01                            	mov    rdx,QWORD PTR [rip+0x195e969]        # 1e8dc98 <_ZN16KPlayerSyncCheck14CheckSyncElem9EP4KNpc@@Base+0x195c4c4>
  52f32f:	48 89 90 90 00 00 00                            	mov    QWORD PTR [rax+0x90],rdx
  52f336:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f33a:	48 c7 80 98 00 00 00 00 00 00 00                	mov    QWORD PTR [rax+0x98],0x0
  52f345:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f349:	c7 80 a0 00 00 00 00 00 00 00                   	mov    DWORD PTR [rax+0xa0],0x0
  52f353:	48 83 c4 10                                     	add    rsp,0x10
  52f357:	5b                                              	pop    rbx
  52f358:	41 5c                                           	pop    r12
  52f35a:	c9                                              	leave
  52f35b:	c3                                              	ret
  52f35c:	89 d3                                           	mov    ebx,edx
  52f35e:	49 89 c4                                        	mov    r12,rax
  52f361:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  52f365:	48 05 50 01 00 00                               	add    rax,0x150
  52f36b:	48 89 c7                                        	mov    rdi,rax
  52f36e:	e8 b1 9e 00 00                                  	call   539224 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7956>
  52f373:	4c 89 e0                                        	mov    rax,r12
  52f376:	48 63 d3                                        	movsxd rdx,ebx
  52f379:	48 89 c7                                        	mov    rdi,rax
  52f37c:	e8 a7 c4 f1 ff                                  	call   44b828 <_Unwind_Resume@plt>
