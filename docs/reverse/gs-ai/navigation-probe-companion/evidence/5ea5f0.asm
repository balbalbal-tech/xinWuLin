
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005ea5f0:
  5ea5f0:	55                   	push   rbp
  5ea5f1:	48 89 e5             	mov    rbp,rsp
  5ea5f4:	53                   	push   rbx
  5ea5f5:	48 89 7d f0          	mov    QWORD PTR [rbp-0x10],rdi
  5ea5f9:	89 75 ec             	mov    DWORD PTR [rbp-0x14],esi
  5ea5fc:	89 55 e8             	mov    DWORD PTR [rbp-0x18],edx
  5ea5ff:	89 4d e4             	mov    DWORD PTR [rbp-0x1c],ecx
  5ea602:	44 89 45 e0          	mov    DWORD PTR [rbp-0x20],r8d
  5ea606:	44 89 4d dc          	mov    DWORD PTR [rbp-0x24],r9d
  5ea60a:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea60d:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5ea610:	89 d1                	mov    ecx,edx
  5ea612:	29 c1                	sub    ecx,eax
  5ea614:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea617:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5ea61a:	89 d3                	mov    ebx,edx
  5ea61c:	29 c3                	sub    ebx,eax
  5ea61e:	89 d8                	mov    eax,ebx
  5ea620:	89 ca                	mov    edx,ecx
  5ea622:	0f af d0             	imul   edx,eax
  5ea625:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5ea628:	8b 4d e8             	mov    ecx,DWORD PTR [rbp-0x18]
  5ea62b:	89 cb                	mov    ebx,ecx
  5ea62d:	29 c3                	sub    ebx,eax
  5ea62f:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5ea632:	8b 4d e8             	mov    ecx,DWORD PTR [rbp-0x18]
  5ea635:	89 ce                	mov    esi,ecx
  5ea637:	29 c6                	sub    esi,eax
  5ea639:	89 f0                	mov    eax,esi
  5ea63b:	0f af c3             	imul   eax,ebx
  5ea63e:	01 c2                	add    edx,eax
  5ea640:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5ea643:	0f af 45 dc          	imul   eax,DWORD PTR [rbp-0x24]
  5ea647:	39 c2                	cmp    edx,eax
  5ea649:	0f 9d c0             	setge  al
  5ea64c:	0f b6 c0             	movzx  eax,al
  5ea64f:	5b                   	pop    rbx
  5ea650:	c9                   	leave
  5ea651:	c3                   	ret
