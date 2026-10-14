
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000060cfde:
  60cfde:	55                   	push   rbp
  60cfdf:	48 89 e5             	mov    rbp,rsp
  60cfe2:	41 55                	push   r13
  60cfe4:	41 54                	push   r12
  60cfe6:	53                   	push   rbx
  60cfe7:	48 81 ec 08 01 00 00 	sub    rsp,0x108
  60cfee:	48 89 bd 08 ff ff ff 	mov    QWORD PTR [rbp-0xf8],rdi
  60cff5:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  60cffc:	48 89 c7             	mov    rdi,rax
  60cfff:	e8 50 9f 00 00       	call   616f54
  60d004:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  60d00b:	48 89 c7             	mov    rdi,rax
  60d00e:	e8 57 9f 00 00       	call   616f6a
  60d013:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  60d01a:	48 05 98 0a 00 00    	add    rax,0xa98
  60d020:	48 89 c7             	mov    rdi,rax
  60d023:	e8 80 53 ee ff       	call   4f23a8
  60d028:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  60d02c:	e9 67 05 00 00       	jmp    60d598
  60d031:	c7 85 7c ff ff ff 00 	mov    DWORD PTR [rbp-0x84],0x0
  60d038:	00 00 00 
  60d03b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d03f:	8b 58 2c             	mov    ebx,DWORD PTR [rax+0x2c]
  60d042:	48 8b 05 1f 0f 88 01 	mov    rax,QWORD PTR [rip+0x1880f1f]        # 1e8df68
  60d049:	48 89 c7             	mov    rdi,rax
  60d04c:	e8 39 7a ec ff       	call   4d4a8a
  60d051:	39 c3                	cmp    ebx,eax
  60d053:	0f 92 c0             	setb   al
  60d056:	84 c0                	test   al,al
  60d058:	0f 84 41 02 00 00    	je     60d29f
  60d05e:	eb 04                	jmp    60d064
  60d060:	90                   	nop
  60d061:	eb 01                	jmp    60d064
  60d063:	90                   	nop
  60d064:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d068:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  60d06b:	85 c0                	test   eax,eax
  60d06d:	7e 25                	jle    60d094
  60d06f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d073:	8b 50 28             	mov    edx,DWORD PTR [rax+0x28]
  60d076:	48 8b 05 4b 14 88 01 	mov    rax,QWORD PTR [rip+0x188144b]        # 1e8e4c8
  60d07d:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  60d084:	89 d6                	mov    esi,edx
  60d086:	48 89 c7             	mov    rdi,rax
  60d089:	e8 a0 e3 ea ff       	call   4bb42e
  60d08e:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  60d092:	eb 08                	jmp    60d09c
  60d094:	48 c7 45 90 00 00 00 	mov    QWORD PTR [rbp-0x70],0x0
  60d09b:	00 
  60d09c:	48 83 7d 90 00       	cmp    QWORD PTR [rbp-0x70],0x0
  60d0a1:	74 1e                	je     60d0c1
  60d0a3:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  60d0a7:	48 89 c7             	mov    rdi,rax
  60d0aa:	e8 1b ce ea ff       	call   4b9eca
  60d0af:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  60d0b3:	8b 52 24             	mov    edx,DWORD PTR [rdx+0x24]
  60d0b6:	39 d0                	cmp    eax,edx
  60d0b8:	75 07                	jne    60d0c1
  60d0ba:	b8 01 00 00 00       	mov    eax,0x1
  60d0bf:	eb 05                	jmp    60d0c6
  60d0c1:	b8 00 00 00 00       	mov    eax,0x0
  60d0c6:	84 c0                	test   al,al
  60d0c8:	0f 84 bd 00 00 00    	je     60d18b
  60d0ce:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  60d0d2:	48 89 c7             	mov    rdi,rax
  60d0d5:	e8 14 ce ea ff       	call   4b9eee
  60d0da:	85 c0                	test   eax,eax
  60d0dc:	74 0e                	je     60d0ec
  60d0de:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  60d0e2:	48 89 c7             	mov    rdi,rax
  60d0e5:	e8 aa 2a ff ff       	call   5ffb94
  60d0ea:	eb 0c                	jmp    60d0f8
  60d0ec:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  60d0f0:	48 89 c7             	mov    rdi,rax
  60d0f3:	e8 04 16 fc ff       	call   5ce6fc
  60d0f8:	48 89 45 88          	mov    QWORD PTR [rbp-0x78],rax
  60d0fc:	48 83 7d 88 00       	cmp    QWORD PTR [rbp-0x78],0x0
  60d101:	0f 84 8c 00 00 00    	je     60d193
  60d107:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  60d10b:	48 89 c7             	mov    rdi,rax
  60d10e:	e8 3f 63 ed ff       	call   4e3452
  60d113:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  60d117:	48 83 7d a0 00       	cmp    QWORD PTR [rbp-0x60],0x0
  60d11c:	74 27                	je     60d145
  60d11e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d122:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60d125:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  60d129:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  60d130:	89 c6                	mov    esi,eax
  60d132:	48 89 d7             	mov    rdi,rdx
  60d135:	e8 c2 18 00 00       	call   60e9fc
  60d13a:	85 c0                	test   eax,eax
  60d13c:	74 07                	je     60d145
  60d13e:	b8 01 00 00 00       	mov    eax,0x1
  60d143:	eb 05                	jmp    60d14a
  60d145:	b8 00 00 00 00       	mov    eax,0x0
  60d14a:	84 c0                	test   al,al
  60d14c:	74 45                	je     60d193
  60d14e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d152:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60d155:	89 c3                	mov    ebx,eax
  60d157:	48 8b 4d 88          	mov    rcx,QWORD PTR [rbp-0x78]
  60d15b:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  60d15f:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  60d166:	89 de                	mov    esi,ebx
  60d168:	48 89 c7             	mov    rdi,rax
  60d16b:	e8 32 97 00 00       	call   6168a2
  60d170:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  60d177:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  60d17e:	48 89 d6             	mov    rsi,rdx
  60d181:	48 89 c7             	mov    rdi,rax
  60d184:	e8 69 9e 00 00       	call   616ff2
  60d189:	eb 08                	jmp    60d193
  60d18b:	48 c7 45 90 00 00 00 	mov    QWORD PTR [rbp-0x70],0x0
  60d192:	00 
  60d193:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d197:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60d19a:	89 85 78 ff ff ff    	mov    DWORD PTR [rbp-0x88],eax
  60d1a0:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  60d1a7:	48 8d 90 b8 0b 00 00 	lea    rdx,[rax+0xbb8]
  60d1ae:	48 8d 85 78 ff ff ff 	lea    rax,[rbp-0x88]
  60d1b5:	48 89 c6             	mov    rsi,rax
  60d1b8:	48 89 d7             	mov    rdi,rdx
  60d1bb:	e8 90 97 00 00       	call   616950
  60d1c0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d1c4:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60d1c7:	89 c2                	mov    edx,eax
  60d1c9:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  60d1d0:	89 d6                	mov    esi,edx
  60d1d2:	48 89 c7             	mov    rdi,rax
  60d1d5:	e8 5c 19 00 00       	call   60eb36
  60d1da:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d1de:	0f b6 40 36          	movzx  eax,BYTE PTR [rax+0x36]
  60d1e2:	84 c0                	test   al,al
  60d1e4:	74 72                	je     60d258
  60d1e6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d1ea:	c6 40 36 00          	mov    BYTE PTR [rax+0x36],0x0
  60d1ee:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d1f2:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  60d1f5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d1f9:	8b 78 38             	mov    edi,DWORD PTR [rax+0x38]
  60d1fc:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d200:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60d203:	89 c6                	mov    esi,eax
  60d205:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d209:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60d20d:	0f be d0             	movsx  edx,al
  60d210:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d214:	48 8d 58 3c          	lea    rbx,[rax+0x3c]
  60d218:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  60d21f:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60d226:	89 4c 24 10          	mov    DWORD PTR [rsp+0x10],ecx
  60d22a:	48 8b 4d 90          	mov    rcx,QWORD PTR [rbp-0x70]
  60d22e:	48 89 4c 24 08       	mov    QWORD PTR [rsp+0x8],rcx
  60d233:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  60d23a:	41 89 f9             	mov    r9d,edi
  60d23d:	41 89 f0             	mov    r8d,esi
  60d240:	89 d1                	mov    ecx,edx
  60d242:	48 89 da             	mov    rdx,rbx
  60d245:	48 89 c6             	mov    rsi,rax
  60d248:	48 8b 05 99 f7 87 01 	mov    rax,QWORD PTR [rip+0x187f799]        # 1e8c9e8
  60d24f:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60d253:	e8 a6 39 10 00       	call   710bfe
  60d258:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d25c:	48 89 c7             	mov    rdi,rax
  60d25f:	e8 a8 50 ee ff       	call   4f230c
  60d264:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  60d268:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d26c:	48 89 c7             	mov    rdi,rax
  60d26f:	e8 d0 50 ee ff       	call   4f2344
  60d274:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  60d279:	74 17                	je     60d292
  60d27b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d27f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60d282:	48 83 c0 08          	add    rax,0x8
  60d286:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60d289:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  60d28d:	48 89 d7             	mov    rdi,rdx
  60d290:	ff d0                	call   rax
  60d292:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  60d296:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  60d29a:	e9 f9 02 00 00       	jmp    60d598
  60d29f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d2a3:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60d2a6:	3d 0f 27 00 00       	cmp    eax,0x270f
  60d2ab:	0f 87 d7 02 00 00    	ja     60d588
  60d2b1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d2b5:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60d2b8:	83 f8 22             	cmp    eax,0x22
  60d2bb:	74 0e                	je     60d2cb
  60d2bd:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d2c1:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60d2c4:	3d b0 00 00 00       	cmp    eax,0xb0
  60d2c9:	75 15                	jne    60d2e0
  60d2cb:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  60d2d2:	8b 80 f4 02 00 00    	mov    eax,DWORD PTR [rax+0x2f4]
  60d2d8:	85 c0                	test   eax,eax
  60d2da:	0f 84 80 fd ff ff    	je     60d060
  60d2e0:	c6 45 af 00          	mov    BYTE PTR [rbp-0x51],0x0
  60d2e4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d2e8:	8b 50 28             	mov    edx,DWORD PTR [rax+0x28]
  60d2eb:	48 8b 05 d6 11 88 01 	mov    rax,QWORD PTR [rip+0x18811d6]        # 1e8e4c8
  60d2f2:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  60d2f9:	89 d6                	mov    esi,edx
  60d2fb:	48 89 c7             	mov    rdi,rax
  60d2fe:	e8 2b e1 ea ff       	call   4bb42e
  60d303:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  60d307:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d30b:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60d30e:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  60d314:	b9 00 00 00 00       	mov    ecx,0x0
  60d319:	ba 01 00 00 00       	mov    edx,0x1
  60d31e:	89 c6                	mov    esi,eax
  60d320:	48 8b 05 f9 05 88 01 	mov    rax,QWORD PTR [rip+0x18805f9]        # 1e8d920
  60d327:	48 89 c7             	mov    rdi,rax
  60d32a:	e8 11 2e 0b 00       	call   6c0140
  60d32f:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  60d333:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  60d338:	74 25                	je     60d35f
  60d33a:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  60d33e:	48 89 c7             	mov    rdi,rax
  60d341:	e8 84 cb ea ff       	call   4b9eca
  60d346:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  60d34a:	8b 52 24             	mov    edx,DWORD PTR [rdx+0x24]
  60d34d:	39 d0                	cmp    eax,edx
  60d34f:	75 0e                	jne    60d35f
  60d351:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  60d356:	74 07                	je     60d35f
  60d358:	b8 01 00 00 00       	mov    eax,0x1
  60d35d:	eb 05                	jmp    60d364
  60d35f:	b8 00 00 00 00       	mov    eax,0x0
  60d364:	84 c0                	test   al,al
  60d366:	0f 84 12 02 00 00    	je     60d57e
  60d36c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60d370:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60d373:	48 83 c0 10          	add    rax,0x10
  60d377:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60d37a:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  60d37e:	be 07 00 00 00       	mov    esi,0x7
  60d383:	48 89 d7             	mov    rdi,rdx
  60d386:	ff d0                	call   rax
  60d388:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  60d38b:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  60d38f:	48 89 c7             	mov    rdi,rax
  60d392:	e8 61 a1 fc ff       	call   5d74f8
  60d397:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  60d39b:	83 7d c4 03          	cmp    DWORD PTR [rbp-0x3c],0x3
  60d39f:	75 1c                	jne    60d3bd
  60d3a1:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  60d3a5:	be 01 00 00 00       	mov    esi,0x1
  60d3aa:	48 89 c7             	mov    rdi,rax
  60d3ad:	e8 54 75 ec ff       	call   4d4906
  60d3b2:	85 c0                	test   eax,eax
  60d3b4:	74 07                	je     60d3bd
  60d3b6:	b8 01 00 00 00       	mov    eax,0x1
  60d3bb:	eb 05                	jmp    60d3c2
  60d3bd:	b8 00 00 00 00       	mov    eax,0x0
  60d3c2:	84 c0                	test   al,al
  60d3c4:	74 09                	je     60d3cf
  60d3c6:	c6 45 af 01          	mov    BYTE PTR [rbp-0x51],0x1
  60d3ca:	e9 af 01 00 00       	jmp    60d57e
  60d3cf:	83 7d c4 04          	cmp    DWORD PTR [rbp-0x3c],0x4
  60d3d3:	0f 85 2f 01 00 00    	jne    60d508
  60d3d9:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  60d3dd:	be 01 00 00 00       	mov    esi,0x1
  60d3e2:	48 89 c7             	mov    rdi,rax
  60d3e5:	e8 1c 75 ec ff       	call   4d4906
  60d3ea:	85 c0                	test   eax,eax
  60d3ec:	0f 95 c0             	setne  al
  60d3ef:	84 c0                	test   al,al
  60d3f1:	74 09                	je     60d3fc
  60d3f3:	c6 45 af 01          	mov    BYTE PTR [rbp-0x51],0x1
  60d3f7:	e9 82 01 00 00       	jmp    60d57e
  60d3fc:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  60d400:	be 07 00 00 00       	mov    esi,0x7
  60d405:	48 89 c7             	mov    rdi,rax
  60d408:	e8 f9 74 ec ff       	call   4d4906
  60d40d:	85 c0                	test   eax,eax
  60d40f:	74 0e                	je     60d41f
  60d411:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  60d416:	74 07                	je     60d41f
  60d418:	b8 01 00 00 00       	mov    eax,0x1
  60d41d:	eb 05                	jmp    60d424
  60d41f:	b8 00 00 00 00       	mov    eax,0x0
  60d424:	84 c0                	test   al,al
  60d426:	0f 84 52 01 00 00    	je     60d57e
  60d42c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60d430:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60d433:	48 83 c0 10          	add    rax,0x10
  60d437:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60d43a:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  60d43e:	be 00 00 00 00       	mov    esi,0x0
  60d443:	48 89 d7             	mov    rdi,rdx
  60d446:	ff d0                	call   rax
  60d448:	89 c2                	mov    edx,eax
  60d44a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d44e:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60d451:	39 c2                	cmp    edx,eax
  60d453:	74 59                	je     60d4ae
  60d455:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60d459:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60d45c:	48 83 c0 10          	add    rax,0x10
  60d460:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60d463:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  60d467:	be 16 00 00 00       	mov    esi,0x16
  60d46c:	48 89 d7             	mov    rdi,rdx
  60d46f:	ff d0                	call   rax
  60d471:	89 c2                	mov    edx,eax
  60d473:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d477:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60d47a:	39 c2                	cmp    edx,eax
  60d47c:	74 30                	je     60d4ae
  60d47e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60d482:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60d485:	48 83 c0 10          	add    rax,0x10
  60d489:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60d48c:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  60d490:	be 17 00 00 00       	mov    esi,0x17
  60d495:	48 89 d7             	mov    rdi,rdx
  60d498:	ff d0                	call   rax
  60d49a:	89 c2                	mov    edx,eax
  60d49c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d4a0:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60d4a3:	39 c2                	cmp    edx,eax
  60d4a5:	74 07                	je     60d4ae
  60d4a7:	b8 01 00 00 00       	mov    eax,0x1
  60d4ac:	eb 05                	jmp    60d4b3
  60d4ae:	b8 00 00 00 00       	mov    eax,0x0
  60d4b3:	84 c0                	test   al,al
  60d4b5:	74 09                	je     60d4c0
  60d4b7:	c6 45 af 01          	mov    BYTE PTR [rbp-0x51],0x1
  60d4bb:	e9 be 00 00 00       	jmp    60d57e
  60d4c0:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  60d4c4:	48 89 c7             	mov    rdi,rax
  60d4c7:	e8 ea 92 00 00       	call   6167b6
  60d4cc:	89 c3                	mov    ebx,eax
  60d4ce:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60d4d2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60d4d5:	48 83 c0 18          	add    rax,0x18
  60d4d9:	4c 8b 20             	mov    r12,QWORD PTR [rax]
  60d4dc:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  60d4e0:	48 89 c7             	mov    rdi,rax
  60d4e3:	e8 64 92 00 00       	call   61674c
  60d4e8:	89 c2                	mov    edx,eax
  60d4ea:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60d4ee:	be 41 00 00 00       	mov    esi,0x41
  60d4f3:	48 89 c7             	mov    rdi,rax
  60d4f6:	41 ff d4             	call   r12
  60d4f9:	39 c3                	cmp    ebx,eax
  60d4fb:	0f 9c c0             	setl   al
  60d4fe:	84 c0                	test   al,al
  60d500:	74 7c                	je     60d57e
  60d502:	c6 45 af 01          	mov    BYTE PTR [rbp-0x51],0x1
  60d506:	eb 76                	jmp    60d57e
  60d508:	83 7d c4 07          	cmp    DWORD PTR [rbp-0x3c],0x7
  60d50c:	75 70                	jne    60d57e
  60d50e:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  60d512:	be 07 00 00 00       	mov    esi,0x7
  60d517:	48 89 c7             	mov    rdi,rax
  60d51a:	e8 e7 73 ec ff       	call   4d4906
  60d51f:	85 c0                	test   eax,eax
  60d521:	74 47                	je     60d56a
  60d523:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  60d528:	74 40                	je     60d56a
  60d52a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60d52e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60d531:	48 83 c0 10          	add    rax,0x10
  60d535:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60d538:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  60d53c:	be 00 00 00 00       	mov    esi,0x0
  60d541:	48 89 d7             	mov    rdi,rdx
  60d544:	ff d0                	call   rax
  60d546:	89 c2                	mov    edx,eax
  60d548:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d54c:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60d54f:	39 c2                	cmp    edx,eax
  60d551:	75 17                	jne    60d56a
  60d553:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  60d557:	48 89 c7             	mov    rdi,rax
  60d55a:	e8 ed 91 00 00       	call   61674c
  60d55f:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  60d563:	8b 52 1c             	mov    edx,DWORD PTR [rdx+0x1c]
  60d566:	39 d0                	cmp    eax,edx
  60d568:	74 07                	je     60d571
  60d56a:	b8 01 00 00 00       	mov    eax,0x1
  60d56f:	eb 05                	jmp    60d576
  60d571:	b8 00 00 00 00       	mov    eax,0x0
  60d576:	84 c0                	test   al,al
  60d578:	74 04                	je     60d57e
  60d57a:	c6 45 af 01          	mov    BYTE PTR [rbp-0x51],0x1
  60d57e:	80 7d af 00          	cmp    BYTE PTR [rbp-0x51],0x0
  60d582:	0f 85 db fa ff ff    	jne    60d063
  60d588:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d58c:	48 89 c7             	mov    rdi,rax
  60d58f:	e8 78 4d ee ff       	call   4f230c
  60d594:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  60d598:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  60d59d:	0f 95 c0             	setne  al
  60d5a0:	84 c0                	test   al,al
  60d5a2:	0f 85 89 fa ff ff    	jne    60d031
  60d5a8:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  60d5af:	48 05 c8 0a 00 00    	add    rax,0xac8
  60d5b5:	48 89 c7             	mov    rdi,rax
  60d5b8:	e8 eb 4d ee ff       	call   4f23a8
  60d5bd:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  60d5c1:	e9 de 01 00 00       	jmp    60d7a4
  60d5c6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d5ca:	8b 58 2c             	mov    ebx,DWORD PTR [rax+0x2c]
  60d5cd:	48 8b 05 94 09 88 01 	mov    rax,QWORD PTR [rip+0x1880994]        # 1e8df68
  60d5d4:	48 89 c7             	mov    rdi,rax
  60d5d7:	e8 ae 74 ec ff       	call   4d4a8a
  60d5dc:	39 c3                	cmp    ebx,eax
  60d5de:	0f 92 c0             	setb   al
  60d5e1:	84 c0                	test   al,al
  60d5e3:	0f 84 ab 01 00 00    	je     60d794
  60d5e9:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  60d5f0:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60d5f7:	48 89 c7             	mov    rdi,rax
  60d5fa:	e8 95 25 ff ff       	call   5ffb94
  60d5ff:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60d603:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  60d608:	0f 84 c7 00 00 00    	je     60d6d5
  60d60e:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  60d615:	e9 8c 00 00 00       	jmp    60d6a6
  60d61a:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  60d61d:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  60d624:	48 63 d2             	movsxd rdx,edx
  60d627:	48 81 c2 c8 02 00 00 	add    rdx,0x2c8
  60d62e:	8b 54 90 08          	mov    edx,DWORD PTR [rax+rdx*4+0x8]
  60d632:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d636:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60d639:	39 c2                	cmp    edx,eax
  60d63b:	75 65                	jne    60d6a2
  60d63d:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  60d640:	48 98                	cdqe
  60d642:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  60d649:	00 
  60d64a:	48 8d 05 6f 0b d9 00 	lea    rax,[rip+0xd90b6f]        # 139e1c0
  60d651:	8b 14 02             	mov    edx,DWORD PTR [rdx+rax*1]
  60d654:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60d658:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  60d65f:	41 b9 00 00 00 00    	mov    r9d,0x0
  60d665:	41 b8 00 00 00 00    	mov    r8d,0x0
  60d66b:	b9 00 00 00 00       	mov    ecx,0x0
  60d670:	48 89 c6             	mov    rsi,rax
  60d673:	48 8b 05 6e f3 87 01 	mov    rax,QWORD PTR [rip+0x187f36e]        # 1e8c9e8
  60d67a:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60d681:	e8 da ee 03 00       	call   64c560
  60d686:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  60d689:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  60d690:	48 63 d2             	movsxd rdx,edx
  60d693:	48 81 c2 c8 02 00 00 	add    rdx,0x2c8
  60d69a:	c7 44 90 08 00 00 00 	mov    DWORD PTR [rax+rdx*4+0x8],0x0
  60d6a1:	00 
  60d6a2:	83 45 d8 01          	add    DWORD PTR [rbp-0x28],0x1
  60d6a6:	83 7d d8 09          	cmp    DWORD PTR [rbp-0x28],0x9
  60d6aa:	0f 9e c0             	setle  al
  60d6ad:	84 c0                	test   al,al
  60d6af:	0f 85 65 ff ff ff    	jne    60d61a
  60d6b5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d6b9:	48 8d 50 18          	lea    rdx,[rax+0x18]
  60d6bd:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  60d6c4:	48 05 f8 0a 00 00    	add    rax,0xaf8
  60d6ca:	48 89 d6             	mov    rsi,rdx
  60d6cd:	48 89 c7             	mov    rdi,rax
  60d6d0:	e8 59 98 00 00       	call   616f2e
  60d6d5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d6d9:	48 89 c7             	mov    rdi,rax
  60d6dc:	e8 2b 4c ee ff       	call   4f230c
  60d6e1:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  60d6e5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d6e9:	0f b6 40 36          	movzx  eax,BYTE PTR [rax+0x36]
  60d6ed:	84 c0                	test   al,al
  60d6ef:	74 6f                	je     60d760
  60d6f1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d6f5:	c6 40 36 00          	mov    BYTE PTR [rax+0x36],0x0
  60d6f9:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d6fd:	8b 70 38             	mov    esi,DWORD PTR [rax+0x38]
  60d700:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d704:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60d707:	89 c1                	mov    ecx,eax
  60d709:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d70d:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60d711:	0f be d0             	movsx  edx,al
  60d714:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d718:	48 8d 58 3c          	lea    rbx,[rax+0x3c]
  60d71c:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  60d723:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60d72a:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  60d731:	00 
  60d732:	48 c7 44 24 08 00 00 	mov    QWORD PTR [rsp+0x8],0x0
  60d739:	00 00 
  60d73b:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  60d742:	41 89 f1             	mov    r9d,esi
  60d745:	41 89 c8             	mov    r8d,ecx
  60d748:	89 d1                	mov    ecx,edx
  60d74a:	48 89 da             	mov    rdx,rbx
  60d74d:	48 89 c6             	mov    rsi,rax
  60d750:	48 8b 05 91 f2 87 01 	mov    rax,QWORD PTR [rip+0x187f291]        # 1e8c9e8
  60d757:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60d75b:	e8 9e 34 10 00       	call   710bfe
  60d760:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d764:	48 89 c7             	mov    rdi,rax
  60d767:	e8 d8 4b ee ff       	call   4f2344
  60d76c:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  60d771:	74 17                	je     60d78a
  60d773:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d777:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60d77a:	48 83 c0 08          	add    rax,0x8
  60d77e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60d781:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  60d785:	48 89 d7             	mov    rdi,rdx
  60d788:	ff d0                	call   rax
  60d78a:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  60d78e:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  60d792:	eb 10                	jmp    60d7a4
  60d794:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60d798:	48 89 c7             	mov    rdi,rax
  60d79b:	e8 6c 4b ee ff       	call   4f230c
  60d7a0:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  60d7a4:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  60d7a9:	0f 95 c0             	setne  al
  60d7ac:	84 c0                	test   al,al
  60d7ae:	0f 85 12 fe ff ff    	jne    60d5c6
  60d7b4:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  60d7bb:	e9 85 00 00 00       	jmp    60d845
  60d7c0:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  60d7c7:	4c 8b a8 90 0a 00 00 	mov    r13,QWORD PTR [rax+0xa90]
  60d7ce:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  60d7d1:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  60d7d8:	48 89 d6             	mov    rsi,rdx
  60d7db:	48 89 c7             	mov    rdi,rax
  60d7de:	e8 c3 98 00 00       	call   6170a6
  60d7e3:	4c 8b 60 08          	mov    r12,QWORD PTR [rax+0x8]
  60d7e7:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  60d7ea:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  60d7f1:	48 89 d6             	mov    rsi,rdx
  60d7f4:	48 89 c7             	mov    rdi,rax
  60d7f7:	e8 aa 98 00 00       	call   6170a6
  60d7fc:	8b 18                	mov    ebx,DWORD PTR [rax]
  60d7fe:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  60d801:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  60d808:	48 89 d6             	mov    rsi,rdx
  60d80b:	48 89 c7             	mov    rdi,rax
  60d80e:	e8 93 98 00 00       	call   6170a6
  60d813:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  60d817:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  60d81e:	ff 
  60d81f:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  60d826:	41 b9 03 00 00 00    	mov    r9d,0x3
  60d82c:	4d 89 e8             	mov    r8,r13
  60d82f:	4c 89 e1             	mov    rcx,r12
  60d832:	ba 01 00 00 00       	mov    edx,0x1
  60d837:	89 de                	mov    esi,ebx
  60d839:	48 89 c7             	mov    rdi,rax
  60d83c:	e8 71 2b ed ff       	call   4e03b2
  60d841:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  60d845:	8b 5d dc             	mov    ebx,DWORD PTR [rbp-0x24]
  60d848:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  60d84f:	48 89 c7             	mov    rdi,rax
  60d852:	e8 15 98 00 00       	call   61706c
  60d857:	48 39 c3             	cmp    rbx,rax
  60d85a:	0f 92 c0             	setb   al
  60d85d:	84 c0                	test   al,al
  60d85f:	0f 85 5b ff ff ff    	jne    60d7c0
  60d865:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  60d86c:	48 05 00 09 00 00    	add    rax,0x900
  60d872:	48 89 c7             	mov    rdi,rax
  60d875:	e8 56 98 00 00       	call   6170d0
  60d87a:	48 89 85 20 ff ff ff 	mov    QWORD PTR [rbp-0xe0],rax
  60d881:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  60d888:	48 05 00 09 00 00    	add    rax,0x900
  60d88e:	48 89 c7             	mov    rdi,rax
  60d891:	e8 54 98 00 00       	call   6170ea
  60d896:	48 89 85 10 ff ff ff 	mov    QWORD PTR [rbp-0xf0],rax
  60d89d:	eb 75                	jmp    60d914
  60d89f:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  60d8a6:	48 89 c7             	mov    rdi,rax
  60d8a9:	e8 ae 98 00 00       	call   61715c
  60d8ae:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  60d8b1:	85 c0                	test   eax,eax
  60d8b3:	7e 27                	jle    60d8dc
  60d8b5:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  60d8bc:	48 89 c7             	mov    rdi,rax
  60d8bf:	e8 98 98 00 00       	call   61715c
  60d8c4:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  60d8c7:	48 8b 05 fa 0b 88 01 	mov    rax,QWORD PTR [rip+0x1880bfa]        # 1e8e4c8
  60d8ce:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  60d8d1:	39 c2                	cmp    edx,eax
  60d8d3:	7f 07                	jg     60d8dc
  60d8d5:	b8 01 00 00 00       	mov    eax,0x1
  60d8da:	eb 05                	jmp    60d8e1
  60d8dc:	b8 00 00 00 00       	mov    eax,0x0
  60d8e1:	84 c0                	test   al,al
  60d8e3:	74 1b                	je     60d900
  60d8e5:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  60d8ec:	48 89 c7             	mov    rdi,rax
  60d8ef:	e8 68 98 00 00       	call   61715c
  60d8f4:	48 83 c0 04          	add    rax,0x4
  60d8f8:	48 89 c7             	mov    rdi,rax
  60d8fb:	e8 2e 8d 00 00       	call   61662e
  60d900:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  60d907:	be 00 00 00 00       	mov    esi,0x0
  60d90c:	48 89 c7             	mov    rdi,rax
  60d90f:	e8 12 98 00 00       	call   617126
  60d914:	48 8d 95 10 ff ff ff 	lea    rdx,[rbp-0xf0]
  60d91b:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  60d922:	48 89 d6             	mov    rsi,rdx
  60d925:	48 89 c7             	mov    rdi,rax
  60d928:	e8 d7 97 00 00       	call   617104
  60d92d:	84 c0                	test   al,al
  60d92f:	0f 85 6a ff ff ff    	jne    60d89f
  60d935:	eb 22                	jmp    60d959
  60d937:	89 d3                	mov    ebx,edx
  60d939:	49 89 c4             	mov    r12,rax
  60d93c:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  60d943:	48 89 c7             	mov    rdi,rax
  60d946:	e8 39 96 00 00       	call   616f84
  60d94b:	4c 89 e0             	mov    rax,r12
  60d94e:	48 63 d3             	movsxd rdx,ebx
  60d951:	48 89 c7             	mov    rdi,rax
  60d954:	e8 cf de e3 ff       	call   44b828
  60d959:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  60d960:	48 89 c7             	mov    rdi,rax
  60d963:	e8 1c 96 00 00       	call   616f84
  60d968:	48 81 c4 08 01 00 00 	add    rsp,0x108
  60d96f:	5b                   	pop    rbx
  60d970:	41 5c                	pop    r12
  60d972:	41 5d                	pop    r13
  60d974:	c9                   	leave
  60d975:	c3                   	ret
