Disassembly of section .text:

00000000004ad30c:
  4ad30c:	55                   	push   rbp
  4ad30d:	48 89 e5             	mov    rbp,rsp
  4ad310:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4ad314:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  4ad318:	c7 45 f8 ff ff ff ff 	mov    DWORD PTR [rbp-0x8],0xffffffff
  4ad31f:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  4ad326:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  4ad32b:	74 07                	je     4ad334
  4ad32d:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  4ad332:	75 09                	jne    4ad33d
  4ad334:	c7 45 f8 01 00 00 00 	mov    DWORD PTR [rbp-0x8],0x1
  4ad33b:	eb 64                	jmp    4ad3a1
  4ad33d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ad341:	8b 00                	mov    eax,DWORD PTR [rax]
  4ad343:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4ad346:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ad34a:	8b 00                	mov    eax,DWORD PTR [rax]
  4ad34c:	ba 35 00 00 00       	mov    edx,0x35
  4ad351:	0f af c2             	imul   eax,edx
  4ad354:	8d 50 05             	lea    edx,[rax+0x5]
  4ad357:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ad35b:	88 10                	mov    BYTE PTR [rax],dl
  4ad35d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ad361:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  4ad364:	89 c1                	mov    ecx,eax
  4ad366:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ad36a:	0f b6 10             	movzx  edx,BYTE PTR [rax]
  4ad36d:	89 d0                	mov    eax,edx
  4ad36f:	01 c0                	add    eax,eax
  4ad371:	01 d0                	add    eax,edx
  4ad373:	f7 d8                	neg    eax
  4ad375:	83 e8 63             	sub    eax,0x63
  4ad378:	31 c8                	xor    eax,ecx
  4ad37a:	89 c2                	mov    edx,eax
  4ad37c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ad380:	88 10                	mov    BYTE PTR [rax],dl
  4ad382:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ad386:	8b 00                	mov    eax,DWORD PTR [rax]
  4ad388:	69 c0 0d 92 98 00    	imul   eax,eax,0x98920d
  4ad38e:	8d 90 05 84 08 08    	lea    edx,[rax+0x8088405]
  4ad394:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ad398:	89 10                	mov    DWORD PTR [rax],edx
  4ad39a:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  4ad3a1:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  4ad3a4:	c9                   	leave
  4ad3a5:	c3                   	ret
