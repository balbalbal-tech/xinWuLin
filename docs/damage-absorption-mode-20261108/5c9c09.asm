  5c9c09:	83 bd ec fc ff ff 00 	cmp    DWORD PTR [rbp-0x314],0x0
  5c9c10:	75 10                	jne    5c9c22
  5c9c12:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9c19:	c6 80 50 12 00 00 00 	mov    BYTE PTR [rax+0x1250],0x0
  5c9c20:	eb 3a                	jmp    5c9c5c
  5c9c22:	83 bd ec fc ff ff 01 	cmp    DWORD PTR [rbp-0x314],0x1
  5c9c29:	75 10                	jne    5c9c3b
  5c9c2b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9c32:	c6 80 50 12 00 00 01 	mov    BYTE PTR [rax+0x1250],0x1
  5c9c39:	eb 21                	jmp    5c9c5c
  5c9c3b:	bf 32 00 00 00       	mov    edi,0x32
  5c9c40:	e8 bb ad f0 ff       	call   4d4a00
  5c9c45:	85 c0                	test   eax,eax
  5c9c47:	0f 95 c0             	setne  al
  5c9c4a:	84 c0                	test   al,al
  5c9c4c:	74 0e                	je     5c9c5c
  5c9c4e:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9c55:	c6 80 50 12 00 00 01 	mov    BYTE PTR [rax+0x1250],0x1
