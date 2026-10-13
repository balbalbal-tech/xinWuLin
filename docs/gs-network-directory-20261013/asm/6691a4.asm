
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006691a4:
  6691a4:	55                   	push   rbp
  6691a5:	48 89 e5             	mov    rbp,rsp
  6691a8:	48 83 ec 40          	sub    rsp,0x40
  6691ac:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6691b0:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  6691b3:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  6691b7:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  6691ba:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6691be:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6691c2:	48 8b 05 ff 52 82 01 	mov    rax,QWORD PTR [rip+0x18252ff]        # 1e8e4c8
  6691c9:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  6691d0:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6691d3:	89 d6                	mov    esi,edx
  6691d5:	48 89 c7             	mov    rdi,rax
  6691d8:	e8 5f bd e6 ff       	call   4d4f3c
  6691dd:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6691e1:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6691e6:	74 4f                	je     669237
  6691e8:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6691ec:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  6691f0:	0f b6 c0             	movzx  eax,al
  6691f3:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  6691f6:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6691f9:	89 c6                	mov    esi,eax
  6691fb:	48 8b 05 c6 52 82 01 	mov    rax,QWORD PTR [rip+0x18252c6]        # 1e8e4c8
  669202:	48 8d b8 68 ea 12 00 	lea    rdi,[rax+0x12ea68]
  669209:	e8 e0 16 5a 00       	call   c0a8ee
  66920e:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  669212:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  669217:	74 1e                	je     669237
  669219:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66921d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  669220:	48 83 c0 18          	add    rax,0x18
  669224:	48 8b 00             	mov    rax,QWORD PTR [rax]
  669227:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  66922b:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  66922f:	48 89 ce             	mov    rsi,rcx
  669232:	48 89 d7             	mov    rdi,rdx
  669235:	ff d0                	call   rax
  669237:	c9                   	leave
  669238:	c3                   	ret
