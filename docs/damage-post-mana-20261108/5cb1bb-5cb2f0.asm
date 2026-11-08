  5cb1bb:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb1c2:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb1c8:	be b5 00 00 00       	mov    esi,0xb5
  5cb1cd:	48 89 c7             	mov    rdi,rax
  5cb1d0:	e8 65 96 f0 ff       	call   4d483a
  5cb1d5:	85 c0                	test   eax,eax
  5cb1d7:	0f 95 c0             	setne  al
  5cb1da:	84 c0                	test   al,al
  5cb1dc:	0f 84 0e 01 00 00    	je     5cb2f0
  5cb1e2:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb1e9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb1ef:	be b5 00 00 00       	mov    esi,0xb5
  5cb1f4:	48 89 c7             	mov    rdi,rax
  5cb1f7:	e8 3e 96 f0 ff       	call   4d483a
  5cb1fc:	48 98                	cdqe
  5cb1fe:	48 89 c1             	mov    rcx,rax
  5cb201:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5cb208:	ff
  5cb209:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5cb210:	0a d7 a3
  5cb213:	48 89 c8             	mov    rax,rcx
  5cb216:	48 f7 ea             	imul   rdx
  5cb219:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5cb21d:	48 89 c2             	mov    rdx,rax
  5cb220:	48 c1 fa 06          	sar    rdx,0x6
  5cb224:	48 89 c8             	mov    rax,rcx
  5cb227:	48 c1 f8 3f          	sar    rax,0x3f
  5cb22b:	48 89 d1             	mov    rcx,rdx
  5cb22e:	48 29 c1             	sub    rcx,rax
  5cb231:	48 89 c8             	mov    rax,rcx
  5cb234:	89 85 c4 fe ff ff    	mov    DWORD PTR [rbp-0x13c],eax
  5cb23a:	83 bd c4 fe ff ff 00 	cmp    DWORD PTR [rbp-0x13c],0x0
  5cb241:	75 0a                	jne    5cb24d
  5cb243:	c7 85 c4 fe ff ff 01 	mov    DWORD PTR [rbp-0x13c],0x1
  5cb24a:	00 00 00
  5cb24d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb254:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  5cb25b:	8b 85 c4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x13c]
  5cb261:	b9 01 00 00 00       	mov    ecx,0x1
  5cb266:	89 c2                	mov    edx,eax
  5cb268:	be 0f 00 00 00       	mov    esi,0xf
  5cb26d:	48 89 df             	mov    rdi,rbx
  5cb270:	e8 6b f9 03 00       	call   60abe0
  5cb275:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb27c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb282:	be 0f 00 00 00       	mov    esi,0xf
  5cb287:	48 89 c7             	mov    rdi,rax
  5cb28a:	e8 ab 95 f0 ff       	call   4d483a
  5cb28f:	89 c3                	mov    ebx,eax
  5cb291:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb298:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb29e:	be 0e 00 00 00       	mov    esi,0xe
  5cb2a3:	48 89 c7             	mov    rdi,rax
  5cb2a6:	e8 8f 95 f0 ff       	call   4d483a
  5cb2ab:	39 c3                	cmp    ebx,eax
  5cb2ad:	0f 9f c0             	setg   al
  5cb2b0:	84 c0                	test   al,al
  5cb2b2:	74 3c                	je     5cb2f0
  5cb2b4:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb2bb:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb2c1:	be 0e 00 00 00       	mov    esi,0xe
  5cb2c6:	48 89 c7             	mov    rdi,rax
  5cb2c9:	e8 6c 95 f0 ff       	call   4d483a
  5cb2ce:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5cb2d5:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5cb2dc:	b9 00 00 00 00       	mov    ecx,0x0
  5cb2e1:	89 c2                	mov    edx,eax
  5cb2e3:	be 0f 00 00 00       	mov    esi,0xf
  5cb2e8:	48 89 df             	mov    rdi,rbx
  5cb2eb:	e8 f0 f8 03 00       	call   60abe0
