# Bounded decoded slice; enclosing FDE 5c5d52..5cdbf8; not a full function
  5c6a6f:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5c6a76:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5c6a7d:	89 c6                	mov    esi,eax
  5c6a7f:	48 89 d7             	mov    rdi,rdx
  5c6a82:	e8 b3 dd f0 ff       	call   4d483a
  5c6a87:	3b 85 4c fd ff ff    	cmp    eax,DWORD PTR [rbp-0x2b4]
  5c6a8d:	0f 9c c0             	setl   al
  5c6a90:	84 c0                	test   al,al
  5c6a92:	74 2d                	je     5c6ac1
  5c6a94:	8b 85 50 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2b0]
  5c6a9a:	48 98                	cdqe
  5c6a9c:	8b 84 85 d0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5c6aa3:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5c6aaa:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5c6ab1:	89 c6                	mov    esi,eax
  5c6ab3:	48 89 d7             	mov    rdi,rdx
  5c6ab6:	e8 7f dd f0 ff       	call   4d483a
  5c6abb:	89 85 4c fd ff ff    	mov    DWORD PTR [rbp-0x2b4],eax
  5c6ac1:	83 bd 50 fd ff ff 00 	cmp    DWORD PTR [rbp-0x2b0],0x0
  5c6ac8:	75 13                	jne    5c6add
  5c6aca:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6ad1:	8b 95 f8 fc ff ff    	mov    edx,DWORD PTR [rbp-0x308]
  5c6ad7:	89 90 48 12 00 00    	mov    DWORD PTR [rax+0x1248],edx
  5c6add:	83 bd 50 fd ff ff 02 	cmp    DWORD PTR [rbp-0x2b0],0x2
  5c6ae4:	7e 11                	jle    5c6af7
  5c6ae6:	48 8d 3d 4b 0e dc 00 	lea    rdi,[rip+0xdc0e4b]        # 1387938
  5c6aed:	b8 00 00 00 00       	mov    eax,0x0
  5c6af2:	e8 71 43 e8 ff       	call   44ae68
  5c6af7:	8b 85 50 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2b0]
  5c6afd:	48 98                	cdqe
  5c6aff:	8b 95 4c fd ff ff    	mov    edx,DWORD PTR [rbp-0x2b4]
  5c6b05:	89 94 85 f0 fb ff ff 	mov    DWORD PTR [rbp+rax*4-0x410],edx
  5c6b0c:	8b 85 4c fd ff ff    	mov    eax,DWORD PTR [rbp-0x2b4]
  5c6b12:	01 85 e0 fc ff ff    	add    DWORD PTR [rbp-0x320],eax
  5c6b18:	e9 08 5e 00 00       	jmp    5cc925
  5c6b1d:	83 bd f4 fc ff ff 0c 	cmp    DWORD PTR [rbp-0x30c],0xc
  5c6b24:	75 35                	jne    5c6b5b
  5c6b26:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6b2d:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c6b33:	85 c0                	test   eax,eax
  5c6b35:	0f 88 a7 5d 00 00    	js     5cc8e2
  5c6b3b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6b42:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c6b48:	83 f8 04             	cmp    eax,0x4
  5c6b4b:	0f 8f 94 5d 00 00    	jg     5cc8e5
  5c6b51:	c7 85 f4 fc ff ff 0a 	mov    DWORD PTR [rbp-0x30c],0xa
  5c6b58:	00 00 00 
  5c6b5b:	83 bd f4 fc ff ff 0d 	cmp    DWORD PTR [rbp-0x30c],0xd
  5c6b62:	75 20                	jne    5c6b84
  5c6b64:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6b6b:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c6b71:	83 f8 05             	cmp    eax,0x5
