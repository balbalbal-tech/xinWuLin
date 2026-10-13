
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000096a358 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c06d>:
  96a358:	55                   	push   rbp
  96a359:	48 89 e5             	mov    rbp,rsp
  96a35c:	48 83 ec 40          	sub    rsp,0x40
  96a360:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  96a364:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  96a368:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  96a36c:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  96a373:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  96a378:	0f 84 0d 01 00 00    	je     96a48b <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c1a0>
  96a37e:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  96a383:	0f 84 02 01 00 00    	je     96a48b <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c1a0>
  96a389:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  96a38d:	48 3b 45 c8          	cmp    rax,QWORD PTR [rbp-0x38]
  96a391:	75 0c                	jne    96a39f <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c0b4>
  96a393:	c7 45 fc 04 00 00 00 	mov    DWORD PTR [rbp-0x4],0x4
  96a39a:	e9 ec 00 00 00       	jmp    96a48b <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c1a0>
  96a39f:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  96a3a3:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  96a3a7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  96a3ab:	48 89 ce             	mov    rsi,rcx
  96a3ae:	48 89 c7             	mov    rdi,rax
  96a3b1:	e8 30 03 00 00       	call   96a6e6 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c3fb>
  96a3b6:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  96a3b9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  96a3bd:	48 8d 50 08          	lea    rdx,[rax+0x8]
  96a3c1:	48 8d 45 ec          	lea    rax,[rbp-0x14]
  96a3c5:	48 89 c6             	mov    rsi,rax
  96a3c8:	48 89 d7             	mov    rdi,rdx
  96a3cb:	e8 18 61 00 00       	call   9704e8 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x421fd>
  96a3d0:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  96a3d4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  96a3d8:	48 83 c0 08          	add    rax,0x8
  96a3dc:	48 89 c7             	mov    rdi,rax
  96a3df:	e8 2a 61 00 00       	call   97050e <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x42223>
  96a3e4:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  96a3e8:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  96a3ec:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  96a3f0:	48 89 d6             	mov    rsi,rdx
  96a3f3:	48 89 c7             	mov    rdi,rax
  96a3f6:	e8 2d 61 00 00       	call   970528 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x4223d>
  96a3fb:	84 c0                	test   al,al
  96a3fd:	74 11                	je     96a410 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c125>
  96a3ff:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  96a403:	48 89 c7             	mov    rdi,rax
  96a406:	e8 37 2e ff ff       	call   95d242 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x2ef57>
  96a40b:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  96a40e:	eb 7b                	jmp    96a48b <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c1a0>
  96a410:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  96a414:	48 89 c7             	mov    rdi,rax
  96a417:	e8 2e 61 00 00       	call   97054a <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x4225f>
  96a41c:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  96a420:	48 85 c0             	test   rax,rax
  96a423:	74 1c                	je     96a441 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c156>
  96a425:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  96a429:	48 89 c7             	mov    rdi,rax
  96a42c:	e8 19 61 00 00       	call   97054a <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x4225f>
  96a431:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  96a435:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  96a439:	48 8b 00             	mov    rax,QWORD PTR [rax]
  96a43c:	48 39 c2             	cmp    rdx,rax
  96a43f:	7e 07                	jle    96a448 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c15d>
  96a441:	b8 01 00 00 00       	mov    eax,0x1
  96a446:	eb 05                	jmp    96a44d <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c162>
  96a448:	b8 00 00 00 00       	mov    eax,0x0
  96a44d:	84 c0                	test   al,al
  96a44f:	74 14                	je     96a465 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c17a>
  96a451:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  96a455:	48 89 c7             	mov    rdi,rax
  96a458:	e8 ed 60 00 00       	call   97054a <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x4225f>
  96a45d:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  96a460:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  96a463:	eb 26                	jmp    96a48b <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c1a0>
  96a465:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  96a469:	48 8d 50 08          	lea    rdx,[rax+0x8]
  96a46d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  96a471:	48 89 c6             	mov    rsi,rax
  96a474:	48 89 d7             	mov    rdi,rdx
  96a477:	e8 e4 60 00 00       	call   970560 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x42275>
  96a47c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  96a480:	48 89 c7             	mov    rdi,rax
  96a483:	e8 ba 2d ff ff       	call   95d242 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x2ef57>
  96a488:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  96a48b:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  96a48e:	c9                   	leave
  96a48f:	c3                   	ret
