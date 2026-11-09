  5c60cb:	8b 85 30 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2d0]
  5c60d1:	48 98                	cdqe
  5c60d3:	8b 95 30 fd ff ff    	mov    edx,DWORD PTR [rbp-0x2d0]
  5c60d9:	89 94 85 00 f9 ff ff 	mov    DWORD PTR [rbp+rax*4-0x700],edx
  5c60e0:	83 85 30 fd ff ff 01 	add    DWORD PTR [rbp-0x2d0],0x1
  5c60e7:	8b 85 30 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2d0]
  5c60ed:	3b 85 f4 f8 ff ff    	cmp    eax,DWORD PTR [rbp-0x70c]
  5c60f3:	0f 9c c0             	setl   al
  5c60f6:	84 c0                	test   al,al
  5c60f8:	75 d1                	jne    5c60cb
  5c60fa:	c7 85 34 fd ff ff 01 	mov    DWORD PTR [rbp-0x2cc],0x1
  5c6101:	00 00 00
  5c6104:	e9 e7 00 00 00       	jmp    5c61f0
  5c6109:	c7 85 38 fd ff ff 00 	mov    DWORD PTR [rbp-0x2c8],0x0
  5c6110:	00 00 00
  5c6113:	e9 b1 00 00 00       	jmp    5c61c9
  5c6118:	8b 85 38 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c8]
  5c611e:	48 98                	cdqe
  5c6120:	8b 84 85 00 f9 ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6127:	48 63 d0             	movsxd rdx,eax
  5c612a:	48 89 d0             	mov    rax,rdx
  5c612d:	48 c1 e0 03          	shl    rax,0x3
  5c6131:	48 01 d0             	add    rax,rdx
  5c6134:	48 c1 e0 03          	shl    rax,0x3
  5c6138:	48 03 85 b8 fc ff ff 	add    rax,QWORD PTR [rbp-0x348]
  5c613f:	8b 48 3c             	mov    ecx,DWORD PTR [rax+0x3c]
  5c6142:	8b 85 38 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c8]
  5c6148:	83 c0 01             	add    eax,0x1
  5c614b:	48 98                	cdqe
  5c614d:	8b 84 85 00 f9 ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6154:	48 63 d0             	movsxd rdx,eax
  5c6157:	48 89 d0             	mov    rax,rdx
  5c615a:	48 c1 e0 03          	shl    rax,0x3
  5c615e:	48 01 d0             	add    rax,rdx
  5c6161:	48 c1 e0 03          	shl    rax,0x3
  5c6165:	48 03 85 b8 fc ff ff 	add    rax,QWORD PTR [rbp-0x348]
  5c616c:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  5c616f:	39 c1                	cmp    ecx,eax
  5c6171:	7e 4f                	jle    5c61c2
  5c6173:	8b 85 38 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c8]
  5c6179:	48 98                	cdqe
  5c617b:	8b 84 85 00 f9 ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6182:	89 85 3c fd ff ff    	mov    DWORD PTR [rbp-0x2c4],eax
  5c6188:	8b 8d 38 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x2c8]
  5c618e:	8b 85 38 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c8]
  5c6194:	83 c0 01             	add    eax,0x1
  5c6197:	48 98                	cdqe
  5c6199:	8b 94 85 00 f9 ff ff 	mov    edx,DWORD PTR [rbp+rax*4-0x700]
  5c61a0:	48 63 c1             	movsxd rax,ecx
  5c61a3:	89 94 85 00 f9 ff ff 	mov    DWORD PTR [rbp+rax*4-0x700],edx
  5c61aa:	8b 85 38 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c8]
  5c61b0:	83 c0 01             	add    eax,0x1
  5c61b3:	48 98                	cdqe
  5c61b5:	8b 95 3c fd ff ff    	mov    edx,DWORD PTR [rbp-0x2c4]
  5c61bb:	89 94 85 00 f9 ff ff 	mov    DWORD PTR [rbp+rax*4-0x700],edx
  5c61c2:	83 85 38 fd ff ff 01 	add    DWORD PTR [rbp-0x2c8],0x1
  5c61c9:	8b 85 f4 f8 ff ff    	mov    eax,DWORD PTR [rbp-0x70c]
  5c61cf:	83 e8 01             	sub    eax,0x1
  5c61d2:	2b 85 34 fd ff ff    	sub    eax,DWORD PTR [rbp-0x2cc]
  5c61d8:	3b 85 38 fd ff ff    	cmp    eax,DWORD PTR [rbp-0x2c8]
  5c61de:	0f 9d c0             	setge  al
  5c61e1:	84 c0                	test   al,al
  5c61e3:	0f 85 2f ff ff ff    	jne    5c6118
  5c61e9:	83 85 34 fd ff ff 01 	add    DWORD PTR [rbp-0x2cc],0x1
  5c61f0:	8b 85 f4 f8 ff ff    	mov    eax,DWORD PTR [rbp-0x70c]
  5c61f6:	83 e8 01             	sub    eax,0x1
  5c61f9:	3b 85 34 fd ff ff    	cmp    eax,DWORD PTR [rbp-0x2cc]
  5c61ff:	0f 9d c0             	setge  al
  5c6202:	84 c0                	test   al,al
  5c6204:	0f 85 ff fe ff ff    	jne    5c6109
  5c620a:	c6 85 27 fd ff ff 00 	mov    BYTE PTR [rbp-0x2d9],0x0
  5c6211:	8b 85 f4 f8 ff ff    	mov    eax,DWORD PTR [rbp-0x70c]
  5c6217:	89 85 28 fd ff ff    	mov    DWORD PTR [rbp-0x2d8],eax
  5c621d:	c6 85 2f fd ff ff 00 	mov    BYTE PTR [rbp-0x2d1],0x0
  5c6224:	c7 85 40 fd ff ff 00 	mov    DWORD PTR [rbp-0x2c0],0x0
  5c622b:	00 00 00
  5c622e:	e9 f9 66 00 00       	jmp    5cc92c
  5c6233:	8b 85 40 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c0]
  5c6239:	48 98                	cdqe
  5c623b:	8b 84 85 00 f9 ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6242:	48 63 d0             	movsxd rdx,eax
  5c6245:	48 89 d0             	mov    rax,rdx
  5c6248:	48 c1 e0 03          	shl    rax,0x3
  5c624c:	48 01 d0             	add    rax,rdx
  5c624f:	48 c1 e0 03          	shl    rax,0x3
  5c6253:	48 03 85 b8 fc ff ff 	add    rax,QWORD PTR [rbp-0x348]
  5c625a:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  5c625d:	85 c0                	test   eax,eax
  5c625f:	75 5c                	jne    5c62bd
  5c6261:	8b 85 40 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c0]
  5c6267:	48 98                	cdqe
  5c6269:	8b 84 85 00 f9 ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6270:	48 63 d0             	movsxd rdx,eax
  5c6273:	48 89 d0             	mov    rax,rdx
  5c6276:	48 c1 e0 03          	shl    rax,0x3
  5c627a:	48 01 d0             	add    rax,rdx
  5c627d:	48 c1 e0 03          	shl    rax,0x3
  5c6281:	48 03 85 b8 fc ff ff 	add    rax,QWORD PTR [rbp-0x348]
  5c6288:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  5c628b:	89 c7                	mov    edi,eax
  5c628d:	e8 6e e7 f0 ff       	call   4d4a00
  5c6292:	85 c0                	test   eax,eax
  5c6294:	0f 94 c0             	sete   al
  5c6297:	84 c0                	test   al,al
  5c6299:	74 0f                	je     5c62aa
  5c629b:	c7 85 28 fd ff ff 00 	mov    DWORD PTR [rbp-0x2d8],0x0
  5c62a2:	00 00 00
  5c62a5:	e9 99 66 00 00       	jmp    5cc943
  5c62aa:	c6 85 27 fd ff ff 01 	mov    BYTE PTR [rbp-0x2d9],0x1
  5c62b1:	83 ad 28 fd ff ff 01 	sub    DWORD PTR [rbp-0x2d8],0x1
  5c62b8:	e9 68 66 00 00       	jmp    5cc925
  5c62bd:	0f b6 85 27 fd ff ff 	movzx  eax,BYTE PTR [rbp-0x2d9]
  5c62c4:	83 f0 01             	xor    eax,0x1
  5c62c7:	84 c0                	test   al,al
  5c62c9:	74 46                	je     5c6311
  5c62cb:	8b 85 40 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c0]
  5c62d1:	48 98                	cdqe
  5c62d3:	8b 84 85 00 f9 ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c62da:	48 63 d0             	movsxd rdx,eax
  5c62dd:	48 89 d0             	mov    rax,rdx
  5c62e0:	48 c1 e0 03          	shl    rax,0x3
  5c62e4:	48 01 d0             	add    rax,rdx
  5c62e7:	48 c1 e0 03          	shl    rax,0x3
  5c62eb:	48 03 85 b8 fc ff ff 	add    rax,QWORD PTR [rbp-0x348]
  5c62f2:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  5c62f5:	89 c7                	mov    edi,eax
  5c62f7:	e8 04 e7 f0 ff       	call   4d4a00
  5c62fc:	85 c0                	test   eax,eax
  5c62fe:	0f 94 c0             	sete   al
  5c6301:	84 c0                	test   al,al
  5c6303:	74 0c                	je     5c6311
  5c6305:	83 ad 28 fd ff ff 01 	sub    DWORD PTR [rbp-0x2d8],0x1
  5c630c:	e9 14 66 00 00       	jmp    5cc925
