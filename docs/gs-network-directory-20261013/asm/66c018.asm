
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066c018:
  66c018:	55                   	push   rbp
  66c019:	48 89 e5             	mov    rbp,rsp
  66c01c:	53                   	push   rbx
  66c01d:	48 83 ec 38          	sub    rsp,0x38
  66c021:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  66c025:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  66c028:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  66c02c:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  66c02f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  66c033:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66c037:	48 8b 05 8a 24 82 01 	mov    rax,QWORD PTR [rip+0x182248a]        # 1e8e4c8
  66c03e:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66c045:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66c048:	89 d6                	mov    esi,edx
  66c04a:	48 89 c7             	mov    rdi,rax
  66c04d:	e8 ea 8e e6 ff       	call   4d4f3c
  66c052:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66c056:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  66c05b:	74 38                	je     66c095
  66c05d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66c061:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  66c065:	0f b6 c0             	movzx  eax,al
  66c068:	85 c0                	test   eax,eax
  66c06a:	75 29                	jne    66c095
  66c06c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66c070:	48 8d 50 06          	lea    rdx,[rax+0x6]
  66c074:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66c078:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  66c07b:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  66c07f:	48 8d 99 58 11 09 00 	lea    rbx,[rcx+0x91158]
  66c086:	b9 01 00 00 00       	mov    ecx,0x1
  66c08b:	89 c6                	mov    esi,eax
  66c08d:	48 89 df             	mov    rdi,rbx
  66c090:	e8 fb 03 52 00       	call   b8c490
  66c095:	48 83 c4 38          	add    rsp,0x38
  66c099:	5b                   	pop    rbx
  66c09a:	c9                   	leave
  66c09b:	c3                   	ret
