
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000054e090:
  54e090:	55                   	push   rbp
  54e091:	48 89 e5             	mov    rbp,rsp
  54e094:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  54e098:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  54e09b:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  54e09e:	83 e8 01             	sub    eax,0x1
  54e0a1:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  54e0a4:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  54e0a8:	79 07                	jns    54e0b1
  54e0aa:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  54e0b1:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  54e0b8:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  54e0bf:	e9 a4 00 00 00       	jmp    54e168
  54e0c4:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  54e0c8:	75 5a                	jne    54e124
  54e0ca:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  54e0cd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  54e0d1:	48 63 d2             	movsxd rdx,edx
  54e0d4:	48 81 c2 b0 00 00 00 	add    rdx,0xb0
  54e0db:	0f b7 44 50 06       	movzx  eax,WORD PTR [rax+rdx*2+0x6]
  54e0e0:	66 85 c0             	test   ax,ax
  54e0e3:	7e 7f                	jle    54e164
  54e0e5:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  54e0e8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  54e0ec:	48 63 d2             	movsxd rdx,edx
  54e0ef:	48 81 c2 b0 00 00 00 	add    rdx,0xb0
  54e0f6:	0f b7 54 50 06       	movzx  edx,WORD PTR [rax+rdx*2+0x6]
  54e0fb:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  54e0ff:	0f b7 80 64 01 00 00 	movzx  eax,WORD PTR [rax+0x164]
  54e106:	66 39 c2             	cmp    dx,ax
  54e109:	74 59                	je     54e164
  54e10b:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  54e10e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  54e112:	48 63 d2             	movsxd rdx,edx
  54e115:	48 81 c2 b0 00 00 00 	add    rdx,0xb0
  54e11c:	0f b7 44 50 06       	movzx  eax,WORD PTR [rax+rdx*2+0x6]
  54e121:	98                   	cwde
  54e122:	eb 58                	jmp    54e17c
  54e124:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  54e127:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  54e12b:	48 63 d2             	movsxd rdx,edx
  54e12e:	48 81 c2 b0 00 00 00 	add    rdx,0xb0
  54e135:	0f b7 44 50 06       	movzx  eax,WORD PTR [rax+rdx*2+0x6]
  54e13a:	66 85 c0             	test   ax,ax
  54e13d:	7e 25                	jle    54e164
  54e13f:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  54e142:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  54e145:	75 19                	jne    54e160
  54e147:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  54e14a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  54e14e:	48 63 d2             	movsxd rdx,edx
  54e151:	48 81 c2 b0 00 00 00 	add    rdx,0xb0
  54e158:	0f b7 44 50 06       	movzx  eax,WORD PTR [rax+rdx*2+0x6]
  54e15d:	98                   	cwde
  54e15e:	eb 1c                	jmp    54e17c
  54e160:	83 45 f8 01          	add    DWORD PTR [rbp-0x8],0x1
  54e164:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  54e168:	83 7d fc 07          	cmp    DWORD PTR [rbp-0x4],0x7
  54e16c:	0f 9e c0             	setle  al
  54e16f:	84 c0                	test   al,al
  54e171:	0f 85 4d ff ff ff    	jne    54e0c4
  54e177:	b8 00 00 00 00       	mov    eax,0x0
  54e17c:	c9                   	leave
  54e17d:	c3                   	ret
