
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000096322a <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x34f3f>:
  96322a:	55                   	push   rbp
  96322b:	48 89 e5             	mov    rbp,rsp
  96322e:	48 83 ec 10          	sub    rsp,0x10
  963232:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  963236:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  963239:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  96323d:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  963240:	89 d6                	mov    esi,edx
  963242:	48 89 c7             	mov    rdi,rax
  963245:	e8 76 61 00 00       	call   9693c0 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3b0d5>
  96324a:	c9                   	leave
  96324b:	c3                   	ret
  96324c:	55                   	push   rbp
  96324d:	48 89 e5             	mov    rbp,rsp
  963250:	48 83 ec 30          	sub    rsp,0x30
  963254:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  963258:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  96325c:	48 c7 45 f8 00 00 00 00 	mov    QWORD PTR [rbp-0x8],0x0
  963264:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  963268:	48 8d 50 28          	lea    rdx,[rax+0x28]
  96326c:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  963270:	48 89 c6             	mov    rsi,rax
  963273:	48 89 d7             	mov    rdi,rdx
  963276:	e8 83 61 00 00       	call   9693fe <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3b113>
  96327b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  96327f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  963283:	48 83 c0 28          	add    rax,0x28
  963287:	48 89 c7             	mov    rdi,rax
  96328a:	e8 95 61 00 00       	call   969424 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3b139>
  96328f:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  963293:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  963297:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  96329b:	48 89 d6             	mov    rsi,rdx
  96329e:	48 89 c7             	mov    rdi,rax
  9632a1:	e8 98 61 00 00       	call   96943e <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3b153>
  9632a6:	84 c0                	test   al,al
  9632a8:	75 21                	jne    9632cb <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x34fe0>
  9632aa:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  9632ae:	48 89 c7             	mov    rdi,rax
  9632b1:	e8 aa 61 00 00       	call   969460 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3b175>
  9632b6:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  9632b9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  9632bd:	89 d6                	mov    esi,edx
  9632bf:	48 89 c7             	mov    rdi,rax
  9632c2:	e8 63 ff ff ff       	call   96322a <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x34f3f>
  9632c7:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  9632cb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  9632cf:	c9                   	leave
  9632d0:	c3                   	ret
