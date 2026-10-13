
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000009693c0 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3b0d5>:
  9693c0:	55                   	push   rbp
  9693c1:	48 89 e5             	mov    rbp,rsp
  9693c4:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  9693c8:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  9693cb:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  9693cf:	78 25                	js     9693f6 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3b10b>
  9693d1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  9693d5:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  9693d8:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  9693db:	7e 19                	jle    9693f6 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3b10b>
  9693dd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  9693e1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  9693e4:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  9693e7:	48 63 d2             	movsxd rdx,edx
  9693ea:	48 c1 e2 03          	shl    rdx,0x3
  9693ee:	48 01 d0             	add    rax,rdx
  9693f1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  9693f4:	eb 05                	jmp    9693fb <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3b110>
  9693f6:	b8 00 00 00 00       	mov    eax,0x0
  9693fb:	c9                   	leave
  9693fc:	c3                   	ret
  9693fd:	90                   	nop
