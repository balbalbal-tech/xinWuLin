Static verified ELF disassembly; nearest-symbol annotations removed.

  6cf0d2:	55                   	push   rbp
  6cf0d3:	48 89 e5             	mov    rbp,rsp
  6cf0d6:	48 83 ec 20          	sub    rsp,0x20
  6cf0da:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6cf0de:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  6cf0e1:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  6cf0e5:	7e 7e                	jle    6cf165
  6cf0e7:	48 8b 05 62 c1 7b 01 	mov    rax,QWORD PTR [rip+0x17bc162]        # 1e8b250
  6cf0ee:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6cf0f1:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  6cf0f4:	7e 72                	jle    6cf168
  6cf0f6:	48 8b 05 cb f3 7b 01 	mov    rax,QWORD PTR [rip+0x17bf3cb]        # 1e8e4c8
  6cf0fd:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6cf104:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6cf107:	89 d6                	mov    esi,edx
  6cf109:	48 89 c7             	mov    rdi,rax
  6cf10c:	e8 1d c3 de ff       	call   4bb42e
  6cf111:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  6cf115:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cf119:	8b 80 0c 01 00 00    	mov    eax,DWORD PTR [rax+0x10c]
  6cf11f:	85 c0                	test   eax,eax
  6cf121:	7e 24                	jle    6cf147
  6cf123:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cf127:	48 05 f0 00 00 00    	add    rax,0xf0
  6cf12d:	48 89 c7             	mov    rdi,rax
  6cf130:	e8 0f 32 e2 ff       	call   4f2344
  6cf135:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cf139:	48 05 f0 00 00 00    	add    rax,0xf0
  6cf13f:	48 89 c7             	mov    rdi,rax
  6cf142:	e8 65 94 00 00       	call   6d85ac
  6cf147:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cf14b:	48 89 c7             	mov    rdi,rax
  6cf14e:	e8 35 95 00 00       	call   6d8688
  6cf153:	84 c0                	test   al,al
  6cf155:	74 12                	je     6cf169
  6cf157:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6cf15b:	48 89 c7             	mov    rdi,rax
  6cf15e:	e8 fd 7c f0 ff       	call   5d6e60
  6cf163:	eb 04                	jmp    6cf169
  6cf165:	90                   	nop
  6cf166:	eb 01                	jmp    6cf169
  6cf168:	90                   	nop
  6cf169:	c9                   	leave
  6cf16a:	c3                   	ret
