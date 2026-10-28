# Bounded decoded slice; enclosing FDE 5c5d52..5cdbf8; not a full function
  5ccea6:	8b 85 d0 fb ff ff    	mov    eax,DWORD PTR [rbp-0x430]
  5cceac:	48 8b 95 e0 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x720]
  5cceb3:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5cceba:	89 c6                	mov    esi,eax
  5ccebc:	48 89 d7             	mov    rdi,rdx
  5ccebf:	e8 76 79 f0 ff       	call   4d483a
  5ccec4:	3b 85 f0 fc ff ff    	cmp    eax,DWORD PTR [rbp-0x310]
  5cceca:	0f 9c c0             	setl   al
  5ccecd:	84 c0                	test   al,al
  5ccecf:	74 24                	je     5ccef5
  5cced1:	8b 85 d0 fb ff ff    	mov    eax,DWORD PTR [rbp-0x430]
  5cced7:	48 8b 95 e0 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x720]
  5ccede:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5ccee5:	89 c6                	mov    esi,eax
  5ccee7:	48 89 d7             	mov    rdi,rdx
  5cceea:	e8 4b 79 f0 ff       	call   4d483a
  5cceef:	89 85 f0 fc ff ff    	mov    DWORD PTR [rbp-0x310],eax
  5ccef5:	8b 85 f0 fc ff ff    	mov    eax,DWORD PTR [rbp-0x310]
  5ccefb:	89 c2                	mov    edx,eax
  5ccefd:	f7 da                	neg    edx
  5cceff:	8b 85 d0 fb ff ff    	mov    eax,DWORD PTR [rbp-0x430]
  5ccf05:	48 8b 8d e0 f8 ff ff 	mov    rcx,QWORD PTR [rbp-0x720]
  5ccf0c:	48 8d 99 c0 01 00 00 	lea    rbx,[rcx+0x1c0]
  5ccf13:	b9 01 00 00 00       	mov    ecx,0x1
  5ccf18:	89 c6                	mov    esi,eax
  5ccf1a:	48 89 df             	mov    rdi,rbx
  5ccf1d:	e8 be dc 03 00       	call   60abe0
  5ccf22:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccf29:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5ccf2c:	48 8b 95 e0 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x720]
  5ccf33:	48 8d 9a 40 12 00 00 	lea    rbx,[rdx+0x1240]
  5ccf3a:	8b 95 f0 fc ff ff    	mov    edx,DWORD PTR [rbp-0x310]
  5ccf40:	b9 00 00 00 00       	mov    ecx,0x0
  5ccf45:	89 c6                	mov    esi,eax
  5ccf47:	48 89 df             	mov    rdi,rbx
  5ccf4a:	e8 f7 3a 01 00       	call   5e0a46
  5ccf4f:	c6 85 b0 fb ff ff 35 	mov    BYTE PTR [rbp-0x450],0x35
  5ccf56:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ccf5d:	48 89 c7             	mov    rdi,rax
  5ccf60:	e8 65 cf ee ff       	call   4b9eca
  5ccf65:	89 85 b1 fb ff ff    	mov    DWORD PTR [rbp-0x44f],eax
  5ccf6b:	8b 85 f0 fc ff ff    	mov    eax,DWORD PTR [rbp-0x310]
  5ccf71:	89 85 b5 fb ff ff    	mov    DWORD PTR [rbp-0x44b],eax
  5ccf77:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ccf7e:	48 89 c7             	mov    rdi,rax
  5ccf81:	e8 68 cf ee ff       	call   4b9eee
  5ccf86:	85 c0                	test   eax,eax
  5ccf88:	74 07                	je     5ccf91
  5ccf8a:	b8 00 00 00 00       	mov    eax,0x0
  5ccf8f:	eb 05                	jmp    5ccf96
  5ccf91:	b8 02 00 00 00       	mov    eax,0x2
