
missile-region-audit-20261108/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000668140:
  668140:	55                   	push   rbp
  668141:	48 89 e5             	mov    rbp,rsp
  668144:	53                   	push   rbx
  668145:	48 83 ec 48          	sub    rsp,0x48
  668149:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  66814d:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  668150:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  668154:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  668157:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  66815b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66815f:	48 8b 05 62 63 82 01 	mov    rax,QWORD PTR [rip+0x1826362]        # 1e8e4c8
  668166:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66816d:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  668170:	89 d6                	mov    esi,edx
  668172:	48 89 c7             	mov    rdi,rax
  668175:	e8 c2 cd e6 ff       	call   4d4f3c
  66817a:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66817e:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  668183:	74 4c                	je     6681d1
  668185:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  668189:	0f b7 40 05          	movzx  eax,WORD PTR [rax+0x5]
  66818d:	0f b7 d8             	movzx  ebx,ax
  668190:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  668194:	0f b6 40 04          	movzx  eax,BYTE PTR [rax+0x4]
  668198:	0f b6 c8             	movzx  ecx,al
  66819b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66819f:	8b 90 5c 03 00 00    	mov    edx,DWORD PTR [rax+0x35c]
  6681a5:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6681a8:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  6681af:	ff 
  6681b0:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  6681b7:	41 b9 02 00 00 00    	mov    r9d,0x2
  6681bd:	41 89 d8             	mov    r8d,ebx
  6681c0:	89 c6                	mov    esi,eax
  6681c2:	48 8b 05 e7 14 82 01 	mov    rax,QWORD PTR [rip+0x18214e7]        # 1e896b0
  6681c9:	48 89 c7             	mov    rdi,rax
  6681cc:	e8 71 4f 09 00       	call   6fd142
  6681d1:	48 83 c4 48          	add    rsp,0x48
  6681d5:	5b                   	pop    rbx
  6681d6:	c9                   	leave
  6681d7:	c3                   	ret
