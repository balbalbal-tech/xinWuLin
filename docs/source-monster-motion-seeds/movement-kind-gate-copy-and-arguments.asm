
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005ad5a2:
  5ad5a2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad5a6:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ad5ac:	83 f8 05             	cmp    eax,0x5
  5ad5af:	0f 84 b0 00 00 00    	je     5ad665
  5ad5b5:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad5b9:	0f b6 40 5a          	movzx  eax,BYTE PTR [rax+0x5a]
  5ad5bd:	0f be d0             	movsx  edx,al
  5ad5c0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad5c4:	be 00 40 00 00       	mov    esi,0x4000
  5ad5c9:	48 89 c7             	mov    rdi,rax
  5ad5cc:	e8 c7 bd ff ff       	call   5a9398
  5ad5d1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad5d5:	0f b6 50 5a          	movzx  edx,BYTE PTR [rax+0x5a]
  5ad5d9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad5dd:	88 90 d0 00 00 00    	mov    BYTE PTR [rax+0xd0],dl
  5ad5e3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad5e7:	8b 40 5c             	mov    eax,DWORD PTR [rax+0x5c]
  5ad5ea:	89 c2                	mov    edx,eax
  5ad5ec:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad5f0:	66 89 90 d6 00 00 00 	mov    WORD PTR [rax+0xd6],dx
  5ad5f7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad5fb:	0f b6 50 4e          	movzx  edx,BYTE PTR [rax+0x4e]
  5ad5ff:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad603:	88 90 d5 00 00 00    	mov    BYTE PTR [rax+0xd5],dl
  5ad609:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad60d:	0f b6 80 d5 00 00 00 	movzx  eax,BYTE PTR [rax+0xd5]
  5ad614:	0f be c0             	movsx  eax,al
  5ad617:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad61b:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad622:	b9 00 00 00 00       	mov    ecx,0x0
  5ad627:	89 c2                	mov    edx,eax
  5ad629:	be 99 00 00 00       	mov    esi,0x99
  5ad62e:	48 89 df             	mov    rdi,rbx
  5ad631:	e8 aa d5 05 00       	call   60abe0
  5ad636:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad63a:	0f b6 80 d5 00 00 00 	movzx  eax,BYTE PTR [rax+0xd5]
  5ad641:	0f be c0             	movsx  eax,al
  5ad644:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad648:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad64f:	b9 00 00 00 00       	mov    ecx,0x0
  5ad654:	89 c2                	mov    edx,eax
  5ad656:	be 9a 00 00 00       	mov    esi,0x9a
  5ad65b:	48 89 df             	mov    rdi,rbx
  5ad65e:	e8 7d d5 05 00       	call   60abe0
  5ad663:	eb 58                	jmp    5ad6bd
  5ad665:	48 8b 05 5c 0e 8e 01 	mov    rax,QWORD PTR [rip+0x18e0e5c]        # 1e8e4c8
  5ad66c:	8b 80 f0 39 06 00    	mov    eax,DWORD PTR [rax+0x639f0]
  5ad672:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad676:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad67d:	b9 00 00 00 00       	mov    ecx,0x0
  5ad682:	89 c2                	mov    edx,eax
  5ad684:	be 99 00 00 00       	mov    esi,0x99
  5ad689:	48 89 df             	mov    rdi,rbx
  5ad68c:	e8 4f d5 05 00       	call   60abe0
  5ad691:	48 8b 05 30 0e 8e 01 	mov    rax,QWORD PTR [rip+0x18e0e30]        # 1e8e4c8
  5ad698:	8b 80 f4 39 06 00    	mov    eax,DWORD PTR [rax+0x639f4]
  5ad69e:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad6a2:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad6a9:	b9 00 00 00 00       	mov    ecx,0x0
  5ad6ae:	89 c2                	mov    edx,eax
  5ad6b0:	be 9a 00 00 00       	mov    esi,0x9a
  5ad6b5:	48 89 df             	mov    rdi,rbx
  5ad6b8:	e8 23 d5 05 00       	call   60abe0
