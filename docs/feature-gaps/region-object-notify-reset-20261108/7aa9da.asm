  7aa9da:	55                   	push   rbp
  7aa9db:	48 89 e5             	mov    rbp,rsp
  7aa9de:	48 83 ec 10          	sub    rsp,0x10
  7aa9e2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7aa9e6:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  7aa9e9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aa9ed:	c7 00 ff ff ff ff    	mov    DWORD PTR [rax],0xffffffff
  7aa9f3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aa9f7:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  7aa9fe:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaa02:	c7 40 10 ff ff ff ff 	mov    DWORD PTR [rax+0x10],0xffffffff
  7aaa09:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaa0d:	c7 40 0c 00 00 00 00 	mov    DWORD PTR [rax+0xc],0x0
  7aaa14:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaa18:	c7 40 14 ff ff ff ff 	mov    DWORD PTR [rax+0x14],0xffffffff
  7aaa1f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaa23:	c7 40 18 ff ff ff ff 	mov    DWORD PTR [rax+0x18],0xffffffff
  7aaa2a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaa2e:	c7 40 1c 00 00 00 00 	mov    DWORD PTR [rax+0x1c],0x0
  7aaa35:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaa39:	c7 40 20 00 00 00 00 	mov    DWORD PTR [rax+0x20],0x0
  7aaa40:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaa44:	c7 40 24 00 00 00 00 	mov    DWORD PTR [rax+0x24],0x0
  7aaa4b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaa4f:	c7 40 28 00 00 00 00 	mov    DWORD PTR [rax+0x28],0x0
  7aaa56:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaa5a:	c7 40 2c 00 00 00 00 	mov    DWORD PTR [rax+0x2c],0x0
  7aaa61:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaa65:	c7 40 30 00 00 00 00 	mov    DWORD PTR [rax+0x30],0x0
  7aaa6c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaa70:	c7 40 34 00 00 00 00 	mov    DWORD PTR [rax+0x34],0x0
  7aaa77:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaa7b:	c7 40 38 00 00 00 00 	mov    DWORD PTR [rax+0x38],0x0
  7aaa82:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaa86:	c7 40 3c 00 00 00 00 	mov    DWORD PTR [rax+0x3c],0x0
  7aaa8d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaa91:	48 05 90 00 00 00    	add    rax,0x90
  7aaa97:	48 89 c7             	mov    rdi,rax
  7aaa9a:	e8 41 70 00 00       	call   7b1ae0
  7aaa9f:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  7aaaa3:	74 2c                	je     7aaad1
  7aaaa5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaaa9:	8b 40 68             	mov    eax,DWORD PTR [rax+0x68]
  7aaaac:	85 c0                	test   eax,eax
  7aaaae:	7e 21                	jle    7aaad1
  7aaab0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaab4:	8b 40 68             	mov    eax,DWORD PTR [rax+0x68]
  7aaab7:	ba 00 00 00 00       	mov    edx,0x0
  7aaabc:	89 c6                	mov    esi,eax
  7aaabe:	48 8b 05 03 3a 6e 01 	mov    rax,QWORD PTR [rip+0x16e3a03]        # 1e8e4c8
  7aaac5:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  7aaacc:	e8 47 f3 fc ff       	call   779e18
  7aaad1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaad5:	c7 40 68 00 00 00 00 	mov    DWORD PTR [rax+0x68],0x0
  7aaadc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaae0:	c7 40 6c 00 00 00 00 	mov    DWORD PTR [rax+0x6c],0x0
  7aaae7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaaeb:	c6 40 40 00          	mov    BYTE PTR [rax+0x40],0x0
  7aaaef:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaaf3:	c7 40 60 00 00 00 00 	mov    DWORD PTR [rax+0x60],0x0
  7aaafa:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aaafe:	c7 40 64 00 00 00 00 	mov    DWORD PTR [rax+0x64],0x0
  7aab05:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aab09:	c7 40 70 ff ff ff ff 	mov    DWORD PTR [rax+0x70],0xffffffff
  7aab10:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aab14:	c7 40 74 00 00 00 00 	mov    DWORD PTR [rax+0x74],0x0
  7aab1b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aab1f:	c7 80 8c 00 00 00 00 	mov    DWORD PTR [rax+0x8c],0x0
  7aab26:	00 00 00
  7aab29:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aab2d:	48 83 c0 78          	add    rax,0x78
  7aab31:	ba 0f 00 00 00       	mov    edx,0xf
  7aab36:	be 00 00 00 00       	mov    esi,0x0
  7aab3b:	48 89 c7             	mov    rdi,rax
  7aab3e:	e8 25 07 ca ff       	call   44b268
  7aab43:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aab47:	48 05 b0 00 00 00    	add    rax,0xb0
  7aab4d:	48 89 c7             	mov    rdi,rax
  7aab50:	e8 21 6f 7b 00       	call   f61a76
  7aab55:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7aab59:	c7 80 88 00 00 00 00 	mov    DWORD PTR [rax+0x88],0x0
  7aab60:	00 00 00
  7aab63:	c9                   	leave
  7aab64:	c3                   	ret
