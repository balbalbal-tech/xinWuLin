
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066a014:
  66a014:	55                   	push   rbp
  66a015:	48 89 e5             	mov    rbp,rsp
  66a018:	48 83 ec 70          	sub    rsp,0x70
  66a01c:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  66a020:	89 75 a4             	mov    DWORD PTR [rbp-0x5c],esi
  66a023:	48 89 55 98          	mov    QWORD PTR [rbp-0x68],rdx
  66a027:	89 4d 94             	mov    DWORD PTR [rbp-0x6c],ecx
  66a02a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  66a02e:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66a032:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66a036:	8b 40 05             	mov    eax,DWORD PTR [rax+0x5]
  66a039:	89 45 f0             	mov    DWORD PTR [rbp-0x10],eax
  66a03c:	83 7d f0 07          	cmp    DWORD PTR [rbp-0x10],0x7
  66a040:	7f 6a                	jg     66a0ac
  66a042:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  66a049:	eb 3e                	jmp    66a089
  66a04b:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  66a04e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66a052:	48 63 d2             	movsxd rdx,edx
  66a055:	8b 44 d0 09          	mov    eax,DWORD PTR [rax+rdx*8+0x9]
  66a059:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  66a05c:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  66a05f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66a063:	48 63 d2             	movsxd rdx,edx
  66a066:	8b 44 d0 0d          	mov    eax,DWORD PTR [rax+rdx*8+0xd]
  66a06a:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  66a06d:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  66a070:	48 98                	cdqe
  66a072:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  66a075:	89 54 c5 b0          	mov    DWORD PTR [rbp+rax*8-0x50],edx
  66a079:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  66a07c:	48 98                	cdqe
  66a07e:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  66a081:	89 54 c5 b4          	mov    DWORD PTR [rbp+rax*8-0x4c],edx
  66a085:	83 45 f4 01          	add    DWORD PTR [rbp-0xc],0x1
  66a089:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  66a08c:	3b 45 f0             	cmp    eax,DWORD PTR [rbp-0x10]
  66a08f:	0f 9c c0             	setl   al
  66a092:	84 c0                	test   al,al
  66a094:	75 b5                	jne    66a04b
  66a096:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  66a099:	48 8d 4d b0          	lea    rcx,[rbp-0x50]
  66a09d:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  66a0a0:	48 89 ce             	mov    rsi,rcx
  66a0a3:	89 c7                	mov    edi,eax
  66a0a5:	e8 ce ba 78 00       	call   df5b78
  66a0aa:	eb 01                	jmp    66a0ad
  66a0ac:	90                   	nop
  66a0ad:	c9                   	leave
  66a0ae:	c3                   	ret
