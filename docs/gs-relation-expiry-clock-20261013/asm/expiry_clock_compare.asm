
/workspace/scratch/82170c2f696a/gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000096a410 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c125>:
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
