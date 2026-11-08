Static disassembly from verified derived ELF; nearest-symbol annotations removed.

  6dcf58:	55                   	push   rbp
  6dcf59:	48 89 e5             	mov    rbp,rsp
  6dcf5c:	53                   	push   rbx
  6dcf5d:	48 83 ec 38          	sub    rsp,0x38
  6dcf61:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  6dcf65:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  6dcf69:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6dcf6d:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6dcf70:	3d d1 07 00 00       	cmp    eax,0x7d1
  6dcf75:	0f 84 cb 00 00 00    	je     6dd046
  6dcf7b:	3d d1 07 00 00       	cmp    eax,0x7d1
  6dcf80:	77 0c                	ja     6dcf8e
  6dcf82:	3d e9 03 00 00       	cmp    eax,0x3e9
  6dcf87:	74 20                	je     6dcfa9
  6dcf89:	e9 49 01 00 00       	jmp    6dd0d7
  6dcf8e:	3d d2 07 00 00       	cmp    eax,0x7d2
  6dcf93:	0f 84 fe 00 00 00    	je     6dd097
  6dcf99:	3d a1 0f 00 00       	cmp    eax,0xfa1
  6dcf9e:	0f 84 18 01 00 00    	je     6dd0bc
  6dcfa4:	e9 2e 01 00 00       	jmp    6dd0d7
  6dcfa9:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6dcfad:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  6dcfb0:	48 8b 05 11 15 7b 01 	mov    rax,QWORD PTR [rip+0x17b1511]        # 1e8e4c8
  6dcfb7:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6dcfbe:	89 d6                	mov    esi,edx
  6dcfc0:	48 89 c7             	mov    rdi,rax
  6dcfc3:	e8 66 e4 dd ff       	call   4bb42e
  6dcfc8:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  6dcfcc:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6dcfd0:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  6dcfd3:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  6dcfd6:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6dcfda:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6dcfdd:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  6dcfe0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6dcfe4:	48 89 c7             	mov    rdi,rax
  6dcfe7:	e8 de ce dd ff       	call   4b9eca
  6dcfec:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  6dcfef:	0f 94 c0             	sete   al
  6dcff2:	84 c0                	test   al,al
  6dcff4:	74 1f                	je     6dd015
  6dcff6:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6dcff9:	ba 01 00 00 00       	mov    edx,0x1
  6dcffe:	89 c6                	mov    esi,eax
  6dd000:	48 8b 05 c1 14 7b 01 	mov    rax,QWORD PTR [rip+0x17b14c1]        # 1e8e4c8
  6dd007:	48 8d 78 28          	lea    rdi,[rax+0x28]
  6dd00b:	e8 14 d3 de ff       	call   4ca324
  6dd010:	e9 c2 00 00 00       	jmp    6dd0d7
  6dd015:	48 8b 05 4c 0f 7b 01 	mov    rax,QWORD PTR [rip+0x17b0f4c]        # 1e8df68
  6dd01c:	48 89 c7             	mov    rdi,rax
  6dd01f:	e8 66 7a df ff       	call   4d4a8a
  6dd024:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6dd027:	89 d1                	mov    ecx,edx
  6dd029:	89 c2                	mov    edx,eax
  6dd02b:	48 8d 35 f6 2b cf 00 	lea    rsi,[rip+0xcf2bf6]        # 13cfc28
  6dd032:	bf 07 00 00 00       	mov    edi,0x7
  6dd037:	b8 00 00 00 00       	mov    eax,0x0
  6dd03c:	e8 5b 32 88 00       	call   f6029c
  6dd041:	e9 91 00 00 00       	jmp    6dd0d7
  6dd046:	48 8b 05 d3 f2 7a 01 	mov    rax,QWORD PTR [rip+0x17af2d3]        # 1e8c320
  6dd04d:	48 89 c7             	mov    rdi,rax
  6dd050:	e8 bd 53 e1 ff       	call   4f2412
  6dd055:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  6dd059:	8b 52 1c             	mov    edx,DWORD PTR [rdx+0x1c]
  6dd05c:	48 63 d2             	movsxd rdx,edx
  6dd05f:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  6dd066:	48 01 d0             	add    rax,rdx
  6dd069:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6dd06d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6dd071:	8b 00                	mov    eax,DWORD PTR [rax]
  6dd073:	83 f8 ff             	cmp    eax,0xffffffff
  6dd076:	74 5e                	je     6dd0d6
  6dd078:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6dd07c:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  6dd07f:	ba 01 00 00 00       	mov    edx,0x1
  6dd084:	89 c6                	mov    esi,eax
  6dd086:	48 8b 05 93 f2 7a 01 	mov    rax,QWORD PTR [rip+0x17af293]        # 1e8c320
  6dd08d:	48 89 c7             	mov    rdi,rax
  6dd090:	e8 8b 64 0d 00       	call   7b3520
  6dd095:	eb 40                	jmp    6dd0d7
  6dd097:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6dd09b:	8b 48 24             	mov    ecx,DWORD PTR [rax+0x24]
  6dd09e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6dd0a2:	8b 50 20             	mov    edx,DWORD PTR [rax+0x20]
  6dd0a5:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6dd0a9:	8b 58 1c             	mov    ebx,DWORD PTR [rax+0x1c]
  6dd0ac:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6dd0b0:	89 de                	mov    esi,ebx
  6dd0b2:	48 89 c7             	mov    rdi,rax
  6dd0b5:	e8 c6 01 00 00       	call   6dd280
  6dd0ba:	eb 1b                	jmp    6dd0d7
  6dd0bc:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6dd0c0:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  6dd0c3:	89 c6                	mov    esi,eax
  6dd0c5:	48 8b 05 34 0f 7b 01 	mov    rax,QWORD PTR [rip+0x17b0f34]        # 1e8e000
  6dd0cc:	48 89 c7             	mov    rdi,rax
  6dd0cf:	e8 9c 86 fb ff       	call   695770
  6dd0d4:	eb 01                	jmp    6dd0d7
  6dd0d6:	90                   	nop
  6dd0d7:	48 83 c4 38          	add    rsp,0x38
  6dd0db:	5b                   	pop    rbx
  6dd0dc:	c9                   	leave
  6dd0dd:	c3                   	ret
