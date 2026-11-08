Static verified ELF disassembly; nearest-symbol annotations removed.

  f60fc2:	55                   	push   rbp
  f60fc3:	48 89 e5             	mov    rbp,rsp
  f60fc6:	48 83 ec 20          	sub    rsp,0x20
  f60fca:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f60fce:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  f60fd1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f60fd5:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  f60fd8:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  f60fdb:	75 11                	jne    f60fee
  f60fdd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f60fe1:	48 89 c7             	mov    rdi,rax
  f60fe4:	e8 2f 03 00 00       	call   f61318
  f60fe9:	e9 90 00 00 00       	jmp    f6107e
  f60fee:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f60ff2:	48 89 c7             	mov    rdi,rax
  f60ff5:	e8 7e ff ff ff       	call   f60f78
  f60ffa:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f60ffd:	48 98                	cdqe
  f60fff:	48 c1 e0 03          	shl    rax,0x3
  f61003:	48 89 c7             	mov    rdi,rax
  f61006:	e8 f5 3a 3f 00       	call   1354b00
  f6100b:	48 89 c2             	mov    rdx,rax
  f6100e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61012:	48 89 10             	mov    QWORD PTR [rax],rdx
  f61015:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61019:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f6101c:	48 85 c0             	test   rax,rax
  f6101f:	74 5d                	je     f6107e
  f61021:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61025:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f61028:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  f6102b:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f61032:	eb 39                	jmp    f6106d
  f61034:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61038:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f6103b:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  f6103e:	48 63 d2             	movsxd rdx,edx
  f61041:	48 c1 e2 03          	shl    rdx,0x3
  f61045:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  f61049:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f6104c:	89 02                	mov    DWORD PTR [rdx],eax
  f6104e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61052:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f61055:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  f61058:	48 63 d2             	movsxd rdx,edx
  f6105b:	48 c1 e2 03          	shl    rdx,0x3
  f6105f:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  f61063:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f61066:	89 42 04             	mov    DWORD PTR [rdx+0x4],eax
  f61069:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f6106d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61071:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  f61074:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  f61077:	0f 9f c0             	setg   al
  f6107a:	84 c0                	test   al,al
  f6107c:	75 b6                	jne    f61034
  f6107e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61082:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f61085:	48 85 c0             	test   rax,rax
  f61088:	0f 95 c0             	setne  al
  f6108b:	c9                   	leave
  f6108c:	c3                   	ret
