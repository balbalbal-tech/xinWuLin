
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005b6276:
  5b6276:	55                   	push   rbp
  5b6277:	48 89 e5             	mov    rbp,rsp
  5b627a:	53                   	push   rbx
  5b627b:	48 83 ec 58          	sub    rsp,0x58
  5b627f:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  5b6283:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b6287:	48 89 c7             	mov    rdi,rax
  5b628a:	e8 5f 3c f0 ff       	call   4b9eee
  5b628f:	85 c0                	test   eax,eax
  5b6291:	0f 95 c0             	setne  al
  5b6294:	84 c0                	test   al,al
  5b6296:	0f 84 0a 01 00 00    	je     5b63a6
  5b629c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b62a0:	48 89 c7             	mov    rdi,rax
  5b62a3:	e8 ec 98 04 00       	call   5ffb94
  5b62a8:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5b62ac:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b62b0:	0f b6 80 2c 5b 00 00 	movzx  eax,BYTE PTR [rax+0x5b2c]
  5b62b7:	3c ff                	cmp    al,0xff
  5b62b9:	74 30                	je     5b62eb
  5b62bb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b62bf:	0f b6 80 2c 5b 00 00 	movzx  eax,BYTE PTR [rax+0x5b2c]
  5b62c6:	3c 03                	cmp    al,0x3
  5b62c8:	7f 21                	jg     5b62eb
  5b62ca:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b62ce:	8b 98 24 5b 00 00    	mov    ebx,DWORD PTR [rax+0x5b24]
  5b62d4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b62d8:	48 89 c7             	mov    rdi,rax
  5b62db:	e8 ea 3b f0 ff       	call   4b9eca
  5b62e0:	39 c3                	cmp    ebx,eax
  5b62e2:	75 07                	jne    5b62eb
  5b62e4:	b8 01 00 00 00       	mov    eax,0x1
  5b62e9:	eb 05                	jmp    5b62f0
  5b62eb:	b8 00 00 00 00       	mov    eax,0x0
  5b62f0:	84 c0                	test   al,al
  5b62f2:	0f 84 ae 00 00 00    	je     5b63a6
  5b62f8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b62fc:	8b 88 20 5b 00 00    	mov    ecx,DWORD PTR [rax+0x5b20]
  5b6302:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b6306:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5b6309:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b630d:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5b6310:	89 c6                	mov    esi,eax
  5b6312:	48 8b 05 cf 66 8d 01 	mov    rax,QWORD PTR [rip+0x18d66cf]        # 1e8c9e8
  5b6319:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5b6320:	e8 e5 b0 08 00       	call   64140a
  5b6325:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5b6328:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  5b632c:	7e 78                	jle    5b63a6
  5b632e:	48 8b 05 93 81 8d 01 	mov    rax,QWORD PTR [rip+0x18d8193]        # 1e8e4c8
  5b6335:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b633c:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5b633f:	89 d6                	mov    esi,edx
  5b6341:	48 89 c7             	mov    rdi,rax
  5b6344:	e8 e5 50 f0 ff       	call   4bb42e
  5b6349:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5b634d:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5b6352:	74 40                	je     5b6394
  5b6354:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5b6358:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5b635f:	00 
  5b6360:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5b6367:	00 
  5b6368:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b636f:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b6375:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b637b:	b9 00 00 00 00       	mov    ecx,0x0
  5b6380:	ba 00 00 00 00       	mov    edx,0x0
  5b6385:	be 01 00 00 00       	mov    esi,0x1
  5b638a:	48 89 c7             	mov    rdi,rax
  5b638d:	e8 c0 66 ff ff       	call   5aca52
  5b6392:	eb 12                	jmp    5b63a6
  5b6394:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b6398:	48 05 20 5b 00 00    	add    rax,0x5b20
  5b639e:	48 89 c7             	mov    rdi,rax
  5b63a1:	e8 0e aa f5 ff       	call   510db4
  5b63a6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b63aa:	c7 80 b0 18 00 00 00 	mov    DWORD PTR [rax+0x18b0],0x0
  5b63b1:	00 00 00 
  5b63b4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b63b8:	c7 80 c4 18 00 00 00 	mov    DWORD PTR [rax+0x18c4],0x0
  5b63bf:	00 00 00 
  5b63c2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b63c6:	be 00 00 00 00       	mov    esi,0x0
  5b63cb:	48 89 c7             	mov    rdi,rax
  5b63ce:	e8 f3 4a ff ff       	call   5aaec6
  5b63d3:	b8 01 00 00 00       	mov    eax,0x1
  5b63d8:	48 83 c4 58          	add    rsp,0x58
  5b63dc:	5b                   	pop    rbx
  5b63dd:	c9                   	leave
  5b63de:	c3                   	ret
