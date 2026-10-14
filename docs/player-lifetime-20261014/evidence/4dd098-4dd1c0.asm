  4dd098:	55                   	push   rbp
  4dd099:	48 89 e5             	mov    rbp,rsp
  4dd09c:	53                   	push   rbx
  4dd09d:	48 83 ec 18          	sub    rsp,0x18
  4dd0a1:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4dd0a5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4dd0a9:	ba 40 00 00 00       	mov    edx,0x40
  4dd0ae:	48 89 c6             	mov    rsi,rax
  4dd0b1:	48 8b 05 10 14 9b 01 	mov    rax,QWORD PTR [rip+0x19b1410]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dd0b8:	48 8d 78 28          	lea    rdi,[rax+0x28]
  4dd0bc:	e8 5f 02 ff ff       	call   4cd320 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe2a6>
  4dd0c1:	85 c0                	test   eax,eax
  4dd0c3:	0f 95 c0             	setne  al
  4dd0c6:	84 c0                	test   al,al
  4dd0c8:	0f 84 e0 00 00 00    	je     4dd1ae <_ZN12KNpcTemplateD1Ev@@Base+0x4a04>
  4dd0ce:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4dd0d2:	ba 01 00 00 00       	mov    edx,0x1
  4dd0d7:	be 00 80 00 00       	mov    esi,0x8000
  4dd0dc:	48 89 c7             	mov    rdi,rax
  4dd0df:	e8 c4 fd ff ff       	call   4dcea8 <_ZN12KNpcTemplateD1Ev@@Base+0x46fe>
  4dd0e4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4dd0e8:	8b 90 0c 10 09 00    	mov    edx,DWORD PTR [rax+0x9100c]
  4dd0ee:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4dd0f2:	be 00 00 10 00       	mov    esi,0x100000
  4dd0f7:	48 89 c7             	mov    rdi,rax
  4dd0fa:	e8 a9 fd ff ff       	call   4dcea8 <_ZN12KNpcTemplateD1Ev@@Base+0x46fe>
  4dd0ff:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4dd103:	8b 98 0c 10 09 00    	mov    ebx,DWORD PTR [rax+0x9100c]
  4dd109:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4dd10d:	48 89 c7             	mov    rdi,rax
  4dd110:	e8 c7 cd fd ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  4dd115:	89 da                	mov    edx,ebx
  4dd117:	89 c6                	mov    esi,eax
  4dd119:	48 8b 05 c8 f8 9a 01 	mov    rax,QWORD PTR [rip+0x19af8c8]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4dd120:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  4dd127:	e8 72 b8 16 00       	call   64899e <_ZN11KResListSvrD1Ev@@Base+0x1e7ee>
  4dd12c:	48 8b 05 95 13 9b 01 	mov    rax,QWORD PTR [rip+0x19b1395]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dd133:	8b 80 08 ef 12 00    	mov    eax,DWORD PTR [rax+0x12ef08]
  4dd139:	01 c0                	add    eax,eax
  4dd13b:	89 c2                	mov    edx,eax
  4dd13d:	c1 e2 04             	shl    edx,0x4
  4dd140:	29 c2                	sub    edx,eax
  4dd142:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4dd146:	89 90 1c 73 08 00    	mov    DWORD PTR [rax+0x8731c],edx
  4dd14c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
