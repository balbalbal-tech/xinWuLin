# Bounded decoded slice; enclosing FDE 5c5d52..5cdbf8; not a full function
  5c5f28:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c5f2f:	b9 00 00 00 00       	mov    ecx,0x0
  5c5f34:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  5c5f37:	be 00 00 00 00       	mov    esi,0x0
  5c5f3c:	48 89 c7             	mov    rdi,rax
  5c5f3f:	e8 68 10 01 00       	call   5d6fac
  5c5f44:	48 89 85 b8 fc ff ff 	mov    QWORD PTR [rbp-0x348],rax
  5c5f4b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c5f52:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c5f58:	83 f8 05             	cmp    eax,0x5
  5c5f5b:	75 07                	jne    5c5f64
  5c5f5d:	bb 14 00 00 00       	mov    ebx,0x14
  5c5f62:	eb 05                	jmp    5c5f69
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
  5c5fa4:	8b 8d dc f8 ff ff    	mov    ecx,DWORD PTR [rbp-0x724]
  5c5faa:	8b 95 f4 f8 ff ff    	mov    edx,DWORD PTR [rbp-0x70c]
  5c5fb0:	48 8b b5 b8 fc ff ff 	mov    rsi,QWORD PTR [rbp-0x348]
  5c5fb7:	48 8b bd e0 f8 ff ff 	mov    rdi,QWORD PTR [rbp-0x720]
  5c5fbe:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c5fc5:	00 
  5c5fc6:	89 5c 24 10          	mov    DWORD PTR [rsp+0x10],ebx
  5c5fca:	8b 5d 10             	mov    ebx,DWORD PTR [rbp+0x10]
  5c5fcd:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  5c5fd1:	89 04 24             	mov    DWORD PTR [rsp],eax
  5c5fd4:	e8 97 f6 fe ff       	call   5b5670
  5c5fd9:	c7 85 f0 fb ff ff 00 	mov    DWORD PTR [rbp-0x410],0x0
  5c5fe0:	00 00 00 
  5c5fe3:	c7 85 f4 fb ff ff 00 	mov    DWORD PTR [rbp-0x40c],0x0
  5c5fea:	00 00 00 
  5c5fed:	c7 85 f8 fb ff ff 00 	mov    DWORD PTR [rbp-0x408],0x0
  5c5ff4:	00 00 00 
  5c5ff7:	c7 85 e0 fb ff ff 00 	mov    DWORD PTR [rbp-0x420],0x0
  5c5ffe:	00 00 00 
  5c6001:	c7 85 e4 fb ff ff 00 	mov    DWORD PTR [rbp-0x41c],0x0
  5c6008:	00 00 00 
  5c600b:	c7 85 e8 fb ff ff 00 	mov    DWORD PTR [rbp-0x418],0x0
  5c6012:	00 00 00 
  5c6015:	c7 85 f0 fc ff ff 00 	mov    DWORD PTR [rbp-0x310],0x0
  5c601c:	00 00 00 
  5c601f:	c7 85 fc fc ff ff 00 	mov    DWORD PTR [rbp-0x304],0x0
  5c6026:	00 00 00 
  5c6029:	c7 85 00 fd ff ff 00 	mov    DWORD PTR [rbp-0x300],0x0
  5c6030:	00 00 00 
  5c6033:	c7 85 04 fd ff ff 00 	mov    DWORD PTR [rbp-0x2fc],0x0
  5c603a:	00 00 00 
  5c603d:	c7 85 08 fd ff ff 00 	mov    DWORD PTR [rbp-0x2f8],0x0
  5c6044:	00 00 00 
  5c6047:	c7 85 0c fd ff ff 00 	mov    DWORD PTR [rbp-0x2f4],0x0
  5c604e:	00 00 00 
  5c6051:	c7 85 10 fd ff ff 00 	mov    DWORD PTR [rbp-0x2f0],0x0
  5c6058:	00 00 00 
  5c605b:	c7 85 14 fd ff ff 00 	mov    DWORD PTR [rbp-0x2ec],0x0
  5c6062:	00 00 00 
  5c6065:	c7 85 18 fd ff ff 00 	mov    DWORD PTR [rbp-0x2e8],0x0
  5c606c:	00 00 00 
