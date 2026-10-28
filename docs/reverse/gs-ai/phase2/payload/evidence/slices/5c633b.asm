# Bounded decoded slice; enclosing FDE 5c5d52..5cdbf8; not a full function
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
  5c6311:	8b 85 40 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c0]
  5c6317:	48 98                	cdqe
  5c6319:	8b 84 85 00 f9 ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6320:	48 63 d0             	movsxd rdx,eax
  5c6323:	48 89 d0             	mov    rax,rdx
  5c6326:	48 c1 e0 03          	shl    rax,0x3
  5c632a:	48 01 d0             	add    rax,rdx
  5c632d:	48 c1 e0 03          	shl    rax,0x3
  5c6331:	48 03 85 b8 fc ff ff 	add    rax,QWORD PTR [rbp-0x348]
  5c6338:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  5c633b:	89 85 f4 fc ff ff    	mov    DWORD PTR [rbp-0x30c],eax
  5c6341:	8b 85 40 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c0]
  5c6347:	48 98                	cdqe
  5c6349:	8b 84 85 00 f9 ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6350:	48 63 d0             	movsxd rdx,eax
  5c6353:	48 89 d0             	mov    rax,rdx
  5c6356:	48 c1 e0 03          	shl    rax,0x3
  5c635a:	48 01 d0             	add    rax,rdx
  5c635d:	48 c1 e0 03          	shl    rax,0x3
  5c6361:	48 03 85 b8 fc ff ff 	add    rax,QWORD PTR [rbp-0x348]
  5c6368:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  5c636b:	89 85 f8 fc ff ff    	mov    DWORD PTR [rbp-0x308],eax
  5c6371:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6378:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c637e:	be c1 00 00 00       	mov    esi,0xc1
  5c6383:	48 89 c7             	mov    rdi,rax
