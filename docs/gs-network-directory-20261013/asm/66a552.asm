
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066a552:
  66a552:	55                   	push   rbp
  66a553:	48 89 e5             	mov    rbp,rsp
  66a556:	53                   	push   rbx
  66a557:	48 83 ec 38          	sub    rsp,0x38
  66a55b:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  66a55f:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  66a562:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  66a566:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  66a569:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  66a56d:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66a571:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  66a575:	7e 6e                	jle    66a5e5
  66a577:	81 7d d4 07 07 00 00 	cmp    DWORD PTR [rbp-0x2c],0x707
  66a57e:	7f 68                	jg     66a5e8
  66a580:	48 8b 05 41 3f 82 01 	mov    rax,QWORD PTR [rip+0x1823f41]        # 1e8e4c8
  66a587:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a58e:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66a591:	89 d6                	mov    esi,edx
  66a593:	48 89 c7             	mov    rdi,rax
  66a596:	e8 a1 a9 e6 ff       	call   4d4f3c
  66a59b:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66a59f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66a5a3:	8b 80 78 01 00 00    	mov    eax,DWORD PTR [rax+0x178]
  66a5a9:	85 c0                	test   eax,eax
  66a5ab:	74 3e                	je     66a5eb
  66a5ad:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66a5b1:	8b 48 05             	mov    ecx,DWORD PTR [rax+0x5]
  66a5b4:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66a5b8:	8b 50 01             	mov    edx,DWORD PTR [rax+0x1]
  66a5bb:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66a5bf:	48 8d 98 a8 75 08 00 	lea    rbx,[rax+0x875a8]
  66a5c6:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  66a5c9:	41 89 c9             	mov    r9d,ecx
  66a5cc:	41 b8 00 00 00 00    	mov    r8d,0x0
  66a5d2:	89 d1                	mov    ecx,edx
  66a5d4:	89 c2                	mov    edx,eax
  66a5d6:	be 00 00 00 00       	mov    esi,0x0
  66a5db:	48 89 df             	mov    rdi,rbx
  66a5de:	e8 41 5a 40 00       	call   a70024
  66a5e3:	eb 07                	jmp    66a5ec
  66a5e5:	90                   	nop
  66a5e6:	eb 04                	jmp    66a5ec
  66a5e8:	90                   	nop
  66a5e9:	eb 01                	jmp    66a5ec
  66a5eb:	90                   	nop
  66a5ec:	48 83 c4 38          	add    rsp,0x38
  66a5f0:	5b                   	pop    rbx
  66a5f1:	c9                   	leave
  66a5f2:	c3                   	ret
