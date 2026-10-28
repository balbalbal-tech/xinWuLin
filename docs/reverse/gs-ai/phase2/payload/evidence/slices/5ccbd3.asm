# Bounded decoded slice; enclosing FDE 5c5d52..5cdbf8; not a full function
  5ccb32:	e8 03 7d f0 ff       	call   4d483a
  5ccb37:	3b 85 70 ff ff ff    	cmp    eax,DWORD PTR [rbp-0x90]
  5ccb3d:	7c 07                	jl     5ccb46
  5ccb3f:	b8 01 00 00 00       	mov    eax,0x1
  5ccb44:	eb 05                	jmp    5ccb4b
  5ccb46:	b8 00 00 00 00       	mov    eax,0x0
  5ccb4b:	84 c0                	test   al,al
  5ccb4d:	74 4d                	je     5ccb9c
  5ccb4f:	8b 85 70 ff ff ff    	mov    eax,DWORD PTR [rbp-0x90]
  5ccb55:	89 c2                	mov    edx,eax
  5ccb57:	f7 da                	neg    edx
  5ccb59:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccb60:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ccb66:	b9 01 00 00 00       	mov    ecx,0x1
  5ccb6b:	be 0f 00 00 00       	mov    esi,0xf
  5ccb70:	48 89 c7             	mov    rdi,rax
  5ccb73:	e8 68 e0 03 00       	call   60abe0
  5ccb78:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccb7f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ccb85:	b9 01 00 00 00       	mov    ecx,0x1
  5ccb8a:	ba 01 00 00 00       	mov    edx,0x1
  5ccb8f:	be bd 00 00 00       	mov    esi,0xbd
  5ccb94:	48 89 c7             	mov    rdi,rax
  5ccb97:	e8 44 e0 03 00       	call   60abe0
  5ccb9c:	83 bd 64 ff ff ff 00 	cmp    DWORD PTR [rbp-0x9c],0x0
  5ccba3:	75 33                	jne    5ccbd8
  5ccba5:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  5ccbab:	48 98                	cdqe
  5ccbad:	8b 94 85 f0 fb ff ff 	mov    edx,DWORD PTR [rbp+rax*4-0x410]
  5ccbb4:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccbbb:	48 8d 98 40 12 00 00 	lea    rbx,[rax+0x1240]
  5ccbc2:	8b 8d 14 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x2ec]
  5ccbc8:	8b 85 d4 fc ff ff    	mov    eax,DWORD PTR [rbp-0x32c]
  5ccbce:	89 c6                	mov    esi,eax
  5ccbd0:	48 89 df             	mov    rdi,rbx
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
