
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066a1ea:
  66a1ea:	55                   	push   rbp
  66a1eb:	48 89 e5             	mov    rbp,rsp
  66a1ee:	48 83 ec 30          	sub    rsp,0x30
  66a1f2:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  66a1f6:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  66a1f9:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  66a1fd:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  66a200:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66a204:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  66a208:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66a20c:	8b 48 02             	mov    ecx,DWORD PTR [rax+0x2]
  66a20f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66a213:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  66a217:	0f b6 d0             	movzx  edx,al
  66a21a:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  66a21d:	89 c6                	mov    esi,eax
  66a21f:	48 8b 05 42 3d 82 01 	mov    rax,QWORD PTR [rip+0x1823d42]        # 1e8df68
  66a226:	48 89 c7             	mov    rdi,rax
  66a229:	e8 b2 83 00 00       	call   6725e0
  66a22e:	c9                   	leave
  66a22f:	c3                   	ret
