
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005f77cf:
  5f77cf:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f77d6:	48 89 c7             	mov    rdi,rax
  5f77d9:	e8 68 33 ec ff       	call   4bab46
  5f77de:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f77e1:	48 83 c2 38          	add    rdx,0x38
  5f77e5:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f77e8:	48 8d 95 40 fa ff ff 	lea    rdx,[rbp-0x5c0]
  5f77ef:	48 81 c2 94 00 00 00 	add    rdx,0x94
  5f77f6:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f77f9:	41 b9 50 00 00 00    	mov    r9d,0x50
  5f77ff:	49 89 d0             	mov    r8,rdx
  5f7802:	48 8d 0d 0f 22 da 00 	lea    rcx,[rip+0xda220f]        # 1399a18
  5f7809:	ba 26 00 00 00       	mov    edx,0x26
  5f780e:	48 89 c7             	mov    rdi,rax
  5f7811:	ff d3                	call   rbx
  5f7813:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f781a:	48 89 c7             	mov    rdi,rax
  5f781d:	e8 24 33 ec ff       	call   4bab46
  5f7822:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7825:	48 83 c2 38          	add    rdx,0x38
  5f7829:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f782c:	48 8d 95 b0 fb ff ff 	lea    rdx,[rbp-0x450]
  5f7833:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7836:	41 b9 80 00 00 00    	mov    r9d,0x80
  5f783c:	49 89 d0             	mov    r8,rdx
  5f783f:	48 8d 0d 1a 22 da 00 	lea    rcx,[rip+0xda221a]        # 1399a60
  5f7846:	ba 27 00 00 00       	mov    edx,0x27
  5f784b:	48 89 c7             	mov    rdi,rax
  5f784e:	ff d3                	call   rbx
  5f7850:	48 8d 85 b0 fb ff ff 	lea    rax,[rbp-0x450]
  5f7857:	48 89 c6             	mov    rsi,rax
  5f785a:	48 8b 05 87 51 89 01 	mov    rax,QWORD PTR [rip+0x1895187]        # 1e8c9e8
  5f7861:	48 89 c7             	mov    rdi,rax
  5f7864:	e8 d1 c1 eb ff       	call   4b3a3a
  5f7869:	89 85 24 fb ff ff    	mov    DWORD PTR [rbp-0x4dc],eax
