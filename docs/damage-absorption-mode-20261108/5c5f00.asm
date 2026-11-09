  5c5f00:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c5f07:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5f0a:	48 83 c0 10          	add    rax,0x10
  5c5f0e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5f11:	48 8b 95 e8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x718]
  5c5f18:	be 08 00 00 00       	mov    esi,0x8
  5c5f1d:	48 89 d7             	mov    rdi,rdx
  5c5f20:	ff d0                	call   rax
  5c5f22:	89 85 ec fc ff ff    	mov    DWORD PTR [rbp-0x314],eax
