
/workspace/scratch/82170c2f696a/gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000096a490 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c1a5>:
  96a490:	55                   	push   rbp
  96a491:	48 89 e5             	mov    rbp,rsp
  96a494:	48 81 ec d0 00 00 00 	sub    rsp,0xd0
  96a49b:	48 89 bd 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rdi
  96a4a2:	48 89 b5 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rsi
  96a4a9:	48 89 95 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rdx
  96a4b0:	89 8d 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],ecx
  96a4b6:	4c 89 85 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],r8
  96a4bd:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  96a4c4:	48 83 bd 60 ff ff ff 00 	cmp    QWORD PTR [rbp-0xa0],0x0
  96a4cc:	0f 84 de 01 00 00    	je     96a6b0 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c3c5>
  96a4d2:	48 83 bd 58 ff ff ff 00 	cmp    QWORD PTR [rbp-0xa8],0x0
  96a4da:	0f 84 d0 01 00 00    	je     96a6b0 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c3c5>
  96a4e0:	48 8d 45 80          	lea    rax,[rbp-0x80]
  96a4e4:	48 89 c7             	mov    rdi,rax
  96a4e7:	e8 dc 5f 00 00       	call   9704c8 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x421dd>
  96a4ec:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  96a4f3:	48 8b 8d 60 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa0]
  96a4fa:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  96a501:	48 89 ce             	mov    rsi,rcx
  96a504:	48 89 c7             	mov    rdi,rax
  96a507:	e8 da 01 00 00       	call   96a6e6 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c3fb>
  96a50c:	89 85 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],eax
  96a512:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  96a519:	48 8d 50 08          	lea    rdx,[rax+0x8]
  96a51d:	48 8d 85 7c ff ff ff 	lea    rax,[rbp-0x84]
  96a524:	48 89 c6             	mov    rsi,rax
  96a527:	48 89 d7             	mov    rdi,rdx
  96a52a:	e8 b9 5f 00 00       	call   9704e8 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x421fd>
  96a52f:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  96a536:	8b 85 54 ff ff ff    	mov    eax,DWORD PTR [rbp-0xac]
  96a53c:	89 45 80             	mov    DWORD PTR [rbp-0x80],eax
  96a53f:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  96a546:	48 89 45 88          	mov    QWORD PTR [rbp-0x78],rax
  96a54a:	48 83 bd 48 ff ff ff 00 	cmp    QWORD PTR [rbp-0xb8],0x0
  96a552:	75 35                	jne    96a589 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c29e>
  96a554:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  96a55b:	48 89 c7             	mov    rdi,rax
  96a55e:	e8 df 2c ff ff       	call   95d242 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x2ef57>
  96a563:	3b 85 54 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xac]
  96a569:	75 1e                	jne    96a589 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c29e>
  96a56b:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  96a572:	48 89 c7             	mov    rdi,rax
  96a575:	e8 c8 2c ff ff       	call   95d242 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x2ef57>
  96a57a:	3b 85 54 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xac]
  96a580:	75 07                	jne    96a589 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c29e>
  96a582:	b8 01 00 00 00       	mov    eax,0x1
  96a587:	eb 05                	jmp    96a58e <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c2a3>
  96a589:	b8 00 00 00 00       	mov    eax,0x0
  96a58e:	84 c0                	test   al,al
  96a590:	74 57                	je     96a5e9 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c2fe>
  96a592:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  96a599:	48 83 c0 08          	add    rax,0x8
  96a59d:	48 89 c7             	mov    rdi,rax
  96a5a0:	e8 69 5f 00 00       	call   97050e <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x42223>
  96a5a5:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  96a5a9:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  96a5ad:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  96a5b4:	48 89 d6             	mov    rsi,rdx
  96a5b7:	48 89 c7             	mov    rdi,rax
  96a5ba:	e8 c7 5f 00 00       	call   970586 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x4229b>
  96a5bf:	84 c0                	test   al,al
  96a5c1:	0f 84 e2 00 00 00    	je     96a6a9 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c3be>
  96a5c7:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  96a5ce:	48 8d 50 08          	lea    rdx,[rax+0x8]
  96a5d2:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  96a5d9:	48 89 c6             	mov    rsi,rax
  96a5dc:	48 89 d7             	mov    rdi,rdx
  96a5df:	e8 7c 5f 00 00       	call   970560 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x42275>
  96a5e4:	e9 c0 00 00 00       	jmp    96a6a9 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c3be>
  96a5e9:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  96a5f0:	48 83 c0 08          	add    rax,0x8
  96a5f4:	48 89 c7             	mov    rdi,rax
  96a5f7:	e8 12 5f 00 00       	call   97050e <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x42223>
  96a5fc:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  96a600:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  96a604:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  96a60b:	48 89 d6             	mov    rsi,rdx
  96a60e:	48 89 c7             	mov    rdi,rax
  96a611:	e8 12 5f 00 00       	call   970528 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x4223d>
  96a616:	84 c0                	test   al,al
  96a618:	74 70                	je     96a68a <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c39f>
  96a61a:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  96a61e:	48 8d 8d 7c ff ff ff 	lea    rcx,[rbp-0x84]
  96a625:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  96a629:	48 89 ce             	mov    rsi,rcx
  96a62c:	48 89 c7             	mov    rdi,rax
  96a62f:	e8 74 5f 00 00       	call   9705a8 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x422bd>
  96a634:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  96a638:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  96a63c:	48 89 d6             	mov    rsi,rdx
  96a63f:	48 89 c7             	mov    rdi,rax
  96a642:	e8 97 5f 00 00       	call   9705de <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x422f3>
  96a647:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  96a64e:	48 8d 50 08          	lea    rdx,[rax+0x8]
  96a652:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  96a656:	48 89 c6             	mov    rsi,rax
  96a659:	48 89 d7             	mov    rdi,rdx
  96a65c:	e8 af 5f 00 00       	call   970610 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x42325>
  96a661:	48 89 c1             	mov    rcx,rax
  96a664:	89 d0                	mov    eax,edx
  96a666:	48 89 8d 30 ff ff ff 	mov    QWORD PTR [rbp-0xd0],rcx
  96a66d:	89 85 38 ff ff ff    	mov    DWORD PTR [rbp-0xc8],eax
  96a673:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  96a67a:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  96a67e:	0f b6 85 38 ff ff ff 	movzx  eax,BYTE PTR [rbp-0xc8]
  96a685:	88 45 b8             	mov    BYTE PTR [rbp-0x48],al
  96a688:	eb 1f                	jmp    96a6a9 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c3be>
  96a68a:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  96a691:	48 89 c7             	mov    rdi,rax
  96a694:	e8 b1 5e 00 00       	call   97054a <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x4225f>
  96a699:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  96a69d:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  96a6a1:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  96a6a5:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  96a6a9:	c7 45 fc 01 00 00 00 	mov    DWORD PTR [rbp-0x4],0x1
  96a6b0:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  96a6b3:	c9                   	leave
  96a6b4:	c3                   	ret
