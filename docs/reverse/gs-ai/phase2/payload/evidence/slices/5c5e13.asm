# Bounded decoded slice; enclosing FDE 5c5d52..5cdbf8; not a full function
  5c5d5b:	48 81 ec 88 07 00 00 	sub    rsp,0x788
  5c5d62:	48 89 bd f8 f8 ff ff 	mov    QWORD PTR [rbp-0x708],rdi
  5c5d69:	89 b5 f4 f8 ff ff    	mov    DWORD PTR [rbp-0x70c],esi
  5c5d6f:	48 89 95 e8 f8 ff ff 	mov    QWORD PTR [rbp-0x718],rdx
  5c5d76:	48 89 8d e0 f8 ff ff 	mov    QWORD PTR [rbp-0x720],rcx
  5c5d7d:	44 89 85 dc f8 ff ff 	mov    DWORD PTR [rbp-0x724],r8d
  5c5d84:	44 89 8d d8 f8 ff ff 	mov    DWORD PTR [rbp-0x728],r9d
  5c5d8b:	8b 45 20             	mov    eax,DWORD PTR [rbp+0x20]
  5c5d8e:	88 85 d4 f8 ff ff    	mov    BYTE PTR [rbp-0x72c],al
  5c5d94:	c7 85 b4 fc ff ff 00 	mov    DWORD PTR [rbp-0x34c],0x0
  5c5d9b:	00 00 00 
  5c5d9e:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c5da5:	48 89 c7             	mov    rdi,rax
  5c5da8:	e8 e7 9d 03 00       	call   5ffb94
  5c5dad:	48 89 85 c0 fc ff ff 	mov    QWORD PTR [rbp-0x340],rax
  5c5db4:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c5dbb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5dbe:	48 83 c0 10          	add    rax,0x10
  5c5dc2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5dc5:	48 8b 95 e8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x718]
  5c5dcc:	be 00 00 00 00       	mov    esi,0x0
  5c5dd1:	48 89 d7             	mov    rdi,rdx
  5c5dd4:	ff d0                	call   rax
  5c5dd6:	89 85 cc fc ff ff    	mov    DWORD PTR [rbp-0x334],eax
  5c5ddc:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c5de3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5de6:	48 83 c0 10          	add    rax,0x10
  5c5dea:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5ded:	48 8b 95 e8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x718]
  5c5df4:	be 06 00 00 00       	mov    esi,0x6
  5c5df9:	48 89 d7             	mov    rdi,rdx
  5c5dfc:	ff d0                	call   rax
  5c5dfe:	89 85 d0 fc ff ff    	mov    DWORD PTR [rbp-0x330],eax
  5c5e04:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c5e0b:	48 89 c7             	mov    rdi,rax
  5c5e0e:	e8 a9 ea f0 ff       	call   4d48bc
  5c5e13:	89 85 d4 fc ff ff    	mov    DWORD PTR [rbp-0x32c],eax
  5c5e19:	c7 85 d8 fc ff ff 00 	mov    DWORD PTR [rbp-0x328],0x0
  5c5e20:	00 00 00 
  5c5e23:	c7 85 dc fc ff ff 00 	mov    DWORD PTR [rbp-0x324],0x0
  5c5e2a:	00 00 00 
  5c5e2d:	c7 85 e0 fc ff ff 00 	mov    DWORD PTR [rbp-0x320],0x0
  5c5e34:	00 00 00 
  5c5e37:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c5e3e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5e41:	48 83 c0 10          	add    rax,0x10
  5c5e45:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5e48:	48 8b 95 e8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x718]
  5c5e4f:	be 03 00 00 00       	mov    esi,0x3
  5c5e54:	48 89 d7             	mov    rdi,rdx
  5c5e57:	ff d0                	call   rax
  5c5e59:	89 85 e4 fc ff ff    	mov    DWORD PTR [rbp-0x31c],eax
  5c5e5f:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c5e66:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c5e6c:	be 39 01 00 00       	mov    esi,0x139
