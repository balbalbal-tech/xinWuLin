  64a1ae:	55                   	push   rbp
  64a1af:	48 89 e5             	mov    rbp,rsp
  64a1b2:	41 54                	push   r12
  64a1b4:	53                   	push   rbx
  64a1b5:	48 83 ec 60          	sub    rsp,0x60
  64a1b9:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  64a1bd:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  64a1c1:	89 55 ac             	mov    DWORD PTR [rbp-0x54],edx
  64a1c4:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  64a1c9:	0f 84 c0 04 00 00    	je     64a68f
  64a1cf:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  64a1d6:	00
  64a1d7:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  64a1de:	00
  64a1df:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64a1e3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a1e6:	48 83 c0 08          	add    rax,0x8
  64a1ea:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a1ed:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  64a1f1:	48 89 d7             	mov    rdi,rdx
  64a1f4:	ff d0                	call   rax
  64a1f6:	85 c0                	test   eax,eax
  64a1f8:	0f 95 c0             	setne  al
  64a1fb:	84 c0                	test   al,al
  64a1fd:	74 30                	je     64a22f
  64a1ff:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64a203:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  64a207:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a20b:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  64a211:	48 8b 05 b0 42 84 01 	mov    rax,QWORD PTR [rip+0x18442b0]        # 1e8e4c8
  64a218:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  64a21f:	89 d6                	mov    esi,edx
  64a221:	48 89 c7             	mov    rdi,rax
  64a224:	e8 05 12 e7 ff       	call   4bb42e
  64a229:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  64a22d:	eb 51                	jmp    64a280
  64a22f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64a233:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a236:	48 83 c0 10          	add    rax,0x10
  64a23a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a23d:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  64a241:	48 89 d7             	mov    rdi,rdx
  64a244:	ff d0                	call   rax
  64a246:	85 c0                	test   eax,eax
  64a248:	0f 95 c0             	setne  al
  64a24b:	84 c0                	test   al,al
  64a24d:	0f 84 3f 04 00 00    	je     64a692
  64a253:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64a257:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  64a25b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a25f:	48 89 c7             	mov    rdi,rax
  64a262:	e8 87 fc e6 ff       	call   4b9eee
  64a267:	85 c0                	test   eax,eax
  64a269:	0f 95 c0             	setne  al
  64a26c:	84 c0                	test   al,al
  64a26e:	74 10                	je     64a280
  64a270:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a274:	48 89 c7             	mov    rdi,rax
  64a277:	e8 18 59 fb ff       	call   5ffb94
  64a27c:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
