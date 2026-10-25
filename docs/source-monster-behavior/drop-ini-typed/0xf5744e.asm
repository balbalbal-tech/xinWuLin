
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5744e:
  f5744e:	55                   	push   rbp
  f5744f:	48 89 e5             	mov    rbp,rsp
  f57452:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f57456:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f5745a:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  f57461:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f57468:	eb 47                	jmp    f574b1
  f5746a:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f5746d:	8d 50 01             	lea    edx,[rax+0x1]
  f57470:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f57473:	48 98                	cdqe
  f57475:	48 03 45 e0          	add    rax,QWORD PTR [rbp-0x20]
  f57479:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f5747c:	0f be c0             	movsx  eax,al
  f5747f:	0f af c2             	imul   eax,edx
  f57482:	89 c2                	mov    edx,eax
  f57484:	03 55 f8             	add    edx,DWORD PTR [rbp-0x8]
  f57487:	81 fa 0b 00 00 80    	cmp    edx,0x8000000b
  f5748d:	0f 93 c0             	setae  al
  f57490:	0f b6 c0             	movzx  eax,al
  f57493:	69 c0 0b 00 00 80    	imul   eax,eax,0x8000000b
  f57499:	89 d1                	mov    ecx,edx
  f5749b:	29 c1                	sub    ecx,eax
  f5749d:	89 c8                	mov    eax,ecx
  f5749f:	89 c2                	mov    edx,eax
  f574a1:	c1 e2 04             	shl    edx,0x4
  f574a4:	8d 04 02             	lea    eax,[rdx+rax*1]
  f574a7:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  f574aa:	f7 5d f8             	neg    DWORD PTR [rbp-0x8]
  f574ad:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f574b1:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f574b4:	48 98                	cdqe
  f574b6:	48 03 45 e0          	add    rax,QWORD PTR [rbp-0x20]
  f574ba:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f574bd:	84 c0                	test   al,al
  f574bf:	0f 95 c0             	setne  al
  f574c2:	84 c0                	test   al,al
  f574c4:	75 a4                	jne    f5746a
  f574c6:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  f574c9:	35 78 56 34 12       	xor    eax,0x12345678
  f574ce:	c9                   	leave
  f574cf:	c3                   	ret
