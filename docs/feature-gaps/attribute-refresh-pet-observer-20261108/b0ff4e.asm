  b0ff4e:	55                   	push   rbp
  b0ff4f:	48 89 e5             	mov    rbp,rsp
  b0ff52:	53                   	push   rbx
  b0ff53:	48 83 ec 48          	sub    rsp,0x48
  b0ff57:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  b0ff5b:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  b0ff5f:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  b0ff63:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  b0ff66:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  b0ff6a:	48 85 c0             	test   rax,rax
  b0ff6d:	0f 84 12 01 00 00    	je     b10085
  b0ff73:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  b0ff78:	0f 84 0a 01 00 00    	je     b10088
  b0ff7e:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  b0ff82:	0f 8e 03 01 00 00    	jle    b1008b
  b0ff88:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  b0ff8f:	e9 de 00 00 00       	jmp    b10072
  b0ff94:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  b0ff97:	48 98                	cdqe
  b0ff99:	48 c1 e0 02          	shl    rax,0x2
  b0ff9d:	48 03 45 b8          	add    rax,QWORD PTR [rbp-0x48]
  b0ffa1:	8b 00                	mov    eax,DWORD PTR [rax]
  b0ffa3:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  b0ffa6:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  b0ffaa:	0f 88 be 00 00 00    	js     b1006e
  b0ffb0:	83 7d ec 03          	cmp    DWORD PTR [rbp-0x14],0x3
  b0ffb4:	0f 8f b4 00 00 00    	jg     b1006e
  b0ffba:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b0ffbd:	48 63 d0             	movsxd rdx,eax
  b0ffc0:	48 89 d0             	mov    rax,rdx
  b0ffc3:	48 01 c0             	add    rax,rax
  b0ffc6:	48 01 d0             	add    rax,rdx
  b0ffc9:	48 c1 e0 03          	shl    rax,0x3
  b0ffcd:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  b0ffd1:	48 89 c7             	mov    rdi,rax
  b0ffd4:	e8 6b 61 00 00       	call   b16144
  b0ffd9:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  b0ffdd:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b0ffe0:	48 63 d0             	movsxd rdx,eax
  b0ffe3:	48 89 d0             	mov    rax,rdx
  b0ffe6:	48 01 c0             	add    rax,rax
  b0ffe9:	48 01 d0             	add    rax,rdx
  b0ffec:	48 c1 e0 03          	shl    rax,0x3
  b0fff0:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  b0fff4:	48 89 c7             	mov    rdi,rax
  b0fff7:	e8 48 61 00 00       	call   b16144
  b0fffc:	48 89 c3             	mov    rbx,rax
  b0ffff:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b10002:	48 63 d0             	movsxd rdx,eax
  b10005:	48 89 d0             	mov    rax,rdx
  b10008:	48 01 c0             	add    rax,rax
  b1000b:	48 01 d0             	add    rax,rdx
  b1000e:	48 c1 e0 03          	shl    rax,0x3
  b10012:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  b10016:	48 89 c7             	mov    rdi,rax
  b10019:	e8 00 61 00 00       	call   b1611e
  b1001e:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  b10022:	48 89 de             	mov    rsi,rbx
  b10025:	48 89 c7             	mov    rdi,rax
  b10028:	e8 40 61 00 00       	call   b1616d
  b1002d:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  b10031:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  b10035:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  b10039:	48 89 d6             	mov    rsi,rdx
  b1003c:	48 89 c7             	mov    rdi,rax
  b1003f:	e8 6b 61 00 00       	call   b161af
  b10044:	84 c0                	test   al,al
  b10046:	74 26                	je     b1006e
  b10048:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b1004b:	48 63 d0             	movsxd rdx,eax
  b1004e:	48 89 d0             	mov    rax,rdx
  b10051:	48 01 c0             	add    rax,rax
  b10054:	48 01 d0             	add    rax,rdx
  b10057:	48 c1 e0 03          	shl    rax,0x3
  b1005b:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  b1005f:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  b10063:	48 89 d6             	mov    rsi,rdx
  b10066:	48 89 c7             	mov    rdi,rax
  b10069:	e8 7e 61 00 00       	call   b161ec
  b1006e:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  b10072:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  b10075:	3b 45 b4             	cmp    eax,DWORD PTR [rbp-0x4c]
  b10078:	0f 9c c0             	setl   al
  b1007b:	84 c0                	test   al,al
  b1007d:	0f 85 11 ff ff ff    	jne    b0ff94
  b10083:	eb 07                	jmp    b1008c
  b10085:	90                   	nop
  b10086:	eb 04                	jmp    b1008c
  b10088:	90                   	nop
  b10089:	eb 01                	jmp    b1008c
  b1008b:	90                   	nop
  b1008c:	48 83 c4 48          	add    rsp,0x48
  b10090:	5b                   	pop    rbx
  b10091:	c9                   	leave
  b10092:	c3                   	ret
