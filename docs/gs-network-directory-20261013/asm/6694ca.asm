
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006694ca:
  6694ca:	55                   	push   rbp
  6694cb:	48 89 e5             	mov    rbp,rsp
  6694ce:	53                   	push   rbx
  6694cf:	48 83 ec 38          	sub    rsp,0x38
  6694d3:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6694d7:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  6694da:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  6694de:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  6694e1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6694e5:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6694e9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6694ed:	8b 58 09             	mov    ebx,DWORD PTR [rax+0x9]
  6694f0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6694f4:	8b 48 05             	mov    ecx,DWORD PTR [rax+0x5]
  6694f7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6694fb:	8b 50 01             	mov    edx,DWORD PTR [rax+0x1]
  6694fe:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  669501:	41 89 d8             	mov    r8d,ebx
  669504:	89 c6                	mov    esi,eax
  669506:	48 8b 05 bb 4f 82 01 	mov    rax,QWORD PTR [rip+0x1824fbb]        # 1e8e4c8
  66950d:	48 8d b8 18 cd 12 00 	lea    rdi,[rax+0x12cd18]
  669514:	e8 9f 4c 16 00       	call   7ce1b8
  669519:	48 83 c4 38          	add    rsp,0x38
  66951d:	5b                   	pop    rbx
  66951e:	c9                   	leave
  66951f:	c3                   	ret
