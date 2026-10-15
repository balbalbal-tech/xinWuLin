
--- candidate ---
  4c9025:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c902b:	83 f8 06             	cmp    eax,0x6
  4c902e:	0f 84 73 0e 00 00    	je     4c9ea7 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xae2d>
  4c9034:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c903b:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9041:	83 f8 07             	cmp    eax,0x7
  4c9044:	75 1b                	jne    4c9061 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x9fe7>
  4c9046:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c904d:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9053:	83 f8 05             	cmp    eax,0x5
  4c9056:	0f 84 80 0f 00 00    	je     4c9fdc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xaf62>
  4c905c:	e9 35 0c 00 00       	jmp    4c9c96 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xac1c>
  4c9061:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c9068:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c906e:	83 f8 04             	cmp    eax,0x4
  4c9071:	74 16                	je     4c9089 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa00f>
  4c9073:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c907a:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9080:	83 f8 0e             	cmp    eax,0xe
  4c9083:	0f 85 eb 00 00 00    	jne    4c9174 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa0fa>
  4c9089:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9090:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]

--- candidate ---
  4c903b:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9041:	83 f8 07             	cmp    eax,0x7
  4c9044:	75 1b                	jne    4c9061 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x9fe7>
  4c9046:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c904d:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9053:	83 f8 05             	cmp    eax,0x5
  4c9056:	0f 84 80 0f 00 00    	je     4c9fdc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xaf62>
  4c905c:	e9 35 0c 00 00       	jmp    4c9c96 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xac1c>
  4c9061:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c9068:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c906e:	83 f8 04             	cmp    eax,0x4
  4c9071:	74 16                	je     4c9089 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa00f>
  4c9073:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c907a:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9080:	83 f8 0e             	cmp    eax,0xe
  4c9083:	0f 85 eb 00 00 00    	jne    4c9174 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa0fa>
  4c9089:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9090:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9096:	83 f8 05             	cmp    eax,0x5
  4c9099:	75 49                	jne    4c90e4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa06a>
  4c909b:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c90a2:	8b 80 44 13 00 00    	mov    eax,DWORD PTR [rax+0x1344]

--- candidate ---
  4c9068:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c906e:	83 f8 04             	cmp    eax,0x4
  4c9071:	74 16                	je     4c9089 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa00f>
  4c9073:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c907a:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9080:	83 f8 0e             	cmp    eax,0xe
  4c9083:	0f 85 eb 00 00 00    	jne    4c9174 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa0fa>
  4c9089:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9090:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9096:	83 f8 05             	cmp    eax,0x5
  4c9099:	75 49                	jne    4c90e4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa06a>
  4c909b:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c90a2:	8b 80 44 13 00 00    	mov    eax,DWORD PTR [rax+0x1344]
  4c90a8:	89 c3                	mov    ebx,eax
  4c90aa:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c90b1:	48 89 c7             	mov    rdi,rax
  4c90b4:	e8 11 0e ff ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  4c90b9:	39 c3                	cmp    ebx,eax
  4c90bb:	75 27                	jne    4c90e4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa06a>
  4c90bd:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c90c4:	8b 98 48 13 00 00    	mov    ebx,DWORD PTR [rax+0x1348]
  4c90ca:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]

--- candidate ---
  4c907a:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9080:	83 f8 0e             	cmp    eax,0xe
  4c9083:	0f 85 eb 00 00 00    	jne    4c9174 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa0fa>
  4c9089:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9090:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9096:	83 f8 05             	cmp    eax,0x5
  4c9099:	75 49                	jne    4c90e4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa06a>
  4c909b:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c90a2:	8b 80 44 13 00 00    	mov    eax,DWORD PTR [rax+0x1344]
  4c90a8:	89 c3                	mov    ebx,eax
  4c90aa:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c90b1:	48 89 c7             	mov    rdi,rax
  4c90b4:	e8 11 0e ff ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  4c90b9:	39 c3                	cmp    ebx,eax
  4c90bb:	75 27                	jne    4c90e4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa06a>
  4c90bd:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c90c4:	8b 98 48 13 00 00    	mov    ebx,DWORD PTR [rax+0x1348]
  4c90ca:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c90d1:	48 89 c7             	mov    rdi,rax
  4c90d4:	e8 03 0e ff ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  4c90d9:	39 c3                	cmp    ebx,eax
  4c90db:	75 07                	jne    4c90e4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa06a>

--- candidate ---
  4c9164:	e8 53 b7 00 00       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  4c9169:	89 85 64 ff ff ff    	mov    DWORD PTR [rbp-0x9c],eax
  4c916f:	e9 0b 03 00 00       	jmp    4c947f <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa405>
  4c9174:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c917b:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9181:	83 f8 0d             	cmp    eax,0xd
  4c9184:	0f 85 fb 01 00 00    	jne    4c9385 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa30b>
  4c918a:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9191:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9197:	83 f8 05             	cmp    eax,0x5
  4c919a:	75 5f                	jne    4c91fb <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa181>
  4c919c:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c91a3:	be 00 00 00 40       	mov    esi,0x40000000
  4c91a8:	48 89 c7             	mov    rdi,rax
  4c91ab:	e8 32 b7 00 00       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  4c91b0:	85 c0                	test   eax,eax
  4c91b2:	75 47                	jne    4c91fb <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa181>
  4c91b4:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c91bb:	8b 98 ec 00 00 00    	mov    ebx,DWORD PTR [rax+0xec]
  4c91c1:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c91c8:	48 89 c7             	mov    rdi,rax
  4c91cb:	e8 fa 0c ff ff       	call   4b9eca <Decrypt@@Base+0xc6fb>

--- candidate ---
  4c917b:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9181:	83 f8 0d             	cmp    eax,0xd
  4c9184:	0f 85 fb 01 00 00    	jne    4c9385 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa30b>
  4c918a:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9191:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9197:	83 f8 05             	cmp    eax,0x5
  4c919a:	75 5f                	jne    4c91fb <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa181>
  4c919c:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c91a3:	be 00 00 00 40       	mov    esi,0x40000000
  4c91a8:	48 89 c7             	mov    rdi,rax
  4c91ab:	e8 32 b7 00 00       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  4c91b0:	85 c0                	test   eax,eax
  4c91b2:	75 47                	jne    4c91fb <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa181>
  4c91b4:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c91bb:	8b 98 ec 00 00 00    	mov    ebx,DWORD PTR [rax+0xec]
  4c91c1:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c91c8:	48 89 c7             	mov    rdi,rax
  4c91cb:	e8 fa 0c ff ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  4c91d0:	39 c3                	cmp    ebx,eax
  4c91d2:	75 27                	jne    4c91fb <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa181>
  4c91d4:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c91db:	8b 98 e8 00 00 00    	mov    ebx,DWORD PTR [rax+0xe8]

--- candidate ---
  4c92a2:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c92a8:	85 c0                	test   eax,eax
  4c92aa:	78 16                	js     4c92c2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa248>
  4c92ac:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c92b3:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c92b9:	83 f8 04             	cmp    eax,0x4
  4c92bc:	0f 8e 39 0a 00 00    	jle    4c9cfb <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xac81>
  4c92c2:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c92c9:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c92cf:	83 f8 05             	cmp    eax,0x5
  4c92d2:	0f 85 8b 00 00 00    	jne    4c9363 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa2e9>
  4c92d8:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c92df:	0f b6 80 d2 00 00 00 	movzx  eax,BYTE PTR [rax+0xd2]
  4c92e6:	84 c0                	test   al,al
  4c92e8:	74 79                	je     4c9363 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa2e9>
  4c92ea:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  4c92ee:	48 89 c7             	mov    rdi,rax
  4c92f1:	e8 9e 68 13 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  4c92f6:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  4c92fa:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9301:	48 89 c7             	mov    rdi,rax
  4c9304:	e8 8b 68 13 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>

--- candidate ---
  4c92b3:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c92b9:	83 f8 04             	cmp    eax,0x4
  4c92bc:	0f 8e 39 0a 00 00    	jle    4c9cfb <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xac81>
  4c92c2:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c92c9:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c92cf:	83 f8 05             	cmp    eax,0x5
  4c92d2:	0f 85 8b 00 00 00    	jne    4c9363 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa2e9>
  4c92d8:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c92df:	0f b6 80 d2 00 00 00 	movzx  eax,BYTE PTR [rax+0xd2]
  4c92e6:	84 c0                	test   al,al
  4c92e8:	74 79                	je     4c9363 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa2e9>
  4c92ea:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  4c92ee:	48 89 c7             	mov    rdi,rax
  4c92f1:	e8 9e 68 13 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  4c92f6:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  4c92fa:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9301:	48 89 c7             	mov    rdi,rax
  4c9304:	e8 8b 68 13 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  4c9309:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  4c930d:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  4c9312:	0f 84 7c 0d 00 00    	je     4ca094 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb01a>
  4c9318:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0

--- candidate ---
  4c9375:	e8 42 b5 00 00       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  4c937a:	89 85 64 ff ff ff    	mov    DWORD PTR [rbp-0x9c],eax
  4c9380:	e9 fa 00 00 00       	jmp    4c947f <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa405>
  4c9385:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c938c:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9392:	83 f8 07             	cmp    eax,0x7
  4c9395:	0f 85 e4 00 00 00    	jne    4c947f <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa405>
  4c939b:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c93a2:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c93a8:	83 f8 05             	cmp    eax,0x5
  4c93ab:	75 47                	jne    4c93f4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa37a>
  4c93ad:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c93b4:	8b 98 ec 00 00 00    	mov    ebx,DWORD PTR [rax+0xec]
  4c93ba:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c93c1:	48 89 c7             	mov    rdi,rax
  4c93c4:	e8 01 0b ff ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  4c93c9:	39 c3                	cmp    ebx,eax
  4c93cb:	75 27                	jne    4c93f4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa37a>
  4c93cd:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c93d4:	8b 98 e8 00 00 00    	mov    ebx,DWORD PTR [rax+0xe8]
  4c93da:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c93e1:	48 89 c7             	mov    rdi,rax

--- candidate ---
  4c938c:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9392:	83 f8 07             	cmp    eax,0x7
  4c9395:	0f 85 e4 00 00 00    	jne    4c947f <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa405>
  4c939b:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c93a2:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c93a8:	83 f8 05             	cmp    eax,0x5
  4c93ab:	75 47                	jne    4c93f4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa37a>
  4c93ad:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c93b4:	8b 98 ec 00 00 00    	mov    ebx,DWORD PTR [rax+0xec]
  4c93ba:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c93c1:	48 89 c7             	mov    rdi,rax
  4c93c4:	e8 01 0b ff ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  4c93c9:	39 c3                	cmp    ebx,eax
  4c93cb:	75 27                	jne    4c93f4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa37a>
  4c93cd:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c93d4:	8b 98 e8 00 00 00    	mov    ebx,DWORD PTR [rax+0xe8]
  4c93da:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c93e1:	48 89 c7             	mov    rdi,rax
  4c93e4:	e8 f3 0a ff ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  4c93e9:	39 c3                	cmp    ebx,eax
  4c93eb:	75 07                	jne    4c93f4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa37a>
  4c93ed:	b8 01 00 00 00       	mov    eax,0x1

--- candidate ---
  4c95b4:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c95ba:	83 f8 06             	cmp    eax,0x6
  4c95bd:	0f 84 e4 08 00 00    	je     4c9ea7 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xae2d>
  4c95c3:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c95ca:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c95d0:	83 f8 06             	cmp    eax,0x6
  4c95d3:	0f 84 ce 08 00 00    	je     4c9ea7 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xae2d>
  4c95d9:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c95e0:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c95e6:	83 f8 05             	cmp    eax,0x5
  4c95e9:	75 3e                	jne    4c9629 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa5af>
  4c95eb:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c95f2:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c95f8:	83 f8 05             	cmp    eax,0x5
  4c95fb:	75 2c                	jne    4c9629 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa5af>
  4c95fd:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c9604:	0f b6 80 d2 00 00 00 	movzx  eax,BYTE PTR [rax+0xd2]
  4c960b:	84 c0                	test   al,al
  4c960d:	0f 84 76 06 00 00    	je     4c9c89 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xac0f>
  4c9613:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c961a:	0f b6 80 d2 00 00 00 	movzx  eax,BYTE PTR [rax+0xd2]
  4c9621:	84 c0                	test   al,al

--- candidate ---
  4c95ca:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c95d0:	83 f8 06             	cmp    eax,0x6
  4c95d3:	0f 84 ce 08 00 00    	je     4c9ea7 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xae2d>
  4c95d9:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c95e0:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c95e6:	83 f8 05             	cmp    eax,0x5
  4c95e9:	75 3e                	jne    4c9629 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa5af>
  4c95eb:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c95f2:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c95f8:	83 f8 05             	cmp    eax,0x5
  4c95fb:	75 2c                	jne    4c9629 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa5af>
  4c95fd:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c9604:	0f b6 80 d2 00 00 00 	movzx  eax,BYTE PTR [rax+0xd2]
  4c960b:	84 c0                	test   al,al
  4c960d:	0f 84 76 06 00 00    	je     4c9c89 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xac0f>
  4c9613:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c961a:	0f b6 80 d2 00 00 00 	movzx  eax,BYTE PTR [rax+0xd2]
  4c9621:	84 c0                	test   al,al
  4c9623:	0f 84 6d 07 00 00    	je     4c9d96 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xad1c>
  4c9629:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c9630:	48 89 c7             	mov    rdi,rax
  4c9633:	e8 5c 65 13 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>

--- candidate ---
  4c95e0:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c95e6:	83 f8 05             	cmp    eax,0x5
  4c95e9:	75 3e                	jne    4c9629 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa5af>
  4c95eb:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c95f2:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c95f8:	83 f8 05             	cmp    eax,0x5
  4c95fb:	75 2c                	jne    4c9629 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa5af>
  4c95fd:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c9604:	0f b6 80 d2 00 00 00 	movzx  eax,BYTE PTR [rax+0xd2]
  4c960b:	84 c0                	test   al,al
  4c960d:	0f 84 76 06 00 00    	je     4c9c89 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xac0f>
  4c9613:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c961a:	0f b6 80 d2 00 00 00 	movzx  eax,BYTE PTR [rax+0xd2]
  4c9621:	84 c0                	test   al,al
  4c9623:	0f 84 6d 07 00 00    	je     4c9d96 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xad1c>
  4c9629:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c9630:	48 89 c7             	mov    rdi,rax
  4c9633:	e8 5c 65 13 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  4c9638:	48 89 45 88          	mov    QWORD PTR [rbp-0x78],rax
  4c963c:	83 bd 5c ff ff ff 00 	cmp    DWORD PTR [rbp-0xa4],0x0
  4c9643:	74 6d                	je     4c96b2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa638>
  4c9645:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]

--- candidate ---
  4c9638:	48 89 45 88          	mov    QWORD PTR [rbp-0x78],rax
  4c963c:	83 bd 5c ff ff ff 00 	cmp    DWORD PTR [rbp-0xa4],0x0
  4c9643:	74 6d                	je     4c96b2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa638>
  4c9645:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c964c:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9652:	83 f8 05             	cmp    eax,0x5
  4c9655:	75 5b                	jne    4c96b2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa638>
  4c9657:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c965e:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9664:	83 f8 05             	cmp    eax,0x5
  4c9667:	75 49                	jne    4c96b2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa638>
  4c9669:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9670:	48 89 c7             	mov    rdi,rax
  4c9673:	e8 52 08 ff ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  4c9678:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  4c967b:	48 83 7d 88 00       	cmp    QWORD PTR [rbp-0x78],0x0
  4c9680:	74 23                	je     4c96a5 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa62b>
  4c9682:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4c9686:	48 8d 90 28 5f 00 00 	lea    rdx,[rax+0x5f28]
  4c968d:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  4c9690:	89 c6                	mov    esi,eax
  4c9692:	48 89 d7             	mov    rdi,rdx

--- candidate ---
  4c964c:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9652:	83 f8 05             	cmp    eax,0x5
  4c9655:	75 5b                	jne    4c96b2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa638>
  4c9657:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c965e:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9664:	83 f8 05             	cmp    eax,0x5
  4c9667:	75 49                	jne    4c96b2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa638>
  4c9669:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9670:	48 89 c7             	mov    rdi,rax
  4c9673:	e8 52 08 ff ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  4c9678:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  4c967b:	48 83 7d 88 00       	cmp    QWORD PTR [rbp-0x78],0x0
  4c9680:	74 23                	je     4c96a5 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa62b>
  4c9682:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4c9686:	48 8d 90 28 5f 00 00 	lea    rdx,[rax+0x5f28]
  4c968d:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  4c9690:	89 c6                	mov    esi,eax
  4c9692:	48 89 d7             	mov    rdi,rdx
  4c9695:	e8 34 0d 07 00       	call   53a3ce <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8b00>
  4c969a:	85 c0                	test   eax,eax
  4c969c:	74 07                	je     4c96a5 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa62b>
  4c969e:	b8 01 00 00 00       	mov    eax,0x1

--- candidate ---
  4c96eb:	0f 84 ab 06 00 00    	je     4c9d9c <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xad22>
  4c96f1:	83 7d 94 08          	cmp    DWORD PTR [rbp-0x6c],0x8
  4c96f5:	0f 84 06 06 00 00    	je     4c9d01 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xac87>
  4c96fb:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c9702:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9708:	83 f8 05             	cmp    eax,0x5
  4c970b:	0f 85 7e 04 00 00    	jne    4c9b8f <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xab15>
  4c9711:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c9718:	48 89 c7             	mov    rdi,rax
  4c971b:	e8 74 64 13 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  4c9720:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  4c9724:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  4c9729:	0f 84 61 09 00 00    	je     4ca090 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb016>
  4c972f:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9736:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c973c:	85 c0                	test   eax,eax
  4c973e:	78 16                	js     4c9756 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa6dc>
  4c9740:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9747:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c974d:	83 f8 04             	cmp    eax,0x4
  4c9750:	0f 8e ae 05 00 00    	jle    4c9d04 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xac8a>
  4c9756:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]

--- candidate ---
  4c9747:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c974d:	83 f8 04             	cmp    eax,0x4
  4c9750:	0f 8e ae 05 00 00    	jle    4c9d04 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xac8a>
  4c9756:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c975d:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9763:	83 f8 0c             	cmp    eax,0xc
  4c9766:	0f 84 3a 07 00 00    	je     4c9ea6 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xae2c>
  4c976c:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9773:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9779:	83 f8 05             	cmp    eax,0x5
  4c977c:	0f 85 e5 03 00 00    	jne    4c9b67 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xaaed>
  4c9782:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9789:	0f b6 80 d2 00 00 00 	movzx  eax,BYTE PTR [rax+0xd2]
  4c9790:	84 c0                	test   al,al
  4c9792:	0f 84 cf 03 00 00    	je     4c9b67 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xaaed>
  4c9798:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c979f:	48 89 c7             	mov    rdi,rax
  4c97a2:	e8 ed 63 13 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  4c97a7:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4c97ab:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  4c97b0:	0f 84 dd 08 00 00    	je     4ca093 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb019>
  4c97b6:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]

--- candidate ---
  4c975d:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9763:	83 f8 0c             	cmp    eax,0xc
  4c9766:	0f 84 3a 07 00 00    	je     4c9ea6 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xae2c>
  4c976c:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9773:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9779:	83 f8 05             	cmp    eax,0x5
  4c977c:	0f 85 e5 03 00 00    	jne    4c9b67 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xaaed>
  4c9782:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9789:	0f b6 80 d2 00 00 00 	movzx  eax,BYTE PTR [rax+0xd2]
  4c9790:	84 c0                	test   al,al
  4c9792:	0f 84 cf 03 00 00    	je     4c9b67 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xaaed>
  4c9798:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c979f:	48 89 c7             	mov    rdi,rax
  4c97a2:	e8 ed 63 13 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  4c97a7:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4c97ab:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  4c97b0:	0f 84 dd 08 00 00    	je     4ca093 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb019>
  4c97b6:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c97bd:	48 89 c7             	mov    rdi,rax
  4c97c0:	e8 05 07 ff ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  4c97c5:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4c97c9:	48 81 c2 28 5f 00 00 	add    rdx,0x5f28

--- candidate ---
  4c9b5a:	84 c0                	test   al,al
  4c9b5c:	0f 84 98 02 00 00    	je     4c9dfa <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xad80>
  4c9b62:	e9 2f 01 00 00       	jmp    4c9c96 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xac1c>
  4c9b67:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9b6e:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9b74:	83 f8 05             	cmp    eax,0x5
  4c9b77:	75 16                	jne    4c9b8f <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xab15>
  4c9b79:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9b80:	0f b6 80 d2 00 00 00 	movzx  eax,BYTE PTR [rax+0xd2]
  4c9b87:	84 c0                	test   al,al
  4c9b89:	0f 84 6e 02 00 00    	je     4c9dfd <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xad83>
  4c9b8f:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4c9b96:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9b9c:	83 f8 07             	cmp    eax,0x7
  4c9b9f:	75 30                	jne    4c9bd1 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xab57>
  4c9ba1:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9ba8:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9bae:	85 c0                	test   eax,eax
  4c9bb0:	0f 88 d6 00 00 00    	js     4c9c8c <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xac12>
  4c9bb6:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4c9bbd:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c9bc3:	83 f8 04             	cmp    eax,0x4

--- candidate ---
  594fa2:	0f 84 33 05 00 00    	je     5954db <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x63c0d>
  594fa8:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  594fac:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  594fb0:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  594fb4:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  594fba:	83 f8 05             	cmp    eax,0x5
  594fbd:	74 2c                	je     594feb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x6371d>
  594fbf:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  594fc3:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  594fc9:	85 c0                	test   eax,eax
  594fcb:	74 1e                	je     594feb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x6371d>
  594fcd:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  594fd1:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  594fd7:	83 f8 01             	cmp    eax,0x1
  594fda:	74 0f                	je     594feb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x6371d>
  594fdc:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  594fe0:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  594fe6:	83 f8 02             	cmp    eax,0x2
  594fe9:	75 56                	jne    595041 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x63773>
  594feb:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  594fef:	8b 80 fc 0e 00 00    	mov    eax,DWORD PTR [rax+0xefc]
  594ff5:	85 c0                	test   eax,eax

--- candidate ---
  5ad38e:	74 07                	je     5ad397 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bac9>
  5ad390:	b8 00 00 00 00       	mov    eax,0x0
  5ad395:	eb 55                	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5ad397:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad39b:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ad3a1:	83 f8 05             	cmp    eax,0x5
  5ad3a4:	75 41                	jne    5ad3e7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb19>
  5ad3a6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad3aa:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5ad3ad:	85 c0                	test   eax,eax
  5ad3af:	78 2b                	js     5ad3dc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb0e>
  5ad3b1:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  5ad3b4:	0f b7 c8             	movzx  ecx,ax
  5ad3b7:	48 8b 05 aa 0b 8e 01 	mov    rax,QWORD PTR [rip+0x18e0baa]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5ad3be:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5ad3c1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad3c5:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5ad3c8:	48 98                	cdqe
  5ad3ca:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5ad3d1:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5ad3d5:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  5ad3d8:	39 c1                	cmp    ecx,eax

--- candidate ---
  5ad592:	8b 90 f0 00 00 00    	mov    edx,DWORD PTR [rax+0xf0]
  5ad598:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad59c:	89 90 d0 14 00 00    	mov    DWORD PTR [rax+0x14d0],edx
  5ad5a2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad5a6:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ad5ac:	83 f8 05             	cmp    eax,0x5
  5ad5af:	0f 84 b0 00 00 00    	je     5ad665 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bd97>
  5ad5b5:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad5b9:	0f b6 40 5a          	movzx  eax,BYTE PTR [rax+0x5a]
  5ad5bd:	0f be d0             	movsx  edx,al
  5ad5c0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad5c4:	be 00 40 00 00       	mov    esi,0x4000
  5ad5c9:	48 89 c7             	mov    rdi,rax
  5ad5cc:	e8 c7 bd ff ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  5ad5d1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad5d5:	0f b6 50 5a          	movzx  edx,BYTE PTR [rax+0x5a]
  5ad5d9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad5dd:	88 90 d0 00 00 00    	mov    BYTE PTR [rax+0xd0],dl
  5ad5e3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad5e7:	8b 40 5c             	mov    eax,DWORD PTR [rax+0x5c]
  5ad5ea:	89 c2                	mov    edx,eax
  5ad5ec:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]

--- candidate ---
  5ae4d3:	e8 08 7f 00 00       	call   5b63e0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84b12>
  5ae4d8:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae4db:	e9 65 03 00 00       	jmp    5ae845 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf77>
  5ae4e0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae4e4:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ae4ea:	83 f8 0d             	cmp    eax,0xd
  5ae4ed:	75 18                	jne    5ae507 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cc39>
  5ae4ef:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae4f3:	48 89 c7             	mov    rdi,rax
  5ae4f6:	e8 db 37 ff ff       	call   5a1cd6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x70408>
  5ae4fb:	83 f8 05             	cmp    eax,0x5
  5ae4fe:	75 07                	jne    5ae507 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cc39>
  5ae500:	b8 01 00 00 00       	mov    eax,0x1
  5ae505:	eb 05                	jmp    5ae50c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cc3e>
  5ae507:	b8 00 00 00 00       	mov    eax,0x0
  5ae50c:	84 c0                	test   al,al
  5ae50e:	0f 85 21 03 00 00    	jne    5ae835 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cf67>
  5ae514:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ae518:	48 89 c7             	mov    rdi,rax
  5ae51b:	e8 ec a2 00 00       	call   5b880c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86f3e>
  5ae520:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5ae523:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]

--- candidate ---
  5b48af:	0f 84 f4 09 00 00    	je     5b52a9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x839db>
  5b48b5:	83 bd 74 ff ff ff 19 	cmp    DWORD PTR [rbp-0x8c],0x19
  5b48bc:	0f 84 e7 09 00 00    	je     5b52a9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x839db>
  5b48c2:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b48c9:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b48cf:	83 f8 05             	cmp    eax,0x5
  5b48d2:	74 3a                	je     5b490e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83040>
  5b48d4:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b48db:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b48e1:	83 f8 0d             	cmp    eax,0xd
  5b48e4:	74 28                	je     5b490e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83040>
  5b48e6:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b48ed:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b48f3:	83 f8 0e             	cmp    eax,0xe
  5b48f6:	74 16                	je     5b490e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83040>
  5b48f8:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b48ff:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b4905:	83 f8 07             	cmp    eax,0x7
  5b4908:	0f 85 7c 02 00 00    	jne    5b4b8a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x832bc>
  5b490e:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b4915:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b491b:	83 f8 05             	cmp    eax,0x5

--- candidate ---
  5b48ed:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b48f3:	83 f8 0e             	cmp    eax,0xe
  5b48f6:	74 16                	je     5b490e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83040>
  5b48f8:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b48ff:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b4905:	83 f8 07             	cmp    eax,0x7
  5b4908:	0f 85 7c 02 00 00    	jne    5b4b8a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x832bc>
  5b490e:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b4915:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b491b:	83 f8 05             	cmp    eax,0x5
  5b491e:	74 3a                	je     5b495a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8308c>
  5b4920:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b4927:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b492d:	83 f8 0d             	cmp    eax,0xd
  5b4930:	74 28                	je     5b495a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8308c>
  5b4932:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b4939:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b493f:	83 f8 0e             	cmp    eax,0xe
  5b4942:	74 16                	je     5b495a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8308c>
  5b4944:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b494b:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b4951:	83 f8 07             	cmp    eax,0x7

--- candidate ---
  5b48ff:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b4905:	83 f8 07             	cmp    eax,0x7
  5b4908:	0f 85 7c 02 00 00    	jne    5b4b8a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x832bc>
  5b490e:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b4915:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b491b:	83 f8 05             	cmp    eax,0x5
  5b491e:	74 3a                	je     5b495a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8308c>
  5b4920:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b4927:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b492d:	83 f8 0d             	cmp    eax,0xd
  5b4930:	74 28                	je     5b495a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8308c>
  5b4932:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b4939:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b493f:	83 f8 0e             	cmp    eax,0xe
  5b4942:	74 16                	je     5b495a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8308c>
  5b4944:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b494b:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b4951:	83 f8 07             	cmp    eax,0x7
  5b4954:	0f 85 30 02 00 00    	jne    5b4b8a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x832bc>
  5b495a:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b4961:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  5b4965:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]

--- candidate ---
  5b4939:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b493f:	83 f8 0e             	cmp    eax,0xe
  5b4942:	74 16                	je     5b495a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8308c>
  5b4944:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b494b:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b4951:	83 f8 07             	cmp    eax,0x7
  5b4954:	0f 85 30 02 00 00    	jne    5b4b8a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x832bc>
  5b495a:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b4961:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  5b4965:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b4969:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b496f:	83 f8 05             	cmp    eax,0x5
  5b4972:	0f 84 8f 00 00 00    	je     5b4a07 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83139>
  5b4978:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b497c:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  5b4982:	85 c0                	test   eax,eax
  5b4984:	7e 79                	jle    5b49ff <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83131>
  5b4986:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b498a:	8b 80 ec 00 00 00    	mov    eax,DWORD PTR [rax+0xec]
  5b4990:	85 c0                	test   eax,eax
  5b4992:	74 6b                	je     5b49ff <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83131>
  5b4994:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]

--- candidate ---
  5b4954:	0f 85 30 02 00 00    	jne    5b4b8a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x832bc>
  5b495a:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5b4961:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  5b4965:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b4969:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b496f:	83 f8 05             	cmp    eax,0x5
  5b4972:	0f 84 8f 00 00 00    	je     5b4a07 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83139>
  5b4978:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b497c:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  5b4982:	85 c0                	test   eax,eax
  5b4984:	7e 79                	jle    5b49ff <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83131>
  5b4986:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b498a:	8b 80 ec 00 00 00    	mov    eax,DWORD PTR [rax+0xec]
  5b4990:	85 c0                	test   eax,eax
  5b4992:	74 6b                	je     5b49ff <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83131>
  5b4994:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b4998:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5b499e:	48 8b 05 23 9b 8d 01 	mov    rax,QWORD PTR [rip+0x18d9b23]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b49a5:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b49ac:	89 d6                	mov    esi,edx
  5b49ae:	48 89 c7             	mov    rdi,rax
  5b49b1:	e8 78 6a f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>

--- candidate ---
  5b4a06:	00 
  5b4a07:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b4a0e:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  5b4a12:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  5b4a16:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b4a1c:	83 f8 05             	cmp    eax,0x5
  5b4a1f:	0f 84 8f 00 00 00    	je     5b4ab4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x831e6>
  5b4a25:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  5b4a29:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  5b4a2f:	85 c0                	test   eax,eax
  5b4a31:	7e 79                	jle    5b4aac <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x831de>
  5b4a33:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  5b4a37:	8b 80 ec 00 00 00    	mov    eax,DWORD PTR [rax+0xec]
  5b4a3d:	85 c0                	test   eax,eax
  5b4a3f:	74 6b                	je     5b4aac <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x831de>
  5b4a41:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  5b4a45:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5b4a4b:	48 8b 05 76 9a 8d 01 	mov    rax,QWORD PTR [rip+0x18d9a76]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b4a52:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b4a59:	89 d6                	mov    esi,edx
  5b4a5b:	48 89 c7             	mov    rdi,rax
  5b4a5e:	e8 cb 69 f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>

--- candidate ---
  5b70b1:	00 00 00 
  5b70b4:	c7 85 10 ff ff ff 00 	mov    DWORD PTR [rbp-0xf0],0x0
  5b70bb:	00 00 00 
  5b70be:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b70c5:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b70cb:	83 f8 05             	cmp    eax,0x5
  5b70ce:	74 1b                	je     5b70eb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8581d>
  5b70d0:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b70d7:	48 05 40 12 00 00    	add    rax,0x1240
  5b70dd:	48 89 c7             	mov    rdi,rax
  5b70e0:	e8 8f a6 02 00       	call   5e1774 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xafea6>
  5b70e5:	89 85 10 ff ff ff    	mov    DWORD PTR [rbp-0xf0],eax
  5b70eb:	c7 85 14 ff ff ff ff 	mov    DWORD PTR [rbp-0xec],0xffffffff
  5b70f2:	ff ff ff 
  5b70f5:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5b70fc:	00 00 00 
  5b70ff:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7106:	48 89 c7             	mov    rdi,rax
  5b7109:	e8 e0 2d f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b710e:	85 c0                	test   eax,eax
  5b7110:	0f 95 c0             	setne  al
  5b7113:	84 c0                	test   al,al

--- candidate ---
  5bb1de:	53                   	push   rbx
  5bb1df:	48 83 ec 68          	sub    rsp,0x68
  5bb1e3:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  5bb1e7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5bb1eb:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5bb1f1:	83 f8 05             	cmp    eax,0x5
  5bb1f4:	0f 85 cd 02 00 00    	jne    5bb4c7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x89bf9>
  5bb1fa:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5bb1fe:	48 89 c7             	mov    rdi,rax
  5bb201:	e8 8e 49 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5bb206:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5bb20a:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5bb20f:	75 0a                	jne    5bb21b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8994d>
  5bb211:	b8 00 00 00 00       	mov    eax,0x0
  5bb216:	e9 7c 03 00 00       	jmp    5bb597 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x89cc9>
  5bb21b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5bb21f:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5bb225:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  5bb228:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5bb22c:	48 8d 90 a8 03 00 00 	lea    rdx,[rax+0x3a8]
  5bb233:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  5bb236:	89 c6                	mov    esi,eax

--- candidate ---
  5bf192:	0f 95 c0             	setne  al
  5bf195:	84 c0                	test   al,al
  5bf197:	74 1d                	je     5bf1b6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d8e8>
  5bf199:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf19d:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5bf1a3:	83 f8 05             	cmp    eax,0x5
  5bf1a6:	74 37                	je     5bf1df <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d911>
  5bf1a8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf1ac:	48 89 c7             	mov    rdi,rax
  5bf1af:	e8 2c af ff ff       	call   5ba0e0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88812>
  5bf1b4:	eb 29                	jmp    5bf1df <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d911>
  5bf1b6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf1ba:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5bf1c0:	83 f8 0b             	cmp    eax,0xb
  5bf1c3:	75 0e                	jne    5bf1d3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d905>
  5bf1c5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf1c9:	48 89 c7             	mov    rdi,rax
  5bf1cc:	e8 8f b2 ff ff       	call   5ba460 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88b92>
  5bf1d1:	eb 0c                	jmp    5bf1df <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d911>
  5bf1d3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf1d7:	48 89 c7             	mov    rdi,rax
  5bf1da:	e8 97 70 ff ff       	call   5b6276 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x849a8>

--- candidate ---
  5c4055:	48 89 c7             	mov    rdi,rax
  5c4058:	e8 4f 2f 01 00       	call   5d6fac <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa56de>
  5c405d:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5c4061:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  5c4068:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c406e:	83 f8 05             	cmp    eax,0x5
  5c4071:	75 07                	jne    5c407a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x927ac>
  5c4073:	bb 14 00 00 00       	mov    ebx,0x14
  5c4078:	eb 05                	jmp    5c407f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x927b1>
  5c407a:	bb 05 00 00 00       	mov    ebx,0x5
  5c407f:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  5c4086:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c4089:	48 83 c0 10          	add    rax,0x10
  5c408d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c4090:	48 8b 95 d8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x128]
  5c4097:	be 00 00 00 00       	mov    esi,0x0
  5c409c:	48 89 d7             	mov    rdi,rdx
  5c409f:	ff d0                	call   rax
  5c40a1:	48 8b 95 e8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x118]
  5c40a8:	0f b7 92 d6 00 00 00 	movzx  edx,WORD PTR [rdx+0xd6]
  5c40af:	44 0f bf ca          	movsx  r9d,dx
  5c40b3:	44 8b 85 c8 fe ff ff 	mov    r8d,DWORD PTR [rbp-0x138]

--- candidate ---
  5c4be8:	48 89 c7             	mov    rdi,rax
  5c4beb:	e8 bc 23 01 00       	call   5d6fac <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa56de>
  5c4bf0:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  5c4bf7:	48 8b 85 58 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a8]
  5c4bfe:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c4c04:	83 f8 05             	cmp    eax,0x5
  5c4c07:	75 07                	jne    5c4c10 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x93342>
  5c4c09:	bb 14 00 00 00       	mov    ebx,0x14
  5c4c0e:	eb 05                	jmp    5c4c15 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x93347>
  5c4c10:	bb 05 00 00 00       	mov    ebx,0x5
  5c4c15:	48 8b 85 48 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1b8]
  5c4c1c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c4c1f:	48 83 c0 10          	add    rax,0x10
  5c4c23:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c4c26:	48 8b 95 48 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1b8]
  5c4c2d:	be 00 00 00 00       	mov    esi,0x0
  5c4c32:	48 89 d7             	mov    rdi,rdx
  5c4c35:	ff d0                	call   rax
  5c4c37:	48 8b 95 58 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1a8]
  5c4c3e:	0f b7 92 d6 00 00 00 	movzx  edx,WORD PTR [rdx+0xd6]
  5c4c45:	44 0f bf ca          	movsx  r9d,dx
  5c4c49:	44 8b 85 38 fe ff ff 	mov    r8d,DWORD PTR [rbp-0x1c8]

--- candidate ---
  5c5f3c:	48 89 c7             	mov    rdi,rax
  5c5f3f:	e8 68 10 01 00       	call   5d6fac <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa56de>
  5c5f44:	48 89 85 b8 fc ff ff 	mov    QWORD PTR [rbp-0x348],rax
  5c5f4b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c5f52:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c5f58:	83 f8 05             	cmp    eax,0x5
  5c5f5b:	75 07                	jne    5c5f64 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x94696>
  5c5f5d:	bb 14 00 00 00       	mov    ebx,0x14
  5c5f62:	eb 05                	jmp    5c5f69 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9469b>
  5c5f64:	bb 05 00 00 00       	mov    ebx,0x5
  5c5f69:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c5f70:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5f73:	48 83 c0 10          	add    rax,0x10
  5c5f77:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5f7a:	48 8b 95 e8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x718]
  5c5f81:	be 00 00 00 00       	mov    esi,0x0
  5c5f86:	48 89 d7             	mov    rdi,rdx
  5c5f89:	ff d0                	call   rax
  5c5f8b:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5c5f92:	0f b7 92 d6 00 00 00 	movzx  edx,WORD PTR [rdx+0xd6]
  5c5f99:	44 0f bf ca          	movsx  r9d,dx
  5c5f9d:	44 8b 85 d8 f8 ff ff 	mov    r8d,DWORD PTR [rbp-0x728]

--- candidate ---
  5c6b58:	00 00 00 
  5c6b5b:	83 bd f4 fc ff ff 0d 	cmp    DWORD PTR [rbp-0x30c],0xd
  5c6b62:	75 20                	jne    5c6b84 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x952b6>
  5c6b64:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6b6b:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c6b71:	83 f8 05             	cmp    eax,0x5
  5c6b74:	0f 85 6e 5d 00 00    	jne    5cc8e8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9b01a>
  5c6b7a:	c7 85 f4 fc ff ff 0a 	mov    DWORD PTR [rbp-0x30c],0xa
  5c6b81:	00 00 00 
  5c6b84:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c6b8b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c6b91:	be 68 00 00 00       	mov    esi,0x68
  5c6b96:	48 89 c7             	mov    rdi,rax
  5c6b99:	e8 9c dc f0 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5c6b9e:	89 c3                	mov    ebx,eax
  5c6ba0:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c6ba7:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c6bad:	be 01 01 00 00       	mov    esi,0x101
  5c6bb2:	48 89 c7             	mov    rdi,rax
  5c6bb5:	e8 80 dc f0 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5c6bba:	83 c0 64             	add    eax,0x64
  5c6bbd:	89 d9                	mov    ecx,ebx

--- candidate ---
  5c8c9a:	29 c1                	sub    ecx,eax
  5c8c9c:	89 c8                	mov    eax,ecx
  5c8c9e:	01 85 f8 fc ff ff    	add    DWORD PTR [rbp-0x308],eax
  5c8ca4:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8cab:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c8cb1:	83 f8 05             	cmp    eax,0x5
  5c8cb4:	75 77                	jne    5c8d2d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9745f>
  5c8cb6:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8cbd:	48 05 20 0a 00 00    	add    rax,0xa20
  5c8cc3:	48 89 c7             	mov    rdi,rax
  5c8cc6:	e8 b3 ab f2 ff       	call   4f387e <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x4d8>
  5c8ccb:	48 89 85 70 fc ff ff 	mov    QWORD PTR [rbp-0x390],rax
  5c8cd2:	8b 95 b0 fd ff ff    	mov    edx,DWORD PTR [rbp-0x250]
  5c8cd8:	48 8d 85 20 fa ff ff 	lea    rax,[rbp-0x5e0]
  5c8cdf:	48 63 d2             	movsxd rdx,edx
  5c8ce2:	48 c1 e2 02          	shl    rdx,0x2
  5c8ce6:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  5c8cea:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8cf1:	48 05 20 0a 00 00    	add    rax,0xa20
  5c8cf7:	48 89 d6             	mov    rsi,rdx
  5c8cfa:	48 89 c7             	mov    rdi,rax
  5c8cfd:	e8 56 ab f2 ff       	call   4f3858 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x4b2>

--- candidate ---
  5c9222:	29 c1                	sub    ecx,eax
  5c9224:	89 c8                	mov    eax,ecx
  5c9226:	01 85 c0 fd ff ff    	add    DWORD PTR [rbp-0x240],eax
  5c922c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9233:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9239:	83 f8 05             	cmp    eax,0x5
  5c923c:	0f 85 e6 00 00 00    	jne    5c9328 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x97a5a>
  5c9242:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9249:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c924f:	83 f8 05             	cmp    eax,0x5
  5c9252:	0f 85 d0 00 00 00    	jne    5c9328 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x97a5a>
  5c9258:	8b 85 b4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x24c]
  5c925e:	6b c8 55             	imul   ecx,eax,0x55
  5c9261:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9266:	89 c8                	mov    eax,ecx
  5c9268:	f7 ea                	imul   edx
  5c926a:	c1 fa 05             	sar    edx,0x5
  5c926d:	89 c8                	mov    eax,ecx
  5c926f:	c1 f8 1f             	sar    eax,0x1f
  5c9272:	89 d1                	mov    ecx,edx
  5c9274:	29 c1                	sub    ecx,eax
  5c9276:	89 c8                	mov    eax,ecx

--- candidate ---
  5c9233:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9239:	83 f8 05             	cmp    eax,0x5
  5c923c:	0f 85 e6 00 00 00    	jne    5c9328 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x97a5a>
  5c9242:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9249:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c924f:	83 f8 05             	cmp    eax,0x5
  5c9252:	0f 85 d0 00 00 00    	jne    5c9328 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x97a5a>
  5c9258:	8b 85 b4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x24c]
  5c925e:	6b c8 55             	imul   ecx,eax,0x55
  5c9261:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9266:	89 c8                	mov    eax,ecx
  5c9268:	f7 ea                	imul   edx
  5c926a:	c1 fa 05             	sar    edx,0x5
  5c926d:	89 c8                	mov    eax,ecx
  5c926f:	c1 f8 1f             	sar    eax,0x1f
  5c9272:	89 d1                	mov    ecx,edx
  5c9274:	29 c1                	sub    ecx,eax
  5c9276:	89 c8                	mov    eax,ecx
  5c9278:	3b 85 bc fd ff ff    	cmp    eax,DWORD PTR [rbp-0x244]
  5c927e:	7d 26                	jge    5c92a6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x979d8>
  5c9280:	8b 85 b4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x24c]
  5c9286:	6b c8 55             	imul   ecx,eax,0x55

--- candidate ---
  5c975a:	7f 0b                	jg     5c9767 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x97e99>
  5c975c:	48 c7 85 98 fd ff ff 	mov    QWORD PTR [rbp-0x268],0x1
  5c9763:	01 00 00 00 
  5c9767:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c976e:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9774:	83 f8 05             	cmp    eax,0x5
  5c9777:	0f 85 30 08 00 00    	jne    5c9fad <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x986df>
  5c977d:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9784:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c978a:	83 f8 05             	cmp    eax,0x5
  5c978d:	0f 85 1a 08 00 00    	jne    5c9fad <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x986df>
  5c9793:	8b 95 e0 fd ff ff    	mov    edx,DWORD PTR [rbp-0x220]
  5c9799:	89 d0                	mov    eax,edx
  5c979b:	c1 e0 04             	shl    eax,0x4
  5c979e:	89 c1                	mov    ecx,eax
  5c97a0:	29 d1                	sub    ecx,edx
  5c97a2:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c97a7:	89 c8                	mov    eax,ecx
  5c97a9:	f7 ea                	imul   edx
  5c97ab:	c1 fa 05             	sar    edx,0x5
  5c97ae:	89 c8                	mov    eax,ecx
  5c97b0:	c1 f8 1f             	sar    eax,0x1f

--- candidate ---
  5c976e:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9774:	83 f8 05             	cmp    eax,0x5
  5c9777:	0f 85 30 08 00 00    	jne    5c9fad <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x986df>
  5c977d:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9784:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c978a:	83 f8 05             	cmp    eax,0x5
  5c978d:	0f 85 1a 08 00 00    	jne    5c9fad <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x986df>
  5c9793:	8b 95 e0 fd ff ff    	mov    edx,DWORD PTR [rbp-0x220]
  5c9799:	89 d0                	mov    eax,edx
  5c979b:	c1 e0 04             	shl    eax,0x4
  5c979e:	89 c1                	mov    ecx,eax
  5c97a0:	29 d1                	sub    ecx,edx
  5c97a2:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c97a7:	89 c8                	mov    eax,ecx
  5c97a9:	f7 ea                	imul   edx
  5c97ab:	c1 fa 05             	sar    edx,0x5
  5c97ae:	89 c8                	mov    eax,ecx
  5c97b0:	c1 f8 1f             	sar    eax,0x1f
  5c97b3:	89 d1                	mov    ecx,edx
  5c97b5:	29 c1                	sub    ecx,eax
  5c97b7:	89 c8                	mov    eax,ecx
  5c97b9:	48 98                	cdqe

--- candidate ---
  5c9b1a:	eb 0a                	jmp    5c9b26 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x98258>
  5c9b1c:	c7 85 f4 fd ff ff 00 	mov    DWORD PTR [rbp-0x20c],0x0
  5c9b23:	00 00 00 
  5c9b26:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9b2d:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9b33:	83 f8 05             	cmp    eax,0x5
  5c9b36:	75 7b                	jne    5c9bb3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x982e5>
  5c9b38:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9b3f:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9b45:	83 f8 05             	cmp    eax,0x5
  5c9b48:	75 69                	jne    5c9bb3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x982e5>
  5c9b4a:	8b 85 8c fd ff ff    	mov    eax,DWORD PTR [rbp-0x274]
  5c9b50:	6b c8 55             	imul   ecx,eax,0x55
  5c9b53:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9b58:	89 c8                	mov    eax,ecx
  5c9b5a:	f7 ea                	imul   edx
  5c9b5c:	c1 fa 05             	sar    edx,0x5
  5c9b5f:	89 c8                	mov    eax,ecx
  5c9b61:	c1 f8 1f             	sar    eax,0x1f
  5c9b64:	89 d1                	mov    ecx,edx
  5c9b66:	29 c1                	sub    ecx,eax
  5c9b68:	89 c8                	mov    eax,ecx

--- candidate ---
  5c9b2d:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9b33:	83 f8 05             	cmp    eax,0x5
  5c9b36:	75 7b                	jne    5c9bb3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x982e5>
  5c9b38:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9b3f:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9b45:	83 f8 05             	cmp    eax,0x5
  5c9b48:	75 69                	jne    5c9bb3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x982e5>
  5c9b4a:	8b 85 8c fd ff ff    	mov    eax,DWORD PTR [rbp-0x274]
  5c9b50:	6b c8 55             	imul   ecx,eax,0x55
  5c9b53:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9b58:	89 c8                	mov    eax,ecx
  5c9b5a:	f7 ea                	imul   edx
  5c9b5c:	c1 fa 05             	sar    edx,0x5
  5c9b5f:	89 c8                	mov    eax,ecx
  5c9b61:	c1 f8 1f             	sar    eax,0x1f
  5c9b64:	89 d1                	mov    ecx,edx
  5c9b66:	29 c1                	sub    ecx,eax
  5c9b68:	89 c8                	mov    eax,ecx
  5c9b6a:	3b 85 f4 fd ff ff    	cmp    eax,DWORD PTR [rbp-0x20c]
  5c9b70:	7d 26                	jge    5c9b98 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x982ca>
  5c9b72:	8b 85 8c fd ff ff    	mov    eax,DWORD PTR [rbp-0x274]
  5c9b78:	6b c8 55             	imul   ecx,eax,0x55

--- candidate ---
  5c9f1c:	7f 0b                	jg     5c9f29 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9865b>
  5c9f1e:	48 c7 85 98 fd ff ff 	mov    QWORD PTR [rbp-0x268],0x1
  5c9f25:	01 00 00 00 
  5c9f29:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9f30:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9f36:	83 f8 05             	cmp    eax,0x5
  5c9f39:	75 72                	jne    5c9fad <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x986df>
  5c9f3b:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9f42:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9f48:	83 f8 05             	cmp    eax,0x5
  5c9f4b:	75 60                	jne    5c9fad <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x986df>
  5c9f4d:	8b 95 14 fe ff ff    	mov    edx,DWORD PTR [rbp-0x1ec]
  5c9f53:	89 d0                	mov    eax,edx
  5c9f55:	c1 e0 04             	shl    eax,0x4
  5c9f58:	89 c1                	mov    ecx,eax
  5c9f5a:	29 d1                	sub    ecx,edx
  5c9f5c:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9f61:	89 c8                	mov    eax,ecx
  5c9f63:	f7 ea                	imul   edx
  5c9f65:	c1 fa 05             	sar    edx,0x5
  5c9f68:	89 c8                	mov    eax,ecx
  5c9f6a:	c1 f8 1f             	sar    eax,0x1f

--- candidate ---
  5c9f30:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9f36:	83 f8 05             	cmp    eax,0x5
  5c9f39:	75 72                	jne    5c9fad <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x986df>
  5c9f3b:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9f42:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9f48:	83 f8 05             	cmp    eax,0x5
  5c9f4b:	75 60                	jne    5c9fad <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x986df>
  5c9f4d:	8b 95 14 fe ff ff    	mov    edx,DWORD PTR [rbp-0x1ec]
  5c9f53:	89 d0                	mov    eax,edx
  5c9f55:	c1 e0 04             	shl    eax,0x4
  5c9f58:	89 c1                	mov    ecx,eax
  5c9f5a:	29 d1                	sub    ecx,edx
  5c9f5c:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9f61:	89 c8                	mov    eax,ecx
  5c9f63:	f7 ea                	imul   edx
  5c9f65:	c1 fa 05             	sar    edx,0x5
  5c9f68:	89 c8                	mov    eax,ecx
  5c9f6a:	c1 f8 1f             	sar    eax,0x1f
  5c9f6d:	89 d1                	mov    ecx,edx
  5c9f6f:	29 c1                	sub    ecx,eax
  5c9f71:	89 c8                	mov    eax,ecx
  5c9f73:	48 98                	cdqe

--- candidate ---
  5ca4e4:	03 85 24 fe ff ff    	add    eax,DWORD PTR [rbp-0x1dc]
  5ca4ea:	03 85 28 fe ff ff    	add    eax,DWORD PTR [rbp-0x1d8]
  5ca4f0:	89 85 2c fe ff ff    	mov    DWORD PTR [rbp-0x1d4],eax
  5ca4f6:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca4fd:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ca503:	83 f8 05             	cmp    eax,0x5
  5ca506:	0f 85 83 00 00 00    	jne    5ca58f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x98cc1>
  5ca50c:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca513:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ca519:	83 f8 05             	cmp    eax,0x5
  5ca51c:	75 71                	jne    5ca58f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x98cc1>
  5ca51e:	8b 85 2c fe ff ff    	mov    eax,DWORD PTR [rbp-0x1d4]
  5ca524:	69 c0 2c 01 00 00    	imul   eax,eax,0x12c
  5ca52a:	8b 95 2c fe ff ff    	mov    edx,DWORD PTR [rbp-0x1d4]
  5ca530:	83 c2 64             	add    edx,0x64
  5ca533:	89 95 b0 f8 ff ff    	mov    DWORD PTR [rbp-0x750],edx
  5ca539:	89 c2                	mov    edx,eax
  5ca53b:	c1 fa 1f             	sar    edx,0x1f
  5ca53e:	f7 bd b0 f8 ff ff    	idiv   DWORD PTR [rbp-0x750]
  5ca544:	89 85 2c fe ff ff    	mov    DWORD PTR [rbp-0x1d4],eax
  5ca54a:	8b 85 2c fe ff ff    	mov    eax,DWORD PTR [rbp-0x1d4]
  5ca550:	05 e8 03 00 00       	add    eax,0x3e8

--- candidate ---
  5ca4fd:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ca503:	83 f8 05             	cmp    eax,0x5
  5ca506:	0f 85 83 00 00 00    	jne    5ca58f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x98cc1>
  5ca50c:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca513:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ca519:	83 f8 05             	cmp    eax,0x5
  5ca51c:	75 71                	jne    5ca58f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x98cc1>
  5ca51e:	8b 85 2c fe ff ff    	mov    eax,DWORD PTR [rbp-0x1d4]
  5ca524:	69 c0 2c 01 00 00    	imul   eax,eax,0x12c
  5ca52a:	8b 95 2c fe ff ff    	mov    edx,DWORD PTR [rbp-0x1d4]
  5ca530:	83 c2 64             	add    edx,0x64
  5ca533:	89 95 b0 f8 ff ff    	mov    DWORD PTR [rbp-0x750],edx
  5ca539:	89 c2                	mov    edx,eax
  5ca53b:	c1 fa 1f             	sar    edx,0x1f
  5ca53e:	f7 bd b0 f8 ff ff    	idiv   DWORD PTR [rbp-0x750]
  5ca544:	89 85 2c fe ff ff    	mov    DWORD PTR [rbp-0x1d4],eax
  5ca54a:	8b 85 2c fe ff ff    	mov    eax,DWORD PTR [rbp-0x1d4]
  5ca550:	05 e8 03 00 00       	add    eax,0x3e8
  5ca555:	48 98                	cdqe
  5ca557:	48 89 c1             	mov    rcx,rax
  5ca55a:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5ca561:	ff 

--- candidate ---
  5e0a9f:	b8 00 00 00 00       	mov    eax,0x0
  5e0aa4:	e9 86 0c 00 00       	jmp    5e172f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xafe61>
  5e0aa9:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e0ab0:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e0ab7:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5e0abd:	83 f8 05             	cmp    eax,0x5
  5e0ac0:	0f 85 d3 04 00 00    	jne    5e0f99 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xaf6cb>
  5e0ac6:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e0aca:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5e0ad0:	83 f8 0d             	cmp    eax,0xd
  5e0ad3:	74 13                	je     5e0ae8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xaf21a>
  5e0ad5:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e0ad9:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5e0adf:	83 f8 07             	cmp    eax,0x7
  5e0ae2:	0f 85 e5 01 00 00    	jne    5e0ccd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xaf3ff>
  5e0ae8:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e0aec:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5e0af2:	48 8b 05 cf d9 8a 01 	mov    rax,QWORD PTR [rip+0x18ad9cf]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5e0af9:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5e0b00:	89 d6                	mov    esi,edx
  5e0b02:	48 89 c7             	mov    rdi,rax
  5e0b05:	e8 24 a9 ed ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>

--- candidate ---
  607383:	48 83 ec 68          	sub    rsp,0x68
  607387:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  60738b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60738f:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  607396:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  60739c:	83 f8 05             	cmp    eax,0x5
  60739f:	0f 84 c9 00 00 00    	je     60746e <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x7eda>
  6073a5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6073a9:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  6073b0:	8b 80 08 18 00 00    	mov    eax,DWORD PTR [rax+0x1808]
  6073b6:	3d 10 27 00 00       	cmp    eax,0x2710
  6073bb:	7e 49                	jle    607406 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x7e72>
  6073bd:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6073c1:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  6073c8:	8b 88 08 18 00 00    	mov    ecx,DWORD PTR [rax+0x1808]
  6073ce:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  6073d3:	89 c8                	mov    eax,ecx
  6073d5:	f7 ea                	imul   edx
  6073d7:	c1 fa 05             	sar    edx,0x5
  6073da:	89 c8                	mov    eax,ecx
  6073dc:	c1 f8 1f             	sar    eax,0x1f
  6073df:	29 c2                	sub    edx,eax

--- candidate ---
  6087ba:	48 c7 45 b0 00 00 00 	mov    QWORD PTR [rbp-0x50],0x0
  6087c1:	00 
  6087c2:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  6087c9:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  6087d0:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  6087d6:	83 f8 05             	cmp    eax,0x5
  6087d9:	0f 84 8d 01 00 00    	je     60896c <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x93d8>
  6087df:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  6087e6:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  6087ed:	8b 80 14 18 00 00    	mov    eax,DWORD PTR [rax+0x1814]
  6087f3:	89 45 90             	mov    DWORD PTR [rbp-0x70],eax
  6087f6:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  6087fd:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  608804:	8b 80 10 18 00 00    	mov    eax,DWORD PTR [rax+0x1810]
  60880a:	89 45 94             	mov    DWORD PTR [rbp-0x6c],eax
  60880d:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  608814:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60881b:	8b 80 0c 18 00 00    	mov    eax,DWORD PTR [rax+0x180c]
  608821:	89 45 98             	mov    DWORD PTR [rbp-0x68],eax
  608824:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  60882b:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  608832:	8b 80 24 18 00 00    	mov    eax,DWORD PTR [rax+0x1824]

--- candidate ---
  6096b4:	89 82 7c 02 00 00    	mov    DWORD PTR [rdx+0x27c],eax
  6096ba:	e9 33 04 00 00       	jmp    609af2 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xa55e>
  6096bf:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6096c3:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  6096ca:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  6096d0:	83 f8 05             	cmp    eax,0x5
  6096d3:	74 35                	je     60970a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xa176>
  6096d5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6096d9:	8b 80 b8 00 00 00    	mov    eax,DWORD PTR [rax+0xb8]
  6096df:	6b c0 64             	imul   eax,eax,0x64
  6096e2:	8d 88 10 27 00 00    	lea    ecx,[rax+0x2710]
  6096e8:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  6096ed:	89 c8                	mov    eax,ecx
  6096ef:	f7 ea                	imul   edx
  6096f1:	c1 fa 05             	sar    edx,0x5
  6096f4:	89 c8                	mov    eax,ecx
  6096f6:	c1 f8 1f             	sar    eax,0x1f
  6096f9:	29 c2                	sub    edx,eax
  6096fb:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6096ff:	89 90 b4 00 00 00    	mov    DWORD PTR [rax+0xb4],edx
  609705:	e9 e8 03 00 00       	jmp    609af2 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xa55e>
  60970a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]

--- candidate ---
  609bc0:	c7 45 b0 00 00 00 00 	mov    DWORD PTR [rbp-0x50],0x0
  609bc7:	c7 45 b4 00 00 00 00 	mov    DWORD PTR [rbp-0x4c],0x0
  609bce:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609bd5:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  609bdc:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  609be2:	83 f8 05             	cmp    eax,0x5
  609be5:	0f 84 53 02 00 00    	je     609e3e <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xa8aa>
  609beb:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609bf2:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  609bf9:	0f b7 80 20 18 00 00 	movzx  eax,WORD PTR [rax+0x1820]
  609c00:	0f bf d0             	movsx  edx,ax
  609c03:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609c0a:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  609c0d:	01 c2                	add    edx,eax
  609c0f:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609c16:	89 50 6c             	mov    DWORD PTR [rax+0x6c],edx
  609c19:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609c20:	8b 50 6c             	mov    edx,DWORD PTR [rax+0x6c]
  609c23:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609c2a:	8b 80 ec 01 00 00    	mov    eax,DWORD PTR [rax+0x1ec]
  609c30:	83 c0 64             	add    eax,0x64
  609c33:	89 d1                	mov    ecx,edx

--- candidate ---
  60a8f8:	79 07                	jns    60a901 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb36d>
  60a8fa:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  60a901:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60a905:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60a90c:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  60a912:	83 f8 05             	cmp    eax,0x5
  60a915:	0f 85 a4 00 00 00    	jne    60a9bf <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb42b>
  60a91b:	48 8b 05 a6 3b 88 01 	mov    rax,QWORD PTR [rip+0x1883ba6]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  60a922:	8b 90 f4 39 06 00    	mov    edx,DWORD PTR [rax+0x639f4]
  60a928:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  60a92b:	83 c0 64             	add    eax,0x64
  60a92e:	03 45 d0             	add    eax,DWORD PTR [rbp-0x30]
  60a931:	2b 45 cc             	sub    eax,DWORD PTR [rbp-0x34]
  60a934:	89 d1                	mov    ecx,edx
  60a936:	0f af c8             	imul   ecx,eax
  60a939:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60a93e:	89 c8                	mov    eax,ecx
  60a940:	f7 ea                	imul   edx
  60a942:	c1 fa 05             	sar    edx,0x5
  60a945:	89 c8                	mov    eax,ecx
  60a947:	c1 f8 1f             	sar    eax,0x1f
  60a94a:	89 d1                	mov    ecx,edx

--- candidate ---
  69e800:	83 e0 40             	and    eax,0x40
  69e803:	85 c0                	test   eax,eax
  69e805:	74 0f                	je     69e816 <_ZN10KMissleSetD1Ev@@Base+0x9524>
  69e807:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69e80b:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  69e811:	83 f8 05             	cmp    eax,0x5
  69e814:	74 66                	je     69e87c <_ZN10KMissleSetD1Ev@@Base+0x958a>
  69e816:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e819:	25 80 00 00 00       	and    eax,0x80
  69e81e:	85 c0                	test   eax,eax
  69e820:	74 2b                	je     69e84d <_ZN10KMissleSetD1Ev@@Base+0x955b>
  69e822:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69e826:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  69e82c:	83 f8 05             	cmp    eax,0x5
  69e82f:	74 1c                	je     69e84d <_ZN10KMissleSetD1Ev@@Base+0x955b>
  69e831:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69e835:	48 05 c0 01 00 00    	add    rax,0x1c0
  69e83b:	be 9b 00 00 00       	mov    esi,0x9b
  69e840:	48 89 c7             	mov    rdi,rax
  69e843:	e8 f2 5f e3 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  69e848:	83 f8 06             	cmp    eax,0x6
  69e84b:	75 2f                	jne    69e87c <_ZN10KMissleSetD1Ev@@Base+0x958a>

--- candidate ---
  69e819:	25 80 00 00 00       	and    eax,0x80
  69e81e:	85 c0                	test   eax,eax
  69e820:	74 2b                	je     69e84d <_ZN10KMissleSetD1Ev@@Base+0x955b>
  69e822:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69e826:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  69e82c:	83 f8 05             	cmp    eax,0x5
  69e82f:	74 1c                	je     69e84d <_ZN10KMissleSetD1Ev@@Base+0x955b>
  69e831:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69e835:	48 05 c0 01 00 00    	add    rax,0x1c0
  69e83b:	be 9b 00 00 00       	mov    esi,0x9b
  69e840:	48 89 c7             	mov    rdi,rax
  69e843:	e8 f2 5f e3 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  69e848:	83 f8 06             	cmp    eax,0x6
  69e84b:	75 2f                	jne    69e87c <_ZN10KMissleSetD1Ev@@Base+0x958a>
  69e84d:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e850:	25 00 01 00 00       	and    eax,0x100
  69e855:	85 c0                	test   eax,eax
  69e857:	74 1c                	je     69e875 <_ZN10KMissleSetD1Ev@@Base+0x9583>
  69e859:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69e85d:	48 05 c0 01 00 00    	add    rax,0x1c0
  69e863:	be 9b 00 00 00       	mov    esi,0x9b
  69e868:	48 89 c7             	mov    rdi,rax

--- candidate ---
  69e92f:	25 00 10 00 00       	and    eax,0x1000
  69e934:	85 c0                	test   eax,eax
  69e936:	74 13                	je     69e94b <_ZN10KMissleSetD1Ev@@Base+0x9659>
  69e938:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69e93c:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  69e942:	83 f8 05             	cmp    eax,0x5
  69e945:	0f 84 c8 00 00 00    	je     69ea13 <_ZN10KMissleSetD1Ev@@Base+0x9721>
  69e94b:	b8 00 00 00 00       	mov    eax,0x0
  69e950:	e9 c4 00 00 00       	jmp    69ea19 <_ZN10KMissleSetD1Ev@@Base+0x9727>
  69e955:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e958:	25 00 40 00 00       	and    eax,0x4000
  69e95d:	85 c0                	test   eax,eax
  69e95f:	75 1c                	jne    69e97d <_ZN10KMissleSetD1Ev@@Base+0x968b>
  69e961:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e964:	25 00 80 00 00       	and    eax,0x8000
  69e969:	85 c0                	test   eax,eax
  69e96b:	75 10                	jne    69e97d <_ZN10KMissleSetD1Ev@@Base+0x968b>
  69e96d:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69e970:	25 00 00 01 00       	and    eax,0x10000
  69e975:	85 c0                	test   eax,eax
  69e977:	0f 84 97 00 00 00    	je     69ea14 <_ZN10KMissleSetD1Ev@@Base+0x9722>
  69e97d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]

--- candidate ---
  713e57:	89 45 d1             	mov    DWORD PTR [rbp-0x2f],eax
  713e5a:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  713e5d:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  713e60:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  713e64:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  713e6a:	83 f8 05             	cmp    eax,0x5
  713e6d:	75 07                	jne    713e76 <_ZN17KSpecialAttribute12AddLifePointEiP4KNpci@@Base+0x14a>
  713e6f:	b8 00 00 00 00       	mov    eax,0x0
  713e74:	eb 05                	jmp    713e7b <_ZN17KSpecialAttribute12AddLifePointEiP4KNpci@@Base+0x14f>
  713e76:	b8 02 00 00 00       	mov    eax,0x2
  713e7b:	88 45 d9             	mov    BYTE PTR [rbp-0x27],al
  713e7e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  713e82:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  713e86:	41 b8 64 00 00 00    	mov    r8d,0x64
  713e8c:	b9 0a 00 00 00       	mov    ecx,0xa
  713e91:	48 89 c6             	mov    rsi,rax
  713e94:	48 8b 05 4d 8b 77 01 	mov    rax,QWORD PTR [rip+0x1778b4d]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  713e9b:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  713ea2:	e8 a3 45 f3 ff       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  713ea7:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  713eab:	8b 80 4c 18 00 00    	mov    eax,DWORD PTR [rax+0x184c]
  713eb1:	85 c0                	test   eax,eax

--- candidate ---
  71f9a0:	89 45 d1             	mov    DWORD PTR [rbp-0x2f],eax
  71f9a3:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  71f9a6:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  71f9a9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  71f9ad:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  71f9b3:	83 f8 05             	cmp    eax,0x5
  71f9b6:	75 07                	jne    71f9bf <_ZN17KSpecialAttribute17DamageLifePercentEiP4KNpci@@Base+0x185>
  71f9b8:	b8 00 00 00 00       	mov    eax,0x0
  71f9bd:	eb 05                	jmp    71f9c4 <_ZN17KSpecialAttribute17DamageLifePercentEiP4KNpci@@Base+0x18a>
  71f9bf:	b8 02 00 00 00       	mov    eax,0x2
  71f9c4:	88 45 d9             	mov    BYTE PTR [rbp-0x27],al
  71f9c7:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  71f9cb:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  71f9cf:	41 b8 64 00 00 00    	mov    r8d,0x64
  71f9d5:	b9 0a 00 00 00       	mov    ecx,0xa
  71f9da:	48 89 c6             	mov    rsi,rax
  71f9dd:	48 8b 05 04 d0 76 01 	mov    rax,QWORD PTR [rip+0x176d004]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  71f9e4:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  71f9eb:	e8 5a 8a f2 ff       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  71f9f0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  71f9f4:	8b 80 4c 18 00 00    	mov    eax,DWORD PTR [rax+0x184c]
  71f9fa:	85 c0                	test   eax,eax

--- candidate ---
  7243be:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  7243c1:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  7243c5:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  7243c8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7243cc:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  7243d2:	83 f8 05             	cmp    eax,0x5
  7243d5:	74 30                	je     724407 <_ZN17KSpecialAttribute6DeludeEiP4KNpci@@Base+0x55>
  7243d7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7243db:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  7243e1:	85 c0                	test   eax,eax
  7243e3:	74 22                	je     724407 <_ZN17KSpecialAttribute6DeludeEiP4KNpci@@Base+0x55>
  7243e5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7243e9:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  7243ef:	83 f8 01             	cmp    eax,0x1
  7243f2:	74 13                	je     724407 <_ZN17KSpecialAttribute6DeludeEiP4KNpci@@Base+0x55>
  7243f4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7243f8:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  7243fe:	83 f8 02             	cmp    eax,0x2
  724401:	0f 85 b6 01 00 00    	jne    7245bd <_ZN17KSpecialAttribute6DeludeEiP4KNpci@@Base+0x20b>
  724407:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72440b:	48 89 c7             	mov    rdi,rax
  72440e:	e8 81 b7 ed ff       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>

--- candidate ---
  72985a:	89 45 d1             	mov    DWORD PTR [rbp-0x2f],eax
  72985d:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  729860:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  729863:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  729867:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  72986d:	83 f8 05             	cmp    eax,0x5
  729870:	75 07                	jne    729879 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0xc5>
  729872:	b8 00 00 00 00       	mov    eax,0x0
  729877:	eb 05                	jmp    72987e <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0xca>
  729879:	b8 02 00 00 00       	mov    eax,0x2
  72987e:	88 45 d9             	mov    BYTE PTR [rbp-0x27],al
  729881:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  729885:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  729889:	41 b8 64 00 00 00    	mov    r8d,0x64
  72988f:	b9 0a 00 00 00       	mov    ecx,0xa
  729894:	48 89 c6             	mov    rsi,rax
  729897:	48 8b 05 4a 31 76 01 	mov    rax,QWORD PTR [rip+0x176314a]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  72989e:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  7298a5:	e8 a0 eb f1 ff       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  7298aa:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7298ae:	8b 80 4c 18 00 00    	mov    eax,DWORD PTR [rax+0x184c]
  7298b4:	85 c0                	test   eax,eax

--- candidate ---
  729df7:	eb 0a                	jmp    729e03 <_ZN17KSpecialAttribute10DamageLifeEiP4KNpci@@Base+0x47b>
  729df9:	c7 85 44 ff ff ff 00 	mov    DWORD PTR [rbp-0xbc],0x0
  729e00:	00 00 00 
  729e03:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  729e0a:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  729e10:	83 f8 05             	cmp    eax,0x5
  729e13:	0f 85 85 00 00 00    	jne    729e9e <_ZN17KSpecialAttribute10DamageLifeEiP4KNpci@@Base+0x516>
  729e19:	48 83 bd 28 ff ff ff 	cmp    QWORD PTR [rbp-0xd8],0x0
  729e20:	00 
  729e21:	74 7b                	je     729e9e <_ZN17KSpecialAttribute10DamageLifeEiP4KNpci@@Base+0x516>
  729e23:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  729e2a:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  729e30:	83 f8 05             	cmp    eax,0x5
  729e33:	75 69                	jne    729e9e <_ZN17KSpecialAttribute10DamageLifeEiP4KNpci@@Base+0x516>
  729e35:	8b 85 a4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x15c]
  729e3b:	6b c8 55             	imul   ecx,eax,0x55
  729e3e:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  729e43:	89 c8                	mov    eax,ecx
  729e45:	f7 ea                	imul   edx
  729e47:	c1 fa 05             	sar    edx,0x5
  729e4a:	89 c8                	mov    eax,ecx
  729e4c:	c1 f8 1f             	sar    eax,0x1f

--- candidate ---
  729e19:	48 83 bd 28 ff ff ff 	cmp    QWORD PTR [rbp-0xd8],0x0
  729e20:	00 
  729e21:	74 7b                	je     729e9e <_ZN17KSpecialAttribute10DamageLifeEiP4KNpci@@Base+0x516>
  729e23:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  729e2a:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  729e30:	83 f8 05             	cmp    eax,0x5
  729e33:	75 69                	jne    729e9e <_ZN17KSpecialAttribute10DamageLifeEiP4KNpci@@Base+0x516>
  729e35:	8b 85 a4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x15c]
  729e3b:	6b c8 55             	imul   ecx,eax,0x55
  729e3e:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  729e43:	89 c8                	mov    eax,ecx
  729e45:	f7 ea                	imul   edx
  729e47:	c1 fa 05             	sar    edx,0x5
  729e4a:	89 c8                	mov    eax,ecx
  729e4c:	c1 f8 1f             	sar    eax,0x1f
  729e4f:	89 d1                	mov    ecx,edx
  729e51:	29 c1                	sub    ecx,eax
  729e53:	89 c8                	mov    eax,ecx
  729e55:	3b 85 44 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xbc]
  729e5b:	7d 26                	jge    729e83 <_ZN17KSpecialAttribute10DamageLifeEiP4KNpci@@Base+0x4fb>
  729e5d:	8b 85 a4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x15c]
  729e63:	6b c8 55             	imul   ecx,eax,0x55

--- candidate ---
  860d65:	0f 95 c0             	setne  al
  860d68:	84 c0                	test   al,al
  860d6a:	0f 85 dd 03 00 00    	jne    86114d <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x27f13>
  860d70:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  860d74:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  860d7a:	83 f8 05             	cmp    eax,0x5
  860d7d:	0f 84 cd 03 00 00    	je     861150 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x27f16>
  860d83:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  860d87:	ba 01 00 00 00       	mov    edx,0x1
  860d8c:	be 00 00 01 00       	mov    esi,0x10000
  860d91:	48 89 c7             	mov    rdi,rax
  860d94:	e8 ff 85 d4 ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  860d99:	83 7d a0 08          	cmp    DWORD PTR [rbp-0x60],0x8
  860d9d:	0f 87 88 03 00 00    	ja     86112b <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x27ef1>
  860da3:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  860da6:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  860dad:	00 
  860dae:	48 8d 05 cb 9c bb 00 	lea    rax,[rip+0xbb9ccb]        # 141aa80 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x2f600>
  860db5:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  860db8:	48 63 d0             	movsxd rdx,eax
  860dbb:	48 8d 05 be 9c bb 00 	lea    rax,[rip+0xbb9cbe]        # 141aa80 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x2f600>
  860dc2:	48 8d 04 02          	lea    rax,[rdx+rax*1]

--- candidate ---
  bcd725:	e9 18 01 00 00       	jmp    bcd842 <_ZN19KPlayerRegularClearD1Ev@@Base+0x150ca>
  bcd72a:	83 7d a4 04          	cmp    DWORD PTR [rbp-0x5c],0x4
  bcd72e:	75 19                	jne    bcd749 <_ZN19KPlayerRegularClearD1Ev@@Base+0x14fd1>
  bcd730:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  bcd734:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  bcd73a:	83 f8 05             	cmp    eax,0x5
  bcd73d:	74 0a                	je     bcd749 <_ZN19KPlayerRegularClearD1Ev@@Base+0x14fd1>
  bcd73f:	b8 00 00 00 00       	mov    eax,0x0
  bcd744:	e9 f9 00 00 00       	jmp    bcd842 <_ZN19KPlayerRegularClearD1Ev@@Base+0x150ca>
  bcd749:	83 7d a4 03          	cmp    DWORD PTR [rbp-0x5c],0x3
  bcd74d:	75 19                	jne    bcd768 <_ZN19KPlayerRegularClearD1Ev@@Base+0x14ff0>
  bcd74f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  bcd753:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  bcd759:	83 f8 05             	cmp    eax,0x5
  bcd75c:	75 0a                	jne    bcd768 <_ZN19KPlayerRegularClearD1Ev@@Base+0x14ff0>
  bcd75e:	b8 00 00 00 00       	mov    eax,0x0
  bcd763:	e9 da 00 00 00       	jmp    bcd842 <_ZN19KPlayerRegularClearD1Ev@@Base+0x150ca>
  bcd768:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  bcd76c:	48 89 c7             	mov    rdi,rax
  bcd76f:	e8 68 c7 8e ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  bcd774:	89 c2                	mov    edx,eax
  bcd776:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]

--- candidate ---
  bcd744:	e9 f9 00 00 00       	jmp    bcd842 <_ZN19KPlayerRegularClearD1Ev@@Base+0x150ca>
  bcd749:	83 7d a4 03          	cmp    DWORD PTR [rbp-0x5c],0x3
  bcd74d:	75 19                	jne    bcd768 <_ZN19KPlayerRegularClearD1Ev@@Base+0x14ff0>
  bcd74f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  bcd753:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  bcd759:	83 f8 05             	cmp    eax,0x5
  bcd75c:	75 0a                	jne    bcd768 <_ZN19KPlayerRegularClearD1Ev@@Base+0x14ff0>
  bcd75e:	b8 00 00 00 00       	mov    eax,0x0
  bcd763:	e9 da 00 00 00       	jmp    bcd842 <_ZN19KPlayerRegularClearD1Ev@@Base+0x150ca>
  bcd768:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  bcd76c:	48 89 c7             	mov    rdi,rax
  bcd76f:	e8 68 c7 8e ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  bcd774:	89 c2                	mov    edx,eax
  bcd776:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  bcd77a:	89 10                	mov    DWORD PTR [rax],edx
  bcd77c:	b8 01 00 00 00       	mov    eax,0x1
  bcd781:	e9 bc 00 00 00       	jmp    bcd842 <_ZN19KPlayerRegularClearD1Ev@@Base+0x150ca>
  bcd786:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  bcd78d:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  bcd794:	c7 45 bc 00 00 00 00 	mov    DWORD PTR [rbp-0x44],0x0
  bcd79b:	c7 45 b8 00 00 00 00 	mov    DWORD PTR [rbp-0x48],0x0
  bcd7a2:	c7 45 b4 00 00 00 00 	mov    DWORD PTR [rbp-0x4c],0x0

--- candidate ---
  e38990:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  e38994:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  e38999:	0f 84 88 00 00 00    	je     e38a27 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2d1a3>
  e3899f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e389a3:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  e389a9:	83 f8 05             	cmp    eax,0x5
  e389ac:	74 79                	je     e38a27 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2d1a3>
  e389ae:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e389b2:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  e389b5:	89 90 5c 01 00 00    	mov    DWORD PTR [rax+0x15c],edx
  e389bb:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  e389be:	89 c6                	mov    esi,eax
  e389c0:	48 8b 05 01 5b 05 01 	mov    rax,QWORD PTR [rip+0x1055b01]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e389c7:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  e389ce:	e8 1b a5 6b ff       	call   4f2eee <_ZN19KPlayerRestrictions27_ProcessUseItemRestrictionsEi@@Base+0xe2>
  e389d3:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  e389d7:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  e389de:	ba 00 00 00 00       	mov    edx,0x0
  e389e3:	48 89 c6             	mov    rsi,rax
  e389e6:	48 89 cf             	mov    rdi,rcx
  e389e9:	e8 ce 27 75 ff       	call   58b1bc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x598ee>
  e389ee:	66 c7 45 d0 51 00    	mov    WORD PTR [rbp-0x30],0x51

--- candidate ---
  e44e71:	e8 66 50 67 ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  e44e76:	85 c0                	test   eax,eax
  e44e78:	74 0f                	je     e44e89 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x39605>
  e44e7a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e44e7e:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  e44e84:	83 f8 05             	cmp    eax,0x5
  e44e87:	75 07                	jne    e44e90 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3960c>
  e44e89:	b8 01 00 00 00       	mov    eax,0x1
  e44e8e:	eb 05                	jmp    e44e95 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x39611>
  e44e90:	b8 00 00 00 00       	mov    eax,0x0
  e44e95:	84 c0                	test   al,al
  e44e97:	74 1a                	je     e44eb3 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3962f>
  e44e99:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e44e9d:	66 0f 57 c0          	xorpd  xmm0,xmm0
  e44ea1:	48 89 c7             	mov    rdi,rax
  e44ea4:	e8 5b 0b 14 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e44ea9:	b8 01 00 00 00       	mov    eax,0x1
  e44eae:	e9 b0 04 00 00       	jmp    e45363 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x39adf>
  e44eb3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e44eb7:	ba 01 00 00 00       	mov    edx,0x1
  e44ebc:	be 00 00 01 00       	mov    esi,0x10000
  e44ec1:	48 89 c7             	mov    rdi,rax

--- candidate ---
  e458be:	e8 19 46 67 ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  e458c3:	85 c0                	test   eax,eax
  e458c5:	7e 0f                	jle    e458d6 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3a052>
  e458c7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e458cb:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  e458d1:	83 f8 05             	cmp    eax,0x5
  e458d4:	75 07                	jne    e458dd <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3a059>
  e458d6:	b8 01 00 00 00       	mov    eax,0x1
  e458db:	eb 05                	jmp    e458e2 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3a05e>
  e458dd:	b8 00 00 00 00       	mov    eax,0x0
  e458e2:	84 c0                	test   al,al
  e458e4:	74 1a                	je     e45900 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3a07c>
  e458e6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e458ea:	66 0f 57 c0          	xorpd  xmm0,xmm0
  e458ee:	48 89 c7             	mov    rdi,rax
  e458f1:	e8 0e 01 14 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e458f6:	b8 01 00 00 00       	mov    eax,0x1
  e458fb:	e9 15 01 00 00       	jmp    e45a15 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3a191>
  e45900:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e45904:	be 02 00 00 00       	mov    esi,0x2
  e45909:	48 89 c7             	mov    rdi,rax
  e4590c:	e8 89 fd 13 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
