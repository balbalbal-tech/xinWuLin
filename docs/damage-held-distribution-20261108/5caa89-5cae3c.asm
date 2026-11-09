  5caa89:	48 83 bd 90 fd ff ff 	cmp    QWORD PTR [rbp-0x270],0x0
  5caa90:	00
  5caa91:	7e 21                	jle    5caab4
  5caa93:	48 8b 85 c0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x340]
  5caa9a:	48 05 c8 68 00 00    	add    rax,0x68c8
  5caaa0:	48 89 c7             	mov    rdi,rax
  5caaa3:	e8 da 24 f6 ff       	call   52cf82
  5caaa8:	48 85 c0             	test   rax,rax
  5caaab:	74 07                	je     5caab4
  5caaad:	b8 01 00 00 00       	mov    eax,0x1
  5caab2:	eb 05                	jmp    5caab9
  5caab4:	b8 00 00 00 00       	mov    eax,0x0
  5caab9:	84 c0                	test   al,al
  5caabb:	0f 84 7b 03 00 00    	je     5cae3c
  5caac1:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5caac8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5caace:	be 6c 01 00 00       	mov    esi,0x16c
  5caad3:	48 89 c7             	mov    rdi,rax
  5caad6:	e8 5f 9d f0 ff       	call   4d483a
  5caadb:	89 85 64 fe ff ff    	mov    DWORD PTR [rbp-0x19c],eax
  5caae1:	83 bd 64 fe ff ff 00 	cmp    DWORD PTR [rbp-0x19c],0x0
  5caae8:	0f 84 4e 03 00 00    	je     5cae3c
  5caaee:	c7 85 10 fa ff ff 00 	mov    DWORD PTR [rbp-0x5f0],0x0
  5caaf5:	00 00 00
  5caaf8:	c7 85 14 fa ff ff 00 	mov    DWORD PTR [rbp-0x5ec],0x0
  5caaff:	00 00 00
  5cab02:	c7 85 18 fa ff ff 00 	mov    DWORD PTR [rbp-0x5e8],0x0
  5cab09:	00 00 00
  5cab0c:	c7 85 68 fe ff ff 00 	mov    DWORD PTR [rbp-0x198],0x0
  5cab13:	00 00 00
  5cab16:	eb 7b                	jmp    5cab93
  5cab18:	8b 85 68 fe ff ff    	mov    eax,DWORD PTR [rbp-0x198]
  5cab1e:	48 98                	cdqe
  5cab20:	48 8b 95 c0 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x340]
  5cab27:	48 81 c2 c8 68 00 00 	add    rdx,0x68c8
  5cab2e:	48 89 c6             	mov    rsi,rax
  5cab31:	48 89 d7             	mov    rdi,rdx
  5cab34:	e8 83 24 f6 ff       	call   52cfbc
  5cab39:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  5cab3c:	89 c6                	mov    esi,eax
  5cab3e:	48 8b 05 db 2d 8c 01 	mov    rax,QWORD PTR [rip+0x18c2ddb]        # 1e8d920
  5cab45:	48 89 c7             	mov    rdi,rax
  5cab48:	e8 21 c6 00 00       	call   5d716e
  5cab4d:	0f be c0             	movsx  eax,al
  5cab50:	85 c0                	test   eax,eax
  5cab52:	74 07                	je     5cab5b
  5cab54:	83 f8 01             	cmp    eax,0x1
  5cab57:	74 13                	je     5cab6c
  5cab59:	eb 22                	jmp    5cab7d
  5cab5b:	8b 85 10 fa ff ff    	mov    eax,DWORD PTR [rbp-0x5f0]
  5cab61:	83 c0 01             	add    eax,0x1
  5cab64:	89 85 10 fa ff ff    	mov    DWORD PTR [rbp-0x5f0],eax
  5cab6a:	eb 20                	jmp    5cab8c
  5cab6c:	8b 85 14 fa ff ff    	mov    eax,DWORD PTR [rbp-0x5ec]
  5cab72:	83 c0 01             	add    eax,0x1
  5cab75:	89 85 14 fa ff ff    	mov    DWORD PTR [rbp-0x5ec],eax
  5cab7b:	eb 0f                	jmp    5cab8c
  5cab7d:	8b 85 18 fa ff ff    	mov    eax,DWORD PTR [rbp-0x5e8]
  5cab83:	83 c0 01             	add    eax,0x1
  5cab86:	89 85 18 fa ff ff    	mov    DWORD PTR [rbp-0x5e8],eax
  5cab8c:	83 85 68 fe ff ff 01 	add    DWORD PTR [rbp-0x198],0x1
  5cab93:	48 8b 85 c0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x340]
  5cab9a:	48 05 c8 68 00 00    	add    rax,0x68c8
  5caba0:	48 89 c7             	mov    rdi,rax
  5caba3:	e8 da 23 f6 ff       	call   52cf82
  5caba8:	3b 85 68 fe ff ff    	cmp    eax,DWORD PTR [rbp-0x198]
  5cabae:	0f 9f c0             	setg   al
  5cabb1:	84 c0                	test   al,al
  5cabb3:	0f 85 5f ff ff ff    	jne    5cab18
  5cabb9:	c7 85 6c fe ff ff 02 	mov    DWORD PTR [rbp-0x194],0x2
  5cabc0:	00 00 00
  5cabc3:	8b 85 10 fa ff ff    	mov    eax,DWORD PTR [rbp-0x5f0]
  5cabc9:	85 c0                	test   eax,eax
  5cabcb:	7e 0c                	jle    5cabd9
  5cabcd:	c7 85 6c fe ff ff 00 	mov    DWORD PTR [rbp-0x194],0x0
  5cabd4:	00 00 00
  5cabd7:	eb 20                	jmp    5cabf9
  5cabd9:	8b 85 14 fa ff ff    	mov    eax,DWORD PTR [rbp-0x5ec]
  5cabdf:	85 c0                	test   eax,eax
  5cabe1:	7e 0c                	jle    5cabef
  5cabe3:	c7 85 6c fe ff ff 01 	mov    DWORD PTR [rbp-0x194],0x1
  5cabea:	00 00 00
  5cabed:	eb 0a                	jmp    5cabf9
  5cabef:	c7 85 6c fe ff ff 02 	mov    DWORD PTR [rbp-0x194],0x2
  5cabf6:	00 00 00
  5cabf9:	8b 85 64 fe ff ff    	mov    eax,DWORD PTR [rbp-0x19c]
  5cabff:	48 98                	cdqe
  5cac01:	48 89 c1             	mov    rcx,rax
  5cac04:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5cac0b:	ff
  5cac0c:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5cac13:	0a d7 a3
  5cac16:	48 89 c8             	mov    rax,rcx
  5cac19:	48 f7 ea             	imul   rdx
  5cac1c:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5cac20:	48 89 c2             	mov    rdx,rax
  5cac23:	48 c1 fa 06          	sar    rdx,0x6
  5cac27:	48 89 c8             	mov    rax,rcx
  5cac2a:	48 c1 f8 3f          	sar    rax,0x3f
  5cac2e:	48 89 d1             	mov    rcx,rdx
  5cac31:	48 29 c1             	sub    rcx,rax
  5cac34:	48 89 c8             	mov    rax,rcx
  5cac37:	89 85 70 fe ff ff    	mov    DWORD PTR [rbp-0x190],eax
  5cac3d:	c7 85 68 fe ff ff 00 	mov    DWORD PTR [rbp-0x198],0x0
  5cac44:	00 00 00
  5cac47:	e9 ca 01 00 00       	jmp    5cae16
  5cac4c:	8b 85 68 fe ff ff    	mov    eax,DWORD PTR [rbp-0x198]
  5cac52:	48 98                	cdqe
  5cac54:	48 8b 95 c0 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x340]
  5cac5b:	48 81 c2 c8 68 00 00 	add    rdx,0x68c8
  5cac62:	48 89 c6             	mov    rsi,rax
  5cac65:	48 89 d7             	mov    rdi,rdx
  5cac68:	e8 4f 23 f6 ff       	call   52cfbc
  5cac6d:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  5cac70:	89 c6                	mov    esi,eax
  5cac72:	48 8b 05 a7 2c 8c 01 	mov    rax,QWORD PTR [rip+0x18c2ca7]        # 1e8d920
  5cac79:	48 89 c7             	mov    rdi,rax
  5cac7c:	e8 ed c4 00 00       	call   5d716e
  5cac81:	0f be c0             	movsx  eax,al
  5cac84:	89 85 74 fe ff ff    	mov    DWORD PTR [rbp-0x18c],eax
  5cac8a:	83 bd 74 fe ff ff 00 	cmp    DWORD PTR [rbp-0x18c],0x0
  5cac91:	75 09                	jne    5cac9c
  5cac93:	83 bd 6c fe ff ff 00 	cmp    DWORD PTR [rbp-0x194],0x0
  5cac9a:	74 39                	je     5cacd5
  5cac9c:	83 bd 74 fe ff ff 01 	cmp    DWORD PTR [rbp-0x18c],0x1
  5caca3:	75 09                	jne    5cacae
  5caca5:	83 bd 6c fe ff ff 01 	cmp    DWORD PTR [rbp-0x194],0x1
  5cacac:	74 27                	je     5cacd5
  5cacae:	83 bd 74 fe ff ff 00 	cmp    DWORD PTR [rbp-0x18c],0x0
  5cacb5:	0f 84 54 01 00 00    	je     5cae0f
  5cacbb:	83 bd 74 fe ff ff 01 	cmp    DWORD PTR [rbp-0x18c],0x1
  5cacc2:	0f 84 47 01 00 00    	je     5cae0f
  5cacc8:	83 bd 6c fe ff ff 02 	cmp    DWORD PTR [rbp-0x194],0x2
  5caccf:	0f 85 3a 01 00 00    	jne    5cae0f
  5cacd5:	8b 85 68 fe ff ff    	mov    eax,DWORD PTR [rbp-0x198]
  5cacdb:	48 98                	cdqe
  5cacdd:	48 8b 95 c0 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x340]
  5cace4:	48 81 c2 c8 68 00 00 	add    rdx,0x68c8
  5caceb:	48 89 c6             	mov    rsi,rax
  5cacee:	48 89 d7             	mov    rdi,rdx
  5cacf1:	e8 c6 22 f6 ff       	call   52cfbc
  5cacf6:	8b 10                	mov    edx,DWORD PTR [rax]
  5cacf8:	48 8b 05 c9 37 8c 01 	mov    rax,QWORD PTR [rip+0x18c37c9]        # 1e8e4c8
  5cacff:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5cad06:	89 d6                	mov    esi,edx
  5cad08:	48 89 c7             	mov    rdi,rax
  5cad0b:	e8 1e 07 ef ff       	call   4bb42e
  5cad10:	48 89 85 78 fe ff ff 	mov    QWORD PTR [rbp-0x188],rax
  5cad17:	48 83 bd 78 fe ff ff 	cmp    QWORD PTR [rbp-0x188],0x0
  5cad1e:	00
  5cad1f:	0f 84 ea 00 00 00    	je     5cae0f
  5cad25:	8b 85 6c fe ff ff    	mov    eax,DWORD PTR [rbp-0x194]
  5cad2b:	48 98                	cdqe
  5cad2d:	8b 84 85 10 fa ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x5f0]
  5cad34:	89 85 bc f8 ff ff    	mov    DWORD PTR [rbp-0x744],eax
  5cad3a:	8b 85 70 fe ff ff    	mov    eax,DWORD PTR [rbp-0x190]
  5cad40:	89 c2                	mov    edx,eax
  5cad42:	c1 fa 1f             	sar    edx,0x1f
  5cad45:	f7 bd bc f8 ff ff    	idiv   DWORD PTR [rbp-0x744]
  5cad4b:	89 85 80 fe ff ff    	mov    DWORD PTR [rbp-0x180],eax
  5cad51:	8b 85 80 fe ff ff    	mov    eax,DWORD PTR [rbp-0x180]
  5cad57:	89 c2                	mov    edx,eax
  5cad59:	f7 da                	neg    edx
  5cad5b:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5cad62:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cad68:	b9 01 00 00 00       	mov    ecx,0x1
  5cad6d:	be 02 00 00 00       	mov    esi,0x2
  5cad72:	48 89 c7             	mov    rdi,rax
  5cad75:	e8 66 fe 03 00       	call   60abe0
  5cad7a:	8b 85 80 fe ff ff    	mov    eax,DWORD PTR [rbp-0x180]
  5cad80:	29 85 70 fe ff ff    	sub    DWORD PTR [rbp-0x190],eax
  5cad86:	8b 85 6c fe ff ff    	mov    eax,DWORD PTR [rbp-0x194]
  5cad8c:	48 63 d0             	movsxd rdx,eax
  5cad8f:	8b 94 95 10 fa ff ff 	mov    edx,DWORD PTR [rbp+rdx*4-0x5f0]
  5cad96:	83 ea 01             	sub    edx,0x1
  5cad99:	48 98                	cdqe
  5cad9b:	89 94 85 10 fa ff ff 	mov    DWORD PTR [rbp+rax*4-0x5f0],edx
  5cada2:	8b 85 80 fe ff ff    	mov    eax,DWORD PTR [rbp-0x180]
  5cada8:	48 98                	cdqe
  5cadaa:	48 29 85 90 fd ff ff 	sub    QWORD PTR [rbp-0x270],rax
  5cadb1:	c6 85 00 fa ff ff 35 	mov    BYTE PTR [rbp-0x600],0x35
  5cadb8:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5cadbf:	48 89 c7             	mov    rdi,rax
  5cadc2:	e8 03 f1 ee ff       	call   4b9eca
  5cadc7:	89 85 01 fa ff ff    	mov    DWORD PTR [rbp-0x5ff],eax
  5cadcd:	8b 85 80 fe ff ff    	mov    eax,DWORD PTR [rbp-0x180]
  5cadd3:	89 85 05 fa ff ff    	mov    DWORD PTR [rbp-0x5fb],eax
  5cadd9:	c6 85 09 fa ff ff 02 	mov    BYTE PTR [rbp-0x5f7],0x2
  5cade0:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5cade7:	48 8d 95 00 fa ff ff 	lea    rdx,[rbp-0x600]
  5cadee:	41 b8 64 00 00 00    	mov    r8d,0x64
  5cadf4:	b9 0a 00 00 00       	mov    ecx,0xa
  5cadf9:	48 89 c6             	mov    rsi,rax
  5cadfc:	48 8b 05 e5 1b 8c 01 	mov    rax,QWORD PTR [rip+0x18c1be5]        # 1e8c9e8
  5cae03:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5cae0a:	e8 3b d6 07 00       	call   64844a
  5cae0f:	83 85 68 fe ff ff 01 	add    DWORD PTR [rbp-0x198],0x1
  5cae16:	48 8b 85 c0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x340]
  5cae1d:	48 05 c8 68 00 00    	add    rax,0x68c8
  5cae23:	48 89 c7             	mov    rdi,rax
  5cae26:	e8 57 21 f6 ff       	call   52cf82
  5cae2b:	3b 85 68 fe ff ff    	cmp    eax,DWORD PTR [rbp-0x198]
  5cae31:	0f 9f c0             	setg   al
  5cae34:	84 c0                	test   al,al
  5cae36:	0f 85 10 fe ff ff    	jne    5cac4c
