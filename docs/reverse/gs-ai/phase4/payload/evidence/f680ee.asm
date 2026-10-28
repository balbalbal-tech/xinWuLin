
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f680ee:
  f680ee:	55                   	push   rbp
  f680ef:	48 89 e5             	mov    rbp,rsp
  f680f2:	48 83 ec 30          	sub    rsp,0x30
  f680f6:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f680fa:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f680fe:	89 55 dc             	mov    DWORD PTR [rbp-0x24],edx
  f68101:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  f68105:	7e 0c                	jle    f68113
  f68107:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f6810b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f6810e:	48 85 c0             	test   rax,rax
  f68111:	75 07                	jne    f6811a
  f68113:	b8 00 00 00 00       	mov    eax,0x0
  f68118:	eb 69                	jmp    f68183
  f6811a:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f68121:	eb 4e                	jmp    f68171
  f68123:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f68126:	48 98                	cdqe
  f68128:	48 c1 e0 04          	shl    rax,0x4
  f6812c:	48 03 45 e0          	add    rax,QWORD PTR [rbp-0x20]
  f68130:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  f68134:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f68138:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f6813b:	ba 00 00 00 00       	mov    edx,0x0
  f68140:	48 89 ce             	mov    rsi,rcx
  f68143:	48 89 c7             	mov    rdi,rax
  f68146:	e8 ea d9 01 00       	call   f85b35
  f6814b:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f6814e:	48 98                	cdqe
  f68150:	48 c1 e0 04          	shl    rax,0x4
  f68154:	48 03 45 e0          	add    rax,QWORD PTR [rbp-0x20]
  f68158:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f6815b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f6815f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f68162:	48 89 d6             	mov    rsi,rdx
  f68165:	48 89 c7             	mov    rdi,rax
  f68168:	e8 b6 e0 01 00       	call   f86223
  f6816d:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f68171:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f68174:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  f68177:	0f 9c c0             	setl   al
  f6817a:	84 c0                	test   al,al
  f6817c:	75 a5                	jne    f68123
  f6817e:	b8 01 00 00 00       	mov    eax,0x1
  f68183:	c9                   	leave
  f68184:	c3                   	ret
