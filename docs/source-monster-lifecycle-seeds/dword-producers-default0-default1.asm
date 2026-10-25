
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005f72e1:
  5f72e1:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f72e8:	48 89 c7             	mov    rdi,rax
  5f72eb:	e8 56 38 ec ff       	call   4bab46
  5f72f0:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f72f3:	48 83 c2 50          	add    rdx,0x50
  5f72f7:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f72fa:	48 8d 95 40 fa ff ff 	lea    rdx,[rbp-0x5c0]
  5f7301:	48 83 c2 54          	add    rdx,0x54
  5f7305:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7308:	49 89 d0             	mov    r8,rdx
  5f730b:	b9 00 00 00 00       	mov    ecx,0x0
  5f7310:	ba 0a 00 00 00       	mov    edx,0xa
  5f7315:	48 89 c7             	mov    rdi,rax
  5f7318:	ff d3                	call   rbx


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005f7a2d:
  5f7a2d:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7a34:	48 89 c7             	mov    rdi,rax
  5f7a37:	e8 0a 31 ec ff       	call   4bab46
  5f7a3c:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7a3f:	48 83 c2 50          	add    rdx,0x50
  5f7a43:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f7a46:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f7a4d:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7a50:	49 89 d0             	mov    r8,rdx
  5f7a53:	b9 01 00 00 00       	mov    ecx,0x1
  5f7a58:	ba 2e 00 00 00       	mov    edx,0x2e
  5f7a5d:	48 89 c7             	mov    rdi,rax
  5f7a60:	ff d3                	call   rbx
  5f7a62:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f7a68:	89 85 30 fb ff ff    	mov    DWORD PTR [rbp-0x4d0],eax
