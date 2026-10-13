
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066a12c:
  66a12c:	55                   	push   rbp
  66a12d:	48 89 e5             	mov    rbp,rsp
  66a130:	53                   	push   rbx
  66a131:	48 83 ec 48          	sub    rsp,0x48
  66a135:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  66a139:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  66a13c:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  66a140:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  66a143:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  66a147:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  66a14b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66a14f:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  66a152:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  66a155:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66a159:	8b 40 05             	mov    eax,DWORD PTR [rax+0x5]
  66a15c:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  66a15f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66a163:	8b 40 09             	mov    eax,DWORD PTR [rax+0x9]
  66a166:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  66a169:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  66a16c:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  66a16f:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  66a172:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  66a175:	89 de                	mov    esi,ebx
  66a177:	89 c7                	mov    edi,eax
  66a179:	e8 0a c4 78 00       	call   df6588
  66a17e:	48 83 c4 48          	add    rsp,0x48
  66a182:	5b                   	pop    rbx
  66a183:	c9                   	leave
  66a184:	c3                   	ret
