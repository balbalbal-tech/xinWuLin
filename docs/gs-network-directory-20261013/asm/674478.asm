
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000674478:
  674478:	55                   	push   rbp
  674479:	48 89 e5             	mov    rbp,rsp
  67447c:	53                   	push   rbx
  67447d:	48 83 ec 38          	sub    rsp,0x38
  674481:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  674485:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  674488:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  67448b:	48 89 4d c8          	mov    QWORD PTR [rbp-0x38],rcx
  67448f:	4c 89 45 c0          	mov    QWORD PTR [rbp-0x40],r8
  674493:	48 8b 05 2e a0 81 01 	mov    rax,QWORD PTR [rip+0x181a02e]        # 1e8e4c8
  67449a:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  6744a1:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6744a4:	89 d6                	mov    esi,edx
  6744a6:	48 89 c7             	mov    rdi,rax
  6744a9:	e8 8e 0a e6 ff       	call   4d4f3c
  6744ae:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6744b2:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6744b6:	48 8b 80 20 71 08 00 	mov    rax,QWORD PTR [rax+0x87120]
  6744bd:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6744c1:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  6744c5:	74 4f                	je     674516
  6744c7:	48 8d 35 78 8b d3 00 	lea    rsi,[rip+0xd38b78]        # 13ad046
  6744ce:	bf 00 00 00 00       	mov    edi,0x0
  6744d3:	b8 00 00 00 00       	mov    eax,0x0
  6744d8:	e8 5b 16 26 00       	call   8d5b38
  6744dd:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6744e1:	48 89 c7             	mov    rdi,rax
  6744e4:	e8 7d f5 e6 ff       	call   4e3a66
  6744e9:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6744ed:	48 c7 80 20 71 08 00 	mov    QWORD PTR [rax+0x87120],0x0
  6744f4:	00 00 00 00 
  6744f8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6744fc:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  674502:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  674506:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  67450c:	b8 01 00 00 00       	mov    eax,0x1
  674511:	e9 b8 00 00 00       	jmp    6745ce
  674516:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  67451b:	0f 84 83 00 00 00    	je     6745a4
  674521:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  674525:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  674529:	48 8d 9a 20 71 04 00 	lea    rbx,[rdx+0x47120]
  674530:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  674534:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  674538:	48 89 c6             	mov    rsi,rax
  67453b:	48 89 df             	mov    rdi,rbx
  67453e:	e8 e9 a7 ea ff       	call   51ed2c
  674543:	85 c0                	test   eax,eax
  674545:	0f 94 c0             	sete   al
  674548:	84 c0                	test   al,al
  67454a:	74 51                	je     67459d
  67454c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  674550:	c7 80 fc 02 00 00 ff 	mov    DWORD PTR [rax+0x2fc],0xffffffff
  674557:	ff ff ff 
  67455a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  67455e:	8b 08                	mov    ecx,DWORD PTR [rax]
  674560:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  674564:	8b 10                	mov    edx,DWORD PTR [rax]
  674566:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  67456a:	48 05 80 03 00 00    	add    rax,0x380
  674570:	41 89 c9             	mov    r9d,ecx
  674573:	41 89 d0             	mov    r8d,edx
  674576:	48 89 c1             	mov    rcx,rax
  674579:	48 8d 15 70 b0 d3 00 	lea    rdx,[rip+0xd3b070]        # 13af5f0
  674580:	48 8d 35 d9 8a d3 00 	lea    rsi,[rip+0xd38ad9]        # 13ad060
  674587:	bf 04 00 00 00       	mov    edi,0x4
  67458c:	b8 00 00 00 00       	mov    eax,0x0
  674591:	e8 06 bd 8e 00       	call   f6029c
  674596:	b8 00 00 00 00       	mov    eax,0x0
  67459b:	eb 31                	jmp    6745ce
  67459d:	b8 01 00 00 00       	mov    eax,0x1
  6745a2:	eb 2a                	jmp    6745ce
  6745a4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6745a8:	8b 00                	mov    eax,DWORD PTR [rax]
  6745aa:	89 c1                	mov    ecx,eax
  6745ac:	48 8d 15 3d b0 d3 00 	lea    rdx,[rip+0xd3b03d]        # 13af5f0
  6745b3:	48 8d 35 de 8a d3 00 	lea    rsi,[rip+0xd38ade]        # 13ad098
  6745ba:	bf 06 00 00 00       	mov    edi,0x6
  6745bf:	b8 00 00 00 00       	mov    eax,0x0
  6745c4:	e8 d3 bc 8e 00       	call   f6029c
  6745c9:	b8 00 00 00 00       	mov    eax,0x0
  6745ce:	48 83 c4 38          	add    rsp,0x38
  6745d2:	5b                   	pop    rbx
  6745d3:	c9                   	leave
  6745d4:	c3                   	ret
