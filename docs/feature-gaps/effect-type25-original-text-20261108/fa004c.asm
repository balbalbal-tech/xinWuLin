  fa004c:	55                   	push   rbp
  fa004d:	48 89 e5             	mov    rbp,rsp
  fa0050:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  fa0054:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  fa0058:	e9 c4 00 00 00       	jmp    fa0121
  fa005d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  fa0061:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  fa0064:	3c 5c                	cmp    al,0x5c
  fa0066:	0f 85 9e 00 00 00    	jne    fa010a
  fa006c:	48 83 45 f8 01       	add    QWORD PTR [rbp-0x8],0x1
  fa0071:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  fa0075:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  fa0078:	0f be c0             	movsx  eax,al
  fa007b:	83 f8 72             	cmp    eax,0x72
  fa007e:	74 2b                	je     fa00ab
  fa0080:	83 f8 72             	cmp    eax,0x72
  fa0083:	7f 0c                	jg     fa0091
  fa0085:	83 f8 5c             	cmp    eax,0x5c
  fa0088:	74 47                	je     fa00d1
  fa008a:	83 f8 6e             	cmp    eax,0x6e
  fa008d:	74 09                	je     fa0098
  fa008f:	eb 54                	jmp    fa00e5
  fa0091:	83 f8 74             	cmp    eax,0x74
  fa0094:	74 28                	je     fa00be
  fa0096:	eb 4d                	jmp    fa00e5
  fa0098:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  fa009c:	c6 00 0a             	mov    BYTE PTR [rax],0xa
  fa009f:	48 83 45 f0 01       	add    QWORD PTR [rbp-0x10],0x1
  fa00a4:	48 83 45 f8 01       	add    QWORD PTR [rbp-0x8],0x1
  fa00a9:	eb 76                	jmp    fa0121
  fa00ab:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  fa00af:	c6 00 0d             	mov    BYTE PTR [rax],0xd
  fa00b2:	48 83 45 f0 01       	add    QWORD PTR [rbp-0x10],0x1
  fa00b7:	48 83 45 f8 01       	add    QWORD PTR [rbp-0x8],0x1
  fa00bc:	eb 63                	jmp    fa0121
  fa00be:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  fa00c2:	c6 00 09             	mov    BYTE PTR [rax],0x9
  fa00c5:	48 83 45 f0 01       	add    QWORD PTR [rbp-0x10],0x1
  fa00ca:	48 83 45 f8 01       	add    QWORD PTR [rbp-0x8],0x1
  fa00cf:	eb 50                	jmp    fa0121
  fa00d1:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  fa00d5:	c6 00 5c             	mov    BYTE PTR [rax],0x5c
  fa00d8:	48 83 45 f0 01       	add    QWORD PTR [rbp-0x10],0x1
  fa00dd:	48 83 45 f8 01       	add    QWORD PTR [rbp-0x8],0x1
  fa00e2:	90                   	nop
  fa00e3:	eb 3c                	jmp    fa0121
  fa00e5:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  fa00e9:	c6 00 5c             	mov    BYTE PTR [rax],0x5c
  fa00ec:	48 83 45 f0 01       	add    QWORD PTR [rbp-0x10],0x1
  fa00f1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  fa00f5:	0f b6 10             	movzx  edx,BYTE PTR [rax]
  fa00f8:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  fa00fc:	88 10                	mov    BYTE PTR [rax],dl
  fa00fe:	48 83 45 f0 01       	add    QWORD PTR [rbp-0x10],0x1
  fa0103:	48 83 45 f8 01       	add    QWORD PTR [rbp-0x8],0x1
  fa0108:	eb 17                	jmp    fa0121
  fa010a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  fa010e:	0f b6 10             	movzx  edx,BYTE PTR [rax]
  fa0111:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  fa0115:	88 10                	mov    BYTE PTR [rax],dl
  fa0117:	48 83 45 f0 01       	add    QWORD PTR [rbp-0x10],0x1
  fa011c:	48 83 45 f8 01       	add    QWORD PTR [rbp-0x8],0x1
  fa0121:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  fa0125:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  fa0128:	84 c0                	test   al,al
  fa012a:	0f 95 c0             	setne  al
  fa012d:	84 c0                	test   al,al
  fa012f:	0f 85 28 ff ff ff    	jne    fa005d
  fa0135:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  fa0139:	c6 00 00             	mov    BYTE PTR [rax],0x0
  fa013c:	b8 01 00 00 00       	mov    eax,0x1
  fa0141:	c9                   	leave
  fa0142:	c3                   	ret
