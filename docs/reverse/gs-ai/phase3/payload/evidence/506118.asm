
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000506118:
  506118:	55                   	push   rbp
  506119:	48 89 e5             	mov    rbp,rsp
  50611c:	53                   	push   rbx
  50611d:	48 83 ec 18          	sub    rsp,0x18
  506121:	89 7d ec             	mov    DWORD PTR [rbp-0x14],edi
  506124:	89 75 e8             	mov    DWORD PTR [rbp-0x18],esi
  506127:	89 55 e4             	mov    DWORD PTR [rbp-0x1c],edx
  50612a:	89 4d e0             	mov    DWORD PTR [rbp-0x20],ecx
  50612d:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  506130:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  506133:	89 d1                	mov    ecx,edx
  506135:	29 c1                	sub    ecx,eax
  506137:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  50613a:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  50613d:	89 d3                	mov    ebx,edx
  50613f:	29 c3                	sub    ebx,eax
  506141:	89 d8                	mov    eax,ebx
  506143:	89 ca                	mov    edx,ecx
  506145:	0f af d0             	imul   edx,eax
  506148:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  50614b:	8b 4d e8             	mov    ecx,DWORD PTR [rbp-0x18]
  50614e:	89 cb                	mov    ebx,ecx
  506150:	29 c3                	sub    ebx,eax
  506152:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  506155:	8b 4d e8             	mov    ecx,DWORD PTR [rbp-0x18]
  506158:	89 ce                	mov    esi,ecx
  50615a:	29 c6                	sub    esi,eax
  50615c:	89 f0                	mov    eax,esi
  50615e:	0f af c3             	imul   eax,ebx
  506161:	8d 04 02             	lea    eax,[rdx+rax*1]
  506164:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  506168:	0f 14 c0             	unpcklps xmm0,xmm0
  50616b:	0f 5a c0             	cvtps2pd xmm0,xmm0
  50616e:	e8 c5 53 f4 ff       	call   44b538
  506173:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  506177:	48 83 c4 18          	add    rsp,0x18
  50617b:	5b                   	pop    rbx
  50617c:	c9                   	leave
  50617d:	c3                   	ret
