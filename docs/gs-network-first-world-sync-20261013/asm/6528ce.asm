
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006528ce:
  6528ce:	55                   	push   rbp
  6528cf:	48 89 e5             	mov    rbp,rsp
  6528d2:	53                   	push   rbx
  6528d3:	48 83 ec 48          	sub    rsp,0x48
  6528d7:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  6528db:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  6528de:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  6528e5:	c6 45 c0 9d          	mov    BYTE PTR [rbp-0x40],0x9d
  6528e9:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6528ed:	48 8d 48 01          	lea    rcx,[rax+0x1]
  6528f1:	ba 20 00 00 00       	mov    edx,0x20
  6528f6:	48 8b 05 cb bb 83 01 	mov    rax,QWORD PTR [rip+0x183bbcb]        # 1e8e4c8
  6528fd:	48 8d b0 e9 2f 1a 00 	lea    rsi,[rax+0x1a2fe9]
  652904:	48 89 cf             	mov    rdi,rcx
  652907:	e8 fc 86 df ff       	call   44b008
  65290c:	c6 45 e0 00          	mov    BYTE PTR [rbp-0x20],0x0
  652910:	48 8b 05 b1 bb 83 01 	mov    rax,QWORD PTR [rip+0x183bbb1]        # 1e8e4c8
  652917:	8b 00                	mov    eax,DWORD PTR [rax]
  652919:	89 45 e1             	mov    DWORD PTR [rbp-0x1f],eax
  65291c:	48 8b 05 a5 bb 83 01 	mov    rax,QWORD PTR [rip+0x183bba5]        # 1e8e4c8
  652923:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  652926:	89 45 e5             	mov    DWORD PTR [rbp-0x1b],eax
  652929:	48 8b 05 98 bb 83 01 	mov    rax,QWORD PTR [rip+0x183bb98]        # 1e8e4c8
  652930:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  652937:	48 85 c0             	test   rax,rax
  65293a:	74 21                	je     65295d
  65293c:	48 8b 05 85 bb 83 01 	mov    rax,QWORD PTR [rip+0x183bb85]        # 1e8e4c8
  652943:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  65294a:	48 8d 5d c0          	lea    rbx,[rbp-0x40]
  65294e:	8b 4d b4             	mov    ecx,DWORD PTR [rbp-0x4c]
  652951:	ba 29 00 00 00       	mov    edx,0x29
  652956:	48 89 de             	mov    rsi,rbx
  652959:	89 cf                	mov    edi,ecx
  65295b:	ff d0                	call   rax
  65295d:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  652964:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  652967:	48 83 c4 48          	add    rsp,0x48
  65296b:	5b                   	pop    rbx
  65296c:	c9                   	leave
  65296d:	c3                   	ret
