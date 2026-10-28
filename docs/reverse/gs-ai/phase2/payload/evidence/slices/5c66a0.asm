# Bounded decoded slice; enclosing FDE 5c5d52..5cdbf8; not a full function
  5c65f9:	e8 3c e2 f0 ff       	call   4d483a
  5c65fe:	85 c0                	test   eax,eax
  5c6600:	0f 9e c0             	setle  al
  5c6603:	84 c0                	test   al,al
  5c6605:	74 1a                	je     5c6621
  5c6607:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c660e:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c6614:	be 57 01 00 00       	mov    esi,0x157
  5c6619:	48 89 c7             	mov    rdi,rax
  5c661c:	e8 73 81 04 00       	call   60e794
  5c6621:	48 8b 45 28          	mov    rax,QWORD PTR [rbp+0x28]
  5c6625:	c6 00 01             	mov    BYTE PTR [rax],0x1
  5c6628:	83 ad 28 fd ff ff 01 	sub    DWORD PTR [rbp-0x2d8],0x1
  5c662f:	e9 f1 62 00 00       	jmp    5cc925
  5c6634:	83 bd f4 fc ff ff 0a 	cmp    DWORD PTR [rbp-0x30c],0xa
  5c663b:	74 30                	je     5c666d
  5c663d:	83 bd f4 fc ff ff 0b 	cmp    DWORD PTR [rbp-0x30c],0xb
  5c6644:	74 27                	je     5c666d
  5c6646:	83 bd f4 fc ff ff 09 	cmp    DWORD PTR [rbp-0x30c],0x9
  5c664d:	74 1e                	je     5c666d
  5c664f:	83 bd f4 fc ff ff 0c 	cmp    DWORD PTR [rbp-0x30c],0xc
  5c6656:	74 15                	je     5c666d
  5c6658:	83 bd f4 fc ff ff 0d 	cmp    DWORD PTR [rbp-0x30c],0xd
  5c665f:	74 0c                	je     5c666d
  5c6661:	83 ad 28 fd ff ff 01 	sub    DWORD PTR [rbp-0x2d8],0x1
  5c6668:	e9 b8 62 00 00       	jmp    5cc925
  5c666d:	83 bd f4 fc ff ff 25 	cmp    DWORD PTR [rbp-0x30c],0x25
  5c6674:	0f 87 ab 62 00 00    	ja     5cc925
  5c667a:	8b 85 f4 fc ff ff    	mov    eax,DWORD PTR [rbp-0x30c]
  5c6680:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  5c6687:	00 
  5c6688:	48 8d 05 15 13 dc 00 	lea    rax,[rip+0xdc1315]        # 13879a4
  5c668f:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  5c6692:	48 63 d0             	movsxd rdx,eax
  5c6695:	48 8d 05 08 13 dc 00 	lea    rax,[rip+0xdc1308]        # 13879a4
  5c669c:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5c66a0:	ff e0                	jmp    rax
  5c66a2:	c6 85 2f fd ff ff 01 	mov    BYTE PTR [rbp-0x2d1],0x1
  5c66a9:	e9 77 62 00 00       	jmp    5cc925
  5c66ae:	8b 85 e4 fc ff ff    	mov    eax,DWORD PTR [rbp-0x31c]
  5c66b4:	8b 95 f8 fc ff ff    	mov    edx,DWORD PTR [rbp-0x308]
  5c66ba:	89 d3                	mov    ebx,edx
  5c66bc:	89 c1                	mov    ecx,eax
  5c66be:	d3 fb                	sar    ebx,cl
  5c66c0:	89 d8                	mov    eax,ebx
  5c66c2:	83 e0 01             	and    eax,0x1
  5c66c5:	84 c0                	test   al,al
  5c66c7:	0f 84 0c 62 00 00    	je     5cc8d9
  5c66cd:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c66d4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c66da:	be 02 00 00 00       	mov    esi,0x2
  5c66df:	48 89 c7             	mov    rdi,rax
