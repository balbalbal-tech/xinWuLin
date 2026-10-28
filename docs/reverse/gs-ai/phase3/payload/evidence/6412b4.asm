
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006412b4:
  6412b4:	55                   	push   rbp
  6412b5:	48 89 e5             	mov    rbp,rsp
  6412b8:	48 83 ec 40          	sub    rsp,0x40
  6412bc:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6412c0:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  6412c3:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  6412c6:	48 89 4d d8          	mov    QWORD PTR [rbp-0x28],rcx
  6412ca:	4c 89 45 d0          	mov    QWORD PTR [rbp-0x30],r8
  6412ce:	44 89 4d cc          	mov    DWORD PTR [rbp-0x34],r9d
  6412d2:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  6412d6:	75 14                	jne    6412ec
  6412d8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6412dc:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6412df:	89 10                	mov    DWORD PTR [rax],edx
  6412e1:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6412e5:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6412e8:	89 10                	mov    DWORD PTR [rax],edx
  6412ea:	eb 64                	jmp    641350
  6412ec:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6412ef:	89 c2                	mov    edx,eax
  6412f1:	d1 fa                	sar    edx,1
  6412f3:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6412f6:	29 d0                	sub    eax,edx
  6412f8:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  6412fb:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6412fe:	89 c2                	mov    edx,eax
  641300:	d1 fa                	sar    edx,1
  641302:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  641305:	29 d0                	sub    eax,edx
  641307:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  64130a:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  64130d:	89 c7                	mov    edi,eax
  64130f:	e8 b2 15 92 00       	call   f628c6
  641314:	89 c2                	mov    edx,eax
  641316:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64131a:	89 10                	mov    DWORD PTR [rax],edx
  64131c:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  64131f:	89 c7                	mov    edi,eax
  641321:	e8 a0 15 92 00       	call   f628c6
  641326:	89 c2                	mov    edx,eax
  641328:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  64132c:	89 10                	mov    DWORD PTR [rax],edx
  64132e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  641332:	8b 00                	mov    eax,DWORD PTR [rax]
  641334:	89 c2                	mov    edx,eax
  641336:	03 55 f8             	add    edx,DWORD PTR [rbp-0x8]
  641339:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64133d:	89 10                	mov    DWORD PTR [rax],edx
  64133f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  641343:	8b 00                	mov    eax,DWORD PTR [rax]
  641345:	89 c2                	mov    edx,eax
  641347:	03 55 fc             	add    edx,DWORD PTR [rbp-0x4]
  64134a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  64134e:	89 10                	mov    DWORD PTR [rax],edx
  641350:	c9                   	leave
  641351:	c3                   	ret
