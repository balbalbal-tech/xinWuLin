  5ca10c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca113:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca119:	be aa 00 00 00       	mov    esi,0xaa
  5ca11e:	48 89 c7             	mov    rdi,rax
  5ca121:	e8 14 a7 f0 ff       	call   4d483a
  5ca126:	85 c0                	test   eax,eax
  5ca128:	0f 9f c0             	setg   al
  5ca12b:	84 c0                	test   al,al
  5ca12d:	0f 84 80 00 00 00    	je     5ca1b3
  5ca133:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca13a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca140:	be 43 00 00 00       	mov    esi,0x43
  5ca145:	48 89 c7             	mov    rdi,rax
  5ca148:	e8 ed a6 f0 ff       	call   4d483a
  5ca14d:	83 c0 64             	add    eax,0x64
  5ca150:	48 98                	cdqe
  5ca152:	48 89 c1             	mov    rcx,rax
  5ca155:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5ca15c:	ff
  5ca15d:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5ca164:	0a d7 a3
  5ca167:	48 89 c8             	mov    rax,rcx
  5ca16a:	48 f7 ea             	imul   rdx
  5ca16d:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5ca171:	48 89 c2             	mov    rdx,rax
  5ca174:	48 c1 fa 06          	sar    rdx,0x6
  5ca178:	48 89 c8             	mov    rax,rcx
  5ca17b:	48 c1 f8 3f          	sar    rax,0x3f
  5ca17f:	48 89 d1             	mov    rcx,rdx
  5ca182:	48 29 c1             	sub    rcx,rax
  5ca185:	48 89 c8             	mov    rax,rcx
  5ca188:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5ca18f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca196:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca19c:	b9 01 00 00 00       	mov    ecx,0x1
  5ca1a1:	ba ff ff ff ff       	mov    edx,0xffffffff
  5ca1a6:	be aa 00 00 00       	mov    esi,0xaa
  5ca1ab:	48 89 c7             	mov    rdi,rax
  5ca1ae:	e8 2d 0a 04 00       	call   60abe0
  5ca1b3:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca1ba:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca1c0:	be dd 01 00 00       	mov    esi,0x1dd
  5ca1c5:	48 89 c7             	mov    rdi,rax
  5ca1c8:	e8 6d a6 f0 ff       	call   4d483a
  5ca1cd:	85 c0                	test   eax,eax
  5ca1cf:	0f 9f c0             	setg   al
  5ca1d2:	84 c0                	test   al,al
  5ca1d4:	74 64                	je     5ca23a
  5ca1d6:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca1dd:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca1e3:	be dd 01 00 00       	mov    esi,0x1dd
  5ca1e8:	48 89 c7             	mov    rdi,rax
  5ca1eb:	e8 4a a6 f0 ff       	call   4d483a
  5ca1f0:	ba 64 00 00 00       	mov    edx,0x64
  5ca1f5:	89 d3                	mov    ebx,edx
  5ca1f7:	29 c3                	sub    ebx,eax
  5ca1f9:	89 d8                	mov    eax,ebx
  5ca1fb:	48 98                	cdqe
  5ca1fd:	48 89 c1             	mov    rcx,rax
  5ca200:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5ca207:	ff
  5ca208:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5ca20f:	0a d7 a3
  5ca212:	48 89 c8             	mov    rax,rcx
  5ca215:	48 f7 ea             	imul   rdx
  5ca218:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5ca21c:	48 89 c2             	mov    rdx,rax
  5ca21f:	48 c1 fa 06          	sar    rdx,0x6
  5ca223:	48 89 c8             	mov    rax,rcx
  5ca226:	48 c1 f8 3f          	sar    rax,0x3f
  5ca22a:	48 89 d1             	mov    rcx,rdx
  5ca22d:	48 29 c1             	sub    rcx,rax
  5ca230:	48 89 c8             	mov    rax,rcx
  5ca233:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5ca23a:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca241:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca247:	be a9 00 00 00       	mov    esi,0xa9
  5ca24c:	48 89 c7             	mov    rdi,rax
  5ca24f:	e8 e6 a5 f0 ff       	call   4d483a
  5ca254:	85 c0                	test   eax,eax
  5ca256:	0f 9f c0             	setg   al
  5ca259:	84 c0                	test   al,al
  5ca25b:	0f 84 88 00 00 00    	je     5ca2e9
  5ca261:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca268:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca26e:	be 42 00 00 00       	mov    esi,0x42
  5ca273:	48 89 c7             	mov    rdi,rax
  5ca276:	e8 bf a5 f0 ff       	call   4d483a
  5ca27b:	ba 64 00 00 00       	mov    edx,0x64
  5ca280:	89 d3                	mov    ebx,edx
  5ca282:	29 c3                	sub    ebx,eax
  5ca284:	89 d8                	mov    eax,ebx
  5ca286:	48 98                	cdqe
  5ca288:	48 89 c1             	mov    rcx,rax
  5ca28b:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5ca292:	ff
  5ca293:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5ca29a:	0a d7 a3
  5ca29d:	48 89 c8             	mov    rax,rcx
  5ca2a0:	48 f7 ea             	imul   rdx
  5ca2a3:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5ca2a7:	48 89 c2             	mov    rdx,rax
  5ca2aa:	48 c1 fa 06          	sar    rdx,0x6
  5ca2ae:	48 89 c8             	mov    rax,rcx
  5ca2b1:	48 c1 f8 3f          	sar    rax,0x3f
  5ca2b5:	48 89 d1             	mov    rcx,rdx
  5ca2b8:	48 29 c1             	sub    rcx,rax
  5ca2bb:	48 89 c8             	mov    rax,rcx
  5ca2be:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5ca2c5:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca2cc:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca2d2:	b9 01 00 00 00       	mov    ecx,0x1
  5ca2d7:	ba ff ff ff ff       	mov    edx,0xffffffff
  5ca2dc:	be a9 00 00 00       	mov    esi,0xa9
  5ca2e1:	48 89 c7             	mov    rdi,rax
  5ca2e4:	e8 f7 08 04 00       	call   60abe0
