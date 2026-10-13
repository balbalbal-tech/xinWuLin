
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000009693fe <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3b113>:
  9693fe:	55                   	push   rbp
  9693ff:	48 89 e5             	mov    rbp,rsp
  969402:	48 83 ec 10          	sub    rsp,0x10
  969406:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  96940a:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  96940e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  969412:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  969416:	48 89 d6             	mov    rsi,rdx
  969419:	48 89 c7             	mov    rdi,rax
  96941c:	e8 51 06 00 00       	call   969a72 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3b787>
  969421:	c9                   	leave
  969422:	c3                   	ret
  969423:	90                   	nop
  969424:	55                   	push   rbp
  969425:	48 89 e5             	mov    rbp,rsp
  969428:	48 83 ec 10          	sub    rsp,0x10
  96942c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  969430:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  969434:	48 89 c7             	mov    rdi,rax
  969437:	e8 f0 06 00 00       	call   969b2c <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3b841>
  96943c:	c9                   	leave
  96943d:	c3                   	ret
  96943e:	55                   	push   rbp
  96943f:	48 89 e5             	mov    rbp,rsp
  969442:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  969446:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  96944a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  96944e:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  969451:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  969455:	48 8b 00             	mov    rax,QWORD PTR [rax]
  969458:	48 39 c2             	cmp    rdx,rax
  96945b:	0f 94 c0             	sete   al
  96945e:	c9                   	leave
  96945f:	c3                   	ret
  969460:	55                   	push   rbp
  969461:	48 89 e5             	mov    rbp,rsp
  969464:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  969468:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  96946c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  96946f:	48 83 c0 20          	add    rax,0x20
  969473:	c9                   	leave
  969474:	c3                   	ret
  969475:	90                   	nop
