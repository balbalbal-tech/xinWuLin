# Bounded decoded slice; enclosing FDE 5afb1a..5b4483; not a full function
  5b097e:	01 c0                	add    eax,eax
  5b0980:	39 c2                	cmp    edx,eax
  5b0982:	0f 85 28 02 00 00    	jne    5b0bb0
  5b0988:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b098f:	c7 80 5c 0f 00 00 00 	mov    DWORD PTR [rax+0xf5c],0x0
  5b0996:	00 00 00 
  5b0999:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b09a0:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b09a6:	be 05 00 00 00       	mov    esi,0x5
  5b09ab:	48 89 c7             	mov    rdi,rax
  5b09ae:	e8 87 3e f2 ff       	call   4d483a
  5b09b3:	85 c0                	test   eax,eax
  5b09b5:	75 1e                	jne    5b09d5
  5b09b7:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b09be:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b09c4:	be 06 00 00 00       	mov    esi,0x6
  5b09c9:	48 89 c7             	mov    rdi,rax
  5b09cc:	e8 69 3e f2 ff       	call   4d483a
  5b09d1:	85 c0                	test   eax,eax
  5b09d3:	74 07                	je     5b09dc
  5b09d5:	b8 01 00 00 00       	mov    eax,0x1
  5b09da:	eb 05                	jmp    5b09e1
  5b09dc:	b8 00 00 00 00       	mov    eax,0x0
  5b09e1:	84 c0                	test   al,al
  5b09e3:	74 16                	je     5b09fb
  5b09e5:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b09ec:	c7 80 24 0f 00 00 00 	mov    DWORD PTR [rax+0xf24],0x0
  5b09f3:	00 00 00 
  5b09f6:	e9 b5 01 00 00       	jmp    5b0bb0
  5b09fb:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0a02:	48 05 40 12 00 00    	add    rax,0x1240
  5b0a08:	48 89 c7             	mov    rdi,rax
  5b0a0b:	e8 12 16 03 00       	call   5e2022
  5b0a10:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0a17:	c7 80 24 0f 00 00 02 	mov    DWORD PTR [rax+0xf24],0x2
  5b0a1e:	00 00 00 
  5b0a21:	e9 8a 01 00 00       	jmp    5b0bb0
  5b0a26:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0a2d:	8b 80 24 0f 00 00    	mov    eax,DWORD PTR [rax+0xf24]
  5b0a33:	83 f8 02             	cmp    eax,0x2
  5b0a36:	0f 85 74 01 00 00    	jne    5b0bb0
  5b0a3c:	c7 85 fc fd ff ff 00 	mov    DWORD PTR [rbp-0x204],0x0
  5b0a43:	00 00 00 
  5b0a46:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0a4d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0a53:	be 01 00 00 00       	mov    esi,0x1
  5b0a58:	48 89 c7             	mov    rdi,rax
  5b0a5b:	e8 da 3d f2 ff       	call   4d483a
  5b0a60:	3d 40 0d 03 00       	cmp    eax,0x30d40
  5b0a65:	0f 9f c0             	setg   al
  5b0a68:	84 c0                	test   al,al
  5b0a6a:	74 47                	je     5b0ab3
  5b0a6c:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0a73:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0a79:	be 01 00 00 00       	mov    esi,0x1
