
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066a4b0:
  66a4b0:	55                   	push   rbp
  66a4b1:	48 89 e5             	mov    rbp,rsp
  66a4b4:	53                   	push   rbx
  66a4b5:	48 83 ec 38          	sub    rsp,0x38
  66a4b9:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  66a4bd:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  66a4c0:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  66a4c4:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  66a4c7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  66a4cb:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66a4cf:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  66a4d3:	7e 6f                	jle    66a544
  66a4d5:	81 7d d4 07 07 00 00 	cmp    DWORD PTR [rbp-0x2c],0x707
  66a4dc:	7f 69                	jg     66a547
  66a4de:	48 8b 05 e3 3f 82 01 	mov    rax,QWORD PTR [rip+0x1823fe3]        # 1e8e4c8
  66a4e5:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a4ec:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66a4ef:	89 d6                	mov    esi,edx
  66a4f1:	48 89 c7             	mov    rdi,rax
  66a4f4:	e8 43 aa e6 ff       	call   4d4f3c
  66a4f9:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66a4fd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66a501:	8b 80 78 01 00 00    	mov    eax,DWORD PTR [rax+0x178]
  66a507:	85 c0                	test   eax,eax
  66a509:	74 3f                	je     66a54a
  66a50b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66a50f:	48 8d 48 0b          	lea    rcx,[rax+0xb]
  66a513:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66a517:	8b 50 05             	mov    edx,DWORD PTR [rax+0x5]
  66a51a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66a51e:	48 8d 98 a8 75 08 00 	lea    rbx,[rax+0x875a8]
  66a525:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  66a528:	41 b9 00 00 00 00    	mov    r9d,0x0
  66a52e:	49 89 c8             	mov    r8,rcx
  66a531:	89 d1                	mov    ecx,edx
  66a533:	89 c2                	mov    edx,eax
  66a535:	be 00 00 00 00       	mov    esi,0x0
  66a53a:	48 89 df             	mov    rdi,rbx
  66a53d:	e8 e2 5a 40 00       	call   a70024
  66a542:	eb 07                	jmp    66a54b
  66a544:	90                   	nop
  66a545:	eb 04                	jmp    66a54b
  66a547:	90                   	nop
  66a548:	eb 01                	jmp    66a54b
  66a54a:	90                   	nop
  66a54b:	48 83 c4 38          	add    rsp,0x38
  66a54f:	5b                   	pop    rbx
  66a550:	c9                   	leave
  66a551:	c3                   	ret
