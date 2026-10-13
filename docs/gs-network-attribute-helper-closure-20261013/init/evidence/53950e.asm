
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000053950e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7c40>:
  53950e:	55                                              	push   rbp
  53950f:	48 89 e5                                        	mov    rbp,rsp
  539512:	48 83 ec 10                                     	sub    rsp,0x10
  539516:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  53951a:	48 89 75 f0                                     	mov    QWORD PTR [rbp-0x10],rsi
  53951e:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  539522:	48 89 c7                                        	mov    rdi,rax
  539525:	e8 ac ff ff ff                                  	call   5394d6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7c08>
  53952a:	48 89 c2                                        	mov    rdx,rax
  53952d:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  539531:	48 8b 48 08                                     	mov    rcx,QWORD PTR [rax+0x8]
  539535:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  539539:	48 89 ce                                        	mov    rsi,rcx
  53953c:	48 89 c7                                        	mov    rdi,rax
  53953f:	e8 a0 ff ff ff                                  	call   5394e4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7c16>
  539544:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  539548:	48 8b 55 f0                                     	mov    rdx,QWORD PTR [rbp-0x10]
  53954c:	48 89 50 08                                     	mov    QWORD PTR [rax+0x8],rdx
  539550:	c9                                              	leave
  539551:	c3                                              	ret
