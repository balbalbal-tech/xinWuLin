
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000077a2ec:
  77a2ec:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  77a2f0:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  77a2f4:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  77a2f7:	48 63 d2             	movsxd rdx,edx
  77a2fa:	48 c1 e2 04          	shl    rdx,0x4
  77a2fe:	48 01 d0             	add    rax,rdx
  77a301:	8b 00                	mov    eax,DWORD PTR [rax]
  77a303:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  77a306:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  77a30a:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  77a30e:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  77a311:	48 63 d2             	movsxd rdx,edx
  77a314:	48 c1 e2 04          	shl    rdx,0x4
  77a318:	48 01 d0             	add    rax,rdx
  77a31b:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  77a31e:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  77a321:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  77a325:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  77a329:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  77a32c:	48 63 d2             	movsxd rdx,edx
  77a32f:	48 c1 e2 04          	shl    rdx,0x4
  77a333:	48 01 d0             	add    rax,rdx
  77a336:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  77a339:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
