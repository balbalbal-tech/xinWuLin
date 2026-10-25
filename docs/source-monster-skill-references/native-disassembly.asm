# npc-table-open

hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005f6f54:
  5f6f54:	48 8b 85 30 fa ff ff 	mov    rax,QWORD PTR [rbp-0x5d0]
  5f6f5b:	ba 00 00 00 00       	mov    edx,0x0
  5f6f60:	be 00 00 00 00       	mov    esi,0x0
  5f6f65:	48 89 c7             	mov    rdi,rax
  5f6f68:	e8 67 31 96 00       	call   f5a0d4
  5f6f6d:	48 89 c2             	mov    rdx,rax
  5f6f70:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f6f77:	48 89 d6             	mov    rsi,rdx
  5f6f7a:	48 89 c7             	mov    rdi,rax
  5f6f7d:	e8 4c 3b ec ff       	call   4baace

# four-slot-producer

hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005f76a8:
  5f76a8:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  5f76af:	e9 0c 01 00 00       	jmp    5f77c0
  5f76b4:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f76bb:	48 89 c7             	mov    rdi,rax
  5f76be:	e8 83 34 ec ff       	call   4bab46
  5f76c3:	48 89 c3             	mov    rbx,rax
  5f76c6:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  5f76c9:	48 83 c0 50          	add    rax,0x50
  5f76cd:	4c 8b 08             	mov    r9,QWORD PTR [rax]
  5f76d0:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5f76d3:	89 d0                	mov    eax,edx
  5f76d5:	01 c0                	add    eax,eax
  5f76d7:	01 d0                	add    eax,edx
  5f76d9:	8d 50 1a             	lea    edx,[rax+0x1a]
  5f76dc:	48 8d 8d d8 fc ff ff 	lea    rcx,[rbp-0x328]
  5f76e3:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5f76e6:	49 89 c8             	mov    r8,rcx
  5f76e9:	b9 00 00 00 00       	mov    ecx,0x0
  5f76ee:	89 c6                	mov    esi,eax
  5f76f0:	48 89 df             	mov    rdi,rbx
  5f76f3:	41 ff d1             	call   r9
  5f76f6:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5f76f9:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f76ff:	48 63 d2             	movsxd rdx,edx
  5f7702:	48 83 c2 40          	add    rdx,0x40
  5f7706:	66 89 84 55 40 fa ff 	mov    WORD PTR [rbp+rdx*2-0x5c0],ax
  5f770d:	ff 
  5f770e:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7715:	48 89 c7             	mov    rdi,rax
  5f7718:	e8 29 34 ec ff       	call   4bab46
  5f771d:	48 89 c3             	mov    rbx,rax
  5f7720:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  5f7723:	48 83 c0 50          	add    rax,0x50
  5f7727:	4c 8b 08             	mov    r9,QWORD PTR [rax]
  5f772a:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5f772d:	89 d0                	mov    eax,edx
  5f772f:	01 c0                	add    eax,eax
  5f7731:	01 d0                	add    eax,edx
  5f7733:	8d 50 1b             	lea    edx,[rax+0x1b]
  5f7736:	48 8d 8d d8 fc ff ff 	lea    rcx,[rbp-0x328]
  5f773d:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5f7740:	49 89 c8             	mov    r8,rcx
  5f7743:	b9 00 00 00 00       	mov    ecx,0x0
  5f7748:	89 c6                	mov    esi,eax
  5f774a:	48 89 df             	mov    rdi,rbx
  5f774d:	41 ff d1             	call   r9
  5f7750:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5f7753:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f7759:	48 63 d2             	movsxd rdx,edx
  5f775c:	48 83 c2 40          	add    rdx,0x40
  5f7760:	66 89 84 55 48 fa ff 	mov    WORD PTR [rbp+rdx*2-0x5b8],ax
  5f7767:	ff 
  5f7768:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f776f:	48 89 c7             	mov    rdi,rax
  5f7772:	e8 cf 33 ec ff       	call   4bab46
  5f7777:	48 89 c3             	mov    rbx,rax
  5f777a:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  5f777d:	48 83 c0 50          	add    rax,0x50
  5f7781:	4c 8b 08             	mov    r9,QWORD PTR [rax]
  5f7784:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5f7787:	89 d0                	mov    eax,edx
  5f7789:	01 c0                	add    eax,eax
  5f778b:	01 d0                	add    eax,edx
  5f778d:	8d 50 1c             	lea    edx,[rax+0x1c]
  5f7790:	48 8d 8d d8 fc ff ff 	lea    rcx,[rbp-0x328]
  5f7797:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5f779a:	49 89 c8             	mov    r8,rcx
  5f779d:	b9 00 00 00 00       	mov    ecx,0x0
  5f77a2:	89 c6                	mov    esi,eax
  5f77a4:	48 89 df             	mov    rdi,rbx
  5f77a7:	41 ff d1             	call   r9
  5f77aa:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5f77ad:	8b 95 d8 fc ff ff    	mov    edx,DWORD PTR [rbp-0x328]
  5f77b3:	48 98                	cdqe
  5f77b5:	88 94 05 d0 fa ff ff 	mov    BYTE PTR [rbp+rax*1-0x530],dl
  5f77bc:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  5f77c0:	83 7d ec 03          	cmp    DWORD PTR [rbp-0x14],0x3
  5f77c4:	0f 9e c0             	setle  al
  5f77c7:	84 c0                	test   al,al
  5f77c9:	0f 85 e5 fe ff ff    	jne    5f76b4

# tab-open

hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5a0d4:
  f5a0d4:	55                   	push   rbp
  f5a0d5:	48 89 e5             	mov    rbp,rsp
  f5a0d8:	48 83 ec 30          	sub    rsp,0x30
  f5a0dc:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f5a0e0:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  f5a0e3:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  f5a0e6:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  f5a0ed:	00 
  f5a0ee:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  f5a0f1:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  f5a0f4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f5a0f8:	89 ce                	mov    esi,ecx
  f5a0fa:	48 89 c7             	mov    rdi,rax
  f5a0fd:	e8 85 b9 ff ff       	call   f55a87
  f5a102:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f5a106:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  f5a10d:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f5a112:	0f 84 bf 00 00 00    	je     f5a1d7
  f5a118:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  f5a11c:	0f 85 8a 00 00 00    	jne    f5a1ac
  f5a122:	e8 57 02 00 00       	call   f5a37e
  f5a127:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f5a12b:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  f5a130:	0f 95 c0             	setne  al
  f5a133:	84 c0                	test   al,al
  f5a135:	0f 84 9c 00 00 00    	je     f5a1d7
  f5a13b:	e8 a6 bf 01 00       	call   f760e6
  f5a140:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f5a144:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f5a149:	74 1e                	je     f5a169
  f5a14b:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f5a14f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5a153:	48 89 d6             	mov    rsi,rdx
  f5a156:	48 89 c7             	mov    rdi,rax
  f5a159:	e8 c6 bf 01 00       	call   f76124
  f5a15e:	85 c0                	test   eax,eax
  f5a160:	74 07                	je     f5a169
  f5a162:	b8 01 00 00 00       	mov    eax,0x1
  f5a167:	eb 05                	jmp    f5a16e
  f5a169:	b8 00 00 00 00       	mov    eax,0x0
  f5a16e:	84 c0                	test   al,al
  f5a170:	74 1d                	je     f5a18f
  f5a172:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f5a176:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  f5a17a:	ba 01 00 00 00       	mov    edx,0x1
  f5a17f:	48 89 ce             	mov    rsi,rcx
  f5a182:	48 89 c7             	mov    rdi,rax
  f5a185:	e8 0a 02 00 00       	call   f5a394
  f5a18a:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  f5a18d:	eb 48                	jmp    f5a1d7
  f5a18f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f5a193:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  f5a197:	ba 00 00 00 00       	mov    edx,0x0
  f5a19c:	48 89 ce             	mov    rsi,rcx
  f5a19f:	48 89 c7             	mov    rdi,rax
  f5a1a2:	e8 ed 01 00 00       	call   f5a394
  f5a1a7:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  f5a1aa:	eb 2b                	jmp    f5a1d7
  f5a1ac:	e8 01 20 00 00       	call   f5c1b2
  f5a1b1:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f5a1b5:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  f5a1ba:	0f 95 c0             	setne  al
  f5a1bd:	84 c0                	test   al,al
  f5a1bf:	74 16                	je     f5a1d7
  f5a1c1:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f5a1c5:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f5a1c9:	48 89 d6             	mov    rsi,rdx
  f5a1cc:	48 89 c7             	mov    rdi,rax
  f5a1cf:	e8 f4 1f 00 00       	call   f5c1c8
  f5a1d4:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  f5a1d7:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  f5a1db:	75 26                	jne    f5a203
  f5a1dd:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  f5a1e2:	74 1f                	je     f5a203
  f5a1e4:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f5a1e8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5a1eb:	48 83 c0 08          	add    rax,0x8
  f5a1ef:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5a1f2:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f5a1f6:	48 89 d7             	mov    rdi,rdx
  f5a1f9:	ff d0                	call   rax
  f5a1fb:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  f5a202:	00 
  f5a203:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f5a208:	74 1f                	je     f5a229
  f5a20a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5a20e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5a211:	48 83 c0 60          	add    rax,0x60
  f5a215:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5a218:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f5a21c:	48 89 d7             	mov    rdi,rdx
  f5a21f:	ff d0                	call   rax
  f5a221:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  f5a228:	00 
  f5a229:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f5a22d:	c9                   	leave
  f5a22e:	c3                   	ret

# tab-recycle

hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5a37e:
  f5a37e:	55                   	push   rbp
  f5a37f:	48 89 e5             	mov    rbp,rsp
  f5a382:	48 8b 05 3f 0a f3 00 	mov    rax,QWORD PTR [rip+0xf30a3f]        # 1e8adc8
  f5a389:	48 89 c7             	mov    rdi,rax
  f5a38c:	e8 47 1a 00 00       	call   f5bdd8
  f5a391:	c9                   	leave
  f5a392:	c3                   	ret

# tab-allocate

hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5bdd8:
  f5bdd8:	55                   	push   rbp
  f5bdd9:	48 89 e5             	mov    rbp,rsp
  f5bddc:	41 55                	push   r13
  f5bdde:	41 54                	push   r12
  f5bde0:	53                   	push   rbx
  f5bde1:	48 83 ec 28          	sub    rsp,0x28
  f5bde5:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  f5bde9:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  f5bdf0:	00 
  f5bdf1:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  f5bdf8:	eb 3c                	jmp    f5be36
  f5bdfa:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  f5bdfd:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f5be01:	48 63 d2             	movsxd rdx,edx
  f5be04:	48 8b 04 d0          	mov    rax,QWORD PTR [rax+rdx*8]
  f5be08:	48 85 c0             	test   rax,rax
  f5be0b:	74 25                	je     f5be32
  f5be0d:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  f5be10:	48 98                	cdqe
  f5be12:	48 c1 e0 03          	shl    rax,0x3
  f5be16:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  f5be1a:	be 00 00 00 00       	mov    esi,0x0
  f5be1f:	48 89 c7             	mov    rdi,rax
  f5be22:	e8 14 7b c7 ff       	call   bd393b
  f5be27:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  f5be2b:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  f5be30:	75 11                	jne    f5be43
  f5be32:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  f5be36:	83 7d dc 01          	cmp    DWORD PTR [rbp-0x24],0x1
  f5be3a:	0f 9e c0             	setle  al
  f5be3d:	84 c0                	test   al,al
  f5be3f:	75 b9                	jne    f5bdfa
  f5be41:	eb 01                	jmp    f5be44
  f5be43:	90                   	nop
  f5be44:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  f5be49:	75 55                	jne    f5bea0
  f5be4b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f5be4f:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  f5be52:	85 c0                	test   eax,eax
  f5be54:	75 10                	jne    f5be66
  f5be56:	bf 28 00 00 00       	mov    edi,0x28
  f5be5b:	e8 a0 8c 3f 00       	call   1354b00
  f5be60:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  f5be64:	eb 3a                	jmp    f5bea0
  f5be66:	bf 28 00 00 00       	mov    edi,0x28
  f5be6b:	e8 90 91 3f 00       	call   1355000
  f5be70:	48 89 c3             	mov    rbx,rax
  f5be73:	48 89 d8             	mov    rax,rbx
  f5be76:	48 89 c7             	mov    rdi,rax
  f5be79:	e8 fc e3 ff ff       	call   f5a27a
  f5be7e:	eb 1c                	jmp    f5be9c
  f5be80:	41 89 d4             	mov    r12d,edx
  f5be83:	49 89 c5             	mov    r13,rax
  f5be86:	48 89 df             	mov    rdi,rbx
  f5be89:	e8 32 85 3f 00       	call   13543c0
  f5be8e:	4c 89 e8             	mov    rax,r13
  f5be91:	49 63 d4             	movsxd rdx,r12d
  f5be94:	48 89 c7             	mov    rdi,rax
  f5be97:	e8 8c f9 4e ff       	call   44b828
  f5be9c:	48 89 5d d0          	mov    QWORD PTR [rbp-0x30],rbx
  f5bea0:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f5bea4:	48 83 c4 28          	add    rsp,0x28
  f5bea8:	5b                   	pop    rbx
  f5bea9:	41 5c                	pop    r12
  f5beab:	41 5d                	pop    r13
  f5bead:	c9                   	leave
  f5beae:	c3                   	ret

# tab-constructor

hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5a27a:
  f5a27a:	55                   	push   rbp
  f5a27b:	48 89 e5             	mov    rbp,rsp
  f5a27e:	48 83 ec 10          	sub    rsp,0x10
  f5a282:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f5a286:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5a28a:	48 89 c7             	mov    rdi,rax
  f5a28d:	e8 ea 1a 00 00       	call   f5bd7c
  f5a292:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5a296:	48 8b 15 4b 26 f3 00 	mov    rdx,QWORD PTR [rip+0xf3264b]        # 1e8c8e8
  f5a29d:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  f5a2a1:	48 89 10             	mov    QWORD PTR [rax],rdx
  f5a2a4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5a2a8:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  f5a2af:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5a2b3:	c7 40 0c 00 00 00 00 	mov    DWORD PTR [rax+0xc],0x0
  f5a2ba:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5a2be:	48 c7 40 10 00 00 00 	mov    QWORD PTR [rax+0x10],0x0
  f5a2c5:	00 
  f5a2c6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5a2ca:	c7 40 18 00 00 00 00 	mov    DWORD PTR [rax+0x18],0x0
  f5a2d1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5a2d5:	48 c7 40 20 00 00 00 	mov    QWORD PTR [rax+0x20],0x0
  f5a2dc:	00 
  f5a2dd:	c9                   	leave
  f5a2de:	c3                   	ret

# tab-integer

hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5afd8:
  f5afd8:	55                   	push   rbp
  f5afd9:	48 89 e5             	mov    rbp,rsp
  f5afdc:	53                   	push   rbx
  f5afdd:	48 83 ec 58          	sub    rsp,0x58
  f5afe1:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  f5afe5:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  f5afe8:	89 55 b0             	mov    DWORD PTR [rbp-0x50],edx
  f5afeb:	89 4d ac             	mov    DWORD PTR [rbp-0x54],ecx
  f5afee:	4c 89 45 a0          	mov    QWORD PTR [rbp-0x60],r8
  f5aff2:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  f5aff9:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  f5affc:	8d 70 ff             	lea    esi,[rax-0x1]
  f5afff:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  f5b002:	8d 58 ff             	lea    ebx,[rax-0x1]
  f5b005:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  f5b009:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5b00d:	41 b8 20 00 00 00    	mov    r8d,0x20
  f5b013:	48 89 d1             	mov    rcx,rdx
  f5b016:	89 f2                	mov    edx,esi
  f5b018:	89 de                	mov    esi,ebx
  f5b01a:	48 89 c7             	mov    rdi,rax
  f5b01d:	e8 ce 06 00 00       	call   f5b6f0
  f5b022:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f5b025:	83 7d ec 01          	cmp    DWORD PTR [rbp-0x14],0x1
  f5b029:	75 14                	jne    f5b03f
  f5b02b:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  f5b02f:	48 89 c7             	mov    rdi,rax
  f5b032:	e8 61 02 4f ff       	call   44b298
  f5b037:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  f5b03b:	89 02                	mov    DWORD PTR [rdx],eax
  f5b03d:	eb 09                	jmp    f5b048
  f5b03f:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  f5b043:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  f5b046:	89 10                	mov    DWORD PTR [rax],edx
  f5b048:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f5b04b:	48 83 c4 58          	add    rsp,0x58
  f5b04f:	5b                   	pop    rbx
  f5b050:	c9                   	leave
  f5b051:	c3                   	ret

# tab-copy

hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5b6f0:
  f5b6f0:	55                   	push   rbp
  f5b6f1:	48 89 e5             	mov    rbp,rsp
  f5b6f4:	48 83 ec 30          	sub    rsp,0x30
  f5b6f8:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f5b6fc:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  f5b6ff:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  f5b702:	48 89 4d d8          	mov    QWORD PTR [rbp-0x28],rcx
  f5b706:	44 89 45 d4          	mov    DWORD PTR [rbp-0x2c],r8d
  f5b70a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5b70e:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f5b711:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  f5b714:	7e 18                	jle    f5b72e
  f5b716:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5b71a:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  f5b71d:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  f5b720:	7e 0c                	jle    f5b72e
  f5b722:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  f5b726:	78 06                	js     f5b72e
  f5b728:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  f5b72c:	79 0a                	jns    f5b738
  f5b72e:	b8 00 00 00 00       	mov    eax,0x0
  f5b733:	e9 b9 00 00 00       	jmp    f5b7f1
  f5b738:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5b73c:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f5b740:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f5b744:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5b748:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f5b74c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f5b750:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5b754:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  f5b757:	0f af 45 e4          	imul   eax,DWORD PTR [rbp-0x1c]
  f5b75b:	03 45 e0             	add    eax,DWORD PTR [rbp-0x20]
  f5b75e:	48 98                	cdqe
  f5b760:	48 c1 e0 03          	shl    rax,0x3
  f5b764:	48 01 45 f8          	add    QWORD PTR [rbp-0x8],rax
  f5b768:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5b76c:	8b 00                	mov    eax,DWORD PTR [rax]
  f5b76e:	89 c0                	mov    eax,eax
  f5b770:	48 01 45 f0          	add    QWORD PTR [rbp-0x10],rax
  f5b774:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5b778:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  f5b77b:	85 c0                	test   eax,eax
  f5b77d:	75 0e                	jne    f5b78d
  f5b77f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f5b783:	c6 00 00             	mov    BYTE PTR [rax],0x0
  f5b786:	b8 ff ff ff ff       	mov    eax,0xffffffff
  f5b78b:	eb 64                	jmp    f5b7f1
  f5b78d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5b791:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  f5b794:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  f5b797:	73 2e                	jae    f5b7c7
  f5b799:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5b79d:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  f5b7a0:	89 c2                	mov    edx,eax
  f5b7a2:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  f5b7a6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f5b7aa:	48 89 ce             	mov    rsi,rcx
  f5b7ad:	48 89 c7             	mov    rdi,rax
  f5b7b0:	e8 13 08 4f ff       	call   44bfc8
  f5b7b5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5b7b9:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  f5b7bc:	89 c0                	mov    eax,eax
  f5b7be:	48 03 45 d8          	add    rax,QWORD PTR [rbp-0x28]
  f5b7c2:	c6 00 00             	mov    BYTE PTR [rax],0x0
  f5b7c5:	eb 25                	jmp    f5b7ec
  f5b7c7:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  f5b7ca:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  f5b7ce:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f5b7d2:	48 89 ce             	mov    rsi,rcx
  f5b7d5:	48 89 c7             	mov    rdi,rax
  f5b7d8:	e8 eb 07 4f ff       	call   44bfc8
  f5b7dd:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  f5b7e0:	83 e8 01             	sub    eax,0x1
  f5b7e3:	89 c0                	mov    eax,eax
  f5b7e5:	48 03 45 d8          	add    rax,QWORD PTR [rbp-0x28]
  f5b7e9:	c6 00 00             	mov    BYTE PTR [rax],0x0
  f5b7ec:	b8 01 00 00 00       	mov    eax,0x1
  f5b7f1:	c9                   	leave
  f5b7f2:	c3                   	ret
