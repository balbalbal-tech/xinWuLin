
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000009704e8 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x421fd>:
  9704e8:	55                   	push   rbp
  9704e9:	48 89 e5             	mov    rbp,rsp
  9704ec:	48 83 ec 10          	sub    rsp,0x10
  9704f0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  9704f4:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  9704f8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  9704fc:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  970500:	48 89 d6             	mov    rsi,rdx
  970503:	48 89 c7             	mov    rdi,rax
  970506:	e8 4d 01 00 00       	call   970658 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x4236d>
  97050b:	c9                   	leave
  97050c:	c3                   	ret
  97050d:	90                   	nop
  97050e:	55                   	push   rbp
  97050f:	48 89 e5             	mov    rbp,rsp
  970512:	48 83 ec 10          	sub    rsp,0x10
  970516:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  97051a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  97051e:	48 89 c7             	mov    rdi,rax
  970521:	e8 e8 01 00 00       	call   97070e <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x42423>
  970526:	c9                   	leave
  970527:	c3                   	ret
  970528:	55                   	push   rbp
  970529:	48 89 e5             	mov    rbp,rsp
  97052c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  970530:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  970534:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  970538:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  97053b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  97053f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  970542:	48 39 c2             	cmp    rdx,rax
  970545:	0f 94 c0             	sete   al
  970548:	c9                   	leave
  970549:	c3                   	ret
  97054a:	55                   	push   rbp
  97054b:	48 89 e5             	mov    rbp,rsp
  97054e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  970552:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  970556:	48 8b 00             	mov    rax,QWORD PTR [rax]
  970559:	48 83 c0 20          	add    rax,0x20
  97055d:	c9                   	leave
  97055e:	c3                   	ret
  97055f:	90                   	nop
  970560:	55                   	push   rbp
  970561:	48 89 e5             	mov    rbp,rsp
  970564:	48 83 ec 10          	sub    rsp,0x10
  970568:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  97056c:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  970570:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  970574:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  970578:	48 89 d6             	mov    rsi,rdx
  97057b:	48 89 c7             	mov    rdi,rax
  97057e:	e8 b7 01 00 00       	call   97073a <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x4244f>
  970583:	c9                   	leave
  970584:	c3                   	ret
  970585:	90                   	nop
