
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005c115e:
  5c115e:	55                   	push   rbp
  5c115f:	48 89 e5             	mov    rbp,rsp
  5c1162:	48 83 ec 10          	sub    rsp,0x10
  5c1166:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5c116a:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  5c116d:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  5c1170:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5c1174:	48 8d 90 d8 14 00 00 	lea    rdx,[rax+0x14d8]
  5c117b:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  5c117e:	89 c6                	mov    esi,eax
  5c1180:	48 89 d7             	mov    rdi,rdx
  5c1183:	e8 66 c4 fa ff       	call   56d5ee
  5c1188:	85 c0                	test   eax,eax
  5c118a:	74 2f                	je     5c11bb
  5c118c:	83 7d f0 00          	cmp    DWORD PTR [rbp-0x10],0x0
  5c1190:	7e 29                	jle    5c11bb
  5c1192:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5c1196:	48 8d 88 d8 14 00 00 	lea    rcx,[rax+0x14d8]
  5c119d:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  5c11a0:	ba 01 00 00 00       	mov    edx,0x1
  5c11a5:	89 c6                	mov    esi,eax
  5c11a7:	48 89 cf             	mov    rdi,rcx
  5c11aa:	e8 37 13 f3 ff       	call   4f24e6
  5c11af:	3b 45 f0             	cmp    eax,DWORD PTR [rbp-0x10]
  5c11b2:	7c 07                	jl     5c11bb
  5c11b4:	b8 01 00 00 00       	mov    eax,0x1
  5c11b9:	eb 05                	jmp    5c11c0
  5c11bb:	b8 00 00 00 00       	mov    eax,0x0
  5c11c0:	84 c0                	test   al,al
  5c11c2:	74 26                	je     5c11ea
  5c11c4:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  5c11c7:	89 c2                	mov    edx,eax
  5c11c9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5c11cd:	66 89 90 90 13 00 00 	mov    WORD PTR [rax+0x1390],dx
  5c11d4:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  5c11d7:	89 c2                	mov    edx,eax
  5c11d9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5c11dd:	88 90 92 13 00 00    	mov    BYTE PTR [rax+0x1392],dl
  5c11e3:	b8 01 00 00 00       	mov    eax,0x1
  5c11e8:	eb 05                	jmp    5c11ef
  5c11ea:	b8 00 00 00 00       	mov    eax,0x0
  5c11ef:	c9                   	leave
  5c11f0:	c3                   	ret
