# Bounded decoded slice; enclosing FDE 5c5d52..5cdbf8; not a full function
  5ccbd3:	e8 6e 3e 01 00       	call   5e0a46
  5ccbd8:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  5ccbde:	83 c0 35             	add    eax,0x35
  5ccbe1:	88 85 b0 fb ff ff    	mov    BYTE PTR [rbp-0x450],al
  5ccbe7:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccbee:	48 89 c7             	mov    rdi,rax
  5ccbf1:	e8 d4 d2 ee ff       	call   4b9eca
  5ccbf6:	89 85 b1 fb ff ff    	mov    DWORD PTR [rbp-0x44f],eax
  5ccbfc:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  5ccc02:	48 98                	cdqe
  5ccc04:	8b 84 85 f0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x410]
  5ccc0b:	89 85 b5 fb ff ff    	mov    DWORD PTR [rbp-0x44b],eax
  5ccc11:	83 bd 64 ff ff ff 00 	cmp    DWORD PTR [rbp-0x9c],0x0
  5ccc18:	75 35                	jne    5ccc4f
  5ccc1a:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccc21:	48 89 c7             	mov    rdi,rax
  5ccc24:	e8 c5 d2 ee ff       	call   4b9eee
  5ccc29:	85 c0                	test   eax,eax
  5ccc2b:	74 07                	je     5ccc34
  5ccc2d:	b8 00 00 00 00       	mov    eax,0x0
  5ccc32:	eb 05                	jmp    5ccc39
  5ccc34:	b8 02 00 00 00       	mov    eax,0x2
  5ccc39:	88 85 b9 fb ff ff    	mov    BYTE PTR [rbp-0x447],al
  5ccc3f:	83 bd b4 fc ff ff 00 	cmp    DWORD PTR [rbp-0x34c],0x0
  5ccc46:	74 07                	je     5ccc4f
  5ccc48:	c6 85 b9 fb ff ff 03 	mov    BYTE PTR [rbp-0x447],0x3
  5ccc4f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccc56:	48 8d 95 b0 fb ff ff 	lea    rdx,[rbp-0x450]
  5ccc5d:	41 b8 64 00 00 00    	mov    r8d,0x64
  5ccc63:	b9 0a 00 00 00       	mov    ecx,0xa
  5ccc68:	48 89 c6             	mov    rsi,rax
  5ccc6b:	48 8b 05 76 fd 8b 01 	mov    rax,QWORD PTR [rip+0x18bfd76]        # 1e8c9e8
  5ccc72:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5ccc79:	e8 cc b7 07 00       	call   64844a
  5ccc7e:	83 85 64 ff ff ff 01 	add    DWORD PTR [rbp-0x9c],0x1
  5ccc85:	83 bd 64 ff ff ff 02 	cmp    DWORD PTR [rbp-0x9c],0x2
  5ccc8c:	0f 9e c0             	setle  al
  5ccc8f:	84 c0                	test   al,al
  5ccc91:	0f 85 1e fd ff ff    	jne    5cc9b5
  5ccc97:	8b 85 f0 fb ff ff    	mov    eax,DWORD PTR [rbp-0x410]
  5ccc9d:	85 c0                	test   eax,eax
  5ccc9f:	75 18                	jne    5cccb9
  5ccca1:	8b 85 f4 fb ff ff    	mov    eax,DWORD PTR [rbp-0x40c]
  5ccca7:	85 c0                	test   eax,eax
  5ccca9:	75 0e                	jne    5cccb9
  5cccab:	8b 85 f8 fb ff ff    	mov    eax,DWORD PTR [rbp-0x408]
  5cccb1:	85 c0                	test   eax,eax
  5cccb3:	0f 84 b0 00 00 00    	je     5ccd69
  5cccb9:	48 83 bd c0 fc ff ff 	cmp    QWORD PTR [rbp-0x340],0x0
  5cccc0:	00 
  5cccc1:	74 1a                	je     5cccdd
  5cccc3:	48 8b 85 c0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x340]
