# Bounded decoded slice; enclosing FDE 5c5d52..5cdbf8; not a full function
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
  5c606f:	c7 85 1c fd ff ff 00 	mov    DWORD PTR [rbp-0x2e4],0x0
  5c6076:	00 00 00 
  5c6079:	c7 85 20 fd ff ff 00 	mov    DWORD PTR [rbp-0x2e0],0x0
  5c6080:	00 00 00 
  5c6083:	c7 85 d0 fb ff ff 02 	mov    DWORD PTR [rbp-0x430],0x2
  5c608a:	00 00 00 
  5c608d:	c7 85 d4 fb ff ff 0f 	mov    DWORD PTR [rbp-0x42c],0xf
  5c6094:	00 00 00 
  5c6097:	c7 85 d8 fb ff ff 11 	mov    DWORD PTR [rbp-0x428],0x11
  5c609e:	00 00 00 
  5c60a1:	c7 85 c0 fb ff ff 01 	mov    DWORD PTR [rbp-0x440],0x1
  5c60a8:	00 00 00 
  5c60ab:	c7 85 c4 fb ff ff 0e 	mov    DWORD PTR [rbp-0x43c],0xe
  5c60b2:	00 00 00 
  5c60b5:	c7 85 c8 fb ff ff 10 	mov    DWORD PTR [rbp-0x438],0x10
  5c60bc:	00 00 00 
  5c60bf:	c7 85 30 fd ff ff 00 	mov    DWORD PTR [rbp-0x2d0],0x0
  5c60c6:	00 00 00 
  5c60c9:	eb 1c                	jmp    5c60e7
  5c60cb:	8b 85 30 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2d0]
  5c60d1:	48 98                	cdqe
  5c60d3:	8b 95 30 fd ff ff    	mov    edx,DWORD PTR [rbp-0x2d0]
  5c60d9:	89 94 85 00 f9 ff ff 	mov    DWORD PTR [rbp+rax*4-0x700],edx
  5c60e0:	83 85 30 fd ff ff 01 	add    DWORD PTR [rbp-0x2d0],0x1
  5c60e7:	8b 85 30 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2d0]
  5c60ed:	3b 85 f4 f8 ff ff    	cmp    eax,DWORD PTR [rbp-0x70c]
  5c60f3:	0f 9c c0             	setl   al
