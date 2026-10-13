
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000669520:
  669520:	55                   	push   rbp
  669521:	48 89 e5             	mov    rbp,rsp
  669524:	53                   	push   rbx
  669525:	48 83 ec 38          	sub    rsp,0x38
  669529:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  66952d:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  669530:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  669534:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  669537:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  66953b:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66953f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  669543:	0f b6 40 03          	movzx  eax,BYTE PTR [rax+0x3]
  669547:	0f be d8             	movsx  ebx,al
  66954a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66954e:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  669552:	0f be c8             	movsx  ecx,al
  669555:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  669559:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  66955d:	0f be d0             	movsx  edx,al
  669560:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  669563:	41 89 d8             	mov    r8d,ebx
  669566:	89 c6                	mov    esi,eax
  669568:	48 8b 05 59 4f 82 01 	mov    rax,QWORD PTR [rip+0x1824f59]        # 1e8e4c8
  66956f:	48 8d b8 18 cd 12 00 	lea    rdi,[rax+0x12cd18]
  669576:	e8 0f 51 16 00       	call   7ce68a
  66957b:	48 83 c4 38          	add    rsp,0x38
  66957f:	5b                   	pop    rbx
  669580:	c9                   	leave
  669581:	c3                   	ret
