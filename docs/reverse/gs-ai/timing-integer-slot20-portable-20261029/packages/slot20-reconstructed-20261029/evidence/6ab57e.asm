
verified-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006ab57e <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x179c>:
  6ab57e:	55                   	push   rbp
  6ab57f:	48 89 e5             	mov    rbp,rsp
  6ab582:	53                   	push   rbx
  6ab583:	48 83 ec 38          	sub    rsp,0x38
  6ab587:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6ab58b:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  6ab58e:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  6ab591:	48 89 4d c8          	mov    QWORD PTR [rbp-0x38],rcx
  6ab595:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6ab599:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ab59c:	48 83 c0 18          	add    rax,0x18
  6ab5a0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ab5a3:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  6ab5a6:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  6ab5a9:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  6ab5ad:	89 de                	mov    esi,ebx
  6ab5af:	48 89 cf             	mov    rdi,rcx
  6ab5b2:	ff d0                	call   rax
  6ab5b4:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6ab5b7:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  6ab5bc:	74 2f                	je     6ab5ed <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x180b>
  6ab5be:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6ab5c2:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6ab5c5:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  6ab5c9:	48 8d 9a 28 19 00 00 	lea    rbx,[rdx+0x1928]
  6ab5d0:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  6ab5d3:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6ab5d6:	41 89 c8             	mov    r8d,ecx
  6ab5d9:	89 d1                	mov    ecx,edx
  6ab5db:	ba 01 00 00 00       	mov    edx,0x1
  6ab5e0:	89 c6                	mov    esi,eax
  6ab5e2:	48 89 df             	mov    rdi,rbx
  6ab5e5:	e8 64 6b 61 00       	call   cc214e <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x22260>
  6ab5ea:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6ab5ed:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6ab5f0:	48 83 c4 38          	add    rsp,0x38
  6ab5f4:	5b                   	pop    rbx
  6ab5f5:	c9                   	leave
  6ab5f6:	c3                   	ret
